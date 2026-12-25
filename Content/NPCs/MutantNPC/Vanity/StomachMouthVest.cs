using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using rail;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.NPCs.MutantNPC.Vanity;

[AutoloadEquip(EquipType.Front)]
public class StomachMouthVest : ModItem
{
    public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
    {
        drawInfo.DrawDataCache.Add(drawData with { color = Color.Transparent });
        return false;
    }
    public static Asset<Texture2D> Mouth;
    public override void Load()
    {   
        if (!Main.dedServ)
        {
            Mouth = ModContent.Request<Texture2D>("Fargowiltas/Content/NPCs/MutantNPC/Vanity/StomachMouthVest_Front", AssetRequestMode.ImmediateLoad);
        }
        On_PlayerDrawLayers.DrawPlayer_12_Skin_Composite += DrawUnderArms;
        On_PlayerDrawLayers.DrawPlayer_17_TorsoComposite += DrawOverBody;
    }

    private void DrawOverBody(On_PlayerDrawLayers.orig_DrawPlayer_17_TorsoComposite orig, ref PlayerDrawSet drawInfo)
    {   
        orig(ref drawInfo);
        Player player = drawInfo.drawPlayer;

        int id = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Front);
        if (player.front == id)
            DrawStomachMouth(player, drawInfo);
    }

    private void DrawUnderArms(On_PlayerDrawLayers.orig_DrawPlayer_12_Skin_Composite orig, ref PlayerDrawSet drawInfo)
    {
        Player player = drawInfo.drawPlayer;

        int id = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Front);
        if (player.front == id)
            DrawStomachMouth(player, drawInfo);
        orig(ref drawInfo);
    }

    void DrawStomachMouth(Player player, PlayerDrawSet drawInfo)
    {
        Texture2D texture = Mouth.Value;

        Vector2 variableThatLooksUglyAsShit = new Vector2((int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawInfo.drawPlayer.bodyFrame.Width / 2) + (float)(drawInfo.drawPlayer.width / 2)), (int)(drawInfo.Position.Y - Main.screenPosition.Y + (float)drawInfo.drawPlayer.height - (float)drawInfo.drawPlayer.bodyFrame.Height + 4f)) + drawInfo.drawPlayer.bodyPosition + new Vector2(drawInfo.drawPlayer.bodyFrame.Width / 2, drawInfo.drawPlayer.bodyFrame.Height / 2);
        variableThatLooksUglyAsShit.Y += drawInfo.torsoOffset;

        Color color = player.GetImmuneAlphaPure(drawInfo.colorArmorBody, drawInfo.shadow);
        DrawData data = new(texture, variableThatLooksUglyAsShit, player.bodyFrame, color, player.bodyRotation, player.bodyFrame.Size() / 2f, 1, drawInfo.playerEffect, 0)
        {
            shader = player.cFront
        };
        drawInfo.DrawDataCache.Add(data);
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
            .AddIngredient(ItemID.Silk, 8)
            .AddIngredient(ItemID.RedDye)
            .AddTile(TileID.Loom)
            .Register();
    }
}
