# Tales9

A voxel-style open-world RPG inspired by Cube World. Single-player first, architecture leaves room for co-op later.

## Language

**Voxel**:
The smallest unit of the world, a cube that can be terrain, structure, or resource. The world is a collection of voxels.
_Avoid_: Block, cube, cell

**Chunk**:
A fixed-size group of voxels (16×64×16 — full world height). The world is generated, loaded, meshed, and stored in chunks.
_Avoid_: Section, region, area

**Biome**:
A terrain style covering a region — Grassland, Forest. Each biome defines surface material, resource distribution, and enemy spawns.
_Avoid_: Zone, area, environment

**Player**:
The character the single human controls. Moves in third person, gathers, crafts, and fights.
_Avoid_: Hero, character

**Tool**:
An equippable item that enables or speeds up a gathering action — Pickaxe for stone, Axe for wood, Sword for combat. Tools degrade with use.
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

**Enemy**:
A hostile creature that attacks the Player and drops Materials on defeat.
_Avoid_: Monster, mob, beast

**Structure**:
A placed arrangement of voxels that persists in the world, distinct from terrain. Player-placed Structures persist across sessions.
_Avoid_: Building, construction, house

**Crafting Spot**:
A designated world location where Craft happens (e.g., a Workbench).
_Avoid_: Crafting table, work station

## Gameplay Pillars

**Explore**: Travel through procedurally generated terrain, find materials and hidden spots.
**Gather**: Collect Materials with Tools.
**Craft**: Turn Materials into better Tools and equipment.
**Grow**: Better equipment enables reaching tougher biomes and enemies — the "get stronger" loop that makes progression tangible.
**Survive**: Fight Enemies to hold territory and harvest rare drops.