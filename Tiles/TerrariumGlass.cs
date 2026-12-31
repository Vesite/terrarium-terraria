using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace TerrariumTerraria.Tiles;

public sealed class TerrariumGlass : TerrariumBorderTile
{
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.tileBlockLight[Type] = false;
        Main.tileNoSunLight[Type] = false;
        DustType = DustID.Glass;
        // Applied only when a player purges the unloaded border after removing the mod.
        VanillaFallbackOnModDeletion = TileID.Glass;
        AddMapEntry(new Color(190, 225, 240), CreateMapEntryName());
    }
}
