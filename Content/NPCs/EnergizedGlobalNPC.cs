using Fargowiltas.Common.Systems.Collections;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static Fargowiltas.Core.LocalizationReferences.Mods;

namespace Fargowiltas.Content.NPCs;

public class EnergizedGlobalNPC : GlobalNPC
{
    public override bool InstancePerEntity => true;
    public bool SwarmActive(NPC npc) => npc.GetGlobalNPC<FargoGlobalNPC>().SwarmActive;
    public bool SwarmHealth = false;

    internal static int[] Bosses = [
        NPCID.KingSlime,
        NPCID.EyeofCthulhu,
        //NPCID.EaterofWorldsHead,
        NPCID.BrainofCthulhu,
        NPCID.QueenBee,
        NPCID.SkeletronHead,
        NPCID.QueenSlimeBoss,
        NPCID.TheDestroyer,
        NPCID.SkeletronPrime,
        NPCID.Retinazer,
        NPCID.Spazmatism,
        NPCID.Plantera,
        NPCID.Golem,
        NPCID.DukeFishron,
        NPCID.HallowBoss,
        NPCID.CultistBoss,
        NPCID.MoonLordCore,
        NPCID.MartianSaucerCore,
        NPCID.Pumpking,
        NPCID.IceQueen,
        NPCID.DD2Betsy,
        NPCID.DD2OgreT3,
        NPCID.IceGolem,
        NPCID.SandElemental,
        NPCID.Paladin,
        NPCID.Everscream,
        NPCID.MourningWood,
        NPCID.SantaNK1,
        NPCID.HeadlessHorseman,
        NPCID.PirateShip
    ];

    public override void SetDefaults(NPC npc)
    {
        int maxHealth = 180000;
        float HMmult = 2.5f;
        bool validBoss = true;
        if (Fargowiltas.SwarmSetDefaults)
        {
            switch (npc.type)
            {
                case NPCID.KingSlime:
                    maxHealth = (int)(maxHealth * 0.8f);
                    break;

                case NPCID.EyeofCthulhu:
                    break;

                case NPCID.EaterofWorldsHead:
                    maxHealth /= 16;
                    break;

                case NPCID.BrainofCthulhu:
                    maxHealth = (int)(maxHealth / 2.5f);
                    Fargowiltas.SwarmSpeedReduction = 1;
                    break;

                case NPCID.DD2DarkMageT1:
                    maxHealth = (int)(maxHealth / 1.5f);
                    break;

                case NPCID.Deerclops:
                    maxHealth = (int)(maxHealth * 0.7f);
                    Fargowiltas.SwarmSpeedReduction = 1;
                    break;

                case NPCID.QueenBee:
                    maxHealth = (int)(maxHealth * 0.7f);
                    Fargowiltas.SwarmSpeedReduction = 1;
                    break;

                case NPCID.SkeletronHead:
                    maxHealth /= 2;
                    break;

                case NPCID.WallofFlesh:
                    maxHealth = (int)(maxHealth / 1.5f);
                    break;

                case NPCID.QueenSlimeBoss:
                    maxHealth = (int)(maxHealth * HMmult * 0.5f);
                    Fargowiltas.HardmodeSwarmActive = true;
                    break;

                case NPCID.TheDestroyer:
                    maxHealth = (int)(maxHealth * HMmult * 1.5f);
                    Fargowiltas.HardmodeSwarmActive = true;
                    break;

                case NPCID.Retinazer:
                    maxHealth = (int)(maxHealth * HMmult / 2f);
                    Fargowiltas.HardmodeSwarmActive = true;
                    break;

                case NPCID.Spazmatism:
                    maxHealth = (int)(maxHealth * HMmult / 2f);
                    Fargowiltas.HardmodeSwarmActive = true;
                    break;

                case NPCID.SkeletronPrime:
                    maxHealth = (int)(maxHealth * HMmult / 1.5f);
                    Fargowiltas.HardmodeSwarmActive = true;
                    break;

                case NPCID.Plantera:
                    maxHealth = (int)(maxHealth * HMmult / 3);
                    Fargowiltas.HardmodeSwarmActive = true;
                    break;

                case NPCID.Golem:
                    maxHealth = (int)(maxHealth * HMmult / 8);
                    Fargowiltas.HardmodeSwarmActive = true;
                    break;

                case NPCID.DD2Betsy:
                    maxHealth = (int)(maxHealth * HMmult / 2.25f);
                    Fargowiltas.HardmodeSwarmActive = true;
                    Fargowiltas.LateHardmodeSwarmActive = true;
                    break;

                case NPCID.DukeFishron:
                    maxHealth = (int)(maxHealth * HMmult / 1.5f);
                    Fargowiltas.HardmodeSwarmActive = true;
                    Fargowiltas.LateHardmodeSwarmActive = true;
                    break;

                case NPCID.HallowBoss:
                    maxHealth = (int)(maxHealth * HMmult / 1.75f);
                    Fargowiltas.HardmodeSwarmActive = true;
                    Fargowiltas.LateHardmodeSwarmActive = true;
                    break;

                case NPCID.CultistBoss:
                    maxHealth = (int)(maxHealth * HMmult / 5);
                    Fargowiltas.HardmodeSwarmActive = true;
                    Fargowiltas.LateHardmodeSwarmActive = true;
                    break;

                case NPCID.MoonLordCore:
                    maxHealth = (int)(maxHealth * HMmult / 3);
                    Fargowiltas.HardmodeSwarmActive = true;
                    Fargowiltas.LateHardmodeSwarmActive = true;
                    break;

                case NPCID.DungeonGuardian:
                    npc.lifeMax += 100 * Fargowiltas.SwarmItemsUsed;
                    validBoss = false; 
                    Fargowiltas.SwarmNoHyperActive = true;
                    break;

                default:
                    validBoss = false;
                    break;
            }

            if (validBoss) 
            {
                float swarm = Fargowiltas.SwarmItemsUsed - 1;
                float progress = (swarm / 9f);
                float baseMult = 2f;
                npc.lifeMax = (int)MathHelper.Lerp(npc.lifeMax * baseMult, maxHealth, progress);

                SwarmHealth = true;

                float damageMult = MathHelper.Lerp(1, 2f, progress);

                if (!npc.townNPC && npc.lifeMax > 10 && npc.damage > 0)
                    npc.damage = (int)(npc.damage * damageMult);

                if (!npc.friendly && npc.damage > 0 && npc.damage < Fargowiltas.SwarmMinDamage * 2)
                {
                    //doubled bc projectile dmg is doubled by default
                    npc.damage = (int)MathF.Round(Fargowiltas.SwarmMinDamage * 2);
                }
            }
        }
        else validBoss = false;

        if (Fargowiltas.SwarmActive && !validBoss)
        {
            switch (npc.type)
            {
                case NPCID.Creeper:
                    npc.lifeMax = maxHealth / 50;
                    break;

                case NPCID.TheHungry:
                case NPCID.TheHungryII:
                    npc.lifeMax = maxHealth / 240;
                    break;

                case NPCID.EaterofWorldsBody:
                case NPCID.EaterofWorldsTail:
                    npc.lifeMax = maxHealth / 16;
                    break;

                case NPCID.SkeletronHand:
                    npc.lifeMax = maxHealth / 12;
                    break;

                case NPCID.PrimeCannon:
                case NPCID.PrimeLaser:
                case NPCID.PrimeSaw:
                case NPCID.PrimeVice:
                    npc.lifeMax = maxHealth / 5;
                    break;

                case NPCID.Probe:
                    npc.lifeMax = maxHealth / 50;
                    break;

                case NPCID.PlanterasHook:
                case NPCID.PlanterasTentacle:
                    npc.lifeMax = maxHealth / 20;
                    break;
                case NPCID.Spore:
                    npc.lifeMax = maxHealth / 40;
                    break;

                case NPCID.GolemHead:
                case NPCID.GolemFistLeft:
                case NPCID.GolemHeadFree:
                    npc.lifeMax = maxHealth / 4;
                    break;

                case NPCID.MoonLordHand:
                case NPCID.MoonLordHead:
                    npc.lifeMax = maxHealth / 3;
                    break;

                default: break;
            }

            if (FargoNPCSets.SwarmHealth[npc.type] != 0)
            {
                npc.lifeMax = FargoNPCSets.SwarmHealth[npc.type];
            }
        }
    }

    private int go = 1;

    public override bool PreAI(NPC npc)
    {
        if (Fargowiltas.SwarmNoHyperActive)
            return base.PreAI(npc);
        if ((Fargowiltas.LateHardmodeSwarmActive || Fargowiltas.SwarmSpeedReduction == 2) && Main.GameUpdateCount % 3 == 0)
            return base.PreAI(npc);
        if ((Fargowiltas.HardmodeSwarmActive || Fargowiltas.SwarmSpeedReduction == 1) && Main.GameUpdateCount % 2 == 0)
            return base.PreAI(npc);

        if (npc.type == NPCID.MoonLordFreeEye)
            return base.PreAI(npc);

        if (Fargowiltas.SwarmActive && !npc.townNPC && npc.lifeMax > 1 && go < 2)
        {
            go++;
            npc.AI();

            if (!npc.noTileCollide)
            {
                npc.GetTileCollisionParameters(out var cPosition, out var cWidth, out var cHeight);
                npc.ApplyTileCollision(NPCLoader.CanFallThroughPlatforms(npc).GetValueOrDefault(npc.Collision_DecideFallThroughPlatforms()), cPosition, cWidth, cHeight);
            }

            float speedToAdd = 0.5f;
            Vector2 newPos = npc.position + npc.velocity * speedToAdd;
            if (!Collision.SolidCollision(newPos, npc.width, npc.height, NPCLoader.CanFallThroughPlatforms(npc).GetValueOrDefault(npc.Collision_DecideFallThroughPlatforms())) || npc.noTileCollide)
                npc.position = newPos;

        }
        return base.PreAI(npc);
    }

    public override void PostAI(NPC npc)
    {
        if (go == 2)
        {
            go = 1;
        }
    }
}