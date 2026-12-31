using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace TerrariumTerraria.Tiles;

public sealed class TerrariumBedrock : TerrariumBorderTile
{
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.tileBlockLight[Type] = true;
        Main.tileNoSunLight[Type] = true;
        DustType = DustID.Obsidian;
        // Applied only when a player purges the unloaded border after removing the mod.
        VanillaFallbackOnModDeletion = TileID.BlueDungeonBrick;
        AddMapEntry(new Color(24, 24, 29), CreateMapEntryName());
    }
}
