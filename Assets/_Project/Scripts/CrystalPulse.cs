using UnityEngine;

/// <summary>
/// Pulso de cristal (tecla Q): gasta 1 carga e atordoa os inimigos num raio em volta do jogador.
/// O jogador começa a fase com 1 carga e ganha mais 1 a cada 4 cristais (máximo 3). Valores em Balance.
/// Dá ao jogador uma resposta ativa quando é descoberto, em vez de só fugir.
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class CrystalPulse : MonoBehaviour
{
    public GameObject ringEffect;     // anel que se expande (prefab PulseRing)

    public int Charges { get; private set; }

    PlayerController pc;

    void Awake()
    {
        pc = GetComponent<PlayerController>();
        Charges = Balance.PulseStartCharges;
        GameEvents.CrystalCollected += OnCrystalCollected;
    }

    void OnDestroy()
    {
        GameEvents.CrystalCollected -= OnCrystalCollected;
    }

    void OnCrystalCollected(int current, int min, int total)
    {
        if (current % Balance.CrystalsPerCharge != 0 || Charges >= Balance.PulseMaxCharges) return;
        Charges++;
        AudioManager.Play(Sfx.Charge, 0.8f);
        Announce("+1 carga de pulso (Q)");
    }

    /// <summary>+1 carga (no Modo Sobrevivência, a cada nível novo). Sem aviso: a tela de nível já chama a atenção.</summary>
    public void AddCharge()
    {
        if (Charges < Balance.PulseMaxCharges) Charges++;
    }

    void Update()
    {
        if (!pc.InputEnabled || Time.timeScale <= 0f) return;   // nada de pulso com o jogo pausado
        if (GameInput.PulsePressed) TryPulse();
    }

    /// <summary>Dispara o pulso. Devolve quantos inimigos foram atordoados, ou -1 se não havia carga.</summary>
    public int TryPulse()
    {
        Horde horde = Horde.Instance;
        if (Charges <= 0)
        {
            Announce(horde != null ? "Sem cargas de pulso: suba de nível para recarregar"
                                   : "Sem cargas de pulso: colete cristais para recarregar");
            return -1;
        }
        Charges--;

        int stunned = 0;
        Vector3 center = transform.position;
        // Na arena, o pulso fere e empurra a horda (a "bomba" para sair de um cerco).
        if (horde != null) stunned += horde.DamageInRadius(center, Balance.PulseRadius, Balance.PulseDamage, Balance.PulseKnockback);
        foreach (EnemyBase e in EnemyBase.All)
        {
            if (e == null || !e.CanBeStunned) continue;
            Vector3 d = e.transform.position - center;
            d.y = 0f;
            if (d.magnitude > Balance.PulseRadius) continue;
            e.Stun(Balance.PulseStunTime);
            stunned++;
        }

        if (ringEffect != null)
        {
            GameObject fx = Instantiate(ringEffect, center + Vector3.up * 0.1f, Quaternion.identity);
            ExpandingRing ring = fx.GetComponent<ExpandingRing>();
            if (ring != null) ring.radius = Balance.PulseRadius;
        }
        AudioManager.Play(Sfx.Pulse);
        if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.25f, 0.15f);
        return stunned;
    }

    static void Announce(string message)
    {
        GameManager gm = GameManager.Instance;
        if (gm != null && gm.hud != null) gm.hud.Announce(message);
    }
}
