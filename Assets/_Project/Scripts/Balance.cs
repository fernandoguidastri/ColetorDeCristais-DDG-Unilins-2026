/// <summary>
/// Todos os números de ajuste do jogo (balanceamento) num só lugar.
/// Para deixar o jogo mais fácil ou mais difícil, mude os valores aqui e volte ao Unity:
/// os scripts leem estas constantes diretamente, então basta recompilar (não precisa rodar o construtor).
/// Exceção: os valores marcados com [construtor] só mudam depois de rodar o construtor de novo.
/// </summary>
public static class Balance
{
    // ---------------- Jogador ----------------
    public const float PlayerMaxHealth = 100f;
    public const float PlayerInvulnerableTime = 1f;   // segundos sem levar dano depois de um golpe
    public const float WalkSpeed = 5f;
    public const float SprintSpeed = 8f;
    public const float TurnSpeed = 12f;
    public const float Gravity = -20f;

    public const float MaxEnergy = 100f;
    public const float EnergyDrain = 30f;        // por segundo correndo
    public const float EnergyRegen = 20f;        // por segundo andando ou parado
    public const float EnergyRegenDelay = 0.8f;  // espera antes de começar a recuperar
    public const float ExhaustRecover = 25f;     // energia mínima para voltar a correr depois de esgotar

    // Dash (Espaço): ~6 m em 0,2 s, invulnerável durante o movimento.
    public const float DashDistance = 6f;
    public const float DashDuration = 0.2f;
    public const float DashCost = 30f;           // energia
    public const float DashCooldown = 0.8f;      // segundos entre dois dashes

    // Pulso de cristal (Q): atordoa os inimigos por perto.
    public const float PulseRadius = 5f;
    public const float PulseStunTime = 3f;
    public const int PulseStartCharges = 1;
    public const int PulseMaxCharges = 3;
    public const int CrystalsPerCharge = 4;      // a cada 4 cristais, +1 carga

    // Barulho: inimigos que ouvem vão investigar (andar não faz barulho).
    public const float NoiseSprintRadius = 6f;
    public const float NoiseDashRadius = 8f;
    public const float NoiseInterval = 0.3f;     // de quanto em quanto tempo a corrida "avisa" o barulho

    // ---------------- Coletáveis ----------------
    public const float HealthPackHeal = 25f;

    // ---------------- Vigia (inimigo de patrulha) ----------------
    public const float GuardPatrolSpeed = 2f;
    public const float GuardChaseSpeed = 3.6f;
    public const float GuardSearchSpeed = 2.6f;
    public const float GuardViewDistance = 9f;    // alcance do cone de visão
    public const float GuardViewAngle = 60f;      // abertura total do cone (graus)
    public const float GuardCloseSense = 1.6f;    // percebe o jogador colado nele, mesmo de costas
    public const float GuardSuspicionTime = 0.6f; // "?" antes do "!" (vendo o jogador o tempo todo)
    public const float GuardInstantSpot = 3.5f;   // mais perto que isso dentro do cone: "!" na hora
    public const float GuardLoseSightTime = 1.5f; // sem ver o jogador por esse tempo: vai procurar
    public const float GuardSearchTime = 2.5f;    // tempo olhando em volta no último ponto visto
    public const float GuardHitRadius = 1.2f;
    public const float GuardDamage = 20f;

    public const float EnemyGraceTime = 2.5f;       // inimigos não enxergam o jogador no início da fase
    public const float EnemyAttackCooldown = 1.3f;  // tempo recuando depois de acertar o jogador

    // ---------------- Caçador (dorme até ouvir ou perceber o jogador) ----------------
    public const float HunterSenseRadius = 5f;    // percebe o jogador por perto (círculo desenhado no chão)
    public const float HunterWakeTime = 0.5f;     // "!" parado antes de sair correndo (dá tempo de reagir)
    public const float HunterChaseSpeed = 5f;     // mais rápido que andar (5 = empata), mais lento que correr (8)
    public const float HunterWalkSpeed = 2.5f;    // indo investigar barulho ou voltando para a toca
    public const float HunterChaseSight = 14f;    // durante a perseguição, enxerga longe (sem cone)
    public const float HunterGiveUpTime = 4f;     // desiste depois de 4 s sem ver o jogador
    public const float HunterHitRadius = 1.3f;
    public const float HunterDamage = 25f;

    // ---------------- Lasers ----------------
    public const float LaserOnTime = 2f;          // feixe ligado
    public const float LaserOffTime = 1.6f;       // feixe desligado (inclui o aviso)
    public const float LaserWarnTime = 0.5f;      // pisca fininho antes de ligar
    public const float LaserDamage = 20f;
    public const float LaserHitWidth = 0.45f;     // distância do feixe que já machuca
    public const float LaserPhaseStep = 0.6f;     // [construtor] defasagem entre lasers diferentes

    // ---------------- Portas e alavancas ----------------
    public const float LeverRadius = 1.8f;      // distância para puxar a alavanca com E
    public const float DoorOpenTime = 0.7f;     // segundos para a porta descer

    // ---------------- Espinhos ----------------
    public const float SpikeHiddenTime = 2f;
    public const float SpikeWarningTime = 0.8f;
    public const float SpikeActiveTime = 1.2f;
    public const float SpikeDamage = 15f;
    public const float SpikeNeighborDelay = 0.35f;  // [construtor] defasagem entre espinhos vizinhos (efeito "onda")

    // ---------------- Fases ----------------
    public const float CellSize = 2f;       // [construtor] tamanho de uma célula do mapa em metros
    public const float WallHeight = 2.2f;   // [construtor] altura das paredes (baixa, para a câmera enxergar o jogador)
    public const float EndDelay = 1.3f;     // espera entre o fim da fase e a tela de resultado

    // =====================================================================
    //  MODO SOBREVIVÊNCIA (arena)
    //  A duração e as metas das estrelas vêm do arquivo Levels/Arena01.txt.
    // =====================================================================

    // ---------------- Horda: quantos inimigos e quando ----------------
    public const int MaxEnemies = 260;              // inimigos vivos ao mesmo tempo (limite de desempenho)
    // Teste do aluno (29/11): morreu antes dos 5 min. Valores suavizados; o antigo está no comentário.
    public const float SpawnRateStart = 1.0f;       // inimigos por segundo no início (era 1,2)
    public const float SpawnRatePerMinute = 0.65f;  // + inimigos por segundo a cada minuto (era 0,9 → 0,8)
    public const float MaxAliveStart = 40f;         // limite de vivos no início... (era 45)
    public const float MaxAlivePerMinute = 18f;     // ... + a cada minuto, até MaxEnemies (era 22)
    public const float EnemyHealthPerMinute = 0.12f;// +12% de vida dos inimigos a cada minuto (era 15%)
    public const float SpawnDistanceMin = 17f;      // nascem fora da tela, entre estas distâncias do jogador
    public const float SpawnDistanceMax = 23f;
    public const float RecycleDistance = 36f;       // inimigo que ficou muito para trás reaparece perto do jogador
    public const float RunnerStartTime = 100f;      // corredores começam a aparecer, em segundos (era 75)
    public const float BruteStartTime = 210f;       // brutamontes começam a aparecer (era 170)
    public const float BossTime = 300f;             // o Guardião aparece no meio da partida
    public const int PortalBosses = 2;              // Guardiões que aparecem quando o portal abre
    public const float SiegeInterval = 60f;         // a cada minuto, um "cerco" de inimigos em volta do jogador
    public const int SiegeBaseCount = 10;           // (era 12)
    public const int SiegeCountPerMinute = 2;       // (era 3)
    public const float SiegeRadius = 12f;
    public const float FinalSpawnMultiplier = 1.6f; // depois que o portal abre, a horda aperta

    // ---------------- Tipos de inimigo da horda ----------------
    // Na ordem do enum EnemyKind: Rastejante, Corredor, Brutamontes, Guardião (chefe).
    public static readonly float[] EnemyHealth = { 12f, 16f, 90f, 1400f };
    public static readonly float[] EnemySpeed = { 2.6f, 4.3f, 1.9f, 2.4f };   // o jogador anda a 5 e corre a 8
    public static readonly float[] EnemyDamage = { 6f, 8f, 15f, 22f };        // dano ao encostar (era 8, 10, 18, 30)
    public static readonly float[] EnemyRadius = { 0.45f, 0.5f, 0.9f, 1.6f }; // tamanho do corpo (metros)
    public static readonly int[] EnemyXp = { 1, 2, 6, 40 };                   // experiência do cristal que deixam
    public static readonly float[] EnemyKnockbackTaken = { 1f, 1f, 0.35f, 0.08f }; // quanto são empurrados pelos golpes
    public const float SeparationStrength = 5f;     // força que afasta inimigos encostados (evita "pilhas")
    public const float KnockbackDecay = 30f;        // quão rápido o empurrão perde força (m/s por segundo)
    public const float HealthPackDropChance = 0.008f;      // chance de um kit de vida cair de um inimigo comum (era 0,4%)
    public const float BruteHealthPackDropChance = 0.08f;  // (era 5%)

    // ---------------- Experiência e níveis ----------------
    public const int MapCrystalXp = 8;              // cristais 'C' espalhados pela arena
    public const float GemPickupRadius = 0.9f;      // encostou no cristal: coletou
    public const float GemMagnetRadius = 3.2f;      // cristais dentro deste raio voam até o jogador (29/11: era 2,6)
    public const float GemMagnetSpeed = 9f;         // velocidade inicial do voo (acelera depois)
    public const int MaxGems = 350;                 // acima disso, a experiência entra num cristal já existente

    /// <summary>Experiência para passar do nível atual ao próximo (cresce a cada nível).</summary>
    public static int XpToNext(int level)
    {
        int n = level - 1;
        return 4 + 4 * n + (int)(0.25f * n * n);   // níveis mais rápidos (era 5 + 5n + 0,35n²)
    }

    // ---------------- Armas automáticas ----------------
    public const int UpgradeMaxLevel = 5;           // nível máximo de cada arma e melhoria
    public const float HealOptionAmount = 30f;      // opção "Cura" quando tudo já está no máximo

    // Estilhaço de Cristal (arma inicial): atira no inimigo mais próximo.
    public const float ShardCooldown = 0.8f;        // 29/11: era 1,0 (o começo matava pouco)
    public const float ShardDamage = 12f;           // 29/11: era 10
    public const float ShardSpeed = 20f;
    public const float ShardRange = 15f;            // só mira em inimigos dentro deste alcance
    public const float ShardLifetime = 1.1f;
    public const float ShardHitRadius = 0.45f;
    public const float ShardKnockback = 3f;
    public const float ShardSpread = 9f;            // graus entre estilhaços do mesmo disparo

    // Órbita de Cristais: cristais girando em volta do jogador.
    public const float OrbitRadius = 2.3f;
    public const float OrbitSpeed = 170f;           // graus por segundo
    public const float OrbitDamage = 9f;
    public const float OrbitHitInterval = 0.45f;    // o mesmo inimigo só leva outro golpe da órbita depois disso
    public const float OrbitHitRadius = 0.55f;
    public const float OrbitKnockback = 5f;

    // Onda de Choque: anel em volta do jogador que fere e empurra.
    public const float NovaCooldown = 3f;
    public const float NovaRadius = 3.6f;
    public const float NovaDamage = 14f;
    public const float NovaKnockback = 10f;

    // Raio de Cristal: atravessa todos os inimigos numa linha.
    public const float BeamCooldown = 2.4f;
    public const float BeamDamage = 24f;
    public const float BeamLength = 12f;
    public const float BeamWidth = 1.2f;
    public const float BeamKnockback = 2f;

    // Melhorias passivas (por nível).
    public const float VigorHealth = 20f;           // +vida máxima (e recupera o mesmo tanto)
    public const float BootsSpeed = 0.08f;          // +8% de velocidade
    public const float MagnetBonus = 0.35f;         // +35% no raio que puxa cristais
    public const float PowerBonus = 0.12f;          // +12% de dano em todas as armas
    public const float HasteBonus = 0.08f;          // -8% no tempo entre disparos

    // Pulso de cristal (Q) na arena: além de atordoar, fere e empurra. Cada nível novo dá +1 carga.
    public const float PulseDamage = 40f;
    public const float PulseKnockback = 12f;

    // Câmera da arena: um pouco mais alta que nas fases, para enxergar a horda chegando.
    public const float ArenaCameraHeight = 17f;     // [construtor]
    public const float ArenaCameraBack = 10.5f;     // [construtor]
}
