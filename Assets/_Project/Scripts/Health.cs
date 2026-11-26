using System;
using UnityEngine;

/// <summary>Sistema de vida e dano, com pequeno tempo de invulnerabilidade após cada golpe.</summary>
public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public float invulnerableTime = 1f;

    public float Current { get; private set; }
    public float Normalized { get { return maxHealth <= 0f ? 0f : Current / maxHealth; } }
    public bool IsDead { get { return Current <= 0f; } }

    public event Action<float> Damaged;
    public event Action Died;

    float lastHitTime = -999f;

    void Awake()
    {
        Current = maxHealth;
    }

    public bool TakeDamage(float amount)
    {
        if (IsDead) return false;
        if (Time.timeScale <= 0f) return false;   // sem dano com o jogo pausado
        if (Time.time - lastHitTime < invulnerableTime) return false;

        lastHitTime = Time.time;
        Current = Mathf.Max(0f, Current - amount);

        if (Damaged != null) Damaged(amount);
        if (Current <= 0f && Died != null) Died();
        return true;
    }

    public void Heal(float amount)
    {
        if (IsDead) return;
        Current = Mathf.Min(maxHealth, Current + amount);
    }
}
