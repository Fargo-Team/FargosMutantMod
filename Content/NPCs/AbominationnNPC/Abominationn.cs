using Fargowiltas.Common.Configs;
using Fargowiltas.Content.Biomes;
using Fargowiltas.Content.Items.Summons.Abom;
using Fargowiltas.Content.Items.Summons.Deviantt;
using Fargowiltas.Content.Items.Tiles;
using Fargowiltas.Content.NPCs.AbominationnNPC.Vanity;
using Fargowiltas.Content.NPCs.DevianttNPC;
using Fargowiltas.Content.NPCs.MutantNPC;
using Fargowiltas.Content.UI.Emotes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Events;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using static Fargowiltas.Fargowiltas;
using static Terraria.ModLoader.ModContent;

namespace Fargowiltas.Content.NPCs.AbominationnNPC;

[AutoloadHead]
public class Abominationn : ModNPC
{
    public static int defeatQuoteState = 0;

    public static int bossHitCount = 0;

    private int defeatQuoteTimer = 900;

    private static int ShimmerHeadIndex;
    private static Profiles.StackedNPCProfile AbomProfile;

    public SoundStyle StyxActivation = new("Fargowiltas/Assets/Sounds/StyxGazerActivate");

    public override void Load()
    {
        ShimmerHeadIndex = Mod.AddNPCHeadTexture(Type, Texture + "_Shimmer_Head");
    }

    public override ITownNPCProfile TownNPCProfile() => AbomProfile;

    public static Asset<Texture2D> Cape;
    public static Asset<Texture2D> Glow;
    public static Asset<Texture2D> StyxGazer, StyxGazerFlames;
    public static Asset<Texture2D> Arm, ArmGlow;
    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[NPC.type] = 25;
        NPCID.Sets.ExtraFramesCount[NPC.type] = 9;
        NPCID.Sets.AttackFrameCount[NPC.type] = 4;
        NPCID.Sets.DangerDetectRange[NPC.type] = 700;
        NPCID.Sets.AttackType[NPC.type] = -1;
        NPCID.Sets.AttackTime[NPC.type] = 90;
        NPCID.Sets.AttackAverageChance[NPC.type] = 30;
        NPCID.Sets.HatOffsetY[NPC.type] = 2;
        NPCID.Sets.FaceEmote[NPC.type] = ModContent.EmoteBubbleType<AbominationnEmote>();

        //NPCID.Sets.ShimmerTownTransform[Type] = true;

        NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new()
        {
            Velocity = -1f,
            Direction = -1
        };
        NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

        NPC.Happiness.SetBiomeAffection<SkyBiome>(AffectionLevel.Love);
        NPC.Happiness.SetBiomeAffection<SnowBiome>(AffectionLevel.Dislike);
        NPC.Happiness.SetBiomeAffection<OceanBiome>(AffectionLevel.Hate);

        NPC.Happiness.SetNPCAffection<Mutant>(AffectionLevel.Love);

        NPC.Happiness.SetNPCAffection<Deviantt>(AffectionLevel.Like); // set to love in 1.4.5
        /*
        NPC.Happiness.SetNPCAffection(NPCID.Pirate, AffectionLevel.Like);
        NPC.Happiness.SetNPCAffection(NPCID.Steampunker, AffectionLevel.Like);
        NPC.Happiness.SetNPCAffection(NPCID.Cyborg, AffectionLevel.Like);
        NPC.Happiness.SetNPCAffection(NPCID.DD2Bartender, AffectionLevel.Like);
        NPC.Happiness.SetNPCAffection(NPCID.SantaClaus, AffectionLevel.Like);
        */
        NPC.Happiness.SetNPCAffection(NPCID.Princess, AffectionLevel.Dislike);
        //NPC.Happiness.SetNPCAffection(NPCID.PartyGirl, AffectionLevel.Dislike);
        //NPC.Happiness.SetNPCAffection(NPCID.Angler, AffectionLevel.Dislike);

        //NPC.Happiness.SetNPCAffection(NPCID.Nurse, AffectionLevel.Hate);
        //NPC.Happiness.SetNPCAffection(NPCID.Mechanic, AffectionLevel.Hate);
        NPC.Happiness.SetNPCAffection(NPCID.GoblinTinkerer, AffectionLevel.Hate);

        //NPCHappiness.Get(NPCID.Princess).SetNPCAffection(NPCType<Abominationn>(), AffectionLevel.Like);
        //NPCHappiness.Get(NPCID.Cyborg).SetNPCAffection(NPCType<Abominationn>(), AffectionLevel.Like);
        //NPCHappiness.Get(NPCID.Angler).SetNPCAffection(NPCType<Abominationn>(), AffectionLevel.Dislike);

        NPC.AddDebuffImmunities(new List<int>()
        {
             BuffID.Suffocation
        });

        AbomProfile = new Profiles.StackedNPCProfile(
            new Profiles.DefaultNPCProfile(Texture, NPCHeadLoader.GetHeadSlot(HeadTexture), null),
            new Profiles.DefaultNPCProfile(Texture + "_Shimmer", ShimmerHeadIndex, null)
        );

        if (Main.netMode != NetmodeID.Server)
        {
            Cape = Request<Texture2D>("Fargowiltas/Content/NPCs/AbominationnNPC/AbominationnCape");
            Glow = Request<Texture2D>("Fargowiltas/Content/NPCs/AbominationnNPC/Abominationn_glow");
            StyxGazer = Request<Texture2D>("Fargowiltas/Content/NPCs/AbominationnNPC/StyxGazer");
            StyxGazerFlames = Request<Texture2D>("Fargowiltas/Content/NPCs/AbominationnNPC/StyxGazerFlames");
            Arm = Request<Texture2D>("Fargowiltas/Content/NPCs/AbominationnNPC/AbominationnArm");
            ArmGlow = Request<Texture2D>("Fargowiltas/Content/NPCs/AbominationnNPC/AbominationnArm_glow");
        }
    }

    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
    {
        bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky,
            new FlavorTextBestiaryInfoElement(Fargowiltas.SoulsMod != null ? "Mods.Fargowiltas.NPCs.Abominationn.BestiarySoulsEnabled" : "Mods.Fargowiltas.NPCs.Abominationn.Bestiary")
        });
    }

    public override void SetDefaults()
    {
        NPC.townNPC = true;
        NPC.friendly = true;
        NPC.width = 52;
        NPC.height = 66;
        NPC.aiStyle = NPCAIStyleID.Passive;
        NPC.damage = 10;
        NPC.defense = /*NPC.downedMoonlord ? 50 :*/ 15;
        NPC.lifeMax = /*NPC.downedMoonlord ? 5000 : Main.hardMode ? 1000 :*/ 250;
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
        NPC.knockBackResist = 0.5f;
        NPC.dontTakeDamageFromHostiles = true;
        AnimationType = NPCID.Guide;
    }

    public override bool CanTownNPCSpawn(int numTownNPCs)
    {
        Mod souls = Fargowiltas.SoulsMod;
        if (souls != null && ((bool)souls.Call("MutantAlive") || (bool)souls.Call("AbomAlive")))
        {
            return false;
        }
        return FargoServerConfig.Instance.Abom && NPC.downedGoblins && !FargoUtils.AnyBossAlive();
    }

    public override bool CanGoToStatue(bool toKingStatue) => toKingStatue;

    public bool shouldDrawStyxGazer;

    //public int targetIndex = -1;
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

        bool shouldBrandish = NPC.DistanceSQ(Main.LocalPlayer.Center) / 10 <= 2500;
        if (shouldBrandish)
            shouldDrawStyxGazer = true;
        else
            shouldDrawStyxGazer = false;

        if (shouldDrawStyxGazer && StyxFrame == 1 && Main.netMode != NetmodeID.Server)
            SoundEngine.PlaySound(StyxActivation with { Volume = 0.3f, PauseBehavior = PauseBehavior.PauseWithGame }, NPC.Center);

        Lighting.AddLight(NPC.Top, TorchID.Orange);

        if (StyxFrame > 0)
            Lighting.AddLight(NPC.Center, TorchID.Yellow);
    }

    public override void ModifyTypeName(ref string typeName)
    {
        typeName = Language.GetTextValue("Mods.Fargowiltas.NPCs.Abominationn.DisplayName");
    }

    public override void ChatBubblePosition(ref Vector2 position, ref SpriteEffects spriteEffects)
    {
        position.Y += 28;
        if (spriteEffects == SpriteEffects.None)
            position.X -= 12;
        else
            position.X += 12;
    }

    public override void EmoteBubblePosition(ref Vector2 position, ref SpriteEffects spriteEffects)
    {
        position.Y += 24;
        if (spriteEffects == SpriteEffects.None)
            position.X -= 8;
        else
            position.X += 8;
    }

    public override string GetChat()
    {
        Mod souls = Fargowiltas.SoulsMod;
        WeightedRandom<string> dialogue = new();
        if (NPC.homeless && defeatQuoteState != (int)DefeatQuote.None && souls != null && (bool)souls.Call("DownedAbom"))
        {
            switch ((DefeatQuote)defeatQuoteState)
            {
                case DefeatQuote.Defeat: dialogue.Add(AbomChat("Defeat"), 100000); break;
                case DefeatQuote.DefeatNohit: dialogue.Add(AbomChat("DefeatNohit"), 100000); break;
                case DefeatQuote.Eternity: dialogue.Add(AbomChat("EternityDefeat"), 100000); break;
                case DefeatQuote.EternityNohit: dialogue.Add(AbomChat("EternityNohit"), 100000); break;
                case DefeatQuote.MasochistDefeat: dialogue.Add(AbomChat("MasochistDefeat", bossHitCount), 100000); break;
                case DefeatQuote.MasochistNohit: dialogue.Add(AbomChat("MasochistNohit"), 100000); break;
            }
            defeatQuoteState = (int)DefeatQuote.None;
            bossHitCount = 0;
        }

        foreach (var value in Language.FindAll(Lang.CreateDialogFilter("Mods.Fargowiltas.NPCs.Abominationn.Chat.Generic")).Select(item => item.Value).ToList())
            dialogue.Add(value);

        if (Main.hardMode)
            dialogue.Add(AbomChat("DownedWOF"), 1.5f);   

        if (NPC.downedMoonlord)
            dialogue.Add(AbomChat("DownedML"), 2.5f);

        if (souls != null)
            SoulsModDialogues(dialogue, souls);

        if (Main.LocalPlayer.ZoneGraveyard)
            dialogue.Add(AbomChat("Graveyard"));

        if (Main.bloodMoon)
            dialogue.Add(AbomChat("BloodMoon"));

        if (Main.snowMoon)
            dialogue.Add(AbomChat("FrostMoon"));

        if (Main.pumpkinMoon)
            dialogue.Add(AbomChat("PumpkinMoon"));

        if (DD2Event.Ongoing)
            dialogue.Add(AbomChat("OOA"));

        switch (Main.invasionType)
        {
            case InvasionID.GoblinArmy: dialogue.Add(AbomChat("GoblinArmy")); break;
            case InvasionID.PirateInvasion: dialogue.Add(AbomChat("PirateInvasion")); break;
            case InvasionID.MartianMadness: dialogue.Add(AbomChat("Martian")); break;
            case InvasionID.SnowLegion: dialogue.Add(AbomChat("FrostLegion")); break;
        }

        int partyGirl = NPC.FindFirstNPC(NPCID.PartyGirl);
        if (BirthdayParty.PartyIsUp)
        {
            if (partyGirl >= 0)
                dialogue.Add(AbomChat("Party"));
            else
                dialogue.Add(AbomChat("PartyWithoutPartyGirl"));
        }

        if (Main.LocalPlayer.numberOfDeathsPVE == 0)
        {
            dialogue.Add(AbomChat("NoDeaths"));
        }
        else
        {   
            if (souls == null)
                dialogue.Add(AbomChat("YesDeaths", Main.LocalPlayer.numberOfDeathsPVE));
            else
            {
                if ((bool)souls.Call("DownedAbom"))
                {
                    dialogue.Add(AbomChat("PostAbomDeaths", Main.LocalPlayer.numberOfDeathsPVE));
                }
                else
                    dialogue.Add(AbomChat("YesDeaths", Main.LocalPlayer.numberOfDeathsPVE));
            }
        }

        int matthewEquipID = EquipLoader.GetEquipSlot(Mod, "MatthewVanity", EquipType.Head);
        if (Main.LocalPlayer.head == matthewEquipID || Main.LocalPlayer.armor[10].headSlot == matthewEquipID)
            dialogue.Add(AbomChat("Matthew"), 3.75f);

        int golfer = NPC.FindFirstNPC(NPCID.Golfer);
        if (golfer != -1)
            dialogue.Add(AbomChat("Golfer"));

        int mutant = NPC.FindFirstNPC(ModContent.NPCType<Mutant>());
        if (mutant != 0)
        {
            dialogue.Add(AbomChat("Mutant1"));
            dialogue.Add(AbomChat("Mutant2"));
        }
        int devi = NPC.FindFirstNPC(NPCType<Deviantt>());
        if (devi >= 0)
        {
            dialogue.Add(AbomChat("Deviantt1"));
            dialogue.Add(AbomChat("Deviantt2"));
        }

        return dialogue;
    }

    public static void SoulsModDialogues(WeightedRandom<string> dialogue, Mod souls)
    {
        if (FargoWorld.EternityMode && !FargoWorld.MasochistMode)
            dialogue.Add(AbomChat("EternityMode"));

        if (FargoWorld.EternityMode && FargoWorld.MasochistMode)
            dialogue.Add(AbomChat("MasochistMode"));

        if ((bool)souls.Call("DownedMutant"))
            dialogue.Add(AbomChat("DownedMutant"), 4f);
        else if ((bool)souls.Call("DownedAbom"))
            dialogue.Add(AbomChat("DownedAbom"), 4f);
        else if ((bool)souls.Call("DownedEri"))
            dialogue.Add(AbomChat("DownedEridanus"), 4f);
        else if ((bool)souls.Call("DownedDevi"))
            dialogue.Add(AbomChat("DownedDevi"), 4f);

        if ((bool)souls.Call("NekomiArmor"))
            dialogue.Add(AbomChat("NekomiArmor"), 2.75f);

        if ((bool)souls.Call("StyxArmor"))
            dialogue.Add(AbomChat("StyxArmor"), 2.75f);

        if ((bool)souls.Call("EridanusArmor"))
            dialogue.Add(AbomChat("EridanusArmor"), 2.75f);

        if ((bool)souls.Call("MutantArmor"))
            dialogue.Add(AbomChat("EternalArmor"), 2.75f);
    }

    public override void SetChatButtons(ref string button, ref string button2)
    {
        button = Language.GetTextValue("LegacyInterface.28");
        button2 = Language.GetTextValue("Mods.Fargowiltas.NPCs.Abominationn.CancelEvent");
    }

    public const string ShopName = "Shop";

    public override void OnChatButtonClicked(bool firstButton, ref string shopName)
    {
        if (firstButton)
        {
            shopName = ShopName;
        }
        else
        {
            if (!NPC.downedTowers && NPC.LunarApocalypseIsUp)
            {
                bool canClear = Fargowiltas.TryClearEvents(out bool didClearSomething);
                if (canClear && Main.netMode == NetmodeID.MultiplayerClient)
                {
                    var netMessage = Mod.GetPacket();
                    netMessage.Write((byte)PacketID.AbomClearEvent);
                    netMessage.Send();
                }

                if (didClearSomething)
                {
                    WeightedRandom<string> pillarFail2 = new();
                    foreach (var value in Language.FindAll(Lang.CreateDialogFilter("Mods.Fargowiltas.NPCs.Abominationn.Chat.PillarCancel")).Select(item => item.Value).ToList())
                        pillarFail2.Add(value);
                    Main.npcChatText = pillarFail2;
                }
                else
                {
                    WeightedRandom<string> pillarFail = new();
                    foreach (var value in Language.FindAll(Lang.CreateDialogFilter("Mods.Fargowiltas.NPCs.Abominationn.Chat.PillarFail")).Select(item => item.Value).ToList())
                        pillarFail.Add(value);
                    Main.npcChatText = pillarFail;
                }
            }

            else if (Fargowiltas.IsEventOccurring)
            {
                bool canClear = Fargowiltas.TryClearEvents(out bool didClearSomething);
                if (canClear && Main.netMode == NetmodeID.MultiplayerClient)
                {
                    var netMessage = Mod.GetPacket();
                    netMessage.Write((byte)PacketID.AbomClearEvent);
                    netMessage.Send();
                }

                WeightedRandom<string> eventClear = new();
                foreach (var value in Language.FindAll(Lang.CreateDialogFilter("Mods.Fargowiltas.NPCs.Abominationn.Chat.Canceled")).Select(item => item.Value).ToList())
                    eventClear.Add(value);
                Main.npcChatText = eventClear;
            }

            else
            {
                WeightedRandom<string> noEvent = new();
                foreach (var value in Language.FindAll(Lang.CreateDialogFilter("Mods.Fargowiltas.NPCs.Abominationn.Chat.NoEvent")).Select(item => item.Value).ToList())
                    noEvent.Add(value);
                Main.npcChatText = noEvent;
            }
        }
    }

    public override void AddShops()
    {
        Condition siblingPylonCondition = new("Mods.Fargowiltas.Conditions.SiblingPylon", () => Condition.NpcIsPresent(NPCType<Deviantt>()).Predicate.Invoke() && Condition.NpcIsPresent(NPCType<Mutant>()).Predicate.Invoke());
        var npcShop = new NPCShop(Type, ShopName)
            .Add(new Item(ItemType<PartyInvite>()) { shopCustomPrice = Item.buyPrice(copper: 10000) })
            .Add(new Item(ItemType<WeatherBalloon>()) { shopCustomPrice = Item.buyPrice(copper: 20000) })
            .Add(new Item(ItemType<Anemometer>()) { shopCustomPrice = Item.buyPrice(copper: 30000) })
            .Add(new Item(ItemType<ForbiddenScarab>()) { shopCustomPrice = Item.buyPrice(copper: 30000) })
            .Add(new Item(ItemType<SlimyBarometer>()) { shopCustomPrice = Item.buyPrice(copper: 40000) })
            .Add(new Item(ItemID.BloodMoonStarter) { shopCustomPrice = Item.buyPrice(copper: 50000) })
            .Add(new Item(ItemType<BloodSushiPlatter>()) { shopCustomPrice = Item.buyPrice(copper: 200000) }, new Condition("Mods.Fargowiltas.Conditions.BloodNautDown", () => Main.hardMode && FargoWorld.DownedBools["dreadnautilus"]))
            .Add(new Item(ItemID.GoblinBattleStandard) { shopCustomPrice = Item.buyPrice(copper: 60000) })
            .Add(new Item(ItemID.SnowGlobe) { shopCustomPrice = Item.buyPrice(copper: 150000) }, Condition.Hardmode)
            .Add(new Item(ItemID.PirateMap) { shopCustomPrice = Item.buyPrice(copper: 200000) }, Condition.DownedPirates)
            .Add(new Item(ItemType<PlunderedBooty>()) { shopCustomPrice = Item.buyPrice(copper: 150000) }, new Condition("Mods.Fargowiltas.Conditions.DutchmanDown", () => NPC.downedPirates && FargoWorld.DownedBools["flyingDutchman"]))
            .Add(new Item(ItemID.SolarTablet) { shopCustomPrice = Item.buyPrice(copper: 200000) }, Condition.DownedMechBossAny)
            .Add(new Item(ItemType<ForbiddenTome>()) { shopCustomPrice = Item.buyPrice(copper: 50000) }, new Condition("Mods.Fargowiltas.Conditions.MageDown", () => FargoWorld.DownedBools["darkMage"] || NPC.downedMechBossAny))
            .Add(new Item(ItemType<BatteredClub>()) { shopCustomPrice = Item.buyPrice(copper: 150000) }, new Condition("Mods.Fargowiltas.Conditions.OgreDown", () => FargoWorld.DownedBools["ogre"] || NPC.downedGolemBoss))
            .Add(new Item(ItemType<BetsyEgg>()) { shopCustomPrice = Item.buyPrice(copper: 400000) }, new Condition("Mods.Fargowiltas.Conditions.BetsyDown", () => FargoWorld.DownedBools["betsy"]))
            .Add(new Item(ItemID.PumpkinMoonMedallion) { shopCustomPrice = Item.buyPrice(copper: 500000) }, Condition.DownedPumpking)
            .Add(new Item(ItemType<HeadofMan>()) { shopCustomPrice = Item.buyPrice(copper: 200000) }, new Condition("Mods.Fargowiltas.Conditions.HorsemanDown", () => FargoWorld.DownedBools["headlessHorseman"]))
            .Add(new Item(ItemType<SpookyBranch>()) { shopCustomPrice = Item.buyPrice(copper: 200000) }, Condition.DownedMourningWood)
            .Add(new Item(ItemType<SuspiciousLookingScythe>()) { shopCustomPrice = Item.buyPrice(copper: 300000) }, Condition.DownedPumpking)
            .Add(new Item(ItemID.NaughtyPresent) { shopCustomPrice = Item.buyPrice(copper: 500000) }, Condition.DownedIceQueen)
            .Add(new Item(ItemType<FestiveOrnament>()) { shopCustomPrice = Item.buyPrice(copper: 200000) }, Condition.DownedEverscream)
            .Add(new Item(ItemType<NaughtyList>()) { shopCustomPrice = Item.buyPrice(copper: 200000) }, Condition.DownedSantaNK1)
            .Add(new Item(ItemType<IceKingsRemains>()) { shopCustomPrice = Item.buyPrice(copper: 300000) }, Condition.DownedIceQueen)
            .Add(new Item(ItemType<RunawayProbe>()) { shopCustomPrice = Item.buyPrice(copper: 500000) }, Condition.DownedGolem)
            .Add(new Item(ItemType<MartianMemoryStick>()) { shopCustomPrice = Item.buyPrice(copper: 300000) }, Condition.DownedMartians)
            .Add(new Item(ItemType<PillarSummon>()) { shopCustomPrice = Item.buyPrice(copper: 750000) }, new Condition("Mods.Fargowiltas.Conditions.PillarsDown", () => NPC.downedTowers))
            .Add(new Item(ItemType<AbominationnScythe>()) { shopCustomPrice = Item.buyPrice(copper: 50000) }, new Condition("Mods.Fargowiltas.Conditions.PillarsDown", () => NPC.downedTowers))
            .Add(new Item(ItemType<SpacePylon>()), Condition.HappyEnoughToSellPylons, siblingPylonCondition)

        ;

        npcShop.Register();
    }

    public override void TownNPCAttackStrength(ref int damage, ref float knockback)
    {
        damage = NPC.downedMoonlord ? 150 : 20;
        knockback = NPC.downedMoonlord ? 10f : 4f;
    }

    public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
    {
        cooldown = 30;
    }

    public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
    {
        projType = ProjectileType<AbominationnRocket>();
        attackDelay = 1;
    }

    public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
    {
        multiplier = 12f;
        randomOffset = 2f;
    }

    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        //npcLoot.Add(ItemDropRule.Common(ItemType<CrabSizedGlasses>(), 10));
    }
    public override void HitEffect(NPC.HitInfo hit)
    {
        if (NPC.life <= 0)
        {
            /*for (int k = 0; k < 28; k++)
            {
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Pumpkin, 2.5f * hit.HitDirection, -2.5f, Scale: 0.8f);
            }

            if (Main.netMode != NetmodeID.Server)
            {
                for (int i = 1; i <= 5; i++)
                {
                    Vector2 pos = NPC.position + new Vector2(Main.rand.Next(NPC.width - 8), Main.rand.Next(NPC.height / 2));
                    Gore.NewGore(NPC.GetSource_Death(), pos, NPC.velocity, Find<ModGore>("Fargowiltas", $"AbomGore{i}").Type);
                }
            }*/
        }
        else
        {
            for (int k = 0; k < 8; k++)
            {
                Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Pumpkin, hit.HitDirection, -1f, Scale: 0.6f);
            }
        }
    }

    public override bool UsesPartyHat()
    {
        return !NPC.IsShimmerVariant;
    }

    public void HandleCapeAnimation(int frameType, bool windy = false)
    {
        if (CapeFrameX != (windy ? frameType + 1 : frameType))
        {
            CapeFrameX = (windy ? frameType + 1 : frameType);
            CapeFrameY = 0;
        }
    }

    enum CapeAnimationID
    {
        Idle,
        WindyIdle,
        Walking,
        Falling,
        Attacking
    }

    public override void FindFrame(int frameHeight)
    {
        base.FindFrame(frameHeight);
        Tile? tile = NPC.IsABestiaryIconDummy ? null : Main.tile[(int)NPC.Center.X / 16, (int)NPC.Center.Y / 16];
        bool shouldFlourishCape = tile.HasValue && Main.WindyEnoughForKiteDrops
            && !(tile.Value.WallType > WallID.None && !WallID.Sets.AllowsWind[tile.Value.WallType])
            && (((int)NPC.Center.Y / 16)! < Main.worldSurface);

        #region cape
        switch (CapeFrameX)
        {
            case (int)CapeAnimationID.Idle:
                {
                    CapeFrameX = CapeFrameY = 0;
                    CapeFrameCounter = 0;
                }
                break;

            case (int)CapeAnimationID.WindyIdle:
                {
                    if (++CapeFrameCounter >= 6)
                    {
                        CapeFrameCounter = 0;
                        if (++CapeFrameY >= 4)
                            CapeFrameY = 0;
                    }
                }
                break;

            case (int)CapeAnimationID.Walking:
                {
                    if (++CapeFrameCounter >= 6)
                    {
                        CapeFrameCounter = 0;
                        if (++CapeFrameY >= 4)
                            CapeFrameY = 0;
                    }
                }
                break;

            case (int)CapeAnimationID.Falling:
                {
                    if (++CapeFrameCounter >= 6)
                    {
                        CapeFrameCounter = 0;
                        if (++CapeFrameY >= 4)
                            CapeFrameY = 0;
                    }
                }
                break;

            case (int)CapeAnimationID.Attacking:
                {
                    if (++CapeFrameCounter >= 6)
                    {
                        CapeFrameCounter = 0;
                        if (++CapeFrameY >= 6)
                            CapeFrameY = 0;
                    }
                }
                break;

        }

        //Main.NewText(NPC.ai[0]);



        if (NPC.velocity.Y != 0) // falling
            HandleCapeAnimation((int)CapeAnimationID.Falling);

        /*
        else if (NPC.ai[0] == 10f || NPC.ai[0] == 13f)
        {
            if (++ArmFrameCounter >= 6)
            {
                ArmFrameCounter = 0;
                if (++ArmFrame >= 3)
                    ArmFrame = 0;
            }
            HandleCapeAnimation((int)CapeAnimationID.Attacking);
        }
        */
        else if (NPC.velocity.X != 0)
            HandleCapeAnimation((int)CapeAnimationID.Walking);
        else if (NPC.velocity.Length() == 0)
            HandleCapeAnimation((int)CapeAnimationID.Idle, shouldFlourishCape);
        #endregion

        if (shouldDrawStyxGazer)
        {
            if (++StyxFrameCounter >= 4)
            {
                StyxFrameCounter = 0;
                if (++StyxFrame >= 8)
                    StyxFrame = 3;
            }
        }
        else
        {
            if (++StyxFrameCounter >= 4)
            {
                StyxFrameCounter = 0;
                if (--StyxFrame <= 0)
                    StyxFrame = 0;
            }
        }

        /*
        if (targetIndex != -1)
        {
            if (NPC.frame.Y < frameHeight * 21)
                NPC.frame.Y = frameHeight * 24;
            if (++ArmFrameCounter >= 4)
            {
                ArmFrameCounter = 0;
                if (++ArmFrame >= 4)
                    ArmFrame = 3; //hold
            }
        }
        else
            ArmFrame = 0;
        */
    }

    public int CapeFrameCounter, CapeFrameX, CapeFrameY;
    public int StyxFrameCounter, StyxFrame;
    public int ArmFrameCounter, ArmFrame;
    public override bool PreDraw(SpriteBatch sb, Vector2 screenPos, Color drawColor)
    {
        Texture2D texture = (Texture2D)TownNPCProfile().GetTextureNPCShouldUse(NPC);
        bool flip = NPC.direction == 1;
        Rectangle rectangle = new(58 * (flip? 1 : 0), NPC.frame.Y, 58, NPC.frame.Height);
        Vector2 origin = rectangle.Size() / 2f;
        SpriteEffects effects = flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        Vector2 position = NPC.Center - screenPos + new Vector2(6 * NPC.direction, 1 + NPC.gfxOffY);

        if (NPC.IsABestiaryIconDummy)
            position += screenPos;

        Rectangle capeRect = new(54 * CapeFrameX, 72 * CapeFrameY, 54, 72);
        Vector2 capeOrigin = capeRect.Size() / 2f;

        Vector2 capePosition = position - new Vector2(31 * NPC.direction, 0);
        float CapeRotation = 0;

        sb.Draw(Cape.Value, capePosition, capeRect, drawColor, CapeRotation, capeOrigin, NPC.scale, effects, 0);

        Vector2 styxFlamesPosition = position + GetFlamesPosition(NPC.frame.Y / NPC.frame.Height);
        Rectangle styxFlamesRect = new(0, 72 * StyxFrame, 72, 72);
        Vector2 styxFlamesOrigin = styxFlamesRect.Size() / 2f;

        sb.Draw(StyxGazer.Value, position, rectangle, drawColor, NPC.rotation, origin, NPC.scale, SpriteEffects.None, 0);
        if (StyxFrame != 0)
            sb.Draw(StyxGazerFlames.Value, styxFlamesPosition, styxFlamesRect, NPC.GetAlpha(Color.White), NPC.rotation, styxFlamesOrigin, NPC.scale, effects, 0);

        sb.Draw(texture, position, rectangle, drawColor, NPC.rotation, origin, NPC.scale, SpriteEffects.None, 0);
        sb.Draw(Glow.Value, position, rectangle, NPC.GetAlpha(Color.White), NPC.rotation, origin, NPC.scale, SpriteEffects.None, 0);

        return false;
    }

    public Vector2 GetFlamesPosition(int currentFrame)
    {
        Vector2 position = currentFrame switch
        {
            0 => new(4, 2),
            1 => new(2, 0), // im falling!
            // walking
            2 => new(2, 4),
            3 or 4 or 5 or 6 => new(1, 4),
            7 => new(2, 4),
            8 => new(2, 2),
            9 or 10 or 11 => new(4, 2),
            12 or 13 or 14 or 15 => new(4, 4),
            16 or 17 => new(4, 2),
            18 => new(4, -2), // im sitting!

            // blinking
            19 or 20 => new(4, 2),

            // firing da cannon
            21 or 22 or 23 or 24 => new(4, 2),
            _ => new(4, 2),
        };
        position.X += 1;
        position.X *= NPC.direction;
        return position;
    }

    private static string AbomChat(string key, params object[] args) => Language.GetTextValue($"Mods.Fargowiltas.NPCs.Abominationn.Chat.{key}", args);
}
