using System.Collections.Generic;
using System.Linq;
using IsntItReallyFunHuh.Core;
using IsntItReallyFunHuh.Pranks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace IsntItReallyFunHuh.UI;

internal sealed class FunWindow
{
    private const float Width = 760f;
    private const float Height = 720f;
    private const int WindowId = 0x46554E;

    private Rect _rect = new(80f, 60f, Width, Height);
    private Vector2 _scroll;
    private PrankTab _tab = PrankTab.Status;
    private TargetMode _mode = TargetMode.AllButMe;
    private readonly HashSet<int> _picked = new();
    private float _amount = 0.45f;
    private float _restoreFraction = 1f;
    private string _hoverHint = string.Empty;
    private string _notice = string.Empty;
    private float _noticeUntil;
    private string? _confirmId;
    private float _confirmUntil;
    private int _closedFrame = -1;
    private float _screenScale = 1f;

    private string _itemFilter = string.Empty;
    private string? _itemSelected;
    private Vector2 _itemScroll;

    private SpawnSide _spawnSide = SpawnSide.Front;
    private float _spawnDistance = 6f;
    private bool _scoutmasterLive;
    private int _zombieCount = 2;
    private float _zombieRadius = 6f;
    private bool _zombieLive = true;
    private int _skeletonCount = 2;
    private float _skeletonRadius = 5f;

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
        StatusPranks.RestoreFraction = _restoreFraction;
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

        switch (_tab)
        {
            case PrankTab.Director:
                DrawDirector();
                break;
            case PrankTab.Spawn:
                DrawSpawn();
                break;
            default:
                DrawPrankGrid();
                break;
        }

        GUILayout.EndScrollView();

        Separator();
        DrawFooter();

        GUILayout.EndArea();

        GUI.DragWindow(new Rect(0f, 0f, Width, 76f));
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
            UiSkin.Small, GUILayout.Width(240f));
        GUILayout.EndVertical();

        GUILayout.EndHorizontal();
    }

    private void DrawTargets()
    {
        List<Character> players = PlayerRegistry.Players();

        GUILayout.BeginHorizontal();

        GUILayout.Label(Localization.Loc.Get("window.targets"), UiSkin.Label, GUILayout.Width(70f));

        if (GUILayout.Button(Localization.Loc.Get("window.target.all_but_me"),
                _mode.Id == TargetMode.AllButMe.Id ? UiSkin.TabActive : UiSkin.Tab,
                GUILayout.Height(32f), GUILayout.Width(118f)))
        {
            _mode = TargetMode.AllButMe;
        }

        if (GUILayout.Button(Localization.Loc.Get("window.target.everyone"),
                _mode.Id == TargetMode.Everyone.Id ? UiSkin.TabActive : UiSkin.Tab,
                GUILayout.Height(32f), GUILayout.Width(104f)))
        {
            _mode = TargetMode.Everyone;
        }

        if (GUILayout.Button(Localization.Loc.Get("window.target.pick"),
                _mode.NeedsPick ? UiSkin.TabActive : UiSkin.Tab,
                GUILayout.Height(32f), GUILayout.Width(84f)))
        {
            _mode = TargetMode.Picked;
        }

        if (GUILayout.Button(Localization.Loc.Get("window.target.aim"),
                _mode.Id == TargetMode.Aimed.Id ? UiSkin.TabActive : UiSkin.Tab,
                GUILayout.Height(32f), GUILayout.Width(104f)))
        {
            _mode = TargetMode.Aimed;
        }

        GUILayout.FlexibleSpace();

        int count = ResolveTargets(players).Count;
        string countText = _mode.Id == TargetMode.Aimed.Id && count == 0
            ? Localization.Loc.Get("window.target.aim_none")
            : Localization.Loc.Format("window.target.count", count);
        GUILayout.Label(countText, UiSkin.Small, GUILayout.Width(130f));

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
        GUILayout.Space(70f);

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
                    GUILayout.Height(28f), GUILayout.Width(160f)))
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
        TabButton(PrankTab.Spawn, "tab.spawn");
        TabButton(PrankTab.Director, "tab.director");

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
    }

    private void TabButton(PrankTab tab, string key)
    {
        if (GUILayout.Button(Localization.Loc.Get(key), _tab == tab ? UiSkin.TabActive : UiSkin.Tab,
                GUILayout.Height(34f), GUILayout.Width(132f)))
        {
            _tab = tab;
            _scroll = Vector2.zero;
            _confirmId = null;
        }
    }

    private void DrawPrankGrid()
    {
        if (_tab == PrankTab.Status)
        {
            DrawStatusControls();
        }

        if (_tab == PrankTab.Prank && ChickenPranks.IsActive)
        {
            GUILayout.Space(4f);
            GUILayout.Label(Localization.Loc.Format("chicken.active", ChickenPranks.TargetCount),
                UiSkin.Small);
        }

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
                GUILayout.Box(GUIContent.none, GUIStyle.none, GUILayout.Height(62f), GUILayout.ExpandWidth(true));
            }

            GUILayout.EndHorizontal();
        }

        if (_tab == PrankTab.Item)
        {
            DrawItemPicker();
        }

        GUILayout.Space(6f);
        GUILayout.Label(Localization.Loc.Get("window.hint_nasty"), UiSkin.Small);
    }

    /// <summary>Status strength and the share the Mercy button restores, right where they are used.</summary>
    private void DrawStatusControls()
    {
        GUILayout.Space(4f);

        GUILayout.Label(Localization.Loc.Format("status.amount", Mathf.RoundToInt(_amount * 100f)),
            UiSkin.Label);
        float amount = GUILayout.HorizontalSlider(_amount, 0.05f, 1f, GUILayout.Height(22f));
        _amount = Mathf.Clamp(Mathf.Round(amount / 0.05f) * 0.05f, 0.05f, 1f);

        GUILayout.Label(
            Localization.Loc.Format("status.restore", Mathf.RoundToInt(_restoreFraction * 100f)),
            UiSkin.Label);
        float restore = GUILayout.HorizontalSlider(_restoreFraction, 0f, 1f, GUILayout.Height(22f));
        _restoreFraction = Mathf.Clamp(Mathf.Round(restore / 0.05f) * 0.05f, 0f, 1f);
        StatusPranks.RestoreFraction = _restoreFraction;

        GUILayout.Label(Localization.Loc.Get("status.hint"), UiSkin.Hint);
        GUILayout.Space(2f);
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
                GUILayout.Height(62f), GUILayout.ExpandWidth(true)))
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
                GUILayout.Height(36f), GUILayout.Width(200f)))
        {
            settings.DirectorEnabled.Value = !settings.DirectorEnabled.Value;
            Plugin.Director.ResetTimer();
        }

        GUILayout.Space(8f);
        GUILayout.Label(Localization.Loc.Format("director.interval", settings.DirectorInterval.Value),
            UiSkin.Label);

        float interval = GUILayout.HorizontalSlider(settings.DirectorInterval.Value, 15f, 300f,
            GUILayout.Height(22f));
        settings.DirectorInterval.Value = Mathf.Round(interval / 5f) * 5f;

        GUILayout.Space(8f);

        bool includeMe = GUILayout.Toggle(settings.DirectorTargetsMe.Value,
            Localization.Loc.Get("director.targets_me"), UiSkin.Chip, GUILayout.Height(32f),
            GUILayout.Width(240f));
        settings.DirectorTargetsMe.Value = includeMe;

        bool nasty = GUILayout.Toggle(settings.DirectorUseNastyPranks.Value,
            Localization.Loc.Get("director.nasty"), UiSkin.Chip, GUILayout.Height(32f),
            GUILayout.Width(260f));
        settings.DirectorUseNastyPranks.Value = nasty;

        GUILayout.Space(10f);
        GUILayout.Label(
            Localization.Loc.Format("director.hint", settings.DirectorInterval.Value), UiSkin.Hint);

        GUILayout.Space(6f);
        GUILayout.Label(
            Localization.Loc.Format("director.next", Plugin.Director.SecondsLeft), UiSkin.Small);

        GUILayout.Space(10f);
        if (GUILayout.Button(Localization.Loc.Get("director.now"), UiSkin.Danger,
                GUILayout.Height(46f), GUILayout.Width(240f)))
        {
            Plugin.Director.FireNow();
        }
    }

    private void DrawSpawn()
    {
        GUILayout.Space(6f);
        GUILayout.Label(Localization.Loc.Get("spawn.title"), UiSkin.Section);
        GUILayout.Label(Localization.Loc.Get("spawn.subtitle"), UiSkin.Hint);

        GUILayout.Space(8f);
        GUILayout.Label(Localization.Loc.Get("spawn.scoutmaster"), UiSkin.Label);

        GUILayout.BeginHorizontal();
        GUILayout.Label(Localization.Loc.Get("spawn.side"), UiSkin.Small, GUILayout.Width(90f));
        SideButton(SpawnSide.Front, "spawn.side.front");
        SideButton(SpawnSide.Behind, "spawn.side.behind");
        SideButton(SpawnSide.Left, "spawn.side.left");
        SideButton(SpawnSide.Right, "spawn.side.right");
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        DistanceSlider(ref _spawnDistance);
        BehaviourRow(ref _scoutmasterLive);

        if (GUILayout.Button(Localization.Loc.Get("spawn.scoutmaster.button"), UiSkin.Button,
                GUILayout.Height(36f)))
        {
            SpawnScoutmasters();
        }

        GUILayout.Space(10f);
        GUILayout.Label(Localization.Loc.Get("spawn.zombies"), UiSkin.Label);
        CountSlider(ref _zombieCount);
        RadiusSlider(ref _zombieRadius);
        BehaviourRow(ref _zombieLive);

        if (GUILayout.Button(Localization.Loc.Get("spawn.zombies.button"), UiSkin.Button,
                GUILayout.Height(36f)))
        {
            SpawnZombies();
        }

        GUILayout.Space(10f);
        GUILayout.Label(Localization.Loc.Get("spawn.skeletons"), UiSkin.Label);
        CountSlider(ref _skeletonCount);
        RadiusSlider(ref _skeletonRadius);

        if (GUILayout.Button(Localization.Loc.Get("spawn.skeletons.button"), UiSkin.Button,
                GUILayout.Height(36f)))
        {
            SpawnSkeletons();
        }

        GUILayout.Space(12f);
        GUILayout.Label(Localization.Loc.Format("spawn.spawned", SpawnPranks.Count), UiSkin.Small);

        if (GUILayout.Button(Localization.Loc.Get("spawn.cleanup.button"), UiSkin.Danger,
                GUILayout.Height(34f), GUILayout.Width(270f)))
        {
            int removed = SpawnPranks.ClearAll();
            Notice(Localization.Loc.Format("spawn.cleared", removed));
        }

        GUILayout.Label(Localization.Loc.Get("spawn.cleanup.hint"), UiSkin.Hint);
    }

    private void DrawItemPicker()
    {
        GUILayout.Space(12f);
        GUILayout.Label(Localization.Loc.Get("items.title"), UiSkin.Section);

        IReadOnlyList<string> items = ItemPranks.ItemNames();
        if (items.Count == 0)
        {
            GUILayout.Label(Localization.Loc.Get("items.not_ready"), UiSkin.Hint);
            return;
        }

        GUILayout.BeginHorizontal();
        GUILayout.Label(Localization.Loc.Get("items.filter"), UiSkin.Small, GUILayout.Width(108f));
        _itemFilter = GUILayout.TextField(_itemFilter, UiSkin.Field, GUILayout.Height(28f));
        if (GUILayout.Button(Localization.Loc.Get("items.clear_filter"), UiSkin.Chip,
                GUILayout.Height(28f), GUILayout.Width(72f)))
        {
            _itemFilter = string.Empty;
        }

        GUILayout.EndHorizontal();

        List<string> matches = FilterItems(items);
        if (matches.Count == 0)
        {
            GUILayout.Label(Localization.Loc.Get("items.none"), UiSkin.Small);
        }
        else
        {
            _itemScroll = GUILayout.BeginScrollView(_itemScroll, false, true, GUIStyle.none,
                GUI.skin.verticalScrollbar, GUILayout.Height(132f));

            const int columns = 3;
            for (int i = 0; i < matches.Count; i += columns)
            {
                GUILayout.BeginHorizontal();
                for (int column = 0; column < columns; column++)
                {
                    int index = i + column;
                    if (index >= matches.Count)
                    {
                        GUILayout.Space(4f);
                        GUILayout.Box(GUIContent.none, GUIStyle.none, GUILayout.Height(28f),
                            GUILayout.ExpandWidth(true));
                        continue;
                    }

                    string name = matches[index];
                    bool selected = string.Equals(name, _itemSelected, System.StringComparison.Ordinal);
                    if (GUILayout.Button(name, selected ? UiSkin.ChipOn : UiSkin.Chip,
                            GUILayout.Height(28f), GUILayout.ExpandWidth(true)))
                    {
                        _itemSelected = name;
                    }
                }

                GUILayout.EndHorizontal();
            }

            GUILayout.EndScrollView();
        }

        GUILayout.BeginHorizontal();
        GUILayout.Label(_itemSelected != null
                ? Localization.Loc.Format("items.selected", _itemSelected)
                : Localization.Loc.Get("items.none"),
            UiSkin.Small);

        GUILayout.FlexibleSpace();

        if (GUILayout.Button(Localization.Loc.Get("items.give"),
                _itemSelected != null ? UiSkin.Button : UiSkin.ButtonDisabled,
                GUILayout.Height(32f), GUILayout.Width(190f)))
        {
            GiveSelectedItem();
        }

        GUILayout.EndHorizontal();
    }

    private void SideButton(SpawnSide side, string key)
    {
        if (GUILayout.Button(Localization.Loc.Get(key),
                _spawnSide == side ? UiSkin.TabActive : UiSkin.Tab,
                GUILayout.Height(30f), GUILayout.Width(88f)))
        {
            _spawnSide = side;
        }
    }

    private static void BehaviourRow(ref bool live)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label(Localization.Loc.Get("spawn.mode"), UiSkin.Small, GUILayout.Width(90f));

        if (GUILayout.Button(Localization.Loc.Get("spawn.mode.stand"),
                !live ? UiSkin.TabActive : UiSkin.Tab,
                GUILayout.Height(30f), GUILayout.Width(134f)))
        {
            live = false;
        }

        if (GUILayout.Button(Localization.Loc.Get("spawn.mode.chase"),
                live ? UiSkin.TabActive : UiSkin.Tab,
                GUILayout.Height(30f), GUILayout.Width(134f)))
        {
            live = true;
        }

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
    }

    private static void CountSlider(ref int value)
    {
        GUILayout.Label(Localization.Loc.Format("spawn.count", value), UiSkin.Small);
        float slider = GUILayout.HorizontalSlider(value, 1f, 10f, GUILayout.Height(24f));
        value = Mathf.Clamp(Mathf.RoundToInt(slider), 1, 10);
    }

    private static void RadiusSlider(ref float value)
    {
        GUILayout.Label(Localization.Loc.Format("spawn.radius", value), UiSkin.Small);
        float slider = GUILayout.HorizontalSlider(value, 2f, 20f, GUILayout.Height(24f));
        value = Mathf.Clamp(Mathf.Round(slider), 2f, 20f);
    }

    private void DistanceSlider(ref float value)
    {
        GUILayout.Label(Localization.Loc.Format("spawn.distance", value), UiSkin.Small);
        float slider = GUILayout.HorizontalSlider(value, 3f, 20f, GUILayout.Height(24f));
        value = Mathf.Clamp(Mathf.Round(slider), 3f, 20f);
    }

    private void SpawnScoutmasters()
    {
        List<Character> targets = ResolveTargets();
        if (targets.Count == 0)
        {
            Notice(Localization.Loc.Get("spawn.no_target"));
            return;
        }

        int spawned = SpawnPranks.Scoutmaster(targets, _spawnSide, _spawnDistance, _scoutmasterLive);
        Notice(spawned > 0
            ? Localization.Loc.Format("spawn.done", spawned)
            : Localization.Loc.Get("spawn.failed"));
    }

    private void SpawnZombies()
    {
        List<Character> targets = ResolveTargets();
        if (targets.Count == 0)
        {
            Notice(Localization.Loc.Get("spawn.no_target"));
            return;
        }

        int spawned = SpawnPranks.Zombies(targets, _zombieCount, _zombieRadius, _zombieLive);
        Notice(spawned > 0
            ? Localization.Loc.Format("spawn.done", spawned)
            : Localization.Loc.Get("spawn.failed"));
    }

    private void SpawnSkeletons()
    {
        List<Character> targets = ResolveTargets();
        if (targets.Count == 0)
        {
            Notice(Localization.Loc.Get("spawn.no_target"));
            return;
        }

        int spawned = SpawnPranks.Skeletons(targets, _skeletonCount, _skeletonRadius);
        Notice(spawned > 0
            ? Localization.Loc.Format("spawn.done", spawned)
            : Localization.Loc.Get("spawn.failed"));
    }

    private List<string> FilterItems(IReadOnlyList<string> items)
    {
        string filter = _itemFilter.Trim();
        if (filter.Length == 0)
        {
            return items.ToList();
        }

        return items
            .Where(name => name.IndexOf(filter, System.StringComparison.OrdinalIgnoreCase) >= 0)
            .ToList();
    }

    private void GiveSelectedItem()
    {
        if (_itemSelected == null)
        {
            return;
        }

        List<Character> targets = ResolveTargets();
        if (targets.Count == 0)
        {
            Notice(Localization.Loc.Get("window.target.none"));
            return;
        }

        int given = 0;
        foreach (Character target in targets)
        {
            if (ItemPranks.Give(target, _itemSelected))
            {
                given++;
            }
        }

        Notice(given > 0
            ? Localization.Loc.Format("items.given", _itemSelected, given)
            : Localization.Loc.Get("window.failed"));
    }

    private void DrawFooter()
    {
        GUILayout.BeginHorizontal();

        GUILayout.Label(Localization.Loc.Get("window.amount"), UiSkin.Label, GUILayout.Width(68f));

        float amount = GUILayout.HorizontalSlider(_amount, 0.05f, 1f, GUILayout.Height(22f));
        _amount = Mathf.Clamp(amount, 0.05f, 1f);

        GUILayout.Label($"{Mathf.RoundToInt(_amount * 100f)}%", UiSkin.Label, GUILayout.Width(54f));

        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();

        if (GUILayout.Button(Localization.Loc.Get("window.random"), UiSkin.Button, GUILayout.Height(34f)))
        {
            FireRandom();
        }

        if (GUILayout.Button(Localization.Loc.Get("window.unstick_all"), UiSkin.Button, GUILayout.Height(34f)))
        {
            UnstickAll();
        }

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        string line = _notice.Length > 0 ? _notice : _hoverHint;
        GUILayout.Label(line.Length > 0 ? line : Localization.Loc.Get("window.amount_hint"), UiSkin.Hint,
            GUILayout.Height(38f));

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
            .Where(p => p.Tab == _tab && p.Available && !p.Nasty && !p.Global)
            .ToList();

        if (pool.Count == 0)
        {
            pool = PrankCatalog.All.Where(p => p.Available && !p.Nasty && !p.Global).ToList();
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

        if (_mode.Id == TargetMode.Aimed.Id)
        {
            Character? aimed = PlayerRegistry.FindAimed();
            return aimed != null ? new List<Character> { aimed } : new List<Character>();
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

        if (prank.Global)
        {
            _confirmId = null;
            int fired = Plugin.Runner.RunGlobal(prank, _amount);
            if (fired == 0)
            {
                Notice(Localization.Loc.Get("window.failed"));
            }
            else if (prank.Id == "chicken_off" && !Photon.Pun.PhotonNetwork.IsMasterClient)
            {
                Notice(Localization.Loc.Get("chicken.guest_cancel"));
            }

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

