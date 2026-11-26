using UnityEngine;

/// <summary>Dados que atravessam as cenas (resultado da partida) e o recorde salvo no computador.</summary>
public static class GameSession
{
    public static bool Won;
    public static int Crystals;
    public static int CrystalsTotal = 10;
    public static float TimeSeconds;
    public static string Reason = "";
    public static bool NewRecord;

    const string BestTimeKey = "CC_BestTime";

    /// <summary>Melhor tempo de vitória (segundos) ou -1 se ainda não houver.</summary>
    public static float BestTime
    {
        get { return PlayerPrefs.GetFloat(BestTimeKey, -1f); }
    }

    /// <summary>Guarda o tempo se for o melhor até agora (apenas para vitórias).</summary>
    public static void RegisterResult(bool won, float time)
    {
        NewRecord = false;
        if (!won) return;

        float best = BestTime;
        if (best < 0f || time < best)
        {
            PlayerPrefs.SetFloat(BestTimeKey, time);
            PlayerPrefs.Save();
            NewRecord = true;
        }
    }

    public static string FormatTime(float t)
    {
        int minutes = Mathf.FloorToInt(t / 60f);
        int seconds = Mathf.FloorToInt(t % 60f);
        return minutes.ToString("00") + ":" + seconds.ToString("00");
    }
}
