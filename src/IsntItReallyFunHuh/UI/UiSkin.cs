using System.Collections.Generic;
using UnityEngine;

namespace IsntItReallyFunHuh.UI;

/// <summary>Flat, dark-red look that matches PEAK's menu without shipping any assets.</summary>
internal static class UiSkin
{
    public static readonly Color Text = new(0.95f, 0.93f, 0.90f);
    public static readonly Color Muted = new(0.62f, 0.57f, 0.63f);
    public static readonly Color Accent = new(0.88f, 0.27f, 0.18f);

    private static bool _built;
    private static Font? _font;

    private static Texture2D _background = null!;
    private static Texture2D _panel = null!;
    private static Texture2D _panelHover = null!;
    private static Texture2D _accent = null!;
    private static Texture2D _accentDim = null!;
    private static Texture2D _danger = null!;
    private static Texture2D _line = null!;
    private static Texture2D _chipOn = null!;

    public static GUIStyle Window = null!;
    public static GUIStyle Title = null!;
    public static GUIStyle Subtitle = null!;
    public static GUIStyle Section = null!;
    public static GUIStyle Label = null!;
    public static GUIStyle Small = null!;
    public static GUIStyle Hint = null!;
    public static GUIStyle Tab = null!;
    public static GUIStyle TabActive = null!;
    public static GUIStyle Button = null!;
    public static GUIStyle ButtonHover = null!;
    public static GUIStyle ButtonDisabled = null!;
    public static GUIStyle Danger = null!;
    public static GUIStyle Chip = null!;
    public static GUIStyle ChipOn = null!;
    public static GUIStyle Field = null!;

    public static Texture2D AccentTexture => _accent;
    public static Texture2D LineTexture => _line;

    /// <summary>Font used by the menu, exposed so other IMGUI code (captions) can match it.</summary>
    public static Font? GameFont => _font;

    public static void Ensure()
    {
        if (_built)
        {
            return;
        }

        _built = true;

        _font = ResolveFont();

        _background = Solid(new Color(0.055f, 0.047f, 0.062f, 0.985f));
        _panel = Solid(new Color(0.115f, 0.095f, 0.125f, 1f));
        _panelHover = Solid(new Color(0.175f, 0.140f, 0.180f, 1f));
        _accent = Solid(Accent);
        _accentDim = Solid(new Color(0.36f, 0.12f, 0.09f, 1f));
        _danger = Solid(new Color(0.28f, 0.08f, 0.07f, 1f));
        _line = Solid(new Color(0.25f, 0.21f, 0.26f, 1f));
        _chipOn = Solid(new Color(0.42f, 0.15f, 0.10f, 1f));

        Window = new GUIStyle(GUI.skin.window)
        {
            padding = new RectOffset(0, 0, 0, 0),
            border = new RectOffset(0, 0, 0, 0),
            margin = new RectOffset(0, 0, 0, 0),
            normal = { background = _background, textColor = Text },
            hover = { background = _background, textColor = Text },
            active = { background = _background, textColor = Text },
            focused = { background = _background, textColor = Text },
            onNormal = { background = _background, textColor = Text },
            onHover = { background = _background, textColor = Text },
            onActive = { background = _background, textColor = Text },
            onFocused = { background = _background, textColor = Text },
        };

        Title = new GUIStyle(GUI.skin.label)
        {
            fontSize = 26,
            fontStyle = FontStyle.Bold,
            richText = true,
            normal = { textColor = Text },
        };

        Subtitle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 13,
            richText = true,
            normal = { textColor = Muted },
        };

        Section = new GUIStyle(GUI.skin.label)
        {
            fontSize = 17,
            fontStyle = FontStyle.Bold,
            richText = true,
            normal = { textColor = Text },
        };

        Label = new GUIStyle(GUI.skin.label)
        {
            fontSize = 14,
            richText = true,
            alignment = TextAnchor.MiddleLeft,
            normal = { textColor = Text },
        };

        Small = new GUIStyle(GUI.skin.label)
        {
            fontSize = 12,
            richText = true,
            alignment = TextAnchor.MiddleLeft,
            normal = { textColor = Muted },
        };

        Hint = new GUIStyle(GUI.skin.label)
        {
            fontSize = 13,
            richText = true,
            wordWrap = true,
            normal = { textColor = Muted },
        };

        Tab = ButtonStyle(_panel, _panelHover, Muted, 14, FontStyle.Bold);
        TabActive = ButtonStyle(_accentDim, _accentDim, Text, 14, FontStyle.Bold);
        Button = ButtonStyle(_panel, _panelHover, Text, 14, FontStyle.Normal);
        ButtonHover = ButtonStyle(_panelHover, _panelHover, Text, 14, FontStyle.Normal);
        ButtonDisabled = ButtonStyle(_panel, _panel, new Color(0.40f, 0.36f, 0.41f), 14, FontStyle.Normal);
        Danger = ButtonStyle(_danger, _accentDim, new Color(0.96f, 0.74f, 0.70f), 14, FontStyle.Normal);
        Chip = ButtonStyle(_panel, _panelHover, Text, 13, FontStyle.Normal);
        ChipOn = ButtonStyle(_chipOn, _chipOn, Text, 13, FontStyle.Bold);

        Field = new GUIStyle(GUI.skin.textField)
        {
            fontSize = 13,
            alignment = TextAnchor.MiddleLeft,
            border = new RectOffset(0, 0, 0, 0),
            padding = new RectOffset(8, 8, 4, 4),
            margin = new RectOffset(2, 2, 2, 2),
            normal = { background = _panel, textColor = Text },
            hover = { background = _panelHover, textColor = Text },
            active = { background = _panelHover, textColor = Text },
            focused = { background = _panelHover, textColor = Text },
            onNormal = { background = _panel, textColor = Text },
            onHover = { background = _panelHover, textColor = Text },
            onActive = { background = _panelHover, textColor = Text },
            onFocused = { background = _panelHover, textColor = Text },
        };

        if (_font != null)
        {
            foreach (GUIStyle style in AllStyles())
            {
                style.font = _font;
            }
        }
    }

    /// <summary>
    /// Unity's built-in IMGUI font is a stripped-down asset, so Cyrillic text and symbols can
    /// come out as boxes. Ask the OS for a normal UI font instead and fall back silently.
    /// </summary>
    private static Font? ResolveFont()
    {
        try
        {
            return Font.CreateDynamicFontFromOSFont(
                new[] { "Segoe UI", "Arial", "Helvetica Neue", "Helvetica", "DejaVu Sans", "Noto Sans", "Liberation Sans" },
                16);
        }
        catch
        {
            return null;
        }
    }

    private static IEnumerable<GUIStyle> AllStyles()
    {
        yield return Title;
        yield return Subtitle;
        yield return Section;
        yield return Label;
        yield return Small;
        yield return Hint;
        yield return Tab;
        yield return TabActive;
        yield return Button;
        yield return ButtonHover;
        yield return ButtonDisabled;
        yield return Danger;
        yield return Chip;
        yield return ChipOn;
        yield return Field;
    }

    private static GUIStyle ButtonStyle(Texture2D normal, Texture2D hover, Color color, int size, FontStyle fontStyle)
    {
        var style = new GUIStyle(GUI.skin.button)
        {
            fontSize = size,
            fontStyle = fontStyle,
            richText = true,
            alignment = TextAnchor.MiddleCenter,
            border = new RectOffset(0, 0, 0, 0),
            padding = new RectOffset(8, 8, 6, 6),
            margin = new RectOffset(2, 2, 2, 2),
            normal = { background = normal, textColor = color },
            hover = { background = hover, textColor = Text },
            active = { background = normal, textColor = Text },
            focused = { background = normal, textColor = color },
            onNormal = { background = hover, textColor = Text },
        };

        return style;
    }

    private static Texture2D Solid(Color color)
    {
        var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
        };
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }
}
