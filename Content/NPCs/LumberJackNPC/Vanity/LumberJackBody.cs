using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.NPCs.LumberJackNPC.Vanity;

[LegacyName("LumberjackBody")]
[AutoloadEquip(EquipType.Body)]
public class LumberJackBody : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 18;
        Item.height = 18;
        Item.vanity = true;
        Item.rare = ItemRarityID.Blue;
    }
}
