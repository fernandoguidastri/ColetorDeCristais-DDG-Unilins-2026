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
        CreditsPanel cp = FindAnyObjectByType<CreditsPanel>();
        if (cp == null) Fail("menu sem CreditsPanel");
        else { cp.Open(); yield return new WaitForSecondsRealtime(0.3f); yield return Shot("Credits"); cp.Close(); }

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

        // Modo Sobrevivência (arena).
        yield return ArenaTest();

        Log("fases liberadas no fim: " + SaveSystem.UnlockedLevels + ", estrelas: " + SaveSystem.TotalStars(10));
        SaveSystem.ResetProgress();
        Log("FIM");
        Application.Quit(0);
    }

    /// <summary>
    /// Modo Sobrevivência: a horda nasce, encostar machuca, as armas matam, os cristais dão experiência,
    /// a tela de nível para o jogo (e a pausa por cima dela não solta o tempo), o pulso fere,
    /// o portal abre no fim do tempo, a vitória salva o recorde e a derrota leva ao Game Over.
    /// </summary>
    IEnumerator ArenaTest()
    {
        const string scene = "Arena01";
        SceneManager.LoadScene(scene);
        yield return WaitScene(scene, 10f);
        yield return new WaitForSecondsRealtime(1f);

        GameManager gm = GameManager.Instance;
        SurvivalDirector dir = SurvivalDirector.Instance;
        Horde horde = Horde.Instance;
        if (gm == null || dir == null || horde == null || !gm.IsSurvival) { Fail("arena sem GameManager, SurvivalDirector ou Horde"); yield break; }
        PlayerController pc = gm.player;
        Health health = pc.GetComponent<Health>();
        PlayerWeapons weapons = pc.GetComponent<PlayerWeapons>();
        CrystalPulse pulse = pc.GetComponent<CrystalPulse>();
        if (weapons == null) { Fail("jogador sem PlayerWeapons na arena"); yield break; }

        // 1. A horda nasce sozinha.
        float end = Time.realtimeSinceStartup + 6f;
        while (horde.Active.Count == 0 && Time.realtimeSinceStartup < end) yield return null;
        if (horde.Active.Count == 0) Fail("nenhum inimigo nasceu na arena");
        else Log("arena: " + horde.Active.Count + " inimigo(s) nasceram sozinhos");
        yield return Shot("Arena");

        // 2. Encostar num inimigo machuca.
        float before = health.Current;
        horde.Spawn(EnemyKind.Crawler, pc.transform.position + new Vector3(0.6f, 0f, 0f), 1f);
        yield return new WaitForSecondsRealtime(0.5f);
        if (health.Current >= before) Fail("encostar num inimigo da horda não causou dano");
        else Log("arena: contato causou " + Mathf.RoundToInt(before - health.Current) + " de dano");
        health.Heal(999f);

        // 3. A arma inicial (Estilhaço) derrota inimigos, que deixam cristais de experiência.
        health.SetInvulnerable(6f);
        int kills = horde.Kills;
        for (int i = 0; i < 4; i++) horde.Spawn(EnemyKind.Crawler, pc.transform.position + new Vector3(-3f + i * 2f, 0f, 4f), 1f);
        end = Time.realtimeSinceStartup + 5f;
        while (horde.Kills <= kills && Time.realtimeSinceStartup < end)
        {
            if (dir.levelUpPanel.IsOpen) dir.levelUpPanel.Choose(0);
            yield return null;
        }
        if (horde.Kills <= kills) Fail("o Estilhaço não derrotou nenhum inimigo");
        else Log("arena: Estilhaço derrotou " + (horde.Kills - kills) + " inimigo(s); cristais no chão: " + horde.GemCount);
        int xpBefore = dir.Xp + dir.PlayerLevel * 1000;
        horde.PullAllGems();
        yield return WaitArena(1f, dir.levelUpPanel);
        if (dir.Xp + dir.PlayerLevel * 1000 <= xpBefore) Fail("os cristais de experiência não foram coletados");

        // 4. Subir de nível abre a escolha e para o jogo; a pausa por cima não solta o tempo.
        dir.AddXp(dir.XpToNext - dir.Xp);
        yield return null;
        LevelUpPanel panel = dir.levelUpPanel;
        if (!panel.IsOpen || Time.timeScale != 0f || !gm.Choosing) Fail("subir de nível não abriu a escolha com o jogo parado");
        yield return Shot("Arena_LevelUp");
        gm.TogglePause();
        gm.TogglePause();
        if (Time.timeScale != 0f) Fail("sair da pausa soltou o tempo com a escolha de melhoria aberta");
        gm.Win();
        if (gm.Ended) Fail("vitória aconteceu durante a escolha de melhoria");
        UpgradeId pick = panel.Options[0];
        int levelBefore = weapons.GetLevel(pick);
        panel.Choose(0);
        yield return null;
        if (panel.IsOpen && dir.PendingLevelUps == 0) Fail("a escolha de melhoria não fechou");
        if (pick != UpgradeId.Heal && weapons.GetLevel(pick) != levelBefore + 1) Fail("a melhoria escolhida (" + pick + ") não subiu de nível");
        if (Time.timeScale != 1f) Fail("o tempo não voltou depois da escolha de melhoria");
        Log("arena: nível " + dir.PlayerLevel + ", escolheu " + pick);

        // 5. Vários níveis de uma vez: as escolhas abrem em sequência. Todas as armas ganham níveis.
        dir.AddXp(3000);
        int picks = 0;
        while (panel.IsOpen && picks < 40)
        {
            // Prefere armas, para testar todas.
            int choice = 0;
            for (int i = 0; i < panel.Options.Count; i++) if (Upgrades.IsWeapon(panel.Options[i])) { choice = i; break; }
            panel.Choose(choice);
            picks++;
            yield return null;
        }
        if (panel.IsOpen) Fail("escolhas de melhoria não terminaram");
        Log("arena: " + picks + " escolhas seguidas, nível " + dir.PlayerLevel + " | " + weapons.Summary());

        // 6. Muitos inimigos com todas as armas: sem erros (o log acusa exceções).
        health.SetInvulnerable(8f);
        for (int i = 0; i < 150; i++) horde.SpawnAroundPlayer(i % 8 == 0 ? EnemyKind.Brute : EnemyKind.Crawler, 3f, 14f, 1f);
        yield return WaitArena(2.5f, panel);
        yield return Shot("Arena_Horde");
        Log("arena: " + horde.Active.Count + " inimigos vivos, " + horde.Kills + " abates");

        // 7. O pulso (Q) fere a horda.
        for (int i = 0; i < 3; i++) horde.Spawn(EnemyKind.Brute, pc.transform.position + Quaternion.Euler(0f, i * 120f, 0f) * new Vector3(0f, 0f, 2.5f), 5f);
        int hits = pulse.TryPulse();
        if (hits < 1) Fail("o pulso não atingiu a horda (resultado " + hits + ")");
        else Log("arena: pulso atingiu " + hits + " inimigo(s)");

        // 8. Fim do tempo: o portal abre (com chefes) e a vitória salva o recorde.
        health.SetInvulnerable(9999f);
        yield return WaitArena(0.2f, panel);
        gm.DebugSetElapsed(dir.Duration + 0.1f);
        yield return WaitArena(0.5f, panel);
        if (!dir.PortalOpen || !gm.PortalUnlocked) Fail("o portal não abriu no fim do tempo");
        if (horde.StrongestBoss() == null) Fail("nenhum Guardião apareceu com o portal");
        yield return Shot("Arena_PortalOpen");
        Portal portal = FindAnyObjectByType<Portal>();
        yield return Teleport(pc, portal.transform.position + new Vector3(0f, 0f, -3f), 0.1f);
        yield return WaitArena(1f, panel);
        yield return Shot("Arena_Portal");
        yield return WaitArena(0.1f, panel);
        gm.Win();
        health.TakeDamage(9999f);
        if (health.IsDead) Fail("jogador levou dano depois da vitória na arena");
        yield return WaitScene("Victory", 10f);
        yield return new WaitForSecondsRealtime(2f);
        yield return Shot("Victory_Arena");
        if (!GameSession.Survival || SaveSystem.ArenaWins < 1) Fail("vitória na arena não foi registrada");
        Log("arena: vitória com " + GameSession.Stars + " estrela(s), " + GameSession.Kills + " abates, nível " + GameSession.PlayerLevel);

        // 9. Derrota na arena: Game Over com os números da partida.
        SceneManager.LoadScene(scene);
        yield return WaitScene(scene, 10f);
        yield return new WaitForSecondsRealtime(0.5f);
        yield return WaitArena(1.5f, SurvivalDirector.Instance.levelUpPanel);
        GameManager.Instance.player.GetComponent<Health>().TakeDamage(9999f);
        yield return WaitScene("GameOver", 10f);
        yield return new WaitForSecondsRealtime(1.5f);
        yield return Shot("GameOver_Arena");
        if (!GameSession.Survival || SaveSystem.ArenaBestTime <= 0f) Fail("derrota na arena não registrou o recorde");
        Log("arena: derrota ok (recorde " + GameSession.FormatTime(SaveSystem.ArenaBestTime) + ", " + SaveSystem.ArenaBestKills + " abates)");
    }

    /// <summary>Espera na arena; se a tela de nível abrir (inimigos derrotados dão experiência), escolhe a 1ª opção.</summary>
    IEnumerator WaitArena(float seconds, LevelUpPanel panel)
    {
        float end = Time.realtimeSinceStartup + seconds;
        do
        {
            if (panel.IsOpen) panel.Choose(0);
            yield return null;
        } while (Time.realtimeSinceStartup < end || panel.IsOpen);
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
