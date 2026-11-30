using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Animação dos botões ao passar o mouse: o botão cresce um pouco, a borda acende e toca um "tique" suave.
/// Usa tempo não escalado, então funciona também no menu de pausa e na tela de nível (Time.timeScale = 0).
/// Adicionado a todos os botões pelo construtor (MakeButton).
/// </summary>
public class UIButtonFx : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image border;              // borda arredondada (filha do botão)
    public float hoverScale = 1.05f;

    Button button;
    Vector3 baseScale;
    Color baseBorder;
    bool hover;
    float k;                          // 0 = parado, 1 = mouse em cima

    void Awake()
    {
        button = GetComponent<Button>();
        baseScale = transform.localScale;
        if (border != null) baseBorder = border.color;
    }

    void OnDisable()
    {
        // Painel fechado com o mouse em cima: o botão volta ao normal.
        hover = false;
        k = 0f;
        transform.localScale = baseScale;
        if (border != null) border.color = baseBorder;
    }

    /// <summary>Muda a cor "de repouso" da borda (ex.: cartões da tela de nível: azul = arma, dourado = melhoria).</summary>
    public void SetBorderColor(Color c)
    {
        baseBorder = c;
        if (border != null) border.color = Color.Lerp(c, Color.white, k * 0.6f);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;
        hover = true;
        AudioManager.PlayUI(Sfx.Hover, 0.5f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hover = false;
    }

    void Update()
    {
        float target = hover && (button == null || button.interactable) ? 1f : 0f;
        if (Mathf.Approximately(k, target)) return;
        k = Mathf.MoveTowards(k, target, Time.unscaledDeltaTime * 8f);
        float e = k * k * (3f - 2f * k);
        transform.localScale = baseScale * Mathf.Lerp(1f, hoverScale, e);
        if (border != null) border.color = Color.Lerp(baseBorder, new Color(1f, 1f, 1f, 1f), e * 0.6f);
    }
}
