# Terrarium Terraria

**Status on 31 December 2026** — Version 0.2.1 is implemented. See [Verified behavior](#verified-behavior) for what was tested and what was not. The rest of this document describes the intended design.

| Project detail | Value |
| --- | --- |
| Author | Vesite |
| Display name | Terrarium Terraria |
| Internal name | `TerrariumTerraria` |
| Git repository | `terrarium-terraria` |
| Initial development target | Installed stable tModLoader 2026.10.3.1, Terraria 1.4.4.9, .NET 8 |
| Proposed first version | 0.1.0, client and server, no additional mod dependencies |

## Player experience

The world should feel like a sealed terrarium. At the point where the player stops, they should see exactly one tile of permanent material. Keep the normal playable area as intact as possible. No magical effects, overlays, extra UI, recipes, or settings.

### Agreed design

- Enclose all four sides. Preserve the underlying world dimensions. Fill the entire hidden margin behind the visible tile with the same material, leaving no hidden terrain, chests, ores, or liquid pockets. The margin is 41 tiles on the left and top and 42 tiles on the right and bottom.
- Use almost-black bedrock with subtle dark-grey stone detailing across the floor and up each side to **exactly two blocks above the ocean's original waterline**. Measure each ocean independently during generation. Keep the transition fixed if the player drains or floods the ocean.
- Continue each side in clear, vanilla-style glass and use glass for the entire ceiling. Let daylight through the glass. Bedrock is opaque. Give both materials distinct map colors.
- Keep both materials solid, unobtainable, and immune to mining, explosions, hammering, block replacement, paint, coatings, actuation, and biome conversion. Allow ordinary attachments such as torches, platforms, and ropes wherever vanilla placement rules permit. Removing attachments must leave the border intact.
- Keep liquids inside. Prevent hidden infection or reinfection. The Dryad's report should reflect the playable world without counting the enclosure as purifiable terrain or masking actual infection.
- Prevent enemies spawning beyond the playable boundary. Preserve normal movement and combat AI for existing enemies, including bosses and burrowing enemies. Do not clamp or despawn them when they cross the edge.
- Stop players crossing the boundary, including via teleportation or inverted gravity. Prevent deaths caused by crossing special-seed world limits. Preserve unrelated hazards and damage.
- Worlds created with the mod enabled receive the enclosure. An existing world never changes on its own. It receives the enclosure only when a player runs `/addborder confirm`, which Vesite asked for on 31 December 2026. Until then it must behave normally even when the mod is installed.
- The command works in single player only, so nobody else can change a shared world and no changed world has to be sent to connected players. Without `confirm` it only shows a warning.

### Fallback for missing oceans

If a seed or mod removes an ocean, use the surface level in place of that ocean's waterline. This is the median ground height of the 80 columns nearest that edge. An ocean filled with honey still counts as an ocean.

## Implementation plan

1. **Measure the edges.** Set up the tModLoader project and test the camera, collision, map, and movement bounds on disposable worlds. Derive the four boundaries independently. Confirm that the full visible tile is reachable at different zoom levels and that no second row appears at corners.
2. **Build the two tiles.** Create original pixel art and implement lighting, framing, map appearance, attachment support, and protection. Check whether paint, coatings, wiring, and actuation require extra safeguards beyond ordinary tile hooks.
3. **Seal after normal generation.** Let vanilla and other mods generate their terrain first. In `ModSystem.PostWorldGen`, measure both oceans before changing anything. Inspect the perimeter for objects crossing the boundary. Handle multi-tile objects, chest records, and tile entities as complete objects. Preserve accessible content wherever possible. Clear leftover liquids, walls, wiring, and tile state in the replaced area. Fill the perimeter and check framing, lighting, and liquid behavior.
4. **Remember which worlds are enclosed.** Save a versioned marker only after successful generation and synchronize it with clients. Gate runtime changes on that marker. Reset per-world state when leaving. Never infer eligibility simply because the mod is installed. The `/addborder` command uses the same builder and sets the same marker.
5. **Verify containment.** Test the physical tiles first. Add narrowly scoped checks for spawning, player movement, special seeds, protection, or Hardmode conversion where testing shows gaps. Keep the server authoritative. Avoid scanning the whole world every tick or overriding the Dryad's displayed result.
6. **Validate and package.** Build, reload, run the checks below, document known limitations, and prepare the icon, README, changelog, and local mod package. Vesite owns the Workshop description.

## Compatibility considerations

[ModSystem.PostWorldGen](https://docs.tmodloader.net/docs/stable/class_mod_system.html) runs after world generation passes. This is the preferred starting point for letting other mods finish normal generation first. [tModLoader's SystemLoader](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/SystemLoader.cs) calls multiple systems' post-generation hooks in sequence. Another mod may write to the edge later. Hardmode also has a separate generation stage.

Test the actual conflicts before adding mod-specific ordering rules. Pay particular attention to ocean replacements, structures that straddle the border, and mods that rely on crossing a world edge. Do not silently delete a unique progression object or assume every world supports a rectangular enclosure. Document unresolved conflicts. Verify that filling the outermost cells is safe for engine routines that expect empty space near the array limits.

## Acceptance checks

| Area | What to verify |
| --- | --- |
| World generation | Small, medium, and large worlds, both world evils, different ocean heights, missing oceans, and all four corners. Inspect hidden margins for gaps and orphaned objects. |
| Appearance | One visible tile on every side at supported zoom levels. Glass resembles vanilla glass, daylight reaches the sky, and the transition stays fixed after draining an ocean. |
| Protection | Try tools, explosives, paint, coatings, actuators, block swap, and conversion solutions. Place and remove adjacent builds and attachments. |
| Containment | Test water, lava, honey, and shimmer. Check spawn locations, boss movement, teleportation, inverted gravity, and edge deaths on supported special seeds including Remix and Zenith. |
| Purity | Compare the Dryad before and after Hardmode, infection near the edge, full purification, and recount. Check for reinfection from beyond the border. |
| Persistence | Save, reload, reconnect, then switch to an older unmarked world. Confirm it receives no border or runtime restrictions. |
| Multiplayer | Test single-player, Host & Play, and a dedicated server. Verify a joining client sees the same tiles and cannot modify them. |
| Other mods | Test at least one world-generation mod that changes an ocean or edge. Record versions, seed, load order, and any conflicts. |

## Verified behavior

Tested on tModLoader 2026.10.3.1 with Terraria 1.4.4.9 on Windows, using only disposable worlds and characters. No other content mods were enabled.

### Edge measurements

Measured in the running game on a small world (4200 x 1200) at zoom 1, 1.5, and 2, at all four sides and all four corners. The player and the camera stop at the same place.

| Edge | First or last visible tile without the mod | Visible border tile | Playable tiles |
| --- | --- | --- | --- |
| Left | column 41 | column 41 | from column 42 |
| Top | row 41 | row 41 | from row 42 |
| Right | column (width - 43) | column (width - 43) | to column (width - 44) |
| Bottom | row (height - 43) | row (height - 43) | to row (height - 44) |

Exactly one border tile was visible in all 24 positions.

### Automated world checks

| Checked | Result |
| --- | --- |
| Small, medium, and large worlds, with corruption and crimson | Passed |
| Seeds: Drunk, For the Worthy, Not the Bees, Celebration, The Constant, No Traps, Remix, Zenith (small worlds) | Passed |
| A removed ocean, a chest across the border, a hidden chest, a sign, and a target dummy | Passed. The crossing chest moved inside with its contents |
| Mining, dynamite, paint, coatings, actuation, hammering, replacement, conversion, ore, and meteors | Border unchanged |
| Placing and removing torches, a platform, ropes, a workbench, a lantern, and a block | Passed |
| Water, lava, honey, and shimmer against the border | No leaks |
| Enemies created outside, the Wall of Flesh at the edge, and players placed outside with normal and inverted gravity | Passed |
| Fallen stars in a small and a large world (0.1.1) | The game started 1500 and 1498 stars in 1500 tries, up from 465 on the small world in 0.1.0. At least 55 of 60 stars followed from ceiling height landed inside |
| Loot from Duke Fishron and the Eye of Cthulhu killed past each side and a corner, normal and expert, on a small and a medium world (0.1.1) | All items ended up inside. One item landed in solid rock. Loot dropped inside is not moved, and the unmarked world is unaffected |
| Hardmode conversion and the infection count after full purification | Border unchanged, count reached zero |
| Saving and reloading, and a world generated without the mod | Marker kept. The unmarked world stayed untouched |
| Loading a small enclosed world without the mod (0.1.1) | The whole border becomes tModLoader's solid unloaded tiles. Re-enabling the mod restored it. After the `purgeunloaded` command, it was blue dungeon brick and glass. This also worked for a world made without this setting, once it had been saved with it |
| `/addborder` on worlds generated without the mod (0.2.0): two small, one Remix, one large | Refused outside single player, only warned without `confirm`, refused a second run. Same bedrock height as a world generated with the mod from the same seed. A chest moved inside with its contents. A chest with no free spot nearby dropped its contents, and a sign and a bed dropped as items. The player, the Guide, and a dropped item in the border were moved inside. A bridge over the ocean did not affect the waterline. The full protection checks passed afterwards on the two worlds they were run on |
| `/addborder` run through the game's chat commands in the running game, small world (0.2.0) | Warning and result shown. One border tile visible in all 24 positions |
| Boss summons, fishing, conches, teleportation potions, grappling hooks, housing against the border, and enemy spawns, compared with the same world without the mod | No problem found, except those under known limits |
| Starfury, Star Wrath, Meteor Staff, Blizzard Staff, Lunar Flare, Daedalus Stormbow, and Blood Rain Bow, at four heights and beside both walls (0.2.1) | The shots arrived as often as in the same world without the mod, apart from one Blizzard Staff shot in all runs. Shots still hit an ordinary stone roof. Nine other projectile types fired outward from inside in five directions never crossed the border |
| Dedicated server and Host & Play with one player | Marker and border synced. Tampering by the client was refused |

### Implementation notes

- `WorldGen.KillTile` does not ask `CanKillTile`, so the border tiles also refuse in `KillTile`.
- Paint, coatings, actuation, and server-side block replacement have no suitable tile hook. They use narrow detours.
- Hardmode on Remix and Zenith grew walls one tile into the border. A final Hardmode step clears them.
- The game skips a fallen star that starts in a solid tile, and the ceiling covers most starting heights. Stars may now start inside the border and do not collide until they are below the ceiling.
- Friendly projectiles that start inside the border and fall also ignore tiles until they have left it, which covers sky weapons, including those from other mods. The border stops everything fired from inside, so no list of weapons is needed. Enemy projectiles that start in the border still hit it.
- Only the starting position of an item is corrected. Bosses still cross the border freely.
- The Wall of Flesh may start inside the border, because it must sweep in from behind the player. Other enemies that would appear outside are moved to the nearest position inside.
- Vanilla fallback tiles apply only when a player runs tModLoader's `purgeunloaded` command. Turning the mod off never converts the border.

### Known limits

- Wires near the left and right edges are not drawn when zoomed in on a wide window. This comes from the game's drawing code, not the mod.
- A boss summoned in the top left corner starts about 235 tiles away instead of about 70.
- Probably no rain is drawn when the camera touches the ceiling, and less in strong wind beside a wall. Read from the game code, not seen.
- Loot moved out of the border underground can still end up buried if no open spot is within 20 tiles. It can be dug out.

### Not tested

- The purged border and the unloaded border on screen. The purge was run by a test script, not typed into chat.
- Other mods, including world-generation mods.
- Two or more players at once. Fallen stars and moved loot in 0.1.1 were checked on a server without a connected player.
- Long normal play, including natural enemy spawns, full boss fights, and the Dryad's spoken report.
- The map colors by eye, and medium and large worlds in the running game client.
