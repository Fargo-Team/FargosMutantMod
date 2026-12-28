using Fargowiltas.Content.Buffs;
using Fargowiltas.Content.Items.Misc;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.Items.Summons.Deviantt;

public class GoblinScrap : BaseSpawnBooster
{
    public override int BuffType => ModContent.BuffType<GoblinScrapBuff>();

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient<MonsterMash>(2)
            .AddIngredient(ItemID.Hay, 20) //do not fucking askkkkkkkk
            .AddIngredient(ItemID.ClayBlock, 20)
            .AddTile(TileID.Furnaces)
            .Register();
    }
}
public class GoblinScrapBuff : BaseSpawnBoosterBuff
{
    public GoblinScrapBuff() : base(() => [NPCID.GoblinScout], (player) => player.ZoneOverworldHeight && !player.ZoneGraveyard && ((Math.Abs(player.Center.X / 16f - Main.spawnTileX) > Main.maxTilesX / 3) || Main.remixWorld), 0.2f)
    {
    }
}