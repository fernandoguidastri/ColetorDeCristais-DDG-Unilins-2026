using System.Collections;
using UnityEngine;

/// <summary>
/// Controla o estado da fase: cristais, objetivo, tempo, pausa, vitória e derrota.
/// Os dados da fase (nome, mínimo de cristais, tempo-meta) vêm do componente LevelInfo.
/// Fluxo: MainMenu → LevelNN ou Arena01 → Victory (próxima fase) ou GameOver (tentar de novo).
///
/// Na arena (Modo Sobrevivência) existe também um SurvivalDirector, que cuida da horda, da experiência
/// e de quando o portal abre; o GameManager continua cuidando da pausa, do fim e dos resultados.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    /// <summary>Velocidade normal do jogo (1). Só o teste de balanceamento acelera, para simular partidas inteiras rápido.</summary>
    public static float SpeedFactor = 1f;
    /// <summary>Só o teste de balanceamento liga: as partidas simuladas não gravam recordes no computador.</summary>
    public static bool DontSave;

    public PlayerController player;
    public HUDController hud;
    public LevelInfo level;
    public SurvivalDirector survival;   // só na arena (Modo Sobrevivência)

    public bool IsSurvival { get { return survival != null; } }
    /// <summary>A tela de "subiu de nível" está aberta: o jogo fica parado, mas não é a pausa.</summary>
    public bool Choosing { get; private set; }

    public int Crystals { get; private set; }
    public int MinCrystals { get; private set; }
    public int TotalCrystals { get; private set; }
    public float Elapsed { get; private set; }
    public bool Paused { get; private set; }
    public bool Ended { get; private set; }
    /// <summary>A fase tem cristal raro e o jogador já o pegou (só fica salvo se vencer a fase).</summary>
    public bool RareFound { get; private set; }

    /// <summary>O portal abre com o mínimo de cristais (na arena: quando o tempo de sobrevivência acaba).</summary>
    public bool PortalUnlocked { get { return survival != null ? survival.PortalOpen : Crystals >= MinCrystals; } }
    /// <summary>Todos os cristais comuns da fase (vale uma estrela).</summary>
    public bool AllCrystalsCollected { get { return Crystals >= TotalCrystals; } }

    Health playerHealth;
    CrystalPulse pulse;

    void Awake()
    {
        Instance = this;
        Time.timeScale = SpeedFactor;
        Paused = false;
        Ended = false;

        if (level == null) level = FindAnyObjectByType<LevelInfo>();
        if (survival == null) survival = GetComponent<SurvivalDirector>();
        if (level != null)
        {
            TotalCrystals = Mathf.Max(1, level.totalCrystals);
            MinCrystals = Mathf.Clamp(level.minCrystals, 1, TotalCrystals);
        }
        else
        {
            TotalCrystals = MinCrystals = Mathf.Max(1, FindObjectsByType<Collectible>().Length);
        }
    }

    void Start()
    {
        if (player != null)
        {
            playerHealth = player.GetComponent<Health>();
            pulse = player.GetComponent<CrystalPulse>();
            playerHealth.Died += OnPlayerDied;
            playerHealth.Damaged += OnPlayerDamaged;
        }

        if (hud != null)
        {
            hud.ShowPause(false);
            string name = level != null ? level.levelName + ": " : "";
            if (IsSurvival)
            {
                hud.Announce(name + "sobreviva à horda até o portal abrir!");
            }
            else
            {
                hud.SetCrystals(Crystals, MinCrystals, TotalCrystals);
                hud.Announce(name + "colete " + MinCrystals + " cristais para abrir o portal!");
            }
        }
        UpdateObjective();
    }

    void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.Died -= OnPlayerDied;
            playerHealth.Damaged -= OnPlayerDamaged;
        }
        if (Instance == this) Instance = null;
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Ended) return;

        if (GameInput.PausePressed) TogglePause();
        if (Paused) return;

        Elapsed += Time.deltaTime;

        if (hud != null)
        {
            hud.SetTime(Elapsed);
            if (playerHealth != null) hud.SetHealth(playerHealth.Normalized);
            if (player != null) hud.SetEnergy(player.EnergyNormalized, player.Exhausted);
            if (pulse != null) hud.SetPulse(pulse.Charges, Balance.PulseMaxCharges);

            bool chased = false;
            foreach (EnemyBase e in EnemyBase.All) if (e != null && e.IsChasing) { chased = true; break; }
            hud.SetDanger(chased);
        }
    }

    public void AddCrystal()
    {
        if (IsSurvival)
        {
            // Na arena, os cristais 'C' do mapa são um bônus de experiência.
            survival.AddXp(Balance.MapCrystalXp);
            AudioManager.Play(Sfx.Collect);
            if (hud != null) hud.Announce("+" + Balance.MapCrystalXp + " de experiência");
            return;
        }
        if (Crystals >= TotalCrystals) return;   // trava de segurança: nunca passa do total da fase
        bool wasUnlocked = PortalUnlocked;
        Crystals++;

        if (!wasUnlocked && PortalUnlocked)
        {
            AudioManager.Play(Sfx.PortalReady);
            if (hud != null)
            {
                hud.Announce(AllCrystalsCollected
                    ? "Portal liberado! Vá até ele e aperte E."
                    : "Portal liberado! Pegue os cristais extras para ganhar uma estrela.");
            }
            GameEvents.RaisePortalUnlocked();
        }
        else
        {
            AudioManager.Play(Sfx.Collect);
            if (AllCrystalsCollected && hud != null) hud.Announce("Todos os cristais coletados!");
        }

        if (hud != null) hud.SetCrystals(Crystals, MinCrystals, TotalCrystals);
        GameEvents.RaiseCrystalCollected(Crystals, MinCrystals, TotalCrystals);
        UpdateObjective();
    }

    /// <summary>Cristal raro: não conta para o portal; aparece na seleção de fases depois de vencer.</summary>
    public void CollectRare()
    {
        if (RareFound) return;
        RareFound = true;
        AudioManager.Play(Sfx.Rare);
        if (hud != null) hud.Announce("CRISTAL RARO encontrado! Vença a fase para guardá-lo.");
        if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.2f, 0.1f);
    }

    void UpdateObjective()
    {
        if (hud == null || IsSurvival) return;   // na arena, o objetivo é atualizado pelo SurvivalDirector
        if (!PortalUnlocked) hud.SetObjective("Objetivo: colete cristais (" + Crystals + "/" + MinCrystals + ")");
        else if (!AllCrystalsCollected) hud.SetObjective("Objetivo: vá ao portal e aperte E  ·  extras: " + Crystals + "/" + TotalCrystals);
        else hud.SetObjective("Objetivo: vá ao portal e aperte E");
    }

    void OnPlayerDamaged(float amount)
    {
        if (hud != null) hud.FlashDamage();
        GameEvents.RaisePlayerDamaged(amount);
    }

    public void TogglePause()
    {
        if (Ended) return;
        Paused = !Paused;
        ApplyTimeScale();
        AudioManager.SetPaused(Paused);
        AudioManager.PlayUI(Sfx.Click);
        if (hud != null) hud.ShowPause(Paused);
    }

    /// <summary>Abre ou fecha a escolha de melhoria (arena). O jogo fica parado enquanto ela estiver aberta.</summary>
    public void SetChoosing(bool choosing)
    {
        if (Ended) return;
        Choosing = choosing;
        ApplyTimeScale();
    }

    /// <summary>O tempo só anda sem pausa e sem escolha de melhoria aberta (sair da pausa não "solta" a escolha).</summary>
    void ApplyTimeScale()
    {
        Time.timeScale = Paused || Choosing ? 0f : SpeedFactor;
    }

    /// <summary>Só para o teste automático: adianta o relógio da partida (por exemplo, até o portal abrir).</summary>
    public void DebugSetElapsed(float seconds)
    {
        Elapsed = seconds;
    }

    public void Resume()
    {
        if (Paused) TogglePause();
    }

    /// <summary>Sai para o menu (botão da pausa).</summary>
    public void QuitToMenu()
    {
        LeaveTo("MainMenu");
    }

    /// <summary>Recomeça a fase do zero (botão da pausa).</summary>
    public void RestartLevel()
    {
        LeaveTo(level != null ? level.sceneName : gameObject.scene.name);
    }

    void LeaveTo(string sceneName)
    {
        if (Ended) return;
        // A partida fica congelada (e muda) durante a transição: o jogador não leva dano
        // nem ouve a música voltar. O tempo volta ao normal quando a cena é descarregada
        // (OnDestroy) e o áudio no Awake do AudioManager da próxima cena.
        Ended = true;
        if (player != null) player.InputEnabled = false;
        AudioManager.PlayUI(Sfx.Click);
        ScreenFader.LoadScene(sceneName);
    }

    public void Win()
    {
        if (Paused || Choosing) return;   // nunca vencer com o jogo parado (proteção extra além do Portal)
        EndGame(true, IsSurvival ? "Você escapou da horda!" : "Você chegou ao portal!");
    }

    void OnPlayerDied()
    {
        EndGame(false, IsSurvival ? "A horda te alcançou." : "Sua vida acabou.");
    }

    void EndGame(bool won, string reason)
    {
        if (Ended) return;
        Ended = true;

        GameSession.Won = won;
        GameSession.Reason = reason;
        GameSession.Crystals = Crystals;
        GameSession.CrystalsMin = MinCrystals;
        GameSession.CrystalsTotal = TotalCrystals;
        GameSession.TimeSeconds = Elapsed;
        GameSession.LevelNumber = level != null ? level.levelNumber : 1;
        GameSession.LevelName = level != null ? level.levelName : "";
        GameSession.Scene = level != null ? level.sceneName : gameObject.scene.name;
        GameSession.NextScene = level != null ? level.nextScene : "";
        GameSession.TargetTime = level != null ? level.targetTime : 0f;

        GameSession.Survival = IsSurvival;
        if (IsSurvival)
        {
            // Arena: ★ escapar pelo portal · ★ meta de abates · ★ meta de nível (as metas vêm do Arena01.txt).
            GameSession.Kills = survival.Kills;
            GameSession.PlayerLevel = survival.PlayerLevel;
            GameSession.KillGoal = level != null ? level.killGoal : 0;
            GameSession.LevelGoal = level != null ? level.levelGoal : 0;
            GameSession.SurviveTime = survival.Duration;
            GameSession.StarComplete = won;
            GameSession.StarAllCrystals = won && GameSession.Kills >= GameSession.KillGoal;
            GameSession.StarTime = won && GameSession.PlayerLevel >= GameSession.LevelGoal;
            GameSession.HasRare = false;
            GameSession.RareFound = false;
            GameSession.NextScene = "";
            // O recorde vale mesmo na derrota: quanto tempo durou e quantos inimigos derrotou.
            GameSession.NewRecord = !DontSave && SaveSystem.RecordArena(Elapsed, GameSession.Kills, GameSession.PlayerLevel, won, GameSession.Stars);
        }
        else
        {
            GameSession.StarComplete = won;
            GameSession.StarAllCrystals = won && AllCrystalsCollected;
            GameSession.StarTime = won && level != null && Elapsed <= level.targetTime;
            GameSession.HasRare = level != null && level.hasRare;
            GameSession.RareFound = won && RareFound;
            GameSession.NewRecord = won && SaveSystem.RecordWin(GameSession.LevelNumber, GameSession.Stars, Elapsed, GameSession.RareFound);
        }

        if (player != null) player.InputEnabled = false;
        if (hud != null) { hud.HidePrompt(); hud.SetDanger(false); }
        GameEvents.RaiseLevelEnded(won);

        StartCoroutine(LoadEndScene(won));
    }

    IEnumerator LoadEndScene(bool won)
    {
        yield return new WaitForSeconds(Balance.EndDelay);
        ScreenFader.LoadScene(won ? "Victory" : "GameOver");
    }
}
