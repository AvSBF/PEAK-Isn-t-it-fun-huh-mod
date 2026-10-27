using System;
using System.Collections.Generic;
using UnityEngine;

namespace IsntItReallyFunHuh.Core;

internal enum PrankTab
{
    Status,
    Prank,
    Item,
    Spawn,
    Director,
}

/// <summary>One row in the fun menu. Label and hint come from the localization table by <see cref="Id"/>.</summary>
internal sealed class Prank
{
    public Prank(string id, PrankTab tab, Action<Character, float> execute)
    {
        Id = id;
        Tab = tab;
        Execute = execute;
    }

    public string Id { get; }
    public PrankTab Tab { get; }
    public Action<Character, float> Execute { get; }

    /// <summary>Excluded from the automatic director rotation unless the user allows nasty pranks.</summary>
    public bool Nasty { get; init; }

    /// <summary>Only works when the local player is the lobby host (master client).</summary>
    public bool HostOnly { get; init; }

    /// <summary>Uses the global amount slider.</summary>
    public bool UsesAmount { get; init; }

    /// <summary>May be picked by the Fun Director without extra settings.</summary>
    public bool DirectorSafe { get; init; } = true;

    /// <summary>Runs once, ignores the target selection, and never appears in the director rotation.</summary>
    public bool Global { get; init; }

    public string Label => Localization.Loc.Get("prank." + Id);
    public string Hint => Localization.Loc.Get("prank." + Id + ".hint");
    public bool Available => !HostOnly || Photon.Pun.PhotonNetwork.IsMasterClient;
}

internal readonly struct TargetMode
{
    private TargetMode(string id, bool needsPick)
    {
        Id = id;
        NeedsPick = needsPick;
    }

    public string Id { get; }
    public bool NeedsPick { get; }

    public static TargetMode AllButMe => new("all_but_me", false);
    public static TargetMode Everyone => new("everyone", false);
    public static TargetMode Picked => new("pick", true);
    public static TargetMode Aimed => new("aim", false);
}

internal sealed class PrankRunner
{
    private const int MaxLogEntries = 5;

    private readonly Queue<string> _log = new();

    public event Action<Prank, int>? Applied;

    public IReadOnlyCollection<string> Log => _log;

    public int Run(Prank prank, IReadOnlyList<Character> targets, float amount)
    {
        int applied = 0;

        foreach (Character target in targets)
        {
            if (target == null)
            {
                continue;
            }

            try
            {
                prank.Execute(target, amount);
                applied++;
            }
            catch (Exception exception)
            {
                Plugin.Log.LogWarning($"Prank '{prank.Id}' failed on '{PlayerRegistry.NameOf(target)}': {exception}");
            }
        }

        if (applied > 0)
        {
            string entry = Localization.Loc.Format("log.applied", prank.Label, applied);
            _log.Enqueue($"{DateTime.Now:HH:mm:ss}  {entry}");
            while (_log.Count > MaxLogEntries)
            {
                _log.Dequeue();
            }

            Applied?.Invoke(prank, applied);
        }
        else
        {
            Plugin.Log.LogInfo($"Prank '{prank.Id}' found no valid targets.");
        }

        return applied;
    }

    /// <summary>Fires a one-shot action (cancel buttons, cleanup) without requiring a target.</summary>
    public int RunGlobal(Prank prank, float amount)
    {
        try
        {
            prank.Execute(Character.localCharacter, amount);
            _log.Enqueue($"{DateTime.Now:HH:mm:ss}  {Localization.Loc.Format("log.applied", prank.Label, 1)}");
            while (_log.Count > MaxLogEntries)
            {
                _log.Dequeue();
            }

            Applied?.Invoke(prank, 1);
            return 1;
        }
        catch (Exception exception)
        {
            Plugin.Log.LogWarning($"Global prank '{prank.Id}' failed: {exception}");
            return 0;
        }
    }
}

internal static class PlayerRegistry
{
    public static List<Character> Players()
    {
        var result = new List<Character>();
        List<Character> all = Character.AllCharacters;
        for (int i = 0; i < all.Count; i++)
        {
            Character character = all[i];
            if (character == null || !character.IsPlayerControlled)
            {
                continue;
            }

            result.Add(character);
        }

        return result;
    }

    public static Character? Local => Character.localCharacter;

    public static string NameOf(Character character)
    {
        string name = character.characterName;
        if (string.IsNullOrWhiteSpace(name))
        {
            Photon.Realtime.Player? owner = character.photonView != null ? character.photonView.Owner : null;
            name = owner != null ? owner.NickName : "Scout";
        }

        return name;
    }

    public static Color ColorOf(Character character)
    {
        try
        {
            return character.refs.customization.PlayerColor;
        }
        catch
        {
            return Color.white;
        }
    }

    public static bool IsDown(Character character)
    {
        return character.data != null && (character.data.dead || character.data.fullyPassedOut);
    }

    /// <summary>The scout the local player is currently aiming at, if any.</summary>
    public static Character? FindAimed(float maxDistance = 40f, float maxAngle = 24f)
    {
        Character? local = Local;
        MainCamera? camera = MainCamera.instance;
        if (local == null || camera == null)
        {
            return null;
        }

        Transform eye = camera.transform;
        Character? best = null;
        float bestScore = float.MaxValue;

        foreach (Character player in Players())
        {
            if (player == local)
            {
                continue;
            }

            Vector3 toPlayer = player.Center - eye.position;
            float distance = toPlayer.magnitude;
            if (distance > maxDistance)
            {
                continue;
            }

            float angle = Vector3.Angle(eye.forward, toPlayer);
            if (angle > maxAngle)
            {
                continue;
            }

            if (HelperFunctions.LineCheck(eye.position, player.Center,
                    HelperFunctions.LayerType.TerrainMap).transform != null)
            {
                continue;
            }

            float score = angle + distance * 0.15f;
            if (score < bestScore)
            {
                best = player;
                bestScore = score;
            }
        }

        return best;
    }
}
