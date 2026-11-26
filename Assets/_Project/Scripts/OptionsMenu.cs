using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Painel de Opções (no menu e na pausa): volumes, tela cheia, resolução, qualidade gráfica
/// e "Apagar progresso" (só no menu, com confirmação). Cada opção tem botões ◀ e ▶.
/// Tudo é salvo pelo SaveSystem (volumes e qualidade) ou pelo próprio Unity (resolução e tela cheia).
/// </summary>
public class OptionsMenu : MonoBehaviour
{
    public GameObject panel;
    public bool inGame;   // na pausa, o painel fecha junto com ela

    public Text musicValue;
    public Text sfxValue;
    public Text fullscreenValue;
    public Text resolutionValue;
    public Text qualityValue;
    public Text resetLabel;            // texto do botão "Apagar progresso" (null na pausa)
    public MainMenu mainMenu;          // para atualizar as estrelas depois de apagar

    const float VolumeStep = 0.1f;
    const float ConfirmSeconds = 3f;

    readonly List<Vector2Int> resolutions = new List<Vector2Int>();
    int resolutionIndex;
    bool fullscreen;
    float confirmUntil = -1f;

    void Update()
    {
        if (panel == null || !panel.activeSelf) return;

        if (inGame)
        {
            GameManager gm = GameManager.Instance;
            if (gm != null && !gm.Paused) panel.SetActive(false);
        }
        else if (GameInput.PausePressed)
        {
            Close();
        }

        // A confirmação de "Apagar progresso" expira depois de alguns segundos.
        if (confirmUntil > 0f && Time.unscaledTime > confirmUntil)
        {
            confirmUntil = -1f;
            if (resetLabel != null) resetLabel.text = "APAGAR PROGRESSO";
        }
    }

    public void Open()
    {
        if (panel == null) return;
        LoadDisplayState();
        Refresh();
        AudioManager.PlayUI(Sfx.Click);
        panel.SetActive(true);
    }

    public void Close()
    {
        if (panel == null) return;
        AudioManager.PlayUI(Sfx.Click);
        panel.SetActive(false);
    }

    void LoadDisplayState()
    {
        fullscreen = Screen.fullScreen;

        // Lista de resoluções sem repetir largura x altura (o Unity lista uma por taxa de atualização).
        resolutions.Clear();
        foreach (Resolution r in Screen.resolutions)
        {
            Vector2Int v = new Vector2Int(r.width, r.height);
            if (!resolutions.Contains(v)) resolutions.Add(v);
        }
        Vector2Int current = new Vector2Int(Screen.width, Screen.height);
        if (!resolutions.Contains(current)) resolutions.Add(current);
        resolutions.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
        resolutionIndex = resolutions.IndexOf(current);
    }

    void Refresh()
    {
        if (musicValue != null) musicValue.text = Mathf.RoundToInt(SaveSystem.MusicVolume * 100f) + "%";
        if (sfxValue != null) sfxValue.text = Mathf.RoundToInt(SaveSystem.SfxVolume * 100f) + "%";
        if (fullscreenValue != null) fullscreenValue.text = fullscreen ? "Ligada" : "Desligada";
        if (resolutionValue != null && resolutionIndex >= 0 && resolutionIndex < resolutions.Count)
            resolutionValue.text = resolutions[resolutionIndex].x + " x " + resolutions[resolutionIndex].y;
        if (qualityValue != null) qualityValue.text = QualityName(QualitySettings.GetQualityLevel());
    }

    static string QualityName(int index)
    {
        string[] names = QualitySettings.names;
        if (index < 0 || index >= names.Length) return "?";
        // Os níveis do template Universal 3D se chamam "Mobile" e "PC".
        if (names[index] == "Mobile") return "Baixa";
        if (names[index] == "PC") return "Alta";
        return names[index];
    }

    // ---------------- Botões ----------------

    public void MusicDown() { SaveSystem.MusicVolume = Step(SaveSystem.MusicVolume, -VolumeStep); AudioManager.ApplyVolumes(); Changed(); }
    public void MusicUp() { SaveSystem.MusicVolume = Step(SaveSystem.MusicVolume, VolumeStep); AudioManager.ApplyVolumes(); Changed(); }
    public void SfxDown() { SaveSystem.SfxVolume = Step(SaveSystem.SfxVolume, -VolumeStep); Changed(); }
    public void SfxUp() { SaveSystem.SfxVolume = Step(SaveSystem.SfxVolume, VolumeStep); Changed(); }

    static float Step(float value, float delta)
    {
        return Mathf.Clamp01(Mathf.Round((value + delta) * 10f) / 10f);
    }

    public void ToggleFullscreen()
    {
        fullscreen = !fullscreen;
        Screen.fullScreenMode = fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        Changed();
    }

    public void ResolutionPrev() { ChangeResolution(-1); }
    public void ResolutionNext() { ChangeResolution(1); }

    void ChangeResolution(int delta)
    {
        if (resolutions.Count == 0) return;
        resolutionIndex = (resolutionIndex + delta + resolutions.Count) % resolutions.Count;
        Vector2Int r = resolutions[resolutionIndex];
        Screen.SetResolution(r.x, r.y, fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
        Changed();
    }

    public void QualityPrev() { ChangeQuality(-1); }
    public void QualityNext() { ChangeQuality(1); }

    void ChangeQuality(int delta)
    {
        int count = QualitySettings.names.Length;
        int q = (QualitySettings.GetQualityLevel() + delta + count) % count;
        QualitySettings.SetQualityLevel(q, true);
        SaveSystem.Quality = q;
        Changed();
    }

    /// <summary>Primeiro clique pede confirmação; o segundo (em até 3 s) apaga.</summary>
    public void ResetProgress()
    {
        if (confirmUntil < 0f)
        {
            confirmUntil = Time.unscaledTime + ConfirmSeconds;
            if (resetLabel != null) resetLabel.text = "CLIQUE DE NOVO PARA CONFIRMAR";
            AudioManager.PlayUI(Sfx.Click);
            return;
        }

        confirmUntil = -1f;
        SaveSystem.ResetProgress();
        if (resetLabel != null) resetLabel.text = "PROGRESSO APAGADO";
        if (mainMenu != null) mainMenu.RefreshProgress();
        AudioManager.PlayUI(Sfx.Lose);
    }

    void Changed()
    {
        AudioManager.PlayUI(Sfx.Click);
        Refresh();
    }
}
