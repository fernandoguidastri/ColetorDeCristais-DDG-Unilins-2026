using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Parte do construtor com o estilo da interface (pedido do aluno em 30/11: menus "simples demais").
///
/// - Sprites gerados por código: retângulo arredondado com leve degradê (fundo de botões e painéis),
///   borda arredondada, brilho radial (fundo das telas de resultado) e esmaecimento lateral (fundo do menu).
///   São usados com Image.Type.Sliced ("9-slice"): os cantos não esticam, só o meio.
/// - Fontes: Rajdhani (Indian Type Foundry, SIL Open Font License) nos títulos, botões e textos do HUD;
///   DejaVu Sans nos textos longos e em tudo que tem símbolos (★ ◆ ✔ → ◀ ▶), que a Rajdhani não tem.
/// - Ajudantes: MakeCard (painel arredondado com borda), Heading (título com brilho), HudText (texto do HUD
///   com contorno, legível sobre a arena clara) e SetButtonColors (cor do fundo e da borda de um botão).
/// </summary>
public static partial class ProjectBuilder
{
    // Paleta da interface
    static readonly Color UIPanel = new Color(0.035f, 0.06f, 0.13f, 0.94f);
    static readonly Color UIOverlay = new Color(0.01f, 0.015f, 0.04f, 0.86f);
    static readonly Color UIButtonBg = new Color(0.07f, 0.17f, 0.32f, 1f);
    static readonly Color UIAccent = new Color(0.35f, 0.85f, 1f, 0.85f);
    static readonly Color UIGreenBg = new Color(0.06f, 0.36f, 0.24f, 1f);
    static readonly Color UIGreenAccent = new Color(0.4f, 1f, 0.65f, 0.9f);
    static readonly Color UIRedBg = new Color(0.42f, 0.07f, 0.09f, 1f);
    static readonly Color UIRedAccent = new Color(1f, 0.45f, 0.4f, 0.9f);

    static Sprite uiRound, uiBorder, uiRadial, uiFade;
    static Font fontDisplay, fontDisplaySemi;

    static void BuildUISprites()
    {
        const int size = 64, border = 20;
        const float radius = 16f;
        // Fundo: retângulo arredondado, um pouco mais claro em cima (degradê sutil, dá volume ao botão).
        uiRound = MakeUISprite("UI_Round", size, border, (x, y) =>
        {
            float a = Mathf.Clamp01(0.5f - RoundRectDistance(x, y, size, radius));
            float g = Mathf.Lerp(0.8f, 1f, y / (size - 1f));
            return new Color(g, g, g, a);
        });
        // Borda: só o contorno (3 px) do mesmo retângulo.
        uiBorder = MakeUISprite("UI_RoundBorder", size, border, (x, y) =>
        {
            float d = RoundRectDistance(x, y, size, radius);
            return new Color(1f, 1f, 1f, Mathf.Clamp01(0.5f - d) * Mathf.Clamp01(d + 3.5f));
        });
        // Brilho radial: forte no centro, some nas bordas.
        uiRadial = MakeUISprite("UI_Radial", 128, 0, (x, y) =>
        {
            float dx = (x - 63.5f) / 63.5f, dy = (y - 63.5f) / 63.5f;
            float a = 1f - Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
            return new Color(1f, 1f, 1f, a * a);
        });
        // Esmaecimento da esquerda para a direita.
        uiFade = MakeUISprite("UI_Fade", size, 0, (x, y) =>
        {
            float a = 1f - x / (size - 1f);
            return new Color(1f, 1f, 1f, a * a * (3f - 2f * a));
        });
    }

    /// <summary>Distância (em pixels) até a borda de um retângulo arredondado que ocupa a textura (negativa dentro).</summary>
    static float RoundRectDistance(int x, int y, int size, float r)
    {
        float half = size * 0.5f;
        float qx = Mathf.Abs(x + 0.5f - half) - (half - r - 1f);
        float qy = Mathf.Abs(y + 0.5f - half) - (half - r - 1f);
        float ox = Mathf.Max(qx, 0f), oy = Mathf.Max(qy, 0f);
        return Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
    }

    static Sprite MakeUISprite(string name, int size, int border, System.Func<int, int, Color> pixel)
    {
        MakeTexture(name, size, pixel);
        string path = TexDir + "/" + name + ".png";
        TextureImporter ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spriteBorder = new Vector4(border, border, border, border);
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.filterMode = FilterMode.Bilinear;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void LoadDisplayFonts()
    {
        fontDisplay = AssetDatabase.LoadAssetAtPath<Font>(FontDir + "/Rajdhani-Bold.ttf");
        fontDisplaySemi = AssetDatabase.LoadAssetAtPath<Font>(FontDir + "/Rajdhani-SemiBold.ttf");
        if (fontDisplay == null)
        {
            Debug.LogWarning("Rajdhani-Bold.ttf não encontrada em " + FontDir + ". Usando a DejaVu nos títulos.");
            fontDisplay = GetFont(true);
        }
        if (fontDisplaySemi == null) fontDisplaySemi = fontDisplay;
    }

    /// <summary>Painel arredondado com borda discreta (fica atrás do que for criado depois dele no mesmo pai).</summary>
    static Image MakeCard(Transform parent, Vector2 pos, Vector2 size)
    {
        Image card = MakeImage("Card", parent, UIPanel);
        card.sprite = uiRound;
        card.type = Image.Type.Sliced;
        card.raycastTarget = false;
        Place(card.rectTransform, Center, pos, size);
        Image b = MakeImage("Border", card.transform, new Color(UIAccent.r, UIAccent.g, UIAccent.b, 0.3f));
        b.sprite = uiBorder;
        b.type = Image.Type.Sliced;
        b.raycastTarget = false;
        Stretch(b.rectTransform);
        return card;
    }

    /// <summary>Título: fonte Rajdhani, um pouco maior, contorno escuro e um brilho da própria cor embaixo.</summary>
    static Text Heading(Text t, float sizeMultiplier = 1.15f)
    {
        t.font = fontDisplay;
        t.fontSize = Mathf.RoundToInt(t.fontSize * sizeMultiplier);
        Outline o = t.gameObject.AddComponent<Outline>();
        o.effectColor = new Color(0f, 0f, 0f, 0.6f);
        o.effectDistance = new Vector2(2f, -2f);
        Shadow glow = t.gameObject.AddComponent<Shadow>();
        glow.effectColor = new Color(t.color.r, t.color.g, t.color.b, 0.3f);
        glow.effectDistance = new Vector2(0f, -6f);
        return t;
    }

    /// <summary>Texto do HUD: Rajdhani com contorno escuro (legível sobre o chão claro da arena).</summary>
    static Text HudText(Text t, bool bold = false)
    {
        t.font = bold ? fontDisplay : fontDisplaySemi;
        t.fontSize = Mathf.RoundToInt(t.fontSize * 1.12f);
        Outline o = t.gameObject.AddComponent<Outline>();
        o.effectColor = new Color(0f, 0f, 0f, 0.75f);
        o.effectDistance = new Vector2(1.5f, -1.5f);
        return t;
    }

    /// <summary>Cor do fundo e da borda de um botão criado por MakeButton.</summary>
    static void SetButtonColors(Button b, Color background, Color accent)
    {
        b.GetComponent<Image>().color = background;
        Transform border = b.transform.Find("Border");
        if (border != null) border.GetComponent<Image>().color = accent;
    }

    /// <summary>Volta o texto de um botão para a DejaVu (para rótulos com símbolos, como ◀ e ▶).</summary>
    static void SymbolLabel(Button b)
    {
        Text t = b.GetComponentInChildren<Text>();
        if (t != null) t.font = GetFont(true);
    }
}
