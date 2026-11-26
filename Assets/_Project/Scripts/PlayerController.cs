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

    public float Energy { get; private set; }
    public float EnergyNormalized { get { return Energy / Balance.MaxEnergy; } }
    public bool Exhausted { get; private set; }
    public bool InputEnabled = true;

    CharacterController cc;
    Health health;
    Renderer[] renderers;
    float verticalVelocity;
    float lastSprintTime = -999f;
    float blinkUntil = -1f;
    bool renderersVisible = true;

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
        Vector2 input = InputEnabled ? GameInput.Move : Vector2.zero;
        Vector3 dir = new Vector3(input.x, 0f, input.y);
        if (dir.sqrMagnitude > 1f) dir.Normalize();
        bool moving = dir.sqrMagnitude > 0.01f;

        // --- Energia / corrida ---
        bool wantSprint = InputEnabled && GameInput.SprintHeld && moving;
        bool sprinting = wantSprint && !Exhausted && Energy > 0f;

        if (sprinting)
        {
            Energy -= Balance.EnergyDrain * Time.deltaTime;
            lastSprintTime = Time.time;
            if (Energy <= 0f)
            {
                Energy = 0f;
                Exhausted = true;
            }
        }
        else if (Time.time - lastSprintTime > Balance.EnergyRegenDelay)
        {
            Energy = Mathf.Min(Balance.MaxEnergy, Energy + Balance.EnergyRegen * Time.deltaTime);
            if (Exhausted && Energy >= Balance.ExhaustRecover) Exhausted = false;
        }

        // --- Movimento ---
        float speed = sprinting ? Balance.SprintSpeed : Balance.WalkSpeed;
        Vector3 velocity = dir * speed;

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
