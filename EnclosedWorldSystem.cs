using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.WorldBuilding;

namespace TerrariumTerraria;

/// <summary>Remembers whether the current world was generated with an enclosure.</summary>
public sealed class EnclosedWorldSystem : ModSystem
{
    private const string EnclosureVersionKey = "EnclosureVersion";
    private const int CurrentEnclosureVersion = 1;

    // Zero means this world has no enclosure.
    private static int enclosureVersion;

    public static bool IsEnclosed => enclosureVersion > 0;

    /// <summary>False if the border was purged from the world while the mod was disabled.</summary>
    public static bool HasBorder => IsEnclosed && BorderProtectionSystem.IsBorderTile(0, 0);

    public override void ClearWorld()
    {
        enclosureVersion = 0;
    }

    public override void PostWorldGen()
    {
        enclosureVersion = CurrentEnclosureVersion;
        new EnclosureBuilder(Mod.Logger, isExistingWorld: false).Build();
    }

    /// <summary>Encloses the loaded world. Only for single player, because nothing is sent to other players.</summary>
    public void EncloseExistingWorld()
    {
        // Set first, so that anything dropped while building lands inside.
        enclosureVersion = CurrentEnclosureVersion;
        new EnclosureBuilder(Mod.Logger, isExistingWorld: true).Build();
        MoveEverythingInside();
    }

    private static void MoveEverythingInside()
    {
        Player player = Main.LocalPlayer;
        player.position = PlayableArea.MoveToOpenPosition(player.position, player.width, player.height);

        foreach (NPC npc in Main.ActiveNPCs)
        {
            // Enemies that pass through blocks may be outside, as in any enclosed world.
            if (!npc.noTileCollide)
                npc.position = PlayableArea.MoveToOpenPosition(npc.position, npc.width, npc.height);
        }

        foreach (Item item in Main.ActiveItems)
            item.position = PlayableArea.MoveToOpenPosition(item.position, item.width, item.height);
    }

    public override void ModifyHardmodeTasks(List<GenPass> list)
    {
        if (IsEnclosed)
            list.Add(new PassLegacy("Terrarium Border Walls", RemoveWallsBehindBorder));
    }

    /// <summary>Hardmode can grow infected cave walls one tile into the border on the Remix and Zenith seeds.</summary>
    private static void RemoveWallsBehindBorder(GenerationProgress progress, GameConfiguration configuration)
    {
        for (int column = 0; column < Main.maxTilesX; column++)
        {
            for (int row = 0; row < Main.maxTilesY; row++)
            {
                if (!PlayableArea.Contains(column, row))
                    Main.tile[column, row].WallType = WallID.None;
            }
        }
    }

    public override void SaveWorldData(TagCompound tag)
    {
        if (IsEnclosed)
            tag[EnclosureVersionKey] = enclosureVersion;
    }

    public override void LoadWorldData(TagCompound tag)
    {
        enclosureVersion = tag.GetInt(EnclosureVersionKey);
    }

    public override void NetSend(BinaryWriter writer)
    {
        writer.Write(enclosureVersion);
    }

    public override void NetReceive(BinaryReader reader)
    {
        enclosureVersion = reader.ReadInt32();
    }
}
