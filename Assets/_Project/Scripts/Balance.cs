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
}
