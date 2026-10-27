# Icon prompt for "Isn't it really fun, huh?"

Paste the **Main prompt** into your image generator. Keep the **Negative prompt** in the
negative field if the generator has one. Generate square, then downscale to **256×256 PNG**
(Thunderstore requires exactly 256×256) and overwrite `icon.png` in the repo root.

## Main prompt

```
Game mod icon, square 1:1 composition, in the hand-painted low-poly art style of the co-op
climbing game PEAK: stylized rounded shapes, soft painted gradients, subtle brush texture,
warm rim light, slightly goofy but moody atmosphere. A tiny cartoon mountain climber scout in
a bright yellow raincoat and red backpack stands on a narrow rocky ledge at night, seen from
a low dramatic angle, arms raised in exaggerated panic. Behind and above him a huge dark
silhouette of a stern Scoutmaster with a lantern looms over the ridge, and a single small
white chicken sits calmly on the scout's shoulder. Floating around the scout: a few glossy
status-effect icons, a green poison droplet, a blue snowflake, a red heart, and a small golden
skull, glowing faintly. Color palette: deep charcoal black background, dark blood red and
ember orange accents, cream and pale gold highlights. Strong centered composition, readable
at 256x256, clean bold shapes, high contrast, no text, no letters, no logos, no watermark,
no UI frames, no border.
```

## Negative prompt

```
text, letters, words, typography, logo, watermark, signature, ui, hud, frame, border,
photorealistic, 3d render, plastic, blurry, low contrast, muddy colors, extra limbs,
extra fingers, deformed face, cluttered background, bright pastel background, anime,
manga, pixel art, multiple panels, cropped character, cut-off head
```

## Style notes

- The mod menu uses near-black (`#0E0C10`), dark red (`#5C1F17`), muted purple-grey panels
  and cream text, so keep the icon dark with red/orange accents and a warm light source.
- Ask for the character to be **small in frame** with lots of empty dark space above; that is
  what makes the "huge monster above you" read at icon size.
- If the generator adds text anyway, generate 2–4 variations and pick the one with the
  cleanest silhouette at 256×256.
- Optional short version if the generator struggles with long prompts:

```
PEAK-style hand-painted low-poly game mod icon: a panicking scout in a yellow raincoat on a
rocky ledge at night, a chicken on his shoulder, a huge Scoutmaster silhouette with a lantern
behind him, glowing poison, snowflake, heart and skull icons, dark charcoal and blood red
palette, cream highlights, bold centered silhouette, no text, square.
```
