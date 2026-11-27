using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;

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
            if (scene == "Level01") yield return CheckQuality();

            // Caçador começa dormindo; laser ligado machuca.
            EnemyHunter hunter = FindAnyObjectByType<EnemyHunter>();
            if (hunter != null && hunter.CurrentState != EnemyBase.State.Idle) Fail("caçador não começou dormindo em " + scene);
            Laser laser = FindAnyObjectByType<Laser>();
            if (laser != null) yield return CheckLaser(gm, laser, scene);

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
            // Dash: gasta energia.
            PlayerController pc = gm.player;
            float energyBefore = pc.Energy;
            if (!pc.TryDash(Vector3.right)) Fail("dash não aconteceu em " + scene);
            else if (pc.Energy > energyBefore - Balance.DashCost + 0.5f) Fail("dash não gastou energia em " + scene);
            yield return new WaitForSecondsRealtime(0.4f);

            // Vigia: com o jogador logo à frente, persegue ("!"). Depois o pulso o atordoa.
            EnemyPatrol enemy = FindAnyObjectByType<EnemyPatrol>();
            if (enemy != null)
            {
                Vector3 spot = ClearSpotInFront(enemy, 3f);
                yield return Teleport(pc, spot, 0.4f);
                if (!enemy.IsChasing) Fail("vigia não perseguiu o jogador à sua frente em " + scene + " (estado " + enemy.CurrentState + ")");
                if (scene == "Level01") yield return Shot(scene + "_Enemy");

                CrystalPulse pulse = pc.GetComponent<CrystalPulse>();
                int stunned = pulse.TryPulse();
                if (stunned < 1 || !enemy.IsStunned) Fail("pulso não atordoou o vigia em " + scene);
                Log(scene + ": vigia perseguiu e o pulso atordoou " + stunned + " inimigo(s)");
                yield return new WaitForSecondsRealtime(0.2f);
                if (scene == "Level01") yield return Shot(scene + "_Stun");
            }

            // Alavancas abrem as portas.
            Lever[] levers = FindObjectsByType<Lever>();
            foreach (Lever lever in levers)
            {
                if (lever.door == null || lever.door.IsOpen || !lever.door.blocker.enabled) Fail("porta já aberta ou sem ligação em " + scene);
                yield return Teleport(pc, lever.transform.position + new Vector3(0f, 0f, 1.2f), 0.8f);
                yield return Shot(scene + "_Lever");
                lever.Pull();
                if (!lever.door.IsOpen || lever.door.blocker.enabled) Fail("alavanca não abriu a porta em " + scene);
            }
            if (levers.Length > 0) Log(scene + ": " + levers.Length + " alavanca(s) abriram a(s) porta(s)");

            // Caçador: com o jogador por perto, acorda ("!") e persegue.
            Health health = pc.GetComponent<Health>();
            if (hunter != null)
            {
                health.Heal(999f);
                if (hunter.CurrentState == EnemyBase.State.Idle)
                {
                    // Foto do caçador dormindo, de fora do círculo de percepção.
                    yield return Teleport(pc, ClearSpotInFront(hunter, Balance.HunterSenseRadius + 2f), 0.8f);
                    yield return Shot(scene + "_HunterSleep");
                }
                Vector3 spot = ClearSpotInFront(hunter, 3f);
                yield return Teleport(pc, spot, Balance.HunterWakeTime + 0.5f);
                if (!hunter.IsChasing) Fail("caçador não acordou com o jogador por perto em " + scene + " (estado " + hunter.CurrentState + ")");
                else Log(scene + ": caçador acordou e perseguiu");
                yield return Shot(scene + "_Hunter");
            }

            // Cristal raro: pegar e, depois da vitória, conferir que ficou salvo.
            Collectible rare = null;
            foreach (Collectible c in FindObjectsByType<Collectible>()) if (c.type == CollectibleType.RareCrystal) rare = c;
            if (rare != null)
            {
                health.Heal(999f);
                yield return Teleport(pc, rare.transform.position, 0.6f);
                if (!gm.RareFound) Fail("cristal raro não foi coletado em " + scene);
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
            if (GameSession.HasRare)
            {
                if (!SaveSystem.GetRare(GameSession.LevelNumber)) Fail("cristal raro não ficou salvo em " + scene);
                else Log(scene + ": cristal raro salvo");
            }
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
    IEnumerator Teleport(PlayerController player, Vector3 pos, float wait = 1.2f)
    {
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        player.transform.position = pos;
        cc.enabled = true;
        yield return new WaitForSecondsRealtime(wait);
    }

    /// <summary>Um ponto livre a "distance" metros do inimigo; o inimigo é virado para ele.</summary>
    static Vector3 ClearSpotInFront(EnemyBase enemy, float distance)
    {
        Vector3 origin = enemy.transform.position + Vector3.up;
        for (int i = 0; i < 8; i++)
        {
            Vector3 dir = Quaternion.Euler(0f, i * 45f, 0f) * enemy.transform.forward;
            if (Physics.SphereCast(origin, 0.5f, dir, out RaycastHit hit, distance + 1f, ~0, QueryTriggerInteraction.Ignore)
                && !hit.collider.CompareTag("Player")) continue;
            enemy.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
            return enemy.transform.position + dir * distance;
        }
        return enemy.transform.position + enemy.transform.forward * distance;
    }

    /// <summary>Espera o laser ligar, coloca o jogador no feixe e confere o dano. Depois cura e volta ao início.</summary>
    IEnumerator CheckLaser(GameManager gm, Laser laser, string scene)
    {
        Health h = gm.player.GetComponent<Health>();
        Vector3 start = gm.player.transform.position;
        float end = Time.realtimeSinceStartup + 6f;
        while (!laser.IsOn && Time.realtimeSinceStartup < end) yield return null;

        float before = h.Current;
        yield return Teleport(gm.player, laser.Midpoint - Vector3.up * laser.Midpoint.y, 0.25f);
        if (h.Current >= before) Fail("laser ligado não causou dano em " + scene);
        else Log(scene + ": laser causou " + Mathf.RoundToInt(before - h.Current) + " de dano");
        yield return Shot(scene + "_Laser");

        yield return Teleport(gm.player, start, 0.1f);
        h.Heal(999f);
    }

    /// <summary>Qualidade Baixa desliga pós-processamento e sombra; Alta volta tudo.</summary>
    IEnumerator CheckQuality()
    {
        int saved = SaveSystem.Quality;
        UniversalAdditionalCameraData data = Camera.main.GetUniversalAdditionalCameraData();
        GameObject lampGo = GameObject.Find("Flashlight");
        Light lamp = lampGo != null ? lampGo.GetComponent<Light>() : null;

        SaveSystem.Quality = 2;
        GraphicsQuality.Apply();
        if (data.renderPostProcessing || (lamp != null && lamp.shadows != LightShadows.None)) Fail("qualidade Baixa não foi aplicada");
        yield return Shot("Level01_QualidadeBaixa");

        SaveSystem.Quality = 0;
        GraphicsQuality.Apply();
        if (!data.renderPostProcessing || (lamp != null && lamp.shadows != LightShadows.Soft)) Fail("qualidade Alta não voltou");
        SaveSystem.Quality = saved;
        GraphicsQuality.Apply();
        Log("qualidade gráfica Alta/Baixa ok");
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
