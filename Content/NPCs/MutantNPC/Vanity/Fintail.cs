using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.NPCs.MutantNPC.Vanity;

[AutoloadEquip(EquipType.Back)]
public class Fintail : ModItem
{
    public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
    {
        Player player = drawInfo.drawPlayer;
        player.TryGetModPlayer<FintailPlayer>(out var p);

        if (!Main.gamePaused && drawInfo.shadow == 0)
        {
            if ((player.velocity.X != 0 || player.velocity.Y != 0))
            {
                ++p.tailFrameCounter;
                if (p.tailFrameCounter >= 5)
                {
                    p.tailFrameCounter = 0;
                    p.tailFrame++;
                    if (player.velocity.Y != 0)
                    {
                        if (p.tailFrame >= 4)
                            p.tailFrame = 4;
                    }


                    if (p.tailFrame >= 5)
                        p.tailFrame = 0;
                }
            }
            else
            {
                p.tailFrame = 0;
            }
        }

        Rectangle rect = new(0, 30 * p.tailFrame, 70, 30);
        Vector2 origin = rect.Size() / 2f;

        int flip = drawInfo.playerEffect >= SpriteEffects.FlipVertically ? -1 : 1;
        Vector2 positionOffset = new(0, 10 * flip);
        SpriteEffects effects = player.direction == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        if (flip == -1)
            effects |= SpriteEffects.FlipVertically;
        DrawData data = drawData with { position = drawData.position + positionOffset, sourceRect = rect, origin = origin, effect = effects};
        drawInfo.DrawDataCache.Add(data);
        return false;
    }
    public override void SetStaticDefaults()
    {
        ArmorIDs.Back.Sets.DrawInTailLayer[Item.backSlot] = true;
    }
    public override void SetDefaults()
    {
        Item.width = 18;
        Item.height = 18;
        Item.vanity = true;
        Item.rare = ItemRarityID.Blue;
        Item.accessory = true;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.Silk, 6)
            .AddIngredient(ItemID.CyanDye)
            .AddTile(TileID.Loom)
            .Register();
    }
}

public class FintailPlayer : ModPlayer
{
    public int tailFrame, tailFrameCounter;
    public override void UpdateDead()
    {
        tailFrame = 0;
        tailFrameCounter = 0;
    }
}
