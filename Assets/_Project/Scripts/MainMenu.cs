using UnityEngine;
using UnityEngine.UI;

/// <summary>Tela inicial: botões Jogar, Créditos e Sair, além do melhor tempo.</summary>
public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "Game";
    public Text bestTimeText;

    void Start()
    {
        Time.timeScale = 1f;

        if (bestTimeText != null)
        {
            float best = GameSession.BestTime;
            bestTimeText.text = best >= 0f ? "Melhor tempo: " + GameSession.FormatTime(best) : "";
        }
    }

    public void Play()
    {
        AudioManager.PlayUI(Sfx.Click);
        ScreenFader.LoadScene(gameSceneName);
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
