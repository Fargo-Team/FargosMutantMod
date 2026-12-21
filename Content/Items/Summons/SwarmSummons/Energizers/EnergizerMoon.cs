using Fargowiltas.Content.Items.Tiles;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.Items.Summons.SwarmSummons.Energizers;

public class EnergizerMoon : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 20;
        Item.height = 20;
        Item.maxStack = Terraria.Item.CommonMaxStack;
        Item.rare = ItemRarityID.Blue;
        Item.value = 1000000;
    }
    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.MoonLordTrophy)
            .AddIngredient(ItemID.FragmentSolar, 40)
            .AddIngredient(ItemID.FragmentVortex, 40)
            .AddIngredient(ItemID.FragmentNebula, 40)
            .AddIngredient(ItemID.FragmentStardust, 40)
            .AddIngredient(ItemID.LunarOre, 200)
            .AddTile<LuminiteOmniforgeTile>()
            .DisableDecraft()
            .Register();
    }
}