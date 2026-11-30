using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>
/// Parte do construtor do Modo Sobrevivência (arena):
/// - Materiais e prefabs da horda (Rastejante, Corredor, Brutamontes e Guardião), feitos de primitivas
///   e malhas procedurais, com poucas peças cada (centenas aparecem ao mesmo tempo).
/// - Cristais de experiência, estilhaço, cristal da órbita, raio e anel da Onda de Choque.
/// - Montagem da cena da arena: Horde (com o mapa de células livres), SurvivalDirector, armas do jogador,
///   seta do portal e a tela de "subiu de nível".
/// As arenas vêm de Levels/Arena*.txt (mesmo formato das fases, com "modo = sobrevivencia").
/// </summary>
public static partial class ProjectBuilder
{
    static List<LevelData> arenas = new List<LevelData>();

    // =====================================================================
    //  MATERIAIS E PREFABS
    // =====================================================================
    static void BuildSurvivalPrefabs()
    {
        BuildArenaVisualAssets();   // materiais da "caverna de cristal viva" (ProjectBuilder.ArenaVisuals.cs)

        // Linguagem de cores da arena: DOURADO = ataques do jogador, CIANO = experiência, VERMELHO = inimigos.
        // Rosa-claro, com pouca emissão: o inimigo "acende" ao levar dano sem virar uma mancha branca.
        MakeMat("Mat_Flash", new Color(1f, 0.82f, 0.82f), null, null, new Color(1f, 0.45f, 0.4f) * 0.45f, 0.4f);
        // Ataques do jogador (estilhaço, órbita e raio): dourado, emissão moderada (não estoura no bloom).
        MakeMat("Mat_Shot", new Color(1f, 0.85f, 0.45f), null, null, new Color(1f, 0.7f, 0.25f) * 1.5f, 0.8f);
        // Olhos vermelhos: na arena todos os inimigos estão sempre caçando o jogador.
        MakeMat("Mat_SwarmEye", new Color(1f, 0.25f, 0.15f), null, null, new Color(1f, 0.2f, 0.1f) * 3f, 0.8f);
        MakeMat("Mat_Brute", new Color(0.62f, 0.46f, 0.4f), tex["Tex_Rock"], null, null, 0.3f);
        MakeMat("Mat_Boss", new Color(0.45f, 0.42f, 0.55f), tex["Tex_Rock"], null, null, 0.4f);
        MakeMat("Mat_Beam", new Color(1f, 0.75f, 0.3f), null, null, new Color(1f, 0.55f, 0.15f) * 1.3f, 0.9f);
        MakeMat("Mat_Arrow", new Color(1f, 0.85f, 0.3f), null, null, new Color(1f, 0.7f, 0.15f) * 2f, 0.6f);
        // Anel da Onda de Choque: dourado (o pulso Q continua ciano), cor acima de 1 para brilhar com o bloom.
        MakeTransparentMat("Mat_NovaRing", new Color(2.2f, 1.6f, 0.5f, 0.85f));

        BuildCrawlerPrefab();
        BuildRunnerPrefab();
        BuildBrutePrefab();
        BuildBossPrefab();

        BuildGemPrefab("Gem_Small", "Mat_Crystal", 0.5f);
        BuildGemPrefab("Gem_Big", "Mat_RareCrystal", 0.8f);
        BuildShardPrefab();
        BuildOrbPrefab();
        BuildBeamPrefab();

        GameObject nova = new GameObject("NovaRing");
        GameObject ring = MeshObject("Ring", nova.transform, "Mesh_PulseRing", M("Mat_NovaRing"), Vector3.zero, Vector3.one, Vector3.zero);
        MeshRenderer mr = ring.GetComponent<MeshRenderer>();
        mr.shadowCastingMode = ShadowCastingMode.Off;
        mr.receiveShadows = false;
        nova.AddComponent<ExpandingRing>().duration = 0.35f;
        SavePrefab(nova, "NovaRing");
        AssetDatabase.SaveAssets();
    }

    /// <summary>Peça do inimigo: só o corpo projeta sombra (menos trabalho para a lanterna).</summary>
    static Renderer SwarmPart(List<Renderer> parts, GameObject go, bool shadow)
    {
        Renderer r = go.GetComponent<Renderer>();
        r.shadowCastingMode = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
        parts.Add(r);
        return r;
    }

    static void FinishSwarmEnemy(GameObject root, Transform model, List<Renderer> parts, EnemyKind kind, string name)
    {
        HordeEnemy he = root.AddComponent<HordeEnemy>();
        he.kind = kind;
        he.model = model;
        he.renderers = parts.ToArray();
        SavePrefab(root, name);
    }

    /// <summary>Rastejante: uma "cria" pequena do guardião, com um espinho de cristal nas costas.</summary>
    static void BuildCrawlerPrefab()
    {
        GameObject root = new GameObject("Swarm_Crawler");
        Transform model = Empty("Model", root.transform, Vector3.zero);
        List<Renderer> parts = new List<Renderer>();
        SwarmPart(parts, Prim(PrimitiveType.Sphere, "Body", model, new Vector3(0f, 0.48f, 0f), new Vector3(0.85f, 0.8f, 0.85f), M("Mat_Enemy")), true);
        SwarmPart(parts, Prim(PrimitiveType.Sphere, "EyeL", model, new Vector3(-0.17f, 0.6f, 0.34f), Vector3.one * 0.17f, M("Mat_SwarmEye")), false);
        SwarmPart(parts, Prim(PrimitiveType.Sphere, "EyeR", model, new Vector3(0.17f, 0.6f, 0.34f), Vector3.one * 0.17f, M("Mat_SwarmEye")), false);
        SwarmPart(parts, MeshObject("Spike", model, "Mesh_Crystal", M("Mat_EnemySpike"), new Vector3(0f, 0.82f, -0.2f), Vector3.one * 0.55f, new Vector3(-40f, 0f, 0f)), false);
        FinishSwarmEnemy(root, model, parts, EnemyKind.Crawler, "Swarm_Crawler");
    }

    /// <summary>Corredor: corpo baixo e comprido (como o caçador), espinhos laranja.</summary>
    static void BuildRunnerPrefab()
    {
        GameObject root = new GameObject("Swarm_Runner");
        Transform model = Empty("Model", root.transform, Vector3.zero);
        List<Renderer> parts = new List<Renderer>();
        SwarmPart(parts, Prim(PrimitiveType.Sphere, "Body", model, new Vector3(0f, 0.45f, -0.05f), new Vector3(0.75f, 0.5f, 1.1f), M("Mat_Hunter")), true);
        SwarmPart(parts, Prim(PrimitiveType.Sphere, "Head", model, new Vector3(0f, 0.52f, 0.52f), new Vector3(0.5f, 0.42f, 0.5f), M("Mat_Hunter")), false);
        SwarmPart(parts, Prim(PrimitiveType.Sphere, "EyeL", model, new Vector3(-0.13f, 0.6f, 0.74f), Vector3.one * 0.12f, M("Mat_SwarmEye")), false);
        SwarmPart(parts, Prim(PrimitiveType.Sphere, "EyeR", model, new Vector3(0.13f, 0.6f, 0.74f), Vector3.one * 0.12f, M("Mat_SwarmEye")), false);
        SwarmPart(parts, MeshObject("SpikeA", model, "Mesh_Crystal", M("Mat_HunterSpike"), new Vector3(0f, 0.68f, 0.15f), Vector3.one * 0.5f, new Vector3(-35f, 0f, 0f)), false);
        SwarmPart(parts, MeshObject("SpikeB", model, "Mesh_Crystal", M("Mat_HunterSpike"), new Vector3(0f, 0.64f, -0.3f), Vector3.one * 0.42f, new Vector3(-35f, 0f, 0f)), false);
        FinishSwarmEnemy(root, model, parts, EnemyKind.Runner, "Swarm_Runner");
    }

    /// <summary>Brutamontes: guardião grande de pedra, chifres e três espinhos de cristal.</summary>
    static void BuildBrutePrefab()
    {
        GameObject root = new GameObject("Swarm_Brute");
        Transform model = Empty("Model", root.transform, Vector3.zero);
        List<Renderer> parts = new List<Renderer>();
        SwarmPart(parts, Prim(PrimitiveType.Sphere, "Body", model, new Vector3(0f, 1f, 0f), Vector3.one * 1.75f, M("Mat_Brute")), true);
        SwarmPart(parts, Prim(PrimitiveType.Sphere, "EyeL", model, new Vector3(-0.33f, 1.25f, 0.74f), Vector3.one * 0.28f, M("Mat_SwarmEye")), false);
        SwarmPart(parts, Prim(PrimitiveType.Sphere, "EyeR", model, new Vector3(0.33f, 1.25f, 0.74f), Vector3.one * 0.28f, M("Mat_SwarmEye")), false);
        SwarmPart(parts, Prim(PrimitiveType.Cube, "HornL", model, new Vector3(-0.5f, 1.85f, 0.1f), new Vector3(0.2f, 0.65f, 0.2f), M("Mat_Horn"), false, new Vector3(0f, 0f, 25f)), false);
        SwarmPart(parts, Prim(PrimitiveType.Cube, "HornR", model, new Vector3(0.5f, 1.85f, 0.1f), new Vector3(0.2f, 0.65f, 0.2f), M("Mat_Horn"), false, new Vector3(0f, 0f, -25f)), false);
        SwarmPart(parts, MeshObject("SpikeA", model, "Mesh_Crystal", M("Mat_EnemySpike"), new Vector3(0f, 1.75f, -0.5f), Vector3.one * 1f, new Vector3(-40f, 0f, 0f)), false);
        SwarmPart(parts, MeshObject("SpikeB", model, "Mesh_Crystal", M("Mat_EnemySpike"), new Vector3(-0.45f, 1.45f, -0.6f), Vector3.one * 0.75f, new Vector3(-45f, 0f, 30f)), false);
        SwarmPart(parts, MeshObject("SpikeC", model, "Mesh_Crystal", M("Mat_EnemySpike"), new Vector3(0.45f, 1.45f, -0.6f), Vector3.one * 0.75f, new Vector3(-45f, 0f, -30f)), false);
        FinishSwarmEnemy(root, model, parts, EnemyKind.Brute, "Swarm_Brute");
    }

    /// <summary>Guardião (chefe): enorme, com uma coroa de cristais dourados e uma luz vermelha própria.</summary>
    static void BuildBossPrefab()
    {
        GameObject root = new GameObject("Swarm_Boss");
        Transform model = Empty("Model", root.transform, Vector3.zero);
        List<Renderer> parts = new List<Renderer>();
        SwarmPart(parts, Prim(PrimitiveType.Sphere, "Body", model, new Vector3(0f, 1.75f, 0f), Vector3.one * 3.1f, M("Mat_Boss")), true);
        SwarmPart(parts, Prim(PrimitiveType.Sphere, "EyeL", model, new Vector3(-0.6f, 2.25f, 1.3f), Vector3.one * 0.45f, M("Mat_SwarmEye")), false);
        SwarmPart(parts, Prim(PrimitiveType.Sphere, "EyeR", model, new Vector3(0.6f, 2.25f, 1.3f), Vector3.one * 0.45f, M("Mat_SwarmEye")), false);
        SwarmPart(parts, Prim(PrimitiveType.Cube, "HornL", model, new Vector3(-0.95f, 3.2f, 0.2f), new Vector3(0.32f, 1.1f, 0.32f), M("Mat_Horn"), false, new Vector3(0f, 0f, 25f)), false);
        SwarmPart(parts, Prim(PrimitiveType.Cube, "HornR", model, new Vector3(0.95f, 3.2f, 0.2f), new Vector3(0.32f, 1.1f, 0.32f), M("Mat_Horn"), false, new Vector3(0f, 0f, -25f)), false);
        for (int i = 0; i < 5; i++)
        {
            float a = (i / 5f) * 360f;
            Vector3 p = Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, 0.75f) + new Vector3(0f, 3.25f, 0f);
            SwarmPart(parts, MeshObject("Crown" + i, model, "Mesh_Crystal", M("Mat_RareCrystal"), p, Vector3.one * 1.2f, new Vector3(-20f, a, 0f)), false);
        }

        GameObject lg = new GameObject("BossLight");
        lg.transform.SetParent(model, false);
        lg.transform.localPosition = new Vector3(0f, 3.5f, 0f);
        Light l = lg.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(1f, 0.3f, 0.2f);
        l.range = 9f;
        l.intensity = 4f;
        l.shadows = LightShadows.None;

        FinishSwarmEnemy(root, model, parts, EnemyKind.Boss, "Swarm_Boss");
    }

    /// <summary>Cristal de experiência: pequeno, brilhante (com bloom), sem luz própria (podem ser centenas).</summary>
    static void BuildGemPrefab(string name, string matName, float size)
    {
        GameObject root = new GameObject(name);
        GameObject gem = MeshObject("Gem", root.transform, "Mesh_Crystal", M(matName), new Vector3(0f, 0.45f, 0f), Vector3.one * size, Vector3.zero);
        MeshRenderer mr = gem.GetComponent<MeshRenderer>();
        mr.shadowCastingMode = ShadowCastingMode.Off;
        mr.receiveShadows = false;
        SavePrefab(root, name);
    }

    /// <summary>Estilhaço: cristal deitado apontando para a frente (+Z), na direção do voo.</summary>
    static void BuildShardPrefab()
    {
        GameObject root = new GameObject("Shard");
        GameObject s = MeshObject("Mesh", root.transform, "Mesh_Crystal", M("Mat_Shot"), Vector3.zero, new Vector3(0.4f, 0.85f, 0.4f), new Vector3(90f, 0f, 0f));
        s.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        SavePrefab(root, "Shard");
    }

    /// <summary>Cristal da Órbita: com uma luzinha, que ilumina o chão em volta do jogador enquanto gira.</summary>
    static void BuildOrbPrefab()
    {
        GameObject root = new GameObject("Orb");
        GameObject s = MeshObject("Mesh", root.transform, "Mesh_Crystal", M("Mat_Shot"), Vector3.zero, Vector3.one * 0.8f, Vector3.zero);
        s.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        Light l = root.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(1f, 0.75f, 0.35f);
        l.range = 3.5f;
        l.intensity = 2.5f;
        l.shadows = LightShadows.None;
        SavePrefab(root, "Orb");
    }

    /// <summary>
    /// Raio: caixa que vai de z = 0 a z = 1 (a escala Z do objeto vira o comprimento). O feixe visível tem
    /// 40% da largura que acerta (BeamWidth): fino, ele não vira uma faixa branca com o bloom.
    /// </summary>
    static void BuildBeamPrefab()
    {
        GameObject root = new GameObject("Beam");
        GameObject b = Prim(PrimitiveType.Cube, "Mesh", root.transform, new Vector3(0f, 0f, 0.5f), new Vector3(0.4f, 0.25f, 1f), M("Mat_Beam"));
        b.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        SavePrefab(root, "Beam");
    }

    // =====================================================================
    //  CENA DA ARENA
    // =====================================================================
    static void BuildArenaScenes()
    {
        foreach (LevelData d in arenas) BuildLevelScene(d, 1, "");
    }

    /// <summary>Objetos próprios da arena. Chamado por BuildLevelScene quando a fase é de sobrevivência.</summary>
    static SurvivalDirector SetupSurvival(LevelData d, GameObject gmGo, GameObject player)
    {
        // Armas do jogador (só na arena: no Modo Exploração ele não ataca).
        PlayerWeapons pw = player.AddComponent<PlayerWeapons>();
        pw.shardPrefab = prefabs["Shard"];
        pw.orbPrefab = prefabs["Orb"];
        pw.beamPrefab = prefabs["Beam"];
        pw.novaPrefab = prefabs["NovaRing"];

        // Horda: prefabs, mapa de células livres e as fagulhas de morte.
        GameObject hordeGo = new GameObject("Horde");
        Horde horde = hordeGo.AddComponent<Horde>();
        horde.enemyPrefabs = new HordeEnemy[]
        {
            prefabs["Swarm_Crawler"].GetComponent<HordeEnemy>(),
            prefabs["Swarm_Runner"].GetComponent<HordeEnemy>(),
            prefabs["Swarm_Brute"].GetComponent<HordeEnemy>(),
            prefabs["Swarm_Boss"].GetComponent<HordeEnemy>(),
        };
        horde.gemSmallPrefab = prefabs["Gem_Small"];
        horde.gemBigPrefab = prefabs["Gem_Big"];
        horde.healthPackPrefab = prefabs["HealthPack"];
        horde.flashMaterial = M("Mat_Flash");
        horde.gridWidth = d.Width;
        horde.gridHeight = d.Height;
        horde.walkable = new bool[d.Width * d.Height];
        for (int r = 0; r < d.Height; r++)
            for (int c = 0; c < d.Width; c++)
            {
                char ch = d.At(c, r);
                horde.walkable[r * d.Width + c] = ch != '#' && ch != ' ';
            }

        ParticleSystem burst = LoopParticles("DeathBurst", hordeGo.transform, Vector3.zero, M("Mat_HitSpark"));
        ParticleSystem.MainModule main = burst.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 5.5f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.17f);
        main.gravityModifier = 1f;
        main.maxParticles = 1000;
        ParticleSystem.EmissionModule em = burst.emission;
        em.rateOverTime = 0f;   // só solta fagulhas quando o Horde manda (Emit)
        ParticleSystem.ShapeModule shape = burst.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.35f;
        horde.deathBurst = burst;

        // Seta no chão que aponta para o portal depois que ele abre.
        GameObject arrow = new GameObject("PortalArrow");
        GameObject arrowMesh = MeshObject("Mesh", arrow.transform, "Mesh_Crystal", M("Mat_Arrow"), Vector3.zero,
            new Vector3(1f, 2f, 0.3f), new Vector3(90f, 0f, 0f));
        arrowMesh.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

        SurvivalDirector director = gmGo.AddComponent<SurvivalDirector>();
        director.portalArrow = arrow.transform;
        return director;
    }

    /// <summary>
    /// Tela de "subiu de nível": 3 cartões lado a lado (clique ou teclas 1, 2, 3).
    /// Criada antes do painel de pausa, para a pausa ficar por cima dela.
    /// </summary>
    static LevelUpPanel MakeLevelUpPanel(Transform canvas)
    {
        Image bg = MakeImage("LevelUpOverlay", canvas, new Color(0.01f, 0.02f, 0.06f, 0.86f));
        Stretch(bg.rectTransform);
        // Brilho dourado atrás do título (momento de recompensa).
        Image glow = MakeImage("Glow", bg.transform, new Color(1f, 0.75f, 0.25f, 0.18f));
        glow.sprite = uiRadial;
        glow.raycastTarget = false;
        Place(glow.rectTransform, Center, new Vector2(0f, 250f), new Vector2(1800f, 700f));

        GameObject go = new GameObject("LevelUpController");
        LevelUpPanel lp = go.AddComponent<LevelUpPanel>();
        lp.panel = bg.gameObject;
        lp.titleText = Heading(MakeText("LevelUpTitle", bg.transform, "NÍVEL 2!", 72, TextAnchor.MiddleCenter, new Color(1f, 0.85f, 0.3f),
            Center, new Vector2(0f, 395f), new Vector2(1600f, 100f), true));

        const int n = 3;
        const float cardW = 520f, cardH = 430f, gap = 50f;
        lp.cards = new Button[n];
        lp.nameTexts = new Text[n];
        lp.levelTexts = new Text[n];
        lp.infoTexts = new Text[n];
        float total = n * cardW + (n - 1) * gap;
        for (int i = 0; i < n; i++)
        {
            float x = -total * 0.5f + cardW * 0.5f + i * (cardW + gap);
            Button card = MakeButton("UpgradeCard_" + (i + 1), bg.transform, "", Center, new Vector2(x, -10f), new Vector2(cardW, cardH));
            lp.cards[i] = card;
            card.GetComponent<UIButtonFx>().hoverScale = 1.04f;
            MakeText("Key", card.transform, (i + 1).ToString(), 44, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.55f),
                new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(80f, 60f), true).font = fontDisplay;
            lp.nameTexts[i] = MakeText("Name", card.transform, "", 46, TextAnchor.MiddleCenter, Color.white,
                new Vector2(0.5f, 1f), new Vector2(0f, -105f), new Vector2(cardW - 30f, 60f), true);
            lp.nameTexts[i].font = fontDisplay;
            // Nível em DejaVu: o texto usa a seta "→", que a Rajdhani não tem.
            lp.levelTexts[i] = MakeText("Level", card.transform, "", 30, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.85f),
                new Vector2(0.5f, 1f), new Vector2(0f, -160f), new Vector2(cardW - 30f, 44f));
            Text info = MakeText("Info", card.transform, "", 30, TextAnchor.UpperCenter, new Color(0.9f, 0.93f, 1f),
                new Vector2(0.5f, 1f), new Vector2(0f, -215f), new Vector2(cardW - 60f, 190f));
            info.horizontalOverflow = HorizontalWrapMode.Wrap;
            lp.infoTexts[i] = info;
            UnityEventTools.AddIntPersistentListener(card.onClick, new UnityAction<int>(lp.Choose), i);
        }

        MakeText("LevelUpHint", bg.transform, "Clique num cartão ou aperte 1, 2 ou 3", 34, TextAnchor.MiddleCenter, new Color(0.8f, 0.85f, 0.95f),
            Center, new Vector2(0f, -290f), new Vector2(1200f, 50f)).font = fontDisplaySemi;

        bg.gameObject.SetActive(false);
        return lp;
    }

    /// <summary>Partes do HUD que só existem na arena: experiência, nível, armas e barra do chefe.</summary>
    static void MakeSurvivalHud(Transform canvas, HUDController hud)
    {
        // Barra de experiência no topo, de ponta a ponta, com o nível no meio.
        Image xpBg = MakeImage("XpBar", canvas, new Color(0.03f, 0.05f, 0.1f, 0.85f));
        RectTransform xr = xpBg.rectTransform;
        xr.anchorMin = new Vector2(0f, 1f);
        xr.anchorMax = new Vector2(1f, 1f);
        xr.pivot = new Vector2(0.5f, 1f);
        xr.anchoredPosition = Vector2.zero;
        xr.sizeDelta = new Vector2(0f, 30f);
        xpBg.raycastTarget = false;
        Image xpFill = MakeImage("Fill", xpBg.transform, new Color(0.25f, 0.85f, 1f, 1f));
        xpFill.raycastTarget = false;
        hud.xpFill = xpFill.rectTransform;
        hud.xpFill.pivot = new Vector2(0f, 0.5f);
        Text lvl = MakeText("LevelText", xpBg.transform, "NÍVEL 1", 24, TextAnchor.MiddleCenter, Color.white, Center, Vector2.zero, new Vector2(400f, 30f), true);
        lvl.font = fontDisplay;
        Outline o = lvl.gameObject.AddComponent<Outline>();
        o.effectColor = new Color(0f, 0f, 0f, 0.8f);
        hud.levelText = lvl;

        // Armas e melhorias atuais, acima da linha de controles (DejaVu: tem os losangos ◆).
        hud.buildText = MakeText("BuildText", canvas, "", 26, TextAnchor.MiddleLeft, new Color(0.6f, 0.95f, 1f),
            new Vector2(0f, 0f), new Vector2(30f, 62f), new Vector2(1500f, 40f), true);
        hud.buildText.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.75f);

        // Barra de vida do Guardião (escondida até ele aparecer), arredondada como as outras barras.
        Image bossBg = MakeImage("BossBar", canvas, new Color(0.15f, 0.02f, 0.02f, 0.85f));
        bossBg.sprite = uiRound;
        bossBg.type = Image.Type.Sliced;
        Place(bossBg.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(900f, 34f));
        bossBg.raycastTarget = false;
        Image bossFill = MakeImage("Fill", bossBg.transform, new Color(0.95f, 0.2f, 0.15f, 1f));
        bossFill.sprite = uiRound;
        bossFill.type = Image.Type.Sliced;
        bossFill.raycastTarget = false;
        hud.bossFill = bossFill.rectTransform;
        hud.bossFill.pivot = new Vector2(0f, 0.5f);
        Text bossLabel = MakeText("Label", bossBg.transform, "GUARDIÃO", 26, TextAnchor.MiddleCenter, Color.white, Center, Vector2.zero, new Vector2(900f, 34f), true);
        bossLabel.font = fontDisplay;
        bossLabel.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.8f);
        hud.bossBar = bossBg.gameObject;
    }
}
