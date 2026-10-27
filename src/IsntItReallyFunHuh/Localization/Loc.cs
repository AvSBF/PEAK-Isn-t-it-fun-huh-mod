using System.Collections.Generic;

namespace IsntItReallyFunHuh.Localization
{
/// <summary>Tiny string table. Keys are stable identifiers, never user text.</summary>
internal static class Loc
{
    private static readonly Dictionary<string, string> English = new()
    {
        // Window chrome
        ["window.title"] = "Isn't it really fun, huh?",
        ["window.subtitle"] = "A completely fair and balanced team experience",
        ["window.targets"] = "Targets",
        ["window.target.all_but_me"] = "All but me",
        ["window.target.everyone"] = "Everyone",
        ["window.target.pick"] = "Pick",
        ["window.target.aim"] = "In front",
        ["window.target.none"] = "No targets selected",
        ["window.target.aim_none"] = "Look at a scout first",
        ["window.target.count"] = "{0} selected",
        ["window.amount"] = "Amount",
        ["window.close_hint"] = "{0} closes the menu",
        ["window.log"] = "Recent mischief",
        ["window.empty"] = "No scouts in the lobby yet.",
        ["window.you"] = " (you)",
        ["window.dead"] = " (down)",

        // Tabs
        ["tab.status"] = "Statuses",
        ["tab.prank"] = "Pranks",
        ["tab.item"] = "Items",
        ["tab.spawn"] = "Spawns",
        ["tab.director"] = "Director",

        // Status pranks
        ["prank.poison"] = "Poison",
        ["prank.poison.hint"] = "A classic. Slowly drains the fun meter.",
        ["prank.cold"] = "Freeze",
        ["prank.cold.hint"] = "Winter is coming, and it is personal.",
        ["prank.hot"] = "Heat",
        ["prank.hot.hint"] = "A little too cozy.",
        ["prank.drowsy"] = "Drowsy",
        ["prank.drowsy.hint"] = "Nap time, whether they like it or not.",
        ["prank.injury"] = "Injury",
        ["prank.injury.hint"] = "Ouch. Purely educational.",
        ["prank.hunger"] = "Hunger",
        ["prank.hunger.hint"] = "The mountain is a strict dietitian.",
        ["prank.spores"] = "Spores",
        ["prank.spores.hint"] = "Breathe in the local culture.",
        ["prank.curse"] = "Curse",
        ["prank.curse.hint"] = "The nasty one. Heals slower, hurts more.",
        ["prank.chaos"] = "Random chaos",
        ["prank.chaos.hint"] = "Everything at once. The house always wins.",
        ["prank.mercy"] = "Mercy",
        ["prank.mercy.hint"] = "Wakes them up. Hosts also clear the share set below.",
        ["status.amount"] = "Status strength: {0}%",
        ["status.restore"] = "Mercy restores: {0}%",
        ["status.hint"] = "Strength is how much every status button adds. Mercy removes that share of whatever is on the scout right now.",

        // Body pranks
        ["prank.ragdoll"] = "Have a rest",
        ["prank.ragdoll.hint"] = "Sends them to sleep. Someone will have to carry them.",
        ["prank.warp_to_me"] = "Come here",
        ["prank.warp_to_me.hint"] = "Teleports the scout right next to you.",
        ["prank.warp_random"] = "Surprise relocation",
        ["prank.warp_random.hint"] = "Teleports the scout next to another scout.",
        ["prank.drop"] = "Drop it",
        ["prank.drop.hint"] = "Forces the held item out of their hands.",
        ["prank.wake"] = "Wake up",
        ["prank.wake.hint"] = "Get them back on their feet. Charity is rare here.",
        ["prank.trip"] = "Trip",
        ["prank.trip.hint"] = "A sudden meeting with the ground.",
        ["prank.launch"] = "To the sky",
        ["prank.launch.hint"] = "A firm, upward suggestion.",
        ["prank.warp_sky"] = "Sky teleport (real)",
        ["prank.warp_sky.hint"] = "Sends them very high and lets gravity decide what happens next.",
        ["prank.warp_sky_fake"] = "Sky teleport (fake)",
        ["prank.warp_sky_fake.hint"] = "Shoots them into the sky for a moment, then puts them back exactly where they were.",
        ["prank.glue"] = "Glue",
        ["prank.glue.hint"] = "Pins their torso in place for a few seconds. Long enough.",
        ["prank.unstick"] = "Unstick",
        ["prank.unstick.hint"] = "Releases a glued scout.",
        ["prank.scoutmaster"] = "Scoutmaster, to them",
        ["prank.scoutmaster.hint"] = "Convinces the Scoutmaster that this scout is the main character.",
        ["prank.scoutmaster_off"] = "Scoutmaster, stand down",
        ["prank.scoutmaster_off.hint"] = "Clears the Scoutmaster's current target.",
        ["prank.kill"] = "Kill",
        ["prank.kill.hint"] = "Instant skeleton. Very permanent. Requires confirmation.",
        ["prank.petrify"] = "Petrify",
        ["prank.petrify.hint"] = "Turns the scout to stone on the spot.",
        ["prank.zombify"] = "Zombify",
        ["prank.zombify.hint"] = "Starts the mushroom zombie transformation (host only).",

        // Chicken illusion
        ["prank.chicken"] = "Chicken illusion",
        ["prank.chicken.hint"] = "Makes the chosen scouts look like chickens to everyone nearby. Uses the game's own cannibalism hallucination, so each observer needs the Cannibalism setting enabled (on by default).",
        ["prank.chicken_off"] = "End chicken illusion",
        ["prank.chicken_off.hint"] = "Stops the illusion and restores everyone's cannibalism setting.",
        ["chicken.active"] = "Chicken illusion active on {0} scout(s).",
        ["chicken.guest_cancel"] = "Cancelled as a guest: hunger stays high, so the illusion is suppressed until observers eat or the scene changes.",

        // Item pranks
        ["prank.gift"] = "Random gift",
        ["prank.gift.hint"] = "Asks the host to put a random item into their inventory.",
        ["prank.gift_balloon"] = "Balloon",
        ["prank.gift_balloon.hint"] = "Up, up and away.",
        ["prank.gift_food"] = "Snack",
        ["prank.gift_food.hint"] = "A perfectly normal, possibly cursed meal.",
        ["prank.gift_jetpack"] = "Jetpack",
        ["prank.gift_jetpack.hint"] = "Upgrade their commute. No instructions included.",
        ["prank.gift_bomb"] = "Explosive gift",
        ["prank.gift_bomb.hint"] = "Drops something that goes boom at their feet.",
        ["prank.clear_inventory"] = "Empty inventory",
        ["prank.clear_inventory.hint"] = "Deletes every item, the held item and the whole backpack. The host performs the cleanup.",

        // Spawn tab
        ["spawn.title"] = "Scare factory",
        ["spawn.subtitle"] = "Everything here is spawned for the current targets. Fake versions stand still; live versions chase.",
        ["spawn.scoutmaster"] = "Scoutmaster",
        ["spawn.side"] = "Spawn side",
        ["spawn.side.front"] = "Front",
        ["spawn.side.behind"] = "Behind",
        ["spawn.side.left"] = "Left",
        ["spawn.side.right"] = "Right",
        ["spawn.distance"] = "Distance: {0:0} m",
        ["spawn.mode"] = "Behaviour",
        ["spawn.mode.stand"] = "Stand still",
        ["spawn.mode.chase"] = "Chase",
        ["spawn.scoutmaster.button"] = "Spawn Scoutmaster",
        ["spawn.zombies"] = "Mushroom zombies",
        ["spawn.count"] = "Count: {0}",
        ["spawn.radius"] = "Radius: {0:0} m",
        ["spawn.zombies.button"] = "Spawn zombies",
        ["spawn.skeletons"] = "Skeletons",
        ["spawn.skeletons.button"] = "Spawn skeletons",
        ["spawn.cleanup"] = "Cleanup",
        ["spawn.cleanup.hint"] = "Removes every NPC spawned by this mod. Vanilla monsters are left alone.",
        ["spawn.cleanup.button"] = "Remove all spawned NPCs",
        ["spawn.spawned"] = "Spawned by this mod: {0}",
        ["spawn.none"] = "Nothing has been spawned yet.",
        ["spawn.done"] = "Spawned {0}.",
        ["spawn.cleared"] = "Removed {0} spawned NPCs.",
        ["spawn.failed"] = "Nothing was spawned. Check the BepInEx log.",
        ["spawn.no_target"] = "No valid targets.",

        // Item picker
        ["items.title"] = "Give a specific item",
        ["items.filter"] = "Search items...",
        ["items.clear_filter"] = "Clear",
        ["items.not_ready"] = "The item database is not ready yet. Join a run first.",
        ["items.none"] = "No items match that search.",
        ["items.selected"] = "Selected: {0}",
        ["items.give"] = "Give to targets",
        ["items.given"] = "Gave {0} to {1} scout(s).",

        // Director
        ["director.enabled"] = "Fun Director is watching",
        ["director.disabled"] = "Fun Director is asleep",
        ["director.interval"] = "Average interval: {0:0} s",
        ["director.targets_me"] = "Include me",
        ["director.nasty"] = "Allow nasty pranks",
        ["director.hint"] = "While enabled, a random prank hits a random scout every {0:0} seconds on average.",
        ["director.next"] = "Next prank in {0:0} s",
        ["director.now"] = "Prank someone right now",

        // Captions
        ["caption.0"] = "Isn't it really fun, huh?",
        ["caption.1"] = "See? Everyone is having fun.",
        ["caption.2"] = "Team building exercise.",
        ["caption.3"] = "The mountain provides.",
        ["caption.4"] = "Don't worry, it builds character.",
        ["caption.5"] = "This is what friendship looks like.",
        ["caption.6"] = "Fun is mandatory.",
        ["caption.7"] = "You signed up for this.",
        ["caption.8"] = "Look at them go.",
        ["caption.9"] = "Nobody is laughing. That means it's working.",
        ["caption.10"] = "A small price for a great story.",
        ["caption.11"] = "Objectively hilarious.",

        // Misc
        ["log.applied"] = "{0} × {1}",
        ["window.on"] = "Enabled",
        ["window.off"] = "Disabled",
        ["window.confirm"] = "Confirm?",
        ["window.host_only"] = "Only the lobby host can use this one.",
        ["window.failed"] = "Nothing happened. Check the BepInEx log.",
        ["window.hint_nasty"] = "Red pranks ask for a second click. That is the only safety net.",
        ["window.random"] = "Random prank",
        ["window.unstick_all"] = "Unstick everyone",
        ["window.unstuck"] = "Released {0} scouts.",
        ["window.amount_hint"] = "Hover a prank to see what it does.",
        ["window.global_hint"] = "This action is applied once and ignores the target selection.",
    };

    public static string Get(string key)
    {
        return English.TryGetValue(key, out string? value) ? value : key;
    }

    public static string Format(string key, params object[] args)
    {
        return string.Format(Get(key), args);
    }
}

}
