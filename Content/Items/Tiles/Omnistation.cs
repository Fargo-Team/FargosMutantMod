using Fargowiltas.Content.Items.Misc;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Fargowiltas.Content.Items.Tiles;

public abstract class BaseOmnistation : ModItem
{
    protected int bar;

    public BaseOmnistation(int bar)
    {
        this.bar = bar;
    }

    public override void SetDefaults()
    {
        Item.width = 20;
        Item.height = 20;
        Item.useTurn = true;
        Item.autoReuse = true;
        Item.useAnimation = 15;
        Item.useTime = 10;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.rare = ItemRarityID.LightRed;
        Item.value = Item.buyPrice(gold: 50);
        Item.createTile = ModContent.TileType<OmnistationSheet>();
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient<GizmoParts>(5)
            .AddIngredient(bar, 10)
            .AddIngredient(ModContent.ItemType<Semistation>())
            .AddIngredient(ItemID.GardenGnome, 3)
            .AddIngredient(ItemID.CatBast, 3)
            .AddIngredient(ItemID.LadyBug, 3)
            .AddTile(TileID.MythrilAnvil)
            .Register();
    }
}

public class Omnistation : BaseOmnistation
{
    public Omnistation() : base(ItemID.AdamantiteBar) { }
}

public class Omnistation2 : BaseOmnistation
{
    public Omnistation2() : base(ItemID.TitaniumBar) { }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.createTile = ModContent.TileType<OmnistationSheet2>();
    }
}

public class OmnistationSheet : ModTile
{
    public virtual Color color => new(221, 85, 125);

    private static Asset<Texture2D> _glowTexture;

    public override void Load()
    {
        if (!Main.dedServ)
            _glowTexture = ModContent.Request<Texture2D>(Texture + "_Glow");
    }

    public override void SetStaticDefaults()
    {
        Main.tileLighted[Type] = true;
        Main.tileFrameImportant[Type] = true;

        TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
        TileObjectData.newTile.Height = 4;
        TileObjectData.newTile.CoordinateHeights = [16, 16, 16, 16];
        TileObjectData.newTile.DrawYOffset = 2;
        TileObjectData.addTile(Type);

        LocalizedText name = CreateMapEntryName();
        AddMapEntry(color, name);

        AnimationFrameHeight = 72;
    }

    public override void AnimateTile(ref int frame, ref int frameCounter)
    {
        if (++frameCounter >= 6)
        {
            frameCounter = 0;

            if (++frame >= 42)
                frame = 0;
        }
    }

    public override bool CanDrop(int i, int j) => false;

    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
    {
        r = 1f;
        g = 1f;
        b = 1f;
    }

    public override void NearbyEffects(int i, int j, bool closer)
    {
        if (!closer)
        {
            if (Main.LocalPlayer.active && !Main.LocalPlayer.dead && !Main.LocalPlayer.ghost)
                Main.LocalPlayer.AddBuff(ModContent.BuffType<Buffs.Omnistation>(), 30);
        }
    }

    public override void PostDraw(int i, int j, SpriteBatch sb)
    {
        Tile tile = Main.tile[i, j];
        int num156 = TextureAssets.Tile[Type].Value.Height / 42; //ypos of lower right corner of sprite to draw
        int y3 = num156 * Main.tileFrame[Type]; //ypos of upper left corner of sprite to draw
        Rectangle rectangle = new(tile.TileFrameX, tile.TileFrameY + y3, 16, 16);
        Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);

        TileObjectData data = TileObjectData.GetTileData(tile);

        Vector2 position = new Vector2(i * 16 + data.DrawXOffset, j * 16 + data.DrawYOffset) - Main.screenPosition + zero;
        sb.Draw(_glowTexture.Value, position, rectangle, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
    }
}

public class OmnistationSheet2 : OmnistationSheet 
{ 
    public override Color color => new(102, 116, 130);

    private static Asset<Texture2D> _glowTexture;

    public override void Load()
    {
        if (!Main.dedServ)
            _glowTexture = ModContent.Request<Texture2D>(Texture + "_Glow");
    }

    public override void PostDraw(int i, int j, SpriteBatch sb)
    {
        Tile tile = Main.tile[i, j];
        int num156 = TextureAssets.Tile[Type].Value.Height / 42; //ypos of lower right corner of sprite to draw
        int y3 = num156 * Main.tileFrame[Type]; //ypos of upper left corner of sprite to draw
        Rectangle rectangle = new(tile.TileFrameX, tile.TileFrameY + y3, 16, 16);
        Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);

        TileObjectData data = TileObjectData.GetTileData(tile);

        Vector2 position = new Vector2(i * 16 + data.DrawXOffset, j * 16 + data.DrawYOffset) - Main.screenPosition + zero;
        sb.Draw(_glowTexture.Value, position, rectangle, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
    }
}