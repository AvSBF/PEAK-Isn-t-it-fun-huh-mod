using UnityEngine;
using Random = UnityEngine.Random;

namespace IsntItReallyFunHuh.UI;

internal static class Captions
{
    private const float Duration = 3.6f;
    private const int CaptionCount = 12;

    private static string _text = string.Empty;
    private static float _shownAt;
    private static float _hideAt;
    private static GUIStyle? _style;
    private static GUIStyle? _shadow;

    public static void ShowRandom()
    {
        _text = Localization.Loc.Get("caption." + Random.Range(0, CaptionCount));
        _shownAt = Time.unscaledTime;
        _hideAt = Time.unscaledTime + Duration;
    }

    public static void Tick()
    {
        if (_text.Length > 0 && Time.unscaledTime > _hideAt)
        {
            _text = string.Empty;
        }
    }

    public static void Draw()
    {
        if (_text.Length == 0)
        {
            return;
        }

        EnsureStyles();

        float age = Time.unscaledTime - _shownAt;
        float remaining = _hideAt - Time.unscaledTime;
        float alpha = Mathf.Clamp01(Mathf.Min(age / 0.25f, remaining / 0.6f));

        var rect = new Rect(0f, Screen.height * 0.13f, Screen.width, 64f);

        Color old = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, alpha);

        var shadowRect = new Rect(rect.x + 2f, rect.y + 2f, rect.width, rect.height);
        GUI.Label(shadowRect, _text, _shadow);
        GUI.Label(rect, _text, _style);

        GUI.color = old;
    }

    private static void EnsureStyles()
    {
        if (_style != null)
        {
            return;
        }

        _style = new GUIStyle(GUI.skin.label)
        {
            fontSize = 26,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            richText = false,
            normal = { textColor = new Color(0.98f, 0.94f, 0.88f) },
        };

        if (UiSkin.GameFont != null)
        {
            _style.font = UiSkin.GameFont;
        }

        _shadow = new GUIStyle(_style)
        {
            normal = { textColor = new Color(0f, 0f, 0f, 0.85f) },
        };
    }
}
