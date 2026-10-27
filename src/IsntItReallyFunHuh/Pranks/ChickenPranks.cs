using System.Collections;
using System.Collections.Generic;
using IsntItReallyFunHuh.Core;
using Photon.Pun;
using UnityEngine;

namespace IsntItReallyFunHuh.Pranks;

/// <summary>
/// PEAK's cannibalism hallucination turns every other scout into a chicken when the local
/// player is hungry enough. We reuse that exact mechanism: push every observer above the
/// hunger threshold, then use the per-character "can be cannibalized" flag as a filter so
/// only the chosen scouts are drawn as chickens.
///
/// The flag is networked through PEAK's own <c>RPCA_SyncCanBeCannibalized</c>, so vanilla
/// clients obey it without installing anything. The observer still needs the game's
/// "Cannibalism" accessibility setting enabled, which is the default.
/// </summary>
internal static class ChickenPranks
{
    private const float HungerThreshold = 0.70f;
    private const float HungerTarget = 0.78f;
    private const float ReapplyInterval = 2f;

    private sealed class Snapshot
    {
        public int ViewID;
        public bool Permitted;
        public float Hunger;
    }

    private static readonly Dictionary<int, Snapshot> Snapshots = new();
    private static readonly HashSet<int> Targets = new();

    private static bool _active;
    private static bool _suppressed;
    private static float _nextApply;

    public static bool IsActive => _active;
    public static int TargetCount => Targets.Count;

    public static void Activate(Character target)
    {
        if (target == null || target.photonView == null)
        {
            return;
        }

        // A previous guest-side cancel may still be holding the permissions down.
        if (_suppressed)
        {
            RestorePermissions(Snapshots.Values);
            Snapshots.Clear();
            _suppressed = false;
        }

        EnsureSnapshot(target);
        Targets.Add(target.photonView.ViewID);
        _active = true;

        Apply();
        _nextApply = Time.unscaledTime + ReapplyInterval;
    }

    public static void Cancel()
    {
        if (!_active && !_suppressed)
        {
            return;
        }

        if (PhotonNetwork.IsMasterClient)
        {
            // The host is allowed to send negative status deltas, so it can put hunger back.
            RestoreHunger();

            var snapshots = new List<Snapshot>(Snapshots.Values);
            Plugin.Instance.StartCoroutine(RestorePermissionsLater(snapshots, 0.35f));

            Snapshots.Clear();
            Targets.Clear();
            _active = false;
            _suppressed = false;
            return;
        }

        // A guest cannot lower another client's hunger. Keep the cannibalism filter closed
        // for everybody so no new chicken transformations happen, and restore the real
        // permissions once the boosted scouts eat and drop below the threshold.
        SetAllPermissions(false);
        Targets.Clear();
        _active = false;
        _suppressed = true;
        _nextApply = Time.unscaledTime + ReapplyInterval;
    }

    public static void Tick()
    {
        if (!PhotonNetwork.InRoom || LoadingScreenHandler.loading)
        {
            return;
        }

        if (Time.unscaledTime < _nextApply)
        {
            return;
        }

        if (_active)
        {
            _nextApply = Time.unscaledTime + ReapplyInterval;
            Apply();
            return;
        }

        if (!_suppressed)
        {
            return;
        }

        _nextApply = Time.unscaledTime + ReapplyInterval;

        foreach (Snapshot snapshot in Snapshots.Values)
        {
            Character? player = FindCharacter(snapshot.ViewID);
            if (player?.refs?.afflictions == null)
            {
                continue;
            }

            if (player.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Hunger) >=
                HungerThreshold)
            {
                return;
            }
        }

        RestorePermissions(Snapshots.Values);
        Snapshots.Clear();
        _suppressed = false;
    }

    /// <summary>Scene changes rebuild the roster, so drop our bookkeeping and restore flags.</summary>
    public static void Reset()
    {
        if (Snapshots.Count > 0)
        {
            RestorePermissions(Snapshots.Values);
        }

        Snapshots.Clear();
        Targets.Clear();
        _active = false;
        _suppressed = false;
        _nextApply = 0f;
    }

    private static void Apply()
    {
        foreach (Character player in PlayerRegistry.Players())
        {
            if (player.photonView == null || player.refs?.afflictions == null)
            {
                continue;
            }

            EnsureSnapshot(player);

            bool isTarget = Targets.Contains(player.photonView.ViewID);
            SetPermission(player, isTarget);

            float hunger = player.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Hunger);
            if (hunger < HungerThreshold)
            {
                StatusPranks.Apply(player, CharacterAfflictions.STATUSTYPE.Hunger, HungerTarget - hunger);
            }
        }
    }

    private static void EnsureSnapshot(Character player)
    {
        if (player?.photonView == null)
        {
            return;
        }

        int viewID = player.photonView.ViewID;
        if (Snapshots.ContainsKey(viewID))
        {
            return;
        }

        Snapshots[viewID] = new Snapshot
        {
            ViewID = viewID,
            Permitted = player.data != null && player.data.cannibalismPermitted,
            Hunger = player.refs?.afflictions?.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Hunger) ?? 0f,
        };
    }

    private static void SetPermission(Character player, bool value)
    {
        player.photonView?.RPC("RPCA_SyncCanBeCannibalized", RpcTarget.All, value);
    }

    private static void SetAllPermissions(bool value)
    {
        foreach (Character player in PlayerRegistry.Players())
        {
            SetPermission(player, value);
        }
    }

    private static void RestoreHunger()
    {
        foreach (Snapshot snapshot in Snapshots.Values)
        {
            Character? player = FindCharacter(snapshot.ViewID);
            if (player?.photonView == null || player.refs?.afflictions == null)
            {
                continue;
            }

            float current = player.refs.afflictions.GetCurrentStatus(
                CharacterAfflictions.STATUSTYPE.Hunger);
            float delta = snapshot.Hunger - current;
            if (Mathf.Abs(delta) < 0.01f)
            {
                continue;
            }

            var data = new float[CharacterAfflictions.NumStatusTypes];
            data[(int)CharacterAfflictions.STATUSTYPE.Hunger] = delta;
            player.photonView.RPC("RPC_ApplyStatusesFromFloatArray", RpcTarget.All, data);
        }
    }

    private static void RestorePermissions(IEnumerable<Snapshot> snapshots)
    {
        foreach (Snapshot snapshot in snapshots)
        {
            Character? player = FindCharacter(snapshot.ViewID);
            if (player?.photonView != null)
            {
                SetPermission(player, snapshot.Permitted);
            }
        }
    }

    private static IEnumerator RestorePermissionsLater(List<Snapshot> snapshots, float delay)
    {
        yield return new WaitForSeconds(delay);
        RestorePermissions(snapshots);
    }

    private static Character? FindCharacter(int viewID)
    {
        foreach (Character character in Character.AllCharacters)
        {
            if (character != null && character.photonView != null &&
                character.photonView.ViewID == viewID)
            {
                return character;
            }
        }

        return null;
    }
}
