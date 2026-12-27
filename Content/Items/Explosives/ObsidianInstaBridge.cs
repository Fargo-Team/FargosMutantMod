using Fargowiltas.Common;
using Fargowiltas.Common.Configs;
using Fargowiltas.Common.Systems;
using Fargowiltas.Content.Items.Misc;
using Fargowiltas.Content.Items.Tiles;
using Fargowiltas.Content.Projectiles.Explosives;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.Items.Explosives;

public class ObsidianInstaBridge : ModItem
{
    public override bool IsLoadingEnabled(Mod mod)
    {
        return FargoServerConfig.Instance.InstantItems;
    }

    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 10;
    }

    public override void SetDefaults()
    {
        Item.width = 10;
        Item.height = 32;
        Item.maxStack = 9999;
        Item.consumable = true;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.rare = ItemRarityID.Orange;
        Item.UseSound = SoundID.Item1;
        Item.useAnimation = 20;
        Item.useTime = 20;
        Item.value = Item.buyPrice(0, 0, 3);
        Item.noUseGraphic = true;
        Item.noMelee = true;
        Item.shoot = ModContent.ProjectileType<ObsInstabridgeProj>();
    }

    public override bool CanUseItem(Player player)
    {
        if (player.HasBuff(BuffID.NoBuilding))
            return false;
        if (SubworldHelper.AnySubworld())
            return false;
        return base.CanUseItem(player);
    }

    public override void HoldItem(Player player)
    {
        if (player.whoAmI == Main.myPlayer)
        {
            Vector2 mouse = Main.MouseWorld;
            int side = Math.Sign(mouse.X - player.Center.X);
            InstaVisual.DrawOrigin origin = side > 0 ? InstaVisual.DrawOrigin.Left : InstaVisual.DrawOrigin.Right;
            InstaVisual.DrawInstaVisual(player, mouse, new(2000, 1), origin);
        }
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        Vector2 mouse = Main.MouseWorld;

        Projectile.NewProjectile(player.GetSource_ItemUse(source.Item), mouse, Vector2.Zero, type, 0, 0, player.whoAmI);

        return false;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient<GizmoParts>(5)
            .AddIngredient(ItemID.ObsidianPlatform, 2000)
            .AddIngredient(ItemID.FallenStar, 4)
            .AddTile(TileID.WorkBenches)
            .Register();
    }
}
public class ObsInstabridgeProj : ModProjectile
{
    public override string Texture => "Fargowiltas/Content/Items/Explosives/ObsidianInstaBridge";
    public override void SetDefaults()
    {
        Projectile.width = 20;
        Projectile.height = 36;
        Projectile.aiStyle = ProjAIStyleID.Explosive;
        Projectile.friendly = true;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 1;
    }

    public override bool? CanDamage()
    {
        return false;
    }

    public override void OnKill(int timeLeft)
    {

        Vector2 position = Projectile.Center;
        SoundEngine.PlaySound(SoundID.Item14, position);

        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            return;
        }

        // All the way across
        int length = Main.maxTilesX + 200;
        bool goLeft = Projectile.Center.X < Main.player[Projectile.owner].Center.X;
        int min = 0;
        int max = length;

        for (int x = min; x < max; x++)
        {
            int xPos = goLeft ? -x : x;
            int xPosition = (int)(xPos + position.X / 16.0f);
            int yPosition = (int)(position.Y / 16.0f);

            if (xPosition < 0 || xPosition >= Main.maxTilesX || yPosition < 0 || yPosition >= Main.maxTilesY)
                continue;

            Tile tile = Main.tile[xPosition, yPosition];

            if (tile == null)
            {
                continue;
            }

            if (FargoUtils.InstasCanDeleteTile(tile.TileType))
            {
                FargoGlobalTile.ClearEverything(xPosition, yPosition, false, true);
            }
            else if (x > min && tile.HasTile && Main.tileSolid[tile.TileType])
            {
                if (Projectile.owner == Main.myPlayer) //refund platforms if less than used to craft were placed
                {
                    int count = 2000 - x;
                    if (count > 0)
                        Item.NewItem(Item.GetSource_NaturalSpawn(), Main.player[Projectile.owner].Hitbox, ItemID.ObsidianPlatform, count);
                }
                break;
            }

            // Spawn platforms
            WorldGen.PlaceTile(xPosition, yPosition, TileID.Platforms, false, false, -1, 13);
            NetMessage.SendTileSquare(-1, xPosition, yPosition, 1);
        }

        //int xx = goLeft ? -min - max : min;
        //NetMessage.SendTileSquare(-1, (int)(xx + position.X / 16.0f), (int)(position.Y / 16.0f), max - min + 1, 1);

    }
}