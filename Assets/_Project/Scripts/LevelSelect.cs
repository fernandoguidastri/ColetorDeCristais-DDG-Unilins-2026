using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Seleção de fases (painel no menu): um cartão por fase com nome, estrelas e melhor tempo.
/// Fases ainda não liberadas aparecem bloqueadas. Os cartões são criados pelo construtor.
/// </summary>
public class LevelSelect : MonoBehaviour
{
    public GameObject panel;
    public string[] sceneNames;
    public string[] levelNames;
    public Button[] cards;
    public Text[] titleTexts;
    public Text[] infoTexts;
    public bool[] hasRare;           // a fase tem cristal raro escondido

    static readonly Color StarColor = new Color(1f, 0.85f, 0.3f);

    public int LevelCount { get { return sceneNames != null ? sceneNames.Length : 0; } }

    void Update()
    {
        if (panel != null && panel.activeSelf && GameInput.PausePressed) Close();
    }

    public void Open()
    {
        if (panel == null) return;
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

    public void Refresh()
    {
        for (int i = 0; i < LevelCount; i++)
        {
            int level = i + 1;
            bool unlocked = SaveSystem.IsUnlocked(level);
            if (cards[i] != null) cards[i].interactable = unlocked;
            if (titleTexts[i] != null) titleTexts[i].text = level + ". " + levelNames[i];
            if (infoTexts[i] == null) continue;

            if (!unlocked)
            {
                infoTexts[i].text = "BLOQUEADA\n\nConclua a fase anterior";
                infoTexts[i].color = new Color(0.75f, 0.75f, 0.8f);
                continue;
            }

            float best = SaveSystem.GetBestTime(level);
            string text = GameSession.StarString(SaveSystem.GetStars(level)) + "\n\n" +
                (best >= 0f ? "Melhor tempo: " + GameSession.FormatTime(best) : "Ainda não concluída");
            if (hasRare != null && i < hasRare.Length && hasRare[i])
                text += "\n" + (SaveSystem.GetRare(level) ? "◆ Raro: encontrado" : "◇ Raro: escondido");
            infoTexts[i].text = text;
            infoTexts[i].color = StarColor;
        }
    }

    /// <summary>Chamado pelo botão de cada cartão (índice a partir de 0).</summary>
    public void PlayLevel(int index)
    {
        if (index < 0 || index >= LevelCount || !SaveSystem.IsUnlocked(index + 1)) return;
        AudioManager.PlayUI(Sfx.Click);
        ScreenFader.LoadScene(sceneNames[index]);
    }
}
