using Terraria;
using Terraria.ModLoader;
using TerrariumTerraria.Tiles;

namespace TerrariumTerraria;

/// <summary>Blocks the tile changes that tModLoader has no tile hook for: paint, coatings, and actuation.
/// Also refuses block replacement on the server, which vanilla only checks on the client.</summary>
public sealed class BorderProtectionSystem : ModSystem
{
    public override void Load()
    {
        On_WorldGen.paintTile += PreventPaint;
        On_WorldGen.paintCoatTile += PreventCoating;
        On_Wiring.DeActive += PreventActuation;
        On_WorldGen.ReplaceTile += PreventReplacement;
    }

    public static bool IsBorderTile(int column, int row)
    {
        if (!WorldGen.InWorld(column, row))
            return false;

        Tile tile = Main.tile[column, row];
        return tile.HasTile && TileLoader.GetTile(tile.TileType) is TerrariumBorderTile;
    }

    private static bool PreventPaint(On_WorldGen.orig_paintTile original, int x, int y, byte color, bool broadCast)
    {
        return !IsBorderTile(x, y) && original(x, y, color, broadCast);
    }

    private static bool PreventCoating(On_WorldGen.orig_paintCoatTile original, int x, int y, byte paintCoatId, bool broadcast)
    {
        return !IsBorderTile(x, y) && original(x, y, paintCoatId, broadcast);
    }

    private static void PreventActuation(On_Wiring.orig_DeActive original, int i, int j)
    {
        if (!IsBorderTile(i, j))
            original(i, j);
    }

    private static bool PreventReplacement(On_WorldGen.orig_ReplaceTile original, int x, int y, ushort targetType, int targetStyle)
    {
        return !IsBorderTile(x, y) && original(x, y, targetType, targetStyle);
    }
}
