using System;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

namespace IsntItReallyFunHuh.Pranks;

internal static class StatusPranks
{
    private static readonly CharacterAfflictions.STATUSTYPE[] ChaosPool =
    {
        CharacterAfflictions.STATUSTYPE.Poison,
        CharacterAfflictions.STATUSTYPE.Cold,
        CharacterAfflictions.STATUSTYPE.Hot,
        CharacterAfflictions.STATUSTYPE.Drowsy,
        CharacterAfflictions.STATUSTYPE.Injury,
        CharacterAfflictions.STATUSTYPE.Hunger,
        CharacterAfflictions.STATUSTYPE.Spores,
    };

    /// <summary>
    /// Applies a status on every client. PEAK only lets the owning client change its own statuses,
    /// but its sticky-body RPC calls AddStatus(fromRPC: true) on the receiver, so we borrow it and
    /// immediately release the joint afterwards.
    /// </summary>
    public static void Apply(Character target, CharacterAfflictions.STATUSTYPE type, float amount)
    {
        if (amount <= 0f)
        {
            return;
        }

        // The local client is the owner of its own statuses, so no RPC trick is needed.
        if (target.IsLocal)
        {
            target.refs.afflictions.AddStatus(type, amount);
            return;
        }

        // The host can use PEAK's own status RPC, which touches nothing but the status bar.
        if (PhotonNetwork.IsMasterClient)
        {
            ApplyFromMaster(target, type, amount);
            return;
        }

        Pin(target, type, amount);
        Rpc.Send(target, "RPCA_Unstick");
    }

    private static void ApplyFromMaster(Character target, CharacterAfflictions.STATUSTYPE type, float amount)
    {
        var data = new float[CharacterAfflictions.NumStatusTypes];
        data[(int)type] = amount;
        target.photonView.RPC("RPC_ApplyStatusesFromFloatArray", RpcTarget.All, data);
    }

    /// <summary>Sticks a body part exactly where it already is, so nothing visibly moves.</summary>
    private static void Pin(Character target, CharacterAfflictions.STATUSTYPE type, float amount)
    {
        Bodypart torso = target.GetBodypart(BodypartType.Torso);
        Vector3 point = torso != null && torso.Rig != null ? torso.Rig.transform.position : target.Center;
        Rpc.Send(target, "RPCA_Stick", BodypartType.Torso, point, point, type, amount);
    }

    public static void Chaos(Character target, float amount)
    {
        int hits = UnityEngine.Random.Range(2, 5);
        var used = new List<CharacterAfflictions.STATUSTYPE>();

        for (int i = 0; i < hits; i++)
        {
            CharacterAfflictions.STATUSTYPE type = ChaosPool[UnityEngine.Random.Range(0, ChaosPool.Length)];
            if (used.Contains(type))
            {
                continue;
            }

            used.Add(type);
            Apply(target, type, Mathf.Clamp(amount * UnityEngine.Random.Range(0.5f, 1f), 0.05f, 1f));
        }
    }

    /// <summary>How much of the current status bar the Mercy button removes: 1 = all of it.</summary>
    public static float RestoreFraction { get; set; } = 1f;

    /// <summary>Wakes the scout up and, when hosting, clears part of their status bar.</summary>
    public static void Mercy(Character target, float amount)
    {
        Rpc.Send(target, "RPCA_UnPassOut");

        if (!PhotonNetwork.IsMasterClient)
        {
            return;
        }

        float share = Mathf.Clamp01(RestoreFraction);
        if (share <= 0f)
        {
            return;
        }

        CharacterAfflictions afflictions = target.refs.afflictions;
        var data = new float[CharacterAfflictions.NumStatusTypes];
        for (int i = 0; i < data.Length; i++)
        {
            var type = (CharacterAfflictions.STATUSTYPE)i;

            // SubtractStatus(Petrify) in PEAK reads Character.localCharacter, so clearing it remotely
            // would corrupt the host's own petrification. Skip it.
            data[i] = type == CharacterAfflictions.STATUSTYPE.Petrify
                ? 0f
                : -afflictions.GetCurrentStatus(type) * share;
        }

        try
        {
            target.photonView.RPC("RPC_ApplyStatusesFromFloatArray", RpcTarget.All, data);
        }
        catch (Exception exception)
        {
            Plugin.Log.LogWarning($"Could not clear statuses: {exception.Message}");
        }
    }

    /// <summary>Sticks a scout in place (their torso gets pinned to the world) until they are unstuck.</summary>
    public static void Glue(Character target)
    {
        Pin(target, CharacterAfflictions.STATUSTYPE.Web, 0f);
    }

    public static void Unstick(Character target)
    {
        Rpc.Send(target, "RPCA_Unstick");
    }
}
