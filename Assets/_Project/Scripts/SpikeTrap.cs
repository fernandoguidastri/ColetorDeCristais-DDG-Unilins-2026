using UnityEngine;

/// <summary>
/// Armadilha de espinhos: ciclo Escondido -> Aviso (pontas tremem) -> Ativa (causa dano).
/// </summary>
public class SpikeTrap : MonoBehaviour
{
    // Tempos do ciclo e dano ficam em Balance.cs.
    public Transform spikes;
    public Vector2 halfSize = new Vector2(0.95f, 0.95f);   // área de dano (metade da largura), em metros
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
                if (timer >= Balance.SpikeHiddenTime) { state = State.Warning; timer = 0f; }
                break;

            case State.Warning:
                float shake = Mathf.Sin(Time.time * 60f) * 0.05f;
                SetRise(warningRise + shake);
                if (timer >= Balance.SpikeWarningTime)
                {
                    state = State.Active;
                    timer = 0f;
                    PlaySpikeSound();
                }
                break;

            case State.Active:
                SetRise(activeRise);
                if (timer >= Balance.SpikeActiveTime) { state = State.Hidden; timer = 0f; }
                break;
        }

        if (state == State.Active && player != null && playerHealth != null)
        {
            Vector3 d = player.position - transform.position;
            if (Mathf.Abs(d.x) < halfSize.x && Mathf.Abs(d.z) < halfSize.y && d.y < 1.2f)
            {
                playerHealth.TakeDamage(Balance.SpikeDamage);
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
