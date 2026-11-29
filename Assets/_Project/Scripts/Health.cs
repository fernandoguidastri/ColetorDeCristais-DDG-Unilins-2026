using System;
using UnityEngine;

/// <summary>Sistema de vida e dano, com pequeno tempo de invulnerabilidade após cada golpe (valores em Balance).</summary>
public class Health : MonoBehaviour
{
    public float MaxHealth { get { return Balance.PlayerMaxHealth + BonusMaxHealth; } }
    /// <summary>Vida máxima extra (melhoria "Vigor" do Modo Sobrevivência).</summary>
    public float BonusMaxHealth { get; private set; }
    public float InvulnerableTime { get { return Balance.PlayerInvulnerableTime; } }

    public float Current { get; private set; }
    public float Normalized { get { return MaxHealth <= 0f ? 0f : Current / MaxHealth; } }
    public bool IsDead { get { return Current <= 0f; } }

    public event Action<float> Damaged;
    public event Action Died;

    float lastHitTime = -999f;
    float shieldUntil = -1f;

    void Awake()
    {
        Current = MaxHealth;
    }

    /// <summary>Ignora qualquer dano pelos próximos segundos (usado pelo dash).</summary>
    public void SetInvulnerable(float seconds)
    {
        shieldUntil = Mathf.Max(shieldUntil, Time.time + seconds);
    }

    public bool TakeDamage(float amount)
    {
        if (IsDead) return false;
        if (Time.timeScale <= 0f) return false;   // sem dano com o jogo pausado
        GameManager gm = GameManager.Instance;
        if (gm != null && gm.Ended) return false; // sem dano depois que a fase terminou (ex.: entrando no portal)
        if (Time.time - lastHitTime < InvulnerableTime) return false;
        if (Time.time < shieldUntil) return false;   // dash

        lastHitTime = Time.time;
        Current = Mathf.Max(0f, Current - amount);

        if (Damaged != null) Damaged(amount);
        if (Current <= 0f && Died != null) Died();
        return true;
    }

    public void Heal(float amount)
    {
        if (IsDead) return;
        Current = Mathf.Min(MaxHealth, Current + amount);
    }

    /// <summary>Aumenta a vida máxima e recupera o mesmo tanto (melhoria "Vigor").</summary>
    public void AddMaxHealth(float amount)
    {
        if (IsDead) return;
        BonusMaxHealth += amount;
        Current = Mathf.Min(MaxHealth, Current + amount);
    }
}
