using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tecla F3: mostra/esconde o contador de quadros por segundo (FPS) no canto da tela.
/// Serve para conferir o desempenho em outros computadores (ex.: no teste com outras pessoas).
/// Criado sozinho ao abrir o jogo e mantido entre as cenas, como o ScreenshotCapture.
/// </summary>
public class FpsCounter : MonoBehaviour
{
    Text label;
    bool visible;
    float accum;
    int frames;
    float worst;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        GameObject go = new GameObject("FpsCounter");
        DontDestroyOnLoad(go);
        go.AddComponent<FpsCounter>();
    }

    void Update()
    {
        if (GameInput.FpsTogglePressed)
        {
            visible = !visible;
            EnsureLabel();
            if (label != null) label.enabled = visible;
        }
        if (!visible || label == null) return;

        // Média a cada meio segundo, e o pior quadro do período (travadas aparecem aqui).
        float dt = Time.unscaledDeltaTime;
        accum += dt;
        frames++;
        worst = Mathf.Max(worst, dt);
        if (accum >= 0.5f)
        {
            float fps = frames / accum;
            label.text = Mathf.RoundToInt(fps) + " FPS  (" + (1000f * accum / frames).ToString("0.0") + " ms, pior " + (worst * 1000f).ToString("0") + " ms)";
            label.color = fps >= 55f ? new Color(0.5f, 1f, 0.6f) : fps >= 30f ? new Color(1f, 0.85f, 0.3f) : new Color(1f, 0.4f, 0.3f);
            accum = 0f;
            frames = 0;
            worst = 0f;
        }
    }

    void EnsureLabel()
    {
        if (label == null)
        {
            GameObject canvasGo = new GameObject("FpsCanvas", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 210;
            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            GameObject textGo = new GameObject("Fps", typeof(RectTransform));
            textGo.transform.SetParent(canvasGo.transform, false);
            RectTransform rt = textGo.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 0f);
            rt.anchoredPosition = new Vector2(-30f, 20f);
            rt.sizeDelta = new Vector2(800f, 36f);
            label = textGo.AddComponent<Text>();
            label.fontSize = 24;
            label.alignment = TextAnchor.LowerRight;
            label.raycastTarget = false;
            label.text = "medindo...";
        }
        // Usa a fonte da interface do jogo (DejaVu Sans), copiada de algum texto da cena.
        if (label.font == null)
        {
            foreach (Text t in FindObjectsByType<Text>())
            {
                if (t != label && t.font != null) { label.font = t.font; break; }
            }
        }
    }
}
