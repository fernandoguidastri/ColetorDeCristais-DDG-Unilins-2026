using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tela de "subiu de nível" do Modo Sobrevivência: o jogo para (Time.timeScale = 0, pelo GameManager)
/// e o jogador escolhe 1 de 3 melhorias com o mouse ou com as teclas 1, 2 e 3.
/// Os cartões são criados pelo construtor; aqui só os textos mudam.
/// </summary>
public class LevelUpPanel : MonoBehaviour
{
    [Header("Preenchido pelo construtor")]
    public GameObject panel;
    public Text titleText;
    public Button[] cards;
    public Text[] nameTexts;
    public Text[] levelTexts;
    public Text[] infoTexts;

    static readonly Color WeaponColor = new Color(0.45f, 0.95f, 1f);
    static readonly Color PassiveColor = new Color(1f, 0.85f, 0.35f);
    static readonly Color HealColor = new Color(0.45f, 1f, 0.55f);
    static readonly Color WeaponCard = new Color(0.07f, 0.2f, 0.34f, 1f);
    static readonly Color PassiveCard = new Color(0.25f, 0.18f, 0.06f, 1f);

    readonly List<UpgradeId> options = new List<UpgradeId>();
    float openedAt;

    public bool IsOpen { get { return panel != null && panel.activeSelf; } }
    /// <summary>Opções mostradas agora (usado pelo teste automático).</summary>
    public IList<UpgradeId> Options { get { return options; } }

    void Start()
    {
        if (panel != null && !IsOpen) panel.SetActive(false);
    }

    public void Open(int level, List<UpgradeId> choices, PlayerWeapons weapons)
    {
        options.Clear();
        options.AddRange(choices);
        if (titleText != null) titleText.text = "NÍVEL " + level + "!  Escolha uma melhoria";

        for (int i = 0; i < cards.Length; i++)
        {
            bool used = i < options.Count;
            cards[i].gameObject.SetActive(used);
            if (!used) continue;

            UpgradeId id = options[i];
            int next = weapons.GetLevel(id) + 1;
            bool weapon = Upgrades.IsWeapon(id);
            nameTexts[i].text = Upgrades.Name(id);
            nameTexts[i].color = id == UpgradeId.Heal ? HealColor : weapon ? WeaponColor : PassiveColor;
            levelTexts[i].text = id == UpgradeId.Heal ? "" : next == 1 ? (weapon ? "ARMA NOVA!" : "NOVO!") : "Nível " + (next - 1) + "  →  " + next;
            infoTexts[i].text = Upgrades.Describe(id, next);
            cards[i].GetComponent<Image>().color = weapon ? WeaponCard : PassiveCard;
            UIButtonFx fx = cards[i].GetComponent<UIButtonFx>();
            if (fx != null) fx.SetBorderColor(id == UpgradeId.Heal ? HealColor : weapon ? WeaponColor : PassiveColor);
        }

        openedAt = Time.unscaledTime;
        panel.SetActive(true);
        AudioManager.PlayUI(Sfx.LevelUp);
    }

    void Update()
    {
        if (!IsOpen) return;
        GameManager gm = GameManager.Instance;
        if (gm != null && gm.Paused) return;                 // com o menu de pausa por cima, não escolhe
        if (Time.unscaledTime - openedAt < 0.35f) return;    // evita escolher sem querer (tecla já apertada)
        int key = GameInput.ChoicePressed;
        if (key >= 1 && key <= options.Count) Choose(key - 1);
    }

    /// <summary>Chamado pelos botões dos cartões (índice a partir de 0) e pelas teclas 1, 2, 3.</summary>
    public void Choose(int index)
    {
        if (!IsOpen || index < 0 || index >= options.Count) return;
        GameManager gm = GameManager.Instance;
        if (gm != null && gm.Paused) return;
        panel.SetActive(false);
        if (SurvivalDirector.Instance != null) SurvivalDirector.Instance.OnUpgradeChosen(options[index]);
    }
}
