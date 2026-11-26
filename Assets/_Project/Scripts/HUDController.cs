using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Interface do jogo: barras de vida e energia, contagem de cristais, objetivo atual,
/// tempo, avisos, alerta de vida baixa e pausa.
/// </summary>
public class HUDController : MonoBehaviour
{
    [Header("Barras (preenchimento por âncora)")]
    public RectTransform healthFill;
    public Image healthFillImage;
    public RectTransform energyFill;
    public Image energyFillImage;

    [Header("Textos")]
    public Text crystalText;
    public Text timeText;
    public Text objectiveText;
    public Text promptText;
    public Text announceText;

    [Header("Outros")]
    public Image damageOverlay;
    public GameObject pausePanel;

    public Color healthColor = new Color(0.85f, 0.15f, 0.2f, 1f);
    public Color energyColor = new Color(0.2f, 0.8f, 1f, 1f);
    public Color exhaustedColor = new Color(0.9f, 0.5f, 0.1f, 1f);
    public float lowHealthThreshold = 0.3f;

    float announceTimer;
    float lastHealth = 1f;

    void Start()
    {
        HidePrompt();
        if (damageOverlay != null)
        {
            Color c = damageOverlay.color;
            c.a = 0f;
            damageOverlay.color = c;
        }
    }

    void Update()
    {
        // O HUD usa tempo não escalado para continuar respondendo na pausa.
        float dt = Time.unscaledDeltaTime;

        if (damageOverlay != null && damageOverlay.color.a > 0f)
        {
            Color c = damageOverlay.color;
            c.a = Mathf.Max(0f, c.a - dt * 1.5f);
            damageOverlay.color = c;
        }

        if (announceTimer > 0f)
        {
            announceTimer -= dt;
            if (announceTimer <= 0f && announceText != null) announceText.text = "";
        }

        // Barra de vida pisca quando a vida está baixa.
        if (healthFillImage != null)
        {
            float k = 1f;
            if (lastHealth > 0f && lastHealth < lowHealthThreshold)
                k = 0.6f + 0.4f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 6f));
            healthFillImage.color = new Color(healthColor.r * k, healthColor.g * k, healthColor.b * k, 1f);
        }
    }

    static void SetBar(RectTransform fill, float value)
    {
        if (fill == null) return;
        fill.anchorMin = new Vector2(0f, 0f);
        fill.anchorMax = new Vector2(Mathf.Clamp01(value), 1f);
        fill.offsetMin = Vector2.zero;
        fill.offsetMax = Vector2.zero;
    }

    public void SetHealth(float normalized)
    {
        lastHealth = normalized;
        SetBar(healthFill, normalized);
    }

    public void SetEnergy(float normalized, bool exhausted)
    {
        SetBar(energyFill, normalized);
        if (energyFillImage != null) energyFillImage.color = exhausted ? exhaustedColor : energyColor;
    }

    public void SetCrystals(int current, int total)
    {
        if (crystalText != null) crystalText.text = "Cristais: " + current + " / " + total;
    }

    public void SetTime(float seconds)
    {
        if (timeText != null) timeText.text = "Tempo: " + GameSession.FormatTime(seconds);
    }

    public void SetObjective(string message)
    {
        if (objectiveText != null) objectiveText.text = message;
    }

    public void ShowPrompt(string message)
    {
        if (promptText != null) promptText.text = message;
    }

    public void HidePrompt()
    {
        if (promptText != null) promptText.text = "";
    }

    public void Announce(string message)
    {
        if (announceText == null) return;
        announceText.text = message;
        announceTimer = 3.5f;
    }

    public void FlashDamage()
    {
        if (damageOverlay == null) return;
        Color c = damageOverlay.color;
        c.a = 0.45f;
        damageOverlay.color = c;
    }

    public void ShowPause(bool show)
    {
        if (pausePanel != null) pausePanel.SetActive(show);
    }
}
