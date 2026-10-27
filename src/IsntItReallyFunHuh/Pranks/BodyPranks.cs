using System.Collections.Generic;
using UnityEngine;

namespace IsntItReallyFunHuh.Pranks;

internal static class BodyPranks
{
    public static void Rest(Character target)
    {
        Rpc.Send(target, "RPCA_PassOut");
    }

    public static void Wake(Character target)
    {
        Rpc.Send(target, "RPCA_UnPassOut");
    }

    public static void Trip(Character target, float amount)
    {
        Rpc.Send(target, "RPCA_Fall", PrankMath.Scale(amount, 1.5f, 5f), 0.35f);
    }

    public static void Launch(Character target, float amount)
    {
        float up = PrankMath.Scale(amount, 120f, 420f);
        Rpc.Send(target, "RPCA_AddForceToBodyPart", BodypartType.Torso,
            new Vector3(0f, up, 0f), new Vector3(0f, up * 0.6f, 0f));
    }

    public static void WarpToMe(Character target)
    {
        Character? local = Character.localCharacter;
        if (local == null || local == target)
        {
            return;
        }

        Vector3 point = local.Center + local.transform.forward * 1.4f + Vector3.up * 0.2f;
        Rpc.Send(target, "WarpPlayerRPC", point, true);
    }

    public static void WarpToRandom(Character target)
    {
        List<Character> players = Core.PlayerRegistry.Players();
        players.Remove(target);
        if (players.Count == 0)
        {
            return;
        }

        Character other = players[Random.Range(0, players.Count)];
        Vector3 point = other.Center + other.transform.forward * 1.2f + Vector3.up * 0.2f;
        Rpc.Send(target, "WarpPlayerRPC", point, true);
    }

    /// <summary>Very high teleport with no way back. Gravity does the rest.</summary>
    public static void WarpSkyReal(Character target, float amount)
    {
        Vector3 point = target.Center + Vector3.up * PrankMath.Scale(amount, 250f, 700f);
        Rpc.Send(target, "WarpPlayerRPC", point, true);
    }

    /// <summary>Shoots the scout up, then quietly puts them back where they stood.</summary>
    public static void WarpSkyFake(Character target, float amount)
    {
        Vector3 origin = target.Center;
        Vector3 point = origin + Vector3.up * PrankMath.Scale(amount, 200f, 550f);
        Rpc.Send(target, "WarpPlayerRPC", point, true);
        Plugin.Instance.StartCoroutine(ReturnTo(target, origin, 1.4f));
    }

    private static System.Collections.IEnumerator ReturnTo(Character target, Vector3 origin, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (target != null)
        {
            Rpc.Send(target, "WarpPlayerRPC", origin, true);
        }
    }

    public static void DropHeld(Character target)
    {
        Rpc.Send(target, "DestroyHeldItemRpc");
    }

    public static void Kill(Character target)
    {
        Rpc.Send(target, "RPCA_Die");
    }

    public static void Petrify(Character target)
    {
        Rpc.Send(target, "RPC_PetrifyInstantly", false);
    }

    public static void Zombify(Character target)
    {
        Rpc.Send(target, "RPCA_Zombify");
    }
}
