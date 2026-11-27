using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tecla F12: salva uma captura de tela em "Capturas/".
/// No build, a pasta fica ao lado do .exe; no editor, na raiz do projeto.
/// Funciona em qualquer cena (o objeto é criado sozinho ao abrir o jogo e sobrevive às trocas de cena).
/// Útil para o DGD, os slides, o itch.io e o item "capturas de tela" da entrega.
/// </summary>
public class ScreenshotCapture : MonoBehaviour
{
    Text message;
    float hideAt;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        GameObject go = new GameObject("ScreenshotCapture");
        DontDestroyOnLoad(go);
        go.AddComponent<ScreenshotCapture>();
    }

    /// <summary>Pasta "Capturas" ao lado de Assets (editor) ou do executável (build).</summary>
    public static string Folder
    {
        get { return Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Capturas"); }
    }

    void Update()
    {
        if (GameInput.ScreenshotPressed) StartCoroutine(Capture());
        if (message != null && message.enabled && Time.unscaledTime > hideAt) message.enabled = false;
    }

    IEnumerator Capture()
    {
        Directory.CreateDirectory(Folder);
        string file = "Captura_" + System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".png";
        string path = Path.Combine(Folder, file);

        if (message != null) message.enabled = false;   // o aviso não pode sair na foto
        yield return new WaitForEndOfFrame();
        ScreenCapture.CaptureScreenshot(path);
        Debug.Log("[Captura] " + path);

        yield return null;
        ShowMessage("Captura salva: Capturas/" + file);
    }

    /// <summary>Aviso discreto no canto da tela (interface própria, por cima de tudo).</summary>
    void ShowMessage(string text)
    {
        if (message == null)
        {
            GameObject canvasGo = new GameObject("ScreenshotCanvas", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;
            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            GameObject textGo = new GameObject("Message", typeof(RectTransform));
            textGo.transform.SetParent(canvasGo.transform, false);
            RectTransform rt = textGo.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 0f);
            rt.anchoredPosition = new Vector2(-30f, 60f);
            rt.sizeDelta = new Vector2(1000f, 40f);
            message = textGo.AddComponent<Text>();
            message.fontSize = 26;
            message.alignment = TextAnchor.LowerRight;
            message.color = new Color(1f, 0.92f, 0.5f);
            message.raycastTarget = false;
        }
        // Usa a fonte da interface do jogo (DejaVu Sans), copiada de algum texto da cena.
        // A fonte embutida do Unity não é usada no projeto (ver ASSETS_E_LICENCAS.md).
        foreach (Text t in FindObjectsByType<Text>())
        {
            if (t != message && t.font != null) { message.font = t.font; break; }
        }
        if (message.font == null) return;

        message.text = text;
        message.enabled = true;
        hideAt = Time.unscaledTime + 2.5f;
    }
}
