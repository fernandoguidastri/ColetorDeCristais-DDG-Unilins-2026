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
    public Text hintText;
    public GameObject hintBackground;
    public Text pulseText;           // cargas do pulso de cristal (Q)
    public Text dangerText;          // "VOCÊ FOI VISTO!" enquanto algum inimigo persegue

    [Header("Outros")]
    public Image damageOverlay;
    public GameObject pausePanel;

    [Header("Modo Sobrevivência (só na arena)")]
    public RectTransform xpFill;     // barra de experiência no topo da tela
    public Text levelText;           // "NÍVEL 5"
    public Text buildText;           // armas e melhorias atuais
    public GameObject bossBar;       // barra de vida do Guardião (só aparece com ele vivo)
    public RectTransform bossFill;

    public Color healthColor = new Color(0.85f, 0.15f, 0.2f, 1f);
    public Color energyColor = new Color(0.2f, 0.8f, 1f, 1f);
    public Color exhaustedColor = new Color(0.9f, 0.5f, 0.1f, 1f);
    public float lowHealthThreshold = 0.3f;

    float announceTimer;
    float hintTimer;
    float lastHealth = 1f;
    int lastCharges = -1;
    bool danger;
    int lastLevel = -1;
    int lastKills = -1;

    void Start()
    {
        HidePrompt();
        if (bossBar != null) bossBar.SetActive(false);
        if (hintBackground != null) hintBackground.SetActive(false);
        if (dangerText != null) dangerText.enabled = false;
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

        if (hintTimer > 0f)
        {
            hintTimer -= dt;
            if (hintTimer <= 0f && hintBackground != null) hintBackground.SetActive(false);
        }

        // Barra de vida pisca quando a vida está baixa.
        if (healthFillImage != null)
        {
            float k = 1f;
            if (lastHealth > 0f && lastHealth < lowHealthThreshold)
                k = 0.6f + 0.4f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 6f));
            healthFillImage.color = new Color(healthColor.r * k, healthColor.g * k, healthColor.b * k, 1f);
        }

        // Aviso de perigo pulsando.
        if (danger && dangerText != null)
        {
            Color c = dangerText.color;
            c.a = 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 5f));
            dangerText.color = c;
        }
    }

    /// <summary>Mostra as cargas do pulso como losangos cheios e vazios.</summary>
    public void SetPulse(int charges, int max)
    {
        if (pulseText == null || charges == lastCharges) return;
        lastCharges = charges;
        string s = "PULSO (Q) ";
        for (int i = 0; i < max; i++) s += i < charges ? " ◆" : " ◇";
        pulseText.text = s;
        pulseText.color = charges > 0 ? new Color(0.55f, 0.95f, 1f) : new Color(0.6f, 0.65f, 0.75f);
    }

    public void SetDanger(bool on)
    {
        if (on == danger || dangerText == null) return;
        danger = on;
        dangerText.enabled = on;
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

    /// <summary>Mostra "Cristais: 3 / 6" (atual / mínimo para o portal) e o total da fase, se for maior.</summary>
    public void SetCrystals(int current, int min, int total)
    {
        if (crystalText == null) return;
        string s = "Cristais: " + current + " / " + min;
        if (total > min) s += "  (de " + total + ")";
        crystalText.text = s;
    }

    /// <summary>Dica do tutorial: fica na tela por alguns segundos.</summary>
    public void ShowHint(string message, float seconds)
    {
        if (hintText == null) return;
        hintText.text = message;
        hintTimer = seconds;
        if (hintBackground != null) hintBackground.SetActive(true);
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

    // ---------------- Modo Sobrevivência ----------------

    public void SetXp(float normalized, int level)
    {
        SetBar(xpFill, normalized);
        if (levelText != null && level != lastLevel)
        {
            lastLevel = level;
            levelText.text = "NÍVEL " + level;
        }
    }

    /// <summary>Na arena, o canto superior direito mostra os abates no lugar dos cristais.</summary>
    public void SetKills(int kills)
    {
        if (crystalText == null || kills == lastKills) return;
        lastKills = kills;
        crystalText.text = "Abates: " + kills;
    }

    public void SetBuild(string text)
    {
        if (buildText != null) buildText.text = text;
    }

    /// <summary>Barra de vida do chefe (valor negativo esconde).</summary>
    public void SetBoss(float normalized)
    {
        if (bossBar == null) return;
        bool show = normalized >= 0f;
        if (bossBar.activeSelf != show) bossBar.SetActive(show);
        if (show) SetBar(bossFill, normalized);
    }
}
