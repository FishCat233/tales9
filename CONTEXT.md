# Tales9

A voxel-style open-world RPG inspired by Cube World. Single-player first, architecture leaves room for co-op later.

## Language

**Voxel**:
The smallest unit of the world — a 0.5-unit cube that forms terrain in dense layers. The terrain surface looks smooth because voxels are small, not because surfaces are curved.
_Avoid_: Block, cube, cell

**Chunk**:
A fixed-size group of voxels (32×512×32 — full world height, at 0.5 unit per voxel). The world is generated, loaded, meshed, and stored in chunks.
_Avoid_: Section, region, area

**Biome**:
A terrain style covering a region — Grassland, Forest. Each biome defines surface material, resource distribution, and enemy spawns.
_Avoid_: Zone, area, environment

**Player**:
The character the single human controls. Moves in third person, gathers, crafts, and fights.
_Avoid_: Hero, character

**Tool**:
An equippable item that enables or speeds up a gathering action on a Node — Pickaxe for ore, Axe for trees, Sword for combat. Tools degrade with use.
_Avoid_: Weapon, item, equipment

**Material**:
A raw resource gathered from the world — wood, stone, ore, plant fiber. Materials are the input for crafting.
_Avoid_: Resource, item, loot

**Craft**:
The act of turning Materials into Tools or equipment at a Crafting Spot.
_Avoid_: Build, combine, synthesize

**Inventory**:
The Player's carried storage for Materials and Tools, with a fixed slot count.
_Avoid_: Bag, storage, backpack

**Node**:
The base entity of the world — a targetable object with a health bar. Nodes are damaged by Tools or Skills, drop Materials, and respawn over time. Trees, ore, Crafting Spots, and dungeon mechanisms are stationary Nodes; Player-placed Nodes persist across sessions.
_Avoid_: Structure, building, object, resource

**Enemy**:
A Node that moves and attacks the Player — a hostile creature, and a Node for all game logic (health, drops, respawn). Defeated Enemies drop Materials and respawn over time.
_Avoid_: Monster, mob, beast

**Crafting Spot**:
A player-placed Node where Craft happens (e.g., a Workbench).
_Avoid_: Crafting table, work station

**Skill**:
A combat or utility ability the Player unlocks and binds to a key of their choice. The core combat rhythm is skill cycling, not basic attacks.
_Avoid_: Spell, ability, power

## Gameplay Pillars

**Explore**: Travel through procedurally generated terrain, find materials and hidden spots.
**Gather**: Collect Materials with Tools.
**Craft**: Turn Materials into better Tools and equipment.
**Grow**: Better equipment enables reaching tougher biomes and enemies — the "get stronger" loop that makes progression tangible.
**Survive**: Fight Enemies to hold territory and harvest rare drops.