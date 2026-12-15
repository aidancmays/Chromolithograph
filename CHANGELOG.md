# Changelog

## [0.5.0] - 2026-12-12

- `ChromoSpotInk`: an object (and its children) that keeps its own colours while the print is redrawn in one ink
  (Monotone), like a spot of a second ink on a monotone plate. `amount` 0..1, can change every frame. Written to the
  style buffer's alpha (ChromoHints pass 3, "Spot"); with Monotone off it changes nothing.

## [0.4.0] - 2026-12-11

- `ChromoVeil`: two whole-print changes a game can switch on from code.
  - **Monotone** (`SetMonotone` / `ClearMonotone`): the finished print redrawn in one ink on a chosen paper, its lightest
    tones lifted out to bare paper.
  - **Veil** (`SetVeil` / `ClearVeil`): dense mist over everything standing where a top-down world mask is dark, and
    over the sky, ragged with the paper's mottle, so an area can end in a wall of fog.
  Both are off by default; existing prints are unchanged. The exhaustion vignette is still painted over them.

## [0.3.0] - 2026-11-23

- Visibility hook for fog: when another pass shares `_ChromoVisibility` (how much of each pixel shows through, with
  `_ChromoVisibilityOn` = 1), hidden areas lose their key lines, hatching, grain, edge pooling and deep shadow fill
  and print as flat washes. See the README's hooks.

## [0.2.2] - 2026-11-22

- Fix: grain and paper on the sky were drawn out in radial streaks (up to 1.7 times) round the zenith and where
  the triplanar planes meet. The sky's planes now lay texture out by angle from their axis instead of flat, so the
  grain keeps close to its shape everywhere on the sky. Surfaces are unchanged.

## [0.2.1] - 2026-11-22

- Fix: surfaces seen at a grazing angle (a floor towards the horizon, a wall running away from the camera) no longer
  fill with pools of dotted key-stone ink when Depth Gap is low. The outline's depth taps now sit symmetrically on
  whole texels around the pixel, so a flat surface's depth second difference is zero however steeply it is seen.
  Line widths, silhouettes and real steps are unchanged.
- Fix: bright, off-colour specks in deep shadow. Granulation could push a full-density ink past full strength, which
  turned a dark ink negative, and two negative inks multiplied back to a bright speck. An ink now darkens the paper
  only as far as black.

## [0.2.0] - 2026-11-22

- Renderer feature: **Sky** and **Corruption** switches (both on by default, so existing setups are unchanged).
  - Sky off: the sky prints as bare paper, and `ChromoSky` (time-of-day styles, glow, horizon fog tint) is ignored.
  - Corruption off: `ChromoCorrupted` objects aren't gathered or drawn and the corruption map is ignored, so the
    print has no corruption at all.

## [0.1.0] - 2026-11-22

First package release, extracted from Marcescence (art style phases C1-C6 and corruption X1-X2).

- Namespace `Chromolithograph` (was `Marcescence.ArtStyle`); own assemblies `Chromolithograph` and
  `Chromolithograph.Editor`. Script GUIDs kept, so existing palettes, styles, volume profiles and renderer features
  keep their references.
- Menus: `Tools/Chromolithograph/Set Up`, `Create/Chromolithograph/Palette`, `Create/Chromolithograph/Style`,
  volume override `Chromolithograph`. Hidden shaders renamed to `Hidden/Chromolithograph/...`.
- Set Up's default folder is `Assets/Chromolithograph`.
- The F8 debug panel is standalone (IMGUI window); `ChromoDebugPanel.AutoSpawn` and `DrawControls()` let a project
  host it in its own overlay.
- Shader include path: `Packages/com.aidancmays.chromolithograph/ShaderLibrary/ChromoHints.hlsl`.
- Samples: Custom Shader, Sky Hook.
