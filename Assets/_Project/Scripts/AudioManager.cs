using UnityEngine;

/// <summary>
/// Efeitos sonoros do jogo. Cada nome corresponde a um arquivo Audio/Sfx_Nome.wav gerado pelo AudioSynth;
/// o construtor monta o array sfxClips do AudioManager na ordem deste enum. Som novo: acrescente aqui
/// e crie a função correspondente no AudioSynth.
/// </summary>
public enum Sfx
{
    Collect,
    Heal,
    Hurt,
    Spike,
    Alert,
    PortalReady,
    Win,
    Lose,
    Click,
    Dash,
    Pulse,
    Charge,
    Suspect,
    Door,
    Lever,
    Rare,
    LaserHum,     // loop: tocado pelo próprio laser (AudioSource dele)
    Growl,
    // Modo Sobrevivência
    Shoot,        // Estilhaço de Cristal
    EnemyHit,
    EnemyDie,
    Gem,          // cristal de experiência coletado
    LevelUp,
    Nova,         // Onda de Choque
    Beam,         // Raio de Cristal
    Hover         // mouse passando sobre um botão
}

/// <summary>
/// Toca a música de fundo e os efeitos sonoros. Existe um AudioManager por cena
/// (criado pelo construtor do projeto). Se ele não existir, as chamadas simplesmente não fazem nada.
/// Os sons são sintetizados por código (autoria própria): veja AudioSynth.cs na pasta Editor.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public AudioClip[] sfxClips;
    public AudioClip music;
    [Range(0f, 1f)] public float musicVolume = 0.3f;
    [Range(0f, 1f)] public float sfxVolume = 0.8f;

    AudioSource musicSource;
    AudioSource sfxSource;
    AudioSource uiSource;

    void Awake()
    {
        Instance = this;
        AudioListener.pause = false;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;
        musicSource.volume = musicVolume * SaveSystem.MusicVolume;
        musicSource.clip = music;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;

        // Os sons de interface continuam tocando mesmo com o jogo pausado.
        uiSource = gameObject.AddComponent<AudioSource>();
        uiSource.playOnAwake = false;
        uiSource.spatialBlend = 0f;
        uiSource.ignoreListenerPause = true;

        if (music != null) musicSource.Play();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        AudioListener.pause = false;
    }

    public static void Play(Sfx sfx, float volume = 1f)
    {
        if (Instance == null) return;
        Instance.PlayOn(Instance.sfxSource, sfx, volume);
    }

    static readonly float[] lastPlayed = new float[64];

    /// <summary>
    /// Toca o som só se ele não tocou nos últimos "minInterval" segundos. Na arena, dezenas de inimigos
    /// podem morrer no mesmo instante: sem esse limite, os sons se somariam num chiado alto.
    /// </summary>
    public static void PlayLimited(Sfx sfx, float volume, float minInterval)
    {
        int i = (int)sfx;
        if (i < lastPlayed.Length)
        {
            float now = Time.unscaledTime;
            if (now - lastPlayed[i] < minInterval && now >= lastPlayed[i]) return;
            lastPlayed[i] = now;
        }
        Play(sfx, volume);
    }

    public static void PlayUI(Sfx sfx)
    {
        PlayUI(sfx, 1f);
    }

    public static void PlayUI(Sfx sfx, float volume)
    {
        if (Instance == null) return;
        Instance.PlayOn(Instance.uiSource, sfx, volume);
    }

    public static void SetPaused(bool paused)
    {
        AudioListener.pause = paused;
    }

    /// <summary>Reaplica o volume da música depois de uma mudança nas Opções (os efeitos leem o valor a cada som).</summary>
    public static void ApplyVolumes()
    {
        if (Instance == null || Instance.musicSource == null) return;
        Instance.musicSource.volume = Instance.musicVolume * SaveSystem.MusicVolume;
    }

    void PlayOn(AudioSource source, Sfx sfx, float volume)
    {
        int i = (int)sfx;
        if (sfxClips == null || i < 0 || i >= sfxClips.Length || sfxClips[i] == null) return;
        source.PlayOneShot(sfxClips[i], Mathf.Clamp01(volume) * sfxVolume * SaveSystem.SfxVolume);
    }
}
