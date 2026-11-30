using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Parte do construtor que monta as telas: menu principal (com seleção de fases e opções),
/// HUD e pausa das fases e as telas de Vitória e Game Over.
/// Layout de referência: 1920 x 1080 (CanvasScaler).
/// </summary>
public static partial class ProjectBuilder
{
    static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    // =====================================================================
    //  CENA: TELA INICIAL
    // =====================================================================
    static void BuildMenuScene()
    {
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Palette pal = GetPalette("azul");
        Camera cam = SetupEnvironment(pal.ambient, new Color(0.015f, 0.025f, 0.06f), true);
        cam.transform.position = new Vector3(0f, 2.5f, -8f);
        cam.transform.rotation = Quaternion.identity;
        RenderSettings.sun.intensity = 0.35f;
        RenderSettings.sun.color = pal.sun;
        AddPostProcessing(cam, pal);

        // Fundo animado: cristal girando, aglomerados de cristais, rochas e poeira brilhante.
        GameObject crystal = (GameObject)PrefabUtility.InstantiatePrefab(prefabs["Crystal"]);
        crystal.name = "Crystal_Menu";
        crystal.transform.position = new Vector3(3.8f, -0.5f, 0f);
        crystal.transform.localScale = new Vector3(2.5f, 2.5f, 2.5f);

        Transform scenery = new GameObject("MenuScenery").transform;
        MeshObject("ClusterA", scenery, "Mesh_Cluster_0", M("Mat_Decor_azul"), new Vector3(1.6f, -0.6f, 2.5f), Vector3.one * 1.8f, new Vector3(0f, 30f, -15f));
        MeshObject("ClusterB", scenery, "Mesh_Cluster_1", M("Mat_Decor_azul"), new Vector3(6.4f, -0.6f, 2f), Vector3.one * 2.2f, new Vector3(0f, 200f, 12f));
        MeshObject("ClusterC", scenery, "Mesh_Cluster_2", M("Mat_Crystal"), new Vector3(4.5f, -0.6f, 4.5f), Vector3.one * 1.5f, new Vector3(0f, 90f, 0f));
        MeshObject("RockA", scenery, "Mesh_Rock_0", M("Mat_Rock"), new Vector3(2.4f, -0.7f, 1f), Vector3.one * 1.6f, new Vector3(0f, 40f, 0f));
        MeshObject("RockB", scenery, "Mesh_Rock_2", M("Mat_Rock"), new Vector3(5.6f, -0.7f, 0.6f), Vector3.one * 1.3f, new Vector3(0f, 120f, 0f));
        BuildDustParticles(scenery);
        scenery.Find("Dust").position = new Vector3(3.8f, 1.5f, 1f);

        GameObject menuLight = new GameObject("CrystalLight");
        menuLight.transform.position = new Vector3(3.8f, 2f, -1.5f);
        Light ml = menuLight.AddComponent<Light>();
        ml.type = LightType.Point;
        ml.color = new Color(0.35f, 0.85f, 1f);
        ml.range = 10f;
        ml.intensity = 8f;

        Canvas canvas = CreateCanvas("MenuCanvas");
        Vector2 left = new Vector2(0f, 0.5f);

        // Sombra da esquerda para a direita: o texto e os botões ficam legíveis sobre a cena 3D.
        Image shade = MakeImage("LeftShade", canvas.transform, new Color(0f, 0.01f, 0.03f, 0.8f));
        shade.sprite = uiFade;
        shade.raycastTarget = false;
        RectTransform sr = shade.rectTransform;
        sr.anchorMin = new Vector2(0f, 0f);
        sr.anchorMax = new Vector2(0f, 1f);
        sr.pivot = new Vector2(0f, 0.5f);
        sr.anchoredPosition = Vector2.zero;
        sr.sizeDelta = new Vector2(1250f, 0f);

        Heading(MakeText("Title", canvas.transform, "COLETOR DE CRISTAIS", 104, TextAnchor.MiddleLeft, new Color(0.4f, 0.95f, 1f),
            left, new Vector2(116f, 335f), new Vector2(1500f, 140f), true), 1.2f);
        // Linha de destaque sob o título.
        Image line = MakeImage("TitleLine", canvas.transform, new Color(0.4f, 0.95f, 1f, 0.9f));
        line.sprite = uiFade;
        line.raycastTarget = false;
        Place(line.rectTransform, left, new Vector2(124f, 268f), new Vector2(900f, 4f));
        Text subtitle = MakeText("Subtitle", canvas.transform, "Sobreviva à horda de guardiões, colete cristais para evoluir e escape pelo portal.", 36,
            TextAnchor.MiddleLeft, new Color(0.9f, 0.94f, 1f), left, new Vector2(124f, 232f), new Vector2(1500f, 50f));
        subtitle.font = fontDisplaySemi;
        Text progress = MakeText("Progress", canvas.transform, "", 28, TextAnchor.MiddleLeft, new Color(1f, 0.85f, 0.3f),
            left, new Vector2(124f, 165f), new Vector2(1300f, 80f));

        Vector2 btnSize = new Vector2(460f, 80f);
        Button play = MakeButton("PlayButton", canvas.transform, "JOGAR", left, new Vector2(120f, 70f), btnSize);
        SetButtonColors(play, UIGreenBg, UIGreenAccent);
        Button explore = MakeButton("ExplorationButton", canvas.transform, "MODO EXPLORAÇÃO", left, new Vector2(120f, -20f), btnSize);
        Button optionsBtn = MakeButton("OptionsButton", canvas.transform, "OPÇÕES", left, new Vector2(120f, -110f), btnSize);
        Button creditsBtn = MakeButton("CreditsButton", canvas.transform, "CRÉDITOS", left, new Vector2(120f, -200f), btnSize);
        Button quit = MakeButton("QuitButton", canvas.transform, "SAIR", left, new Vector2(120f, -290f), btnSize);

        MakeText("Controls", canvas.transform,
            "WASD / Setas - mover   ·   Shift - correr   ·   Espaço - dash   ·   Q - pulso de cristal   ·   E - portal   ·   Esc - pausar\n" +
            "JOGAR: as armas atacam sozinhas. Sobreviva, colete os cristais dos inimigos e escolha melhorias (1, 2, 3).\n" +
            "MODO EXPLORAÇÃO: as 3 fases de furtividade (fuja dos cones de visão, use alavancas e chegue ao portal).",
            24, TextAnchor.LowerLeft, new Color(0.85f, 0.9f, 1f), new Vector2(0f, 0f), new Vector2(124f, 40f), new Vector2(1700f, 110f));
        Text version = MakeText("Version", canvas.transform, "", 24, TextAnchor.LowerRight, new Color(0.6f, 0.65f, 0.75f),
            new Vector2(1f, 0f), new Vector2(-30f, 20f), new Vector2(300f, 40f));

        GameObject controller = new GameObject("MenuController");
        MainMenu menu = controller.AddComponent<MainMenu>();
        menu.progressText = progress;
        menu.versionText = version;
        menu.arenaScene = arenas.Count > 0 ? arenas[0].sceneName : "Arena01";
        UnityEventTools.AddPersistentListener(play.onClick, new UnityAction(menu.Play));
        UnityEventTools.AddPersistentListener(explore.onClick, new UnityAction(menu.PlayExploration));
        UnityEventTools.AddPersistentListener(quit.onClick, new UnityAction(menu.Quit));

        // Painéis sobrepostos (criados por último para ficarem por cima dos botões)
        menu.levelSelect = MakeLevelSelect(canvas.transform);

        OptionsMenu options = MakeOptionsPanel(canvas.transform, false);
        options.mainMenu = menu;
        UnityEventTools.AddPersistentListener(optionsBtn.onClick, new UnityAction(options.Open));

        CreditsPanel credits = MakeCreditsPanel(canvas.transform, false);
        UnityEventTools.AddPersistentListener(creditsBtn.onClick, new UnityAction(credits.Open));

        MakeAudioManager("Music_Menu", 0.3f);
        MakeFader();

        CreateEventSystem();
        EditorSceneManager.SaveScene(scene, ScenePath("MainMenu"));
    }

    /// <summary>Painel "ESCOLHA A FASE" com um cartão por fase (dados lidos dos arquivos de fase).</summary>
    static LevelSelect MakeLevelSelect(Transform canvas)
    {
        Image bg = MakeImage("LevelSelectOverlay", canvas, UIOverlay);
        Stretch(bg.rectTransform);
        MakeCard(bg.transform, Vector2.zero, new Vector2(1780f, 1020f));
        Heading(MakeText("LevelSelectTitle", bg.transform, "MODO EXPLORAÇÃO: ESCOLHA A FASE", 72, TextAnchor.MiddleCenter, new Color(0.4f, 0.95f, 1f),
            new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(1600f, 100f), true));

        GameObject go = new GameObject("LevelSelectController");
        LevelSelect ls = go.AddComponent<LevelSelect>();
        ls.panel = bg.gameObject;

        int n = levels.Count;
        ls.sceneNames = new string[n];
        ls.levelNames = new string[n];
        ls.cards = new Button[n];
        ls.titleTexts = new Text[n];
        ls.infoTexts = new Text[n];
        ls.hasRare = new bool[n];
        for (int i = 0; i < n; i++) ls.hasRare[i] = levels[i].Count('R') > 0;

        const float cardW = 520f, cardH = 440f, gap = 40f;
        float total = n * cardW + (n - 1) * gap;
        for (int i = 0; i < n; i++)
        {
            float x = -total * 0.5f + cardW * 0.5f + i * (cardW + gap);
            Button card = MakeButton("LevelCard_" + (i + 1), bg.transform, "", Center, new Vector2(x, 20f), new Vector2(cardW, cardH));
            card.GetComponent<Image>().color = new Color(0.07f, 0.19f, 0.34f, 1f);
            card.GetComponent<UIButtonFx>().hoverScale = 1.03f;

            ls.sceneNames[i] = levels[i].sceneName;
            ls.levelNames[i] = levels[i].name;
            ls.cards[i] = card;
            ls.titleTexts[i] = MakeText("Title", card.transform, (i + 1) + ". " + levels[i].name, 42, TextAnchor.MiddleCenter, Color.white,
                new Vector2(0.5f, 1f), new Vector2(0f, -42f), new Vector2(cardW - 30f, 60f), true);
            ls.titleTexts[i].font = fontDisplay;
            ls.infoTexts[i] = MakeText("Info", card.transform, "", 40, TextAnchor.MiddleCenter, new Color(1f, 0.85f, 0.3f),
                Center, new Vector2(0f, -30f), new Vector2(cardW - 40f, 280f));

            UnityEventTools.AddIntPersistentListener(card.onClick, new UnityAction<int>(ls.PlayLevel), i);
        }

        Button back = MakeButton("LevelSelectBack", bg.transform, "VOLTAR", new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(420f, 80f));
        UnityEventTools.AddPersistentListener(back.onClick, new UnityAction(ls.Close));

        bg.gameObject.SetActive(false);
        return ls;
    }

    // =====================================================================
    //  OPÇÕES
    // =====================================================================
    /// <summary>Linha de opção: "Rótulo   ◀  valor  ▶". Retorna o texto do valor.</summary>
    static Text MakeStepper(Transform parent, string id, string label, float y, UnityAction prev, UnityAction next)
    {
        MakeText(id + "Label", parent, label, 40, TextAnchor.MiddleRight, Color.white, Center, new Vector2(-260f, y), new Vector2(520f, 70f)).font = fontDisplaySemi;
        Button p = MakeButton(id + "Prev", parent, "◀", Center, new Vector2(60f, y), new Vector2(80f, 70f));
        SymbolLabel(p);   // ◀ e ▶ só existem na DejaVu
        Text value = MakeText(id + "Value", parent, "", 40, TextAnchor.MiddleCenter, new Color(1f, 0.85f, 0.3f), Center, new Vector2(260f, y), new Vector2(300f, 70f), true);
        value.font = fontDisplay;
        Button nx = MakeButton(id + "Next", parent, "▶", Center, new Vector2(460f, y), new Vector2(80f, 70f));
        SymbolLabel(nx);
        UnityEventTools.AddPersistentListener(p.onClick, prev);
        UnityEventTools.AddPersistentListener(nx.onClick, next);
        return value;
    }

    static OptionsMenu MakeOptionsPanel(Transform canvas, bool inGame)
    {
        Image bg = MakeImage("OptionsOverlay", canvas, UIOverlay);
        Stretch(bg.rectTransform);
        MakeCard(bg.transform, Vector2.zero, new Vector2(1400f, 1020f));
        Heading(MakeText("OptionsTitle", bg.transform, "OPÇÕES", 80, TextAnchor.MiddleCenter, new Color(0.4f, 0.95f, 1f),
            new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(1200f, 100f), true));

        GameObject go = new GameObject("OptionsController");
        OptionsMenu om = go.AddComponent<OptionsMenu>();
        om.panel = bg.gameObject;
        om.inGame = inGame;

        om.musicValue = MakeStepper(bg.transform, "Music", "Volume da música", 250f, om.MusicDown, om.MusicUp);
        om.sfxValue = MakeStepper(bg.transform, "Sfx", "Volume dos efeitos", 150f, om.SfxDown, om.SfxUp);
        om.fullscreenValue = MakeStepper(bg.transform, "Fullscreen", "Tela cheia", 50f, om.ToggleFullscreen, om.ToggleFullscreen);
        om.resolutionValue = MakeStepper(bg.transform, "Resolution", "Resolução", -50f, om.ResolutionPrev, om.ResolutionNext);
        om.qualityValue = MakeStepper(bg.transform, "Quality", "Qualidade gráfica", -150f, om.QualityPrev, om.QualityNext);

        if (!inGame)
        {
            Button reset = MakeButton("ResetProgressButton", bg.transform, "APAGAR PROGRESSO", Center, new Vector2(0f, -270f), new Vector2(640f, 80f));
            SetButtonColors(reset, UIRedBg, UIRedAccent);
            om.resetLabel = reset.GetComponentInChildren<Text>();
            UnityEventTools.AddPersistentListener(reset.onClick, new UnityAction(om.ResetProgress));
        }

        Button back = MakeButton("OptionsBack", bg.transform, "VOLTAR", new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(420f, 80f));
        UnityEventTools.AddPersistentListener(back.onClick, new UnityAction(om.Close));

        bg.gameObject.SetActive(false);
        return om;
    }

    // =====================================================================
    //  HUD E PAUSA (cenas das fases)
    // =====================================================================
    /// <summary>HUD e pausa de uma fase. Com survival (arena), ganha também experiência, armas, chefe e a tela de nível.</summary>
    static HUDController MakeGameUI(GameManager gm, int minCrystals, int totalCrystals, SurvivalDirector survival = null)
    {
        Canvas canvas = CreateCanvas("HUD");
        HUDController hud = canvas.gameObject.AddComponent<HUDController>();
        bool arena = survival != null;
        float top = arena ? -30f : 0f;   // na arena, a barra de experiência ocupa o topo da tela

        RectTransform healthFill, energyFill;
        Image healthImg, energyImg;
        MakeBar(canvas.transform, "VIDA", new Vector2(30f, -30f + top), new Color(0.85f, 0.15f, 0.2f), out healthFill, out healthImg);
        MakeBar(canvas.transform, "ENERGIA", new Vector2(30f, -85f + top), new Color(0.2f, 0.8f, 1f), out energyFill, out energyImg);
        hud.healthFill = healthFill;
        hud.healthFillImage = healthImg;
        hud.energyFill = energyFill;
        hud.energyFillImage = energyImg;

        // Textos do HUD em Rajdhani com contorno escuro (HudText): legíveis sobre o chão claro da arena.
        hud.crystalText = HudText(MakeText("CrystalText", canvas.transform, arena ? "Abates: 0" : "Cristais: 0 / " + minCrystals, 40,
            TextAnchor.MiddleRight, new Color(0.5f, 0.95f, 1f), new Vector2(1f, 1f), new Vector2(-30f, -30f + top), new Vector2(700f, 50f)), true);
        hud.timeText = HudText(MakeText("TimeText", canvas.transform, "Tempo: 00:00", 34,
            TextAnchor.MiddleRight, Color.white, new Vector2(1f, 1f), new Vector2(-30f, -85f + top), new Vector2(600f, 50f)));
        hud.objectiveText = HudText(MakeText("ObjectiveText", canvas.transform, "", 32, TextAnchor.MiddleCenter,
            new Color(1f, 0.92f, 0.3f), new Vector2(0.5f, 1f), new Vector2(0f, -30f + top), new Vector2(1100f, 50f), true), true);
        hud.promptText = HudText(MakeText("PromptText", canvas.transform, "", 40,
            TextAnchor.MiddleCenter, new Color(1f, 0.92f, 0.3f), new Vector2(0.5f, 0f), new Vector2(0f, 140f), new Vector2(1500f, 60f)), true);
        hud.announceText = HudText(MakeText("AnnounceText", canvas.transform, "", 38,
            TextAnchor.MiddleCenter, Color.white, new Vector2(0.5f, 1f), new Vector2(0f, arena ? -230f : -150f), new Vector2(1500f, 60f)), true);
        string controls = arena
            ? "WASD mover   |   Shift correr   |   Espaço dash   |   Q pulso (fere e empurra)   |   E portal   |   Esc pausar"
            : "WASD mover   |   Shift correr   |   Espaço dash   |   Q pulso   |   E interagir   |   Esc pausar";
        HudText(MakeText("ControlsHint", canvas.transform, controls, 24,
            TextAnchor.MiddleLeft, new Color(0.82f, 0.84f, 0.9f, 0.85f), new Vector2(0f, 0f), new Vector2(30f, 20f), new Vector2(1500f, 36f)));

        // Cargas do pulso de cristal, abaixo das barras (DejaVu: tem os losangos ◆ ◇).
        hud.pulseText = MakeText("PulseText", canvas.transform, "PULSO (Q)  ◆ ◇ ◇", 28, TextAnchor.MiddleLeft,
            new Color(0.55f, 0.95f, 1f), new Vector2(0f, 1f), new Vector2(30f, -140f + top), new Vector2(440f, 40f), true);
        hud.pulseText.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.75f);
        // Aviso de perigo enquanto algum inimigo persegue o jogador.
        hud.dangerText = HudText(MakeText("DangerText", canvas.transform, "!  VOCÊ FOI VISTO  !", 34, TextAnchor.MiddleCenter,
            new Color(1f, 0.25f, 0.2f), new Vector2(0.5f, 1f), new Vector2(0f, -85f + top), new Vector2(900f, 50f), true), true);

        if (arena) MakeSurvivalHud(canvas.transform, hud);

        // Dica do tutorial (placas "?")
        Image hintBg = MakeImage("HintPanel", canvas.transform, new Color(0.05f, 0.08f, 0.15f, 0.88f));
        hintBg.sprite = uiRound;
        hintBg.type = Image.Type.Sliced;
        Place(hintBg.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 220f), new Vector2(1400f, 90f));
        hintBg.raycastTarget = false;
        Text hint = MakeText("HintText", hintBg.transform, "", 34, TextAnchor.MiddleCenter, new Color(1f, 0.92f, 0.6f),
            Center, Vector2.zero, new Vector2(1360f, 90f));
        Stretch(hint.rectTransform);
        hud.hintText = hint;
        hud.hintBackground = hintBg.gameObject;

        Image overlay = MakeImage("DamageOverlay", canvas.transform, new Color(1f, 0f, 0f, 0f));
        Stretch(overlay.rectTransform);
        overlay.raycastTarget = false;
        hud.damageOverlay = overlay;

        // Tela de "subiu de nível" (antes da pausa, para a pausa ficar por cima dela).
        if (arena) survival.levelUpPanel = MakeLevelUpPanel(canvas.transform);

        // Painel de pausa
        Image pausePanel = MakeImage("PausePanel", canvas.transform, UIOverlay);
        Stretch(pausePanel.rectTransform);
        MakeCard(pausePanel.transform, new Vector2(0f, 10f), new Vector2(720f, 860f));
        Heading(MakeText("PauseTitle", pausePanel.transform, "PAUSADO", 100, TextAnchor.MiddleCenter, new Color(0.4f, 0.95f, 1f),
            Center, new Vector2(0f, 320f), new Vector2(1000f, 130f), true));
        Vector2 btn = new Vector2(480f, 80f);
        Button resumeBtn = MakeButton("ResumeButton", pausePanel.transform, "CONTINUAR", Center, new Vector2(0f, 170f), btn);
        Button restartBtn = MakeButton("RestartButton", pausePanel.transform, arena ? "RECOMEÇAR" : "REINICIAR FASE", Center, new Vector2(0f, 75f), btn);
        Button optionsBtn = MakeButton("OptionsButton", pausePanel.transform, "OPÇÕES", Center, new Vector2(0f, -20f), btn);
        Button creditsBtn = MakeButton("CreditsButton", pausePanel.transform, "CRÉDITOS", Center, new Vector2(0f, -115f), btn);
        Button menuBtn = MakeButton("MenuButton", pausePanel.transform, "MENU PRINCIPAL", Center, new Vector2(0f, -210f), btn);
        MakeText("PauseHint", pausePanel.transform, "Esc ou P para continuar", 28, TextAnchor.MiddleCenter, new Color(0.8f, 0.85f, 0.95f),
            Center, new Vector2(0f, -310f), new Vector2(800f, 40f));
        hud.pausePanel = pausePanel.gameObject;

        UnityEventTools.AddPersistentListener(resumeBtn.onClick, new UnityAction(gm.Resume));
        UnityEventTools.AddPersistentListener(restartBtn.onClick, new UnityAction(gm.RestartLevel));
        UnityEventTools.AddPersistentListener(menuBtn.onClick, new UnityAction(gm.QuitToMenu));

        // Opções e créditos: criados depois do painel de pausa para aparecerem por cima dele
        OptionsMenu options = MakeOptionsPanel(canvas.transform, true);
        UnityEventTools.AddPersistentListener(optionsBtn.onClick, new UnityAction(options.Open));
        CreditsPanel credits = MakeCreditsPanel(canvas.transform, true);
        UnityEventTools.AddPersistentListener(creditsBtn.onClick, new UnityAction(credits.Open));

        pausePanel.gameObject.SetActive(false);
        return hud;
    }

    // =====================================================================
    //  CENAS: GAME OVER / VITÓRIA
    // =====================================================================
    static void BuildEndScene(string sceneName, string title, Color background, Color titleColor)
    {
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        bool victory = sceneName == "Victory";

        SetupEnvironment(new Color(0.5f, 0.5f, 0.5f), background, false);

        Canvas canvas = CreateCanvas(sceneName + "Canvas");
        GameObject controller = new GameObject("EndScreenController");
        EndScreen end = controller.AddComponent<EndScreen>();
        end.victory = victory;

        // Fundo: brilho radial na cor da tela (verde na vitória, vermelho na derrota) sobre o fundo escuro.
        Image glow = MakeImage("Glow", canvas.transform, new Color(titleColor.r, titleColor.g, titleColor.b, 0.22f));
        glow.sprite = uiRadial;
        glow.raycastTarget = false;
        Place(glow.rectTransform, Center, new Vector2(0f, 120f), new Vector2(2400f, 1500f));

        if (victory)
        {
            MakeCard(canvas.transform, new Vector2(0f, -15f), new Vector2(1400f, 460f));
            Heading(MakeText("Title", canvas.transform, title, 110, TextAnchor.MiddleCenter, titleColor,
                Center, new Vector2(0f, 410f), new Vector2(1500f, 150f), true));
            Text stars = MakeText("Stars", canvas.transform, "", 110, TextAnchor.MiddleCenter, Color.white,
                Center, new Vector2(0f, 270f), new Vector2(800f, 130f), true);
            stars.supportRichText = true;
            end.starsText = stars;

            Text detail = MakeText("Detail", canvas.transform, "", 36, TextAnchor.MiddleCenter, Color.white,
                Center, new Vector2(0f, -20f), new Vector2(1500f, 400f));
            detail.supportRichText = true;
            end.detailText = detail;

            Vector2 size = new Vector2(400f, 90f);
            Button next = MakeButton("NextButton", canvas.transform, "PRÓXIMA FASE", Center, new Vector2(-630f, -400f), size);
            Button retry = MakeButton("RetryButton", canvas.transform, "JOGAR DE NOVO", Center, new Vector2(-210f, -400f), size);
            Button creditsBtn = MakeButton("CreditsButton", canvas.transform, "CRÉDITOS", Center, new Vector2(210f, -400f), size);
            Button menu = MakeButton("MenuButton", canvas.transform, "MENU", Center, new Vector2(630f, -400f), size);
            SetButtonColors(next, UIGreenBg, UIGreenAccent);
            end.nextButton = next.gameObject;
            end.otherButtons = new RectTransform[] { (RectTransform)retry.transform, (RectTransform)creditsBtn.transform, (RectTransform)menu.transform };

            UnityEventTools.AddPersistentListener(next.onClick, new UnityAction(end.NextLevel));
            UnityEventTools.AddPersistentListener(retry.onClick, new UnityAction(end.Retry));
            UnityEventTools.AddPersistentListener(menu.onClick, new UnityAction(end.BackToMenu));
            CreditsPanel credits = MakeCreditsPanel(canvas.transform, false);
            UnityEventTools.AddPersistentListener(creditsBtn.onClick, new UnityAction(credits.Open));
        }
        else
        {
            MakeCard(canvas.transform, new Vector2(0f, 50f), new Vector2(1300f, 380f));
            Heading(MakeText("Title", canvas.transform, title, 130, TextAnchor.MiddleCenter, titleColor,
                Center, new Vector2(0f, 345f), new Vector2(1500f, 170f), true));
            Text detail = MakeText("Detail", canvas.transform, "", 44, TextAnchor.MiddleCenter, Color.white,
                Center, new Vector2(0f, 60f), new Vector2(1500f, 320f));
            detail.supportRichText = true;   // recorde em destaque (Modo Sobrevivência)
            end.detailText = detail;

            Vector2 size = new Vector2(420f, 90f);
            Button retry = MakeButton("RetryButton", canvas.transform, "TENTAR DE NOVO", Center, new Vector2(-440f, -300f), size);
            Button creditsBtn = MakeButton("CreditsButton", canvas.transform, "CRÉDITOS", Center, new Vector2(0f, -300f), size);
            Button menu = MakeButton("MenuButton", canvas.transform, "MENU", Center, new Vector2(440f, -300f), size);

            UnityEventTools.AddPersistentListener(retry.onClick, new UnityAction(end.Retry));
            UnityEventTools.AddPersistentListener(menu.onClick, new UnityAction(end.BackToMenu));
            CreditsPanel credits = MakeCreditsPanel(canvas.transform, false);
            UnityEventTools.AddPersistentListener(creditsBtn.onClick, new UnityAction(credits.Open));
        }

        MakeAudioManager(null, 0f);
        MakeFader();

        CreateEventSystem();
        EditorSceneManager.SaveScene(scene, ScenePath(sceneName));
    }
}
