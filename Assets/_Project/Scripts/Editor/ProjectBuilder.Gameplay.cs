using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>
/// Parte do construtor com os elementos das mecânicas da Fase 2:
/// - Materiais transparentes (cone de visão, anel do pulso) e cores de ligação porta/alavanca.
/// - Anel do pulso de cristal (prefab PulseRing) e rastro do dash.
/// - Cone de visão e ícone "?"/"!" dos inimigos.
/// - Portas e alavancas das fases ('D' e 'K' no mapa: a n-ésima 'K' abre a n-ésima 'D').
/// </summary>
public static partial class ProjectBuilder
{
    /// <summary>Cores de ligação: a porta e a alavanca de cada par têm a mesma luz.</summary>
    static readonly Color[] LinkColors =
    {
        new Color(1f, 0.55f, 0.1f),    // laranja
        new Color(0.2f, 0.85f, 1f),    // ciano
        new Color(1f, 0.3f, 0.85f),    // magenta
        new Color(0.5f, 1f, 0.25f),    // verde-limão
    };

    static void BuildGameplayAssets()
    {
        // Cone de visão: discreto (alfa baixo), sem luz própria; a cor muda por estado no VisionCone.
        MakeTransparentMat("Mat_VisionCone", new Color(1f, 1f, 1f, 0.17f));
        // Anel do pulso: cor acima de 1 (HDR) para brilhar com o bloom.
        MakeTransparentMat("Mat_PulseRing", new Color(0.5f, 1.8f, 2.4f, 0.9f));

        MakeMat("Mat_Door", new Color(0.36f, 0.38f, 0.44f), null, null, null, 0.75f);
        for (int i = 0; i < LinkColors.Length; i++)
            MakeMat("Mat_Link_" + i, LinkColors[i], null, null, LinkColors[i] * 2.2f, 0.6f);

        SaveMesh(AnnulusMesh("Mesh_PulseRing", 0.82f, 1f, 64));

        // Laser: feixe vermelho bem acima de 1 (HDR) para o bloom; emissor nos postes.
        MakeMat("Mat_Laser", new Color(1f, 0.1f, 0.08f), null, null, new Color(1f, 0.04f, 0.02f) * 2.6f, 0.9f);
        // Cristal raro: dourado, diferente do cristal comum (ciano).
        MakeMat("Mat_RareCrystal", new Color(1f, 0.8f, 0.3f), null, null, new Color(1f, 0.62f, 0.12f) * 2.6f, 0.9f);
        // Caçador: corpo roxo com a textura de pele do inimigo e espinhos laranja.
        MakeMat("Mat_Hunter", new Color(0.32f, 0.26f, 0.55f), tex["Tex_Rock"], null, null, 0.35f);
        MakeMat("Mat_HunterSpike", new Color(1f, 0.5f, 0.1f), null, null, new Color(1f, 0.4f, 0.05f) * 2f, 0.9f);
        // Círculo de percepção do caçador: fino e discreto.
        MakeTransparentMat("Mat_SenseRing", new Color(1f, 1f, 1f, 0.35f));
        SaveMesh(AnnulusMesh("Mesh_SenseRing", 0.95f, 1f, 72));
    }

    /// <summary>Material URP Unlit transparente (receita do CLAUDE.md), dos dois lados.</summary>
    static Material MakeTransparentMat(string name, Color color)
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Unlit");
        if (sh == null) sh = FindLitShader();
        Material m = new Material(sh);
        m.name = name;
        m.SetColor("_BaseColor", color);
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", 0f);
        m.SetFloat("_SrcBlend", 5f);    // SrcAlpha
        m.SetFloat("_DstBlend", 10f);   // OneMinusSrcAlpha
        if (m.HasProperty("_SrcBlendAlpha")) m.SetFloat("_SrcBlendAlpha", 1f);
        if (m.HasProperty("_DstBlendAlpha")) m.SetFloat("_DstBlendAlpha", 10f);
        m.SetFloat("_ZWrite", 0f);
        if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f);   // visível dos dois lados
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.SetOverrideTag("RenderType", "Transparent");
        m.renderQueue = 3000;

        string path = MatDir + "/" + name + ".mat";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(m, path);
        mats[name] = m;
        return m;
    }

    /// <summary>Anel achatado no plano XZ (raio externo 1), virado para cima.</summary>
    static Mesh AnnulusMesh(string name, float inner, float outer, int segments)
    {
        FlatMesh fm = new FlatMesh();
        Vector3 below = Vector3.down;   // as faces ficam viradas para longe deste ponto (para cima)
        for (int i = 0; i < segments; i++)
        {
            float a0 = i * Mathf.PI * 2f / segments, a1 = (i + 1) * Mathf.PI * 2f / segments;
            Vector3 d0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0));
            Vector3 d1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1));
            fm.Tri(d0 * inner, d0 * outer, d1 * outer, below);
            fm.Tri(d0 * inner, d1 * outer, d1 * inner, below);
        }
        return fm.ToMesh(name);
    }

    // =====================================================================
    //  PULSO E DASH
    // =====================================================================
    static void BuildPulseRingPrefab()
    {
        GameObject root = new GameObject("PulseRing");
        GameObject ring = MeshObject("Ring", root.transform, "Mesh_PulseRing", M("Mat_PulseRing"), Vector3.zero, Vector3.one, Vector3.zero);
        MeshRenderer mr = ring.GetComponent<MeshRenderer>();
        mr.shadowCastingMode = ShadowCastingMode.Off;
        mr.receiveShadows = false;
        root.AddComponent<ExpandingRing>();
        SavePrefab(root, "PulseRing");
    }

    /// <summary>Faíscas que saem do jogador durante o dash (ligadas e desligadas pelo PlayerController).</summary>
    static ParticleSystem BuildDashTrail(Transform player)
    {
        ParticleSystem ps = LoopParticles("DashTrail", player, new Vector3(0f, 0.9f, 0f), M("Mat_Visor"));
        ParticleSystem.MainModule main = ps.main;
        main.playOnAwake = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.5f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.3f, 1.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.14f);
        main.maxParticles = 120;

        ParticleSystem.EmissionModule em = ps.emission;
        em.rateOverTime = 160f;

        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.45f;
        return ps;
    }

    // =====================================================================
    //  INIMIGOS: CONE DE VISÃO E ÍCONE
    // =====================================================================
    static void AddEnemyVision(GameObject root, float range, float angle)
    {
        GameObject coneGo = new GameObject("VisionCone");
        coneGo.transform.SetParent(root.transform, false);
        coneGo.transform.localPosition = new Vector3(0f, 0.06f, 0f);
        coneGo.AddComponent<MeshFilter>();
        MeshRenderer mr = coneGo.AddComponent<MeshRenderer>();
        mr.sharedMaterial = M("Mat_VisionCone");
        mr.shadowCastingMode = ShadowCastingMode.Off;
        mr.receiveShadows = false;
        VisionCone cone = coneGo.AddComponent<VisionCone>();
        cone.range = range;
        cone.angle = angle;
        root.GetComponent<EnemyBase>().cone = cone;
    }

    /// <summary>Canvas em espaço de mundo acima da cabeça, com o símbolo de estado ("?", "!", estrela).</summary>
    static void AddEnemyIcon(GameObject root, float height)
    {
        GameObject canvasGo = new GameObject("Icon", typeof(RectTransform), typeof(Canvas));
        canvasGo.transform.SetParent(root.transform, false);
        canvasGo.transform.localPosition = new Vector3(0f, height, 0f);
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        RectTransform rt = (RectTransform)canvasGo.transform;
        rt.sizeDelta = new Vector2(200f, 200f);
        rt.localScale = Vector3.one * 0.01f;

        Text t = MakeText("Label", canvasGo.transform, "!", 150, TextAnchor.MiddleCenter, Color.white,
            new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200f, 200f), true);
        Outline outline = t.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        outline.effectDistance = new Vector2(5f, -5f);

        EnemyIcon icon = canvasGo.AddComponent<EnemyIcon>();
        icon.label = t;
        root.GetComponent<EnemyBase>().icon = icon;
    }

    // =====================================================================
    //  PORTAS E ALAVANCAS
    // =====================================================================
    /// <summary>
    /// Porta de metal ocupando uma célula. spanX = true: atravessa o corredor no eixo X
    /// (paredes à esquerda e à direita); senão, é girada 90°.
    /// </summary>
    static Door MakeDoor(Transform parent, Vector3 pos, bool spanX, int link, int index)
    {
        float h = Balance.WallHeight;
        Material linkMat = M("Mat_Link_" + (link % LinkColors.Length));

        GameObject root = new GameObject("Door_" + index);
        root.transform.SetParent(parent, false);
        root.transform.position = pos;
        if (!spanX) root.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

        BoxCollider col = root.AddComponent<BoxCollider>();
        col.size = new Vector3(Cell, h, 0.6f);
        col.center = new Vector3(0f, h * 0.5f, 0f);

        // Painel que desce, com faixas de luz da cor da alavanca nos dois lados.
        Transform panel = Empty("Panel", root.transform, Vector3.zero);
        Prim(PrimitiveType.Cube, "Slab", panel, new Vector3(0f, h * 0.5f, 0f), new Vector3(Cell * 0.96f, h, 0.45f), M("Mat_Door"));
        foreach (float side in new[] { -1f, 1f })
        {
            Prim(PrimitiveType.Cube, "StripTop", panel, new Vector3(0f, h * 0.72f, side * 0.235f), new Vector3(Cell * 0.8f, 0.12f, 0.02f), linkMat);
            Prim(PrimitiveType.Cube, "StripLow", panel, new Vector3(0f, h * 0.38f, side * 0.235f), new Vector3(Cell * 0.8f, 0.12f, 0.02f), linkMat);
        }
        // Batentes fixos dos lados (meio enterrados na parede).
        Prim(PrimitiveType.Cube, "FrameL", root.transform, new Vector3(-Cell * 0.5f, h * 0.5f + 0.05f, 0f), new Vector3(0.3f, h + 0.1f, 0.75f), M("Mat_Rock"));
        Prim(PrimitiveType.Cube, "FrameR", root.transform, new Vector3(Cell * 0.5f, h * 0.5f + 0.05f, 0f), new Vector3(0.3f, h + 0.1f, 0.75f), M("Mat_Rock"));

        AddLinkLight(root.transform, new Vector3(0f, h + 0.4f, 0f), link, 4.5f);

        Door door = root.AddComponent<Door>();
        door.panel = panel;
        door.blocker = col;
        return door;
    }

    static Lever MakeLever(Transform parent, Vector3 pos, int link, Door door, int index)
    {
        Material linkMat = M("Mat_Link_" + (link % LinkColors.Length));

        GameObject root = new GameObject("Lever_" + index);
        root.transform.SetParent(parent, false);
        root.transform.position = pos;

        Prim(PrimitiveType.Cube, "Base", root.transform, new Vector3(0f, 0.2f, 0f), new Vector3(0.7f, 0.4f, 0.45f), M("Mat_Door"));
        Prim(PrimitiveType.Cube, "Light", root.transform, new Vector3(0f, 0.41f, 0f), new Vector3(0.5f, 0.03f, 0.25f), linkMat);
        Transform handle = Empty("Handle", root.transform, new Vector3(0f, 0.4f, 0f));
        Prim(PrimitiveType.Cube, "Stick", handle, new Vector3(0f, 0.4f, 0f), new Vector3(0.09f, 0.8f, 0.09f), M("Mat_Limb"));
        Prim(PrimitiveType.Sphere, "Knob", handle, new Vector3(0f, 0.82f, 0f), new Vector3(0.22f, 0.22f, 0.22f), linkMat);

        AddLinkLight(root.transform, new Vector3(0f, 1.2f, 0f), link, 3.5f);

        Lever lever = root.AddComponent<Lever>();
        lever.door = door;
        lever.handle = handle;
        return lever;
    }

    // =====================================================================
    //  LASERS
    // =====================================================================
    /// <summary>Dois postes e o feixe entre eles (altura do tronco do jogador).</summary>
    static void MakeLaser(Transform parent, Vector3 a, Vector3 b, float phase, int index)
    {
        const float beamY = 0.9f;
        Vector3 mid = (a + b) * 0.5f;
        Vector3 dir = b - a;
        float length = dir.magnitude;

        GameObject root = new GameObject("Laser_" + index);
        root.transform.SetParent(parent, false);
        root.transform.position = mid;

        foreach (Vector3 end in new[] { a, b })
        {
            Vector3 local = end - mid;
            // Poste sólido (colisor pequeno): ninguém atravessa o poste, só passa entre eles.
            Prim(PrimitiveType.Cylinder, "Post", root.transform, local + new Vector3(0f, 0.65f, 0f), new Vector3(0.35f, 0.65f, 0.35f), M("Mat_Door"), true);
            Prim(PrimitiveType.Sphere, "Emitter", root.transform, local + new Vector3(0f, beamY, 0f) + dir.normalized * (end == a ? 0.18f : -0.18f),
                new Vector3(0.18f, 0.18f, 0.18f), M("Mat_Laser"));
        }

        GameObject beam = Prim(PrimitiveType.Cube, "Beam", root.transform, new Vector3(0f, beamY, 0f), new Vector3(0.09f, 0.09f, length - 0.4f),
            M("Mat_Laser"), false, Quaternion.LookRotation(dir).eulerAngles);
        beam.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

        GameObject lg = new GameObject("Glow");
        lg.transform.SetParent(root.transform, false);
        lg.transform.localPosition = new Vector3(0f, beamY + 0.3f, 0f);
        Light glow = lg.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(1f, 0.15f, 0.1f);
        glow.range = length * 0.5f + 2.5f;
        glow.intensity = 3f;
        glow.shadows = LightShadows.None;

        AudioSource hum = root.AddComponent<AudioSource>();
        hum.clip = clips["Sfx_LaserHum"];
        hum.loop = true;
        hum.playOnAwake = false;
        hum.spatialBlend = 0f;   // o volume pela distância é calculado no Laser (a câmera fica longe do jogador)
        hum.volume = 0f;

        Laser laser = root.AddComponent<Laser>();
        laser.beam = beam.transform;
        laser.pointA = a + Vector3.up * beamY;
        laser.pointB = b + Vector3.up * beamY;
        laser.phase = phase;
        laser.glow = glow;
        laser.hum = hum;
    }

    // =====================================================================
    //  CAÇADOR
    // =====================================================================
    /// <summary>Caçador: corpo baixo e comprido (silhueta diferente do vigia), espinhos laranja e círculo de percepção.</summary>
    static void BuildHunterPrefab()
    {
        GameObject root = new GameObject("Hunter");
        EnemyHunter h = root.AddComponent<EnemyHunter>();
        h.bodyRadius = 0.6f;

        Animator animator = root.AddComponent<Animator>();
        animator.runtimeAnimatorController = enemyController;
        animator.applyRootMotion = false;
        h.animator = animator;

        Transform model = Empty("Model", root.transform, Vector3.zero);
        h.model = model;
        Prim(PrimitiveType.Sphere, "Body", model, new Vector3(0f, 0.6f, -0.1f), new Vector3(1.2f, 0.7f, 1.7f), M("Mat_Hunter"));
        Prim(PrimitiveType.Sphere, "Head", model, new Vector3(0f, 0.72f, 0.8f), new Vector3(0.8f, 0.6f, 0.75f), M("Mat_Hunter"));
        h.eyes = new Renderer[]
        {
            Prim(PrimitiveType.Sphere, "EyeL", model, new Vector3(-0.2f, 0.85f, 1.1f), new Vector3(0.16f, 0.12f, 0.16f), M("Mat_EnemyEye")).GetComponent<Renderer>(),
            Prim(PrimitiveType.Sphere, "EyeR", model, new Vector3(0.2f, 0.85f, 1.1f), new Vector3(0.16f, 0.12f, 0.16f), M("Mat_EnemyEye")).GetComponent<Renderer>(),
        };
        Prim(PrimitiveType.Cube, "JawL", model, new Vector3(-0.2f, 0.5f, 1.15f), new Vector3(0.1f, 0.1f, 0.4f), M("Mat_Horn"), false, new Vector3(0f, -20f, 0f));
        Prim(PrimitiveType.Cube, "JawR", model, new Vector3(0.2f, 0.5f, 1.15f), new Vector3(0.1f, 0.1f, 0.4f), M("Mat_Horn"), false, new Vector3(0f, 20f, 0f));
        // Espinhos de cristal ao longo das costas.
        for (int i = 0; i < 4; i++)
        {
            float z = 0.45f - i * 0.38f;
            MeshObject("Spike" + i, model, "Mesh_Crystal", M("Mat_HunterSpike"), new Vector3(0f, 0.92f - i * 0.03f, z),
                Vector3.one * (0.75f - i * 0.1f), new Vector3(-35f, 0f, 0f));
        }
        // Patas
        foreach (Vector3 p in new[] { new Vector3(-0.5f, 0.2f, 0.5f), new Vector3(0.5f, 0.2f, 0.5f), new Vector3(-0.5f, 0.2f, -0.6f), new Vector3(0.5f, 0.2f, -0.6f) })
            Prim(PrimitiveType.Cube, "Leg", model, p, new Vector3(0.18f, 0.4f, 0.18f), M("Mat_Horn"));

        // Círculo no chão: o alcance em que ele percebe o jogador.
        GameObject ring = MeshObject("SenseRing", root.transform, "Mesh_SenseRing", M("Mat_SenseRing"), new Vector3(0f, 0.05f, 0f),
            new Vector3(Balance.HunterSenseRadius, 1f, Balance.HunterSenseRadius), Vector3.zero);
        MeshRenderer rr = ring.GetComponent<MeshRenderer>();
        rr.shadowCastingMode = ShadowCastingMode.Off;
        rr.receiveShadows = false;
        h.senseRing = rr;

        AddEnemyIcon(root, 2f);
        SavePrefab(root, "Hunter");
    }

    static void AddLinkLight(Transform parent, Vector3 localPos, int link, float range)
    {
        GameObject lg = new GameObject("LinkLight");
        lg.transform.SetParent(parent, false);
        lg.transform.localPosition = localPos;
        Light l = lg.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = LinkColors[link % LinkColors.Length];
        l.range = range;
        l.intensity = 2.5f;
        l.shadows = LightShadows.None;
    }
}
