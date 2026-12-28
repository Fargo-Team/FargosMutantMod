using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.Items.Misc;

public class MonsterMash : ModItem
{
    public override void SetDefaults()
    {
        Item.rare = ItemRarityID.Blue;
        Item.value = Item.buyPrice(silver: 10);
        Item.maxStack = 9999;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.Gel, 12)
            .AddIngredient(ItemID.Vertebrae, 2)
            .AddTile(TileID.WorkBenches)
            .DisableDecraft()
            .Register();

        CreateRecipe()
            .AddIngredient(ItemID.Gel, 12)
            .AddIngredient(ItemID.RottenChunk, 2)
            .AddTile(TileID.WorkBenches)
            .DisableDecraft()
            .Register();
    }
}
