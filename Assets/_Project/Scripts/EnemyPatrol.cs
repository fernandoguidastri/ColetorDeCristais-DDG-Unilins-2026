using UnityEngine;

/// <summary>
/// Inimigo: patrulha entre pontos e persegue o jogador quando ele chega perto.
/// Controla o parâmetro bool "Chasing" do Animator (estados Patrol e Chase).
/// Refinamentos: tempo de graça no início da partida, desvio de paredes e pilares
/// e recuo depois de acertar o jogador (para o combate ser mais justo).
/// </summary>
public class EnemyPatrol : MonoBehaviour
{
    // Velocidades, raios, dano, carência e recuo ficam em Balance.cs.
    public Vector3[] waypoints;
    public float turnSpeed = 8f;
    public Animator animator;
    public float bodyRadius = 0.6f;       // usado para não atravessar paredes e pilares

    static float patrolSpeed { get { return Balance.GuardPatrolSpeed; } }
    static float chaseSpeed { get { return Balance.GuardChaseSpeed; } }
    static float detectRadius { get { return Balance.GuardDetectRadius; } }
    static float loseRadius { get { return Balance.GuardLoseRadius; } }
    static float hitRadius { get { return Balance.GuardHitRadius; } }
    static float damage { get { return Balance.GuardDamage; } }
    static float graceTime { get { return Balance.EnemyGraceTime; } }       // não enxerga o jogador nos primeiros segundos
    static float attackCooldown { get { return Balance.EnemyAttackCooldown; } } // recua depois de acertar o jogador

    Transform player;
    Health playerHealth;
    int waypointIndex;
    bool chasing;
    float spawnTime;
    float cooldownTimer;

    static readonly int ChasingHash = Animator.StringToHash("Chasing");

    void Start()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();

        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<Health>();
        }

        if (waypoints != null && waypoints.Length > 0)
        {
            transform.position = waypoints[0];
            waypointIndex = waypoints.Length > 1 ? 1 : 0;
        }

        spawnTime = Time.time;
    }

    void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        // Fase terminada (vitória ou derrota): o inimigo para onde está.
        GameManager gm = GameManager.Instance;
        if (gm != null && gm.Ended)
        {
            if (chasing && animator != null) animator.SetBool(ChasingHash, false);
            chasing = false;
            return;
        }

        float distToPlayer = float.MaxValue;
        bool playerAlive = player != null && playerHealth != null && !playerHealth.IsDead;
        bool inGrace = Time.time - spawnTime < graceTime;

        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        if (playerAlive)
        {
            Vector3 flat = player.position - transform.position;
            flat.y = 0f;
            distToPlayer = flat.magnitude;

            if (!chasing && !inGrace && distToPlayer < detectRadius)
            {
                chasing = true;
                AudioManager.Play(Sfx.Alert, 0.7f);
                GameEvents.RaiseEnemyAlerted(transform.position);
            }
            else if (chasing && distToPlayer > loseRadius)
            {
                chasing = false;
            }
        }
        else
        {
            chasing = false;
        }

        if (animator != null) animator.SetBool(ChasingHash, chasing);

        Vector3 targetPos;
        float speed;
        if (cooldownTimer > 0f && playerAlive)
        {
            // Recua um pouco depois de acertar o jogador.
            Vector3 away = transform.position - player.position;
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f) away = -transform.forward;
            targetPos = transform.position + away.normalized * 3f;
            speed = patrolSpeed;
        }
        else if (chasing)
        {
            targetPos = player.position;
            speed = chaseSpeed;
        }
        else
        {
            targetPos = waypoints[waypointIndex];
            speed = patrolSpeed;
        }
        targetPos.y = transform.position.y;

        Vector3 toTarget = targetPos - transform.position;
        if (toTarget.sqrMagnitude > 0.0025f)
        {
            Vector3 current = transform.position;
            Vector3 newPos = Vector3.MoveTowards(current, targetPos, speed * Time.deltaTime);

            if (!Blocked(newPos))
            {
                transform.position = newPos;
            }
            else
            {
                // Tenta deslizar ao longo da parede/pilar.
                Vector3 slideX = new Vector3(newPos.x, current.y, current.z);
                Vector3 slideZ = new Vector3(current.x, current.y, newPos.z);
                if (!Blocked(slideX)) transform.position = slideX;
                else if (!Blocked(slideZ)) transform.position = slideZ;
            }

            Quaternion look = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
        }

        if (!chasing && cooldownTimer <= 0f && toTarget.sqrMagnitude < 0.25f)
        {
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
        }

        if (playerAlive && cooldownTimer <= 0f && distToPlayer < hitRadius)
        {
            if (playerHealth.TakeDamage(damage)) cooldownTimer = attackCooldown;
        }
    }

    /// <summary>True se o corpo do inimigo ficaria dentro de uma parede ou pilar (ignora o jogador e gatilhos).</summary>
    bool Blocked(Vector3 position)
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
