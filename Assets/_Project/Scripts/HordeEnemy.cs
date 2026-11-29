using UnityEngine;

/// <summary>Tipos de inimigo da horda (Modo Sobrevivência). Os números de cada um ficam em Balance.</summary>
public enum EnemyKind
{
    Crawler,    // Rastejante: fraco e lento, vem em grande número
    Runner,     // Corredor: rápido (quase a velocidade do jogador andando)
    Brute,      // Brutamontes: lento, muita vida, quase não é empurrado
    Boss        // Guardião: chefe enorme (meio da partida e abertura do portal)
}

/// <summary>
/// Um inimigo da horda. Diferente dos inimigos do Modo Exploração (EnemyBase), ele NÃO tem Update próprio,
/// visão nem física: o Horde move todos de uma vez num só laço, o que permite centenas na tela.
/// Os objetos são reaproveitados (pool): ao morrer, o inimigo só é desligado e volta para a fila.
/// </summary>
public class HordeEnemy : MonoBehaviour
{
    [Header("Preenchido pelo construtor")]
    public EnemyKind kind;
    public Transform model;          // parte visual (balança enquanto anda)
    public Renderer[] renderers;     // trocam de material por um instante ao levar dano

    // Estado (não aparece no Inspector)
    [System.NonSerialized] public float health;
    [System.NonSerialized] public float maxHealth;
    [System.NonSerialized] public float speed;
    [System.NonSerialized] public float damage;
    [System.NonSerialized] public float radius;
    [System.NonSerialized] public int xp;
    [System.NonSerialized] public int index = -1;            // posição na lista Horde.Active (-1 = morto)
    [System.NonSerialized] public Vector3 knockback;          // empurrão recebido (perde força com o tempo)
    [System.NonSerialized] public float orbitHitTime = -99f;  // último golpe da Órbita de Cristais
    [System.NonSerialized] public float bobPhase;

    Material[] originals;
    float flashTimer;

    public bool Alive { get { return index >= 0; } }
    public bool IsBoss { get { return kind == EnemyKind.Boss; } }

    void Awake()
    {
        originals = new Material[renderers.Length];
        for (int i = 0; i < renderers.Length; i++) originals[i] = renderers[i].sharedMaterial;
    }

    /// <summary>Prepara o inimigo para nascer: vida (mais forte com o passar do tempo), velocidade, dano...</summary>
    public void ResetStats(float healthMultiplier)
    {
        int k = (int)kind;
        maxHealth = health = Balance.EnemyHealth[k] * healthMultiplier;
        speed = Balance.EnemySpeed[k] * Random.Range(0.92f, 1.08f);   // leve variação: a horda não anda em bloco
        damage = Balance.EnemyDamage[k];
        radius = Balance.EnemyRadius[k];
        xp = Balance.EnemyXp[k];
        knockback = Vector3.zero;
        orbitHitTime = -99f;
        bobPhase = Random.value * 10f;
        if (flashTimer > 0f) RestoreMaterials();
        flashTimer = 0f;
    }

    /// <summary>Pisca em branco ao levar dano (troca o material por um instante).</summary>
    public void Flash(Material flash)
    {
        if (flash == null) return;
        if (flashTimer <= 0f)
            for (int i = 0; i < renderers.Length; i++) renderers[i].sharedMaterial = flash;
        flashTimer = 0.08f;
    }

    public void UpdateFlash(float dt)
    {
        if (flashTimer <= 0f) return;
        flashTimer -= dt;
        if (flashTimer <= 0f) RestoreMaterials();
    }

    void RestoreMaterials()
    {
        for (int i = 0; i < renderers.Length; i++) renderers[i].sharedMaterial = originals[i];
    }
}
