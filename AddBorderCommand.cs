using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariumTerraria;

/// <summary>Adds the border to a world that was made without it. The only way an existing world ever changes.</summary>
public sealed class AddBorderCommand : ModCommand
{
    private const string ConfirmationWord = "confirm";

    public override string Command => "addborder";
    public override CommandType Type => CommandType.Chat;
    public override string Usage => $"/{Command} {ConfirmationWord}";
    public override string Description => GetText("Description");

    public override void Action(CommandCaller caller, string input, string[] args)
    {
        if (Main.netMode != NetmodeID.SinglePlayer)
        {
            caller.Reply(GetText("SinglePlayerOnly"), Color.Orange);
            return;
        }

        if (EnclosedWorldSystem.HasBorder)
        {
            caller.Reply(GetText("AlreadyEnclosed"), Color.Orange);
            return;
        }

        if (args.Length != 1 || args[0].ToLowerInvariant() != ConfirmationWord)
        {
            caller.Reply(GetText("Warning"), Color.Orange);
            caller.Reply(GetText("HowToConfirm"), Color.Orange);
            return;
        }

        ModContent.GetInstance<EnclosedWorldSystem>().EncloseExistingWorld();
        caller.Reply(GetText("Done"), Color.LightGreen);
    }

    private string GetText(string key)
    {
        return Mod.GetLocalization($"Commands.AddBorder.{key}").Value;
    }
}
