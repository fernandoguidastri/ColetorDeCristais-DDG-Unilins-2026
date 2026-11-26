using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tela de créditos (painel sobreposto). Pode ser aberta pelo menu inicial, pelo menu de pausa
/// e pelas telas de Vitória e Game Over, sem sair da cena atual.
/// </summary>
public class CreditsPanel : MonoBehaviour
{
    public GameObject panel;
    public Text bodyText;
    public bool inGame;   // true na cena do jogo (o painel fecha junto com o menu de pausa)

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
    }

    public void Open()
    {
        if (panel == null) return;
        if (bodyText != null) bodyText.text = CreditsData.BuildText();
        AudioManager.PlayUI(Sfx.Click);
        panel.SetActive(true);
    }

    public void Close()
    {
        if (panel == null) return;
        AudioManager.PlayUI(Sfx.Click);
        panel.SetActive(false);
    }
}
