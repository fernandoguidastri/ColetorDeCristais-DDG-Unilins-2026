using UnityEngine;

public enum CollectibleType
{
    Crystal,
    HealthPack
}

/// <summary>Objeto coletável (cristal ou kit de vida). Coletado ao tocar no jogador.</summary>
[RequireComponent(typeof(SphereCollider))]
public class Collectible : MonoBehaviour
{
    public CollectibleType type = CollectibleType.Crystal;
    public float healAmount = 25f;
    public GameObject collectEffect;   // explosão de partículas ao coletar

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager gm = GameManager.Instance;
        if (gm == null) return; // por exemplo, cristal decorativo do menu

        switch (type)
        {
            case CollectibleType.Crystal:
                gm.AddCrystal();
                break;

            case CollectibleType.HealthPack:
                Health h = other.GetComponent<Health>();
                if (h == null || h.Current >= h.maxHealth) return; // só coleta se precisar
                h.Heal(healAmount);
                AudioManager.Play(Sfx.Heal);
                if (gm.hud != null) gm.hud.Announce("+" + Mathf.RoundToInt(healAmount) + " de vida");
                break;
        }

        if (collectEffect != null)
        {
            GameObject fx = Instantiate(collectEffect, transform.position + Vector3.up, Quaternion.identity);
            Destroy(fx, 3f);
        }

        Destroy(gameObject);
    }
}
