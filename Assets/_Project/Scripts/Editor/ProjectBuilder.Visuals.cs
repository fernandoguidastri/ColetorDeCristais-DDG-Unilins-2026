using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Parte do construtor responsável pelo visual (direção de arte A: "caverna escura com cristais neon"):
/// - Paletas por fase (luz ambiente, neblina, cores de parede/piso, cor dos cristais decorativos, filtro de cor).
/// - Pós-processamento URP: um VolumeProfile por paleta (Bloom, Vignette, Tonemapping ACES, Color Adjustments).
/// - Malhas procedurais: cristal facetado, aglomerados de cristais, rochas (icosfera deformada) e anel (toro).
/// - Decoração automática das fases: cristais e rochas nas bordas e nos topos das paredes.
/// </summary>
public static partial class ProjectBuilder
{
    const string PostFxDir = Root + "/PostFX";

    /// <summary>Conjunto de cores de uma fase.</summary>
    class Palette
    {
        public string name;
        public Color ambient;        // luz ambiente (bem escura)
        public Color fog;            // cor da neblina e do fundo
        public float fogDensity;
        public Color sun;            // luz direcional fraca (sem sombra)
        public float sunIntensity;
        public Color wall;           // tom das paredes
        public Color floor;          // tom do piso
        public Color decor;          // cristais decorativos (emissivos)
        public Color filter;         // filtro de cor do pós-processamento
        public Color bloomTint;
        public float vignette = 0.32f;   // escurecimento das bordas da tela
        public float exposure = 0.3f;    // brilho geral do pós-processamento
    }

    static readonly Dictionary<string, Palette> palettes = new Dictionary<string, Palette>
    {
        { "azul", new Palette {
            name = "azul",
            ambient = new Color(0.2f, 0.26f, 0.38f), fog = new Color(0.02f, 0.04f, 0.08f), fogDensity = 0.022f,
            sun = new Color(0.6f, 0.75f, 1f), sunIntensity = 0.65f,
            wall = new Color(0.72f, 0.8f, 0.95f), floor = new Color(0.48f, 0.54f, 0.68f),
            decor = new Color(0.45f, 0.35f, 1f), filter = new Color(0.94f, 0.98f, 1.04f), bloomTint = new Color(0.75f, 0.9f, 1f) } },
        { "ambar", new Palette {
            name = "ambar",
            ambient = new Color(0.3f, 0.23f, 0.15f), fog = new Color(0.07f, 0.045f, 0.02f), fogDensity = 0.02f,
            sun = new Color(1f, 0.8f, 0.55f), sunIntensity = 0.6f,
            wall = new Color(0.9f, 0.74f, 0.55f), floor = new Color(0.58f, 0.5f, 0.42f),
            decor = new Color(0.3f, 1f, 0.45f), filter = new Color(1.04f, 0.98f, 0.9f), bloomTint = new Color(1f, 0.9f, 0.7f) } },
        { "roxo", new Palette {
            name = "roxo",
            ambient = new Color(0.24f, 0.15f, 0.32f), fog = new Color(0.05f, 0.015f, 0.07f), fogDensity = 0.024f,
            sun = new Color(0.8f, 0.55f, 1f), sunIntensity = 0.55f,
            wall = new Color(0.78f, 0.64f, 0.9f), floor = new Color(0.5f, 0.42f, 0.6f),
            decor = new Color(1f, 0.25f, 0.8f), filter = new Color(1.02f, 0.94f, 1.05f), bloomTint = new Color(1f, 0.75f, 1f) } },
        // Arena do Modo Sobrevivência: "caverna de cristal viva". Bem mais clara que as fases de furtividade
        // (aqui é preciso ver a horda chegando de todos os lados), neblina rala e vinheta leve.
        { "cristal", new Palette {
            name = "cristal",
            ambient = new Color(0.5f, 0.47f, 0.66f), fog = new Color(0.1f, 0.08f, 0.17f), fogDensity = 0.011f,
            sun = new Color(0.78f, 0.8f, 1f), sunIntensity = 1.05f,
            wall = new Color(0.8f, 0.74f, 0.95f), floor = new Color(0.66f, 0.62f, 0.78f),
            decor = new Color(0.6f, 0.4f, 1f), filter = new Color(1f, 0.98f, 1.03f), bloomTint = new Color(0.85f, 0.85f, 1f),
            vignette = 0.18f, exposure = 0.45f } },
    };

    static Palette GetPalette(string name)
    {
        Palette p;
        if (name != null && palettes.TryGetValue(name, out p)) return p;
        Debug.LogWarning("Paleta desconhecida '" + name + "'. Usando 'azul'.");
        return palettes["azul"];
    }

    static readonly Dictionary<string, VolumeProfile> postProfiles = new Dictionary<string, VolumeProfile>();
    static readonly Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();

    // =====================================================================
    //  MATERIAIS E TEXTURAS DA CAVERNA
    // =====================================================================
    static void BuildCaveTextures()
    {
        // Rocha: manchas grandes + rachaduras finas (ruído Perlin em várias escalas).
        MakeTexture("Tex_Rock", 256, (x, y) =>
        {
            float big = Mathf.PerlinNoise(x * 0.02f, y * 0.02f);
            float mid = Mathf.PerlinNoise(x * 0.08f + 31f, y * 0.08f + 17f);
            float fine = Mathf.PerlinNoise(x * 0.35f + 5f, y * 0.35f + 9f);
            float crack = Mathf.Abs(Mathf.PerlinNoise(x * 0.05f + 50f, y * 0.05f + 70f) - 0.5f);
            float v = 0.32f + 0.22f * big + 0.12f * mid + 0.06f * fine;
            if (crack < 0.025f) v *= 0.45f;
            return new Color(v, v * 0.98f, v * 0.95f, 1f);
        });

        // Piso da caverna: pedras irregulares (células) com juntas escuras.
        MakeTexture("Tex_CaveFloor", 256, (x, y) =>
        {
            float n = Mathf.PerlinNoise(x * 0.04f, y * 0.04f);
            float f = Mathf.PerlinNoise(x * 0.3f + 3f, y * 0.3f + 7f);
            float edge = Mathf.Abs(Mathf.PerlinNoise(x * 0.06f + 11f, y * 0.06f + 23f) - 0.5f);
            float v = 0.3f + 0.15f * n + 0.06f * f;
            if (edge < 0.03f) v *= 0.55f;
            return new Color(v, v, v * 1.02f, 1f);
        });

        // Campo do portal: espiral clara sobre fundo escuro, mais intensa no centro.
        MakeTexture("Tex_PortalSwirl", 256, (x, y) =>
        {
            float dx = (x - 128f) / 128f, dy = (y - 128f) / 128f;
            float r = Mathf.Sqrt(dx * dx + dy * dy);
            float a = Mathf.Atan2(dy, dx);
            float spiral = 0.5f + 0.5f * Mathf.Sin(a * 3f + r * 14f);
            float v = Mathf.Lerp(0.25f, 1f, spiral * spiral) * Mathf.Lerp(1f, 0.55f, Mathf.Clamp01(r));
            return new Color(v, v, v, 1f);
        });
    }

    static void BuildPaletteMaterials()
    {
        foreach (Palette p in palettes.Values)
        {
            MakeMat("Mat_Wall_" + p.name, p.wall, tex["Tex_Rock"], null, null, 0.15f);
            MakeMat("Mat_Floor_" + p.name, p.floor, tex["Tex_CaveFloor"], null, null, 0.25f);
            MakeMat("Mat_Decor_" + p.name, p.decor * 0.7f, null, null, p.decor * 1.25f, 0.9f);
        }
        MakeMat("Mat_Rock", new Color(0.62f, 0.62f, 0.66f), tex["Tex_Rock"], null, null, 0.1f);
        MakeMat("Mat_Dust", new Color(0.7f, 0.8f, 1f), null, null, new Color(0.6f, 0.75f, 1f) * 0.9f, 0.5f);
        // Campo do portal: a emissão usa a mesma textura em espiral (brilha sem virar um borrão branco).
        Material fieldMat = MakeMat("Mat_PortalField", new Color(0.15f, 0.55f, 0.8f), tex["Tex_PortalSwirl"], null,
            new Color(0.15f, 0.65f, 1f) * 1.4f, 0.8f);
        fieldMat.SetTexture("_EmissionMap", tex["Tex_PortalSwirl"]);
        EditorUtility.SetDirty(fieldMat);
        MakeMat("Mat_PortalSpark", new Color(0.4f, 0.95f, 1f), null, null, new Color(0.3f, 0.9f, 1f) * 3f, 0.5f);
    }

    // =====================================================================
    //  PÓS-PROCESSAMENTO
    // =====================================================================
    static void BuildPostProfiles()
    {
        System.IO.Directory.CreateDirectory(Application.dataPath + "/_Project/PostFX");
        AssetDatabase.Refresh();
        postProfiles.Clear();

        foreach (Palette p in palettes.Values)
        {
            string path = PostFxDir + "/PostFX_" + p.name + ".asset";
            AssetDatabase.DeleteAsset(path);

            VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);

            Bloom bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1.0f);
            bloom.intensity.Override(1.1f);
            bloom.scatter.Override(0.7f);
            bloom.tint.Override(p.bloomTint);

            Vignette vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(p.vignette);
            vignette.smoothness.Override(0.45f);

            Tonemapping tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);

            ColorAdjustments color = profile.Add<ColorAdjustments>(true);
            color.postExposure.Override(p.exposure);
            color.contrast.Override(12f);
            color.saturation.Override(15f);
            color.colorFilter.Override(p.filter);

            // Os componentes do perfil precisam ser salvos dentro do arquivo do perfil.
            foreach (VolumeComponent c in profile.components)
            {
                c.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
                AssetDatabase.AddObjectToAsset(c, profile);
            }
            EditorUtility.SetDirty(profile);
            postProfiles[p.name] = profile;
        }
        AssetDatabase.SaveAssets();
    }

    /// <summary>Volume global + câmera com pós-processamento e antisserrilhado.</summary>
    static void AddPostProcessing(Camera cam, Palette p)
    {
        GameObject go = new GameObject("PostProcessVolume");
        Volume v = go.AddComponent<Volume>();
        v.isGlobal = true;
        v.priority = 1f;
        v.sharedProfile = postProfiles[p.name];

        UniversalAdditionalCameraData data = cam.GetUniversalAdditionalCameraData();
        data.renderPostProcessing = true;
        data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
    }

    /// <summary>Iluminação escura com neblina, conforme a paleta. A luz principal é a lanterna do jogador.</summary>
    static void ApplyAtmosphere(Camera cam, Palette p)
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = p.ambient;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = p.fog;
        RenderSettings.fogDensity = p.fogDensity;

        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = p.fog;
        cam.fieldOfView = 50f;

        Light sun = RenderSettings.sun;
        if (sun != null)
        {
            sun.color = p.sun;
            sun.intensity = p.sunIntensity;
            sun.shadows = LightShadows.None;   // só a lanterna projeta sombra (desempenho)
            sun.transform.rotation = Quaternion.Euler(60f, -35f, 0f);
        }
        AddPostProcessing(cam, p);
    }

    // =====================================================================
    //  MALHAS PROCEDURAIS
    // =====================================================================
    static void BuildProceduralMeshes()
    {
        meshes.Clear();
        SaveMesh(CrystalMesh("Mesh_Crystal", 6, 0.2f, 0.42f, 0.28f, 0.2f));
        SaveMesh(TorusMesh("Mesh_PortalRing", 1.45f, 0.16f, 40, 10));
        for (int i = 0; i < 3; i++) SaveMesh(ClusterMesh("Mesh_Cluster_" + i, 101 + i * 37));
        for (int i = 0; i < 3; i++) SaveMesh(RockMesh("Mesh_Rock_" + i, 7 + i * 13));
    }

    static void SaveMesh(Mesh m)
    {
        string path = MeshDir + "/" + m.name + ".asset";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(m, path);
        meshes[m.name] = m;
    }

    /// <summary>Lista de triângulos com sombreamento plano (cada triângulo tem seus próprios vértices).</summary>
    class FlatMesh
    {
        public readonly List<Vector3> v = new List<Vector3>();
        public readonly List<Vector3> n = new List<Vector3>();
        public readonly List<Vector2> uv = new List<Vector2>();
        public readonly List<int> t = new List<int>();

        /// <summary>Adiciona um triângulo virado para fora (afastado de "inside").</summary>
        public void Tri(Vector3 a, Vector3 b, Vector3 c, Vector3 inside)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
            Vector3 centroid = (a + b + c) / 3f;
            if (Vector3.Dot(normal, centroid - inside) < 0f) { Vector3 tmp = b; b = c; c = tmp; normal = -normal; }
            int i = v.Count;
            v.Add(a); v.Add(b); v.Add(c);
            n.Add(normal); n.Add(normal); n.Add(normal);
            uv.Add(new Vector2(0f, 0f)); uv.Add(new Vector2(1f, 0f)); uv.Add(new Vector2(0.5f, 1f));
            t.Add(i); t.Add(i + 1); t.Add(i + 2);
        }

        public Mesh ToMesh(string name)
        {
            Mesh m = new Mesh();
            m.name = name;
            m.SetVertices(v);
            m.SetNormals(n);
            m.SetUVs(0, uv);
            m.SetTriangles(t, 0);
            m.RecalculateBounds();
            return m;
        }
    }

    /// <summary>Cristal facetado: prisma de "sides" lados com ponta em cima e embaixo.</summary>
    static void AddCrystal(FlatMesh fm, int sides, float radius, float bodyH, float tipTop, float tipBottom,
        Vector3 offset, Quaternion rot)
    {
        Vector3 top = offset + rot * new Vector3(0f, bodyH * 0.5f + tipTop, 0f);
        Vector3 bottom = offset + rot * new Vector3(0f, -bodyH * 0.5f - tipBottom, 0f);
        Vector3 center = offset;
        for (int i = 0; i < sides; i++)
        {
            float a0 = i * Mathf.PI * 2f / sides, a1 = (i + 1) * Mathf.PI * 2f / sides;
            Vector3 d0 = new Vector3(Mathf.Cos(a0) * radius, 0f, Mathf.Sin(a0) * radius);
            Vector3 d1 = new Vector3(Mathf.Cos(a1) * radius, 0f, Mathf.Sin(a1) * radius);
            Vector3 up = new Vector3(0f, bodyH * 0.5f, 0f);
            Vector3 p0t = offset + rot * (d0 + up), p1t = offset + rot * (d1 + up);
            Vector3 p0b = offset + rot * (d0 - up), p1b = offset + rot * (d1 - up);

            fm.Tri(p0b, p1b, p1t, center);
            fm.Tri(p0b, p1t, p0t, center);
            fm.Tri(p0t, p1t, top, center);
            if (tipBottom > 0f) fm.Tri(p0b, p1b, bottom, center);
            else fm.Tri(p0b, p1b, offset + rot * (-up), center);   // base reta
        }
    }

    static Mesh CrystalMesh(string name, int sides, float radius, float bodyH, float tipTop, float tipBottom)
    {
        FlatMesh fm = new FlatMesh();
        AddCrystal(fm, sides, radius, bodyH, tipTop, tipBottom, Vector3.zero, Quaternion.identity);
        return fm.ToMesh(name);
    }

    /// <summary>Aglomerado de 4 a 6 cristais inclinados saindo do chão (decoração). Base em y = 0.</summary>
    static Mesh ClusterMesh(string name, int seed)
    {
        Random.State old = Random.state;
        Random.InitState(seed);
        FlatMesh fm = new FlatMesh();
        int count = Random.Range(4, 7);
        for (int i = 0; i < count; i++)
        {
            float r = Random.Range(0.08f, 0.2f);
            float h = Random.Range(0.35f, 1.1f) * (i == 0 ? 1.4f : 1f);
            Vector3 pos = i == 0 ? Vector3.zero : new Vector3(Random.Range(-0.35f, 0.35f), 0f, Random.Range(-0.35f, 0.35f));
            Quaternion rot = Quaternion.Euler(Random.Range(-35f, 35f), Random.Range(0f, 360f), Random.Range(-35f, 35f));
            if (i == 0) rot = Quaternion.Euler(Random.Range(-10f, 10f), Random.Range(0f, 360f), Random.Range(-10f, 10f));
            AddCrystal(fm, Random.Range(0, 2) == 0 ? 5 : 6, r, h, r * 1.6f, 0f, pos + rot * new Vector3(0f, h * 0.5f, 0f), rot);
        }
        Random.state = old;
        return fm.ToMesh(name);
    }

    /// <summary>Rocha: icosaedro subdividido com os vértices deslocados por ruído (sombreamento plano).</summary>
    static Mesh RockMesh(string name, int seed)
    {
        // Icosaedro
        float t = (1f + Mathf.Sqrt(5f)) / 2f;
        List<Vector3> verts = new List<Vector3> {
            new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0),
            new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t),
            new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1) };
        int[] faces = { 0,11,5, 0,5,1, 0,1,7, 0,7,10, 0,10,11, 1,5,9, 5,11,4, 11,10,2, 10,7,6, 7,1,8,
                        3,9,4, 3,4,2, 3,2,6, 3,6,8, 3,8,9, 4,9,5, 2,4,11, 6,2,10, 8,6,7, 9,8,1 };
        for (int i = 0; i < verts.Count; i++) verts[i] = verts[i].normalized;

        // Uma subdivisão (cada triângulo vira 4), com cache dos pontos médios.
        Dictionary<long, int> mid = new Dictionary<long, int>();
        List<int> sub = new List<int>();
        System.Func<int, int, int> midpoint = (a, b) =>
        {
            long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
            int idx;
            if (mid.TryGetValue(key, out idx)) return idx;
            verts.Add(((verts[a] + verts[b]) * 0.5f).normalized);
            mid[key] = verts.Count - 1;
            return verts.Count - 1;
        };
        for (int i = 0; i < faces.Length; i += 3)
        {
            int a = faces[i], b = faces[i + 1], c = faces[i + 2];
            int ab = midpoint(a, b), bc = midpoint(b, c), ca = midpoint(c, a);
            sub.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca });
        }

        // Deformação com ruído: cada rocha fica diferente (seed) e achatada.
        float ox = seed * 3.17f, oz = seed * 7.31f;
        for (int i = 0; i < verts.Count; i++)
        {
            Vector3 p = verts[i];
            float n = Mathf.PerlinNoise(p.x * 1.7f + ox, p.z * 1.7f + p.y * 0.9f + oz);
            p *= 0.75f + 0.45f * n;
            p.y *= 0.65f;
            verts[i] = p * 0.5f;
        }

        FlatMesh fm = new FlatMesh();
        for (int i = 0; i < sub.Count; i += 3) fm.Tri(verts[sub[i]], verts[sub[i + 1]], verts[sub[i + 2]], Vector3.zero);
        return fm.ToMesh(name);
    }

    /// <summary>Toro (anel) em pé no plano XY, com normais suaves.</summary>
    static Mesh TorusMesh(string name, float major, float minor, int segments, int sides)
    {
        List<Vector3> v = new List<Vector3>();
        List<Vector3> n = new List<Vector3>();
        List<Vector2> uv = new List<Vector2>();
        List<int> t = new List<int>();
        for (int i = 0; i <= segments; i++)
        {
            float u = i * Mathf.PI * 2f / segments;
            Vector3 ringCenter = new Vector3(Mathf.Cos(u) * major, Mathf.Sin(u) * major, 0f);
            for (int j = 0; j <= sides; j++)
            {
                float w = j * Mathf.PI * 2f / sides;
                Vector3 dir = Mathf.Cos(w) * ringCenter.normalized + Mathf.Sin(w) * Vector3.forward;
                v.Add(ringCenter + dir * minor);
                n.Add(dir);
                uv.Add(new Vector2((float)i / segments, (float)j / sides));
            }
        }
        int row = sides + 1;
        for (int i = 0; i < segments; i++)
        {
            for (int j = 0; j < sides; j++)
            {
                int a = i * row + j, b = (i + 1) * row + j, c = (i + 1) * row + j + 1, d = i * row + j + 1;
                // Ordem conferida pela normal (face da frente para fora do tubo).
                if (Vector3.Dot(Vector3.Cross(v[b] - v[a], v[c] - v[a]), n[a]) >= 0f)
                { t.Add(a); t.Add(b); t.Add(c); t.Add(a); t.Add(c); t.Add(d); }
                else
                { t.Add(a); t.Add(c); t.Add(b); t.Add(a); t.Add(d); t.Add(c); }
            }
        }
        Mesh m = new Mesh();
        m.name = name;
        m.SetVertices(v);
        m.SetNormals(n);
        m.SetUVs(0, uv);
        m.SetTriangles(t, 0);
        m.RecalculateBounds();
        return m;
    }

    /// <summary>Objeto com uma malha procedural (sem colisor).</summary>
    static GameObject MeshObject(string name, Transform parent, string mesh, Material mat, Vector3 pos, Vector3 scale, Vector3 euler)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.transform.localEulerAngles = euler;
        go.AddComponent<MeshFilter>().sharedMesh = meshes[mesh];
        go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        return go;
    }

    // =====================================================================
    //  PARTÍCULAS DE AMBIENTE
    // =====================================================================
    static Mesh cubeMeshCache;

    static Mesh CubeMesh()
    {
        if (cubeMeshCache == null)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cubeMeshCache = cube.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(cube);
        }
        return cubeMeshCache;
    }

    /// <summary>Sistema de partículas contínuo com pequenos cubos emissivos (brilham com o bloom).</summary>
    static ParticleSystem LoopParticles(string name, Transform parent, Vector3 localPos, Material mat)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);   // necessário antes de mudar a duração

        ParticleSystem.MainModule main = ps.main;
        main.duration = 5f;
        main.loop = true;
        main.playOnAwake = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Mesh;
        r.mesh = CubeMesh();
        r.sharedMaterial = mat;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;

        // Nasce pequeno, cresce e some (o material é opaco, então o "fade" é pelo tamanho).
        ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
            new Keyframe(0f, 0f), new Keyframe(0.2f, 1f), new Keyframe(0.8f, 1f), new Keyframe(1f, 0f)));
        return ps;
    }

    /// <summary>Poeira brilhante flutuando no ar ao redor do jogador (dá profundidade ao escuro).</summary>
    static void BuildDustParticles(Transform player)
    {
        ParticleSystem ps = LoopParticles("Dust", player, new Vector3(0f, 1.5f, 0f), M("Mat_Dust"));
        ParticleSystem.MainModule main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(4f, 7f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.06f);
        main.maxParticles = 250;

        ParticleSystem.EmissionModule em = ps.emission;
        em.rateOverTime = 35f;

        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(18f, 3f, 18f);

        ParticleSystem.NoiseModule noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.25f;
        noise.frequency = 0.3f;
    }

    /// <summary>Faíscas subindo do portal ativo (ficam dentro de "Field", que só aparece com o portal liberado).</summary>
    static void BuildPortalSparks(Transform field)
    {
        ParticleSystem ps = LoopParticles("Sparks", field, new Vector3(0f, -1.6f, 0f), M("Mat_PortalSpark"));
        ParticleSystem.MainModule main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1.2f, 2.2f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.8f, 2f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.1f);
        main.maxParticles = 120;

        ParticleSystem.EmissionModule em = ps.emission;
        em.rateOverTime = 30f;

        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;   // cone estreito apontado para cima
        shape.angle = 8f;
        shape.radius = 1.4f;
        shape.rotation = new Vector3(-90f, 0f, 0f);
    }

    // =====================================================================
    //  DECORAÇÃO AUTOMÁTICA DAS FASES
    // =====================================================================
    /// <summary>Número "aleatório" fixo por célula: a decoração é sempre igual para o mesmo mapa.</summary>
    static float CellHash(int col, int row, int salt)
    {
        uint h = (uint)(col * 73856093) ^ (uint)(row * 19349663) ^ (uint)(salt * 83492791);
        h ^= h >> 13;
        h *= 0x5bd1e995;
        h ^= h >> 15;
        return (h & 0xFFFFFF) / (float)0x1000000;
    }

    /// <summary>
    /// Decoração das paredes. skip = células de parede que não recebem decoração (na arena, as formações de cristal
    /// têm decoração própria); density multiplica a quantidade; crystalMats troca a cor dos cristais (sorteada por célula).
    /// </summary>
    static void DecorateLevel(LevelData d, Palette p, Transform parent, bool[,] skip = null, float density = 1f, Material[] crystalMats = null)
    {
        Transform decor = new GameObject("Decor").transform;
        decor.SetParent(parent, false);
        Material crystalMat = M("Mat_Decor_" + p.name);
        Material rockMat = M("Mat_Rock");
        int[] dc = { 1, -1, 0, 0 };
        int[] dr = { 0, 0, 1, -1 };
        int clusters = 0, rocks = 0;

        for (int row = 0; row < d.Height; row++)
        {
            for (int col = 0; col < d.Width; col++)
            {
                if (d.At(col, row) != '#') continue;
                if (skip != null && skip[col, row]) continue;
                Vector3 wallPos = CellToWorld(d, col, row);
                if (crystalMats != null) crystalMat = crystalMats[(int)(CellHash(col, row, 90) * crystalMats.Length) % crystalMats.Length];

                // Rochas no topo das paredes quebram o aspecto de "caixa".
                if (CellHash(col, row, 1) < 0.28f * density)
                {
                    string rock = "Mesh_Rock_" + (int)(CellHash(col, row, 2) * 3f);
                    float s = 0.8f + CellHash(col, row, 3) * 0.8f;   // baixas: não podem esconder o jogador
                    Vector3 off = new Vector3(CellHash(col, row, 4) - 0.5f, 0f, CellHash(col, row, 5) - 0.5f) * Cell * 0.6f;
                    MeshObject("Rock_" + (++rocks), decor, rock, rockMat, wallPos + off + Vector3.up * Balance.WallHeight,
                        Vector3.one * s, new Vector3(0f, CellHash(col, row, 6) * 360f, 0f));
                }

                // Cristais e rochas encostados na face da parede que dá para o chão.
                for (int k = 0; k < 4; k++)
                {
                    char n = d.At(col + dc[k], row + dr[k]);
                    if (n == '#' || n == ' ' || n == 'D') continue;   // nada encostado nas portas
                    Vector3 dir = new Vector3(dc[k], 0f, -dr[k]);   // linha cresce para o sul (-Z)
                    Vector3 side = new Vector3(dir.z, 0f, -dir.x);
                    float along = (CellHash(col, row, 10 + k) - 0.5f) * Cell * 0.7f;
                    Vector3 edge = wallPos + dir * (Cell * 0.5f) + side * along;
                    float roll = CellHash(col, row, 20 + k);

                    if (roll < 0.12f * density)
                    {
                        string mesh = "Mesh_Cluster_" + (int)(CellHash(col, row, 30 + k) * 3f);
                        float s = 0.7f + CellHash(col, row, 40 + k) * 0.6f;
                        // Inclinado para fora da parede, meio enterrado nela.
                        Quaternion tilt = Quaternion.LookRotation(dir) * Quaternion.Euler(25f, 0f, 0f);
                        GameObject g = MeshObject("Cluster_" + (++clusters), decor, mesh, crystalMat, edge - dir * 0.15f,
                            Vector3.one * s, tilt.eulerAngles);
                        g.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
                    }
                    else if (roll < 0.22f * density)
                    {
                        string rock = "Mesh_Rock_" + (int)(CellHash(col, row, 50 + k) * 3f);
                        float s = 0.6f + CellHash(col, row, 60 + k) * 0.5f;
                        MeshObject("Rock_" + (++rocks), decor, rock, rockMat, edge, Vector3.one * s,
                            new Vector3(0f, roll * 1000f, 0f));
                    }
                }
            }
        }

        // Algumas luzes fracas nos aglomerados (sem sombra) dão cor às paredes.
        int lightEvery = 4, li = 0;
        foreach (Transform child in decor)
        {
            if (!child.name.StartsWith("Cluster_")) continue;
            if (li++ % lightEvery != 0) continue;
            GameObject lg = new GameObject("Glow");
            lg.transform.SetParent(child, false);
            lg.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            Light l = lg.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = p.decor;
            if (crystalMats != null)
            {
                // Luz da mesma cor do cristal sorteado (emissão normalizada para o maior canal = 1).
                Color e = child.GetComponent<MeshRenderer>().sharedMaterial.GetColor("_EmissionColor");
                l.color = e / Mathf.Max(0.001f, e.maxColorComponent);
            }
            l.range = 5f;
            l.intensity = 2.5f;
            l.shadows = LightShadows.None;
        }
    }
}
