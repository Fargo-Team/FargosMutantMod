using Fargowiltas.Common.Configs;
using Fargowiltas.Content.Biomes;
using Fargowiltas.Content.Items.Misc;
using Fargowiltas.Content.Items.Summons.Mutant;
using Fargowiltas.Content.Items.Summons.SwarmSummons;
using Fargowiltas.Content.Items.Tiles;
using Fargowiltas.Content.NPCs.AbominationnNPC;
using Fargowiltas.Content.NPCs.DevianttNPC;
using Fargowiltas.Content.NPCs.DevianttNPC.Vanity;
using Fargowiltas.Content.Projectiles;
using Fargowiltas.Content.UI.Emotes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Events;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using static Terraria.ModLoader.ModContent;

namespace Fargowiltas.Content.NPCs.MutantNPC;

[AutoloadHead]
public class Mutant : ModNPC
{
    private static int shopNum = 1;

    internal bool spawned;
    public static int defeatQuoteState = 0;
    private int defeatQuoteTimer = 900;

    public override ITownNPCProfile TownNPCProfile() => new MutantProfile();

    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[NPC.type] = 25;
        NPCID.Sets.ExtraFramesCount[NPC.type] = 9;
        NPCID.Sets.AttackFrameCount[NPC.type] = 4;
        NPCID.Sets.DangerDetectRange[NPC.type] = 700;
        NPCID.Sets.AttackType[NPC.type] = -1;
        NPCID.Sets.AttackTime[NPC.type] = 90;
        NPCID.Sets.AttackAverageChance[NPC.type] = 30;
        NPCID.Sets.FaceEmote[NPC.type] = ModContent.EmoteBubbleType<MutantEmote>();

        //NPCID.Sets.ShimmerTownTransform[NPC.type] = true; // This set says that the Town NPC has a Shimmered form. Otherwise, the Town NPC will become transparent when touching Shimmer like other enemies.

        NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new()
        {
            Velocity = -1f,
            Direction = -1,
        };
        NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

        NPC.Happiness.SetBiomeAffection<SkyBiome>(AffectionLevel.Love);
        NPC.Happiness.SetBiomeAffection<OceanBiome>(AffectionLevel.Like);
        NPC.Happiness.SetBiomeAffection<HallowBiome>(AffectionLevel.Dislike);

        NPC.Happiness.SetNPCAffection<Abominationn>(AffectionLevel.Love);
        NPC.Happiness.SetNPCAffection<Deviantt>(AffectionLevel.Like); //move to love in 1.4.5

        // uncomment in 1.4.5.
        //NPC.Happiness.SetNPCAffection(NPCID.Clothier, AffectionLevel.Like);
        //NPC.Happiness.SetNPCAffection(NPCID.Princess, AffectionLevel.Like);
        //NPC.Happiness.SetNPCAffection(NPCID.Cyborg, AffectionLevel.Like);
        NPC.Happiness.SetNPCAffection(NPCID.Dryad, AffectionLevel.Dislike);

        //NPCHappiness.Get(NPCID.Princess).SetNPCAffection(NPCType<Mutant>(), AffectionLevel.Like);
        //NPCHappiness.Get(NPCID.Clothier).SetNPCAffection(NPCType<Mutant>(), AffectionLevel.Love);
        //NPCHappiness.Get(NPCID.Stylist).SetNPCAffection(NPCType<Mutant>(), AffectionLevel.Dislike); // no dialogue yet

        /*NPC.AddDebuffImmunities(new List<int>()
        {
             BuffID.Suffocation
        });*/
    }

    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
    {
        bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky,
            new FlavorTextBestiaryInfoElement(Fargowiltas.SoulsMod != null ? "Mods.Fargowiltas.NPCs.Mutant.BestiarySoulsEnabled" : "Mods.Fargowiltas.NPCs.Mutant.Bestiary")
        });
    }

    public override void SetDefaults()
    {
        NPC.townNPC = true;
        NPC.friendly = true;
        NPC.width = 36;
        NPC.height = 40;
        NPC.aiStyle = NPCAIStyleID.Passive;
        NPC.damage = 10;
        NPC.defense = /*NPC.downedMoonlord ? 50 :*/ 15;
        NPC.lifeMax = /*NPC.downedMoonlord ? 5000 : Main.hardMode ? 1000 :*/ 250;
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
        NPC.knockBackResist = 0.5f;
        NPC.dontTakeDamageFromHostiles = true;
        AnimationType = NPCID.Guide;

        if (FargoServerConfig.Instance.CatchNPCs)
        {
            Main.npcCatchable[NPC.type] = true;
        }


        if ((bool?)Fargowiltas.SoulsMod?.Call("DownedMutant") == true)
        {
            NPC.lifeMax = 77000;
            NPC.defense = 360;
        }
    }

    public override bool CanGoToStatue(bool toKingStatue) => true;

    public override void AI()
    {
        NPC.breath = 200;
        if (NPC.lifeRegen < 0)
            NPC.lifeRegen = 0;
        if (NPC.life < NPC.lifeMax)
            NPC.life = NPC.lifeMax;

        if (defeatQuoteTimer > 0)
            defeatQuoteTimer--;
        else
            defeatQuoteState = (int)DefeatQuote.None;

        if (!spawned)
        {
            spawned = true;
            if ((bool?)Fargowiltas.SoulsMod?.Call("DownedMutant") == true)
            {
                NPC.lifeMax = 77000;
                NPC.life = NPC.lifeMax;
                NPC.defense = 360;
            }
        }
        AnimationType = NPC.IsShimmerVariant ? -1 : NPCID.Guide;
        NPCID.Sets.CannotSitOnFurniture[NPC.type] = NPC.ShimmeredTownNPCs[NPC.type];
    }
    public override bool UsesPartyHat() => !NPC.IsShimmerVariant;

    public override bool CanTownNPCSpawn(int numTownNPCs)/* tModPorter Suggestion: Copy the implementation of NPC.SpawnAllowed_Merchant in vanilla if you to count money, and be sure to set a flag when unlocked, so you don't count every tick. */
    {
        if ((bool?)Fargowiltas.SoulsMod?.Call("MutantAlive") == true)
        {
            return false;
        }

        return FargoServerConfig.Instance.Mutant && FargoWorld.DownedBools["boss"] && !FargoUtils.AnyBossAlive();
    }

    public override void ModifyTypeName(ref string typeName)
    {
        typeName = Language.GetTextValue("Mods.Fargowiltas.NPCs.Mutant.DisplayName");
    }
    public override string GetChat()
    {
        Mod souls = Fargowiltas.SoulsMod;

        WeightedRandom<string> dialogue = new WeightedRandom<string>();
        if (NPC.homeless && defeatQuoteState != (int)DefeatQuote.None && souls != null && (bool)souls.Call("DownedMutant"))
        {
            switch ((DefeatQuote)defeatQuoteState)
            {
                case DefeatQuote.Defeat: dialogue.Add(MutantChat("Defeat"), 100000); break;
                case DefeatQuote.DefeatNohit: dialogue.Add(MutantChat("DefeatNohit"), 100000); break;
                case DefeatQuote.Eternity: dialogue.Add(MutantChat("EternityDefeat"), 100000); break;
                case DefeatQuote.EternityNohit: dialogue.Add(MutantChat("EternityNohit"), 100000); break;
                case DefeatQuote.MasochistDefeat: dialogue.Add(MutantChat("MasochistDefeat"), 100000); break;
                case DefeatQuote.MasochistNohit: dialogue.Add(MutantChat("MasochistNohit"), 100000); break;
            }
            defeatQuoteState = (int)DefeatQuote.None;
        }

        foreach (var value in Language.FindAll(Lang.CreateDialogFilter("Mods.Fargowiltas.NPCs.Mutant.Chat.Generic")).Select(item => item.Value).ToList())
            dialogue.Add(value);

        dialogue.Add(MutantChat(souls != null ? "BedSoulsEnabled" : "Bed"));

        if (!Main.hardMode)
        {   
            for (int i = 1; i <= 3; i++)
                dialogue.Add(MutantChat($"Unfamiliar{i}"));
        }
        else
        {
            if (NPC.downedPlantBoss)
            {
                if (souls != null)
                {
                    dialogue.Add(MutantChat("PostPlantSouls"), 2.15f);
                }
                else
                {
                    dialogue.Add(MutantChat("PostPlant1"));
                    dialogue.Add(MutantChat("PostPlant2"));
                }
            }
            else
            {
                dialogue.Add(MutantChat("DownedWOF"));
                for (int i = 1; i <= 3; i++)
                    dialogue.Add(MutantChat($"Hardmode{i}"));
            }
        }

        int matthewEquipID = EquipLoader.GetEquipSlot(Mod, "MatthewVanity", EquipType.Head);
        if (Main.LocalPlayer.head == matthewEquipID || Main.LocalPlayer.armor[10].headSlot == matthewEquipID)
            dialogue.Add(MutantChat("Matthew"), 3.75f);

        if (souls != null)
            SoulsModDialogues(dialogue, souls);
        
        if (souls == null)
        {
            dialogue.Add(MutantChat("SellingSummon"));
            dialogue.Add(MutantChat("SoulsModDisabled"));
        }


        if (Main.pumpkinMoon)
            dialogue.Add(MutantChat("PumpkinMoon"), 3);

        if (Main.snowMoon)
            dialogue.Add(MutantChat("FrostMoon"), 3);

        if (Main.slimeRain)
            dialogue.Add(MutantChat("SlimeRain"), 3);

        if (Main.bloodMoon)
        {
            dialogue.Add(MutantChat("BloodMoon1"), 3);
            dialogue.Add(MutantChat("BloodMoon2"), 3);
        }

        if (!Main.dayTime)
            dialogue.Add(MutantChat("NightTime"), 1.5f);

        int partyGirl = NPC.FindFirstNPC(NPCID.PartyGirl);
        if (BirthdayParty.PartyIsUp)
        {
            if (partyGirl >= 0)
                dialogue.Add(MutantChat("Party", Main.npc[partyGirl].GivenName));
            else
                dialogue.Add(MutantChat("PartyWithoutPartyGirl"));
        }

        int nurse = NPC.FindFirstNPC(NPCID.Nurse);
        if (nurse >= 0)
            dialogue.Add(MutantChat("Nurse", Main.npc[nurse].GivenName)); 

        int witchDoctor = NPC.FindFirstNPC(NPCID.WitchDoctor);
        if (witchDoctor >= 0 && FargoServerConfig.Instance.Fountains)
            dialogue.Add(MutantChat("WitchDoctor", Main.npc[witchDoctor].GivenName));

        //int dryad = NPC.FindFirstNPC(NPCID.Dryad);
        //if (dryad >= 0)
        //    dialogue.Add(MutantChat("Dryad", Main.npc[dryad].GivenName));

        int stylist = NPC.FindFirstNPC(NPCID.Stylist);
        if (stylist >= 0)
            dialogue.Add(MutantChat("Stylist", Main.npc[stylist].GivenName));

        int truffle = NPC.FindFirstNPC(NPCID.Truffle);
        if (truffle >= 0)
            dialogue.Add(MutantChat(Main.npc[truffle].IsShimmerVariant? "ShimmeredTruffle" : "Truffle"));

        int tax = NPC.FindFirstNPC(NPCID.TaxCollector);
        if (tax >= 0)
            dialogue.Add(MutantChat("TaxCollector", Main.npc[tax].GivenName));

        int guide = NPC.FindFirstNPC(NPCID.Guide);
        if (guide >= 0)
            dialogue.Add(MutantChat("Guide", Main.npc[guide].GivenName));

        if (partyGirl >= 0)
            dialogue.Add(MutantChat("PartyGirl", Main.npc[partyGirl].GivenName));

        int demoman = NPC.FindFirstNPC(NPCID.Demolitionist);
        if (demoman >= 0)
            dialogue.Add(MutantChat("Demolitionist", Main.npc[demoman].GivenName));

        int tavernkeep = NPC.FindFirstNPC(NPCID.DD2Bartender);
        if (tavernkeep >= 0)
            dialogue.Add(MutantChat("Tavernkeep", Main.npc[tavernkeep].GivenName));

        int dyeTrader = NPC.FindFirstNPC(NPCID.DyeTrader);
        if (dyeTrader >= 0)
            dialogue.Add(MutantChat("DyeTrader", Main.npc[dyeTrader].GivenName));

        int abom = NPC.FindFirstNPC(ModContent.NPCType<Abominationn>());
        if (abom >= 0)
        {
            dialogue.Add(MutantChat("Abominationn1"));
            dialogue.Add(MutantChat("Abominationn2"));
        }
        int devi = NPC.FindFirstNPC(NPCType<Deviantt>());
        if (devi >= 0)
        {
            dialogue.Add(MutantChat("Deviantt1"));
            dialogue.Add(MutantChat("Deviantt2"));
        }

        return dialogue;
    }

    public static void SoulsModDialogues(WeightedRandom<string> dialogue, Mod souls)
    {
        if (NPC.downedMoonlord)
            dialogue.Add(MutantChat("DownedMLSoulsEnabled"), 2.5f);

        if (FargoWorld.EternityMode && !FargoWorld.MasochistMode)
            dialogue.Add(MutantChat("EternityMode"));

        if (FargoWorld.EternityMode && FargoWorld.MasochistMode)
            dialogue.Add(MutantChat("MasochistMode"));

        if (!(bool)souls.Call("DownedMutant"))
            dialogue.Add(MutantChat("SellingSummonSoulsPreMutant"));
        
        if ((bool)souls.Call("DownedMutant"))
        {
            dialogue.Add(MutantChat("DownedMutant"), 4f);
            dialogue.Add(MutantChat("SellingSummonSoulsPostMutant"));
        }
        else if ((bool)souls.Call("DownedAbom"))
            dialogue.Add(MutantChat("DownedAbom"), 4f);
        else if ((bool)souls.Call("DownedEri"))
            dialogue.Add(MutantChat("DownedEridanus"), 4f);
        else if ((bool)souls.Call("DownedDevi"))
            dialogue.Add(MutantChat("DownedDevi"), 4f);

        if ((bool)souls.Call("NekomiArmor"))
            dialogue.Add(MutantChat("NekomiArmor"), 2.75f);

        if ((bool)souls.Call("StyxArmor"))
            dialogue.Add(MutantChat("StyxArmor"), 2.75f);

        if ((bool)souls.Call("EridanusArmor"))
            dialogue.Add(MutantChat("EridanusArmor"), 2.75f);

        if ((bool)souls.Call("MutantArmor"))
            dialogue.Add(MutantChat("EternalArmor"), 2.75f);
    }

    private bool AnyHardmodeSummon => Main.hardMode || Fargowiltas.summonTracker.SortedSummons.Any(s => s.progression >= MutantSummonTracker.WallOfFlesh && s.downed.Invoke());
    private bool AnyPostMLSummon => NPC.downedMoonlord || Fargowiltas.summonTracker.SortedSummons.Any(s => s.progression >= MutantSummonTracker.Moonlord && s.downed.Invoke());
    private static string GetLocalization(string line) => Language.GetTextValue($"Mods.Fargowiltas.NPCs.Mutant.{line}");
    public override void SetChatButtons(ref string button, ref string button2)
    {
        if (AnyHardmodeSummon)
        {
            button2 = GetLocalization("CycleShop");
        }
        else
        {
            shopNum = 1;
        }
        switch (shopNum)
        {
            case 1:
                button = GetLocalization("PreHM");
                break;

            case 2:
                button = GetLocalization("HM");
                break;

            default:
                button = GetLocalization("PostML");
                break;
        }



        if (AnyPostMLSummon)
        {
            if (shopNum >= 4)
            {
                shopNum = 1;
            }
        }
        else
        {
            if (shopNum >= 3)
            {
                shopNum = 1;
            }
        }
    }

    public const string ShopName1 = "Pre Hardmode Shop";
    public const string ShopName2 = "Hardmode Shop";
    public const string ShopName3 = "Post Moon Lord Shop";

    public override void OnChatButtonClicked(bool firstButton, ref string shopName)
    {
        if (firstButton)
        {
            switch (shopNum)
            {
                case 1:
                    shopName = ShopName1;
                    break;
                case 2:
                    shopName = ShopName2;
                    break;
                default:
                    shopName = ShopName3;
                    break;
            }
        }
        else if (!firstButton && AnyHardmodeSummon)
        {
            shopNum++;
        }
    }

    public override void AddShops()
    {
        var npcShop1 = new NPCShop(Type, ShopName1)
            .Add(new Item(ItemType<Overloader>()) { shopCustomPrice = Item.buyPrice(copper: 400000) }, Condition.InExpertMode)
            .Add(new Item(ItemType<ModeToggle>()));

        if (Fargowiltas.SoulsMod?.TryFind("Masochist", out ModItem masochist) == true)
        {
            npcShop1.Add(new Item(masochist.Type) { shopCustomPrice = Item.buyPrice(copper: 10000) }); //mutants gift
        }

        foreach (MutantSummonInfo summon in Fargowiltas.summonTracker.SortedSummons)
        {
            //phm
            if (summon.progression <= MutantSummonTracker.WallOfFlesh)
            {
                npcShop1.Add(new Item(summon.itemId) { shopCustomPrice = Item.buyPrice(copper: summon.price) }, new Condition("Mods.Fargowiltas.Conditions.DownedTheBoss", summon.downed));
            }
        }

        var npcShop2 = new NPCShop(Type, ShopName2)
             .Add(new Item(ItemType<Overloader>()) { shopCustomPrice = Item.buyPrice(copper: 400000) }, Condition.InExpertMode);

        foreach (MutantSummonInfo summon in Fargowiltas.summonTracker.SortedSummons)
        {
            //hm
            if (summon.progression > MutantSummonTracker.WallOfFlesh && summon.progression <= MutantSummonTracker.Moonlord)
            {
                npcShop2.Add(new Item(summon.itemId) { shopCustomPrice = Item.buyPrice(copper: summon.price) }, new Condition("Mods.Fargowiltas.Conditions.DownedTheBoss", summon.downed));
            }
        }

        var npcShop3 = new NPCShop(Type, ShopName3)
             .Add(new Item(ItemType<Overloader>()) { shopCustomPrice = Item.buyPrice(copper: 400000) }, Condition.InExpertMode);

        foreach (MutantSummonInfo summon in Fargowiltas.summonTracker.SortedSummons)
        {
            //post ml
            if (summon.progression > MutantSummonTracker.Moonlord)
            {
                npcShop3.Add(new Item(summon.itemId) { shopCustomPrice = Item.buyPrice(copper: summon.price) }, new Condition("Mods.Fargowiltas.Conditions.DownedTheBoss", summon.downed));
            }
        }

        Condition siblingPylonCondition = new("Mods.Fargowiltas.Conditions.SiblingPylon", () => Condition.NpcIsPresent(NPCType<Abominationn>()).Predicate.Invoke() && Condition.NpcIsPresent(NPCType<Deviantt>()).Predicate.Invoke());
        npcShop1.Add(new Item(ItemType<SpacePylon>()), Condition.HappyEnoughToSellPylons, siblingPylonCondition);
        npcShop2.Add(new Item(ItemType<SpacePylon>()), Condition.HappyEnoughToSellPylons, siblingPylonCondition);
        npcShop3.Add(new Item(ItemType<SpacePylon>()), Condition.HappyEnoughToSellPylons, siblingPylonCondition);

        npcShop1.Register();
        npcShop2.Register();
        npcShop3.Register();
    }

    public override void ModifyActiveShop(string shopName, Item[] items)
    {
        if (!ModLoader.TryGetMod("FargowiltasSouls", out Mod fargoSouls))
        {
            return;
        }

        if (shopName.Replace($"{Mod.Name}/{DisplayName}/", "") is ShopName1 or ShopName2 or ShopName3)
        {
            foreach (var item in items)
            {
                if (item is null || item.IsAir)
                {
                    continue;
                }

                float modifier = 1f;
                if ((bool)fargoSouls.Call("MutantDiscountCard"))
                {
                    modifier -= 0.2f;
                }

                if ((bool)fargoSouls.Call("MutantPact"))
                {
                    modifier -= 0.3f;
                }

                item.shopCustomPrice = (int)((item.shopCustomPrice ?? item.GetStoreValue()) * modifier);
            }
        }
    }

    public override void TownNPCAttackStrength(ref int damage, ref float knockback)
    {
        if ((bool?)Fargowiltas.SoulsMod?.Call("DownedMutant") == true)
        {
            damage = 700;
            knockback = 7f;
        }
        else if (NPC.downedMoonlord)
        {
            damage = 250;
            knockback = 6f;
        }
        else if (Main.hardMode)
        {
            damage = 60;
            knockback = 5f;
        }
        else
        {
            damage = 20;
            knockback = 4f;
        }
    }

    public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
    {
        if (NPC.downedMoonlord)
        {
            cooldown = 1;
        }
        else if (Main.hardMode)
        {
            cooldown = 20;
            randExtraCooldown = 25;
        }
        else
        {
            cooldown = 30;
            randExtraCooldown = 30;
        }
    }

    public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
    {
        Mod souls = Fargowiltas.SoulsMod;
        if (souls != null && (bool)souls.Call("DownedMutant") && souls.TryFind("MutantSpearThrownFriendly", out ModProjectile penetrator))
        {
            projType = penetrator.Type;
        }
        else if (NPC.downedMoonlord)
        {
            projType = ProjectileType<PhantasmalEyeProjectile>();
        }
        else if (Main.hardMode)
        {
            projType = ProjectileType<MechEyeProjectile>();
        }
        else
        {
            projType = ProjectileType<EyeProjectile>();
        }

        attackDelay = 1;
    }

    public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
    {
        if ((bool?)Fargowiltas.SoulsMod?.Call("DownedMutant") == true)
        {
            multiplier = 25f;
            randomOffset = 0f;
        }
        else
        {
            multiplier = 12f;
            randomOffset = 2f;
        }
    }

    public override void HitEffect(NPC.HitInfo hit)
    {
        if (NPC.life <= 0)
        {
            /*for (int k = 0; k < 8; k++)
            {
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Blood, 2.5f * hit.HitDirection, -2.5f, Scale: 0.8f);
            }

            if (Main.netMode != NetmodeID.Server)
            {
                Vector2 pos = NPC.position + new Vector2(Main.rand.Next(NPC.width - 8), Main.rand.Next(NPC.height / 2));
                Gore.NewGore(NPC.GetSource_Death(), pos, NPC.velocity, Find<ModGore>("Fargowiltas", "MutantGore3").Type);

                pos = NPC.position + new Vector2(Main.rand.Next(NPC.width - 8), Main.rand.Next(NPC.height / 2));
                Gore.NewGore(NPC.GetSource_Death(), pos, NPC.velocity, Find<ModGore>("Fargowiltas", "MutantGore2").Type);

                pos = NPC.position + new Vector2(Main.rand.Next(NPC.width - 8), Main.rand.Next(NPC.height / 2));
                Gore.NewGore(NPC.GetSource_Death(), pos, NPC.velocity, Find<ModGore>("Fargowiltas", "MutantGore1").Type);
            }*/
        }
        else
        {
            for (int k = 0; k < hit.Damage / NPC.lifeMax * 50.0; k++)
            {
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Blood, hit.HitDirection, -1f, Scale: 0.6f);
            }
        }
    }

    public override void ModifyHoverBoundingBox(ref Rectangle boundingBox)
    {
        boundingBox = new((int)NPC.position.X, (int)NPC.position.Y, NPC.width, NPC.height);
    }

    //private const int SquirrelFrameCount = 6;
    //private int SquirrelFrame = 0;
    public override bool PreDraw(SpriteBatch sb, Vector2 screenPos, Color drawColor)
    {
        Texture2D texture = TownNPCProfile().GetTextureNPCShouldUse(NPC).Value;

        int xFrameToUse = NPC.spriteDirection == 1? 1 : 0;
        Rectangle rectangle = new(76 * xFrameToUse, NPC.frame.Y, 76, 58);
        Vector2 origin = rectangle.Size() / 2f;
        SpriteEffects effects = SpriteEffects.None;

        Vector2 position = NPC.Center - screenPos + new Vector2(-4 * NPC.direction, NPC.gfxOffY - 5);
        sb.Draw(texture, position, new Microsoft.Xna.Framework.Rectangle?(rectangle), NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
        return false;
    }

    private static string MutantChat(string key, params object[] args) => Language.GetTextValue($"Mods.Fargowiltas.NPCs.Mutant.Chat.{key}", args);
}

public class MutantProfile : ITownNPCProfile
{
    public int RollVariation() => 0;
    public string GetNameForVariant(NPC npc) => npc.getNewNPCName();

    public Asset<Texture2D> GetTextureNPCShouldUse(NPC npc)
    {
        return Request<Texture2D>("Fargowiltas/Content/NPCs/MutantNPC/Mutant");

        /*
        if (npc.IsShimmerVariant)
        {
            if (npc.altTexture == 1)
            {
                return Request<Texture2D>("Fargowiltas/Content/NPCs/Mutant_Shimmer_Party");
            }
            else
            {
                return Request<Texture2D>("Fargowiltas/Content/NPCs/Mutant_Shimmer");
            }
        }
        if (npc.direction == -1)
            return ModContent.Request<Texture2D>("Fargowiltas/Content/NPCs/Mutant");
        else
            return ModContent.Request<Texture2D>("Fargowiltas/Content/NPCs/MutantRight");
        */
    }

    public int GetHeadTextureIndex(NPC npc) => GetModHeadSlot("Fargowiltas/Content/NPCs/MutantNPC/Mutant_Head");
}
