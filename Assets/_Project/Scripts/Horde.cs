using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Gerencia a horda do Modo Sobrevivência: nascimento, movimento, dano, morte e os cristais de experiência.
///
/// Por que um gerenciador só? Com centenas de inimigos, dar a cada um seu próprio Update, física e visão
/// (como os vigias do Modo Exploração) ficaria pesado. Aqui:
///   - Um único laço move todos: cada inimigo anda reto até o jogador e é afastado dos vizinhos
///     ("separação"), para a horda se espalhar em vez de virar uma pilha.
///   - Os vizinhos são achados por uma grade espacial (cada inimigo só olha as células em volta),
///     em vez de comparar todos com todos.
///   - Paredes vêm de um mapa de células livres gerado pelo construtor a partir do Arena01.txt:
///     nada de colisores nem raycasts nos inimigos.
///   - Objetos são reaproveitados (pool): inimigo morto e cristal coletado são desligados e voltam para a fila.
/// </summary>
public class Horde : MonoBehaviour
{
    public static Horde Instance { get; private set; }

    [Header("Preenchido pelo construtor")]
    public HordeEnemy[] enemyPrefabs;        // na ordem do enum EnemyKind
    public GameObject gemSmallPrefab;        // cristal de experiência comum (ciano)
    public GameObject gemBigPrefab;          // cristal grande (dourado): brutamontes e chefes
    public GameObject healthPackPrefab;
    public ParticleSystem deathBurst;        // fagulhas ao morrer (um sistema só para todos)
    public Material flashMaterial;           // branco, para piscar ao levar dano

    [Header("Mapa da arena (células de Balance.CellSize metros, linha 0 = norte)")]
    public int gridWidth;
    public int gridHeight;
    public bool[] walkable;                  // linha * largura + coluna

    /// <summary>Inimigos vivos (a ordem muda quando alguém morre).</summary>
    public readonly List<HordeEnemy> Active = new List<HordeEnemy>();
    public int Kills { get; private set; }
    public int GemCount { get { return gems.Count; } }

    const float PlayerRadius = 0.4f;

    class Gem
    {
        public Transform t;
        public int value;
        public bool big;
        public bool pulled;      // já está voando até o jogador
        public float speed;
    }

    readonly List<Gem> gems = new List<Gem>();
    readonly Stack<Gem> gemPoolSmall = new Stack<Gem>();
    readonly Stack<Gem> gemPoolBig = new Stack<Gem>();
    Stack<HordeEnemy>[] pools;

    // Grade espacial (vizinhos para a separação), reconstruída a cada quadro.
    int[] cellHead;
    int[] nextInCell = new int[512];

    Transform player;
    Health playerHealth;
    PlayerWeapons weapons;
    GameManager gm;
    Transform enemyRoot;
    Transform gemRoot;

    void Awake()
    {
        Instance = this;
        pools = new Stack<HordeEnemy>[enemyPrefabs.Length];
        for (int i = 0; i < pools.Length; i++) pools[i] = new Stack<HordeEnemy>();
        cellHead = new int[Mathf.Max(1, gridWidth * gridHeight)];
        enemyRoot = new GameObject("Enemies").transform;
        enemyRoot.SetParent(transform, false);
        gemRoot = new GameObject("Gems").transform;
        gemRoot.SetParent(transform, false);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        gm = GameManager.Instance;
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<Health>();
            weapons = p.GetComponent<PlayerWeapons>();
        }
    }

    // =====================================================================
    //  MAPA
    // =====================================================================
    float Cell { get { return Balance.CellSize; } }

    bool CellFree(Vector3 p)
    {
        int col = Mathf.FloorToInt(p.x / Cell + gridWidth * 0.5f);
        int row = Mathf.FloorToInt(gridHeight * 0.5f - p.z / Cell);
        if (col < 0 || row < 0 || col >= gridWidth || row >= gridHeight) return false;
        return walkable[row * gridWidth + col];
    }

    /// <summary>True se um corpo de raio r cabe nesse ponto sem entrar em parede (confere o centro e 4 bordas).</summary>
    public bool IsFree(Vector3 p, float r)
    {
        return CellFree(p) &&
               CellFree(p + new Vector3(r, 0f, 0f)) && CellFree(p - new Vector3(r, 0f, 0f)) &&
               CellFree(p + new Vector3(0f, 0f, r)) && CellFree(p - new Vector3(0f, 0f, r));
    }

    /// <summary>Procura um ponto livre num anel em volta de "center" (várias tentativas).</summary>
    public bool TryFindSpot(Vector3 center, float minDist, float maxDist, float r, out Vector3 spot)
    {
        for (int i = 0; i < 12; i++)
        {
            float a = Random.value * Mathf.PI * 2f;
            float d = Random.Range(minDist, maxDist);
            Vector3 p = new Vector3(center.x + Mathf.Cos(a) * d, 0f, center.z + Mathf.Sin(a) * d);
            if (IsFree(p, r)) { spot = p; return true; }
        }
        spot = Vector3.zero;
        return false;
    }

    int CellIndex(Vector3 p)
    {
        int col = Mathf.Clamp(Mathf.FloorToInt(p.x / Cell + gridWidth * 0.5f), 0, gridWidth - 1);
        int row = Mathf.Clamp(Mathf.FloorToInt(gridHeight * 0.5f - p.z / Cell), 0, gridHeight - 1);
        return row * gridWidth + col;
    }

    // =====================================================================
    //  NASCER, MORRER, LEVAR DANO
    // =====================================================================
    public HordeEnemy Spawn(EnemyKind kind, Vector3 pos, float healthMultiplier)
    {
        Stack<HordeEnemy> pool = pools[(int)kind];
        HordeEnemy e = pool.Count > 0 ? pool.Pop() : Instantiate(enemyPrefabs[(int)kind], enemyRoot);
        e.ResetStats(healthMultiplier);
        pos.y = 0f;
        e.transform.position = pos;
        if (player != null)
        {
            Vector3 look = player.position - pos;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f) e.transform.rotation = Quaternion.LookRotation(look);
        }
        e.gameObject.SetActive(true);
        e.index = Active.Count;
        Active.Add(e);
        return e;
    }

    /// <summary>Nasce fora da tela, num anel em volta do jogador. Devolve null se não achou lugar.</summary>
    public HordeEnemy SpawnAroundPlayer(EnemyKind kind, float minDist, float maxDist, float healthMultiplier)
    {
        if (player == null) return null;
        Vector3 spot;
        if (!TryFindSpot(player.position, minDist, maxDist, Balance.EnemyRadius[(int)kind], out spot)) return null;
        return Spawn(kind, spot, healthMultiplier);
    }

    /// <summary>Tira o inimigo da partida. reward = morreu de verdade (conta abate e deixa cristal).</summary>
    public void Kill(HordeEnemy e, bool reward)
    {
        if (!e.Alive) return;
        Vector3 pos = e.transform.position;

        // Remoção rápida: o último da lista ocupa o lugar do que saiu.
        int i = e.index;
        int last = Active.Count - 1;
        HordeEnemy moved = Active[last];
        Active[i] = moved;
        moved.index = i;
        Active.RemoveAt(last);
        e.index = -1;
        e.gameObject.SetActive(false);
        pools[(int)e.kind].Push(e);

        if (!reward) return;
        Kills++;

        if (e.IsBoss)
        {
            // Chefe: chuva de cristais dourados, kit de vida garantido e tremor forte.
            for (int k = 0; k < 6; k++) DropGem(pos + Random.insideUnitSphere * 1.5f, Mathf.Max(1, e.xp / 6));
            SpawnHealthPack(pos);
            Burst(pos, 60);
            AudioManager.Play(Sfx.Rare);
            if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.5f, 0.45f);
            return;
        }

        DropGem(pos, e.xp);
        float chance = e.kind == EnemyKind.Brute ? Balance.BruteHealthPackDropChance : Balance.HealthPackDropChance;
        if (Random.value < chance) SpawnHealthPack(pos + new Vector3(0.6f, 0f, 0.6f));
        Burst(pos, e.kind == EnemyKind.Brute ? 18 : 8);
        AudioManager.PlayLimited(Sfx.EnemyDie, 0.45f, 0.06f);
    }

    /// <summary>Aplica dano e empurrão. Devolve true se o inimigo morreu.</summary>
    public bool Damage(HordeEnemy e, float amount, Vector3 pushDir, float push)
    {
        if (!e.Alive) return false;
        e.health -= amount;
        pushDir.y = 0f;
        if (pushDir.sqrMagnitude > 0.0001f) e.knockback += pushDir.normalized * push * Balance.EnemyKnockbackTaken[(int)e.kind];
        if (e.health <= 0f)
        {
            Kill(e, true);
            return true;
        }
        e.Flash(flashMaterial);
        AudioManager.PlayLimited(Sfx.EnemyHit, 0.3f, 0.05f);
        return false;
    }

    /// <summary>Fere e empurra para fora todos os inimigos num raio (Onda de Choque e pulso). Devolve quantos foram atingidos.</summary>
    public int DamageInRadius(Vector3 center, float radius, float amount, float push)
    {
        int hits = 0;
        // De trás para frente: quem morre sai da lista sem atrapalhar o laço.
        for (int i = Active.Count - 1; i >= 0; i--)
        {
            if (i >= Active.Count) continue;
            HordeEnemy e = Active[i];
            Vector3 d = e.transform.position - center;
            d.y = 0f;
            if (d.magnitude > radius + e.radius) continue;
            Damage(e, amount, d, push);
            hits++;
        }
        return hits;
    }

    /// <summary>Inimigo vivo mais próximo dentro do alcance (ou null).</summary>
    public HordeEnemy Nearest(Vector3 pos, float range)
    {
        HordeEnemy best = null;
        float bestSq = range * range;
        for (int i = 0; i < Active.Count; i++)
        {
            Vector3 d = Active[i].transform.position - pos;
            d.y = 0f;
            float sq = d.sqrMagnitude;
            if (sq < bestSq) { bestSq = sq; best = Active[i]; }
        }
        return best;
    }

    /// <summary>Chefe vivo com mais vida (para a barra do HUD), ou null.</summary>
    public HordeEnemy StrongestBoss()
    {
        HordeEnemy best = null;
        foreach (HordeEnemy e in Active)
            if (e.IsBoss && (best == null || e.health > best.health)) best = e;
        return best;
    }

    void Burst(Vector3 pos, int count)
    {
        if (deathBurst == null) return;
        ParticleSystem.EmitParams p = new ParticleSystem.EmitParams();
        p.position = pos + Vector3.up * 0.7f;
        p.applyShapeToPosition = true;
        deathBurst.Emit(p, count);
    }

    void SpawnHealthPack(Vector3 pos)
    {
        if (healthPackPrefab == null || !IsFree(pos, 0.3f)) return;
        GameObject g = Instantiate(healthPackPrefab, new Vector3(pos.x, 0f, pos.z), Quaternion.identity);
        Destroy(g, 40f);   // some depois de um tempo (não acumula na arena)
    }

    // =====================================================================
    //  MOVIMENTO (um laço para todos)
    // =====================================================================
    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f || player == null) return;          // pausa ou escolha de melhoria: tudo parado
        if (gm != null && gm.Ended) return;              // fim da partida: a horda para onde está

        Vector3 pp = player.position;
        pp.y = 0f;
        BuildGrid();

        float time = Time.time;
        bool playerAlive = playerHealth != null && !playerHealth.IsDead;
        for (int i = 0; i < Active.Count; i++)
        {
            HordeEnemy e = Active[i];
            Transform t = e.transform;
            Vector3 pos = t.position;

            Vector3 to = pp - pos;
            to.y = 0f;
            float dist = to.magnitude;

            // Ficou muito para trás: reaparece perto do jogador (mantém a pressão sem criar inimigos novos).
            if (dist > Balance.RecycleDistance && !e.IsBoss)
            {
                Vector3 spot;
                if (TryFindSpot(pp, Balance.SpawnDistanceMin, Balance.SpawnDistanceMax, e.radius, out spot)) t.position = spot;
                continue;
            }

            Vector3 dir = dist > 0.01f ? to / dist : Vector3.zero;
            Vector3 vel = dir * e.speed + Separation(i, pos, e.radius) * Balance.SeparationStrength + e.knockback;
            e.knockback = Vector3.MoveTowards(e.knockback, Vector3.zero, Balance.KnockbackDecay * dt);

            Vector3 np = pos + vel * dt;
            if (!IsFree(np, e.radius))
            {
                // Desliza na parede: tenta andar só em X ou só em Z.
                Vector3 sx = new Vector3(np.x, 0f, pos.z), sz = new Vector3(pos.x, 0f, np.z);
                np = IsFree(sx, e.radius) ? sx : IsFree(sz, e.radius) ? sz : pos;
            }

            // Não entra no jogador: fica encostado na borda dele.
            float minDist = e.radius + PlayerRadius;
            Vector3 fromPlayer = np - pp;
            fromPlayer.y = 0f;
            float dp = fromPlayer.magnitude;
            if (dp < minDist)
            {
                Vector3 edge = pp + (dp > 0.001f ? fromPlayer / dp : -dir) * minDist;
                if (IsFree(edge, e.radius)) np = edge;
            }

            np.y = 0f;
            t.position = np;
            if (dist > 0.05f) t.rotation = Quaternion.LookRotation(dir);
            if (e.model != null)
            {
                float bob = e.IsBoss ? 0.08f : 0.14f;
                e.model.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(time * 7f + e.bobPhase)) * bob, 0f);
            }
            e.UpdateFlash(dt);

            // Encostou no jogador: dano (a vida do jogador tem 1 s de invulnerabilidade entre golpes).
            if (playerAlive && dist < minDist + 0.25f) playerHealth.TakeDamage(e.damage);
        }

        UpdateGems(dt, pp);
    }

    void BuildGrid()
    {
        if (nextInCell.Length < Active.Count) nextInCell = new int[Active.Count * 2];
        for (int c = 0; c < cellHead.Length; c++) cellHead[c] = -1;
        for (int i = 0; i < Active.Count; i++)
        {
            int c = CellIndex(Active[i].transform.position);
            nextInCell[i] = cellHead[c];
            cellHead[c] = i;
        }
    }

    /// <summary>Soma dos "empurrões" dos vizinhos encostados (olha só a célula do inimigo e as 8 em volta).</summary>
    Vector3 Separation(int self, Vector3 pos, float radius)
    {
        Vector3 push = Vector3.zero;
        int col = Mathf.Clamp(Mathf.FloorToInt(pos.x / Cell + gridWidth * 0.5f), 0, gridWidth - 1);
        int row = Mathf.Clamp(Mathf.FloorToInt(gridHeight * 0.5f - pos.z / Cell), 0, gridHeight - 1);
        int checks = 0;
        for (int r = row - 1; r <= row + 1; r++)
        {
            if (r < 0 || r >= gridHeight) continue;
            for (int c = col - 1; c <= col + 1; c++)
            {
                if (c < 0 || c >= gridWidth) continue;
                for (int j = cellHead[r * gridWidth + c]; j >= 0; j = nextInCell[j])
                {
                    if (j == self || j >= Active.Count) continue;
                    HordeEnemy o = Active[j];
                    Vector3 d = pos - o.transform.position;
                    d.y = 0f;
                    float minD = radius + o.radius;
                    float sq = d.sqrMagnitude;
                    if (sq >= minD * minD) continue;
                    float dist = Mathf.Sqrt(sq);
                    if (dist < 0.001f) d = new Vector3(Random.value - 0.5f, 0f, Random.value - 0.5f);
                    else d /= dist;
                    push += d * (1f - dist / minD);
                    if (++checks > 10) return push;   // limite: numa multidão, 10 vizinhos já bastam
                }
            }
        }
        return push;
    }

    // =====================================================================
    //  CRISTAIS DE EXPERIÊNCIA
    // =====================================================================
    public void DropGem(Vector3 pos, int value)
    {
        if (value <= 0) return;
        if (gems.Count >= Balance.MaxGems)
        {
            // Muitos cristais no chão: a experiência entra num cristal que já existe.
            gems[Random.Range(0, gems.Count)].value += value;
            return;
        }
        bool big = value >= 5;
        Stack<Gem> pool = big ? gemPoolBig : gemPoolSmall;
        Gem g;
        if (pool.Count > 0) g = pool.Pop();
        else
        {
            g = new Gem();
            g.t = Instantiate(big ? gemBigPrefab : gemSmallPrefab, gemRoot).transform;
            g.big = big;
        }
        g.value = value;
        g.pulled = false;
        g.speed = Balance.GemMagnetSpeed;
        g.t.position = new Vector3(pos.x, 0f, pos.z);
        g.t.gameObject.SetActive(true);
        gems.Add(g);
    }

    /// <summary>Cristal de experiência mais próximo dentro do alcance (usado pelo robô do teste de balanceamento).</summary>
    public bool NearestGem(Vector3 pos, float range, out Vector3 gemPos)
    {
        gemPos = Vector3.zero;
        float best = range * range;
        bool found = false;
        foreach (Gem g in gems)
        {
            Vector3 d = g.t.position - pos;
            d.y = 0f;
            if (d.sqrMagnitude < best) { best = d.sqrMagnitude; gemPos = g.t.position; found = true; }
        }
        return found;
    }

    /// <summary>Puxa todos os cristais do chão (usado pelo teste automático).</summary>
    public void PullAllGems()
    {
        foreach (Gem g in gems) g.pulled = true;
    }

    void UpdateGems(float dt, Vector3 pp)
    {
        float magnet = weapons != null ? weapons.MagnetRadius : Balance.GemMagnetRadius;
        SurvivalDirector director = SurvivalDirector.Instance;
        for (int i = gems.Count - 1; i >= 0; i--)
        {
            Gem g = gems[i];
            Vector3 pos = g.t.position;
            Vector3 d = pp - pos;
            d.y = 0f;
            float dist = d.magnitude;

            if (!g.pulled && dist < magnet) g.pulled = true;
            if (g.pulled)
            {
                g.speed += 25f * dt;   // acelera: nunca fica para trás do jogador correndo
                pos += d.normalized * Mathf.Min(dist, g.speed * dt);
                g.t.position = pos;
                dist = (pp - pos).magnitude;
            }

            if (dist < Balance.GemPickupRadius)
            {
                if (director != null) director.AddXp(g.value);
                AudioManager.PlayLimited(Sfx.Gem, 0.35f, 0.04f);
                g.t.gameObject.SetActive(false);
                (g.big ? gemPoolBig : gemPoolSmall).Push(g);
                gems[i] = gems[gems.Count - 1];
                gems.RemoveAt(gems.Count - 1);
                continue;
            }
            g.t.Rotate(0f, 120f * dt, 0f);
        }
    }

    /// <summary>Teste de desempenho: enche a arena com inimigos em volta do jogador.</summary>
    public void FillForTest(int count)
    {
        for (int i = 0; i < count && Active.Count < Balance.MaxEnemies; i++)
        {
            EnemyKind kind = i % 10 == 0 ? EnemyKind.Brute : i % 3 == 0 ? EnemyKind.Runner : EnemyKind.Crawler;
            SpawnAroundPlayer(kind, 4f, Balance.SpawnDistanceMax, 1000f);   // vida enorme: não morrem durante a medição
        }
    }
}
