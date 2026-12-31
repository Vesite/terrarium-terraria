using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariumTerraria;

/// <summary>Lets fallen stars and shots that weapons drop from the sky fall through the border into the world.</summary>
public sealed class SkyProjectile : GlobalProjectile
{
    private bool isFallingThroughBorder;

    public override bool InstancePerEntity => true;

    public override bool AppliesToEntity(Projectile projectile, bool lateInstantiation)
    {
        return projectile.friendly || projectile.type == ProjectileID.FallingStar;
    }

    public override bool TileCollideStyle(Projectile projectile, ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
    {
        // The border stops everything fired from inside, so a shot this deep in the border started there.
        Point centerTile = projectile.Center.ToTileCoordinates();
        if (projectile.velocity.Y > 0f && BorderProtectionSystem.IsBorderTile(centerTile.X, centerTile.Y))
            isFallingThroughBorder = true;
        else if (isFallingThroughBorder)
            isFallingThroughBorder = IsTouchingBorder(projectile.Hitbox);

        return !isFallingThroughBorder;
    }

    private static bool IsTouchingBorder(Rectangle hitbox)
    {
        for (int column = hitbox.Left / 16; column <= hitbox.Right / 16; column++)
        {
            for (int row = hitbox.Top / 16; row <= hitbox.Bottom / 16; row++)
            {
                if (BorderProtectionSystem.IsBorderTile(column, row))
                    return true;
            }
        }

        return false;
    }
}
