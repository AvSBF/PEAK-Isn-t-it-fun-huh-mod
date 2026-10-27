using HarmonyLib;
using IsntItReallyFunHuh.UI;
using UnityEngine;

namespace IsntItReallyFunHuh.Patches;

/// <summary>Zeroes gameplay input while the menu is open so the scout stops walking and looking around.</summary>
[HarmonyPatch(typeof(CharacterInput), "Sample")]
internal static class InputBlockPatch
{
    [HarmonyPostfix]
    private static void Postfix(CharacterInput __instance)
    {
        if (!Plugin.Window.BlocksInput || !Plugin.Settings.BlockGameplayInput.Value)
        {
            return;
        }

        Character? local = Character.localCharacter;
        if (local == null || local.input != __instance)
        {
            return;
        }

        __instance.ResetInput();
        __instance.pauseWasPressed = false;
    }
}

/// <summary>PEAK locks the cursor every frame; keep it free while the menu is up.</summary>
[HarmonyPatch(typeof(CursorHandler), "Update")]
internal static class CursorPatch
{
    [HarmonyPrefix]
    private static bool Prefix()
    {
        if (FunWindow.IsOpen)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            return false;
        }

        return true;
    }
}

/// <summary>Stops Escape from opening PEAK's pause menu on the frame the fun menu closes.</summary>
[HarmonyPatch(typeof(GUIManager), "UpdatePaused")]
internal static class PauseBlockPatch
{
    [HarmonyPrefix]
    private static bool Prefix()
    {
        return !Plugin.Window.BlocksInput;
    }
}
