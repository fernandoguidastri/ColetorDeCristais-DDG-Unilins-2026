using UnityEngine;

/// <summary>
/// Efeito visual do pulso: um anel no chão que cresce até o raio do pulso e some.
/// A malha tem raio 1, então a escala é o próprio raio. A transparência muda por MaterialPropertyBlock
/// (sem criar cópias do material).
/// </summary>
public class ExpandingRing : MonoBehaviour
{
    public float radius = 5f;
    public float duration = 0.45f;

    Renderer rend;
    MaterialPropertyBlock block;
    Color baseColor;
    float t;

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    void Start()
    {
        rend = GetComponentInChildren<Renderer>();
        block = new MaterialPropertyBlock();
        baseColor = rend.sharedMaterial.GetColor(BaseColorId);
        transform.localScale = new Vector3(0.3f, 1f, 0.3f);
    }

    void Update()
    {
        t += Time.deltaTime;
        float k = Mathf.Clamp01(t / duration);
        float ease = 1f - (1f - k) * (1f - k);          // começa rápido e desacelera
        float s = Mathf.Lerp(0.3f, radius, ease);
        transform.localScale = new Vector3(s, 1f, s);

        Color c = baseColor;
        c.a *= 1f - k;
        block.SetColor(BaseColorId, c);
        rend.SetPropertyBlock(block);

        if (t >= duration) Destroy(gameObject);
    }
}
