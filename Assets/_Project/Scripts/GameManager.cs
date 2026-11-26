using System.Collections;
using UnityEngine;

/// <summary>
/// Controla o estado da partida: cristais, objetivo, tempo, pausa, vitória e derrota.
/// Fluxo: MainMenu -> Game -> GameOver ou Victory (com transição suave entre as cenas).
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerController player;
    public HUDController hud;
    public int totalCrystals = 10;
    public float endDelay = 1.3f;

    public int Crystals { get; private set; }
    public float Elapsed { get; private set; }
    public bool Paused { get; private set; }
    public bool Ended { get; private set; }
    public bool AllCrystalsCollected { get { return Crystals >= totalCrystals; } }

    Health playerHealth;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        Paused = false;
        Ended = false;
    }

    void Start()
    {
        if (player != null)
        {
            playerHealth = player.GetComponent<Health>();
            playerHealth.Died += OnPlayerDied;
            playerHealth.Damaged += OnPlayerDamaged;
        }

        if (hud != null)
        {
            hud.SetCrystals(Crystals, totalCrystals);
            hud.ShowPause(false);
            hud.Announce("Colete todos os cristais e ative o portal!");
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
        }
    }

    public void AddCrystal()
    {
        Crystals++;
        if (hud != null)
        {
            hud.SetCrystals(Crystals, totalCrystals);
            if (AllCrystalsCollected) hud.Announce("Portal ativado! Vá até ele e aperte E.");
        }

        if (AllCrystalsCollected) AudioManager.Play(Sfx.PortalReady);
        else AudioManager.Play(Sfx.Collect);

        UpdateObjective();
    }

    void UpdateObjective()
    {
        if (hud == null) return;
        if (AllCrystalsCollected) hud.SetObjective("Objetivo: vá até o portal e aperte E");
        else hud.SetObjective("Objetivo: colete os cristais (" + Crystals + "/" + totalCrystals + ")");
    }

    void OnPlayerDamaged(float amount)
    {
        if (hud != null) hud.FlashDamage();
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

    public void QuitToMenu()
    {
        if (Ended) return;
        // A partida fica congelada (e muda) durante a transição: o jogador não leva dano
        // nem ouve a música voltar. O tempo volta ao normal quando a cena é descarregada
        // (OnDestroy) e o áudio no Awake do AudioManager do menu.
        Ended = true;
        if (player != null) player.InputEnabled = false;
        AudioManager.PlayUI(Sfx.Click);
        ScreenFader.LoadScene("MainMenu");
    }

    public void Win()
    {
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
        GameSession.Crystals = Crystals;
        GameSession.CrystalsTotal = totalCrystals;
        GameSession.TimeSeconds = Elapsed;
        GameSession.Reason = reason;
        GameSession.RegisterResult(won, Elapsed);

        if (player != null) player.InputEnabled = false;
        if (hud != null) hud.HidePrompt();

        StartCoroutine(LoadEndScene(won));
    }

    IEnumerator LoadEndScene(bool won)
    {
        yield return new WaitForSeconds(endDelay);
        ScreenFader.LoadScene(won ? "Victory" : "GameOver");
    }
}
