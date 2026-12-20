using Fargowiltas.Common.Systems.Recipes;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.NPCs.AbominationnNPC.Vanity;

[AutoloadEquip(EquipType.Head)]
public class AbominationnMask : ModItem
{
    public override void SetStaticDefaults()
    {
        ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
    }
    public override void SetDefaults()
    {
        Item.width = 18;
        Item.height = 18;
        Item.rare = ItemRarityID.Blue;
        Item.vanity = true;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.Leather, 5)
            .AddIngredient(ItemID.Pumpkin, 10)
            .AddRecipeGroup(RecipeGroups.AnyGoldBar, 1)
            .AddTile(TileID.Loom)
            .Register();
    }
}