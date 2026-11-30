using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>
/// Construtor automático do projeto "Coletor de Cristais".
/// Menu: Coletor de Cristais > Construir Projeto Completo
/// Gera texturas, materiais, animações (Animator), áudio sintetizado, efeitos de partículas,
/// prefabs e as cenas do jogo: menu, uma cena por fase (lida de Levels/LevelNN.txt), Vitória e Game Over.
/// O código está dividido em arquivos parciais: este (recursos), ProjectBuilder.Levels.cs (fases e arenas),
/// ProjectBuilder.Survival.cs (Modo Sobrevivência)
/// e ProjectBuilder.Screens.cs (menu, HUD e telas).
/// </summary>
public static partial class ProjectBuilder
{
    const string Root = "Assets/_Project";
    const string MeshDir = Root + "/Meshes";
    const string LevelDir = Root + "/Levels";
    const string TexDir = Root + "/Textures";
    const string MatDir = Root + "/Materials";
    const string AnimDir = Root + "/Animations";
    const string PrefabDir = Root + "/Prefabs";
    const string SceneDir = Root + "/Scenes";
    const string AudioDir = Root + "/Audio";
    const string FontDir = Root + "/Fonts";

    static readonly Dictionary<string, Texture2D> tex = new Dictionary<string, Texture2D>();
    static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
    static readonly Dictionary<string, GameObject> prefabs = new Dictionary<string, GameObject>();
    static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

    static Font fontRegular;
    static Font fontBold;

    static AnimatorController playerController;
    static AnimatorController enemyController;
    static AnimatorController spinController;
    static AnimatorController pulseController;

    static Material M(string name) { return mats[name]; }

    // =====================================================================
    //  ENTRADA
    // =====================================================================
    [MenuItem("Coletor de Cristais/Construir Projeto Completo")]
    public static void BuildAll()
    {
        RunBuild();
    }

    /// <summary>
    /// Constrói o projeto inteiro. Retorna true se deu certo.
    /// Em modo batch (linha de comando) não abre janelas de diálogo: quem chama é o BatchTools.
    /// </summary>
    public static bool RunBuild()
    {
        bool interactive = !Application.isBatchMode;
        if (interactive && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;

        try
        {
            tex.Clear(); mats.Clear(); prefabs.Clear(); clips.Clear();

            // As fases são lidas primeiro: um erro num .txt para tudo antes de apagar qualquer coisa.
            levels = LevelParser.LoadAll(Application.dataPath + "/_Project/Levels", "Level*.txt", false);
            arenas = LevelParser.LoadAll(Application.dataPath + "/_Project/Levels", "Arena*.txt", true);

            EnsureFolders();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            LoadFonts();
            LoadDisplayFonts();
            BuildTextures();
            BuildUISprites();      // ProjectBuilder.UIStyle.cs
            BuildCaveTextures();
            BuildMaterials();
            BuildPaletteMaterials();
            BuildProceduralMeshes();
            BuildGameplayAssets();
            BuildPostProfiles();
            BuildAnimations();
            BuildAudio();
            BuildPrefabs();
            BuildSurvivalPrefabs();

            BuildMenuScene();
            BuildLevelScenes();
            BuildArenaScenes();
            BuildEndScene("GameOver", "GAME OVER", new Color(0.12f, 0.02f, 0.03f), new Color(1f, 0.3f, 0.3f));
            BuildEndScene("Victory", "VITÓRIA!", new Color(0.02f, 0.1f, 0.08f), new Color(0.4f, 1f, 0.7f));
            DeleteObsoleteAssets();

            SetBuildSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.OpenScene(ScenePath("MainMenu"));

            Debug.Log("[ProjectBuilder] Projeto construído com sucesso.");
            if (interactive)
            {
                EditorUtility.DisplayDialog("Coletor de Cristais",
                    "Projeto construído com sucesso! (" + levels.Count + " fases + " + arenas.Count + " arena)\n\nA cena MainMenu foi aberta. Aperte Play para testar.", "OK");
            }
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Erro ao construir o projeto: " + e);
            if (interactive)
            {
                EditorUtility.DisplayDialog("Erro ao construir", e.Message + "\n\nVeja o Console para detalhes.", "OK");
            }
            return false;
        }
    }

    /// <summary>
    /// Remove os arquivos de tutorial que vêm com o template Universal 3D (Readme e TutorialInfo).
    /// Não são usados no jogo; removê-los deixa o projeto mais organizado.
    /// </summary>
    [MenuItem("Coletor de Cristais/Limpar arquivos de exemplo do template")]
    public static void CleanTemplateFiles()
    {
        string[] candidates = { "Assets/TutorialInfo", "Assets/Readme.asset" };
        List<string> existing = new List<string>();
        foreach (string c in candidates)
        {
            if (AssetDatabase.IsValidFolder(c) || File.Exists(c)) existing.Add(c);
        }

        if (existing.Count == 0)
        {
            EditorUtility.DisplayDialog("Coletor de Cristais", "Nenhum arquivo de exemplo do template encontrado. Nada a remover.", "OK");
            return;
        }

        string list = string.Join("\n", existing.ToArray());
        if (!EditorUtility.DisplayDialog("Coletor de Cristais",
            "Os itens abaixo serão removidos do projeto:\n\n" + list + "\n\nContinuar?", "Remover", "Cancelar")) return;

        foreach (string c in existing) AssetDatabase.DeleteAsset(c);
        AssetDatabase.Refresh();
    }

    static string ScenePath(string name) { return SceneDir + "/" + name + ".unity"; }

    static void EnsureFolders()
    {
        string[] dirs = { "Textures", "Materials", "Animations", "Prefabs", "Scenes", "Audio", "Fonts", "Meshes", "PostFX" };
        foreach (string d in dirs)
        {
            Directory.CreateDirectory(Application.dataPath + "/_Project/" + d);
        }
        AssetDatabase.Refresh();
    }

    static void SetBuildSettings()
    {
        List<string> names = new List<string> { "MainMenu" };
        foreach (LevelData d in levels) names.Add(d.sceneName);
        foreach (LevelData d in arenas) names.Add(d.sceneName);
        names.Add("GameOver");
        names.Add("Victory");

        List<EditorBuildSettingsScene> list = new List<EditorBuildSettingsScene>();
        foreach (string n in names) list.Add(new EditorBuildSettingsScene(ScenePath(n), true));
        EditorBuildSettings.scenes = list.ToArray();

        // Player Settings da entrega final (confirmado pelo aluno em 30/11). O nome do .exe não muda
        // (o BatchTools define "ColetorDeCristais.exe"); o nome aparece no título da janela e a versão no menu.
        PlayerSettings.productName = "Coletor de Cristais";
        PlayerSettings.companyName = "Fernando Guidastri";
        PlayerSettings.bundleVersion = "1.0";
    }

    /// <summary>Remove assets gerados por versões anteriores do construtor que não existem mais.</summary>
    static void DeleteObsoleteAssets()
    {
        // A cena "Game" (arena única) foi substituída pelas cenas LevelNN.
        if (File.Exists(Application.dataPath + "/_Project/Scenes/Game.unity")) AssetDatabase.DeleteAsset(ScenePath("Game"));
    }

    // =====================================================================
    //  TEXTURAS (geradas proceduralmente e salvas como PNG importado)
    // =====================================================================
    static float Hash01(int id)
    {
        return Mathf.Repeat(Mathf.Abs(Mathf.Sin(id * 12.9898f) * 43758.5453f), 1f);
    }

    static Texture2D MakeTexture(string name, int size, System.Func<int, int, Color> pixel)
    {
        Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] cols = new Color[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                cols[y * size + x] = pixel(x, y);
        t.SetPixels(cols);
        t.Apply();

        string assetPath = TexDir + "/" + name + ".png";
        File.WriteAllBytes(Application.dataPath + "/_Project/Textures/" + name + ".png", t.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(t);

        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        Texture2D loaded = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        tex[name] = loaded;
        return loaded;
    }

    static void BuildTextures()
    {
        MakeTexture("Tex_Floor", 256, (x, y) =>
        {
            bool grout = (x % 128) < 3 || (y % 128) < 3;
            float n = Mathf.PerlinNoise(x * 0.05f, y * 0.05f);
            float n2 = Mathf.PerlinNoise(x * 0.4f + 10f, y * 0.4f + 10f);
            float v = 0.33f + 0.12f * n + 0.05f * n2;
            if (((x / 128) + (y / 128)) % 2 == 1) v += 0.04f;
            if (grout) v = 0.12f;
            return new Color(v * 0.9f, v * 0.95f, v * 1.1f, 1f);
        });

        MakeTexture("Tex_Brick", 256, (x, y) =>
        {
            int row = y / 32;
            int off = (row % 2 == 0) ? 0 : 32;
            int bx = (x + off) % 64;
            bool mortar = bx < 3 || (y % 32) < 3;
            float n = Mathf.PerlinNoise(x * 0.3f, y * 0.3f);
            if (mortar)
            {
                float m = 0.55f + 0.08f * n;
                return new Color(m, m, m * 0.95f, 1f);
            }
            float tint = Hash01((x + off) / 64 + row * 7);
            float v = 0.8f + 0.2f * n;
            return new Color((0.55f + 0.2f * tint) * v, (0.25f + 0.08f * tint) * v, (0.2f + 0.05f * tint) * v, 1f);
        });

        MakeTexture("Tex_Hazard", 128, (x, y) =>
        {
            int s = ((x + y) / 32) % 2;
            float n = Mathf.PerlinNoise(x * 0.2f, y * 0.2f);
            float v = 0.8f + 0.2f * n;
            if (s == 0) return new Color(0.95f * v, 0.75f * v, 0.1f * v, 1f);
            return new Color(0.1f * v, 0.1f * v, 0.12f * v, 1f);
        });

        MakeTexture("Tex_Crystal", 256, (x, y) =>
        {
            float t = y / 255f;
            Color c = Color.Lerp(new Color(0.55f, 1f, 1f), new Color(0.1f, 0.4f, 0.95f), t);
            bool facet = ((x + y) % 64) < 3 || ((x - y + 256) % 64) < 3;
            if (facet) c = Color.Lerp(c, Color.white, 0.6f);
            float n = Mathf.PerlinNoise(x * 0.05f, y * 0.05f);
            float k = 0.85f + 0.3f * n;
            return new Color(c.r * k, c.g * k, c.b * k, 1f);
        });

        MakeTexture("Tex_Suit", 256, (x, y) =>
        {
            Color c = new Color(0.15f, 0.35f, 0.8f);
            if (y > 100 && y < 130) c = new Color(0.8f, 0.9f, 1f);
            else if (y >= 130 && y < 136) c = new Color(0.05f, 0.1f, 0.3f);
            float n = Mathf.PerlinNoise(x * 0.1f, y * 0.1f);
            float k = 0.9f + 0.2f * n;
            return new Color(c.r * k, c.g * k, c.b * k, 1f);
        });

        MakeTexture("Tex_Enemy", 256, (x, y) =>
        {
            float n = Mathf.PerlinNoise(x * 0.04f + 5f, y * 0.04f + 5f);
            Color c = n > 0.62f ? new Color(0.25f, 0.03f, 0.1f) : new Color(0.75f, 0.12f, 0.15f);
            float g = Mathf.PerlinNoise(x * 0.3f, y * 0.3f);
            float k = 0.85f + 0.3f * g;
            return new Color(c.r * k, c.g * k, c.b * k, 1f);
        });
    }

    // =====================================================================
    //  MATERIAIS
    // =====================================================================
    static Shader FindLitShader()
    {
        Shader s = null;
        if (GraphicsSettings.currentRenderPipeline != null)
            s = Shader.Find("Universal Render Pipeline/Lit");
        if (s == null) s = Shader.Find("Standard");
        if (s == null) s = Shader.Find("Universal Render Pipeline/Lit");
        return s;
    }

    static Material MakeMat(string name, Color color, Texture2D texture = null, Vector2? tiling = null,
        Color? emission = null, float smoothness = 0.3f)
    {
        Material mat = new Material(FindLitShader());
        mat.name = name;
        mat.color = color;

        if (texture != null)
        {
            mat.mainTexture = texture;
            if (tiling.HasValue) mat.mainTextureScale = tiling.Value;
        }

        if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);

        if (emission.HasValue)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission.Value);
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }

        string path = MatDir + "/" + name + ".mat";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mat, path);
        mats[name] = mat;
        return mat;
    }

    static void BuildMaterials()
    {
        MakeMat("Mat_Floor", Color.white, tex["Tex_Floor"], new Vector2(20f, 20f), null, 0.2f);
        MakeMat("Mat_Wall", Color.white, tex["Tex_Brick"], new Vector2(10f, 1f), null, 0.1f);
        MakeMat("Mat_Pillar", Color.white, tex["Tex_Brick"], new Vector2(1f, 1.5f), null, 0.1f);

        MakeMat("Mat_Crystal", Color.white, tex["Tex_Crystal"], null, new Color(0.1f, 0.7f, 0.9f) * 2.6f, 0.9f);
        MakeMat("Mat_HealthPack", new Color(0.2f, 0.9f, 0.4f), null, null, new Color(0.1f, 0.6f, 0.2f), 0.6f);

        MakeMat("Mat_Suit", Color.white, tex["Tex_Suit"], null, null, 0.3f);
        MakeMat("Mat_Limb", new Color(0.1f, 0.12f, 0.22f), null, null, null, 0.2f);
        MakeMat("Mat_Skin", new Color(0.95f, 0.8f, 0.65f), null, null, null, 0.3f);
        MakeMat("Mat_Visor", new Color(0.3f, 0.9f, 1f), null, null, new Color(0.2f, 0.8f, 1f) * 2.5f, 0.9f);
        MakeMat("Mat_Helmet", new Color(1f, 0.72f, 0.15f), null, null, null, 0.55f);
        MakeMat("Mat_Lamp", new Color(1f, 0.97f, 0.85f), null, null, new Color(1f, 0.95f, 0.8f) * 4f, 0.9f);
        MakeMat("Mat_EnemySpike", new Color(0.9f, 0.15f, 0.2f), null, null, new Color(1f, 0.1f, 0.2f) * 2f, 0.9f);

        MakeMat("Mat_Enemy", Color.white, tex["Tex_Enemy"], null, null, 0.4f);
        MakeMat("Mat_EnemyEye", new Color(1f, 0.9f, 0.2f), null, null, new Color(1f, 0.8f, 0.1f) * 3f, 0.8f);
        MakeMat("Mat_Horn", new Color(0.15f, 0.05f, 0.05f), null, null, null, 0.3f);

        // Piso e paredes das fases: malhas com UV em coordenadas de mundo, então a textura não estica (tiling 1).
        MakeMat("Mat_LevelFloor", Color.white, tex["Tex_Floor"], null, null, 0.2f);
        MakeMat("Mat_LevelWall", Color.white, tex["Tex_Brick"], null, null, 0.1f);

        MakeMat("Mat_TrapPad", Color.white, tex["Tex_Hazard"], null, null, 0.3f);
        MakeMat("Mat_HintSign", new Color(1f, 0.85f, 0.3f), null, null, new Color(1f, 0.75f, 0.2f) * 2f, 0.6f);
        MakeMat("Mat_Spike", new Color(0.75f, 0.78f, 0.8f), null, null, null, 0.85f);

        MakeMat("Mat_PortalOff", new Color(0.3f, 0.3f, 0.36f), null, null, null, 0.3f);
        MakeMat("Mat_PortalOn", new Color(0.3f, 0.9f, 1f), null, null, new Color(0.2f, 0.8f, 1f) * 1.8f, 0.8f);

        MakeMat("Mat_HitSpark", new Color(1f, 0.35f, 0.15f), null, null, new Color(1f, 0.3f, 0.1f) * 1.6f, 0.5f);
    }

    // =====================================================================
    //  FONTE E ÁUDIO
    // =====================================================================
    static void LoadFonts()
    {
        AssetDatabase.Refresh();
        fontRegular = AssetDatabase.LoadAssetAtPath<Font>(FontDir + "/DejaVuSans.ttf");
        fontBold = AssetDatabase.LoadAssetAtPath<Font>(FontDir + "/DejaVuSans-Bold.ttf");

        if (fontRegular == null)
        {
            Debug.LogWarning("DejaVuSans.ttf não encontrada em " + FontDir + ". Usando a fonte padrão do Unity.");
            fontRegular = GetBuiltinFont();
        }
        if (fontBold == null) fontBold = fontRegular;
    }

    static void BuildAudio()
    {
        AudioSynth.RenderAll(Application.dataPath + "/_Project/Audio");
        AssetDatabase.Refresh();

        // Um arquivo por nome do enum Sfx (Sfx_Collect, Sfx_Dash...) + as músicas.
        List<string> names = new List<string>();
        foreach (string s in System.Enum.GetNames(typeof(Sfx))) names.Add("Sfx_" + s);
        names.Add("Music_Game");
        names.Add("Music_Menu");
        foreach (string n in names)
        {
            string path = AudioDir + "/" + n + ".wav";
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            clips[n] = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clips[n] == null) throw new System.Exception("Som não gerado: " + n + ".wav (falta a função no AudioSynth?)");
        }
    }

    static AudioManager MakeAudioManager(string musicName, float musicVolume)
    {
        GameObject go = new GameObject("AudioManager");
        AudioManager am = go.AddComponent<AudioManager>();
        // A ordem do array segue o enum Sfx.
        string[] sfxNames = System.Enum.GetNames(typeof(Sfx));
        am.sfxClips = new AudioClip[sfxNames.Length];
        for (int i = 0; i < sfxNames.Length; i++) am.sfxClips[i] = clips["Sfx_" + sfxNames[i]];
        am.music = musicName != null ? clips[musicName] : null;
        am.musicVolume = musicVolume;
        return am;
    }

    // =====================================================================
    //  ANIMAÇÕES (clips + Animator Controllers criados por código)
    // =====================================================================
    static AnimationCurve Sine(float period, float amp, float phase, float offset, int cycles = 1)
    {
        int n = 8 * cycles;
        Keyframe[] keys = new Keyframe[n + 1];
        float w = 2f * Mathf.PI * cycles / period;
        for (int i = 0; i <= n; i++)
        {
            float t = period * i / n;
            float a = 2f * Mathf.PI * cycles * i / n + phase;
            float v = offset + amp * Mathf.Sin(a);
            float slope = amp * Mathf.Cos(a) * w;
            keys[i] = new Keyframe(t, v, slope, slope);
        }
        return new AnimationCurve(keys);
    }

    static AnimationCurve Smooth(AnimationCurve c)
    {
        for (int i = 0; i < c.length; i++) c.SmoothTangents(i, 0f);
        return c;
    }

    static void Curve(AnimationClip clip, string path, string prop, AnimationCurve curve)
    {
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, typeof(Transform), prop), curve);
    }

    static AnimationClip NewClip(string name, bool loop)
    {
        AnimationClip clip = new AnimationClip();
        clip.name = name;
        clip.frameRate = 30f;
        AnimationClipSettings s = AnimationUtility.GetAnimationClipSettings(clip);
        s.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, s);
        return clip;
    }

    static AnimationClip SaveClip(AnimationClip clip)
    {
        string path = AnimDir + "/" + clip.name + ".anim";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    static AnimationClip LocomotionClip(string name, float period, float legAmp, float armAmp, float bobAmp, float lean)
    {
        AnimationClip c = NewClip(name, true);
        const string X = "localEulerAnglesRaw.x";
        Curve(c, "Model/LegL", X, Sine(period, legAmp, 0f, 0f));
        Curve(c, "Model/LegR", X, Sine(period, legAmp, Mathf.PI, 0f));
        Curve(c, "Model/ArmL", X, Sine(period, armAmp, Mathf.PI, 0f));
        Curve(c, "Model/ArmR", X, Sine(period, armAmp, 0f, 0f));
        Curve(c, "Model", "m_LocalPosition.y", Sine(period, bobAmp, -Mathf.PI / 2f, bobAmp, 2));
        Curve(c, "Model", "m_LocalPosition.z", AnimationCurve.Constant(0f, period, 0f));
        Curve(c, "Model", X, AnimationCurve.Constant(0f, period, lean));
        return SaveClip(c);
    }

    static AnimationClip HitClip()
    {
        AnimationClip c = NewClip("Player_Hit", false);
        const string X = "localEulerAnglesRaw.x";
        const float len = 0.4f;

        Curve(c, "Model", X, Smooth(new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.12f, -22f), new Keyframe(len, 0f))));
        Curve(c, "Model", "m_LocalPosition.z", Smooth(new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.12f, -0.3f), new Keyframe(len, 0f))));
        Curve(c, "Model", "m_LocalPosition.y", AnimationCurve.Constant(0f, len, 0f));
        Curve(c, "Model/ArmL", X, Smooth(new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.12f, -70f), new Keyframe(len, 0f))));
        Curve(c, "Model/ArmR", X, Smooth(new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.12f, -70f), new Keyframe(len, 0f))));
        Curve(c, "Model/LegL", X, AnimationCurve.Constant(0f, len, 0f));
        Curve(c, "Model/LegR", X, AnimationCurve.Constant(0f, len, 0f));
        return SaveClip(c);
    }

    static AnimationClip EnemyClip(string name, float period, float bobAmp, float swayAmp, float pulseAmp)
    {
        AnimationClip c = NewClip(name, true);
        Curve(c, "Model", "m_LocalPosition.y", Sine(period, bobAmp, -Mathf.PI / 2f, bobAmp));
        Curve(c, "Model", "localEulerAnglesRaw.z", Sine(period, swayAmp, 0f, 0f));
        Curve(c, "Model", "m_LocalScale.x", Sine(period, pulseAmp, 0f, 1f));
        Curve(c, "Model", "m_LocalScale.y", Sine(period, pulseAmp, Mathf.PI, 1f));
        Curve(c, "Model", "m_LocalScale.z", AnimationCurve.Constant(0f, period, 1f));
        return SaveClip(c);
    }

    static AnimationClip SpinClip()
    {
        AnimationClip c = NewClip("Crystal_Spin", true);
        const float p = 3f;
        float slope = 360f / p;
        AnimationCurve rot = new AnimationCurve(new Keyframe(0f, 0f, slope, slope), new Keyframe(p, 360f, slope, slope));
        Curve(c, "Mesh", "localEulerAnglesRaw.y", rot);
        Curve(c, "Mesh", "m_LocalPosition.y", Sine(p, 0.15f, 0f, 1f));
        return SaveClip(c);
    }

    static AnimationClip PulseClip()
    {
        AnimationClip c = NewClip("Portal_Pulse", true);
        const float p = 1.5f;
        Curve(c, "Field", "m_LocalScale.x", Sine(p, 0.06f, 0f, 1f));
        Curve(c, "Field", "m_LocalScale.y", Sine(p, 0.06f, Mathf.PI, 1f));
        Curve(c, "Field", "m_LocalScale.z", AnimationCurve.Constant(0f, p, 1f));
        return SaveClip(c);
    }

    static AnimatorController NewController(string name)
    {
        string path = AnimDir + "/" + name + ".controller";
        AssetDatabase.DeleteAsset(path);
        return AnimatorController.CreateAnimatorControllerAtPath(path);
    }

    static void AddTransition(AnimatorState from, AnimatorState to, AnimatorConditionMode mode, float threshold, string param)
    {
        AnimatorStateTransition t = from.AddTransition(to);
        t.hasExitTime = false;
        t.duration = 0.12f;
        t.AddCondition(mode, threshold, param);
    }

    static void BuildAnimations()
    {
        // ---- Jogador: Idle / Walk / Run / Hit ----
        AnimationClip idle = LocomotionClip("Player_Idle", 2f, 4f, 4f, 0.01f, 0f);
        AnimationClip walk = LocomotionClip("Player_Walk", 0.8f, 35f, 25f, 0.04f, 0f);
        AnimationClip run = LocomotionClip("Player_Run", 0.5f, 55f, 45f, 0.07f, 12f);
        AnimationClip hit = HitClip();

        playerController = NewController("Player_Animator");
        playerController.AddParameter("Speed", AnimatorControllerParameterType.Float);
        playerController.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
        AnimatorStateMachine sm = playerController.layers[0].stateMachine;

        AnimatorState sIdle = sm.AddState("Idle"); sIdle.motion = idle;
        AnimatorState sWalk = sm.AddState("Walk"); sWalk.motion = walk;
        AnimatorState sRun = sm.AddState("Run"); sRun.motion = run;
        AnimatorState sHit = sm.AddState("Hit"); sHit.motion = hit;
        sm.defaultState = sIdle;

        AddTransition(sIdle, sWalk, AnimatorConditionMode.Greater, 0.1f, "Speed");
        AddTransition(sWalk, sIdle, AnimatorConditionMode.Less, 0.1f, "Speed");
        AddTransition(sWalk, sRun, AnimatorConditionMode.Greater, 0.75f, "Speed");
        AddTransition(sRun, sWalk, AnimatorConditionMode.Less, 0.75f, "Speed");

        AnimatorStateTransition toHit = sm.AddAnyStateTransition(sHit);
        toHit.hasExitTime = false;
        toHit.duration = 0.05f;
        toHit.canTransitionToSelf = false;
        toHit.AddCondition(AnimatorConditionMode.If, 0f, "Hit");

        AnimatorStateTransition fromHit = sHit.AddTransition(sIdle);
        fromHit.hasExitTime = true;
        fromHit.exitTime = 0.95f;
        fromHit.duration = 0.1f;

        // ---- Inimigo: Patrol / Chase ----
        AnimationClip patrol = EnemyClip("Enemy_Patrol", 1.2f, 0.1f, 6f, 0.03f);
        AnimationClip chase = EnemyClip("Enemy_Chase", 0.5f, 0.2f, 12f, 0.12f);

        enemyController = NewController("Enemy_Animator");
        enemyController.AddParameter("Chasing", AnimatorControllerParameterType.Bool);
        AnimatorStateMachine esm = enemyController.layers[0].stateMachine;
        AnimatorState sPatrol = esm.AddState("Patrol"); sPatrol.motion = patrol;
        AnimatorState sChase = esm.AddState("Chase"); sChase.motion = chase;
        esm.defaultState = sPatrol;
        AddTransition(sPatrol, sChase, AnimatorConditionMode.If, 0f, "Chasing");
        AddTransition(sChase, sPatrol, AnimatorConditionMode.IfNot, 0f, "Chasing");

        // ---- Coletáveis (giro) ----
        AnimationClip spin = SpinClip();
        spinController = NewController("Crystal_Animator");
        AnimatorState sSpin = spinController.layers[0].stateMachine.AddState("Spin");
        sSpin.motion = spin;
        spinController.layers[0].stateMachine.defaultState = sSpin;

        // ---- Portal (pulso) ----
        AnimationClip pulse = PulseClip();
        pulseController = NewController("Portal_Animator");
        AnimatorState sPulse = pulseController.layers[0].stateMachine.AddState("Pulse");
        sPulse.motion = pulse;
        pulseController.layers[0].stateMachine.defaultState = sPulse;

        AssetDatabase.SaveAssets();
    }

    // =====================================================================
    //  HELPERS DE CENA
    // =====================================================================
    static Transform Empty(string name, Transform parent, Vector3 localPos)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        return go.transform;
    }

    static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale,
        Material mat, bool keepCollider = false, Vector3? euler = null)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        if (euler.HasValue) go.transform.localEulerAngles = euler.Value;
        go.GetComponent<Renderer>().sharedMaterial = mat;

        if (!keepCollider)
        {
            Collider c = go.GetComponent<Collider>();
            if (c != null) UnityEngine.Object.DestroyImmediate(c);
        }
        return go;
    }

    static GameObject SavePrefab(GameObject root, string name)
    {
        string path = PrefabDir + "/" + name + ".prefab";
        AssetDatabase.DeleteAsset(path);
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        UnityEngine.Object.DestroyImmediate(root);
        prefabs[name] = prefab;
        return prefab;
    }

    // =====================================================================
    //  PREFABS
    // =====================================================================
    static void BuildPrefabs()
    {
        BuildEffectPrefab("CollectBurst", "Mat_Crystal", 16, 0.10f, 0.22f);
        BuildEffectPrefab("HealBurst", "Mat_HealthPack", 14, 0.10f, 0.22f);
        BuildEffectPrefab("HitBurst", "Mat_HitSpark", 20, 0.08f, 0.20f);
        BuildEffectPrefab("RareBurst", "Mat_RareCrystal", 30, 0.10f, 0.26f);

        BuildPulseRingPrefab();
        BuildPlayerPrefab();
        BuildCollectiblePrefab("Crystal", CollectibleType.Crystal, "Mat_Crystal");
        BuildCollectiblePrefab("HealthPack", CollectibleType.HealthPack, "Mat_HealthPack");
        BuildCollectiblePrefab("RareCrystal", CollectibleType.RareCrystal, "Mat_RareCrystal");
        BuildEnemyPrefab();
        BuildHunterPrefab();
        BuildTrapPrefab();
        BuildPortalPrefab();
        AssetDatabase.SaveAssets();
    }

    /// <summary>Explosão de pequenos cubos (sistema de partículas criado por código).</summary>
    static void BuildEffectPrefab(string name, string matName, int count, float minSize, float maxSize)
    {
        GameObject root = new GameObject(name);

        ParticleSystem ps = root.AddComponent<ParticleSystem>();
        // A duração só pode ser alterada com o sistema parado.
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ParticleSystem.MainModule main = ps.main;
        main.duration = 0.6f;
        main.loop = false;
        main.playOnAwake = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.8f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 5f);
        main.startSize = new ParticleSystem.MinMaxCurve(minSize, maxSize);
        main.gravityModifier = 0.8f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.stopAction = ParticleSystemStopAction.Destroy;

        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, (short)count) });

        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.25f;

        ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Mesh cubeMesh = cube.GetComponent<MeshFilter>().sharedMesh;
        UnityEngine.Object.DestroyImmediate(cube);

        ParticleSystemRenderer psr = root.GetComponent<ParticleSystemRenderer>();
        psr.renderMode = ParticleSystemRenderMode.Mesh;
        psr.mesh = cubeMesh;
        psr.sharedMaterial = M(matName);

        SavePrefab(root, name);
    }

    static void BuildPlayerPrefab()
    {
        GameObject root = new GameObject("Player");
        root.tag = "Player";

        CharacterController cc = root.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.4f;
        cc.center = new Vector3(0f, 0.9f, 0f);

        root.AddComponent<Health>();
        PlayerController pc = root.AddComponent<PlayerController>();
        pc.hitEffect = prefabs["HitBurst"];
        CrystalPulse pulse = root.AddComponent<CrystalPulse>();
        pulse.ringEffect = prefabs["PulseRing"];
        pc.dashTrail = BuildDashTrail(root.transform);

        Animator animator = root.AddComponent<Animator>();
        animator.runtimeAnimatorController = playerController;
        animator.applyRootMotion = false;
        pc.animator = animator;

        Transform model = Empty("Model", root.transform, Vector3.zero);

        // Explorador de mineração: traje, cinto, faixa luminosa, capacete com lanterna e mochila com um cristal.
        Prim(PrimitiveType.Capsule, "Body", model, new Vector3(0f, 1.05f, 0f), new Vector3(0.72f, 0.45f, 0.5f), M("Mat_Suit"));
        Prim(PrimitiveType.Cube, "Belt", model, new Vector3(0f, 0.84f, 0f), new Vector3(0.64f, 0.1f, 0.44f), M("Mat_Limb"));
        Prim(PrimitiveType.Cube, "ChestLight", model, new Vector3(0f, 1.22f, 0.245f), new Vector3(0.32f, 0.05f, 0.03f), M("Mat_Visor"));
        Prim(PrimitiveType.Sphere, "Head", model, new Vector3(0f, 1.66f, 0f), new Vector3(0.46f, 0.46f, 0.46f), M("Mat_Skin"));
        Prim(PrimitiveType.Sphere, "Helmet", model, new Vector3(0f, 1.74f, -0.02f), new Vector3(0.56f, 0.4f, 0.58f), M("Mat_Helmet"));
        Prim(PrimitiveType.Cube, "Visor", model, new Vector3(0f, 1.64f, 0.2f), new Vector3(0.4f, 0.13f, 0.1f), M("Mat_Visor"));
        Prim(PrimitiveType.Cylinder, "HelmetLamp", model, new Vector3(0f, 1.86f, 0.25f), new Vector3(0.14f, 0.04f, 0.14f), M("Mat_Lamp"), false, new Vector3(90f, 0f, 0f));
        Prim(PrimitiveType.Cube, "Backpack", model, new Vector3(0f, 1.12f, -0.33f), new Vector3(0.5f, 0.56f, 0.24f), M("Mat_Limb"));
        GameObject cell = MeshObject("BackpackCrystal", model, "Mesh_Crystal", M("Mat_Crystal"), new Vector3(0f, 1.2f, -0.47f),
            new Vector3(0.45f, 0.45f, 0.45f), Vector3.zero);
        cell.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

        // Lanterna: a principal fonte de luz da fase (a única com sombra). Fica fora do "Model" para não balançar.
        GameObject lamp = new GameObject("Flashlight");
        lamp.transform.SetParent(root.transform, false);
        lamp.transform.localPosition = new Vector3(0f, 1.9f, 0.35f);
        lamp.transform.localRotation = Quaternion.Euler(22f, 0f, 0f);   // ilumina ~5 m à frente
        Light spot = lamp.AddComponent<Light>();
        spot.type = LightType.Spot;
        spot.range = 24f;
        spot.spotAngle = 95f;
        spot.innerSpotAngle = 50f;
        spot.intensity = 55f;
        spot.color = new Color(1f, 0.94f, 0.82f);
        spot.shadows = LightShadows.Soft;
        spot.shadowStrength = 0.85f;

        // Luz fraca ao redor do jogador: ele nunca some no escuro.
        GameObject fill = new GameObject("FillLight");
        fill.transform.SetParent(root.transform, false);
        fill.transform.localPosition = new Vector3(0f, 2.6f, -0.6f);
        Light fl = fill.AddComponent<Light>();
        fl.type = LightType.Point;
        fl.range = 9f;
        fl.intensity = 5f;
        fl.color = new Color(0.55f, 0.75f, 1f);
        fl.shadows = LightShadows.None;

        BuildDustParticles(root.transform);

        // Braços (pivô no ombro)
        Transform armL = Empty("ArmL", model, new Vector3(-0.55f, 1.4f, 0f));
        Prim(PrimitiveType.Cube, "Mesh", armL, new Vector3(0f, -0.3f, 0f), new Vector3(0.2f, 0.6f, 0.2f), M("Mat_Limb"));
        Transform armR = Empty("ArmR", model, new Vector3(0.55f, 1.4f, 0f));
        Prim(PrimitiveType.Cube, "Mesh", armR, new Vector3(0f, -0.3f, 0f), new Vector3(0.2f, 0.6f, 0.2f), M("Mat_Limb"));

        // Pernas (pivô no quadril)
        Transform legL = Empty("LegL", model, new Vector3(-0.2f, 0.75f, 0f));
        Prim(PrimitiveType.Cube, "Mesh", legL, new Vector3(0f, -0.375f, 0f), new Vector3(0.25f, 0.75f, 0.25f), M("Mat_Limb"));
        Transform legR = Empty("LegR", model, new Vector3(0.2f, 0.75f, 0f));
        Prim(PrimitiveType.Cube, "Mesh", legR, new Vector3(0f, -0.375f, 0f), new Vector3(0.25f, 0.75f, 0.25f), M("Mat_Limb"));

        SavePrefab(root, "Player");
    }

    static void BuildCollectiblePrefab(string name, CollectibleType type, string matName)
    {
        GameObject root = new GameObject(name);

        SphereCollider col = root.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 0.9f;
        col.center = new Vector3(0f, 1f, 0f);

        Collectible c = root.AddComponent<Collectible>();
        c.type = type;
        bool rare = type == CollectibleType.RareCrystal;
        c.collectEffect = prefabs[type == CollectibleType.Crystal ? "CollectBurst" : rare ? "RareBurst" : "HealBurst"];

        Transform mesh = Empty("Mesh", root.transform, new Vector3(0f, 1f, 0f));

        if (type == CollectibleType.Crystal || rare)
        {
            // Cristal facetado (malha procedural) com dois cristais menores na base. O raro é maior e dourado.
            float s = rare ? 1.5f : 1f;
            MeshObject("Gem", mesh, "Mesh_Crystal", M(matName), Vector3.zero, Vector3.one * s, Vector3.zero);
            MeshObject("GemSmallA", mesh, "Mesh_Crystal", M(matName), new Vector3(0.2f, -0.22f, 0.05f) * s, Vector3.one * 0.45f * s, new Vector3(0f, 20f, -32f));
            MeshObject("GemSmallB", mesh, "Mesh_Crystal", M(matName), new Vector3(-0.18f, -0.25f, -0.06f) * s, Vector3.one * 0.4f * s, new Vector3(25f, 60f, 28f));
            if (rare)
            {
                // Brilhinhos em volta: chama a atenção de quem passa perto do esconderijo.
                ParticleSystem sparkle = LoopParticles("Sparkle", root.transform, new Vector3(0f, 1f, 0f), M(matName));
                ParticleSystem.MainModule main = sparkle.main;
                main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.4f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(0.1f, 0.4f);
                main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.09f);
                ParticleSystem.EmissionModule em = sparkle.emission;
                em.rateOverTime = 10f;
                ParticleSystem.ShapeModule shape = sparkle.shape;
                shape.shapeType = ParticleSystemShapeType.Sphere;
                shape.radius = 0.7f;
            }
        }
        else
        {
            Prim(PrimitiveType.Cube, "BarH", mesh, Vector3.zero, new Vector3(0.6f, 0.2f, 0.2f), M(matName));
            Prim(PrimitiveType.Cube, "BarV", mesh, Vector3.zero, new Vector3(0.2f, 0.6f, 0.2f), M(matName));
        }

        // Brilho suave ao redor do item
        GameObject glow = new GameObject("Glow");
        glow.transform.SetParent(root.transform, false);
        glow.transform.localPosition = new Vector3(0f, 1f, 0f);
        Light glowLight = glow.AddComponent<Light>();
        glowLight.type = LightType.Point;
        glowLight.range = 5f;
        glowLight.intensity = 3f;
        glowLight.color = type == CollectibleType.Crystal ? new Color(0.3f, 0.85f, 1f) : rare ? new Color(1f, 0.7f, 0.25f) : new Color(0.3f, 1f, 0.5f);
        if (rare) { glowLight.range = 6f; glowLight.intensity = 4f; }
        glowLight.shadows = LightShadows.None;

        Animator animator = root.AddComponent<Animator>();
        animator.runtimeAnimatorController = spinController;

        SavePrefab(root, name);
    }

    static void BuildEnemyPrefab()
    {
        GameObject root = new GameObject("Enemy");
        EnemyPatrol ep = root.AddComponent<EnemyPatrol>();

        Animator animator = root.AddComponent<Animator>();
        animator.runtimeAnimatorController = enemyController;
        animator.applyRootMotion = false;
        ep.animator = animator;

        Transform model = Empty("Model", root.transform, Vector3.zero);
        ep.model = model;
        Prim(PrimitiveType.Sphere, "Body", model, new Vector3(0f, 0.8f, 0f), new Vector3(1.2f, 1.2f, 1.2f), M("Mat_Enemy"));
        // Olhos: a cor muda com o estado (verde, amarelo, vermelho, azul) pelo EnemyBase.
        ep.eyes = new Renderer[]
        {
            Prim(PrimitiveType.Sphere, "EyeL", model, new Vector3(-0.25f, 0.95f, 0.5f), new Vector3(0.24f, 0.24f, 0.24f), M("Mat_EnemyEye")).GetComponent<Renderer>(),
            Prim(PrimitiveType.Sphere, "EyeR", model, new Vector3(0.25f, 0.95f, 0.5f), new Vector3(0.24f, 0.24f, 0.24f), M("Mat_EnemyEye")).GetComponent<Renderer>(),
        };
        Prim(PrimitiveType.Cube, "HornL", model, new Vector3(-0.32f, 1.45f, 0f), new Vector3(0.14f, 0.45f, 0.14f), M("Mat_Horn"), false, new Vector3(0f, 0f, 20f));
        Prim(PrimitiveType.Cube, "HornR", model, new Vector3(0.32f, 1.45f, 0f), new Vector3(0.14f, 0.45f, 0.14f), M("Mat_Horn"), false, new Vector3(0f, 0f, -20f));
        // Cristais vermelhos nas costas: o guardião é "contaminado" pelos cristais da mina e fica visível no escuro.
        MeshObject("SpikeA", model, "Mesh_Crystal", M("Mat_EnemySpike"), new Vector3(0f, 1.25f, -0.4f), Vector3.one * 0.7f, new Vector3(-40f, 0f, 0f));
        MeshObject("SpikeB", model, "Mesh_Crystal", M("Mat_EnemySpike"), new Vector3(-0.3f, 1.05f, -0.45f), Vector3.one * 0.5f, new Vector3(-45f, 0f, 30f));
        MeshObject("SpikeC", model, "Mesh_Crystal", M("Mat_EnemySpike"), new Vector3(0.3f, 1.05f, -0.45f), Vector3.one * 0.5f, new Vector3(-45f, 0f, -30f));

        AddEnemyVision(root, Balance.GuardViewDistance, Balance.GuardViewAngle);
        AddEnemyIcon(root, 2.4f);
        SavePrefab(root, "Enemy");
    }

    static void BuildTrapPrefab()
    {
        GameObject root = new GameObject("SpikeTrap");
        SpikeTrap trap = root.AddComponent<SpikeTrap>();

        // Ocupa uma célula do mapa (2 m x 2 m).
        Prim(PrimitiveType.Cube, "Pad", root.transform, new Vector3(0f, 0.03f, 0f), new Vector3(1.9f, 0.06f, 1.9f), M("Mat_TrapPad"));

        Transform spikes = Empty("Spikes", root.transform, new Vector3(0f, trap.hiddenY, 0f));
        float[] offsets = { -0.6f, 0f, 0.6f };
        foreach (float x in offsets)
        {
            foreach (float z in offsets)
            {
                Prim(PrimitiveType.Cube, "SpikeBase", spikes, new Vector3(x, -0.1f, z), new Vector3(0.22f, 0.7f, 0.22f), M("Mat_Spike"));
                Prim(PrimitiveType.Cube, "SpikeTip", spikes, new Vector3(x, 0.42f, z), new Vector3(0.1f, 0.35f, 0.1f), M("Mat_Spike"));
            }
        }
        trap.spikes = spikes;

        SavePrefab(root, "SpikeTrap");
    }

    static void BuildPortalPrefab()
    {
        GameObject root = new GameObject("Portal");
        Portal portal = root.AddComponent<Portal>();

        List<Renderer> frame = new List<Renderer>();
        // Anel (toro procedural) em pé sobre uma base redonda, com rochas de apoio.
        // A base fica sempre escura (se acendesse, viraria um disco branco visto de cima).
        Prim(PrimitiveType.Cylinder, "Base", root.transform, new Vector3(0f, 0.05f, 0f), new Vector3(3.6f, 0.05f, 3.6f), M("Mat_PortalOff"));
        frame.Add(MeshObject("Ring", root.transform, "Mesh_PortalRing", M("Mat_PortalOff"), new Vector3(0f, 1.75f, 0f), Vector3.one, Vector3.zero).GetComponent<Renderer>());
        MeshObject("RockL", root.transform, "Mesh_Rock_0", M("Mat_Rock"), new Vector3(-1.25f, 0.15f, 0f), Vector3.one * 0.9f, new Vector3(0f, 30f, 0f));
        MeshObject("RockR", root.transform, "Mesh_Rock_1", M("Mat_Rock"), new Vector3(1.25f, 0.15f, 0f), Vector3.one * 0.9f, new Vector3(0f, 200f, 0f));

        // Campo de energia: disco dentro do anel (a animação pulsa a escala de "Field").
        Transform field = Empty("Field", root.transform, new Vector3(0f, 1.75f, 0f));
        Prim(PrimitiveType.Cylinder, "Mesh", field, Vector3.zero, new Vector3(2.6f, 0.02f, 2.6f), M("Mat_PortalField"), false, new Vector3(90f, 0f, 0f));
        BuildPortalSparks(field);

        // Luz do portal (só aparece quando o campo está ativo)
        GameObject portalLightGo = new GameObject("PortalLight");
        portalLightGo.transform.SetParent(field, false);
        Light portalLight = portalLightGo.AddComponent<Light>();
        portalLight.type = LightType.Point;
        portalLight.range = 9f;
        portalLight.intensity = 3f;
        portalLight.color = new Color(0.3f, 0.9f, 1f);
        portalLight.shadows = LightShadows.None;

        Animator animator = root.AddComponent<Animator>();
        animator.runtimeAnimatorController = pulseController;

        portal.field = field.gameObject;
        portal.frameRenderers = frame.ToArray();
        portal.inactiveMaterial = M("Mat_PortalOff");
        portal.activeMaterial = M("Mat_PortalOn");

        SavePrefab(root, "Portal");
    }

    // =====================================================================
    //  AMBIENTE / UI
    // =====================================================================
    static Camera SetupEnvironment(Color ambient, Color background, bool withLight)
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = ambient;

        if (withLight)
        {
            GameObject l = new GameObject("Directional Light");
            Light light = l.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            light.shadows = LightShadows.Soft;
            l.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.sun = light;
        }

        GameObject c = new GameObject("Main Camera");
        c.tag = "MainCamera";
        Camera cam = c.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = background;
        c.AddComponent<AudioListener>();
        return cam;
    }

    static Font GetBuiltinFont()
    {
#if UNITY_2022_2_OR_NEWER
        return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
        return Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
    }

    static Font GetFont(bool bold)
    {
        if (fontRegular == null) LoadFonts();
        return bold ? fontBold : fontRegular;
    }

    static void CreateEventSystem()
    {
        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        // As ações padrão de UI são atribuídas pelo próprio módulo ao ser ativado (OnEnable).
        // Atribuí-las aqui, no editor, gravaria na cena referências a objetos temporários.
        es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
        es.AddComponent<StandaloneInputModule>();
#endif
    }

    static Canvas CreateCanvas(string name)
    {
        GameObject go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        return canvas;
    }

    static RectTransform UIObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    static void Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static Image MakeImage(string name, Transform parent, Color color)
    {
        RectTransform rt = UIObject(name, parent);
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = color;
        return img;
    }

    static Text MakeText(string name, Transform parent, string text, int fontSize, TextAnchor align, Color color,
        Vector2 anchor, Vector2 pos, Vector2 size, bool bold = false)
    {
        RectTransform rt = UIObject(name, parent);
        Place(rt, anchor, pos, size);
        Text t = rt.gameObject.AddComponent<Text>();
        t.font = GetFont(bold);
        t.text = text;
        t.fontSize = fontSize;
        t.alignment = align;
        t.color = color;
        t.supportRichText = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    /// <summary>
    /// Botão no estilo do jogo: fundo arredondado (9-slice), borda clara, rótulo em Rajdhani e animação ao passar
    /// o mouse (UIButtonFx). Para mudar as cores, use SetButtonColors (ProjectBuilder.UIStyle.cs).
    /// </summary>
    static Button MakeButton(string name, Transform parent, string label, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        Image img = MakeImage(name, parent, UIButtonBg);
        img.sprite = uiRound;
        img.type = Image.Type.Sliced;
        Place(img.rectTransform, anchor, pos, size);

        Button btn = img.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        ColorBlock cb = btn.colors;
        // A cor do botão é multiplicada por estas: em repouso fica um pouco mais escuro, com o mouse fica normal.
        cb.normalColor = new Color(0.82f, 0.82f, 0.82f, 1f);
        cb.selectedColor = cb.normalColor;   // depois do clique, não fica "aceso" preso
        cb.highlightedColor = Color.white;
        cb.pressedColor = new Color(0.62f, 0.72f, 0.82f, 1f);
        cb.disabledColor = new Color(0.45f, 0.45f, 0.5f, 0.75f);
        cb.fadeDuration = 0.08f;
        btn.colors = cb;

        Image border = MakeImage("Border", img.transform, UIAccent);
        border.sprite = uiBorder;
        border.type = Image.Type.Sliced;
        border.raycastTarget = false;
        Stretch(border.rectTransform);

        Text t = MakeText("Label", img.transform, label, 40, TextAnchor.MiddleCenter, Color.white,
            new Vector2(0.5f, 0.5f), Vector2.zero, size, true);
        t.font = fontDisplay;
        Stretch(t.rectTransform);
        t.gameObject.AddComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.5f);

        img.gameObject.AddComponent<UIButtonFx>().border = border;
        return btn;
    }

    /// <summary>Barra do HUD (vida, energia): fundo e preenchimento arredondados, rótulo em Rajdhani.</summary>
    static void MakeBar(Transform parent, string label, Vector2 pos, Color fillColor,
        out RectTransform fill, out Image fillImage)
    {
        Image bg = MakeImage("Bar_" + label, parent, new Color(0.02f, 0.03f, 0.07f, 0.75f));
        bg.sprite = uiRound;
        bg.type = Image.Type.Sliced;
        Place(bg.rectTransform, new Vector2(0f, 1f), pos, new Vector2(440f, 36f));

        fillImage = MakeImage("Fill", bg.transform, fillColor);
        fillImage.sprite = uiRound;
        fillImage.type = Image.Type.Sliced;
        fill = fillImage.rectTransform;
        fill.anchorMin = new Vector2(0f, 0f);
        fill.anchorMax = new Vector2(1f, 1f);
        fill.pivot = new Vector2(0f, 0.5f);
        fill.offsetMin = new Vector2(3f, 3f);
        fill.offsetMax = new Vector2(-3f, -3f);

        Image border = MakeImage("Border", bg.transform, new Color(1f, 1f, 1f, 0.25f));
        border.sprite = uiBorder;
        border.type = Image.Type.Sliced;
        border.raycastTarget = false;
        Stretch(border.rectTransform);

        Text t = MakeText("Label", bg.transform, label, 24, TextAnchor.MiddleLeft, Color.white,
            new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(440f, 36f), true);
        t.font = fontDisplay;
        t.gameObject.AddComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.6f);
        Stretch(t.rectTransform);
        t.rectTransform.offsetMin = new Vector2(14f, 0f);
    }

    // =====================================================================
    //  TRANSIÇÃO (FADE) E TELA DE CRÉDITOS
    // =====================================================================
    static void MakeFader()
    {
        Canvas canvas = CreateCanvas("FadeCanvas");
        canvas.sortingOrder = 100;

        Image img = MakeImage("Fade", canvas.transform, new Color(0f, 0f, 0f, 0f));
        Stretch(img.rectTransform);
        img.raycastTarget = false;

        ScreenFader fader = canvas.gameObject.AddComponent<ScreenFader>();
        fader.overlay = img;
    }

    /// <summary>
    /// Cria o painel de créditos (escondido) dentro do canvas e o controlador que o abre/fecha.
    /// Deve ser criado depois dos outros painéis do canvas, para ficar por cima deles.
    /// </summary>
    static CreditsPanel MakeCreditsPanel(Transform canvas, bool inGame)
    {
        Image bg = MakeImage("CreditsOverlay", canvas, UIOverlay);
        Stretch(bg.rectTransform);
        MakeCard(bg.transform, Vector2.zero, new Vector2(1820f, 1050f));

        Heading(MakeText("CreditsTitle", bg.transform, "CRÉDITOS", 80, TextAnchor.MiddleCenter, new Color(0.4f, 0.95f, 1f),
            new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(1200f, 100f), true));

        // Área do texto: de 150 px abaixo do topo até 140 px acima da base (acima do botão VOLTAR).
        Text body = MakeText("CreditsBody", bg.transform, CreditsData.BuildText(), 28, TextAnchor.UpperLeft, Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0f, -5f), new Vector2(1720f, 790f));
        body.supportRichText = true;
        body.horizontalOverflow = HorizontalWrapMode.Wrap;
        body.verticalOverflow = VerticalWrapMode.Truncate;
        body.resizeTextForBestFit = true;
        body.resizeTextMinSize = 14;
        body.resizeTextMaxSize = 28;

        Button back = MakeButton("CreditsBackButton", bg.transform, "VOLTAR", new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(420f, 80f));

        GameObject controller = new GameObject("CreditsController");
        CreditsPanel credits = controller.AddComponent<CreditsPanel>();
        credits.panel = bg.gameObject;
        credits.bodyText = body;
        credits.inGame = inGame;
        UnityEventTools.AddPersistentListener(back.onClick, new UnityAction(credits.Close));

        bg.gameObject.SetActive(false);
        return credits;
    }
}
