using Fargowiltas.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.Items.Summons.Abom;

public class PillarSummon : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 3;
        ItemID.Sets.SortingPriorityBossSpawns[Type] = 18; // Places it right before Celestial Sigil
    }

    public override void SetDefaults()
    {
        Item.width = 20;
        Item.height = 20;
        Item.maxStack = 9999;
        Item.value = Item.sellPrice(0, 0, 2);
        Item.rare = ItemRarityID.Cyan;
        Item.useAnimation = 30;
        Item.useTime = 30;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.consumable = true;
        Item.shoot = ModContent.ProjectileType<SpawnProj>();
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        if (Main.netMode == NetmodeID.SinglePlayer)
            WorldGen.TriggerLunarApocalypse();
        else
        {
            ModPacket packet = Mod.GetPacket();
            packet.Write((byte)Fargowiltas.PacketID.TriggerLunarApocalypse);
            packet.Send();
        }
        SoundEngine.PlaySound(SoundID.Roar, player.position);

        return false;
    }
}