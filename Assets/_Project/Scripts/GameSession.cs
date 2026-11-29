/// <summary>
/// Resultado da última partida, que atravessa a troca de cena (fase → tela de Vitória ou Game Over).
/// O progresso salvo no computador fica no SaveSystem.
/// </summary>
public static class GameSession
{
    public static bool Won;
    public static string Reason = "";

    // Fase jogada
    public static int LevelNumber = 1;
    public static string LevelName = "";
    public static string Scene = "Level01";      // cena da fase (para "Jogar novamente")
    public static string NextScene = "";         // próxima fase (vazio se era a última)

    // Números da partida
    public static int Crystals;
    public static int CrystalsMin;
    public static int CrystalsTotal;
    public static float TimeSeconds;
    public static float TargetTime;

    // Estrelas: ★ concluir · ★ todos os cristais · ★ abaixo do tempo-meta
    public static bool StarComplete;
    public static bool StarAllCrystals;
    public static bool StarTime;
    public static bool NewRecord;

    // Cristal raro (1 por fase, escondido)
    public static bool HasRare;
    public static bool RareFound;

    // Modo Sobrevivência (arena). As 3 estrelas viram: ★ escapar pelo portal · ★ meta de abates · ★ meta de nível
    // (guardadas em StarComplete, StarAllCrystals e StarTime, para a contagem de estrelas ser a mesma).
    public static bool Survival;
    public static int Kills;
    public static int PlayerLevel;
    public static int KillGoal;
    public static int LevelGoal;
    public static float SurviveTime;

    public static int Stars
    {
        get { return (StarComplete ? 1 : 0) + (StarAllCrystals ? 1 : 0) + (StarTime ? 1 : 0); }
    }

    public static string FormatTime(float t)
    {
        int minutes = UnityEngine.Mathf.FloorToInt(t / 60f);
        int seconds = UnityEngine.Mathf.FloorToInt(t % 60f);
        return minutes.ToString("00") + ":" + seconds.ToString("00");
    }

    /// <summary>Texto de estrelas, por exemplo "★★☆".</summary>
    public static string StarString(int stars)
    {
        string s = "";
        for (int i = 0; i < 3; i++) s += i < stars ? "★" : "☆";
        return s;
    }
}
