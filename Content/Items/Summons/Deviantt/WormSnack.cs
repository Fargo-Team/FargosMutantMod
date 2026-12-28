using Fargowiltas.Common.Systems.Recipes;
using Fargowiltas.Content.Buffs;
using Fargowiltas.Content.Items.Misc;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.Items.Summons.Deviantt;

public class WormSnack : BaseSpawnBooster
{
    public override int BuffType => ModContent.BuffType<WormSnackBuff>();

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient<MonsterMash>(2)
            .AddIngredient(ItemID.DirtBlock, 50)
            .AddRecipeGroup(RecipeGroups.AnyFoodT2, 2)
            .AddTile(TileID.Anvils)
            .Register();
    }
}
public class WormSnackBuff : BaseSpawnBoosterBuff
{
    public WormSnackBuff() : base(() => Main.hardMode ? [NPCID.DiggerHead] : [NPCID.GiantWormHead], (player) => (player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight) && !player.ZoneSnow, 0.4f)
    {
    }
}