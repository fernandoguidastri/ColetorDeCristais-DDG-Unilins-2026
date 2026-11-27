using System.Collections;
using UnityEngine;

/// <summary>
/// Controla o estado da fase: cristais, objetivo, tempo, pausa, vitória e derrota.
/// Os dados da fase (nome, mínimo de cristais, tempo-meta) vêm do componente LevelInfo.
/// Fluxo: MainMenu → LevelNN → Victory (próxima fase) ou GameOver (tentar de novo).
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerController player;
    public HUDController hud;
    public LevelInfo level;

    public int Crystals { get; private set; }
    public int MinCrystals { get; private set; }
    public int TotalCrystals { get; private set; }
    public float Elapsed { get; private set; }
    public bool Paused { get; private set; }
    public bool Ended { get; private set; }
    /// <summary>A fase tem cristal raro e o jogador já o pegou (só fica salvo se vencer a fase).</summary>
    public bool RareFound { get; private set; }

    /// <summary>O portal abre com o mínimo de cristais.</summary>
    public bool PortalUnlocked { get { return Crystals >= MinCrystals; } }
    /// <summary>Todos os cristais comuns da fase (vale uma estrela).</summary>
    public bool AllCrystalsCollected { get { return Crystals >= TotalCrystals; } }

    Health playerHealth;
    CrystalPulse pulse;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        Paused = false;
        Ended = false;

        if (level == null) level = FindAnyObjectByType<LevelInfo>();
        if (level != null)
        {
            TotalCrystals = Mathf.Max(1, level.totalCrystals);
            MinCrystals = Mathf.Clamp(level.minCrystals, 1, TotalCrystals);
        }
        else
        {
            TotalCrystals = MinCrystals = Mathf.Max(1, FindObjectsByType<Collectible>().Length);
        }
    }

    void Start()
    {
        if (player != null)
        {
            playerHealth = player.GetComponent<Health>();
            pulse = player.GetComponent<CrystalPulse>();
            playerHealth.Died += OnPlayerDied;
            playerHealth.Damaged += OnPlayerDamaged;
        }

        if (hud != null)
        {
            hud.SetCrystals(Crystals, MinCrystals, TotalCrystals);
            hud.ShowPause(false);
            string name = level != null ? level.levelName + ": " : "";
            hud.Announce(name + "colete " + MinCrystals + " cristais para abrir o portal!");
        }
        UpdateObjective();
    }

    void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.Died -= OnPlayerDied;
            playerHealth.Damaged -= OnPlayerDamaged;
        }
        if (Instance == this) Instance = null;
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Ended) return;

        if (GameInput.PausePressed) TogglePause();
        if (Paused) return;

        Elapsed += Time.deltaTime;

        if (hud != null)
        {
            hud.SetTime(Elapsed);
            if (playerHealth != null) hud.SetHealth(playerHealth.Normalized);
            if (player != null) hud.SetEnergy(player.EnergyNormalized, player.Exhausted);
            if (pulse != null) hud.SetPulse(pulse.Charges, Balance.PulseMaxCharges);

            bool chased = false;
            foreach (EnemyBase e in EnemyBase.All) if (e != null && e.IsChasing) { chased = true; break; }
            hud.SetDanger(chased);
        }
    }

    public void AddCrystal()
    {
        if (Crystals >= TotalCrystals) return;   // trava de segurança: nunca passa do total da fase
        bool wasUnlocked = PortalUnlocked;
        Crystals++;

        if (!wasUnlocked && PortalUnlocked)
        {
            AudioManager.Play(Sfx.PortalReady);
            if (hud != null)
            {
                hud.Announce(AllCrystalsCollected
                    ? "Portal liberado! Vá até ele e aperte E."
                    : "Portal liberado! Pegue os cristais extras para ganhar uma estrela.");
            }
            GameEvents.RaisePortalUnlocked();
        }
        else
        {
            AudioManager.Play(Sfx.Collect);
            if (AllCrystalsCollected && hud != null) hud.Announce("Todos os cristais coletados!");
        }

        if (hud != null) hud.SetCrystals(Crystals, MinCrystals, TotalCrystals);
        GameEvents.RaiseCrystalCollected(Crystals, MinCrystals, TotalCrystals);
        UpdateObjective();
    }

    /// <summary>Cristal raro: não conta para o portal; aparece na seleção de fases depois de vencer.</summary>
    public void CollectRare()
    {
        if (RareFound) return;
        RareFound = true;
        AudioManager.Play(Sfx.Rare);
        if (hud != null) hud.Announce("CRISTAL RARO encontrado! Vença a fase para guardá-lo.");
        if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.2f, 0.1f);
    }

    void UpdateObjective()
    {
        if (hud == null) return;
        if (!PortalUnlocked) hud.SetObjective("Objetivo: colete cristais (" + Crystals + "/" + MinCrystals + ")");
        else if (!AllCrystalsCollected) hud.SetObjective("Objetivo: vá ao portal e aperte E  ·  extras: " + Crystals + "/" + TotalCrystals);
        else hud.SetObjective("Objetivo: vá ao portal e aperte E");
    }

    void OnPlayerDamaged(float amount)
    {
        if (hud != null) hud.FlashDamage();
        GameEvents.RaisePlayerDamaged(amount);
    }

    public void TogglePause()
    {
        if (Ended) return;
        Paused = !Paused;
        Time.timeScale = Paused ? 0f : 1f;
        AudioManager.SetPaused(Paused);
        AudioManager.PlayUI(Sfx.Click);
        if (hud != null) hud.ShowPause(Paused);
    }

    public void Resume()
    {
        if (Paused) TogglePause();
    }

    /// <summary>Sai para o menu (botão da pausa).</summary>
    public void QuitToMenu()
    {
        LeaveTo("MainMenu");
    }

    /// <summary>Recomeça a fase do zero (botão da pausa).</summary>
    public void RestartLevel()
    {
        LeaveTo(level != null ? level.sceneName : gameObject.scene.name);
    }

    void LeaveTo(string sceneName)
    {
        if (Ended) return;
        // A partida fica congelada (e muda) durante a transição: o jogador não leva dano
        // nem ouve a música voltar. O tempo volta ao normal quando a cena é descarregada
        // (OnDestroy) e o áudio no Awake do AudioManager da próxima cena.
        Ended = true;
        if (player != null) player.InputEnabled = false;
        AudioManager.PlayUI(Sfx.Click);
        ScreenFader.LoadScene(sceneName);
    }

    public void Win()
    {
        if (Paused) return;   // nunca vencer com o jogo pausado (proteção extra além do Portal)
        EndGame(true, "Você chegou ao portal!");
    }

    void OnPlayerDied()
    {
        EndGame(false, "Sua vida acabou.");
    }

    void EndGame(bool won, string reason)
    {
        if (Ended) return;
        Ended = true;

        GameSession.Won = won;
        GameSession.Reason = reason;
        GameSession.Crystals = Crystals;
        GameSession.CrystalsMin = MinCrystals;
        GameSession.CrystalsTotal = TotalCrystals;
        GameSession.TimeSeconds = Elapsed;
        GameSession.LevelNumber = level != null ? level.levelNumber : 1;
        GameSession.LevelName = level != null ? level.levelName : "";
        GameSession.Scene = level != null ? level.sceneName : gameObject.scene.name;
        GameSession.NextScene = level != null ? level.nextScene : "";
        GameSession.TargetTime = level != null ? level.targetTime : 0f;

        GameSession.StarComplete = won;
        GameSession.StarAllCrystals = won && AllCrystalsCollected;
        GameSession.StarTime = won && level != null && Elapsed <= level.targetTime;
        GameSession.HasRare = level != null && level.hasRare;
        GameSession.RareFound = won && RareFound;
        GameSession.NewRecord = won && SaveSystem.RecordWin(GameSession.LevelNumber, GameSession.Stars, Elapsed, GameSession.RareFound);

        if (player != null) player.InputEnabled = false;
        if (hud != null) { hud.HidePrompt(); hud.SetDanger(false); }
        GameEvents.RaiseLevelEnded(won);

        StartCoroutine(LoadEndScene(won));
    }

    IEnumerator LoadEndScene(bool won)
    {
        yield return new WaitForSeconds(Balance.EndDelay);
        ScreenFader.LoadScene(won ? "Victory" : "GameOver");
    }
}
