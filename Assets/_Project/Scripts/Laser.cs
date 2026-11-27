using UnityEngine;

/// <summary>
/// Laser intermitente entre dois postes ('L' 'L' no mapa).
/// Ciclo: ligado (feixe grosso, luz vermelha, zumbido) → desligado → aviso (feixe fino piscando) → ligado.
/// Encostar no feixe ligado causa dano. O dash (invulnerável) atravessa sem dano: é uma das formas de passar.
/// O zumbido fica mais alto perto do jogador (a câmera fica longe dele, então o volume é calculado aqui).
/// </summary>
public class Laser : MonoBehaviour
{
    public Transform beam;       // cubo esticado entre os postes
    public Vector3 pointA;       // pontas do feixe no mundo
    public Vector3 pointB;
    public float phase;          // defasagem do ciclo (lasers vizinhos não ligam juntos)
    public Light glow;
    public AudioSource hum;

    public bool IsOn { get; private set; }
    public Vector3 Midpoint { get { return (pointA + pointB) * 0.5f; } }

    Transform player;
    Health playerHealth;
    Renderer beamRenderer;
    float beamLength;

    const float OnWidth = 0.16f;
    const float WarnWidth = 0.04f;

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<Health>();
        }
        beamRenderer = beam.GetComponent<Renderer>();
        beamLength = beam.localScale.z;
    }

    void Update()
    {
        float cycle = Balance.LaserOnTime + Balance.LaserOffTime;
        float t = Mathf.Repeat(Time.time + phase, cycle);
        bool on = t < Balance.LaserOnTime;
        bool warn = !on && t > cycle - Balance.LaserWarnTime;
        IsOn = on;

        // Visual: grosso e aceso quando liga; fininho piscando no aviso; invisível desligado.
        bool visible = on || (warn && ((int)(Time.time * 14f) % 2 == 0));
        beamRenderer.enabled = visible;
        float w = on ? OnWidth : WarnWidth;
        beam.localScale = new Vector3(w, w, beamLength);
        if (glow != null) glow.enabled = on;

        UpdateHum(on);

        if (on && playerHealth != null && !playerHealth.IsDead && DistanceToBeam(player.position) < Balance.LaserHitWidth)
            playerHealth.TakeDamage(Balance.LaserDamage);
    }

    void UpdateHum(bool on)
    {
        if (hum == null) return;
        if (!on)
        {
            if (hum.isPlaying) hum.Stop();
            return;
        }
        if (!hum.isPlaying) hum.Play();
        float d = player != null ? DistanceToBeam(player.position) : 99f;
        float near = Mathf.Clamp01(1f - d / 10f);   // some a 10 m
        hum.volume = 0.45f * near * near * SaveSystem.SfxVolume;
    }

    /// <summary>Distância (no plano do chão) de um ponto até o segmento do feixe.</summary>
    float DistanceToBeam(Vector3 p)
    {
        Vector2 a = new Vector2(pointA.x, pointA.z), b = new Vector2(pointB.x, pointB.z), q = new Vector2(p.x, p.z);
        Vector2 ab = b - a;
        float k = Mathf.Clamp01(Vector2.Dot(q - a, ab) / Mathf.Max(0.0001f, ab.sqrMagnitude));
        return Vector2.Distance(q, a + ab * k);
    }
}
