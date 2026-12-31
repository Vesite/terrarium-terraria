using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Achievements;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariumTerraria;

/// <summary>Keeps players inside the enclosure, including after teleports and with inverted gravity.</summary>
public sealed class PlayerContainmentSystem : ModSystem
{
    private const int ReachedTopOfWorldEvent = 11;

    public override void Load()
    {
        On_Player.BordersMovement += KeepPlayerInside;
    }

    private static void KeepPlayerInside(On_Player.orig_BordersMovement original, Player player)
    {
        if (EnclosedWorldSystem.IsEnclosed)
        {
            Vector2 positionInside = PlayableArea.ClampPosition(player.position, player.width, player.height);
            if (positionInside.X != player.position.X)
                player.velocity.X = 0f;
            if (positionInside.Y != player.position.Y)
                player.velocity.Y = 0f;
            player.position = positionInside;

            // The ceiling is one tile below the height that normally grants this achievement.
            if (player.position.Y <= PlayableArea.FirstRow * 16f + 1f)
                AchievementsHelper.HandleSpecialEvent(player, ReachedTopOfWorldEvent);
        }

        // The vanilla limits lie outside the enclosure, so the special-seed edge death cannot trigger.
        original(player);
    }
}

/// <summary>Moves enemies that would appear beyond the border to the nearest position inside.</summary>
public sealed class SpawnContainmentNPC : GlobalNPC
{
    public override void OnSpawn(NPC npc, IEntitySource source)
    {
        // The Wall of Flesh has to start behind the player and sweep in from the edge.
        if (!EnclosedWorldSystem.IsEnclosed || npc.type == NPCID.WallofFlesh)
            return;

        // Segments and minions stay with a parent that has already moved across the edge.
        if (source is EntitySource_Parent { Entity: NPC })
            return;

        npc.position = PlayableArea.ClampPosition(npc.position, npc.width, npc.height);
    }
}

/// <summary>Moves items that drop in or past the border, such as boss loot, to the nearest open spot inside.</summary>
public sealed class LootContainmentItem : GlobalItem
{
    public override void OnSpawn(Item item, IEntitySource source)
    {
        if (EnclosedWorldSystem.IsEnclosed)
            item.position = PlayableArea.MoveToOpenPosition(item.position, item.width, item.height);
    }
}
