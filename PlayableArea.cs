using Microsoft.Xna.Framework;
using Terraria;

namespace TerrariumTerraria;

/// <summary>The tiles inside the enclosure. Every tile outside this area belongs to the border.</summary>
public static class PlayableArea
{
    // The camera shows nothing before pixel 656 or after (world size - 672).
    // That hides 41 tiles on the left and top, and 42 tiles on the right and bottom.
    // One further tile on each side is the visible border.
    private const int BorderThicknessLeftAndTop = 42;
    private const int BorderThicknessRightAndBottom = 43;

    private const int OpenSpotSearchDistance = 20;

    public static int FirstColumn => BorderThicknessLeftAndTop;
    public static int FirstRow => BorderThicknessLeftAndTop;
    public static int LastColumn => Main.maxTilesX - BorderThicknessRightAndBottom - 1;
    public static int LastRow => Main.maxTilesY - BorderThicknessRightAndBottom - 1;

    public static bool Contains(int column, int row)
    {
        return column >= FirstColumn && column <= LastColumn && row >= FirstRow && row <= LastRow;
    }

    /// <summary>Moves an entity's top-left position, in pixels, to the nearest one fully inside.</summary>
    public static Vector2 ClampPosition(Vector2 position, int width, int height)
    {
        float minimumX = FirstColumn * 16f;
        float minimumY = FirstRow * 16f;
        float maximumX = (LastColumn + 1) * 16f - width;
        float maximumY = (LastRow + 1) * 16f - height;
        return new Vector2(
            MathHelper.Clamp(position.X, minimumX, maximumX),
            MathHelper.Clamp(position.Y, minimumY, maximumY));
    }

    /// <summary>Moves an entity that is partly or fully outside to the nearest open spot inside.
    /// Leaves an entity that is already inside where it is.</summary>
    public static Vector2 MoveToOpenPosition(Vector2 position, int width, int height)
    {
        Vector2 positionInside = ClampPosition(position, width, height);
        return positionInside == position ? position : FindNearestOpenPosition(positionInside, width, height);
    }

    /// <summary>Returns the starting position itself if everything nearby is solid.</summary>
    private static Vector2 FindNearestOpenPosition(Vector2 startPosition, int width, int height)
    {
        Vector2 nearestPosition = startPosition;
        float nearestDistance = float.MaxValue;

        for (int columnOffset = -OpenSpotSearchDistance; columnOffset <= OpenSpotSearchDistance; columnOffset++)
        {
            for (int rowOffset = -OpenSpotSearchDistance; rowOffset <= OpenSpotSearchDistance; rowOffset++)
            {
                Vector2 offset = new Vector2(columnOffset, rowOffset) * 16f;
                Vector2 candidatePosition = ClampPosition(startPosition + offset, width, height);
                float distance = Vector2.Distance(startPosition, candidatePosition);
                if (distance < nearestDistance && !Collision.SolidCollision(candidatePosition, width, height))
                {
                    nearestPosition = candidatePosition;
                    nearestDistance = distance;
                }
            }
        }

        return nearestPosition;
    }
}
