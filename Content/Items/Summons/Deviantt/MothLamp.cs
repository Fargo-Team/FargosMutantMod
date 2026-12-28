using Fargowiltas.Content.Buffs;
using Fargowiltas.Content.Items.Misc;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.Items.Summons.Deviantt;

public class MothLamp : BaseSpawnBooster
{
    public override int BuffType => ModContent.BuffType<MothLampBuff>();

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient<MonsterMash>(2)
            .AddIngredient(ItemID.Torch, 3)
            .AddIngredient(ItemID.Silk, 10)
            .AddIngredient(ItemID.Vine, 6)
            .AddIngredient(ItemID.SoulofFlight, 6)
            .AddTile(TileID.MythrilAnvil)
            .Register();
    }
}
public class MothLampBuff : BaseSpawnBoosterBuff
{
    public MothLampBuff() : base(() => [NPCID.Moth], (player) => player.ZoneJungle && !player.ZoneLihzhardTemple && !player.ZoneCrimson && !player.ZoneCorrupt && Main.hardMode && (player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight), 0.08f)
    {
    }
}