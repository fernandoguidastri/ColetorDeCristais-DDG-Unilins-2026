using UnityEngine;

/// <summary>
/// Placa de dica do tutorial: mostra um texto no HUD quando o jogador entra na área.
/// Criada pelo construtor para cada "?" do mapa, com o texto da seção [dicas].
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class HintZone : MonoBehaviour
{
    [TextArea] public string message = "";
    public float showSeconds = 6f;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.hud == null || gm.Ended) return;
        gm.hud.ShowHint(message, showSeconds);
    }
}
