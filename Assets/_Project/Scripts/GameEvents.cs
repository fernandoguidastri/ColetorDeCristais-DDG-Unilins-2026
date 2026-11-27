using System;
using UnityEngine;

/// <summary>
/// Eventos globais do jogo. Quem causa algo "avisa" aqui, e quem se interessa (HUD, áudio, câmera)
/// se inscreve, sem que um precise conhecer o outro (desacoplamento).
/// Quem se inscreve deve cancelar a inscrição no OnDestroy.
/// </summary>
public static class GameEvents
{
    /// <summary>Cristal coletado: (quantidade atual, mínimo para o portal, total da fase).</summary>
    public static event Action<int, int, int> CrystalCollected;

    /// <summary>O jogador atingiu o mínimo de cristais e o portal foi liberado.</summary>
    public static event Action PortalUnlocked;

    /// <summary>O jogador levou dano (quantidade).</summary>
    public static event Action<float> PlayerDamaged;

    /// <summary>Um inimigo viu o jogador e começou a perseguir (posição do inimigo).</summary>
    public static event Action<Vector3> EnemyAlerted;

    /// <summary>A fase terminou (true = vitória).</summary>
    public static event Action<bool> LevelEnded;

    /// <summary>O jogador fez barulho (posição, raio em metros). Inimigos dentro do raio vão investigar.</summary>
    public static event Action<Vector3, float> Noise;

    public static void RaiseNoise(Vector3 position, float radius) { if (Noise != null) Noise(position, radius); }

    public static void RaiseCrystalCollected(int current, int min, int total) { if (CrystalCollected != null) CrystalCollected(current, min, total); }
    public static void RaisePortalUnlocked() { if (PortalUnlocked != null) PortalUnlocked(); }
    public static void RaisePlayerDamaged(float amount) { if (PlayerDamaged != null) PlayerDamaged(amount); }
    public static void RaiseEnemyAlerted(Vector3 position) { if (EnemyAlerted != null) EnemyAlerted(position); }
    public static void RaiseLevelEnded(bool won) { if (LevelEnded != null) LevelEnded(won); }

    /// <summary>Limpa as inscrições ao iniciar o jogo (caso o editor esteja com "Enter Play Mode" rápido).</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetAll()
    {
        CrystalCollected = null;
        PortalUnlocked = null;
        PlayerDamaged = null;
        EnemyAlerted = null;
        LevelEnded = null;
        Noise = null;
    }
}
