using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.NPCs.MutantNPC.Vanity;

[AutoloadEquip(EquipType.Face)]
public class PolyphemicLens : ModItem
{
    public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
    {
        Player player = drawInfo.drawPlayer;

        int eyeFrame = (int)player.eyeHelper.CurrentEyeFrame;
        Rectangle rect = new(0, 8 * eyeFrame, 12, 8);

        int flip = drawInfo.playerEffect >= SpriteEffects.FlipVertically ? -1 : 1;
        Vector2 positionOffset = new(4 * player.direction, flip == -1? 15 : -4);
        positionOffset += Main.OffsetsPlayerHeadgear[player.bodyFrame.Y / player.bodyFrame.Height] * flip;
        SpriteEffects effects = drawInfo.playerEffect;

        if (flip == -1)
            effects |= SpriteEffects.FlipVertically;
        DrawData data = drawData with { position = drawData.position + positionOffset, sourceRect = rect, origin = rect.Size() / 2f, effect = effects};
        drawInfo.DrawDataCache.Add(data);
        return false;
    }
    public override void SetStaticDefaults()
    {
        ArmorIDs.Face.Sets.DrawInFaceFlowerLayer[Item.faceSlot] = true;
    }
    public override void SetDefaults()
    {
        Item.width = 18;
        Item.height = 18;
        Item.rare = ItemRarityID.Blue;
        Item.vanity = true;
        Item.accessory = true;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.Silk, 4)
            .AddIngredient(ItemID.Lens, 2)
            .AddTile(TileID.Loom)
            .Register();
    }
}
