using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariumTerraria.Tiles;

/// <summary>A solid block that nothing in normal play can remove or alter.</summary>
public abstract class TerrariumBorderTile : ModTile
{
    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = true;
        TileID.Sets.CanBeClearedDuringGeneration[Type] = false;
        TileID.Sets.CanBeClearedDuringOreRunner[Type] = false;
        // A meteor overwrites every solid tile near its impact without asking the tile.
        TileID.Sets.AvoidedByMeteorLanding[Type] = true;
        MinPick = int.MaxValue;
        HitSound = SoundID.Tink;
    }

    public override bool CanKillTile(int i, int j, ref bool blockDamaged)
    {
        blockDamaged = false;
        return false;
    }

    // Code that calls WorldGen.KillTile directly skips CanKillTile.
    public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
    {
        fail = true;
        noItem = true;
    }

    public override bool CanExplode(int i, int j) => false;

    public override bool CanReplace(int i, int j, int tileTypeBeingPlaced) => false;

    public override bool Slope(int i, int j) => false;
}
