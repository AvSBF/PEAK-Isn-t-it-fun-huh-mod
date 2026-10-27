# Changelog

## 1.2.0

Readability and control update.

- The F8 menu uses noticeably larger text and a bigger window (760×720).
- Fixed the menu losing its background and becoming unreadable after it was clicked or focused.
- The `Statuses` tab now has two sliders: `Status strength` for how much every status button
  adds, and `Mercy restores` for the share of the current status bar that Mercy clears
  (100% = full wipe, 0% = wake up only).
- Real and fake sky teleports now throw the scout 250–700 m up instead of a short hop.
  The fake version still returns them to where they stood.
- Author metadata is now **AvSGames**.

## 1.1.0

Feature update.

- New aimed target mode: `In front` picks the scout under your crosshair.
- Item tab now has a searchable picker so you can give a specific item instead of a category.
- New `Empty inventory` action: clears the held item, hotbar, pockets, backpack and temporary slot.
- Fake and real sky teleports are now separate. The fake one returns the scout to their exact
  original spot after a moment.
- New chicken illusion: chosen scouts appear as chickens to nearby observers through PEAK's own
  cannibalism hallucination, with a cancel button.
- New `Spawns` tab: spawn Scoutmasters (side + distance), mushroom zombies and skeletons around
  the current targets. Fake versions stand still, live versions chase, and a cleanup button
  removes everything the mod created.
- Statuses applied to yourself no longer use the sticky-joint workaround.
- The menu is English only; the Russian translation and the `Language` setting were removed.
- The Fun Director skips one-shot global actions.

## 1.0.0

First release.

- In-game console (F8) with dark/red IMGUI styling and English/Russian localization.
- Target modes: everyone, everyone except me, or hand-picked scouts.
- Global amount slider that scales status strength, fall duration, launch force and durations.
- Status pranks: poison, cold, heat, drowsiness, injury, hunger, spores, curse, chaos,
  plus mercy (wake up / host-side status wipe).
- Physical pranks: pass out, wake up, trip, launch, warp to you, warp to a random scout,
  warp into the sky, glue, unstick, drop held item, Scoutmaster hunt/call-off.
- Nasty pranks behind a confirmation click: kill, petrify, zombify (host only).
- Item pranks: random gift, food, balloon, jetpack, explosive.
- Fun Director: automatic random pranks on a timer, with optional nasty pranks and self-targeting.
- Sarcastic on-screen captions after each applied prank.
- `Random prank` and `Unstick everyone` quick actions in the footer.
- Gameplay input and camera are frozen while the menu is open.
