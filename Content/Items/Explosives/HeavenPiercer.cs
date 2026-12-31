using Fargowiltas.Common.Configs;
using Fargowiltas.Content.Items.Misc;
using Fargowiltas.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.Items.Explosives;

public class HeavenPiercer : ModItem
{
    public override bool IsLoadingEnabled(Mod mod) => FargoServerConfig.Instance.InstantItems;

    public override void SetDefaults()
    {
        Item.width = 72;
        Item.height = 126;
        Item.rare = ItemRarityID.Pink;
        Item.value = Item.sellPrice(gold: 30);
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.useTime = 10;
        Item.useAnimation = 10;
        Item.autoReuse = true;
        Item.noMelee = true;
        Item.noUseGraphic = true;
        Item.shoot = ModContent.ProjectileType<HeavenPiercerProj>();
        Item.shootSpeed = 1f;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.HallowedBar, 20)
            .AddIngredient(ItemID.TitaniumBar, 10)
            .AddIngredient(ItemID.SoulofFlight, 10)
            .AddIngredient<GizmoParts>(5)
            .AddTile(TileID.MythrilAnvil)
            .Register();

        CreateRecipe()
             .AddIngredient(ItemID.HallowedBar, 20)
             .AddIngredient(ItemID.AdamantiteBar, 10)
             .AddIngredient(ItemID.SoulofFlight, 10)
             .AddIngredient<GizmoParts>(5)
             .AddTile(TileID.MythrilAnvil)
             .Register();
    }

    public override bool CanUseItem(Player player)
    {
        return !player.noBuilding && player.ownedProjectileCounts[ModContent.ProjectileType<HeavenPiercerProj>()] == 0;
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, type, 0, 0f, player.whoAmI, ai2: velocity.ToRotation());
        return false;
    }
}
