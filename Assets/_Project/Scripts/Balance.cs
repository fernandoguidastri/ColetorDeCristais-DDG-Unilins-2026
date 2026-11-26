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

    // ---------------- Coletáveis ----------------
    public const float HealthPackHeal = 25f;

    // ---------------- Vigia (inimigo de patrulha) ----------------
    public const float GuardPatrolSpeed = 2f;
    public const float GuardChaseSpeed = 3.4f;
    public const float GuardDetectRadius = 6f;
    public const float GuardLoseRadius = 9f;
    public const float GuardHitRadius = 1.2f;
    public const float GuardDamage = 20f;

    public const float EnemyGraceTime = 2.5f;       // inimigos não enxergam o jogador no início da fase
    public const float EnemyAttackCooldown = 1.3f;  // tempo recuando depois de acertar o jogador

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
