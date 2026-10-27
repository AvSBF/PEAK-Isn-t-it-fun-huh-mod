using System.Collections.Generic;
using IsntItReallyFunHuh.Pranks;

namespace IsntItReallyFunHuh.Core;

internal static class PrankCatalog
{
    public static List<Prank> All { get; } = new();

    static PrankCatalog()
    {
        BuildStatusTab();
        BuildPrankTab();
        BuildItemTab();
    }

    /// <summary>Logs a warning for every prank that is missing a localization entry.</summary>
    public static void Validate()
    {
        foreach (Prank prank in All)
        {
            if (prank.Label == "prank." + prank.Id)
            {
                Plugin.Log.LogWarning($"Missing localization: prank.{prank.Id}");
            }

            if (prank.Hint == "prank." + prank.Id + ".hint")
            {
                Plugin.Log.LogWarning($"Missing localization: prank.{prank.Id}.hint");
            }
        }
    }

    private static void Add(string id, PrankTab tab, System.Action<Character, float> execute,
        bool nasty = false, bool hostOnly = false, bool usesAmount = false, bool directorSafe = true,
        bool global = false)
    {
        var prank = new Prank(id, tab, execute)
        {
            Nasty = nasty,
            HostOnly = hostOnly,
            UsesAmount = usesAmount,
            DirectorSafe = directorSafe,
            Global = global,
        };

        All.Add(prank);
    }

    private static void BuildStatusTab()
    {
        Add("poison", PrankTab.Status, (c, a) => StatusPranks.Apply(c, CharacterAfflictions.STATUSTYPE.Poison, a), usesAmount: true);
        Add("cold", PrankTab.Status, (c, a) => StatusPranks.Apply(c, CharacterAfflictions.STATUSTYPE.Cold, a), usesAmount: true);
        Add("hot", PrankTab.Status, (c, a) => StatusPranks.Apply(c, CharacterAfflictions.STATUSTYPE.Hot, a), usesAmount: true);
        Add("drowsy", PrankTab.Status, (c, a) => StatusPranks.Apply(c, CharacterAfflictions.STATUSTYPE.Drowsy, a), usesAmount: true);
        Add("injury", PrankTab.Status, (c, a) => StatusPranks.Apply(c, CharacterAfflictions.STATUSTYPE.Injury, a), usesAmount: true);
        Add("hunger", PrankTab.Status, (c, a) => StatusPranks.Apply(c, CharacterAfflictions.STATUSTYPE.Hunger, a), usesAmount: true);
        Add("spores", PrankTab.Status, (c, a) => StatusPranks.Apply(c, CharacterAfflictions.STATUSTYPE.Spores, a), usesAmount: true);
        Add("curse", PrankTab.Status, (c, a) => StatusPranks.Apply(c, CharacterAfflictions.STATUSTYPE.Curse, a), nasty: true, usesAmount: true);
        Add("chaos", PrankTab.Status, StatusPranks.Chaos, usesAmount: true);
        Add("mercy", PrankTab.Status, StatusPranks.Mercy, usesAmount: true);
    }

    private static void BuildPrankTab()
    {
        Add("ragdoll", PrankTab.Prank, (c, _) => BodyPranks.Rest(c));
        Add("wake", PrankTab.Prank, (c, _) => BodyPranks.Wake(c));
        Add("trip", PrankTab.Prank, (c, a) => BodyPranks.Trip(c, a), usesAmount: true);
        Add("launch", PrankTab.Prank, (c, a) => BodyPranks.Launch(c, a), usesAmount: true);
        Add("warp_to_me", PrankTab.Prank, (c, _) => BodyPranks.WarpToMe(c));
        Add("warp_random", PrankTab.Prank, (c, _) => BodyPranks.WarpToRandom(c));
        Add("warp_sky", PrankTab.Prank, (c, a) => BodyPranks.WarpSkyReal(c, a), usesAmount: true, directorSafe: false);
        Add("warp_sky_fake", PrankTab.Prank, (c, a) => BodyPranks.WarpSkyFake(c, a), usesAmount: true, directorSafe: false);
        Add("chicken", PrankTab.Prank, (c, _) => ChickenPranks.Activate(c), directorSafe: false);
        Add("chicken_off", PrankTab.Prank, (_, _) => ChickenPranks.Cancel(), global: true, directorSafe: false);
        Add("glue", PrankTab.Prank, (c, _) => StatusPranks.Glue(c), directorSafe: false);
        Add("unstick", PrankTab.Prank, (c, _) => StatusPranks.Unstick(c), directorSafe: false);
        Add("drop", PrankTab.Prank, (c, _) => BodyPranks.DropHeld(c));
        Add("scoutmaster", PrankTab.Prank, ScoutmasterPranks.Hunt, usesAmount: true, directorSafe: false);
        Add("scoutmaster_off", PrankTab.Prank, (c, a) => ScoutmasterPranks.CallOff(c, a), directorSafe: false);
        Add("kill", PrankTab.Prank, (c, _) => BodyPranks.Kill(c), nasty: true);
        Add("petrify", PrankTab.Prank, (c, _) => BodyPranks.Petrify(c), nasty: true);
        Add("zombify", PrankTab.Prank, (c, _) => BodyPranks.Zombify(c), nasty: true, hostOnly: true);
    }

    private static void BuildItemTab()
    {
        Add("gift", PrankTab.Item, (c, _) => ItemPranks.RandomGift(c));
        Add("gift_food", PrankTab.Item, (c, _) => ItemPranks.Food(c));
        Add("gift_balloon", PrankTab.Item, (c, _) => ItemPranks.Balloon(c));
        Add("gift_jetpack", PrankTab.Item, (c, _) => ItemPranks.Jetpack(c), directorSafe: false);
        Add("gift_bomb", PrankTab.Item, (c, _) => ItemPranks.Explosive(c), nasty: true);
        Add("clear_inventory", PrankTab.Item, (c, _) => ItemPranks.ClearInventory(c), nasty: true,
            directorSafe: false);
    }
}
