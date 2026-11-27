using UnityEngine;

/// <summary>
/// Vigia: patrulha por pontos de rota e enxerga com um cone de visão (bloqueado por paredes e portas).
///
/// Estados:
///   Patrulha → (vê o jogador) Suspeita "?" → (continua vendo por 0,6 s, ou muito perto) Perseguição "!"
///   Perseguição → (perde o jogador de vista) Procura no último ponto visto → Retorno à rota → Patrulha
///   Barulho (correr, dash) faz o vigia ir investigar o local ("?").
///   Pulso de cristal: atordoado por 3 s, depois procura em volta.
/// Mantém a carência do início da fase e o recuo depois de acertar. Valores em Balance.
/// </summary>
public class EnemyPatrol : EnemyBase
{
    public Vector3[] waypoints;

    int waypointIndex;
    float suspicion;          // 0 a 1: chega a 1 → persegue
    float lostTimer;          // tempo sem ver o jogador durante a perseguição
    Vector3 lastSeen;         // último ponto onde viu ou ouviu o jogador
    bool reachedSearchPoint;
    float searchBaseYaw;

    protected override float Damage { get { return Balance.GuardDamage; } }

    protected override void Start()
    {
        base.Start();
        if (waypoints != null && waypoints.Length > 0)
        {
            transform.position = waypoints[0];
            waypointIndex = waypoints.Length > 1 ? 1 : 0;
        }
        SetState(State.Patrol);
    }

    protected override void Think()
    {
        bool sees = CanSeePlayer(Balance.GuardViewDistance, Balance.GuardViewAngle);
        if (sees) lastSeen = player.position;

        if (Retreating)
        {
            Retreat(Balance.GuardPatrolSpeed);
            return;
        }

        switch (CurrentState)
        {
            case State.Patrol:
                if (sees) { Notice(); break; }
                Patrol();
                break;

            case State.Return:
                if (sees) { Notice(); break; }
                if (MoveTowards(waypoints[waypointIndex], Balance.GuardPatrolSpeed)) SetState(State.Patrol);
                break;

            case State.Suspicious:
                FaceTowards(lastSeen);
                if (sees)
                {
                    suspicion += Time.deltaTime / Balance.GuardSuspicionTime;
                    if (suspicion >= 1f || FlatDistanceTo(player.position) < Balance.GuardInstantSpot) StartChase();
                }
                else if (stateTime > 1f)
                {
                    StartSearch(lastSeen);   // viu algo, mas sumiu: vai olhar
                }
                break;

            case State.Chase:
                if (!PlayerAlive) { StartReturn(); break; }
                if (sees)
                {
                    lostTimer = 0f;
                    MoveTowards(player.position, Balance.GuardChaseSpeed, 0.2f);
                }
                else
                {
                    lostTimer += Time.deltaTime;
                    bool arrived = MoveTowards(lastSeen, Balance.GuardChaseSpeed);
                    if (lostTimer > Balance.GuardLoseSightTime || (arrived && lostTimer > 0.4f)) StartSearch(lastSeen);
                }
                break;

            case State.Search:
                if (sees) { suspicion = 0.5f; SetState(State.Suspicious); break; }
                if (!reachedSearchPoint)
                {
                    if (MoveTowards(lastSeen, Balance.GuardSearchSpeed) || stateTime > 6f)
                    {
                        reachedSearchPoint = true;
                        searchBaseYaw = transform.eulerAngles.y;
                        stateTime = 0f;
                    }
                }
                else
                {
                    // Olha para os lados.
                    float yaw = searchBaseYaw + 70f * Mathf.Sin(stateTime * 2.4f);
                    transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                    if (stateTime > Balance.GuardSearchTime) StartReturn();
                }
                break;

            default:
                SetState(State.Patrol);
                break;
        }
    }

    void Patrol()
    {
        if (waypoints == null || waypoints.Length == 0) return;
        if (MoveTowards(waypoints[waypointIndex], Balance.GuardPatrolSpeed))
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
    }

    /// <summary>Viu o jogador: muito perto, persegue na hora; senão fica desconfiado ("?").</summary>
    void Notice()
    {
        if (FlatDistanceTo(player.position) < Balance.GuardInstantSpot) { StartChase(); return; }
        suspicion = 0f;
        SetState(State.Suspicious);
        AudioManager.Play(Sfx.Suspect, 0.6f);
    }

    void StartChase()
    {
        bool wasChasing = IsChasing;
        lostTimer = 0f;
        SetState(State.Chase);
        if (!wasChasing)
        {
            AudioManager.Play(Sfx.Alert, 0.7f);
            GameEvents.RaiseEnemyAlerted(transform.position);
        }
    }

    void StartSearch(Vector3 point)
    {
        lastSeen = point;
        reachedSearchPoint = false;
        SetState(State.Search);
    }

    /// <summary>Volta para o ponto de rota mais próximo.</summary>
    void StartReturn()
    {
        if (waypoints == null || waypoints.Length == 0) { SetState(State.Patrol); return; }
        float best = float.MaxValue;
        for (int i = 0; i < waypoints.Length; i++)
        {
            float d = FlatDistanceTo(waypoints[i]);
            if (d < best) { best = d; waypointIndex = i; }
        }
        SetState(State.Return);
    }

    protected override void OnHitPlayer()
    {
        // Encostar no vigia também denuncia o jogador.
        lastSeen = player.position;
        if (!IsChasing) StartChase();
    }

    protected override void OnStunEnded()
    {
        // Acorda confuso e procura em volta de onde está.
        StartSearch(transform.position);
    }

    protected override void OnHeardNoise(Vector3 position)
    {
        if (CurrentState == State.Chase || CurrentState == State.Suspicious) return;
        bool wasCalm = CurrentState == State.Patrol || CurrentState == State.Return;
        StartSearch(position);
        if (wasCalm) AudioManager.Play(Sfx.Suspect, 0.5f);
    }
}
