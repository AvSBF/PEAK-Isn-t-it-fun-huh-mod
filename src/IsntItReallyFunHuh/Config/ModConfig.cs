using BepInEx.Configuration;
using UnityEngine.InputSystem;

namespace IsntItReallyFunHuh.Config;

/// <summary>User-facing settings, all stored in BepInEx/config/morluto.IsntItReallyFunHuh.cfg.</summary>
internal sealed class ModConfig
{
    public ConfigEntry<ModLanguage> Language { get; }
    public ConfigEntry<Key> ToggleKey { get; }
    public ConfigEntry<bool> BlockGameplayInput { get; }
    public ConfigEntry<float> UiScale { get; }
    public ConfigEntry<bool> ShowCaptions { get; }

    public ConfigEntry<bool> DirectorEnabled { get; }
    public ConfigEntry<float> DirectorInterval { get; }
    public ConfigEntry<bool> DirectorTargetsMe { get; }
    public ConfigEntry<bool> DirectorUseNastyPranks { get; }

    public ModConfig(ConfigFile config)
    {
        Language = config.Bind(
            "General",
            "Language",
            ModLanguage.Auto,
            "Menu language. Auto follows the game/OS language.");

        ToggleKey = config.Bind(
            "General",
            "ToggleKey",
            Key.F8,
            "Key that opens and closes the fun menu.");

        BlockGameplayInput = config.Bind(
            "General",
            "BlockGameplayInput",
            true,
            "Freeze the scout (movement, camera, interactions) while the menu is open.");

        UiScale = config.Bind(
            "General",
            "UiScale",
            1f,
            new ConfigDescription(
                "Scale of the menu window.",
                new AcceptableValueRange<float>(0.7f, 1.6f)));

        ShowCaptions = config.Bind(
            "General",
            "ShowCaptions",
            true,
            "Show the mod's sarcastic comments on screen after a prank.");

        DirectorEnabled = config.Bind(
            "Director",
            "Enabled",
            false,
            "Hands the wheel to the Fun Director: it pranks random scouts on a timer.");

        DirectorInterval = config.Bind(
            "Director",
            "IntervalSeconds",
            75f,
            new ConfigDescription(
                "Average time between automatic pranks.",
                new AcceptableValueRange<float>(15f, 300f)));

        DirectorTargetsMe = config.Bind(
            "Director",
            "IncludeMe",
            false,
            "Let the Fun Director pick you as a victim too.");

        DirectorUseNastyPranks = config.Bind(
            "Director",
            "AllowNastyPranks",
            false,
            "Include the nastier pranks (curse, kill, petrify, zombify) in the automatic rotation.");
    }
}
