using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// Qualidade gráfica do jogo (Opções): Alta, Média ou Baixa. Serve de "válvula de escape" para PCs fracos.
/// Não usa os níveis do QualitySettings (no Windows o template só deixa o nível "PC"); em vez disso,
/// ajusta os objetos de cada cena quando ela carrega:
///   Alta  → sombra suave da lanterna, pós-processamento, antisserrilhado, luzes e poeira decorativas.
///   Média → sombra dura, sem antisserrilhado.
///   Baixa → sem sombra, sem pós-processamento, sem as luzes dos cristais decorativos e sem poeira.
/// </summary>
public static class GraphicsQuality
{
    public static readonly string[] Names = { "Alta", "Média", "Baixa" };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Apply();
    }

    /// <summary>Aplica o nível salvo (SaveSystem.Quality) à cena atual.</summary>
    public static void Apply()
    {
        int q = Mathf.Clamp(SaveSystem.Quality, 0, Names.Length - 1);

        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include))
        {
            if (l.name == "Flashlight")
                l.shadows = q == 0 ? LightShadows.Soft : q == 1 ? LightShadows.Hard : LightShadows.None;
            else if (l.transform.parent != null && l.transform.parent.name.StartsWith("Cluster_"))
                l.enabled = q < 2;   // luzes dos cristais decorativos das paredes
        }

        foreach (ParticleSystem ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include))
        {
            if (ps.name == "Dust" || ps.name == "Spores") ps.gameObject.SetActive(q < 2);   // poeira (fases) e esporos (arena)
        }

        // Pós-processamento só nas cenas que têm um Volume (fases e menu).
        bool hasVolume = Object.FindAnyObjectByType<Volume>() != null;
        if (!hasVolume) return;
        foreach (Camera cam in Object.FindObjectsByType<Camera>())
        {
            UniversalAdditionalCameraData data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = q < 2;
            data.antialiasing = q == 0 ? AntialiasingMode.SubpixelMorphologicalAntiAliasing : AntialiasingMode.None;
        }
    }
}
