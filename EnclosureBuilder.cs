using System;
using System.Collections.Generic;
using System.Linq;
using log4net;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using TerrariumTerraria.Tiles;

namespace TerrariumTerraria;

/// <summary>Replaces the edge of the world with bedrock and glass.</summary>
public sealed class EnclosureBuilder
{
    private const int ShoreColumnsToMeasure = 80;
    private const int BedrockRowsAboveWaterline = 2;
    private const int ChestRelocationDistance = 150;

    private readonly ILog logger;
    private readonly bool isExistingWorld;

    public EnclosureBuilder(ILog logger, bool isExistingWorld)
    {
        this.logger = logger;
        this.isExistingWorld = isExistingWorld;
    }

    public void Build()
    {
        // Measure both sides before changing any tile.
        int leftWaterline = MeasureWaterline(PlayableArea.FirstColumn, 1);
        int rightWaterline = MeasureWaterline(PlayableArea.LastColumn, -1);

        RemoveObjectsCrossingBorder();
        RemoveHiddenRecords();
        FillBorder(leftWaterline - BedrockRowsAboveWaterline, rightWaterline - BedrockRowsAboveWaterline);
        FrameBorder();

        logger.Info($"Enclosed the world. Waterline rows: left {leftWaterline}, right {rightWaterline}.");
    }

    /// <summary>Returns the top liquid row of the ocean, or the ground level if this side has no ocean.</summary>
    private int MeasureWaterline(int edgeColumn, int directionInward)
    {
        List<int> waterRows = new List<int>();
        List<int> groundRows = new List<int>();

        for (int offset = 0; offset < ShoreColumnsToMeasure; offset++)
        {
            int column = edgeColumn + offset * directionInward;
            bool foundGround = false;
            for (int row = PlayableArea.FirstRow; row <= PlayableArea.LastRow; row++)
            {
                Tile tile = Main.tile[column, row];
                if (!foundGround && tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType])
                {
                    groundRows.Add(row);
                    foundGround = true;
                }

                // Keep looking below solid tiles, because players build bridges over oceans.
                if (foundGround && row > Main.worldSurface)
                    break;

                // The Not the Bees seed can fill its oceans with honey.
                if (tile.LiquidAmount > 0 && tile.LiquidType != LiquidID.Lava)
                {
                    waterRows.Add(row);
                    break;
                }
            }
        }

        if (waterRows.Count >= ShoreColumnsToMeasure / 2)
            return MedianRow(waterRows);

        int fallbackRow = groundRows.Count > 0 ? MedianRow(groundRows) : (int)Main.worldSurface;
        logger.Info($"No ocean at column {edgeColumn}. Using ground level {fallbackRow} as the waterline.");
        return fallbackRow;
    }

    private static int MedianRow(List<int> rows)
    {
        rows.Sort();
        return rows[rows.Count / 2];
    }

    private void RemoveObjectsCrossingBorder()
    {
        for (int row = PlayableArea.FirstRow; row <= PlayableArea.LastRow; row++)
        {
            RemoveObjectIfCrossingBorder(PlayableArea.FirstColumn, row);
            RemoveObjectIfCrossingBorder(PlayableArea.LastColumn, row);
        }

        for (int column = PlayableArea.FirstColumn; column <= PlayableArea.LastColumn; column++)
        {
            RemoveObjectIfCrossingBorder(column, PlayableArea.FirstRow);
            RemoveObjectIfCrossingBorder(column, PlayableArea.LastRow);
        }
    }

    private void RemoveObjectIfCrossingBorder(int column, int row)
    {
        Tile tile = Main.tile[column, row];
        if (!tile.HasTile || !Main.tileFrameImportant[tile.TileType])
            return;

        TileObjectData objectData = TileObjectData.GetTileData(tile);
        Point16 topLeft = TileObjectData.TopLeft(column, row);
        if (objectData == null || topLeft == Point16.NegativeOne)
            return;

        Rectangle objectArea = new Rectangle(topLeft.X, topLeft.Y, objectData.Width, objectData.Height);
        if (PlayableArea.Contains(objectArea.Left, objectArea.Top) && PlayableArea.Contains(objectArea.Right - 1, objectArea.Bottom - 1))
            return;

        int chestIndex = Chest.FindChest(objectArea.X, objectArea.Y);
        if (chestIndex >= 0 && TryMoveChestInside(Main.chest[chestIndex], objectArea))
            return;

        if (isExistingWorld)
            DropObjectAsItems(column, row, chestIndex);

        logger.Warn($"Removed {TileID.Search.GetName(tile.TileType)} crossing the border at {objectArea.X}, {objectArea.Y}.");
        ClearObjectTiles(objectArea);
        RemoveRecords(objectArea.Contains);
    }

    /// <summary>Gives players back what they placed. Newly generated objects are simply removed.</summary>
    private static void DropObjectAsItems(int column, int row, int chestIndex)
    {
        if (chestIndex >= 0)
        {
            foreach (Item item in Main.chest[chestIndex].item)
            {
                if (item.IsAir)
                    continue;

                Item.NewItem(new EntitySource_TileBreak(column, row), new Vector2(column, row) * 16f, item.Clone());
                item.TurnToAir();
            }
        }

        WorldGen.KillTile(column, row);
    }

    private bool TryMoveChestInside(Chest chest, Rectangle originalArea)
    {
        for (int distance = 1; distance <= ChestRelocationDistance; distance++)
        {
            for (int columnOffset = -distance; columnOffset <= distance; columnOffset++)
            {
                // Visit only the outline of each square, so the nearest free place is found first.
                int rowStep = Math.Abs(columnOffset) == distance ? 1 : distance * 2;
                for (int rowOffset = -distance; rowOffset <= distance; rowOffset += rowStep)
                {
                    Rectangle newArea = originalArea;
                    newArea.Offset(columnOffset, rowOffset);
                    if (!CanHoldChest(newArea))
                        continue;

                    MoveObjectTiles(originalArea, newArea);
                    chest.x = newArea.X;
                    chest.y = newArea.Y;
                    logger.Info($"Moved a chest from {originalArea.X}, {originalArea.Y} to {newArea.X}, {newArea.Y}.");
                    return true;
                }
            }
        }

        return false;
    }

    private static bool CanHoldChest(Rectangle area)
    {
        if (!PlayableArea.Contains(area.Left, area.Top) || !PlayableArea.Contains(area.Right - 1, area.Bottom))
            return false;

        for (int column = area.Left; column < area.Right; column++)
        {
            for (int row = area.Top; row < area.Bottom; row++)
            {
                Tile tile = Main.tile[column, row];
                if (tile.HasTile || (tile.LiquidAmount > 0 && tile.LiquidType == LiquidID.Lava))
                    return false;
            }

            if (!WorldGen.SolidTile(column, area.Bottom))
                return false;
        }

        return true;
    }

    private static void MoveObjectTiles(Rectangle originalArea, Rectangle newArea)
    {
        for (int column = 0; column < originalArea.Width; column++)
        {
            for (int row = 0; row < originalArea.Height; row++)
            {
                Tile originalTile = Main.tile[originalArea.X + column, originalArea.Y + row];
                Tile newTile = Main.tile[newArea.X + column, newArea.Y + row];
                newTile.HasTile = true;
                newTile.TileType = originalTile.TileType;
                newTile.TileFrameX = originalTile.TileFrameX;
                newTile.TileFrameY = originalTile.TileFrameY;
                newTile.TileColor = originalTile.TileColor;
                originalTile.HasTile = false;
            }
        }
    }

    private static void ClearObjectTiles(Rectangle area)
    {
        for (int column = area.Left; column < area.Right; column++)
        {
            for (int row = area.Top; row < area.Bottom; row++)
            {
                Tile tile = Main.tile[column, row];
                tile.HasTile = false;
            }
        }
    }

    private static void RemoveHiddenRecords()
    {
        RemoveRecords((column, row) => !PlayableArea.Contains(column, row));
    }

    /// <summary>Forgets the chests, signs, and tile entities whose top-left tile matches.</summary>
    private static void RemoveRecords(Func<int, int, bool> matchesPosition)
    {
        for (int chestIndex = 0; chestIndex < Main.maxChests; chestIndex++)
        {
            Chest chest = Main.chest[chestIndex];
            if (chest != null && matchesPosition(chest.x, chest.y))
                Main.chest[chestIndex] = null;
        }

        for (int signIndex = 0; signIndex < Sign.maxSigns; signIndex++)
        {
            Sign sign = Main.sign[signIndex];
            if (sign != null && matchesPosition(sign.x, sign.y))
                Main.sign[signIndex] = null;
        }

        foreach (TileEntity tileEntity in TileEntity.ByPosition.Values.ToList())
        {
            if (!matchesPosition(tileEntity.Position.X, tileEntity.Position.Y))
                continue;

            TileEntity.ByID.Remove(tileEntity.ID);
            TileEntity.ByPosition.Remove(tileEntity.Position);
        }
    }

    private static void FillBorder(int leftBedrockTopRow, int rightBedrockTopRow)
    {
        ushort bedrockType = (ushort)ModContent.TileType<TerrariumBedrock>();
        ushort glassType = (ushort)ModContent.TileType<TerrariumGlass>();

        for (int column = 0; column < Main.maxTilesX; column++)
        {
            for (int row = 0; row < Main.maxTilesY; row++)
            {
                if (PlayableArea.Contains(column, row))
                {
                    row = PlayableArea.LastRow;
                    continue;
                }

                bool isFloor = row > PlayableArea.LastRow;
                bool isLowerLeftWall = column < PlayableArea.FirstColumn && row >= leftBedrockTopRow;
                bool isLowerRightWall = column > PlayableArea.LastColumn && row >= rightBedrockTopRow;

                Tile tile = Main.tile[column, row];
                tile.ClearEverything();
                tile.HasTile = true;
                tile.TileType = isFloor || isLowerLeftWall || isLowerRightWall ? bedrockType : glassType;
            }
        }
    }

    /// <summary>Updates the visible border and the tiles touching it, which drops anything left unsupported.</summary>
    private static void FrameBorder()
    {
        const int framedDepth = 3;
        int firstColumn = PlayableArea.FirstColumn - 2;
        int firstRow = PlayableArea.FirstRow - 2;
        int lastColumn = PlayableArea.LastColumn + 2;
        int lastRow = PlayableArea.LastRow + 2;

        WorldGen.RangeFrame(firstColumn, firstRow, PlayableArea.FirstColumn + framedDepth, lastRow);
        WorldGen.RangeFrame(PlayableArea.LastColumn - framedDepth, firstRow, lastColumn, lastRow);
        WorldGen.RangeFrame(firstColumn, firstRow, lastColumn, PlayableArea.FirstRow + framedDepth);
        WorldGen.RangeFrame(firstColumn, PlayableArea.LastRow - framedDepth, lastColumn, lastRow);
    }
}
