using System.Collections.Generic;
using System.Linq;
using IsntItReallyFunHuh.Core;
using IsntItReallyFunHuh.Pranks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace IsntItReallyFunHuh.UI;

internal sealed class FunWindow
{
    private const float Width = 660f;
    private const float Height = 652f;
    private const int WindowId = 0x46554E;

    private Rect _rect = new(80f, 60f, Width, Height);
    private Vector2 _scroll;
    private PrankTab _tab = PrankTab.Status;
    private TargetMode _mode = TargetMode.AllButMe;
    private readonly HashSet<int> _picked = new();
    private float _amount = 0.45f;
    private string _hoverHint = string.Empty;
    private string _notice = string.Empty;
    private float _noticeUntil;
    private string? _confirmId;
    private float _confirmUntil;
    private int _closedFrame = -1;
    private float _screenScale = 1f;

    public static bool IsOpen { get; private set; }

    /// <summary>True while the menu is open and on the frame it closes, so Escape never leaks into the game.</summary>
    public bool BlocksInput => IsOpen || Time.frameCount == _closedFrame;

    public void Toggle()
    {
        if (IsOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    public void Open()
    {
        IsOpen = true;
        _closedFrame = -1;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        CenterIfOffscreen();
    }

    public void Close()
    {
        if (IsOpen)
        {
            _closedFrame = Time.frameCount;
        }

        IsOpen = false;
        _confirmId = null;
        _notice = string.Empty;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void Tick()
    {
        if (!IsOpen)
        {
            return;
        }

        Keyboard? keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            Close();
            return;
        }

        if (_notice.Length > 0 && Time.unscaledTime > _noticeUntil)
        {
            _notice = string.Empty;
        }

        if (_confirmId != null && Time.unscaledTime > _confirmUntil)
        {
            _confirmId = null;
        }

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void OnGUI()
    {
        if (!IsOpen)
        {
            return;
        }

        UiSkin.Ensure();

        float scale = Mathf.Clamp(Plugin.Settings.UiScale.Value, 0.6f, 2f);
        _screenScale = scale;
        Matrix4x4 previous = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));

        _rect.width = Width;
        _rect.height = Height;
        _rect = GUI.Window(WindowId, _rect, DrawWindow, GUIContent.none, UiSkin.Window);

        GUI.matrix = previous;
    }

    private void DrawWindow(int id)
    {
        GUI.DrawTexture(new Rect(0f, 0f, 4f, Height), UiSkin.AccentTexture);

        GUILayout.BeginArea(new Rect(20f, 14f, Width - 38f, Height - 28f));

        DrawHeader();
        Separator();
        DrawTargets();
        DrawPlayers();
        Separator();
        DrawTabs();

        _scroll = GUILayout.BeginScrollView(_scroll, false, false, GUIStyle.none,
            GUI.skin.verticalScrollbar, GUILayout.ExpandHeight(true));

        if (_tab == PrankTab.Director)
        {
            DrawDirector();
        }
        else
        {
            DrawPrankGrid();
        }

        GUILayout.EndScrollView();

        Separator();
        DrawFooter();

        GUILayout.EndArea();

        GUI.DragWindow(new Rect(0f, 0f, Width, 66f));
    }

    private void DrawHeader()
    {
        GUILayout.BeginHorizontal();

        GUILayout.BeginVertical();
        GUILayout.Label(Localization.Loc.Get("window.title"), UiSkin.Title);
        GUILayout.Label(Localization.Loc.Get("window.subtitle"), UiSkin.Subtitle);
        GUILayout.EndVertical();

        GUILayout.FlexibleSpace();

        GUILayout.BeginVertical();
        GUILayout.Space(4f);
        GUILayout.Label(Localization.Loc.Format("window.close_hint", Plugin.Settings.ToggleKey.Value),
            UiSkin.Small, GUILayout.Width(190f));
        GUILayout.EndVertical();

        GUILayout.EndHorizontal();
    }

    private void DrawTargets()
    {
        List<Character> players = PlayerRegistry.Players();

        GUILayout.BeginHorizontal();

        GUILayout.Label(Localization.Loc.Get("window.targets"), UiSkin.Label, GUILayout.Width(64f));

        if (GUILayout.Button(Localization.Loc.Get("window.target.all_but_me"),
                _mode.Id == TargetMode.AllButMe.Id ? UiSkin.TabActive : UiSkin.Tab, GUILayout.Height(26f)))
        {
            _mode = TargetMode.AllButMe;
        }

        if (GUILayout.Button(Localization.Loc.Get("window.target.everyone"),
                _mode.Id == TargetMode.Everyone.Id ? UiSkin.TabActive : UiSkin.Tab, GUILayout.Height(26f)))
        {
            _mode = TargetMode.Everyone;
        }

        if (GUILayout.Button(Localization.Loc.Get("window.target.pick"),
                _mode.NeedsPick ? UiSkin.TabActive : UiSkin.Tab, GUILayout.Height(26f)))
        {
            _mode = TargetMode.Picked;
        }

        GUILayout.FlexibleSpace();

        int count = ResolveTargets(players).Count;
        GUILayout.Label(Localization.Loc.Format("window.target.count", count), UiSkin.Small,
            GUILayout.Width(96f));

        GUILayout.EndHorizontal();
    }

    private void DrawPlayers()
    {
        List<Character> players = PlayerRegistry.Players();
        if (players.Count == 0)
        {
            GUILayout.Label(Localization.Loc.Get("window.empty"), UiSkin.Small);
            return;
        }

        GUILayout.BeginHorizontal();
        GUILayout.Space(64f);

        foreach (Character player in players)
        {
            if (player == null || player.photonView == null)
            {
                continue;
            }

            int viewId = player.photonView.ViewID;
            bool selected = _mode.NeedsPick && _picked.Contains(viewId);
            bool isLocal = player == Character.localCharacter;

            string name = PlayerRegistry.NameOf(player);
            if (isLocal)
            {
                name += Localization.Loc.Get("window.you");
            }

            if (PlayerRegistry.IsDown(player))
            {
                name += Localization.Loc.Get("window.dead");
            }

            string hex = ColorUtility.ToHtmlStringRGB(PlayerRegistry.ColorOf(player));
            string label = $"<color=#{hex}>●</color> {name}";

            if (GUILayout.Button(label, selected ? UiSkin.ChipOn : UiSkin.Chip,
                    GUILayout.Height(24f), GUILayout.Width(140f)))
            {
                if (!_mode.NeedsPick)
                {
                    _mode = TargetMode.Picked;
                    _picked.Clear();
                }

                if (!_picked.Add(viewId))
                {
                    _picked.Remove(viewId);
                }
            }
        }

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
    }

    private void DrawTabs()
    {
        GUILayout.BeginHorizontal();

        TabButton(PrankTab.Status, "tab.status");
        TabButton(PrankTab.Prank, "tab.prank");
        TabButton(PrankTab.Item, "tab.item");
        TabButton(PrankTab.Director, "tab.director");

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
    }

    private void TabButton(PrankTab tab, string key)
    {
        if (GUILayout.Button(Localization.Loc.Get(key), _tab == tab ? UiSkin.TabActive : UiSkin.Tab,
                GUILayout.Height(28f), GUILayout.Width(118f)))
        {
            _tab = tab;
            _scroll = Vector2.zero;
            _confirmId = null;
        }
    }

    private void DrawPrankGrid()
    {
        List<Prank> pranks = PrankCatalog.All.Where(p => p.Tab == _tab).ToList();

        for (int i = 0; i < pranks.Count; i += 2)
        {
            GUILayout.BeginHorizontal();
            DrawPrankButton(pranks[i]);
            if (i + 1 < pranks.Count)
            {
                DrawPrankButton(pranks[i + 1]);
            }
            else
            {
                GUILayout.Space(4f);
                GUILayout.Box(GUIContent.none, GUIStyle.none, GUILayout.Height(52f), GUILayout.ExpandWidth(true));
            }

            GUILayout.EndHorizontal();
        }

        GUILayout.Space(6f);
        GUILayout.Label(Localization.Loc.Get("window.hint_nasty"), UiSkin.Small);
    }

    private void DrawPrankButton(Prank prank)
    {
        bool available = prank.Available;
        bool confirming = _confirmId == prank.Id && Time.unscaledTime < _confirmUntil;

        string label = confirming ? Localization.Loc.Get("window.confirm") : prank.Label;
        GUIStyle style = !available
            ? UiSkin.ButtonDisabled
            : confirming
                ? UiSkin.TabActive
                : prank.Nasty
                    ? UiSkin.Danger
                    : UiSkin.Button;

        if (GUILayout.Button(new GUIContent(label, prank.Hint), style,
                GUILayout.Height(52f), GUILayout.ExpandWidth(true)))
        {
            OnPrankClicked(prank);
        }

        Rect last = GUILayoutUtility.GetLastRect();
        Vector2 mouse = Event.current.mousePosition / _screenScale;
        if (last.Contains(mouse))
        {
            _hoverHint = available ? prank.Hint : Localization.Loc.Get("window.host_only");
        }
    }

    private void DrawDirector()
    {
        var settings = Plugin.Settings;

        GUILayout.Space(6f);
        GUILayout.Label(
            Localization.Loc.Get(settings.DirectorEnabled.Value ? "director.enabled" : "director.disabled"),
            UiSkin.Section);

        GUILayout.Space(4f);

        string state = settings.DirectorEnabled.Value
            ? Localization.Loc.Get("window.on")
            : Localization.Loc.Get("window.off");

        if (GUILayout.Button(state, settings.DirectorEnabled.Value ? UiSkin.TabActive : UiSkin.Tab,
                GUILayout.Height(30f), GUILayout.Width(180f)))
        {
            settings.DirectorEnabled.Value = !settings.DirectorEnabled.Value;
            Plugin.Director.ResetTimer();
        }

        GUILayout.Space(8f);
        GUILayout.Label(Localization.Loc.Format("director.interval", settings.DirectorInterval.Value),
            UiSkin.Label);

        float interval = GUILayout.HorizontalSlider(settings.DirectorInterval.Value, 15f, 300f);
        settings.DirectorInterval.Value = Mathf.Round(interval / 5f) * 5f;

        GUILayout.Space(8f);

        bool includeMe = GUILayout.Toggle(settings.DirectorTargetsMe.Value,
            Localization.Loc.Get("director.targets_me"), UiSkin.Chip, GUILayout.Height(26f),
            GUILayout.Width(220f));
        settings.DirectorTargetsMe.Value = includeMe;

        bool nasty = GUILayout.Toggle(settings.DirectorUseNastyPranks.Value,
            Localization.Loc.Get("director.nasty"), UiSkin.Chip, GUILayout.Height(26f),
            GUILayout.Width(240f));
        settings.DirectorUseNastyPranks.Value = nasty;

        GUILayout.Space(10f);
        GUILayout.Label(
            Localization.Loc.Format("director.hint", settings.DirectorInterval.Value), UiSkin.Hint);

        GUILayout.Space(6f);
        GUILayout.Label(
            Localization.Loc.Format("director.next", Plugin.Director.SecondsLeft), UiSkin.Small);

        GUILayout.Space(10f);
        if (GUILayout.Button(Localization.Loc.Get("director.now"), UiSkin.Danger,
                GUILayout.Height(40f), GUILayout.Width(220f)))
        {
            Plugin.Director.FireNow();
        }
    }

    private void DrawFooter()
    {
        GUILayout.BeginHorizontal();

        GUILayout.Label(Localization.Loc.Get("window.amount"), UiSkin.Label, GUILayout.Width(54f));

        float amount = GUILayout.HorizontalSlider(_amount, 0.05f, 1f, GUILayout.Height(18f));
        _amount = Mathf.Clamp(amount, 0.05f, 1f);

        GUILayout.Label($"{Mathf.RoundToInt(_amount * 100f)}%", UiSkin.Label, GUILayout.Width(44f));

        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();

        if (GUILayout.Button(Localization.Loc.Get("window.random"), UiSkin.Button, GUILayout.Height(26f)))
        {
            FireRandom();
        }

        if (GUILayout.Button(Localization.Loc.Get("window.unstick_all"), UiSkin.Button, GUILayout.Height(26f)))
        {
            UnstickAll();
        }

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        string line = _notice.Length > 0 ? _notice : _hoverHint;
        GUILayout.Label(line.Length > 0 ? line : Localization.Loc.Get("window.amount_hint"), UiSkin.Hint,
            GUILayout.Height(30f));

        GUILayout.BeginVertical();
        var recent = Plugin.Runner.Log.Reverse().Take(2).ToList();
        if (recent.Count > 0)
        {
            GUILayout.Label(Localization.Loc.Get("window.log"), UiSkin.Small);
        }

        foreach (string entry in recent)
        {
            GUILayout.Label(entry, UiSkin.Small);
        }

        GUILayout.EndVertical();
    }

    private void FireRandom()
    {
        List<Prank> pool = PrankCatalog.All
            .Where(p => p.Tab == _tab && p.Available && !p.Nasty)
            .ToList();

        if (pool.Count == 0)
        {
            pool = PrankCatalog.All.Where(p => p.Available && !p.Nasty).ToList();
        }

        if (pool.Count == 0)
        {
            Notice(Localization.Loc.Get("window.failed"));
            return;
        }

        OnPrankClicked(pool[UnityEngine.Random.Range(0, pool.Count)]);
    }

    private void UnstickAll()
    {
        int count = 0;
        foreach (Character player in PlayerRegistry.Players())
        {
            StatusPranks.Unstick(player);
            count++;
        }

        Notice(Localization.Loc.Format("window.unstuck", count));
    }

    private List<Character> ResolveTargets()
    {
        return ResolveTargets(PlayerRegistry.Players());
    }

    private List<Character> ResolveTargets(List<Character> players)
    {
        if (_mode.NeedsPick)
        {
            return players
                .Where(p => p != null && p.photonView != null && _picked.Contains(p.photonView.ViewID))
                .ToList();
        }

        if (_mode.Id == TargetMode.Everyone.Id)
        {
            return players.ToList();
        }

        Character? local = Character.localCharacter;
        return players.Where(p => p != local).ToList();
    }

    private void OnPrankClicked(Prank prank)
    {
        if (!prank.Available)
        {
            Notice(Localization.Loc.Get("window.host_only"));
            return;
        }

        if (prank.Nasty && _confirmId != prank.Id)
        {
            _confirmId = prank.Id;
            _confirmUntil = Time.unscaledTime + 4f;
            return;
        }

        _confirmId = null;

        List<Character> targets = ResolveTargets();
        if (targets.Count == 0)
        {
            Notice(Localization.Loc.Get("window.target.none"));
            return;
        }

        int applied = Plugin.Runner.Run(prank, targets, _amount);
        if (applied == 0)
        {
            Notice(Localization.Loc.Get("window.failed"));
        }
    }

    private void Notice(string text)
    {
        _notice = text;
        _noticeUntil = Time.unscaledTime + 4f;
    }

    private void CenterIfOffscreen()
    {
        float scale = Mathf.Clamp(Plugin.Settings.UiScale.Value, 0.6f, 2f);
        float screenWidth = Screen.width / scale;
        float screenHeight = Screen.height / scale;

        _rect.x = Mathf.Clamp(_rect.x, 0f, Mathf.Max(0f, screenWidth - Width));
        _rect.y = Mathf.Clamp(_rect.y, 0f, Mathf.Max(0f, screenHeight - Height));
    }

    private static void Separator()
    {
        GUILayout.Space(5f);
        Rect rect = GUILayoutUtility.GetRect(1f, 1f, GUILayout.ExpandWidth(true), GUILayout.Height(1f));
        GUI.DrawTexture(rect, UiSkin.LineTexture);
        GUILayout.Space(5f);
    }
}

