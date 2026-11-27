using UnityEngine;

/// <summary>
/// Caçador ('G' no mapa): dorme na sua toca até perceber o jogador por perto ou ouvir barulho.
///
///   Dormindo ("zZ", círculo azul no chão = alcance em que ele percebe o jogador)
///     → jogador dentro do círculo e à vista: acorda ("!", rosnado), espera meio segundo e persegue.
///     → barulho (corrida, dash) por perto: levanta e vai investigar ("?").
///   Perseguindo: rápido (empata com o jogador andando; correndo dá para fugir) e desiste depois de
///   4 s sem ver o jogador. Depois volta para a toca e dorme de novo.
///
/// Ensina a andar devagar perto dele e a guardar energia para fugir. O pulso o atordoa.
/// </summary>
public class EnemyHunter : EnemyBase
{
    public Renderer senseRing;   // círculo no chão com o raio em que ele percebe o jogador

    Vector3 home;
    Quaternion homeRotation;
    Vector3 target;
    float lostTimer;
    bool arrived;
    float lookYaw;
    MaterialPropertyBlock ringBlock;

    static readonly Color ColorSleep = new Color(0.45f, 0.55f, 1f);
    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    protected override float Damage { get { return Balance.HunterDamage; } }
    protected override float HitRadius { get { return Balance.HunterHitRadius; } }

    protected override void Start()
    {
        base.Start();
        home = transform.position;
        homeRotation = transform.rotation;
        SetState(State.Idle);
    }

    /// <summary>Percebe o jogador: dentro do círculo e sem parede no meio (em qualquer direção).</summary>
    bool SensesPlayer()
    {
        return PlayerAlive && !InGrace && FlatDistanceTo(player.position) < Balance.HunterSenseRadius && HasLineOfSight();
    }

    protected override void Think()
    {
        if (animator != null && animator.enabled) animator.speed = CurrentState == State.Idle ? 0.3f : 1f;

        if (Retreating)
        {
            Retreat(Balance.HunterWalkSpeed);
            return;
        }

        switch (CurrentState)
        {
            case State.Idle:   // dormindo
                if (SensesPlayer()) Wake();
                break;

            case State.Suspicious:   // acordando: encara o jogador antes de correr
                if (PlayerAlive) FaceTowards(player.position);
                if (stateTime > Balance.HunterWakeTime) StartChase();
                break;

            case State.Chase:
                if (!PlayerAlive) { SetState(State.Return); break; }
                bool sees = FlatDistanceTo(player.position) < Balance.HunterChaseSight && HasLineOfSight();
                if (sees) { lostTimer = 0f; target = player.position; }
                else lostTimer += Time.deltaTime;
                MoveTowards(target, Balance.HunterChaseSpeed, 0.2f);
                if (lostTimer > Balance.HunterGiveUpTime) SetState(State.Return);
                break;

            case State.Search:   // foi ver um barulho
                if (SensesPlayer()) { Wake(); break; }
                if (!arrived)
                {
                    if (MoveTowards(target, Balance.HunterWalkSpeed) || stateTime > 6f)
                    {
                        arrived = true;
                        lookYaw = transform.eulerAngles.y;
                        stateTime = 0f;
                    }
                }
                else
                {
                    transform.rotation = Quaternion.Euler(0f, lookYaw + 80f * Mathf.Sin(stateTime * 2f), 0f);
                    if (stateTime > 2f) SetState(State.Return);
                }
                break;

            case State.Return:   // volta para a toca
                if (SensesPlayer()) { Wake(); break; }
                if (MoveTowards(home, Balance.HunterWalkSpeed))
                {
                    transform.rotation = homeRotation;
                    SetState(State.Idle);
                }
                break;

            default:
                SetState(State.Return);
                break;
        }
    }

    void Wake()
    {
        SetState(State.Suspicious);
        AudioManager.Play(Sfx.Growl);
    }

    void StartChase()
    {
        lostTimer = 0f;
        if (PlayerAlive) target = player.position;
        SetState(State.Chase);
        AudioManager.Play(Sfx.Alert, 0.7f);
        GameEvents.RaiseEnemyAlerted(transform.position);
    }

    protected override void OnHeardNoise(Vector3 position)
    {
        if (CurrentState == State.Chase || CurrentState == State.Suspicious) return;
        target = position;
        arrived = false;
        SetState(State.Search);
    }

    protected override void OnHitPlayer()
    {
        if (!IsChasing) StartChase();
    }

    protected override void OnStunEnded()
    {
        SetState(State.Return);
    }

    protected override void OnStateChanged(State s)
    {
        // Acordando: "!" em vez do "?" padrão. Dormindo: "zZ" e olhos apagados.
        if (s == State.Suspicious && icon != null) icon.Show("!", ColorChase);
        if (s == State.Idle)
        {
            if (icon != null) icon.Show("zZ", ColorSleep);
            SetEyeColor(ColorSleep * 0.4f);
        }

        // O círculo de percepção aparece enquanto ele não está perseguindo nem atordoado.
        if (senseRing != null)
        {
            bool show = s == State.Idle || s == State.Search || s == State.Return;
            senseRing.enabled = show;
            if (show)
            {
                if (ringBlock == null) ringBlock = new MaterialPropertyBlock();
                Color c = s == State.Idle ? ColorSleep : ColorAlert;
                c.a = senseRing.sharedMaterial.GetColor(BaseColorId).a;
                ringBlock.SetColor(BaseColorId, c);
                senseRing.SetPropertyBlock(ringBlock);
            }
        }
    }
}
