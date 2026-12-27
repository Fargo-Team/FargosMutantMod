using Fargowiltas.Content.NPCs.LumberJackNPC;
using Microsoft.Xna.Framework;
using System;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.Projectiles;

public class LumberJaxeProjectile : ModProjectile
{
    public override string Texture => "Fargowiltas/Content/Items/Weapons/LumberJaxe";
    public override void SetDefaults()
    {
        Projectile.width = 42;
        Projectile.height = 40;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.Melee;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 3000;
        Projectile.npcProj = true;
    }

    public override void AI()
    {
        if (Projectile.localAI[2] == 0) //try to find lumberjack once
        {
            Projectile.localAI[2] = 1;
            foreach (NPC n in Main.npc.Where(n => n.active && n.type == ModContent.NPCType<LumberJack>() && n.Distance(Projectile.Center) < 64))
            {
                Projectile.ai[2] = n.whoAmI;
                break;
            }
        }

        Projectile.rotation += 0.4f * Projectile.direction;
        if (Projectile.ai[0] == 0f)
        {
            Projectile.ai[1] += 1f;
            if (Projectile.ai[1] >= 30f)
            {
                Projectile.ai[0] = 1f;
                Projectile.ai[1] = 0f;
                Projectile.netUpdate = true;
            }
        }
        else
        {
            NPC owner = Main.npc[(int)Projectile.ai[2]];
            float returningSpeed = 9f;
            float projAccel = 0.4f;
            ref Vector2 vel = ref Projectile.velocity;
            float xDistance = owner.Center.X - Projectile.Center.X;
            float yDistance = owner.Center.Y - Projectile.Center.Y;
            float distance = (float)Math.Sqrt((double)(xDistance * xDistance + yDistance * yDistance));
            if (distance > 3000f)
            {
                Projectile.Kill();
            }
            distance = returningSpeed / distance;
            xDistance *= distance;
            yDistance *= distance;
            if (vel.X < xDistance)
            {
                vel.X += projAccel;
                if (vel.X < 0f && xDistance > 0f)
                    vel.X += projAccel;
            }
            else if (vel.X > xDistance)
            {
                vel.X -= projAccel;
                if (vel.X > 0f && xDistance < 0f)
                    vel.X -= projAccel;
            }
            if (vel.Y < yDistance)
            {
                vel.Y += projAccel;
                if (vel.Y < 0f && yDistance > 0f)
                    vel.Y += projAccel;
            }
            else if (vel.Y > yDistance)
            {
                vel.Y -= projAccel;
                if (vel.Y > 0f && yDistance < 0f)
                    vel.Y -= projAccel;
            }
            if (Projectile.Hitbox.Intersects(owner.Hitbox))
                Projectile.Kill();
        }
    }

    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        if (target.type == NPCID.MourningWood || target.type == NPCID.Everscream || target.type == NPCID.Splinterling)
        {
            modifiers.FinalDamage *= 10;
        }
    }
}