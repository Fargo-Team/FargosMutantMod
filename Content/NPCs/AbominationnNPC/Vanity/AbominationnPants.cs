using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.NPCs.AbominationnNPC.Vanity;

[AutoloadEquip(EquipType.Legs)]
public class AbominationnPants : ModItem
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

            .AddIngredient(ItemID.Silk, 10)
            .AddIngredient(ItemID.BlackDye)
            .AddTile(TileID.Loom)
            .Register();
    }
}
