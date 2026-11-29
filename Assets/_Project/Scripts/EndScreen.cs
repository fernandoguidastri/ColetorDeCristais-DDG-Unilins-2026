using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tela de resultado (Vitória ou Game Over). Na vitória, as estrelas aparecem uma a uma
/// e há o botão "Próxima fase" (escondido na última fase).
/// </summary>
public class EndScreen : MonoBehaviour
{
    public Text detailText;
    public Text starsText;           // só na Vitória
    public GameObject nextButton;    // só na Vitória
    public RectTransform[] otherButtons;   // centralizados quando "Próxima fase" não aparece
    public bool victory;

    const string Gold = "#FFD84D";
    const string Gray = "#5A6070";

    void Start()
    {
        Time.timeScale = 1f;
        AudioManager.Play(victory ? Sfx.Win : Sfx.Lose);

        bool hasNext = !string.IsNullOrEmpty(GameSession.NextScene);
        if (nextButton != null) nextButton.SetActive(victory && hasNext);
        if (nextButton != null && !(victory && hasNext) && otherButtons != null)
        {
            // Sem "Próxima fase", os outros botões andam meio espaço para a esquerda e ficam centralizados.
            float shift = nextButton.GetComponent<RectTransform>().sizeDelta.x * 0.5f + 10f;
            foreach (RectTransform rt in otherButtons) if (rt != null) rt.anchoredPosition -= new Vector2(shift, 0f);
        }

        if (detailText != null)
        {
            if (GameSession.Survival) detailText.text = victory ? ArenaVictoryText() : ArenaDefeatText();
            else detailText.text = victory ? VictoryText(hasNext) : DefeatText();
        }
        if (starsText != null)
        {
            starsText.text = "";
            if (victory) StartCoroutine(RevealStars());
        }
    }

    string VictoryText(bool hasNext)
    {
        string level = string.IsNullOrEmpty(GameSession.LevelName) ? "Fase" : GameSession.LevelName;
        string text = level + " concluída!\n\n";
        text += Check(true) + " Fase concluída\n";
        text += Check(GameSession.StarAllCrystals) + " Todos os cristais (" + GameSession.Crystals + "/" + GameSession.CrystalsTotal + ")\n";
        text += Check(GameSession.StarTime) + " Tempo abaixo de " + GameSession.FormatTime(GameSession.TargetTime) + "\n";
        if (GameSession.HasRare)
        {
            text += GameSession.RareFound || SaveSystem.GetRare(GameSession.LevelNumber)
                ? "<color=" + Gold + ">◆ Cristal raro encontrado!</color>\n"
                : "<color=#9AA3B5>◇ Há um cristal raro escondido nesta fase...</color>\n";
        }
        text += "\n";
        text += "Tempo: " + GameSession.FormatTime(GameSession.TimeSeconds);

        float best = SaveSystem.GetBestTime(GameSession.LevelNumber);
        if (GameSession.NewRecord) text += "   <color=" + Gold + ">NOVO RECORDE!</color>";
        else if (best >= 0f) text += "   (melhor: " + GameSession.FormatTime(best) + ")";

        if (!hasNext) text += "\n\n<color=" + Gold + ">Você completou todas as fases!</color>";
        return text;
    }

    static string DefeatText()
    {
        string level = string.IsNullOrEmpty(GameSession.LevelName) ? "" : GameSession.LevelName + "\n\n";
        return level + GameSession.Reason + "\n\n" +
            "Cristais coletados: " + GameSession.Crystals + " / " + GameSession.CrystalsMin + "\n" +
            "Tempo de jogo: " + GameSession.FormatTime(GameSession.TimeSeconds);
    }

    // ---------------- Modo Sobrevivência ----------------

    static string ArenaVictoryText()
    {
        string text = "Você escapou da horda!\n\n";
        text += Check(true) + " Sobreviveu e entrou no portal\n";
        text += Check(GameSession.StarAllCrystals) + " Derrotar " + GameSession.KillGoal + " inimigos (" + GameSession.Kills + ")\n";
        text += Check(GameSession.StarTime) + " Chegar ao nível " + GameSession.LevelGoal + " (" + GameSession.PlayerLevel + ")\n\n";
        text += "Tempo: " + GameSession.FormatTime(GameSession.TimeSeconds) + "   ·   Abates: " + GameSession.Kills + "   ·   Nível: " + GameSession.PlayerLevel;
        if (GameSession.NewRecord) text += "\n<color=" + Gold + ">NOVO RECORDE!</color>";
        return text;
    }

    static string ArenaDefeatText()
    {
        string text = GameSession.Reason + "\n\n" +
            "Sobreviveu: " + GameSession.FormatTime(GameSession.TimeSeconds) + " de " + GameSession.FormatTime(GameSession.SurviveTime) + "\n" +
            "Abates: " + GameSession.Kills + "   ·   Nível: " + GameSession.PlayerLevel;
        if (GameSession.NewRecord) text += "\n\n<color=" + Gold + ">NOVO RECORDE!</color>";
        else if (SaveSystem.ArenaBestTime > 0f)
            text += "\n\n<color=#9AA3B5>Recorde: " + GameSession.FormatTime(SaveSystem.ArenaBestTime) + "  ·  " + SaveSystem.ArenaBestKills + " abates</color>";
        return text;
    }

    static string Check(bool ok)
    {
        return ok ? "<color=" + Gold + ">✔</color>" : "<color=" + Gray + ">✘</color>";
    }

    /// <summary>Mostra as estrelas uma de cada vez, com som (as não ganhas ficam cinza).</summary>
    IEnumerator RevealStars()
    {
        int earned = GameSession.Stars;
        yield return new WaitForSeconds(0.5f);
        for (int shown = 1; shown <= 3; shown++)
        {
            string s = "";
            for (int i = 0; i < 3; i++)
            {
                if (i >= shown) s += " ";
                else if (i < earned) s += "<color=" + Gold + ">★</color>";
                else s += "<color=" + Gray + ">☆</color>";
            }
            starsText.text = s;
            if (shown <= earned) AudioManager.Play(Sfx.Collect);
            yield return new WaitForSeconds(0.4f);
        }
    }

    public void NextLevel()
    {
        if (string.IsNullOrEmpty(GameSession.NextScene)) return;
        AudioManager.PlayUI(Sfx.Click);
        ScreenFader.LoadScene(GameSession.NextScene);
    }

    public void Retry()
    {
        AudioManager.PlayUI(Sfx.Click);
        ScreenFader.LoadScene(string.IsNullOrEmpty(GameSession.Scene) ? "Level01" : GameSession.Scene);
    }

    public void BackToMenu()
    {
        AudioManager.PlayUI(Sfx.Click);
        ScreenFader.LoadScene("MainMenu");
    }
}
