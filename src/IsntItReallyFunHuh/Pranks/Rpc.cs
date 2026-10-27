using System;
using Photon.Pun;
using UnityEngine;

namespace IsntItReallyFunHuh.Pranks;

/// <summary>
/// Small helpers around PEAK's networked actions. All calls go through the target's PhotonView,
/// so every client (including the victim) applies the effect locally and the game keeps its own state.
/// </summary>
internal static class Rpc
{
    public static bool Send(Character target, string method, params object[] args)
    {
        if (target == null)
        {
            return false;
        }

        PhotonView view = target.photonView;
        if (view == null)
        {
            return false;
        }

        view.RPC(method, RpcTarget.All, args);
        return true;
    }
}

internal static class PrankMath
{
    public static float Scale(float amount, float min, float max)
    {
        return Mathf.Lerp(min, max, Mathf.Clamp01(amount));
    }

    public static Vector3 StandingPoint(Character character)
    {
        return character.Center + Vector3.up * 0.9f;
    }
}
