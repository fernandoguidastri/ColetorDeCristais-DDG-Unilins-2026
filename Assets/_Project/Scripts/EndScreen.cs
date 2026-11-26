using UnityEngine;
using UnityEngine.UI;

/// <summary>Tela final (Game Over ou Vitória): mostra o resultado e permite jogar de novo, ver os créditos ou voltar ao menu.</summary>
public class EndScreen : MonoBehaviour
{
    public Text detailText;
    public bool victory;

    void Start()
    {
        Time.timeScale = 1f;
        AudioManager.Play(victory ? Sfx.Win : Sfx.Lose);

        if (detailText != null)
        {
            string text =
                GameSession.Reason + "\n\n" +
                "Cristais coletados: " + GameSession.Crystals + " / " + GameSession.CrystalsTotal + "\n" +
                "Tempo de jogo: " + GameSession.FormatTime(GameSession.TimeSeconds);

            if (victory)
            {
                float best = GameSession.BestTime;
                if (GameSession.NewRecord) text += "\nNOVO RECORDE!";
                else if (best >= 0f) text += "\nMelhor tempo: " + GameSession.FormatTime(best);
            }

            detailText.text = text;
        }
    }

    public void Retry()
    {
        AudioManager.PlayUI(Sfx.Click);
        ScreenFader.LoadScene("Game");
    }

    public void BackToMenu()
    {
        AudioManager.PlayUI(Sfx.Click);
        ScreenFader.LoadScene("MainMenu");
    }
}
