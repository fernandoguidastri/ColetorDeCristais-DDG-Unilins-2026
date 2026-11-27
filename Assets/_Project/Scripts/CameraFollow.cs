using UnityEngine;

/// <summary>
/// Câmera que segue o jogador com suavização, em ângulo fixo (estilo top-down inclinado).
/// Também faz um pequeno tremor quando o jogador leva dano (Shake).
/// </summary>
public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance { get; private set; }

    public Transform target;
    // Ângulo de ~58° (bem de cima): com paredes baixas, o jogador nunca some atrás delas.
    public Vector3 offset = new Vector3(0f, 13f, -8f);
    public float smooth = 6f;

    float shakeTimer;
    float shakeDuration = 0.01f;
    float shakeMagnitude;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        transform.rotation = Quaternion.LookRotation(-offset, Vector3.up);
        if (target != null) transform.position = target.position + offset;
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = target.position + offset;
        float t = 1f - Mathf.Exp(-smooth * Time.deltaTime);
        Vector3 pos = Vector3.Lerp(transform.position, desired, t);

        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.deltaTime;
            float strength = shakeMagnitude * Mathf.Clamp01(shakeTimer / shakeDuration);
            pos += Random.insideUnitSphere * strength;
        }

        transform.position = pos;
    }

    public void Shake(float duration, float magnitude)
    {
        shakeDuration = Mathf.Max(0.01f, duration);
        shakeTimer = shakeDuration;
        shakeMagnitude = magnitude;
    }
}
