# Abyssal — Project Context for Claude Code

## Game Overview
**Abyssal** is a 2D underwater sandbox adventure game — think *Terraria*, but set entirely in the ocean. Instead of gravity-based jumping, the player swims omnidirectionally with momentum. Instead of hunger, the player manages oxygen/air. Progression is gated by depth and pressure rather than pure difficulty scaling.

**Core loop:** swim, dig/mine tiles, build structures and air pockets, craft gear, descend into deeper/more dangerous biomes, fight or avoid creatures, return to base to store loot and upgrade.

## Tech Stack
- **Engine:** Unity (version: *fill in your version, e.g. 2022.3.10f1 LTS*)
- **Render Pipeline:** URP
- **Language:** C#
- **Platform target:** Windows standalone (Steam later)
- **Project location:** D: drive external

## Core Systems (in build order)

1. **Player Movement** — 8-directional swim with acceleration/drag (no gravity, momentum-based, not gravity-based jumping). Distinct from platformer controls — always emphasize "floaty but controllable," not "falling."
2. **Tilemap World** — Unity Tilemap-based, supports digging/placing in any direction (not just down/sideways like Terraria). Chunk-based generation for performance.
3. **Oxygen System** — replaces hunger meter. Drains over time, refilled by air pockets, bubbles, or crafted rebreather gear. Running out damages the player.
4. **Digging/Mining & Placing** — harpoon or pickaxe-equivalent tool, tile-based, drops resources into inventory.
5. **Biome Progression** (build in this order):
   - Sunlit Shallows (tutorial biome — coral reef, calm currents, easy enemies)
   - Kelp Forest (vertical maze, climbable kelp blocks, ambush predators)
   - Twilight Zone (low light, needs light source, bioluminescent creatures)
   - The Trench (pressure damage mechanic, rare ores, dangerous deep creatures)
   - Volcanic Vents (heat damage, smelting-adjacent crafting)
   - Shipwreck Graveyard (pre-built dungeon biome, loot-focused, boss encounter)
6. **Pressure System** — depth-based damage/debuff, gated by gear upgrades (progression gate instead of raw enemy difficulty scaling).
7. **Currents** — environmental push-force zones, used both as hazards and traversal shortcuts.
8. **Lighting** — bioluminescence-based instead of torches; tameable glowfish as a pet/light hybrid.
9. **Combat** — harpoon (ranged/melee hybrid) and nets (capture mechanic for taming/fishing).
10. **Crafting & Base Building** — air pocket rooms, storage, crafting stations, gear upgrades tied to biome-gating.

## Coding Conventions
- Namespace root: `Abyssal.*` (e.g. `Abyssal.Player`, `Abyssal.World`, `Abyssal.Creatures`)
- PascalCase for classes/methods, camelCase for private fields, `_camelCase` for serialized private fields if you prefer Unity convention — *(adjust to your actual preference)*
- Prefer `ScriptableObject`-based data (biome configs, creature stats, item definitions) over hardcoded values, so designers/you can tune without touching code
- One MonoBehaviour responsibility per script — avoid god-classes (e.g. don't put movement, oxygen, and inventory all in one `Player.cs`)
- Use events/UnityEvents or a lightweight event bus for cross-system communication (e.g. oxygen depleted → damage system) rather than tight coupling between managers

## Folder Structure
```
Assets/
  _Project/
    Scripts/
      Player/
      World/
      Creatures/
      Systems/       (oxygen, pressure, currents, lighting)
      Crafting/
      UI/
    Prefabs/
    ScriptableObjects/
      Biomes/
      Items/
      Creatures/
    Tilemaps/
    Art/
    Audio/
```

## Current Milestone
**Vertical slice goal:** Player swim movement + tilemap digging/placing in the Sunlit Shallows biome + working oxygen meter. This should be a complete, playable loop before expanding to additional biomes or systems.

## Notes for Claude Code
- I test in the Unity Editor after each change — you can't click around the Editor GUI, so favor clear before/after summaries of what to test in Play mode.
- Ask before making changes to `.unity` scene files or `.prefab` files directly; prefer writing code that manipulates scenes/prefabs via Unity's API, or flag when a manual Editor step is needed instead.
- When adding new files, remind me if a corresponding `.meta` file situation needs attention (e.g. after moving/renaming assets).
- Keep systems modular and scoped — build one milestone at a time rather than scaffolding the whole game at once.