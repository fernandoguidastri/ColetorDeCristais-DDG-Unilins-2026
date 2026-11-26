using UnityEngine;

/// <summary>
/// Armadilha de espinhos: ciclo Escondido -> Aviso (pontas tremem) -> Ativa (causa dano).
/// </summary>
public class SpikeTrap : MonoBehaviour
{
    public Transform spikes;
    public float hiddenTime = 2f;
    public float warningTime = 0.8f;
    public float activeTime = 1.2f;
    public float damage = 15f;
    public Vector2 halfSize = new Vector2(1.8f, 1.8f);
    public float startDelay = 0f;
    public float soundRange = 16f;   // distância máxima em que o som é ouvido

    // Alturas locais do objeto "Spikes"
    public float hiddenY = -0.8f;
    public float warningRise = 0.6f;
    public float activeRise = 1.0f;

    enum State { Hidden, Warning, Active }
    State state = State.Hidden;
    float timer;
    Transform player;
    Health playerHealth;

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<Health>();
        }
        timer = -startDelay;
        SetRise(0f);
    }

    void Update()
    {
        timer += Time.deltaTime;

        switch (state)
        {
            case State.Hidden:
                SetRise(0f);
                if (timer >= hiddenTime) { state = State.Warning; timer = 0f; }
                break;

            case State.Warning:
                float shake = Mathf.Sin(Time.time * 60f) * 0.05f;
                SetRise(warningRise + shake);
                if (timer >= warningTime)
                {
                    state = State.Active;
                    timer = 0f;
                    PlaySpikeSound();
                }
                break;

            case State.Active:
                SetRise(activeRise);
                if (timer >= activeTime) { state = State.Hidden; timer = 0f; }
                break;
        }

        if (state == State.Active && player != null && playerHealth != null)
        {
            Vector3 d = player.position - transform.position;
            if (Mathf.Abs(d.x) < halfSize.x && Mathf.Abs(d.z) < halfSize.y && d.y < 1.2f)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }

    void PlaySpikeSound()
    {
        if (player == null) return;
        float dist = Vector3.Distance(player.position, transform.position);
        float volume = Mathf.Clamp01(1f - dist / soundRange);
        if (volume > 0.05f) AudioManager.Play(Sfx.Spike, volume);
    }

    void SetRise(float rise)
    {
        if (spikes == null) return;
        Vector3 lp = spikes.localPosition;
        lp.y = hiddenY + rise;
        spikes.localPosition = lp;
    }
}
