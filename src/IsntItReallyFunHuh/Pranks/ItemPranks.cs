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
