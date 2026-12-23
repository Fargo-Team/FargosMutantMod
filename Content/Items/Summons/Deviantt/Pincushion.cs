using Fargowiltas.Content.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.Items.Summons.Deviantt;

public class Pincushion : BaseSpawnBooster
{
    public override int BuffType => ModContent.BuffType<PincushionBuff>();
}
public class PincushionBuff : BaseSpawnBoosterBuff
{
    public PincushionBuff() : base(() => [NPCID.Nailhead], (player) => Main.eclipse && NPC.downedPlantBoss && (player.ZoneOverworldHeight || (Main.remixWorld && player.ZoneRockLayerHeight)), 1f)
    {
    }
}