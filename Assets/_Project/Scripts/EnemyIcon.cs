using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Símbolo acima da cabeça do inimigo ("?" desconfiado, "!" perseguindo, estrela atordoado).
/// Fica num Canvas em espaço de mundo e sempre vira de frente para a câmera.
/// </summary>
public class EnemyIcon : MonoBehaviour
{
    public Text label;

    float pop = 1f;

    void Awake()
    {
        if (label != null) label.enabled = false;
    }

    public void Show(string text, Color color)
    {
        if (label == null) return;
        if (label.enabled && label.text == text) return;
        label.text = text;
        label.color = color;
        label.enabled = true;
        pop = 0f;
    }

    public void Hide()
    {
        if (label != null) label.enabled = false;
    }

    void LateUpdate()
    {
        if (label == null || !label.enabled) return;
        Camera cam = Camera.main;
        if (cam != null) transform.rotation = cam.transform.rotation;

        // "Pula" ao aparecer, para chamar a atenção.
        if (pop < 1f)
        {
            pop = Mathf.Min(1f, pop + Time.deltaTime * 5f);
            float s = 1f + 0.6f * Mathf.Sin(pop * Mathf.PI);
            label.rectTransform.localScale = Vector3.one * s;
        }
    }
}
