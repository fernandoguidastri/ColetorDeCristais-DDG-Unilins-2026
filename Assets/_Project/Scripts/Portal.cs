using UnityEngine;

/// <summary>
/// Portal de saída. Só ativa quando o jogador tem o mínimo de cristais da fase.
/// O jogador precisa chegar perto e pressionar E (sistema de interação).
/// </summary>
public class Portal : MonoBehaviour
{
    public GameObject field;                 // "campo" de energia (visível só quando ativo)
    public Renderer[] frameRenderers;        // partes da moldura que trocam de material
    public Material inactiveMaterial;
    public Material activeMaterial;
    public float interactRadius = 3f;

    public bool IsActive { get; private set; }

    Transform player;
    bool promptShown;

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
        ApplyState(false);
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.hud == null || player == null || gm.Ended) return;

        bool shouldBeActive = gm.PortalUnlocked;
        if (shouldBeActive != IsActive) ApplyState(shouldBeActive);

        if (gm.Paused) return;   // sem interação com o jogo pausado

        Vector3 d = player.position - transform.position;
        d.y = 0f;
        bool near = d.magnitude < interactRadius;

        if (near)
        {
            if (IsActive)
            {
                gm.hud.ShowPrompt("Pressione  E  para ativar o portal");
                if (GameInput.InteractPressed) gm.Win();
            }
            else
            {
                gm.hud.ShowPrompt("Portal bloqueado: colete ao menos " + gm.MinCrystals + " cristais (" + gm.Crystals + "/" + gm.MinCrystals + ")");
            }
            promptShown = true;
        }
        else if (promptShown)
        {
            gm.hud.HidePrompt();
            promptShown = false;
        }
    }

    void ApplyState(bool active)
    {
        IsActive = active;
        if (field != null) field.SetActive(active);

        Material m = active ? activeMaterial : inactiveMaterial;
        if (m != null && frameRenderers != null)
        {
            foreach (Renderer r in frameRenderers)
            {
                if (r != null) r.sharedMaterial = m;
            }
        }
    }
}
