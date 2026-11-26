using UnityEngine;

/// <summary>
/// Salvamento do progresso e das opções (PlayerPrefs, no registro do Windows).
/// As chaves têm o prefixo versionado "cdc.v2." para não misturar com dados de versões antigas.
/// As fases são numeradas a partir de 1, na ordem dos arquivos LevelNN.txt.
/// </summary>
public static class SaveSystem
{
    const string Prefix = "cdc.v2.";
    const string UnlockedKey = Prefix + "unlocked";
    const string MusicKey = Prefix + "opt.music";
    const string SfxKey = Prefix + "opt.sfx";
    const string QualityKey = Prefix + "opt.quality";

    static string StarsKey(int level) { return Prefix + "L" + level + ".stars"; }
    static string TimeKey(int level) { return Prefix + "L" + level + ".time"; }

    // ---------------- Progresso ----------------

    /// <summary>Quantas fases estão liberadas (no mínimo a primeira).</summary>
    public static int UnlockedLevels { get { return Mathf.Max(1, PlayerPrefs.GetInt(UnlockedKey, 1)); } }

    public static bool IsUnlocked(int level) { return level <= UnlockedLevels; }

    /// <summary>Melhor número de estrelas já obtido na fase (0 a 3).</summary>
    public static int GetStars(int level) { return PlayerPrefs.GetInt(StarsKey(level), 0); }

    /// <summary>Melhor tempo de vitória na fase, em segundos, ou -1 se ainda não venceu.</summary>
    public static float GetBestTime(int level) { return PlayerPrefs.GetFloat(TimeKey(level), -1f); }

    public static int TotalStars(int levelCount)
    {
        int total = 0;
        for (int i = 1; i <= levelCount; i++) total += GetStars(i);
        return total;
    }

    /// <summary>Registra uma vitória: guarda estrelas e tempo (se forem melhores) e libera a próxima fase.
    /// Retorna true se o tempo foi um novo recorde.</summary>
    public static bool RecordWin(int level, int stars, float time)
    {
        if (stars > GetStars(level)) PlayerPrefs.SetInt(StarsKey(level), stars);

        bool newRecord = false;
        float best = GetBestTime(level);
        if (best < 0f || time < best)
        {
            PlayerPrefs.SetFloat(TimeKey(level), time);
            newRecord = best >= 0f;   // a primeira vitória não conta como "novo recorde"
        }

        if (level + 1 > UnlockedLevels) PlayerPrefs.SetInt(UnlockedKey, level + 1);
        PlayerPrefs.Save();
        return newRecord;
    }

    /// <summary>Apaga o progresso (fases, estrelas e tempos). As opções são mantidas.</summary>
    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(UnlockedKey);
        for (int i = 1; i <= 20; i++)
        {
            PlayerPrefs.DeleteKey(StarsKey(i));
            PlayerPrefs.DeleteKey(TimeKey(i));
        }
        PlayerPrefs.Save();
    }

    // ---------------- Opções ----------------

    static float? musicVolume;
    static float? sfxVolume;

    /// <summary>Volume da música escolhido nas Opções (0 a 1).</summary>
    public static float MusicVolume
    {
        get { if (!musicVolume.HasValue) musicVolume = PlayerPrefs.GetFloat(MusicKey, 1f); return musicVolume.Value; }
        set { musicVolume = Mathf.Clamp01(value); PlayerPrefs.SetFloat(MusicKey, musicVolume.Value); PlayerPrefs.Save(); }
    }

    /// <summary>Volume dos efeitos sonoros escolhido nas Opções (0 a 1).</summary>
    public static float SfxVolume
    {
        get { if (!sfxVolume.HasValue) sfxVolume = PlayerPrefs.GetFloat(SfxKey, 1f); return sfxVolume.Value; }
        set { sfxVolume = Mathf.Clamp01(value); PlayerPrefs.SetFloat(SfxKey, sfxVolume.Value); PlayerPrefs.Save(); }
    }

    /// <summary>Nível de qualidade gráfica (índice de QualitySettings).</summary>
    public static int Quality
    {
        get { return PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel()); }
        set { PlayerPrefs.SetInt(QualityKey, value); PlayerPrefs.Save(); }
    }

    /// <summary>Aplica a qualidade salva ao abrir o jogo. Resolução e tela cheia o próprio Unity já lembra.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ApplyOnStartup()
    {
        musicVolume = null;
        sfxVolume = null;
        if (PlayerPrefs.HasKey(QualityKey))
        {
            int q = Mathf.Clamp(PlayerPrefs.GetInt(QualityKey), 0, QualitySettings.names.Length - 1);
            if (q != QualitySettings.GetQualityLevel()) QualitySettings.SetQualityLevel(q, true);
        }
    }
}
