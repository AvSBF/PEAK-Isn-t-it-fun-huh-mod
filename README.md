# Isn't it really fun, huh?

A client-side prank console for **private PEAK lobbies**. Open one menu, pick who deserves it,
and remind your friends that teamwork is a social construct.

You install the mod. Nobody else has to. All effects travel through PEAK's own networked
actions, so vanilla players see and feel everything without installing anything.

> **Private lobbies only.** Use this with friends who know what they are getting into.
> It can pass people out, launch them off the mountain, or kill them outright.
> Never use it in public lobbies or on strangers.

## Requirements

- PEAK (Steam)
- [BepInExPack for PEAK](https://thunderstore.io/package/BepInEx/BepInExPack_PEAK/) 5.4.75301
- The mod works when installed **only by the prankster**. Other players can stay vanilla.

## Installation

**Thunderstore Mod Manager / r2modman**

1. Select the PEAK profile.
2. Install **Isn't it really fun, huh?**.
3. Launch the game through the mod manager.

**Manual**

1. Install BepInExPack for PEAK.
2. Drop `morluto.IsntItReallyFunHuh.dll` into `PEAK/BepInEx/plugins/`.
3. Start PEAK and join a private lobby.

## Usage

| Action | Default |
| --- | --- |
| Open / close the menu | `F8` |
| Close the menu | `Esc` |
| Change a player's selection | Click their colored chip |
| Fire a prank | Click its button |

The menu has three parts:

- **Targets** — `Everyone but me`, `Everyone`, or `Pick scouts`.
  In pick mode, click one or more player chips. The counter shows how many will be hit.
- **Amount** — scales status strength, fall duration, launch force and prank duration.
- **Tabs** — `Statuses`, `Pranks`, `Items`, and the `Fun Director`.

At the bottom there are two quick actions: `Random prank` (rolls a non-nasty prank from the
current tab for the current targets) and `Unstick everyone` (releases glued or webbed scouts).

Red buttons are the nasty ones. They ask for a second click; that is the entire safety net.

While the menu is open your scout stops moving and the cursor is freed, so you will not
walk off a cliff mid-prank. Your scout does **not** become invulnerable.

### Tabs

**Statuses** — poison, cold, heat, drowsiness, injury, hunger, spores, curse, chaos, mercy.

**Pranks** — pass out, wake up, trip, launch, teleport to you, teleport to a random scout,
teleport into the sky, glue in place, unstick, destroy the held item, send the Scoutmaster
after someone, call the Scoutmaster off, kill, petrify, zombify.

**Items** — put a random gift, food, a balloon, a jetpack, or something explosive into the
target's hands. If they have no free slot, the item lands at their feet instead.

**Fun Director** — turns the menu into an autopilot. Every 15–300 seconds it picks a random
scout and a random prank, with optional nasty pranks and an option to include yourself.
`Prank someone right now` fires immediately.

### Host-only actions

Some things are controlled by the lobby host in PEAK's networking:

- **Zombify** only works if you are the host.
- **Mercy** always wakes the target up, but only the host can also wipe their status bar.

Everything else is sent through RPCs that every client executes, so it works from any seat.

## Configuration

The config file is created at `PEAK/BepInEx/config/morluto.IsntItReallyFunHuh.cfg`.

| Setting | Default | What it does |
| --- | --- | --- |
| `Language` | `Auto` | Menu language: English or Russian. `Auto` follows the system language. |
| `ToggleKey` | `F8` | Key that opens and closes the menu. |
| `BlockGameplayInput` | `true` | Freeze movement, camera and interactions while the menu is open. |
| `UiScale` | `1.0` | Menu scale, 0.7–1.6. |
| `ShowCaptions` | `true` | Show sarcastic captions after each prank. |
| `Director / Enabled` | `false` | Enable the automatic Fun Director. |
| `Director / IntervalSeconds` | `75` | Average delay between automatic pranks. |
| `Director / IncludeMe` | `false` | Let the director pick you too. |
| `Director / AllowNastyPranks` | `false` | Include curse and kill-level pranks in the rotation. |

Changes are applied immediately; no restart is needed for most settings.

## Notes and limitations

- The mod is client-side, but it is **not** invisible: victims see the effects and the
  game's own kill feed/logs will show what happened.
- Items are requested from the lobby host using PEAK's own spawn routine, so they work from
  any seat and behave exactly like normal loot.
- Status effects are ignored in the Airport hub by the game itself. Start the run first.
- Passed-out and dead scouts cannot be pranked meaningfully. Revive them first, then
  reconsider your choices.
- Progress, achievements and runs are real. A prank can end someone's run.
- No telemetry, no external connections, no data collection. The mod only calls PEAK's
  existing gameplay RPCs.

## Localization

English and Russian are included. The menu follows your system language automatically;
you can force a language in the config file.

## Credits

- **morluto** — idea, code and questionable sense of humor.
- PEAK and its modding community for the BepInEx template and tooling.

Not affiliated with the PEAK developers. Use at your own risk, and be the kind of goblin
your friends can still laugh at afterwards.
