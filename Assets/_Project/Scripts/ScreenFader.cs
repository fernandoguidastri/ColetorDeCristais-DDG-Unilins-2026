using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Transição suave entre cenas: a tela escurece, a nova cena carrega e clareia.
/// Use ScreenFader.LoadScene("NomeDaCena") no lugar de SceneManager.LoadScene.
/// </summary>
public class ScreenFader : MonoBehaviour
{
    public Image overlay;
    public float duration = 0.35f;

    static ScreenFader instance;
    bool loading;

    void Awake()
    {
        instance = this;
        SetAlpha(1f);
    }

    void Start()
    {
        StartCoroutine(FadeIn());
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public static void LoadScene(string sceneName)
    {
        if (instance != null) instance.Begin(sceneName);
        else SceneManager.LoadScene(sceneName);
    }

    void Begin(string sceneName)
    {
        if (loading) return;
        loading = true;
        StartCoroutine(FadeOutAndLoad(sceneName));
    }

    IEnumerator FadeIn()
    {
        if (overlay != null) overlay.raycastTarget = false;
        yield return Fade(1f, 0f);
    }

    IEnumerator FadeOutAndLoad(string sceneName)
    {
        if (overlay != null) overlay.raycastTarget = true; // bloqueia cliques durante a transição
        yield return Fade(overlay != null ? overlay.color.a : 0f, 1f);
        SceneManager.LoadScene(sceneName);
    }

    IEnumerator Fade(float from, float to)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            SetAlpha(Mathf.Lerp(from, to, Mathf.Clamp01(t / duration)));
            yield return null;
        }
        SetAlpha(to);
    }

    void SetAlpha(float a)
    {
        if (overlay == null) return;
        Color c = overlay.color;
        c.a = a;
        overlay.color = c;
    }
}
