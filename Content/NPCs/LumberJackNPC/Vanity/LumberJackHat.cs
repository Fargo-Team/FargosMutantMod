using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.NPCs.LumberJackNPC.Vanity;

[LegacyName("LumberHat", "LumberjackHat")]
[AutoloadEquip(EquipType.Head)]
public class LumberJackHat : ModItem
{
    public override void SetStaticDefaults()
    {
        ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
    }

    public override void SetDefaults()
    {
        Item.width = 18;
        Item.height = 18;
        Item.rare = ItemRarityID.Blue;
        Item.vanity = true;
    }
}