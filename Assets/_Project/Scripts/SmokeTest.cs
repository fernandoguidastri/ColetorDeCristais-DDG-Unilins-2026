using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Teste automático de fumaça ("smoke test"). Só roda quando o jogo é aberto com o parâmetro -smoketest
/// (tools/unity.ps1 smoke). Percorre o jogo inteiro sem ninguém jogando:
/// menu → cada fase (pausa, coleta todos os cristais, vence) → Vitória → ... → uma derrota → Game Over → fim.
/// Erros e exceções aparecem no log do jogo; no fim ele escreve "[SmokeTest] FIM" e fecha o jogo.
/// O progresso salvo é apagado no início e no fim, para não deixar fases liberadas no computador.
/// </summary>
public class SmokeTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-smoketest") < 0) return;
        GameObject go = new GameObject("SmokeTest");
        DontDestroyOnLoad(go);
        go.AddComponent<SmokeTest>();
    }

    IEnumerator Start()
    {
        Log("início");
        SaveSystem.ResetProgress();
        yield return WaitScene("MainMenu", 10f);
        yield return new WaitForSecondsRealtime(1f);
        yield return Shot("MainMenu");

        // Painéis do menu (seleção de fases e opções)
        LevelSelect ls = FindAnyObjectByType<LevelSelect>();
        if (ls == null) Fail("menu sem LevelSelect");
        else { ls.Open(); yield return new WaitForSecondsRealtime(0.3f); yield return Shot("LevelSelect"); ls.Close(); }
        OptionsMenu om = FindAnyObjectByType<OptionsMenu>();
        if (om == null) Fail("menu sem OptionsMenu");
        else { om.Open(); yield return new WaitForSecondsRealtime(0.3f); yield return Shot("Options"); om.Close(); }

        // Percorre as fases na ordem das Build Settings.
        string scene = "Level01";
        int guard = 0;
        while (!string.IsNullOrEmpty(scene) && guard++ < 20)
        {
            SceneManager.LoadScene(scene);
            yield return WaitScene(scene, 10f);
            yield return new WaitForSecondsRealtime(1.5f);

            GameManager gm = GameManager.Instance;
            if (gm == null) { Fail("sem GameManager em " + scene); yield break; }
            yield return Shot(scene);

            gm.TogglePause();
            yield return new WaitForSecondsRealtime(0.3f);
            if (Time.timeScale != 0f) Fail("pausa não congelou o tempo em " + scene);
            if (scene == "Level01") yield return Shot("Pause");
            gm.Win();   // com o jogo pausado a vitória não pode acontecer
            if (gm.Ended) Fail("vitória aconteceu com o jogo pausado em " + scene);
            gm.TogglePause();

            int needed = gm.TotalCrystals;
            for (int i = 0; i < needed; i++) gm.AddCrystal();
            if (!gm.PortalUnlocked || !gm.AllCrystalsCollected) Fail("cristais não liberaram o portal em " + scene);
            Log(scene + ": " + gm.Crystals + "/" + gm.TotalCrystals + " cristais (mínimo " + gm.MinCrystals + ")");

            // Fotos do portal aberto e de um inimigo (conferência visual).
            Portal portal = FindAnyObjectByType<Portal>();
            if (portal != null)
            {
                yield return Teleport(gm.player, portal.transform.position + new Vector3(0f, 0f, -3f));
                yield return Shot(scene + "_Portal");
            }
            EnemyPatrol enemy = FindAnyObjectByType<EnemyPatrol>();
            if (enemy != null && scene == "Level01")
            {
                yield return Teleport(gm.player, enemy.transform.position + new Vector3(0f, 0f, -3f));
                yield return Shot(scene + "_Enemy");
            }

            yield return new WaitForSecondsRealtime(0.5f);
            gm.Win();
            // Depois de entrar no portal, nada mais pode ferir o jogador.
            Health ph = gm.player.GetComponent<Health>();
            ph.TakeDamage(9999f);
            if (ph.IsDead) Fail("jogador levou dano depois da vitória em " + scene);
            yield return WaitScene("Victory", 10f);
            yield return new WaitForSecondsRealtime(2f);
            yield return Shot("Victory_" + scene);
            Log(scene + ": vitória com " + GameSession.Stars + " estrela(s), próxima = '" + GameSession.NextScene + "'");
            scene = GameSession.NextScene;
        }

        // Derrota na primeira fase.
        SceneManager.LoadScene("Level01");
        yield return WaitScene("Level01", 10f);
        yield return new WaitForSecondsRealtime(1f);
        Health h = GameManager.Instance.player.GetComponent<Health>();
        h.TakeDamage(9999f);
        yield return WaitScene("GameOver", 10f);
        yield return new WaitForSecondsRealtime(1.5f);
        yield return Shot("GameOver");
        Log("derrota ok");

        Log("fases liberadas no fim: " + SaveSystem.UnlockedLevels + ", estrelas: " + SaveSystem.TotalStars(10));
        SaveSystem.ResetProgress();
        Log("FIM");
        Application.Quit(0);
    }

    /// <summary>Move o jogador (o CharacterController precisa estar desligado) e espera a câmera alcançá-lo.</summary>
    IEnumerator Teleport(PlayerController player, Vector3 pos)
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        player.transform.position = pos;
        cc.enabled = true;
        yield return new WaitForSecondsRealtime(1.2f);
    }

    IEnumerator WaitScene(string name, float timeout)
    {
        float end = Time.realtimeSinceStartup + timeout;
        while (SceneManager.GetActiveScene().name != name)
        {
            if (Time.realtimeSinceStartup > end) { Fail("tempo esgotado esperando a cena " + name); Application.Quit(1); yield break; }
            yield return null;
        }
    }

    /// <summary>
    /// Com o parâmetro "-smokeshots", salva uma foto da cena em Logs/smoke_*.png (ao lado da pasta do build).
    /// Renderiza a câmera numa textura; as interfaces "Overlay" são trocadas para "Camera" só durante a foto.
    /// </summary>
    IEnumerator Shot(string name)
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-smokeshots") < 0) yield break;
        yield return null;
        Camera cam = Camera.main;
        if (cam == null) yield break;

        Canvas[] canvases = FindObjectsByType<Canvas>();
        RenderMode[] modes = new RenderMode[canvases.Length];
        for (int i = 0; i < canvases.Length; i++)
        {
            modes[i] = canvases[i].renderMode;
            if (modes[i] == RenderMode.ScreenSpaceOverlay)
            {
                canvases[i].renderMode = RenderMode.ScreenSpaceCamera;
                canvases[i].worldCamera = cam;
                canvases[i].planeDistance = 1f;
            }
        }

        RenderTexture rt = new RenderTexture(1280, 720, 24);
        RenderTexture previous = cam.targetTexture;
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        Texture2D img = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        img.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        img.Apply();
        cam.targetTexture = previous;
        RenderTexture.active = null;

        for (int i = 0; i < canvases.Length; i++) canvases[i].renderMode = modes[i];

        string dir = System.IO.Path.Combine(System.IO.Directory.GetParent(Application.dataPath).Parent.FullName, "Logs");
        System.IO.Directory.CreateDirectory(dir);
        System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir, "smoke_" + name + ".png"), img.EncodeToPNG());
        Destroy(img);
        rt.Release();
        Log("foto: smoke_" + name + ".png");
    }

    static void Log(string message) { Debug.Log("[SmokeTest] " + message); }
    static void Fail(string message) { Debug.LogError("[SmokeTest] FALHA: " + message); }
}
