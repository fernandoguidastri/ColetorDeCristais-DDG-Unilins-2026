using UnityEngine;

/// <summary>
/// Controle do jogador: movimentação (CharacterController), corrida com barra de energia
/// e controle do Animator (parâmetros Speed e Hit).
/// Ao levar dano: animação Hit, som, tremor de câmera, partículas e piscar durante a invulnerabilidade.
/// </summary>
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Health))]
public class PlayerController : MonoBehaviour
{
    // Velocidades, energia etc. ficam em Balance.cs.

    [Header("Referências")]
    public Animator animator;
    public GameObject hitEffect;         // partículas ao levar dano
    public ParticleSystem dashTrail;     // rastro de faíscas durante o dash

    public float Energy { get; private set; }
    public float EnergyNormalized { get { return Energy / Balance.MaxEnergy; } }
    public bool Exhausted { get; private set; }
    public bool IsDashing { get { return dashTimer > 0f; } }
    public bool InputEnabled = true;
    /// <summary>Multiplica a velocidade de andar e correr (melhoria "Botas Leves" do Modo Sobrevivência).</summary>
    [System.NonSerialized] public float SpeedMultiplier = 1f;
    /// <summary>Só o teste de balanceamento (BalanceTest) usa: o "robô" controla o movimento no lugar do teclado.</summary>
    [System.NonSerialized] public bool BotControlled;
    [System.NonSerialized] public Vector2 BotMove;
    [System.NonSerialized] public bool BotSprint;

    CharacterController cc;
    Health health;
    Renderer[] renderers;
    float verticalVelocity;
    float lastSprintTime = -999f;
    float blinkUntil = -1f;
    bool renderersVisible = true;

    float dashTimer;                     // > 0 enquanto o dash acontece
    float lastDashTime = -999f;
    Vector3 dashDir;
    float nextNoiseTime;

    static readonly int SpeedHash = Animator.StringToHash("Speed");
    static readonly int HitHash = Animator.StringToHash("Hit");

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        health = GetComponent<Health>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        renderers = GetComponentsInChildren<Renderer>();
        Energy = Balance.MaxEnergy;
    }

    void OnEnable()
    {
        if (health == null) health = GetComponent<Health>();
        health.Damaged += OnDamaged;
    }

    void OnDisable()
    {
        if (health != null) health.Damaged -= OnDamaged;
    }

    void OnDamaged(float amount)
    {
        if (animator != null) animator.SetTrigger(HitHash);

        AudioManager.Play(Sfx.Hurt);
        if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.3f, 0.3f);

        if (hitEffect != null)
        {
            GameObject fx = Instantiate(hitEffect, transform.position + Vector3.up * 1.1f, Quaternion.identity);
            Destroy(fx, 3f);
        }

        blinkUntil = Time.time + health.InvulnerableTime;
    }

    void Update()
    {
        // Com o jogo pausado (timeScale 0) nenhuma tecla de ação pode valer.
        bool canAct = InputEnabled && Time.timeScale > 0f;
        Vector2 input = !canAct ? Vector2.zero : BotControlled ? BotMove : GameInput.Move;
        Vector3 dir = new Vector3(input.x, 0f, input.y);
        if (dir.sqrMagnitude > 1f) dir.Normalize();
        bool moving = dir.sqrMagnitude > 0.01f;

        // --- Dash ---
        if (canAct && !BotControlled && GameInput.DashPressed) TryDash(moving ? dir : transform.forward);

        // --- Energia / corrida ---
        bool wantSprint = canAct && (BotControlled ? BotSprint : GameInput.SprintHeld) && moving;
        bool sprinting = wantSprint && !Exhausted && Energy > 0f && !IsDashing;

        if (sprinting)
        {
            Energy -= Balance.EnergyDrain * Time.deltaTime;
            lastSprintTime = Time.time;
            if (Energy <= 0f)
            {
                Energy = 0f;
                Exhausted = true;
            }
            // Correr faz barulho (avisado algumas vezes por segundo, não a cada quadro).
            if (Time.time >= nextNoiseTime)
            {
                nextNoiseTime = Time.time + Balance.NoiseInterval;
                GameEvents.RaiseNoise(transform.position, Balance.NoiseSprintRadius);
            }
        }
        else if (Time.time - lastSprintTime > Balance.EnergyRegenDelay)
        {
            Energy = Mathf.Min(Balance.MaxEnergy, Energy + Balance.EnergyRegen * Time.deltaTime);
            if (Exhausted && Energy >= Balance.ExhaustRecover) Exhausted = false;
        }

        // --- Movimento ---
        float speed = (sprinting ? Balance.SprintSpeed : Balance.WalkSpeed) * SpeedMultiplier;
        Vector3 velocity = dir * speed;
        if (IsDashing)
        {
            dashTimer -= Time.deltaTime;
            velocity = dashDir * (Balance.DashDistance / Balance.DashDuration);
            dir = dashDir;
            moving = true;
            sprinting = true;
            if (dashTimer <= 0f && dashTrail != null) dashTrail.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        if (cc.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += Balance.Gravity * Time.deltaTime;
        velocity.y = verticalVelocity;

        cc.Move(velocity * Time.deltaTime);

        if (moving)
        {
            Quaternion target = Quaternion.LookRotation(dir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, Balance.TurnSpeed * Time.deltaTime);
        }

        // --- Animator: 0 = Idle, 0.5 = Walk, 1 = Run ---
        if (animator != null)
        {
            float animTarget = !moving ? 0f : (sprinting ? 1f : 0.5f);
            animator.SetFloat(SpeedHash, animTarget, 0.1f, Time.deltaTime);
        }

        UpdateBlink();
    }

    /// <summary>Dash: avança rápido na direção indicada, gasta energia e fica invulnerável durante o movimento.</summary>
    public bool TryDash(Vector3 direction)
    {
        if (IsDashing || Time.time - lastDashTime < Balance.DashCooldown) return false;
        if (Energy < Balance.DashCost)
        {
            GameManager gm = GameManager.Instance;
            if (gm != null && gm.hud != null) gm.hud.Announce("Energia insuficiente para o dash");
            return false;
        }

        Energy -= Balance.DashCost;
        lastSprintTime = Time.time;              // a energia espera um pouco antes de recuperar
        lastDashTime = Time.time;
        dashTimer = Balance.DashDuration;
        direction.y = 0f;
        dashDir = direction.sqrMagnitude > 0.001f ? direction.normalized : transform.forward;
        transform.rotation = Quaternion.LookRotation(dashDir, Vector3.up);

        health.SetInvulnerable(Balance.DashDuration + 0.1f);
        if (dashTrail != null) dashTrail.Play(true);
        AudioManager.Play(Sfx.Dash);
        if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.12f, 0.08f);
        GameEvents.RaiseNoise(transform.position, Balance.NoiseDashRadius);
        return true;
    }

    /// <summary>Pisca o personagem enquanto ele está invulnerável depois de um golpe.</summary>
    void UpdateBlink()
    {
        bool visible = true;
        if (Time.time < blinkUntil && !health.IsDead)
        {
            visible = ((int)(Time.time * 14f) % 2) == 0;
        }

        if (visible == renderersVisible) return;
        renderersVisible = visible;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null) renderers[i].enabled = visible;
        }
    }
}
