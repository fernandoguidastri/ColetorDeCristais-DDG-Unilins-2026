using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Armas automáticas e melhorias do jogador no Modo Sobrevivência (só existe na arena).
/// O jogador só se move; as armas atacam sozinhas, cada uma no seu ritmo:
///   - Estilhaço de Cristal (arma inicial): atira no inimigo mais próximo.
///   - Órbita de Cristais: cristais girando em volta do jogador ferem quem encostar.
///   - Onda de Choque: de tempos em tempos, um anel fere e empurra quem está perto.
///   - Raio de Cristal: um feixe na direção em que o jogador olha atravessa todos os inimigos.
/// As melhorias passivas (Vigor, Botas, Ímã, Força, Ritmo) mudam vida, velocidade, alcance dos cristais,
/// dano e ritmo. Os números ficam em Balance; os textos de cada nível, em Upgrades.
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class PlayerWeapons : MonoBehaviour
{
    [Header("Preenchido pelo construtor")]
    public GameObject shardPrefab;
    public GameObject orbPrefab;
    public GameObject beamPrefab;
    public GameObject novaPrefab;

    readonly int[] levels = new int[Upgrades.Count];

    /// <summary>Muda a cada melhoria aplicada (o HUD só refaz o texto das armas quando ela muda).</summary>
    public int Version { get; private set; }

    public int GetLevel(UpgradeId id) { return id == UpgradeId.Heal ? 0 : levels[(int)id]; }
    int L(UpgradeId id) { return levels[(int)id]; }

    public float DamageMultiplier { get { return 1f + Balance.PowerBonus * L(UpgradeId.Power); } }
    public float CooldownMultiplier { get { return 1f - Balance.HasteBonus * L(UpgradeId.Haste); } }
    public float MagnetRadius { get { return Balance.GemMagnetRadius * (1f + Balance.MagnetBonus * L(UpgradeId.Magnet)); } }

    /// <summary>Texto curto com as armas e melhorias atuais (para o HUD).</summary>
    public string Summary()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        for (int i = 0; i < Upgrades.Count; i++)
        {
            if (levels[i] <= 0) continue;
            if (sb.Length > 0) sb.Append("   ");
            UpgradeId id = (UpgradeId)i;
            sb.Append(Upgrades.IsWeapon(id) ? "◆ " : "+ ").Append(Upgrades.ShortName(id)).Append(' ').Append(levels[i]);
        }
        return sb.ToString();
    }

    class Shot
    {
        public Transform t;
        public Vector3 dir;
        public float life;
        public float damage;
        public int hitsLeft;
        public HordeEnemy lastHit;
    }

    readonly List<Shot> shots = new List<Shot>();
    readonly Stack<Shot> shotPool = new Stack<Shot>();
    readonly List<Transform> orbs = new List<Transform>();
    readonly List<Transform> beams = new List<Transform>();
    readonly List<float> beamTimers = new List<float>();
    const float BeamShowTime = 0.25f;

    float shardTimer, novaTimer, beamTimer, orbitAngle;
    PlayerController pc;
    Health health;

    void Awake()
    {
        pc = GetComponent<PlayerController>();
        health = GetComponent<Health>();
        levels[(int)UpgradeId.Shard] = 1;   // começa com o Estilhaço
        shardTimer = 0.5f;
    }

    /// <summary>Aplica a melhoria escolhida na tela de nível.</summary>
    public void Apply(UpgradeId id)
    {
        if (id == UpgradeId.Heal)
        {
            health.Heal(Balance.HealOptionAmount);
            return;
        }
        int i = (int)id;
        if (levels[i] >= Balance.UpgradeMaxLevel) return;
        levels[i]++;
        Version++;

        switch (id)
        {
            case UpgradeId.Vigor: health.AddMaxHealth(Balance.VigorHealth); break;
            case UpgradeId.Boots: pc.SpeedMultiplier = 1f + Balance.BootsSpeed * levels[i]; break;
            case UpgradeId.Nova: if (levels[i] == 1) novaTimer = 0.5f; break;
            case UpgradeId.Beam: if (levels[i] == 1) beamTimer = 0.5f; break;
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;                                   // pausa ou escolha de melhoria
        GameManager gm = GameManager.Instance;
        if (gm != null && gm.Ended) return;
        Horde horde = Horde.Instance;
        if (horde == null || health.IsDead) return;

        if (L(UpgradeId.Shard) > 0) UpdateShard(horde, dt);
        if (L(UpgradeId.Orbit) > 0) UpdateOrbit(horde, dt);
        if (L(UpgradeId.Nova) > 0) UpdateNova(horde, dt);
        if (L(UpgradeId.Beam) > 0) UpdateBeam(horde, dt);
        UpdateShots(horde, dt);
        UpdateBeamVisuals(dt);
    }

    Vector3 Center { get { Vector3 p = transform.position; p.y = 0f; return p; } }

    // =====================================================================
    //  ESTILHAÇO DE CRISTAL
    // =====================================================================
    void UpdateShard(Horde horde, float dt)
    {
        shardTimer -= dt;
        if (shardTimer > 0f) return;

        HordeEnemy target = horde.Nearest(Center, Balance.ShardRange);
        if (target == null) return;   // ninguém por perto: dispara assim que alguém aparecer

        int level = L(UpgradeId.Shard);
        int count = 1 + (level >= 2 ? 1 : 0) + (level >= 4 ? 1 : 0);
        float damage = Balance.ShardDamage * (1f + (level >= 3 ? 0.5f : 0f) + (level >= 5 ? 0.5f : 0f)) * DamageMultiplier;
        int pierce = level >= 5 ? 3 : 1;
        shardTimer = Balance.ShardCooldown * (level >= 4 ? 0.8f : 1f) * CooldownMultiplier;

        Vector3 aim = target.transform.position - Center;
        aim.y = 0f;
        aim.Normalize();
        for (int k = 0; k < count; k++)
        {
            float angle = (k - (count - 1) * 0.5f) * Balance.ShardSpread;
            FireShot(Quaternion.Euler(0f, angle, 0f) * aim, damage, pierce);
        }
        AudioManager.PlayLimited(Sfx.Shoot, 0.35f, 0.05f);
    }

    void FireShot(Vector3 dir, float damage, int pierce)
    {
        Shot s = shotPool.Count > 0 ? shotPool.Pop() : new Shot { t = Instantiate(shardPrefab).transform };
        s.dir = dir;
        s.life = Balance.ShardLifetime;
        s.damage = damage;
        s.hitsLeft = pierce;
        s.lastHit = null;
        s.t.position = Center + Vector3.up * 1f + dir * 0.6f;
        s.t.rotation = Quaternion.LookRotation(dir);
        s.t.gameObject.SetActive(true);
        shots.Add(s);
    }

    void UpdateShots(Horde horde, float dt)
    {
        for (int i = shots.Count - 1; i >= 0; i--)
        {
            Shot s = shots[i];
            s.life -= dt;
            Vector3 pos = s.t.position + s.dir * Balance.ShardSpeed * dt;
            s.t.position = pos;

            bool done = s.life <= 0f;
            if (!done)
            {
                for (int j = horde.Active.Count - 1; j >= 0; j--)
                {
                    if (j >= horde.Active.Count) continue;
                    HordeEnemy e = horde.Active[j];
                    if (e == s.lastHit) continue;
                    Vector3 d = e.transform.position - pos;
                    d.y = 0f;
                    float r = e.radius + Balance.ShardHitRadius;
                    if (d.sqrMagnitude > r * r) continue;
                    s.lastHit = e;
                    horde.Damage(e, s.damage, s.dir, Balance.ShardKnockback);
                    if (--s.hitsLeft <= 0) { done = true; break; }
                }
            }

            if (done)
            {
                s.t.gameObject.SetActive(false);
                shotPool.Push(s);
                shots[i] = shots[shots.Count - 1];
                shots.RemoveAt(shots.Count - 1);
            }
        }
    }

    // =====================================================================
    //  ÓRBITA DE CRISTAIS
    // =====================================================================
    void UpdateOrbit(Horde horde, float dt)
    {
        int level = L(UpgradeId.Orbit);
        int count = 2 + (level >= 2 ? 1 : 0) + (level >= 4 ? 1 : 0) + (level >= 5 ? 1 : 0);
        float radius = Balance.OrbitRadius * (level >= 5 ? 1.3f : 1f);
        float speed = Balance.OrbitSpeed * (level >= 4 ? 1.35f : 1f) / CooldownMultiplier;
        float damage = Balance.OrbitDamage * (level >= 3 ? 1.5f : 1f) * DamageMultiplier;

        while (orbs.Count < count) orbs.Add(Instantiate(orbPrefab).transform);

        orbitAngle = (orbitAngle + speed * dt) % 360f;
        Vector3 center = Center;
        float now = Time.time;
        for (int k = 0; k < orbs.Count; k++)
        {
            float a = (orbitAngle + k * 360f / orbs.Count) * Mathf.Deg2Rad;
            Vector3 p = center + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radius;
            orbs[k].position = p + Vector3.up * 1f;
            orbs[k].Rotate(0f, 400f * dt, 0f);

            for (int j = horde.Active.Count - 1; j >= 0; j--)
            {
                if (j >= horde.Active.Count) continue;
                HordeEnemy e = horde.Active[j];
                if (now - e.orbitHitTime < Balance.OrbitHitInterval) continue;
                Vector3 d = e.transform.position - p;
                d.y = 0f;
                float r = e.radius + Balance.OrbitHitRadius;
                if (d.sqrMagnitude > r * r) continue;
                e.orbitHitTime = now;
                horde.Damage(e, damage, e.transform.position - center, Balance.OrbitKnockback);
            }
        }
    }

    // =====================================================================
    //  ONDA DE CHOQUE
    // =====================================================================
    void UpdateNova(Horde horde, float dt)
    {
        novaTimer -= dt;
        if (novaTimer > 0f) return;
        int level = L(UpgradeId.Nova);
        novaTimer = Balance.NovaCooldown * (level >= 4 ? 0.75f : 1f) * CooldownMultiplier;
        float radius = Balance.NovaRadius * (1f + (level >= 2 ? 0.25f : 0f) + (level >= 5 ? 0.25f : 0f));
        float damage = Balance.NovaDamage * (1f + (level >= 3 ? 0.6f : 0f) + (level >= 5 ? 0.6f : 0f)) * DamageMultiplier;

        horde.DamageInRadius(Center, radius, damage, Balance.NovaKnockback);
        if (novaPrefab != null)
        {
            GameObject fx = Instantiate(novaPrefab, Center + Vector3.up * 0.12f, Quaternion.identity);
            ExpandingRing ring = fx.GetComponent<ExpandingRing>();
            if (ring != null) ring.radius = radius;
        }
        AudioManager.PlayLimited(Sfx.Nova, 0.55f, 0.1f);
    }

    // =====================================================================
    //  RAIO DE CRISTAL
    // =====================================================================
    void UpdateBeam(Horde horde, float dt)
    {
        beamTimer -= dt;
        if (beamTimer > 0f) return;
        int level = L(UpgradeId.Beam);
        beamTimer = Balance.BeamCooldown * (level >= 4 ? 0.75f : 1f) * CooldownMultiplier;
        float damage = Balance.BeamDamage * (1f + (level >= 2 ? 0.5f : 0f) + (level >= 5 ? 0.5f : 0f)) * DamageMultiplier;
        int directions = level >= 5 ? 4 : level >= 3 ? 2 : 1;

        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();
        Vector3 center = Center;
        for (int k = 0; k < directions; k++)
        {
            // 1 direção: frente. 2: frente e trás. 4: frente, trás e os dois lados.
            float angle = directions == 2 ? k * 180f : k * 90f;
            Vector3 dir = Quaternion.Euler(0f, angle, 0f) * forward;
            for (int j = horde.Active.Count - 1; j >= 0; j--)
            {
                if (j >= horde.Active.Count) continue;
                HordeEnemy e = horde.Active[j];
                Vector3 d = e.transform.position - center;
                d.y = 0f;
                float along = Vector3.Dot(d, dir);
                if (along < 0f || along > Balance.BeamLength) continue;
                float side = (d - dir * along).magnitude;
                if (side > Balance.BeamWidth * 0.5f + e.radius) continue;
                horde.Damage(e, damage, dir, Balance.BeamKnockback);
            }
            ShowBeam(k, center, dir);
        }
        AudioManager.PlayLimited(Sfx.Beam, 0.45f, 0.1f);
    }

    void ShowBeam(int k, Vector3 center, Vector3 dir)
    {
        if (beamPrefab == null) return;
        while (beams.Count <= k)
        {
            beams.Add(Instantiate(beamPrefab).transform);
            beamTimers.Add(0f);
        }
        Transform b = beams[k];
        b.position = center + Vector3.up * 1f;
        b.rotation = Quaternion.LookRotation(dir);
        b.localScale = new Vector3(Balance.BeamWidth, Balance.BeamWidth, Balance.BeamLength);
        b.gameObject.SetActive(true);
        beamTimers[k] = BeamShowTime;
    }

    /// <summary>O feixe afina até sumir.</summary>
    void UpdateBeamVisuals(float dt)
    {
        for (int k = 0; k < beams.Count; k++)
        {
            if (beamTimers[k] <= 0f) continue;
            beamTimers[k] -= dt;
            Transform b = beams[k];
            if (beamTimers[k] <= 0f) { b.gameObject.SetActive(false); continue; }
            float w = Balance.BeamWidth * (beamTimers[k] / BeamShowTime);
            b.localScale = new Vector3(w, w, Balance.BeamLength);
        }
    }
}
