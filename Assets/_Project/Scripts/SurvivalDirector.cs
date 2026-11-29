using UnityEngine;

/// <summary>
/// "Diretor" da partida no Modo Sobrevivência (fica no objeto GameManager da arena).
///
/// Loop da partida: sobreviver até o portal abrir (duração do Arena01.txt) → chegar ao portal no meio
/// da horda e apertar E. No caminho:
///   - Inimigos nascem fora da tela, cada vez mais rápido, mais fortes e de tipos novos com o tempo.
///   - A cada minuto, um "cerco" fecha um anel de inimigos em volta do jogador.
///   - No meio da partida aparece o Guardião (chefe); quando o portal abre, mais dois.
///   - Inimigos derrotados deixam cristais de experiência. Ao subir de nível, o jogo para e o jogador
///     escolhe 1 de 3 melhorias (LevelUpPanel). Cada nível também dá +1 carga de pulso (Q).
/// O GameManager continua cuidando da pausa, do fim da partida e das telas de resultado.
/// </summary>
public class SurvivalDirector : MonoBehaviour
{
    public static SurvivalDirector Instance { get; private set; }

    [Header("Preenchido pelo construtor")]
    public LevelUpPanel levelUpPanel;
    public Transform portalArrow;    // seta no chão apontando para o portal aberto

    public int Kills { get { return horde != null ? horde.Kills : 0; } }
    public int PlayerLevel { get; private set; }
    public int Xp { get; private set; }
    public int XpToNext { get { return Balance.XpToNext(PlayerLevel); } }
    public float Duration { get; private set; }
    public bool PortalOpen { get; private set; }
    public float TimeLeft { get { return gm != null ? Mathf.Max(0f, Duration - gm.Elapsed) : Duration; } }
    public int PendingLevelUps { get { return pending; } }

    GameManager gm;
    Horde horde;
    PlayerWeapons weapons;
    CrystalPulse pulse;
    Portal portal;
    Transform player;

    int pending;
    float spawnBudget;
    int nextSiege = 1;
    bool midBossSpawned;
    int lastShownSecond = -1;
    int lastBuildVersion = -1;

    void Awake()
    {
        Instance = this;
        PlayerLevel = 1;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        gm = GameManager.Instance;
        horde = Horde.Instance;
        portal = FindAnyObjectByType<Portal>();
        Duration = gm != null && gm.level != null ? gm.level.surviveTime : 600f;
        if (gm != null && gm.player != null)
        {
            player = gm.player.transform;
            weapons = gm.player.GetComponent<PlayerWeapons>();
            pulse = gm.player.GetComponent<CrystalPulse>();

            // Na arena aberta, a luz em volta do jogador é maior: dá para ver a horda chegando de todos os lados.
            Transform fill = player.Find("FillLight");
            if (fill != null)
            {
                Light l = fill.GetComponent<Light>();
                l.range = 15f;
                l.intensity = 9f;
            }
        }
        if (portalArrow != null) portalArrow.gameObject.SetActive(false);
        UpdateHud(true);
    }

    void Update()
    {
        if (gm == null || horde == null || gm.Ended) return;
        UpdateHud(false);
        UpdateArrow();

        float dt = Time.deltaTime;
        if (dt <= 0f) return;   // pausa ou escolha de melhoria

        float t = gm.Elapsed;
        if (!PortalOpen && t >= Duration) OpenPortal();
        SpawnHorde(t, dt);
        TimedEvents(t);
    }

    // =====================================================================
    //  HORDA
    // =====================================================================
    float Minutes(float t) { return t / 60f; }

    /// <summary>Inimigos ficam mais fortes com o tempo (+15% de vida por minuto).</summary>
    float HealthMultiplier(float t) { return 1f + Balance.EnemyHealthPerMinute * Minutes(t); }

    void SpawnHorde(float t, float dt)
    {
        float m = Minutes(t);
        float rate = Balance.SpawnRateStart + Balance.SpawnRatePerMinute * m;
        if (PortalOpen) rate *= Balance.FinalSpawnMultiplier;
        int maxAlive = Mathf.Min(Balance.MaxEnemies, Mathf.RoundToInt(Balance.MaxAliveStart + Balance.MaxAlivePerMinute * m));

        spawnBudget = Mathf.Min(spawnBudget + rate * dt, 6f);
        while (spawnBudget >= 1f)
        {
            spawnBudget -= 1f;
            if (horde.Active.Count >= maxAlive) break;
            horde.SpawnAroundPlayer(PickKind(t), Balance.SpawnDistanceMin, Balance.SpawnDistanceMax, HealthMultiplier(t));
        }
    }

    /// <summary>Sorteia o tipo de inimigo: no começo só rastejantes; depois entram corredores e brutamontes.</summary>
    EnemyKind PickKind(float t)
    {
        float runner = t < Balance.RunnerStartTime ? 0f : Mathf.Min(0.35f, (t - Balance.RunnerStartTime) / 60f * 0.12f);
        float brute = t < Balance.BruteStartTime ? 0f : Mathf.Min(0.15f, (t - Balance.BruteStartTime) / 60f * 0.04f);
        float r = Random.value;
        if (r < brute) return EnemyKind.Brute;
        if (r < brute + runner) return EnemyKind.Runner;
        return EnemyKind.Crawler;
    }

    void TimedEvents(float t)
    {
        // Cerco: a cada minuto, um anel de inimigos aparece em volta do jogador.
        if (!PortalOpen && t >= nextSiege * Balance.SiegeInterval)
        {
            Siege(t, nextSiege);
            nextSiege++;
        }

        if (!midBossSpawned && !PortalOpen && t >= Balance.BossTime && Balance.BossTime < Duration)
        {
            midBossSpawned = true;
            SpawnBoss(t);
            Announce("UM GUARDIÃO APARECEU!");
        }
    }

    void Siege(float t, int minute)
    {
        if (player == null) return;
        int count = Balance.SiegeBaseCount + Balance.SiegeCountPerMinute * minute;
        // Sempre rastejantes (lentos): o cerco é para "abrir caminho" com as armas, o dash ou o pulso.
        // (Na 1ª versão, depois de ~3 min o anel era de corredores, quase tão rápidos quanto o jogador:
        // o robô de balanceamento morria quase sempre nesse momento.)
        const EnemyKind kind = EnemyKind.Crawler;
        Vector3 center = player.position;
        int spawned = 0;
        for (int i = 0; i < count; i++)
        {
            float a = i * Mathf.PI * 2f / count;
            Vector3 p = center + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * Balance.SiegeRadius;
            if (!horde.IsFree(p, Balance.EnemyRadius[(int)kind])) continue;
            horde.Spawn(kind, p, HealthMultiplier(t));
            spawned++;
        }
        if (spawned > 0)
        {
            Announce("CERCO! Abra caminho!");
            AudioManager.Play(Sfx.Alert, 0.6f);
        }
    }

    void SpawnBoss(float t)
    {
        HordeEnemy boss = horde.SpawnAroundPlayer(EnemyKind.Boss, 14f, Balance.SpawnDistanceMax, HealthMultiplier(t) * 0.5f + 0.5f);
        if (boss == null) return;
        AudioManager.Play(Sfx.Growl);
        if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.4f, 0.25f);
    }

    void OpenPortal()
    {
        PortalOpen = true;
        lastShownSecond = -1;   // atualiza o objetivo na hora
        AudioManager.Play(Sfx.PortalReady);
        Announce("O PORTAL ABRIU! Siga a seta e aperte E nele!");
        for (int i = 0; i < Balance.PortalBosses; i++) SpawnBoss(gm.Elapsed);
        GameEvents.RaisePortalUnlocked();
    }

    // =====================================================================
    //  EXPERIÊNCIA E NÍVEIS
    // =====================================================================
    public void AddXp(int amount)
    {
        if (gm == null || gm.Ended) return;
        Xp += amount;
        while (Xp >= XpToNext)
        {
            Xp -= XpToNext;
            PlayerLevel++;
            pending++;
            if (pulse != null) pulse.AddCharge();
        }
        TryOpenLevelUp();
    }

    void TryOpenLevelUp()
    {
        if (pending <= 0 || levelUpPanel == null || levelUpPanel.IsOpen || weapons == null) return;
        if (gm == null || gm.Ended) return;
        gm.SetChoosing(true);
        levelUpPanel.Open(PlayerLevel - pending + 1, Upgrades.Roll(weapons, 3), weapons);
    }

    /// <summary>Chamado pelo LevelUpPanel quando o jogador escolhe uma opção.</summary>
    public void OnUpgradeChosen(UpgradeId id)
    {
        if (weapons != null) weapons.Apply(id);
        AudioManager.PlayUI(Sfx.Charge);
        pending = Mathf.Max(0, pending - 1);
        gm.SetChoosing(false);
        TryOpenLevelUp();   // subiu mais de um nível de uma vez: abre a próxima escolha
    }

    // =====================================================================
    //  HUD E SETA DO PORTAL
    // =====================================================================
    void UpdateHud(bool force)
    {
        HUDController hud = gm != null ? gm.hud : null;
        if (hud == null) return;

        hud.SetXp((float)Xp / XpToNext, PlayerLevel);
        hud.SetKills(Kills);

        HordeEnemy boss = horde != null ? horde.StrongestBoss() : null;
        hud.SetBoss(boss != null ? boss.health / boss.maxHealth : -1f);

        int second = PortalOpen ? -2 : Mathf.CeilToInt(TimeLeft);
        if (force || second != lastShownSecond)
        {
            lastShownSecond = second;
            hud.SetObjective(PortalOpen
                ? "O PORTAL ABRIU! Chegue até ele e aperte E"
                : "Sobreviva: o portal abre em " + GameSession.FormatTime(TimeLeft));
        }

        if (weapons != null && (force || weapons.Version != lastBuildVersion))
        {
            lastBuildVersion = weapons.Version;
            hud.SetBuild(weapons.Summary());
        }
    }

    void UpdateArrow()
    {
        if (portalArrow == null || player == null || portal == null) return;
        Vector3 to = portal.transform.position - player.position;
        to.y = 0f;
        bool show = PortalOpen && to.magnitude > 6f;
        if (portalArrow.gameObject.activeSelf != show) portalArrow.gameObject.SetActive(show);
        if (!show) return;
        Vector3 dir = to.normalized;
        portalArrow.position = new Vector3(player.position.x, 0.15f, player.position.z) + dir * 2.4f;
        portalArrow.rotation = Quaternion.LookRotation(dir);
    }

    void Announce(string message)
    {
        if (gm != null && gm.hud != null) gm.hud.Announce(message);
    }
}
