using Fargowiltas.Common.Systems.Recipes;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.NPCs.AbominationnNPC.Vanity;

[AutoloadEquip(EquipType.Body)]
public class AbominationnBody : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 18;
        Item.height = 18;
        Item.vanity = true;
        Item.rare = ItemRarityID.Blue;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.Silk, 15)
            .AddIngredient(ItemID.BlackDye)
            .AddRecipeGroup(RecipeGroups.AnyGoldBar, 5)
            .AddTile(TileID.Loom)
            .Register();
    }
}
