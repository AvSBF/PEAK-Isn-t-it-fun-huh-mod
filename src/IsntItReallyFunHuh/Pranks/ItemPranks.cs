using System;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using Random = UnityEngine.Random;

namespace IsntItReallyFunHuh.Pranks;

internal static class ItemPranks
{
    private static readonly string[] FoodKeywords =
    {
        "Banana", "Marshmallow", "Apple", "Coconut", "Mushroom", "Gorp", "Honey",
        "Berry", "Fish", "Cooked", "Egg", "Cactus", "Food", "Soup", "Tea",
        "EnergyDrink", "Chocolate", "Granola", "TrailMix",
    };

    private static readonly string[] BalloonKeywords = { "Balloon" };

    private static readonly string[] ExplosiveKeywords =
    {
        "Bomb", "Dynamite", "TNT", "Grenade", "Cannonball", "Explosive", "Barrel",
    };

    private static readonly string[] JetpackKeywords = { "Jetpack" };

    private static List<string>? _itemNames;

    public static void RandomGift(Character target)
    {
        Spawn(target, null);
    }

    public static void Food(Character target)
    {
        Spawn(target, FoodKeywords);
    }

    public static void Balloon(Character target)
    {
        Spawn(target, BalloonKeywords);
    }

    public static void Explosive(Character target)
    {
        Spawn(target, ExplosiveKeywords);
    }

    public static void Jetpack(Character target)
    {
        Spawn(target, JetpackKeywords);
    }

    /// <summary>Hands a specific item prefab (for example "Jetpack") to the target.</summary>
    public static bool Give(Character target, string prefabName)
    {
        if (string.IsNullOrWhiteSpace(prefabName) || target == null || target.photonView == null)
        {
            return false;
        }

        if (!PhotonNetwork.InRoom)
        {
            Plugin.Log.LogInfo("Cannot spawn an item outside of a Photon room.");
            return false;
        }

        try
        {
            target.photonView.RPC("RPC_SpawnItemInHandMaster", RpcTarget.MasterClient, prefabName);
            return true;
        }
        catch (Exception exception)
        {
            Plugin.Log.LogWarning($"Item spawn request failed for '{prefabName}': {exception.Message}");
            return false;
        }
    }

    /// <summary>
    /// Deletes the held item plus every hotbar, pocket and backpack slot. The host owns the
    /// authoritative inventory, so the slot removals are routed through it.
    /// </summary>
    public static bool ClearInventory(Character target)
    {
        if (target == null || target.photonView == null)
        {
            return false;
        }

        if (!PhotonNetwork.InRoom)
        {
            Plugin.Log.LogInfo("Cannot clear an inventory outside of a Photon room.");
            return false;
        }

        Rpc.Send(target, "DestroyHeldItemRpc");

        Player? player = target.player;
        PhotonView? inventoryView = player != null ? player.photonView : target.photonView;
        if (inventoryView == null)
        {
            return false;
        }

        foreach (byte slot in new byte[] { 0, 1, 2, 3, 250 })
        {
            try
            {
                inventoryView.RPC("RPCRemoveItemFromSlot", RpcTarget.MasterClient, slot);
            }
            catch (Exception exception)
            {
                Plugin.Log.LogWarning($"Could not clear inventory slot {slot}: {exception.Message}");
            }
        }

        return true;
    }

    /// <summary>Every spawnable item prefab name known to the local database.</summary>
    public static IReadOnlyList<string> ItemNames()
    {
        if (_itemNames != null)
        {
            return _itemNames;
        }

        var names = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        ItemDatabase? database;

        try
        {
            database = ItemDatabase.Instance;
        }
        catch (Exception exception)
        {
            Plugin.Log.LogWarning($"Item database is not available yet: {exception.Message}");
            return names;
        }

        if (database?.itemLookup != null)
        {
            foreach (KeyValuePair<ushort, Item> pair in database.itemLookup)
            {
                AddName(pair.Value);
            }
        }

        if (names.Count == 0 && database?.Objects != null)
        {
            foreach (Item item in database.Objects)
            {
                AddName(item);
            }
        }

        names.Sort(StringComparer.OrdinalIgnoreCase);
        if (names.Count == 0)
        {
            // The asset database may still be loading; do not cache an empty result.
            return names;
        }

        _itemNames = names;
        return _itemNames;

        void AddName(Item? item)
        {
            if (item == null)
            {
                return;
            }

            GameObject? prefab;
            try
            {
                prefab = item.gameObject;
            }
            catch
            {
                return;
            }

            string name = prefab != null ? prefab.name : string.Empty;
            if (!string.IsNullOrWhiteSpace(name) && seen.Add(name))
            {
                names.Add(name);
            }
        }
    }

    /// <summary>
    /// PEAK only lets the host create networked items, so we ask the host to run its own
    /// SpawnItemInHand routine on the target. That works from any client and the item is
    /// owned and pickable exactly like normal loot.
    /// </summary>
    private static void Spawn(Character target, string[]? keywords)
    {
        Item? prefab = PickPrefab(keywords);
        if (prefab == null)
        {
            Plugin.Log.LogInfo(
                keywords == null ? "No item prefabs found in the database." : "No item matched the requested category.");
            return;
        }

        if (!PhotonNetwork.InRoom || target.photonView == null)
        {
            Plugin.Log.LogInfo("Cannot spawn an item outside of a Photon room.");
            return;
        }

        string prefabName = prefab.gameObject.name;
        try
        {
            target.photonView.RPC("RPC_SpawnItemInHandMaster", RpcTarget.MasterClient, prefabName);
        }
        catch (Exception exception)
        {
            Plugin.Log.LogWarning($"Item spawn request failed for '{prefabName}': {exception.Message}");
        }
    }

    private static Item? PickPrefab(string[]? keywords)
    {
        ItemDatabase? database = ItemDatabase.Instance;
        if (database == null || database.itemLookup == null)
        {
            return null;
        }

        var pool = new List<Item>();
        var fallback = new List<Item>();

        foreach (KeyValuePair<ushort, Item> pair in database.itemLookup)
        {
            Item item = pair.Value;
            if (item == null || item.gameObject == null)
            {
                continue;
            }

            fallback.Add(item);

            if (keywords == null || keywords.Length == 0)
            {
                continue;
            }

            string name = item.gameObject.name;
            foreach (string keyword in keywords)
            {
                if (name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    pool.Add(item);
                    break;
                }
            }
        }

        if (keywords != null && keywords.Length > 0)
        {
            return pool.Count == 0 ? null : pool[Random.Range(0, pool.Count)];
        }

        return fallback.Count == 0 ? null : fallback[Random.Range(0, fallback.Count)];
    }
}
