using Fargowiltas.Common.Configs;
using Fargowiltas.Common.Systems.Collections;
using Fargowiltas.Content.Achievements;
using Fargowiltas.Content.Items.CaughtNPCs;
using Fargowiltas.Content.Items.Misc;
using Fargowiltas.Content.Items.Tiles;
using Fargowiltas.Content.NPCs.LumberJackNPC;
using Fargowiltas.Content.UI.Emotes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.Achievements;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using static Fargowiltas.Fargowiltas;
using static Terraria.GameContent.LucyAxeMessage;
using static Terraria.ModLoader.ModContent;

namespace Fargowiltas.Content.NPCs.SquirrelNPC;

[AutoloadHead]
public class Squirrel : ModNPC
{
    private static Profiles.StackedNPCProfile NPCProfile;
    private static int ShimmerHeadIndex;

    public override void Load()
    {
        ShimmerHeadIndex = ModContent.GetModHeadSlot(Texture + "_Shimmer_Head");
    }

    private const string ShopName = "Shop";
    private Asset<Texture2D> EyesAsset => ModContent.Request<Texture2D>(Texture + "_Eyes");

    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[Type] = 4;
        NPCID.Sets.ExtraFramesCount[Type] = 0;
        NPCID.Sets.AttackFrameCount[Type] = 4;
        NPCID.Sets.DangerDetectRange[Type] = 700;
        NPCID.Sets.AttackType[Type] = -1;

        NPCID.Sets.FaceEmote[Type] = ModContent.EmoteBubbleType<SquirrelEmote>();

        NPCID.Sets.CannotSitOnFurniture[Type] = true;

        NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new()
        {
            Velocity = -1f,
            Direction = -1
        };
        NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

        NPC.Happiness.SetBiomeAffection<ForestBiome>(AffectionLevel.Love);
        NPC.Happiness.SetBiomeAffection<SnowBiome>(AffectionLevel.Like);
        NPC.Happiness.SetBiomeAffection<OceanBiome>(AffectionLevel.Dislike);
        NPC.Happiness.SetBiomeAffection<DesertBiome>(AffectionLevel.Hate);

        NPC.Happiness.SetNPCAffection<LumberJack>(AffectionLevel.Love);

        NPC.Happiness.SetNPCAffection(NPCID.BestiaryGirl, AffectionLevel.Like);
        NPC.Happiness.SetNPCAffection(NPCID.GoblinTinkerer, AffectionLevel.Like);
        NPC.Happiness.SetNPCAffection(NPCID.Dryad, AffectionLevel.Like);

        NPC.Happiness.SetNPCAffection(NPCID.Merchant, AffectionLevel.Dislike);
        NPC.Happiness.SetNPCAffection(NPCID.ArmsDealer, AffectionLevel.Dislike);

        //NPCHappiness.Get(NPCID.BestiaryGirl).SetNPCAffection(NPCType<Squirrel>(), AffectionLevel.Like);
        //NPCHappiness.Get(NPCID.Princess).SetNPCAffection(NPCType<Squirrel>(), AffectionLevel.Like);

        NPCProfile = new Profiles.StackedNPCProfile(
            new Profiles.DefaultNPCProfile(Texture, NPCHeadLoader.GetHeadSlot(HeadTexture)) //, Texture + "_Party")
        //new Profiles.DefaultNPCProfile(Texture + "_Shimmer", ShimmerHeadIndex, null)
        );
    }

    public override void SetDefaults()
    {
        NPC.townNPC = true;
        NPC.friendly = true;
        NPC.width = 34;
        NPC.height = 42;
        NPC.damage = 0;
        NPC.defense = 0;
        NPC.lifeMax = 100;
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
        NPC.knockBackResist = .25f;
        NPC.housingCategory = 1;

        AnimationType = NPCID.Squirrel;
        NPC.aiStyle = NPCAIStyleID.Passive;
    }

    public override void ChatBubblePosition(ref Vector2 position, ref SpriteEffects spriteffects)
    {
        if (!NPC.IsShimmerVariant)
            position.Y += 17f;
    }

    public override ITownNPCProfile TownNPCProfile()
    {
        return NPCProfile;
    }

    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
    {
        bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky,
            new FlavorTextBestiaryInfoElement(Fargowiltas.SoulsMod != null ? "Mods.Fargowiltas.NPCs.Squirrel.BestiarySoulsEnabled" : "Mods.Fargowiltas.NPCs.Squirrel.Bestiary")
        });
    }

    public override List<string> SetNPCNameList()
    {
        string[] names =
           [Language.GetTextValue("Mods.Fargowiltas.NPCs.Squirrel.NPCName1"),
            Language.GetTextValue("Mods.Fargowiltas.NPCs.Squirrel.NPCName2"),
            Language.GetTextValue("Mods.Fargowiltas.NPCs.Squirrel.NPCName3"),
            Language.GetTextValue("Mods.Fargowiltas.NPCs.Squirrel.NPCName4"),
            Language.GetTextValue("Mods.Fargowiltas.NPCs.Squirrel.NPCName5"),
            Language.GetTextValue("Mods.Fargowiltas.NPCs.Squirrel.NPCName6"),
            Language.GetTextValue("Mods.Fargowiltas.NPCs.Squirrel.NPCName7")];

        return new List<string>(names);
    }
    public override void OnSpawn(IEntitySource source)
    {
        FargoWorld.DownedBools["squirrel"] = true;
        base.OnSpawn(source);
    }
    public const int IdleThreshold = (int)(60 * 60 * 1.5f);
    public bool doIdleAnimation;
    public override void AI()
    {
        NPC.dontTakeDamageFromHostiles = Main.bloodMoon;
        DrawOffsetY = -2;

        if (NPC.velocity.X == 0)
        {
            if (!doIdleAnimation)
                NPC.localAI[0]++;
            if (NPC.localAI[0] >= IdleThreshold)
            {
                doIdleAnimation = true;
                NPC.localAI[0] = 60 * Main.rand.NextFloat(1.5f, 2f) * -1f;
            }
        }

        // prevent squirrel from running away during the idle animation
        if (doIdleAnimation || idleLoops != 0)
            NPC.ai[1]++;
    }

    public override bool CanTownNPCSpawn(int numTownNPCs)
    {
        if (FargoUtils.AnyBossAlive() || !FargoServerConfig.Instance.Squirrel)
        {
            return false;
        }
        if (FargoWorld.DownedBools["squirrel"])
        {
            return true;
        }
        Mod souls = Fargowiltas.SoulsMod;
        if (souls == null && NPC.downedSlimeKing)
            return true;

        if (souls?.TryFind("TopHatSquirrelCaught", out ModItem modItem) == true &&
            Main.player.Any(p => p.active && p.HasItem(modItem.Type)))
        {
            return true;
        }

        return false;
    }

    public override void ModifyHoverBoundingBox(ref Rectangle boundingBox)
    {
        boundingBox = new((int)NPC.position.X, (int)NPC.position.Y, NPC.width, NPC.height);
    }

    public override string GetChat()
    {
        bool hasCritterCompanionship = false; //Main.LocalPlayer.dontHurtCritters;
        if (hasCritterCompanionship)
        {
            return Main.rand.Next(3) switch
            {
                0 => SquirrelChat("CritterCompanionship1"),
                1 => SquirrelChat("CritterCompanionship2"),
                _ => SquirrelChat("CritterCompanionship3"),
            };
        }
        return Main.rand.Next(3) switch
        {
            0 => SquirrelChat("Normal1"),
            1 => SquirrelChat("Normal2"),
            _ => SquirrelChat("Normal3"),
        };
    }

    public override void SetChatButtons(ref string button, ref string button2)
    {
        button = Language.GetTextValue("LegacyInterface.28");
        //if (FargoWorld.EternityMode)
        //    button2 = Language.GetTextValue("Mods.Fargowiltas.NPCs.Squirrel.Feed");

    }

    public override void OnChatButtonClicked(bool firstButton, ref string shopName)
    {
        if (firstButton)
        {
            shopName = ShopName;
        }
        /*
        else if (FargoWorld.EternityMode)
        {

            //FargoUIManager.Open<SquirrelUI>();
            //return;
            if (SacrificeThing(Main.LocalPlayer, Main.LocalPlayer.HeldItem))
                Main.npcChatText = SquirrelChat("FeedSuccess");
            else
                Main.npcChatText = SquirrelChat("FeedFail");
        }
        */
    }

    public override void AddShops()
    {
        var npcShop = new NPCShop(Type, ShopName);

        if (ModContent.TryFind("FargowiltasSouls", "TopHatSquirrelCaught", out ModItem tophatSqurl))
        {
            npcShop.Add(new Item(tophatSqurl.Type) { shopCustomPrice = Item.buyPrice(copper: 100000) });
        }

        npcShop
            .Add(new Item(ItemType<GizmoParts>()))
            .Add(new Item(ItemType<EnchantedTree>()))
            .Add(new Item(ItemType<PotionCooler>()))
            .Add(new Item(ItemType<SuperDummy>()) { shopCustomPrice = Item.buyPrice(gold: 1)})
        ;

        npcShop.Register();
    }

    public override bool CanGoToStatue(bool toKingStatue) => toKingStatue;

    public override bool UsesPartyHat() => false;

    public int idleLoops;
    public override void FindFrame(int frameHeight)
    {
        // todo: internally cleanup
        /*
         * Main.NewText("x: " + FrameX);
        Main.NewText("y: " + FrameY);
        Main.NewText("idle loops: " + idleLoops);
        Main.NewText("idling: " + doIdleAnimation);
        */
        if (NPC.velocity.X != 0) // movement
        {
            FrameX = 2;
            if (++FrameCounter >= 6)
            {
                FrameCounter = 0;
                if (++FrameY >= Main.npcFrameCount[Type])
                    FrameY = 0;
            }

        }
        else if (doIdleAnimation) // idle animation
        {
            if (FrameX != 3 && FrameX != 4)
                FrameX = 3;

            if (++FrameCounter >= 6)
            {
                FrameCounter = 0;
                ++FrameY;
                if (FrameY >= 3 && FrameX == 3)
                {
                    FrameY = 0;
                    FrameX++;
                }
                if (FrameY >= 2 && FrameX == 4)
                {
                    FrameY = 0;
                    idleLoops++;
                }

                if (idleLoops >= 8)
                {
                    doIdleAnimation = false;
                    idleLoops = 0;
                }

            }

        }
        else if (!doIdleAnimation && (FrameX == 3 || FrameX == 4)) //idle animation end
        {
            if (FrameX != 3)
            {
                FrameX = 3;
                FrameY = 2;
            }

            if (++FrameCounter >= 6)
            {
                FrameCounter = 0;
                if (--FrameY <= 0)
                {
                    FrameX = 1; FrameY = 0;
                }
            }
        }
        else // still
        {
            FrameX = 1;
            FrameCounter = FrameY = 0;
        }
    }
    public int FrameCounter, FrameX, FrameY;
    public override bool PreDraw(SpriteBatch sb, Vector2 screenPos, Color drawColor)
    {
        Texture2D texture = TextureAssets.Npc[Type].Value;
        bool bloodMoon = Main.bloodMoon;

        Rectangle frame = new(50 * FrameX, 42 * FrameY, 50, 42);
        Vector2 origin = frame.Size() / 2f;
        SpriteEffects effects = NPC.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
        float scale = (Main.mouseTextColor / 200f - 0.35f) * 0.3f + 0.8f;
        Vector2 position = NPC.Center - screenPos + new Vector2(0, NPC.gfxOffY) + new Vector2(0, 4);

        if (bloodMoon)
        {
            for (int j = 0; j < 12; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12f).ToRotationVector2() * 4f + Vector2.UnitY * 3;
                Color glowColor = new(255, 0, 0, 0);
                Main.EntitySpriteDraw(texture, position + afterimageOffset - new Vector2(0, 4), frame, glowColor, NPC.rotation, origin, scale, effects, 0f);
            }
        }

        sb.Draw(texture, position, frame, drawColor, NPC.rotation, origin, NPC.scale, effects, 0);

        if (bloodMoon)
            sb.Draw(EyesAsset.Value, position, frame, Color.White * NPC.Opacity, NPC.rotation, origin, NPC.scale, effects, 0f);

        return false;
    }
    public override void HitEffect(NPC.HitInfo hit)
    {
        if (NPC.life <= 0)
        {
            if (Main.netMode != NetmodeID.Server)
            {
                Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, $"TophatSquirrelGore").Type, NPC.scale);
            }
        }
    }

    private static string SquirrelChat(string key) => Language.GetTextValue($"Mods.Fargowiltas.NPCs.Squirrel.Chat.{key}");
}