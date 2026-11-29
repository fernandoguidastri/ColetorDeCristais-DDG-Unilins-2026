using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tela inicial: Jogar (Modo Sobrevivência, na arena), Modo Exploração (abre a seleção das fases de furtividade),
/// Opções, Créditos e Sair, além dos recordes e da versão.
/// </summary>
public class MainMenu : MonoBehaviour
{
    public LevelSelect levelSelect;
    public Text progressText;
    public Text versionText;
    public string arenaScene = "Arena01";

    void Start()
    {
        Time.timeScale = 1f;
        if (versionText != null) versionText.text = "v" + Application.version;
        RefreshProgress();
    }

    /// <summary>Mostra os recordes da arena e as estrelas do Modo Exploração (também chamado depois de apagar o progresso).</summary>
    public void RefreshProgress()
    {
        if (progressText == null) return;
        string text = "";
        if (SaveSystem.ArenaBestTime > 0f)
        {
            text = "Recorde: " + GameSession.FormatTime(SaveSystem.ArenaBestTime) + "  ·  " + SaveSystem.ArenaBestKills + " abates  ·  nível " + SaveSystem.ArenaBestLevel;
            if (SaveSystem.ArenaStars > 0) text += "  ·  " + GameSession.StarString(SaveSystem.ArenaStars);
        }

        if (levelSelect != null)
        {
            int levels = levelSelect.LevelCount;
            int stars = SaveSystem.TotalStars(levels);
            if (stars > 0) text += (text.Length > 0 ? "\n" : "") + "Exploração: " + stars + " / " + (levels * 3) + " estrelas";

            int rareLevels = 0;
            if (levelSelect.hasRare != null) foreach (bool r in levelSelect.hasRare) if (r) rareLevels++;
            int rares = SaveSystem.TotalRares(levels);
            if (rares > 0) text += "  ·  cristais raros: " + rares + " / " + rareLevels;
        }
        progressText.text = text;
    }

    /// <summary>JOGAR: começa uma partida na arena (Modo Sobrevivência).</summary>
    public void Play()
    {
        AudioManager.PlayUI(Sfx.Click);
        ScreenFader.LoadScene(arenaScene);
    }

    /// <summary>MODO EXPLORAÇÃO: abre a seleção das fases de furtividade.</summary>
    public void PlayExploration()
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
