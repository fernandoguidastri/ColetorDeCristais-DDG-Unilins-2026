using UnityEngine;
using UnityEngine.UI;

/// <summary>Tela inicial: Jogar (abre a seleção de fases), Opções, Créditos e Sair, além do total de estrelas e da versão.</summary>
public class MainMenu : MonoBehaviour
{
    public LevelSelect levelSelect;
    public Text progressText;
    public Text versionText;

    void Start()
    {
        Time.timeScale = 1f;
        if (versionText != null) versionText.text = "v" + Application.version;
        RefreshProgress();
    }

    /// <summary>Mostra "Estrelas: 4 / 9" (também chamado depois de apagar o progresso).</summary>
    public void RefreshProgress()
    {
        if (progressText == null || levelSelect == null) return;
        int levels = levelSelect.LevelCount;
        int stars = SaveSystem.TotalStars(levels);
        string text = stars > 0 ? "Estrelas: " + stars + " / " + (levels * 3) : "";

        int rareLevels = 0;
        if (levelSelect.hasRare != null) foreach (bool r in levelSelect.hasRare) if (r) rareLevels++;
        int rares = SaveSystem.TotalRares(levels);
        if (rares > 0) text += "   ·   Cristais raros: " + rares + " / " + rareLevels;
        progressText.text = text;
    }

    public void Play()
    {
        if (levelSelect != null) levelSelect.Open();
    }

    public void Quit()
    {
        AudioManager.PlayUI(Sfx.Click);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
