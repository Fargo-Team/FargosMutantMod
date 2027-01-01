using Fargowiltas.Assets.Textures;
using Fargowiltas.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.UI;

namespace Fargowiltas.Content.UI;

public class CombinedUI : FargoUI
{
    public override int InterfaceIndex(List<GameInterfaceLayer> layers, int vanillaInventoryIndex) => vanillaInventoryIndex;
    public override string InterfaceLayerName => "Fargos: Combined UI";

    public override bool MenuToggleSound => true;

    /// <summary>
    /// Adds a UI element to the Combined UI Menu.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="icon">The asset key</param>
    /// <param name="text">The text value to be used on hovering your UI</param>
    /// <param name="priority">Where your UI is positioned in the list. Lower priority is further up the list</param>
    public static void AddUI<T>(string icon, LocalizedText text, float priority) where T : FargoUI
    {
        AddUI(FargoUIManager.Get<T>(), icon, text, priority);
    }
    public static void AddUI(FargoUI ui, string icon, LocalizedText text, float priority)
    {
        if (List.Any(e => e.UI == ui))
            return;
        var element = new CombinedUIElement(icon, text, ui, priority);
        List.Add(element);
    }

    public UIPanel BackPanel;

    public static Vector2 CenterRight
    {
        get
        {
            var dims = FargoUIManager.Get<CombinedUI>().BackPanel.GetDimensions();
            return new Vector2(dims.X + dims.Width + 6, dims.Y + dims.Height / 2);
        }
    }

    public static List<CombinedUIElement> List = [];
    public static int ListElements => List.Count;

    public static bool Closing;
    public override void OnLoad()
    {
        //FargoUIManager.Open<CombinedUI>();
    }

    public static float openingInterpolant;
    public override void UpdateUI()
    {
        if (!Main.playerInventory || Main.LocalPlayer.chest != -1 || Main.LocalPlayer.talkNPC != -1)
        {
            //RemoveAllChildren();
            //OnInitialize();
            FargoUIManager.Close<CombinedUI>();
            Closing = false; // skip closing animation
        }

        if (FargoUIManager.IsOpen<CombinedUI>() && !Closing)
            openingInterpolant = MathHelper.Clamp(openingInterpolant += 0.08f, 0, 1);
        
        if (Closing && FargoUIManager.IsOpen<CombinedUI>())
        {
            openingInterpolant = MathHelper.Clamp(openingInterpolant -= 0.08f, 0, 1);
            if (openingInterpolant <= 0)
            {
                Closing = false;
                FargoUIManager.Close<CombinedUI>();
            }
        }

        if (!Closing && !FargoUIManager.IsOpen<CombinedUI>())
            openingInterpolant = 0;
    }
    public override void OnInitialize()
    {
        // placement
        int x = CombinedUIButton.x;
        int y = CombinedUIButton.y;

        int width = 50;
        int wrenchHalfWidth = 15;

        int spacing = 6;
        int elementHeight = 40;
        int elementWidth = width - 2 * 6;

        int height = spacing + (elementHeight + spacing) * ListElements;

        Vector2 offset = new(x - 40 + wrenchHalfWidth * 2f, y + 30);

        // back panel

        BackPanel = new UIPanel();
        BackPanel.Left.Set(offset.X, 0f);
        BackPanel.Top.Set(offset.Y, 0);
        BackPanel.Width.Set(width, 0);
        BackPanel.Height.Set(height, 0);
        BackPanel.PaddingLeft = BackPanel.PaddingRight = BackPanel.PaddingTop = BackPanel.PaddingBottom = 0;
        BackPanel.BackgroundColor *= 0;
        BackPanel.BorderColor *= 0;

        Append(BackPanel);
        // append elements

        // top left
        int elX = spacing;
        int elY = spacing;

        List.Sort((x, y) => x.Priority.CompareTo(y.Priority));

        for (int i = 0; i < ListElements; i++)
        {
            var button = List[i];
            button.Left.Set(elX, 0);
            button.Top.Set(elY, 0);
            button.Width.Set(elementWidth, 0);
            button.Height.Set(elementHeight, 0);

            button.OnLeftClick += Button_OnLeftClick;
            BackPanel.Append(button);

            elY += elementHeight + spacing;
        }
    }
    private static void Button_OnLeftClick(UIMouseEvent evt, UIElement listeningElement)
    {
        if (listeningElement is CombinedUIElement element)
        {
            ToggleUI(element.UI);
        }
    }
    public static void ToggleUI(FargoUI ui)
    {
        if (FargoUIManager.IsOpen(ui))
        {
            FargoUIManager.Close(ui);
        }
        else
        {
            Main.playerInventory = true;
            FargoUIManager.Open<CombinedUI>();

            for (int i = 0; i < ListElements; i++)
            {
                if (List[i].UI != ui)
                    FargoUIManager.Close(List[i].UI);
            }

            FargoUIManager.Open(ui);
        }
    }
    public static void ToggleUI<T>() where T : FargoUI
    {
        ToggleUI(FargoUIManager.Get<T>());
    }
    public override void OnActivate()
    {
        base.OnActivate();
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        base.Draw(spriteBatch);
        BackPanel.Draw(spriteBatch);
    }
}

public class CombinedUIElement : UIElement
{
    public UIPanel Panel;
    public string Text;
    public FargoUI UI;
    public string Icon;
    public float Priority;

    public bool Selected;

    public CombinedUIElement(string icon, LocalizedText text, FargoUI ui, float priority)
    {
        Text = text.Value;
        UI = ui;
        Priority = priority;
        Icon = icon;
    }

    public float panelSize;
    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);

        CalculatedStyle dimensions = GetDimensions();
        Asset<Texture2D> Texture = AssetReferences.Assets.Textures.UI.FargoPanelBackground.Asset;
        Asset<Texture2D> outline = AssetReferences.Assets.Textures.UI.FargoPanelBorder.Asset;

        Vector2 combinedUIPosition = new(CombinedUIButton.x - 4, CombinedUIButton.y);

        Color color = Color.White * CombinedUI.openingInterpolant;
        Vector2 iconPosition = Vector2.Lerp(combinedUIPosition + new Vector2(19, 15), dimensions.Center(), CombinedUI.openingInterpolant);
        Rectangle panelFrame = Texture.Value.Frame();
        float scale = MathHelper.Lerp(1.15f, 1.3f, panelSize);

        spriteBatch.Draw(Texture.Value, iconPosition, panelFrame, color, 0, panelFrame.Size() / 2f, scale * CombinedUI.openingInterpolant, SpriteEffects.None, 0);
        spriteBatch.Draw(outline.Value, iconPosition, panelFrame, color, 0, panelFrame.Size() / 2f, scale * CombinedUI.openingInterpolant, SpriteEffects.None, 0);

        Texture2D icon = ModContent.Request<Texture2D>(Icon, AssetRequestMode.ImmediateLoad).Value;
        Texture2D iconGlow = ModContent.Request<Texture2D>(Icon + "_Glow", AssetRequestMode.ImmediateLoad).Value;
        Rectangle frame = icon.Frame();

        spriteBatch.Draw(icon, iconPosition, frame, color, 0, frame.Size() / 2f, 1 * CombinedUI.openingInterpolant, SpriteEffects.None, 0);

        if (ContainsPoint(Main.MouseScreen))
        {   
            if (!Selected)
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                Selected = true;
            }
            panelSize = MathHelper.Clamp(panelSize += 0.08f, 0, 1);
            Main.instance.MouseTextHackZoom(Language.GetTextValue(Text));
            spriteBatch.Draw(iconGlow, iconPosition, frame, color, 0, frame.Size() / 2f, 1 * CombinedUI.openingInterpolant, SpriteEffects.None, 0);
        }
        else
        {
            Selected = false;
            panelSize = MathHelper.Clamp(panelSize -= 0.08f, 0, 1);
        }
    }
    public override void Update(GameTime gameTime)
    {
        if (ContainsPoint(Main.MouseScreen))
        {
            Main.LocalPlayer.mouseInterface = true;
        }
    }
    public override void LeftClick(UIMouseEvent evt)
    {
        base.LeftClick(evt);
        //Selected = !Selected;
    }
}
