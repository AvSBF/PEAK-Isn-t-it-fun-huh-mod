using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using IsntItReallyFunHuh.Config;
using IsntItReallyFunHuh.Core;
using IsntItReallyFunHuh.Director;
using IsntItReallyFunHuh.Patches;
using IsntItReallyFunHuh.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace IsntItReallyFunHuh;

/// <summary>
/// Isn't it really fun, huh? — a client-side console that lets one player share the joy
/// with everyone else in a private PEAK lobby.
/// </summary>
[BepInAutoPlugin]
public partial class Plugin : BaseUnityPlugin
{
    internal const string Guid = "morluto.IsntItReallyFunHuh";

    internal static ManualLogSource Log { get; private set; } = null!;
    internal static Plugin Instance { get; private set; } = null!;
    internal static ModConfig Settings { get; private set; } = null!;
    internal static PrankRunner Runner { get; private set; } = null!;
    internal static FunDirector Director { get; private set; } = null!;
    internal static FunWindow Window { get; private set; } = null!;

    private Harmony? _harmony;

    private void Awake()
    {
        Log = Logger;
        Instance = this;

        Settings = new ModConfig(Config);
        Localization.Loc.Configure(Settings.Language.Value);
        PrankCatalog.Validate();

        Runner = new PrankRunner();
        Director = new FunDirector();
        Window = new FunWindow();

        Settings.Language.SettingChanged += OnLanguageChanged;
        Runner.Applied += OnPrankApplied;
        SceneManager.sceneLoaded += OnSceneLoaded;

        _harmony = new Harmony(Guid);
        _harmony.PatchAll(typeof(InputBlockPatch));
        _harmony.PatchAll(typeof(CursorPatch));
        _harmony.PatchAll(typeof(PauseBlockPatch));

        Log.LogInfo($"Isn't it really fun, huh? loaded. Press {Settings.ToggleKey.Value} to open the menu.");
    }

    private static void OnLanguageChanged(object sender, System.EventArgs args)
    {
        Localization.Loc.Configure(Settings.Language.Value);
    }

    private static void OnPrankApplied(Prank prank, int count)
    {
        if (Settings.ShowCaptions.Value)
        {
            Captions.ShowRandom();
        }
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Window.Close();
        Director.ResetTimer();
    }

    private void Update()
    {
        Keyboard? keyboard = Keyboard.current;
        if (keyboard != null && keyboard[Settings.ToggleKey.Value].wasPressedThisFrame)
        {
            Window.Toggle();
        }

        Window.Tick();
        Director.Tick(Runner);
        Captions.Tick();
    }

    private void OnGUI()
    {
        Window.OnGUI();
        Captions.Draw();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Settings.Language.SettingChanged -= OnLanguageChanged;
        Runner.Applied -= OnPrankApplied;

        Window.Close();
        _harmony?.UnpatchSelf();
    }
}
