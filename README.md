# Terrarium Terraria

A tModLoader mod by Vesite that seals worlds inside a terrarium. Bedrock covers the floor and rises to two blocks above each ocean. Clear glass covers the rest of the sides and the ceiling. You see exactly one tile of border where the world ends.

- The border cannot be mined, blown up, painted, coated, actuated, replaced, or infected. Torches, ropes, platforms, and furniture can be attached to it.
- Players cannot cross it. Bosses can, as usual.
- Worlds created while the mod is enabled get a border. Existing worlds change only if you use the command below.
- Everyone in a multiplayer game needs the mod.

Keep the mod enabled for worlds made with it. Without it, tModLoader shows the border as solid unloaded tiles, and turning the mod back on restores it. To remove the mod for good, open the world in single player without it and run `/purgeunloaded -t -p TerrariumTerraria` in chat. That permanently turns the border into blue dungeon brick and glass. Back up the world first.

## Adding the border to an existing world

Open the world in single player and type `/addborder` in chat. It explains what will happen and changes nothing. Type `/addborder confirm` to go ahead.

This permanently replaces the outermost visible row of blocks on all four sides, and everything hidden beyond it. Chests in the way are moved inside with their contents. Other furniture in the way drops as items. Back up the world first. For a multiplayer world, run the command in single player before hosting it.

## Building

tModLoader names a mod after its folder, so the files must be in `ModSources/TerrariumTerraria`. Copy the repository there and build it from the in-game Mod Sources menu.
