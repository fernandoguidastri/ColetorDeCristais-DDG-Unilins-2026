using UnityEngine;

/// <summary>
/// Alavanca: perto dela, o jogador aperta E e abre a porta ligada a ela.
/// A alavanca e a porta têm a mesma cor de luz, para o jogador saber qual abre qual.
/// Funciona uma vez só (a porta fica aberta, assim ninguém fica preso).
/// </summary>
public class Lever : MonoBehaviour
{
    public Door door;
    public Transform handle;     // gira de -40° para +40° ao ser puxada

    public bool Pulled { get; private set; }

    Transform player;
    bool promptShown;
    float anim;

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
        if (handle != null) handle.localRotation = Quaternion.Euler(-40f, 0f, 0f);
    }

    void Update()
    {
        if (Pulled && handle != null && anim < 1f)
        {
            anim = Mathf.Min(1f, anim + Time.deltaTime * 6f);
            handle.localRotation = Quaternion.Euler(Mathf.Lerp(-40f, 40f, anim), 0f, 0f);
        }

        GameManager gm = GameManager.Instance;
        if (gm == null || gm.hud == null || player == null) return;
        if (Pulled || gm.Ended || gm.Paused)
        {
            if (promptShown && Pulled) { gm.hud.HidePrompt(); promptShown = false; }
            return;
        }

        Vector3 d = player.position - transform.position;
        d.y = 0f;
        if (d.magnitude < Balance.LeverRadius)
        {
            gm.hud.ShowPrompt("Pressione  E  para puxar a alavanca");
            promptShown = true;
            if (GameInput.InteractPressed) Pull();
        }
        else if (promptShown)
        {
            gm.hud.HidePrompt();
            promptShown = false;
        }
    }

    public void Pull()
    {
        if (Pulled) return;
        Pulled = true;
        AudioManager.Play(Sfx.Lever);
        if (door != null) door.Open();
        GameManager gm = GameManager.Instance;
        if (gm != null && gm.hud != null) gm.hud.Announce("Uma porta se abriu!");
    }
}
