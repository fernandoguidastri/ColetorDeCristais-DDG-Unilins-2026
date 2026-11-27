using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Base de todos os inimigos: estados, visão (cone + raio bloqueado por paredes), movimento com desvio
/// de paredes, dano ao encostar, recuo depois de acertar, atordoamento pelo pulso e reação ao barulho.
/// Cada tipo de inimigo herda desta classe e decide o que fazer em Think().
///
/// Olhos e cone mudam de cor conforme o estado: verde na patrulha, amarelo na suspeita/procura,
/// vermelho na perseguição e azul quando atordoado ("furtividade legível").
/// </summary>
public abstract class EnemyBase : MonoBehaviour
{
    /// <summary>Todos os inimigos da cena (usado pelo pulso e pelo indicador de perigo do HUD).</summary>
    public static readonly List<EnemyBase> All = new List<EnemyBase>();

    public enum State { Idle, Patrol, Suspicious, Chase, Search, Return, Stunned }

    [Header("Referências (preenchidas pelo construtor)")]
    public Animator animator;
    public Transform model;          // parte visual (balança quando atordoado)
    public Renderer[] eyes;
    public EnemyIcon icon;           // "?", "!" e estrelas acima da cabeça
    public VisionCone cone;          // cone de visão desenhado no chão (opcional)
    public float bodyRadius = 0.6f;  // usado para não atravessar paredes e portas
    public float turnSpeed = 8f;

    public State CurrentState { get; private set; }
    public bool IsChasing { get { return CurrentState == State.Chase; } }
    public bool IsStunned { get { return CurrentState == State.Stunned; } }
    public virtual bool CanBeStunned { get { return true; } }

    protected Transform player;
    protected Health playerHealth;
    protected float cooldownTimer;   // > 0: recuando depois de acertar o jogador
    protected float stateTime;       // segundos no estado atual

    float spawnTime;
    float stunUntil;
    MaterialPropertyBlock eyeBlock;

    static readonly int ChasingHash = Animator.StringToHash("Chasing");
    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    public static readonly Color ColorCalm = new Color(0.35f, 1f, 0.45f);
    public static readonly Color ColorAlert = new Color(1f, 0.82f, 0.2f);
    public static readonly Color ColorChase = new Color(1f, 0.15f, 0.1f);
    public static readonly Color ColorStun = new Color(0.35f, 0.65f, 1f);

    protected bool InGrace { get { return Time.time - spawnTime < Balance.EnemyGraceTime; } }
    protected bool PlayerAlive { get { return player != null && playerHealth != null && !playerHealth.IsDead; } }
    protected bool Retreating { get { return cooldownTimer > 0f && PlayerAlive; } }

    protected virtual void Awake()
    {
        All.Add(this);
        GameEvents.Noise += OnNoise;
        if (animator == null) animator = GetComponentInChildren<Animator>();
        eyeBlock = new MaterialPropertyBlock();
    }

    protected virtual void OnDestroy()
    {
        All.Remove(this);
        GameEvents.Noise -= OnNoise;
    }

    protected virtual void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<Health>();
        }
        spawnTime = Time.time;
    }

    void Update()
    {
        // Fase terminada (vitória ou derrota): o inimigo para onde está.
        GameManager gm = GameManager.Instance;
        if (gm != null && gm.Ended)
        {
            if (animator != null && animator.enabled) animator.SetBool(ChasingHash, false);
            return;
        }

        stateTime += Time.deltaTime;
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        if (CurrentState == State.Stunned)
        {
            if (model != null) model.localRotation = Quaternion.Euler(0f, 0f, 14f * Mathf.Sin(Time.time * 9f));
            if (Time.time < stunUntil) return;
            if (animator != null) animator.enabled = true;
            if (model != null) model.localRotation = Quaternion.identity;
            OnStunEnded();
            return;
        }

        Think();
        if (animator != null) animator.SetBool(ChasingHash, IsChasing);

        // Encostou no jogador: dano e recuo.
        if (PlayerAlive && cooldownTimer <= 0f && FlatDistanceTo(player.position) < HitRadius)
        {
            if (playerHealth.TakeDamage(Damage))
            {
                cooldownTimer = Balance.EnemyAttackCooldown;
                OnHitPlayer();
            }
        }
    }

    // ------------------------------------------------------------------
    //  O que cada tipo de inimigo define
    // ------------------------------------------------------------------
    protected abstract void Think();
    protected abstract float Damage { get; }
    protected virtual float HitRadius { get { return Balance.GuardHitRadius; } }
    protected virtual void OnHitPlayer() { }
    protected virtual void OnStunEnded() { SetState(State.Search); }
    /// <summary>Ouviu um barulho dentro do raio (já descontada a carência do início).</summary>
    protected virtual void OnHeardNoise(Vector3 position) { }

    // ------------------------------------------------------------------
    //  Estados
    // ------------------------------------------------------------------
    protected void SetState(State s)
    {
        CurrentState = s;
        stateTime = 0f;

        Color c;
        switch (s)
        {
            case State.Suspicious:
            case State.Search: c = ColorAlert; break;
            case State.Chase: c = ColorChase; break;
            case State.Stunned: c = ColorStun; break;
            default: c = ColorCalm; break;
        }
        SetEyeColor(c);

        if (cone != null)
        {
            cone.gameObject.SetActive(s != State.Stunned);
            cone.SetColor(c);
        }

        if (icon != null)
        {
            switch (s)
            {
                case State.Suspicious:
                case State.Search: icon.Show("?", ColorAlert); break;
                case State.Chase: icon.Show("!", ColorChase); break;
                case State.Stunned: icon.Show("★", ColorStun); break;
                default: icon.Hide(); break;
            }
        }
        OnStateChanged(s);
    }

    /// <summary>Depois das cores e do ícone padrão: cada inimigo pode personalizar (ex.: caçador dormindo).</summary>
    protected virtual void OnStateChanged(State s) { }

    /// <summary>Atordoa o inimigo (pulso de cristal): ele para, fica azul e balança.</summary>
    public void Stun(float seconds)
    {
        if (!CanBeStunned) return;
        stunUntil = Time.time + seconds;
        cooldownTimer = 0f;
        if (CurrentState != State.Stunned)
        {
            SetState(State.Stunned);
            if (animator != null) animator.enabled = false;
        }
    }

    void OnNoise(Vector3 position, float radius)
    {
        if (InGrace || CurrentState == State.Stunned || !PlayerAlive) return;
        if (FlatDistanceTo(position) > radius) return;
        OnHeardNoise(position);
    }

    protected void SetEyeColor(Color c)
    {
        if (eyes == null) return;
        eyeBlock.SetColor(BaseColorId, c);
        eyeBlock.SetColor(EmissionId, c * 3f);
        foreach (Renderer r in eyes) if (r != null) r.SetPropertyBlock(eyeBlock);
    }

    // ------------------------------------------------------------------
    //  Visão
    // ------------------------------------------------------------------
    /// <summary>
    /// True se o jogador está dentro do cone (distância e ângulo) e nada bloqueia a linha de visão.
    /// Colado no inimigo (GuardCloseSense) ele percebe o jogador mesmo de costas.
    /// </summary>
    protected bool CanSeePlayer(float range, float angle)
    {
        if (!PlayerAlive || InGrace) return false;
        Vector3 to = player.position - transform.position;
        to.y = 0f;
        float dist = to.magnitude;
        if (dist > range) return false;
        if (dist > Balance.GuardCloseSense && Vector3.Angle(transform.forward, to) > angle * 0.5f) return false;
        return HasLineOfSight();
    }

    protected bool HasLineOfSight()
    {
        Vector3 eye = transform.position + Vector3.up * 1f;
        Vector3 target = player.position + Vector3.up * 1f;
        Vector3 dir = target - eye;
        RaycastHit hit;
        if (!Physics.Raycast(eye, dir.normalized, out hit, dir.magnitude, ~0, QueryTriggerInteraction.Ignore)) return true;
        return hit.collider.CompareTag("Player");
    }

    // ------------------------------------------------------------------
    //  Movimento
    // ------------------------------------------------------------------
    protected float FlatDistanceTo(Vector3 p)
    {
        Vector3 d = p - transform.position;
        d.y = 0f;
        return d.magnitude;
    }

    /// <summary>Anda até o ponto, deslizando nas paredes. Devolve true quando chegou.</summary>
    protected bool MoveTowards(Vector3 target, float speed, float arriveDistance = 0.4f)
    {
        target.y = transform.position.y;
        Vector3 toTarget = target - transform.position;
        if (toTarget.magnitude <= arriveDistance) return true;

        Vector3 current = transform.position;
        Vector3 newPos = Vector3.MoveTowards(current, target, speed * Time.deltaTime);
        if (!Blocked(newPos)) transform.position = newPos;
        else
        {
            Vector3 slideX = new Vector3(newPos.x, current.y, current.z);
            Vector3 slideZ = new Vector3(current.x, current.y, newPos.z);
            if (!Blocked(slideX)) transform.position = slideX;
            else if (!Blocked(slideZ)) transform.position = slideZ;
        }
        FaceTowards(target);
        return false;
    }

    protected void FaceTowards(Vector3 target)
    {
        Vector3 d = target - transform.position;
        d.y = 0f;
        if (d.sqrMagnitude < 0.0001f) return;
        Quaternion look = Quaternion.LookRotation(d.normalized, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
    }

    /// <summary>Recua para longe do jogador depois de acertá-lo (combate mais justo).</summary>
    protected void Retreat(float speed)
    {
        Vector3 away = transform.position - player.position;
        away.y = 0f;
        if (away.sqrMagnitude < 0.01f) away = -transform.forward;
        Vector3 target = transform.position + away.normalized * 3f;
        Vector3 keepFacing = transform.forward;
        MoveTowards(target, speed, 0.05f);
        transform.rotation = Quaternion.LookRotation(keepFacing, Vector3.up);   // recua de frente para o jogador
    }

    /// <summary>True se o corpo ficaria dentro de uma parede ou porta fechada (ignora o jogador e gatilhos).</summary>
    protected bool Blocked(Vector3 position)
    {
        Collider[] found = Physics.OverlapSphere(position + Vector3.up * 0.9f, bodyRadius, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < found.Length; i++)
        {
            Collider c = found[i];
            if (c.CompareTag("Player")) continue;
            if (c.transform.IsChildOf(transform)) continue;
            return true;
        }
        return false;
    }
}
