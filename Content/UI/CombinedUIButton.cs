using Fargowiltas.Assets.Textures;
using Fargowiltas.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.UI;

namespace Fargowiltas.Content.UI;

public class CombinedUIButton : FargoUI
{
    public override int InterfaceIndex(List<GameInterfaceLayer> layers, int vanillaInventoryIndex) => vanillaInventoryIndex;
    public override string InterfaceLayerName => "Fargos: Combined UI Button";

    public UIImage Icon;
    public UIHoverTextImageButton IconHighlight;
    public UIImage IconFlash;
    public override void OnLoad()
    {
        FargoUIManager.Open<CombinedUIButton>();
    }
    public override void UpdateUI()
    {
        if (!Main.playerInventory || Main.LocalPlayer.chest != -1 || Main.LocalPlayer.talkNPC != -1)
        {
            combinedUIInterpolant = 0;
            FargoUIManager.Close<CombinedUIButton>();
        }
        else
            FargoUIManager.Open<CombinedUIButton>();
        
    }
    
    public const int x = 570;
    public const int y = 278;
    public override void OnActivate()
    {
        IconFlash = new UIImage(FargoMutantAssets.UI.SoulTogglerButton_MouseOverTexture);
        IconFlash.Left.Set(x, 0);
        IconFlash.Top.Set(y, 0);
        Append(IconFlash);

        Icon = new UIImage(FargoMutantAssets.UI.SoulTogglerButtonTexture);
        Icon.Left.Set(x, 0); //26
        Icon.Top.Set(y, 0); //300
        Icon.Height.Set(30, 0);
        Icon.Width.Set(30, 0);
        Append(Icon);

        IconHighlight = new UIHoverTextImageButton(FargoMutantAssets.UI.SoulTogglerButton_MouseOverTexture, Language.GetTextValue("Mods.Fargowiltas.UI.CombinedUIButton"));
        IconHighlight.Left.Set(0, 0);
        IconHighlight.Top.Set(0, 0);
        IconHighlight.SetVisibility(1f, 0);
        IconHighlight.OnMouseOver += IconHighlight_MouseOver;
        IconHighlight.OnLeftClick += IconHighlight_OnClick;
        Icon.Append(IconHighlight);

        base.OnActivate();
    }
    private void IconHighlight_MouseOver(UIMouseEvent evt, UIElement listeningElement)
    {
        
    }
    private void IconHighlight_OnClick(UIMouseEvent evt, UIElement listeningElement)
    {
        if (!Main.playerInventory || Main.LocalPlayer.chest != -1 || Main.LocalPlayer.talkNPC != -1)
        {
            return;
        }

        if (!FargoUIManager.IsOpen<CombinedUI>())
            FargoUIManager.Toggle<CombinedUI>();
        else
            CombinedUI.Closing = true;
        Main.LocalPlayer.FargoMutant().HasClickedWrench = true;
    }

    public float combinedUIInterpolant;
    public float arrowSizeInterpolant;
    public override void Draw(SpriteBatch spriteBatch)
    {
        if (Main.playerInventory)
        {
            //base.Draw(spriteBatch);


            Texture2D arrow = AssetReferences.Assets.Textures.UI.CombinedUIArrow.Asset.Value;

            Vector2 center = IconHighlight.GetDimensions().Center();
            float verticalOffset = 50;
            Rectangle frame = arrow.Frame();

            Vector2 startingPosition = center + Vector2.UnitY * (verticalOffset / 4);
            Vector2 idealPosition = center + Vector2.UnitY * (verticalOffset / 2);

            float height = FargoUIManager.Get<CombinedUI>().BackPanel.Height.Pixels;
            Vector2 position = Vector2.Lerp(startingPosition, idealPosition, arrowSizeInterpolant);
            if (combinedUIInterpolant > 0)
                position = Vector2.Lerp(idealPosition, center + Vector2.UnitY * (verticalOffset + height - 32), combinedUIInterpolant);

            if ((center.Distance(Main.MouseScreen) <= 80 || FargoUIManager.IsOpen<CombinedUI>()))
                arrowSizeInterpolant = MathHelper.Clamp(arrowSizeInterpolant += 0.08f, 0, 1);
            else
                arrowSizeInterpolant = MathHelper.Clamp(arrowSizeInterpolant -= 0.08f, 0, 1);

            if (FargoUIManager.IsOpen<CombinedUI>() && !CombinedUI.Closing)
                combinedUIInterpolant = MathHelper.Clamp(combinedUIInterpolant += 0.08f, 0, 1);
            else
                combinedUIInterpolant = MathHelper.Clamp(combinedUIInterpolant -= 0.08f, 0, 1);


            bool uiOpen = FargoUIManager.IsOpen<CombinedUI>();

            float rotation = (uiOpen && !CombinedUI.Closing)? MathHelper.ToRadians(180) : 0;

            Icon.Draw(spriteBatch);
            IconHighlight.Draw(spriteBatch);
            if (!Main.LocalPlayer.FargoMutant().HasClickedWrench && Main.GlobalTimeWrappedHourly % 1f < 0.5f)
            {
                IconFlash.Draw(spriteBatch);
            }

            spriteBatch.Draw(arrow, position, frame, Color.White * arrowSizeInterpolant, rotation, frame.Size() / 2f, 1 * arrowSizeInterpolant, SpriteEffects.None, 0);
        }

    }
}
