using Microsoft.Xna.Framework;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariumTerraria;

/// <summary>Lets fallen stars start inside the border. The game skips a star that starts in a solid tile.</summary>
public sealed class FallenStarSystem : ModSystem
{
    public override void Load()
    {
        IL_WorldGen.UpdateWorld_Inner += AllowStarsInsideBorder;
    }

    private static void AllowStarsInsideBorder(ILContext context)
    {
        ILCursor cursor = new ILCursor(context);
        int starPositionIndex = 0;
        cursor.GotoNext(
            MoveType.After,
            instruction => instruction.MatchLdloc(out starPositionIndex),
            instruction => instruction.MatchLdcI4(16),
            instruction => instruction.MatchLdcI4(16),
            instruction => instruction.MatchCall<Collision>(nameof(Collision.SolidCollision)));
        cursor.Emit(OpCodes.Ldloc, starPositionIndex);
        cursor.EmitDelegate(IsStarBlocked);
    }

    private static bool IsStarBlocked(bool startsInSolidTile, Vector2 starPosition)
    {
        Point starTile = starPosition.ToTileCoordinates();
        return startsInSolidTile && !BorderProtectionSystem.IsBorderTile(starTile.X, starTile.Y);
    }
}
