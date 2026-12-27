using Fargowiltas.Content.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.Items.Summons.Deviantt;

public class PirateFlag : BaseSpawnBooster
{
    public override int BuffType => ModContent.BuffType<PirateFlagBuff>();
}
public class PirateFlagBuff : BaseSpawnBoosterBuff
{
    public PirateFlagBuff() : base(() => [NPCID.PirateCaptain], (player) => Main.invasionType == InvasionID.PirateInvasion && (player.position.X > Main.invasionX * 16.0 - 3000 && player.position.X < Main.invasionX * 16.0 + 3000 || Main.invasionProgressNearInvasion), 1f, true)
    {
    }
}