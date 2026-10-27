using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using Random = UnityEngine.Random;

namespace IsntItReallyFunHuh.Pranks;

internal enum SpawnSide
{
    Front,
    Behind,
    Left,
    Right,
}

/// <summary>
/// Client-owned NPC spawns. PUN lets any client instantiate a registered prefab and then
/// owns the result; PEAK runs Scoutmaster and zombie AI only on the owner, so one modded
/// client can drive scares that every vanilla client sees and reacts to.
/// </summary>
internal static class SpawnPranks
{
    private const string ScoutmasterPrefab = "Character_Scoutmaster";
    private const string ZombiePrefab = "MushroomZombie";

    private static readonly List<PhotonView> Spawned = new();

    public static int Count
    {
        get
        {
            Spawned.RemoveAll(view => view == null);
            return Spawned.Count;
        }
    }

    public static int Scoutmaster(IReadOnlyList<Character> targets, SpawnSide side, float distance,
        bool live)
    {
        int spawned = 0;

        foreach (Character target in targets)
        {
            if (target?.photonView == null)
            {
                continue;
            }

            Vector3 direction = SideDirection(target, side);
            Vector3 point = GroundPoint(target.Center + direction * distance);
            PhotonView? view = Spawn(ScoutmasterPrefab, point, Facing(point, target));
            if (view == null)
            {
                continue;
            }

            if (live)
            {
                Plugin.Instance.StartCoroutine(ScoutmasterChase(view, target, 0.25f));
            }
            else
            {
                Plugin.Instance.StartCoroutine(ScoutmasterFreeze(view, 0.25f));
            }

            spawned++;
        }

        return spawned;
    }

    public static int Zombies(IReadOnlyList<Character> targets, int count, float radius, bool live)
    {
        int spawned = 0;

        foreach (Character target in targets)
        {
            if (target?.photonView == null)
            {
                continue;
            }

            for (int i = 0; i < Mathf.Max(1, count); i++)
            {
                Vector3 point = GroundPoint(RandomAround(target, radius));
                PhotonView? view = Spawn(ZombiePrefab, point, Facing(point, target));
                if (view == null)
                {
                    continue;
                }

                if (live)
                {
                    Plugin.Instance.StartCoroutine(ZombieChase(view, target, 0.35f));
                }
                else
                {
                    Plugin.Instance.StartCoroutine(ZombieFreeze(view, 0.35f));
                }

                spawned++;
            }
        }

        return spawned;
    }

    /// <summary>
    /// Skeletons are local-only objects with no PhotonView. A client-owned zombie can be
    /// asked to broadcast its own death RPC, which makes every client spawn its own copy
    /// of the same skeleton at the zombie's position. The zombie is hidden and removed.
    /// </summary>
    public static int Skeletons(IReadOnlyList<Character> targets, int count, float radius)
    {
        int spawned = 0;

        foreach (Character target in targets)
        {
            if (target?.photonView == null)
            {
                continue;
            }

            for (int i = 0; i < Mathf.Max(1, count); i++)
            {
                Vector3 point = GroundPoint(RandomAround(target, radius));
                PhotonView? view = Spawn(ZombiePrefab, point, Facing(point, target));
                if (view == null)
                {
                    continue;
                }

                view.GetComponent<MushroomZombie>()?.HideAllRenderers();
                Plugin.Instance.StartCoroutine(SkeletonFromZombie(view, 0.2f));
                spawned++;
            }
        }

        return spawned;
    }

    public static int ClearAll()
    {
        int removed = 0;

        foreach (PhotonView view in Spawned)
        {
            if (view == null || !view.IsMine)
            {
                continue;
            }

            PhotonNetwork.Destroy(view.gameObject);
            removed++;
        }

        Spawned.Clear();
        return removed;
    }

    /// <summary>Called on scene changes: the old objects are already gone.</summary>
    public static void ForgetAll()
    {
        Spawned.Clear();
    }

    private static PhotonView? Spawn(string prefabName, Vector3 position, Quaternion rotation)
    {
        if (!PhotonNetwork.InRoom)
        {
            Plugin.Log.LogInfo($"Cannot spawn '{prefabName}' outside of a Photon room.");
            return null;
        }

        try
        {
            GameObject? instance = PhotonNetwork.Instantiate(prefabName, position, rotation, 0);
            PhotonView? view = instance != null ? instance.GetComponent<PhotonView>() : null;
            if (view != null)
            {
                Spawned.Add(view);
            }
            else
            {
                Plugin.Log.LogWarning($"Spawned '{prefabName}' without a PhotonView.");
            }

            return view;
        }
        catch (Exception exception)
        {
            Plugin.Log.LogWarning($"Could not spawn '{prefabName}' at {position}: {exception}");
            return null;
        }
    }

    private static IEnumerator ScoutmasterChase(PhotonView view, Character target, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (view == null || target?.photonView == null)
        {
            yield break;
        }

        view.RPC("RPCA_SetCurrentTarget", RpcTarget.All, target.photonView.ViewID, 3600f);
    }

    private static IEnumerator ScoutmasterFreeze(PhotonView view, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (view == null)
        {
            yield break;
        }

        Scoutmaster? scoutmaster = view.GetComponent<Scoutmaster>();
        if (scoutmaster == null)
        {
            yield break;
        }

        scoutmaster.enabled = false;
        view.GetComponent<Character>()?.input?.ResetInput();
    }

    private static IEnumerator ZombieChase(PhotonView view, Character target, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (view == null || target?.photonView == null)
        {
            yield break;
        }

        MushroomZombie? zombie = view.GetComponent<MushroomZombie>();
        if (zombie == null)
        {
            yield break;
        }

        Wake(zombie);
        view.RPC("RPCA_SetCurrentTarget", RpcTarget.All, target.photonView.ViewID, 3600f);
        zombie.currentState = MushroomZombie.State.Chasing;
        view.RPC("RPC_SyncState", RpcTarget.All, (int)MushroomZombie.State.Chasing, false, 0f, false);
    }

    private static IEnumerator ZombieFreeze(PhotonView view, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (view == null)
        {
            yield break;
        }

        MushroomZombie? zombie = view.GetComponent<MushroomZombie>();
        if (zombie == null)
        {
            yield break;
        }

        Wake(zombie);
        zombie.currentState = MushroomZombie.State.Idle;
        view.RPC("RPC_SyncState", RpcTarget.All, (int)MushroomZombie.State.Idle, false, 0f, false);
        zombie.enabled = false;
        zombie.character.input?.ResetInput();
    }

    private static IEnumerator SkeletonFromZombie(PhotonView view, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (view != null)
        {
            view.RPC("RPC_SpawnSkelly", RpcTarget.All);
        }

        yield return new WaitForSeconds(0.2f);
        if (view != null && view.IsMine)
        {
            PhotonNetwork.Destroy(view.gameObject);
        }
    }

    /// <summary>Pulls a sleeping zombie out of its ragdoll without waiting five seconds.</summary>
    private static void Wake(MushroomZombie zombie)
    {
        zombie.WakeUpFromSleep();

        Character character = zombie.character;
        character.data.passedOut = false;
        character.data.fullyPassedOut = false;
        character.data.fallSeconds = 0f;
        character.data.currentRagdollControll = 1f;
    }

    private static Vector3 SideDirection(Character target, SpawnSide side)
    {
        Vector3 forward = Vector3.ProjectOnPlane(target.transform.forward, Vector3.up);
        if (forward.sqrMagnitude < 0.01f)
        {
            forward = Vector3.forward;
        }

        forward.Normalize();
        Vector3 right = Vector3.Cross(Vector3.up, forward);

        return side switch
        {
            SpawnSide.Behind => -forward,
            SpawnSide.Left => -right,
            SpawnSide.Right => right,
            _ => forward,
        };
    }

    private static Vector3 RandomAround(Character target, float radius)
    {
        Vector2 offset = Random.insideUnitCircle * Mathf.Max(0.5f, radius);
        return target.Center + new Vector3(offset.x, 0f, offset.y);
    }

    private static Vector3 GroundPoint(Vector3 near)
    {
        Vector3 origin = near + Vector3.up * 25f;
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 60f,
                HelperFunctions.terrainMapMask, QueryTriggerInteraction.Ignore))
        {
            return hit.point + Vector3.up * 0.15f;
        }

        return near;
    }

    private static Quaternion Facing(Vector3 from, Character target)
    {
        Vector3 direction = target.Center - from;
        direction.y = 0f;
        return direction.sqrMagnitude > 0.001f
            ? Quaternion.LookRotation(direction.normalized)
            : Quaternion.identity;
    }
}
