# Abyssal — Pixel Art Style Guide

## 1. Core pixel philosophy

- **Tile size:** 16x16px base grid. Larger creatures/props can be multiples of 16 (32x32, 16x32, 48x48) but must stay grid-aligned so they slot cleanly into the tilemap.
- **Resolution target:** Design at native pixel size, scale up with nearest-neighbor (point) filtering only — never bilinear/smooth scaling, which blurs pixel edges and kills the aesthetic.
- **Color count per tile:** Keep individual tile sprites to roughly 4-8 colors max (this matches the palette swatches already chosen per biome). More than that starts to look noisy at small scale and is harder to keep consistent across hundreds of tiles.
- **Outline style:** Use a single-pixel dark outline (not pure black — use the darkest shade *within that tile's own palette ramp*, e.g. Kelp Forest outlines use dark green, not `#000000`). Pure black outlines read as harsh against colored backgrounds; palette-matched outlines feel cohesive.
- **No anti-aliasing on sprite edges.** Hard pixel edges only — anti-aliasing is the single fastest way to make pixel art look muddy/inconsistent, especially across hundreds of AI-assisted or hand-drawn tiles from possibly different sessions.
- **Consistent light source:** Pick one light direction (recommend upper-left, the near-universal pixel art convention) and apply it consistently across all sprites — highlights on upper-left-facing surfaces, shadows on lower-right. This alone does more for cohesion than almost anything else.

## 2. Biome palettes (locked from exploration)

Each biome uses a 4-color core ramp. These are the *only* colors that should appear in that biome's terrain tiles — creatures/props can introduce 1-2 accent colors beyond this, but terrain stays strict.

| Biome | Colors (light → dark) |
|---|---|
| Sunlit Shallows | `#5DCAA5` `#9FE1CB` `#FAC775` `#E1F5EE` |
| Kelp Forest | `#3B6D11` `#639922` `#97C459` `#173404` |
| Twilight Zone | `#185FA5` `#0C447C` `#7F77DD` `#042C53` |
| The Trench | `#26215C` `#3C3489` `#04342C` `#0B0B0B` |
| Volcanic Vents | `#D85A30` `#BA7517` `#712B13` `#412402` |
| Shipwreck Graveyard | `#5F5E5A` `#888780` `#2C2C2A` `#B4B2A9` |

**Rule of thumb across biomes:** as depth increases (Shallows → Trench), saturation should drop and value (brightness) should drop — this reinforces "descending into darkness" purely through palette even before lighting effects are added. Volcanic Vents and Shipwreck Graveyard break this rule intentionally since they're not part of the linear depth progression — they get their own visual identity (heat / decay) instead.

## 3. Tile categories & conventions

For each biome you'll eventually need this tile set — build in this order per biome since it mirrors dependency (base terrain before decoration):

1. **Base terrain tile** (the "dirt/stone" equivalent) — 1-2 variants minimum to avoid visible tiling repetition
2. **Terrain edge/transition tiles** — where terrain meets open water, needs 4-8 edge variants (corners, straight edges) for clean tilemap autotiling
3. **Rare/ore terrain variant** — the resource-bearing version of base terrain, should read as *obviously* different at a glance (not just a color shift — add a distinct texture/pattern)
4. **Background (non-collidable) tile** — sits behind main terrain layer for depth/parallax, should be visibly duller/darker than foreground terrain so foreground reads as "closer"
5. **Decoration tiles** (coral, kelp fronds, rock debris) — non-functional but sell the biome identity
6. **Hazard/interactive tiles** (vent, current source, air pocket marker) — should have a **consistent visual language across all biomes** so players instantly recognize "this is a current" or "this is breathable" regardless of which biome they're in, even as the surrounding art changes

## 4. Creature & character conventions

- **Player character (diver):** silhouette should stay readable at all rotation angles since movement is 8-directional, not just left/right like a platformer. Test the sprite readability at all 8 directions before finalizing.
- **Gear progression = visual progression:** each pressure-resistant gear tier (per the Pressure system) should be a visibly distinct diving suit silhouette, not just a palette swap — players should be able to tell their progression at a glance.
- **Creature color-coding by threat:** neutral/passive creatures (fish you can net, ambient wildlife) lean toward each biome's *lighter* palette stops; dangerous creatures lean toward the *darkest* stops plus one sharp accent color (a warning color not otherwise used in that biome's terrain, so danger reads instantly against the environment).
- **Bioluminescent creatures** (glowfish etc.) are the one exception to "must stay within biome palette" — they can use a glow accent color outside the ramp (a bright cyan or yellow-green) specifically because the whole point is that they visually pop as light sources.

## 5. UI art conventions

- UI should NOT be pixel art in the same literal sense as world tiles — use clean, slightly higher-fidelity flat shapes for HUD elements (oxygen bar, health, inventory) so they stay crisp and legible when scaled, rather than looking chunky/blurry as UI often does when forced into strict low-res pixel grids.
- Oxygen bar: use Twilight Zone blue ramp regardless of current biome, so it reads as a consistent, biome-independent stat (avoids the bar visually clashing with whatever biome you're in).
- Pressure indicator (once built): use a consistent color independent of biome too — recommend the Trench purple ramp, reinforcing "this is about depth," distinct from oxygen's blue.
- Inventory/item icons: 16x16 or 32x32, matching the tile grid, so item icons and world tiles feel like the same visual language.

## 6. Practical production notes

- **Reference resolution:** design tiles at 16x16 or 32x32 native, but preview them in-engine at the actual expected screen zoom level early and often — pixel art that looks great at 400% zoom in an art tool can look completely different (too busy, too sparse) at actual gameplay scale.
- **Naming convention for sprite files**, to match your existing code folder structure: `biome-name_tile-type_variant.png` (e.g. `shallows_terrain_01.png`, `kelp_hazard_current.png`) — keeps things sortable and matches the ScriptableObject-driven tile system already in CLAUDE.md.
- **Batch consistency check:** every time you add a new tile to an existing biome, hold it up against 2-3 existing tiles from that biome side by side before committing — the drift that kills pixel art consistency happens gradually, one tile at a time, not all at once.

## 7. What NOT to do

- No gradients within a single tile (banding at pixel scale looks bad — use flat color blocks or dithering patterns instead if you need a transitional feel)
- No mixing outline styles between tiles in the same biome (some outlined, some not)
- No breaking the 16px grid for terrain tiles, even for "special" tiles — keeps the tilemap system functional
- No off-palette colors sneaking into terrain (easy mistake when copy-pasting/referencing other biomes) — spot-check against the locked palette table above
