using Fargowiltas.Common.Configs;
using Fargowiltas.Content.Items.Explosives;
using Fargowiltas.Content.Items.Summons.SwarmSummons.Energizers;
using Fargowiltas.Content.Items.Tiles;
using Fargowiltas.Content.NPCs.SquirrelNPC;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Map;
using Terraria.ModLoader;
using static Fargowiltas.Fargowiltas;
using static Terraria.ModLoader.ModContent;

namespace Fargowiltas.Content.NPCs;

public class FargoGlobalNPC : GlobalNPC
{
    public static int LastWoFIndex = -1;
    public static int WoFDirection = 0;

    internal bool PillarSpawn = true;
    internal bool SwarmActive;
    internal bool PandoraActive;
    //internal bool DestroyerSwarm = false;

    public static int dungeonGuardian = -1;
    public static int darkMage = -1;
    public static int Boss = -1;

    public bool FirstFrame = true;
    public bool woodDrop;

    public override bool InstancePerEntity => true;

    #region moon event drop fixes

    public override void Load()
    {
        On_Conditions.PumpkinMoonDropGatingChance.CanDrop += PMoonDropOverride;
        On_Conditions.FrostMoonDropGatingChance.CanDrop += FMoonDropOverride;
    }

    public override void Unload()
    {
        On_Conditions.PumpkinMoonDropGatingChance.CanDrop -= PMoonDropOverride;
        On_Conditions.FrostMoonDropGatingChance.CanDrop -= FMoonDropOverride;
    }

    public bool PMoonDropOverride(On_Conditions.PumpkinMoonDropGatingChance.orig_CanDrop orig, Conditions.PumpkinMoonDropGatingChance self, DropAttemptInfo info)
    {
        if (info.npc.type is NPCID.MourningWood or NPCID.Pumpking or NPCID.HeadlessHorseman && !Main.IsItDay() && !Main.pumpkinMoon)
        {
            int simulatedWaveCounter = 12; //drop chance acts like it would be wave 12 (minimum for weapon drops)
            //for this reason, we also intentionally exclude trophies (needs wave 15+)

            if (Main.expertMode)
            {
                simulatedWaveCounter += 5;
            }
            int num2 = (int)((double)(24 - simulatedWaveCounter) / 2.5);
            if (Main.expertMode)
            {
                num2--;
            }
            if (num2 < 1)
            {
                num2 = 1;
            }
            return info.player.RollLuck(num2) == 0;
        }

        return orig(self, info);
    }

    public bool FMoonDropOverride(On_Conditions.FrostMoonDropGatingChance.orig_CanDrop orig, Conditions.FrostMoonDropGatingChance self, DropAttemptInfo info)
    {
        if (info.npc.type is NPCID.Everscream or NPCID.SantaNK1 or NPCID.IceQueen && !Main.IsItDay() && !Main.pumpkinMoon)
        {
            int simulatedWaveCounter = 14; //drop chance acts like it would be wave 14 (minimum for weapon drops)
            //for this reason, we also intentionally exclude trophies (needs wave 15+)

            if (Main.expertMode)
            {
                simulatedWaveCounter += 5;
            }
            int num2 = (int)((double)(28 - simulatedWaveCounter) / 2.5);
            if (Main.expertMode)
            {
                num2 -= 2;
            }
            if (num2 < 1)
            {
                num2 = 1;
            }
            return info.player.RollLuck(num2) == 0;
        }

        return orig(self, info);
    }
    #endregion

    public override void ResetEffects(NPC npc)
    {
        woodDrop = false;
    }
    public override bool CanHitNPC(NPC npc, NPC target)
    {
        if (target.dontTakeDamage && target.type == NPCType<Squirrel>())
            return false;

        if (target.friendly && FargoServerConfig.Instance.SaferBoundNPCs && (target.type == NPCID.BoundGoblin || target.type == NPCID.BoundMechanic || target.type == NPCID.WebbedStylist || target.type == NPCID.BoundWizard || target.type == NPCID.BartenderUnconscious || target.type == NPCID.GolferRescue))
            return false;
        return base.CanHitNPC(npc, target);
    }
    public override void SetDefaults(NPC entity)
    {
        #region Stat Sliders
        FargoServerConfig config = FargoServerConfig.Instance;
        bool isBoss = entity.CountsAsBoss() || entity.type is NPCID.EaterofWorldsBody or NPCID.EaterofWorldsTail;
        if ((config.EnemyHealth != 1 || config.BossHealth != 1) && !entity.townNPC && !entity.CountsAsACritter && entity.lifeMax >= 10)
        {
            bool useBoss = config.BossHealth > config.EnemyHealth && // only relevant if boss health is higher than enemy health
                (isBoss || (config.BossApplyToAllWhenAlive && FargoUtils.AnyBossAlive()));

            if (useBoss)
                entity.lifeMax = (int)Math.Round(entity.lifeMax * config.BossHealth);
            else
                entity.lifeMax = (int)Math.Round(entity.lifeMax * config.EnemyHealth);
        }
        if (isBoss && config.EasySummons)
        {
            entity.DiscourageDespawn(60 * 10);
        }
        #endregion Stat Sliders
    }
    public override void OnSpawn(NPC npc, IEntitySource source)
    {
        if (npc.CountsAsBoss())
        {
            Boss = npc.whoAmI;
        }
        switch (npc.type)
        {
            case NPCID.DungeonGuardian:
                dungeonGuardian = npc.whoAmI;
                break;

            case NPCID.DD2DarkMageT1:
                darkMage = npc.whoAmI;
                break;

            case NPCID.CultistBoss:
                if (source is EntitySource_BossSpawn e && e.Context == "PreventLunarPillars")
                {
                    PillarSpawn = false;
                }
                break;
        }
    }
    public override bool PreAI(NPC npc)
    {
        if (npc.CountsAsBoss())
        {
            Boss = npc.whoAmI;
        }
        if (npc.townNPC && npc.homeTileX == -1 && npc.homeTileY == -1)
        {
            bool hasRoom = WorldGen.TownManager.HasRoom(npc.type, out Point homePoint);
            if (hasRoom && homePoint.X > 0 && homePoint.Y > 0)
            {
                int x = homePoint.X;
                int y = homePoint.Y - 2;
                WorldGen.moveRoom(x, y, npc.whoAmI);
            }
        }

        switch (npc.type)
        {
            case NPCID.DungeonGuardian:
                dungeonGuardian = npc.whoAmI;
                break;

            case NPCID.DD2DarkMageT1:
                darkMage = npc.whoAmI;
                break;

            case NPCID.CultistBoss:
                if (npc.ai[0] == -1 && npc.ai[1] == 1) //just after spawning
                {
                    bool foundTabletNearby = Main.npc.Any(n => n.active && n.type == NPCID.CultistTablet && npc.DistanceSQ(n.Center) < 400 * 400);
                    if (!foundTabletNearby)
                    {
                        npc.ai[1] = 360;
                        npc.netUpdate = true;
                    }
                }
                break;

            /*case NPCID.MoonLordCore:
                if (npc.ai[0] == 2)
                {
                    int skipPoint = 600 - 60;
                    if (npc.ai[1] < skipPoint && npc.ai[1] % 60 == 30 && NPC.CountNPCS(npc.type) > 1)
                    {
                        npc.ai[1] = skipPoint;
                        npc.netUpdate = true;
                    }
                }
                break;*/

            default:
                break;
        }

        return base.PreAI(npc);
    }

    public override void ModifyShop(NPCShop shop)
    {

        #region Conditions
        //TODO: localization/proper text on conditions
        Condition angler5 = new("Mods.Fargowiltas.Conditions.Angler5", () => Main.LocalPlayer.anglerQuestsFinished >= 5);
        Condition angler10 = new("Mods.Fargowiltas.Conditions.Angler10", () => Main.LocalPlayer.anglerQuestsFinished >= 10);
        Condition angler15 = new("Mods.Fargowiltas.Conditions.Angler15", () => Main.LocalPlayer.anglerQuestsFinished >= 15);
        Condition angler20 = new("Mods.Fargowiltas.Conditions.Angler20", () => Main.LocalPlayer.anglerQuestsFinished >= 20);
        Condition angler25 = new("Mods.Fargowiltas.Conditions.Angler25", () => Main.LocalPlayer.anglerQuestsFinished >= 25);
        Condition angler30 = new("Mods.Fargowiltas.Conditions.Angler30", () => Main.LocalPlayer.anglerQuestsFinished >= 30);
        Condition InRockOrDirtLayerHeight = new("Mods.Fargowiltas.Conditions.InRockOrDirtLayerHeight", () => (Condition.InDirtLayerHeight.IsMet() || Condition.InRockLayerHeight.IsMet()) && !(Condition.InUndergroundDesert.IsMet() || Condition.InDungeon.IsMet()));
        #endregion


        if (FargoServerConfig.Instance.NPCSales)
        {
            //Only use "condition" if the item has a single condition, otherwise use the "conditions" array.
            void AddItem(int itemID, int customPrice = -1, Condition condition = null, Condition[] conditions = null)
            {
                if (condition != null)
                {
                    conditions = [condition];
                }
                if (conditions != null)
                {
                    if (customPrice != -1)
                        shop.Add(new Item(itemID) { shopCustomPrice = customPrice }, conditions);
                    else
                        shop.Add(itemID, conditions);
                }
                else
                {
                    if (customPrice != -1)
                        shop.Add(new Item(itemID) { shopCustomPrice = customPrice });
                    else
                        shop.Add(itemID);
                }
            }

            switch (shop.NpcType)
            {
                case NPCID.PartyGirl:
                    AddItem(ItemID.SliceOfCake, condition: Condition.BirthdayParty);
                    break;

                case NPCID.Merchant:
                    AddItem(ItemID.Seed, 3, condition: new Condition("Mods.Fargowiltas.Conditions.Seeds", () => Main.LocalPlayer.inventory.Any(i => !i.IsAir && i.useAmmo == AmmoID.Dart)));
                    break;

                case NPCID.Painter:

                    bool decorTab = true;
                    foreach (NPCShop.Entry entry in shop.Entries)
                    {
                        if (!entry.Item.IsAir && entry.Item.type == ItemID.Paintbrush)
                        {
                            decorTab = false;
                            break;
                        }
                    }

                    if (!decorTab)
                        break; //dont sell in normal tab to prevent overflow

                    AddItem(ItemID.BloodMoonRising, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.BoneWarp, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.TheCreationoftheGuide, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.TheCursedMan, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.TheDestroyer, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.Dryadisque, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.TheEyeSeestheEnd, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.FacingtheCerebralMastermind, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.GloryoftheFire, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.GoblinsPlayingPoker, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.GreatWave, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.TheGuardiansGaze, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.TheHangedMan, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.Impact, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.ThePersistencyofEyes, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.PoweredbyBirds, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.TheScreamer, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.SkellingtonJSkellingsworth, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.SparkyPainting, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.SomethingEvilisWatchingYou, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.StarryNight, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.TrioSuperHeroes, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.TheTwinsHaveAwoken, Item.buyPrice(gold: 1), condition: Condition.InDungeon);
                    AddItem(ItemID.UnicornCrossingtheHallows, Item.buyPrice(gold: 1), condition: Condition.InDungeon);

                    AddItem(ItemID.AmericanExplosive, Item.buyPrice(gold: 1), condition: InRockOrDirtLayerHeight);
                    AddItem(ItemID.CrownoDevoursHisLunch, Item.buyPrice(gold: 1), condition: InRockOrDirtLayerHeight);
                    AddItem(ItemID.Discover, Item.buyPrice(gold: 1), condition: InRockOrDirtLayerHeight);
                    AddItem(ItemID.FatherofSomeone, Item.buyPrice(gold: 1), condition: InRockOrDirtLayerHeight);
                    AddItem(ItemID.FindingGold, Item.buyPrice(gold: 1), condition: InRockOrDirtLayerHeight);
                    AddItem(ItemID.GloriousNight, Item.buyPrice(gold: 1), condition: InRockOrDirtLayerHeight);
                    AddItem(ItemID.GuidePicasso, Item.buyPrice(gold: 1), condition: InRockOrDirtLayerHeight);
                    AddItem(ItemID.Land, Item.buyPrice(gold: 1), condition: InRockOrDirtLayerHeight);
                    AddItem(ItemID.TheMerchant, Item.buyPrice(gold: 1), condition: InRockOrDirtLayerHeight);
                    AddItem(ItemID.NurseLisa, Item.buyPrice(gold: 1), condition: InRockOrDirtLayerHeight);
                    AddItem(ItemID.OldMiner, Item.buyPrice(gold: 1), condition: InRockOrDirtLayerHeight);
                    AddItem(ItemID.RareEnchantment, Item.buyPrice(gold: 1), condition: InRockOrDirtLayerHeight);
                    AddItem(ItemID.Sunflowers, Item.buyPrice(gold: 1), condition: InRockOrDirtLayerHeight);
                    AddItem(ItemID.TerrarianGothic, Item.buyPrice(gold: 1), condition: InRockOrDirtLayerHeight);
                    AddItem(ItemID.Waldo, Item.buyPrice(gold: 1), condition: InRockOrDirtLayerHeight);

                    AddItem(ItemID.DarkSoulReaper, Item.buyPrice(gold: 1), condition: Condition.InUnderworldHeight);
                    AddItem(ItemID.Darkness, Item.buyPrice(gold: 1), condition: Condition.InUnderworldHeight);
                    AddItem(ItemID.DemonsEye, Item.buyPrice(gold: 1), condition: Condition.InUnderworldHeight);
                    AddItem(ItemID.FlowingMagma, Item.buyPrice(gold: 1), condition: Condition.InUnderworldHeight);
                    AddItem(ItemID.HandEarth, Item.buyPrice(gold: 1), condition: Condition.InUnderworldHeight);
                    AddItem(ItemID.ImpFace, Item.buyPrice(gold: 1), condition: Condition.InUnderworldHeight);
                    AddItem(ItemID.LakeofFire, Item.buyPrice(gold: 1), condition: Condition.InUnderworldHeight);
                    AddItem(ItemID.LivingGore, Item.buyPrice(gold: 1), condition: Condition.InUnderworldHeight);
                    AddItem(ItemID.OminousPresence, Item.buyPrice(gold: 1), condition: Condition.InUnderworldHeight);
                    AddItem(ItemID.ShiningMoon, Item.buyPrice(gold: 1), condition: Condition.InUnderworldHeight);
                    AddItem(ItemID.Skelehead, Item.buyPrice(gold: 1), condition: Condition.InUnderworldHeight);
                    AddItem(ItemID.TrappedGhost, Item.buyPrice(gold: 1), condition: Condition.InUnderworldHeight);

                    //deserttt
                    AddItem(ItemID.AndrewSphinx, Item.buyPrice(gold: 1), condition: Condition.InUndergroundDesert);
                    AddItem(ItemID.WatchfulAntlion, Item.buyPrice(gold: 1), condition: Condition.InUndergroundDesert);
                    AddItem(ItemID.BurningSpirit, Item.buyPrice(gold: 1), condition: Condition.InUndergroundDesert);
                    AddItem(ItemID.JawsOfDeath, Item.buyPrice(gold: 1), condition: Condition.InUndergroundDesert);
                    AddItem(ItemID.TheSandsOfSlime, Item.buyPrice(gold: 1), condition: Condition.InUndergroundDesert);
                    AddItem(ItemID.SnakesIHateSnakes, Item.buyPrice(gold: 1), condition: Condition.InUndergroundDesert);
                    AddItem(ItemID.LifeAboveTheSand, Item.buyPrice(gold: 1), condition: Condition.InUndergroundDesert);
                    AddItem(ItemID.Oasis, Item.buyPrice(gold: 1), condition: Condition.InUndergroundDesert);
                    AddItem(ItemID.PrehistoryPreserved, Item.buyPrice(gold: 1), condition: Condition.InUndergroundDesert);
                    AddItem(ItemID.AncientTablet, Item.buyPrice(gold: 1), condition: Condition.InUndergroundDesert);
                    AddItem(ItemID.Uluru, Item.buyPrice(gold: 1), condition: Condition.InUndergroundDesert);
                    AddItem(ItemID.VisitingThePyramids, Item.buyPrice(gold: 1), condition: Condition.InUndergroundDesert);
                    AddItem(ItemID.BandageBoy, Item.buyPrice(gold: 1), condition: Condition.InUndergroundDesert);
                    AddItem(ItemID.DivineEye, Item.buyPrice(gold: 1), condition: Condition.InUndergroundDesert);
                    break;

                case NPCID.Demolitionist:
                    AddItem(ItemType<BoomShuriken>(), Item.buyPrice(0, 0, 2, 50));
                    break;

                case NPCID.Steampunker:
                    AddItem(ItemID.PurpleSolution, conditions: [Condition.CrimsonWorld, Condition.InGraveyard]);
                    AddItem(ItemID.RedSolution, conditions: [Condition.CorruptWorld, Condition.InGraveyard]);
                    break;

                case NPCID.DyeTrader:
                    AddItem(ItemID.RedDye, condition: new Condition("Mods.Fargowiltas.Conditions.RedHusk", () => Main.LocalPlayer.GetModPlayer<FargoPlayer>().FirstDyeIngredients["RedHusk"]));
                    AddItem(ItemID.OrangeDye, condition: new Condition("Mods.Fargowiltas.Conditions.OrangeBloodroot", () => Main.LocalPlayer.GetModPlayer<FargoPlayer>().FirstDyeIngredients["OrangeBloodroot"]));
                    AddItem(ItemID.YellowDye, condition: new Condition("Mods.Fargowiltas.Conditions.YellowMarigold", () => Main.LocalPlayer.GetModPlayer<FargoPlayer>().FirstDyeIngredients["YellowMarigold"]));
                    AddItem(ItemID.LimeDye, condition: new Condition("Mods.Fargowiltas.Conditions.LimeKelp", () => Main.LocalPlayer.GetModPlayer<FargoPlayer>().FirstDyeIngredients["LimeKelp"]));
                    AddItem(ItemID.GreenDye, condition: new Condition("Mods.Fargowiltas.Conditions.GreenMushroom", () => Main.LocalPlayer.GetModPlayer<FargoPlayer>().FirstDyeIngredients["GreenMushroom"]));
                    AddItem(ItemID.TealDye, condition: new Condition("Mods.Fargowiltas.Conditions.TealMushroom", () => Main.LocalPlayer.GetModPlayer<FargoPlayer>().FirstDyeIngredients["TealMushroom"]));
                    AddItem(ItemID.CyanDye, condition: new Condition("Mods.Fargowiltas.Conditions.CyanHusk", () => Main.LocalPlayer.GetModPlayer<FargoPlayer>().FirstDyeIngredients["CyanHusk"]));
                    AddItem(ItemID.SkyBlueDye, condition: new Condition("Mods.Fargowiltas.Conditions.SkyBlueFlower", () => Main.LocalPlayer.GetModPlayer<FargoPlayer>().FirstDyeIngredients["SkyBlueFlower"]));
                    AddItem(ItemID.BlueDye, condition: new Condition("Mods.Fargowiltas.Conditions.BlueBerries", () => Main.LocalPlayer.GetModPlayer<FargoPlayer>().FirstDyeIngredients["BlueBerries"]));
                    AddItem(ItemID.PurpleDye, condition: new Condition("Mods.Fargowiltas.Conditions.PurpleMucos", () => Main.LocalPlayer.GetModPlayer<FargoPlayer>().FirstDyeIngredients["PurpleMucos"]));
                    AddItem(ItemID.VioletDye, condition: new Condition("Mods.Fargowiltas.Conditions.VioletHusk", () => Main.LocalPlayer.GetModPlayer<FargoPlayer>().FirstDyeIngredients["VioletHusk"]));
                    AddItem(ItemID.PinkDye, condition: new Condition("Mods.Fargowiltas.Conditions.PinkPricklyPear", () => Main.LocalPlayer.GetModPlayer<FargoPlayer>().FirstDyeIngredients["PinkPricklyPear"]));
                    AddItem(ItemID.BlackDye, condition: new Condition("Mods.Fargowiltas.Conditions.BlackInk", () => Main.LocalPlayer.GetModPlayer<FargoPlayer>().FirstDyeIngredients["BlackInk"]));

                    AddItem(ItemID.StrangePlant1, Item.buyPrice(gold: 20), condition: Condition.Hardmode);
                    AddItem(ItemID.StrangePlant2, Item.buyPrice(gold: 20), condition: Condition.Hardmode);
                    AddItem(ItemID.StrangePlant3, Item.buyPrice(gold: 20), condition: Condition.Hardmode);
                    AddItem(ItemID.StrangePlant4, Item.buyPrice(gold: 20), condition: Condition.Hardmode);
                    break;

                case NPCID.Dryad:
                    AddItem(ItemID.NaturesGift, Item.buyPrice(gold: 10));
                    AddItem(ItemID.JungleRose, Item.buyPrice(gold: 20));
                    break;

                case NPCID.Wizard:
                    AddItem(ItemID.SuperManaPotion, condition: Condition.DownedGolem);
                    break;

                case NPCID.Pirate:
                    AddItem(ItemType<GoldenDippingVat>(), Item.buyPrice(gold: 35), condition: Condition.Hardmode);
                    break;
            }
        }
    }
    public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
    {
        if (FargoServerConfig.Instance.BossZen && Main.npc.Any(n => n.active && n.CountsAsBoss() && player.DistanceSQ(n.Center) < 6000 * 6000))
        {
            maxSpawns = 0;
            return;
        }
        FargoPlayer fargoPlayer = player.FargoMutant();

        if (fargoPlayer.WarCry)
        {
            float bonus = IsInvasionEventOccurring ? 2.25f : 5f;
            if (player.HasBuff(BuffID.Battle))
                bonus /= 1.5f;
            if (player.HasBuff(BuffID.WaterCandle))
                bonus /= 1.25f;

            float multiplier = 1f + bonus;
            spawnRate = (int)(spawnRate / multiplier);
            maxSpawns = (int)(maxSpawns * multiplier * 0.7f);
        }
        else if (fargoPlayer.BattleCry)
        {
            float bonus = IsInvasionEventOccurring ? 1f : 2f;
            if (player.HasBuff(BuffID.Battle))
                bonus /= 1.5f;
            if (player.HasBuff(BuffID.WaterCandle))
                bonus /= 1.25f;

            float multiplier = 1f + bonus;
            spawnRate = (int)(spawnRate / multiplier);
            maxSpawns = (int)(maxSpawns * multiplier * 0.7f);
        }

        if (fargoPlayer.PeaceCry)
        {
            float bonus = IsInvasionEventOccurring ? 0.75f : 1.5f;
            if (player.HasBuff(BuffID.Calm))
            {
                bonus *= 0.75f;
            }
            if (player.HasBuff(BuffID.PeaceCandle))
            {
                bonus *= 0.5f;
            }
            float multiplier = 1f + bonus;
            spawnRate = (int)(spawnRate * multiplier);
            maxSpawns = (int)(maxSpawns / 1.25f);
        }
        else if (fargoPlayer.CalmingCry)
        {
            float bonus = IsInvasionEventOccurring ? 0.5f : 1.25f;
            if (player.HasBuff(BuffID.Calm))
            {
                bonus *= 0.75f;
            }
            if (player.HasBuff(BuffID.PeaceCandle))
            {
                bonus *= 0.5f;
            }
            float multiplier = 1f + bonus;
            spawnRate = (int)(spawnRate * multiplier);
            maxSpawns = (int)(maxSpawns / 1.25f);
        }
    }

    public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
    {
        Player spawnPlayer = spawnInfo.Player;
        if (spawnPlayer.FargoMutant().ActiveSpawnBoosters.Count == 0)
            return;

        foreach (var spawnBooster in spawnPlayer.FargoMutant().ActiveSpawnBoosters)
        {
            // Tim spawn rates get boosted slightly when a player with Holy Grail active is wearing a Gem Robe.
            if (spawnBooster.NPCTypes.Invoke().Contains(NPCID.Tim) && spawnPlayer.hasGemRobe)
                spawnBooster.SpawnRate = 0.15f;
             
            bool normalSpawn = !spawnInfo.PlayerInTown && ((!spawnInfo.Invasion && !spawnInfo.Player.ZoneOldOneArmy) || spawnBooster.InvasionSpawn);
            if (!spawnBooster.SpawnCondition.Invoke(spawnPlayer) || !normalSpawn)
                continue;

            foreach (var npcID in spawnBooster.NPCTypes.Invoke())
            {
                if (NPC.AnyNPCs(npcID))
                    continue;
                if (!pool.ContainsKey(npcID))
                    pool[npcID] = spawnBooster.SpawnRate;
                else
                    pool[npcID] += spawnBooster.SpawnRate;
            }
        }
    }
    
    public override bool CheckDead(NPC npc)
    {
        return base.CheckDead(npc);
    }

    public override bool PreKill(NPC npc)
    {
        if (PandoraActive)
        {
            return false;
        }

        if (Fargowiltas.SwarmActive && Main.netMode != NetmodeID.MultiplayerClient)
        {
            switch (npc.type)
            {
                case NPCID.KingSlime:
                    Swarm(npc, NPCID.KingSlime, NPCID.BlueSlime, ItemID.KingSlimeBossBag, ItemID.KingSlimeTrophy, ItemType<EnergizerSlime>());
                    break;

                case NPCID.EyeofCthulhu:
                    Swarm(npc, NPCID.EyeofCthulhu, NPCID.ServantofCthulhu, ItemID.EyeOfCthulhuBossBag, ItemID.EyeofCthulhuTrophy, ItemType<EnergizerEye>());
                    break;

                case NPCID.EaterofWorldsHead:
                    Swarm(npc, NPCID.EaterofWorldsHead, -1, ItemID.EaterOfWorldsBossBag, ItemID.EaterofWorldsTrophy, ItemType<EnergizerWorm>());
                    break;

                case NPCID.EaterofWorldsBody:
                    Swarm(npc, NPCID.EaterofWorldsHead, -1, ItemID.EaterOfWorldsBossBag, ItemID.EaterofWorldsTrophy, ItemType<EnergizerWorm>());
                    break;

                case NPCID.EaterofWorldsTail:
                    Swarm(npc, NPCID.EaterofWorldsHead, -1, ItemID.EaterOfWorldsBossBag, ItemID.EaterofWorldsTrophy, ItemType<EnergizerWorm>());
                    break;

                case NPCID.BrainofCthulhu:
                    Swarm(npc, NPCID.BrainofCthulhu, NPCID.Creeper, ItemID.BrainOfCthulhuBossBag, ItemID.BrainofCthulhuTrophy, ItemType<EnergizerBrain>());
                    break;

                case NPCID.DD2DarkMageT1:
                    Swarm(npc, NPCID.DD2DarkMageT1, -1, ItemID.DefenderMedal, ItemID.BossTrophyDarkmage, ItemType<EnergizerDarkMage>());
                    break;

                case NPCID.Deerclops:
                    Swarm(npc, NPCID.Deerclops, -1, ItemID.DeerclopsBossBag, ItemID.DeerclopsTrophy, ItemType<EnergizerDeer>());
                    break;

                case NPCID.QueenBee:
                    Swarm(npc, NPCID.QueenBee, NPCID.BeeSmall, ItemID.QueenBeeBossBag, ItemID.QueenBeeTrophy, ItemType<EnergizerBee>());
                    break;

                case NPCID.SkeletronHead:
                    Swarm(npc, NPCID.SkeletronHead, -1, ItemID.SkeletronBossBag, ItemID.SkeletronTrophy, ItemType<EnergizerSkele>());
                    break;

                case NPCID.WallofFlesh:
                    Swarm(npc, NPCID.WallofFlesh, NPCID.TheHungry, ItemID.WallOfFleshBossBag, ItemID.WallofFleshTrophy, ItemType<EnergizerWall>());
                    break;

                case NPCID.QueenSlimeBoss:
                    Swarm(npc, NPCID.QueenSlimeBoss, NPCID.QueenSlimeMinionPink, ItemID.QueenSlimeBossBag, ItemID.QueenSlimeTrophy, ItemType<EnergizerQueenSlime>());
                    break;

                case NPCID.TheDestroyer:
                    Swarm(npc, NPCID.TheDestroyer, NPCID.Probe, ItemID.DestroyerBossBag, ItemID.DestroyerTrophy, ItemType<EnergizerDestroy>());
                    break;

                case NPCID.Retinazer:
                    Swarm(npc, NPCID.Retinazer, -1, ItemID.TwinsBossBag, ItemID.RetinazerTrophy, ItemType<EnergizerTwins>());
                    break;

                case NPCID.Spazmatism:
                    Swarm(npc, NPCID.Spazmatism, -1, -1, ItemID.SpazmatismTrophy, -1);
                    break;

                case NPCID.SkeletronPrime:
                    Swarm(npc, NPCID.SkeletronPrime, -1, ItemID.SkeletronPrimeBossBag, ItemID.SkeletronPrimeTrophy, ItemType<EnergizerPrime>());
                    break;

                case NPCID.Plantera:
                    Swarm(npc, NPCID.Plantera, NPCID.PlanterasHook, ItemID.PlanteraBossBag, ItemID.PlanteraTrophy, ItemType<EnergizerPlant>());
                    break;

                case NPCID.Golem:
                    Swarm(npc, NPCID.Golem, NPCID.GolemHeadFree, ItemID.GolemBossBag, ItemID.GolemTrophy, ItemType<EnergizerGolem>());
                    break;

                case NPCID.DD2Betsy:
                    Swarm(npc, NPCID.DD2Betsy, NPCID.DD2WyvernT3, ItemID.BossBagBetsy, ItemID.BossTrophyBetsy, ItemType<EnergizerBetsy>());
                    break;

                case NPCID.DukeFishron:
                    Swarm(npc, NPCID.DukeFishron, NPCID.Sharkron, ItemID.FishronBossBag, ItemID.DukeFishronTrophy, ItemType<EnergizerFish>());
                    break;

                case NPCID.HallowBoss:
                    Swarm(npc, NPCID.HallowBoss, -1, ItemID.FairyQueenBossBag, ItemID.FairyQueenTrophy, ItemType<EnergizerEmpress>());
                    break;

                case NPCID.CultistBoss:
                    Swarm(npc, NPCID.CultistBoss, -1, ItemID.CultistBossBag, ItemID.AncientCultistTrophy, ItemType<EnergizerCultist>());
                    return false; // no pillar spawn

                case NPCID.MoonLordCore:
                    Swarm(npc, NPCID.MoonLordCore, NPCID.MoonLordFreeEye, ItemID.MoonLordBossBag, ItemID.MoonLordTrophy, ItemType<EnergizerMoon>());
                    break;

                case NPCID.DungeonGuardian:
                    Swarm(npc, NPCID.DungeonGuardian, -1, -1, ItemID.BoneKey, ItemType<EnergizerDG>());
                    break;
            }
        }

        return base.PreKill(npc);
    }

    public override void OnKill(NPC npc)
    {
        // Lumber Jaxe
        if (woodDrop && !npc.SpawnedFromStatue && !npc.friendly)
        {
            int WoodType()
            {
                if (npc.lastInteraction != 255)
                {
                    Player p = Main.player[npc.lastInteraction];
                    if (p.ZoneUnderworldHeight) return ItemID.AshWood;
                    if (p.ZoneGlowshroom) return ItemID.GlowingMushroom;
                    if (p.ZoneRockLayerHeight) return ItemID.StoneBlock;
                    if (Main.pumpkinMoon) return ItemID.SpookyWood;
                    if (p.ZoneDesert) return ItemID.Cactus;
                    if (p.ZoneHallow) return ItemID.Pearlwood;
                    if (p.ZoneCrimson) return ItemID.Shadewood;
                    if (p.ZoneCorrupt) return ItemID.Ebonwood;
                    if (p.ZoneJungle) return ItemID.RichMahogany;
                    if (p.ZoneSnow) return ItemID.BorealWood;
                    if (p.ZoneBeach) return ItemID.PalmWood;
                }

                return ItemID.Wood;
            }
            Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, WoodType(), Main.rand.Next(10, 30));
        }

        if (Fargowiltas.ModRareEnemies.TryGetValue(npc.type, out string value))
        {
            FargoUtils.TryDowned("Deviantt", Color.HotPink, "rareEnemy", value);
        }
        bool trojan = Fargowiltas.SoulsMod?.TryFind("TrojanSquirrel", out ModNPC trojanSqurrel) == true && npc.type == trojanSqurrel.Type;
        if (npc.CountsAsBoss() && !trojan)
        {
            FargoWorld.DownedBools["boss"] = true;
        }
        switch (npc.type)
        {
            case NPCID.DD2Betsy:
                {
                    FargoUtils.PrintText(Language.GetTextValue("Announcement.HasBeenDefeated_Single", Lang.GetNPCNameValue(NPCID.DD2Betsy)), new Color(175, 75, 0));
                    FargoWorld.DownedBools["betsy"] = true;
                }
                break;
            case NPCID.Painter:
                if (NPC.AnyNPCs(NPCID.MoonLordCore))
                    Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, ItemType<EchPainting>());
                break;
            // Avoid lunar event with cultist summon
            case NPCID.CultistBoss:
                if (!PillarSpawn && (NPC.LunarApocalypseIsUp || !NPC.downedAncientCultist))
                {// Don't run the block that disables lunar event if it was up prior
                    PillarSpawn = true;
                }
                break;

            case NPCID.GiantWormHead:
            case NPCID.DiggerHead:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, "worm");
                break;

            case NPCID.DD2OgreT2:
            case NPCID.DD2OgreT3:
                FargoUtils.TryDowned("Abominationn", Color.Orange, "ogre");
                break;

            case NPCID.DD2DarkMageT1:
            case NPCID.DD2DarkMageT3:
                FargoUtils.TryDowned("Abominationn", Color.Orange, "darkMage");
                break;

            case NPCID.Clown:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, Main.hardMode, "rareEnemy", "clown");

                break;

            case NPCID.BlueSlime:
                if (npc.netID == NPCID.Pinky)
                {
                    FargoUtils.TryDowned("Deviantt", Color.HotPink, "rareEnemy", "pinky");
                }
                break;

            case NPCID.UndeadMiner:

                FargoUtils.TryDowned("Deviantt", Color.HotPink, "rareEnemy", "undeadMiner");
                break;

            case NPCID.Tim:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, "rareEnemy", "tim");
                break;

            case NPCID.DoctorBones:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, "rareEnemy", "doctorBones");
                break;

            case NPCID.Mimic:
            case NPCID.IceMimic:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, Main.hardMode, "rareEnemy", "mimic");
                break;

            case NPCID.WyvernHead:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, Main.hardMode, "rareEnemy", "wyvern");
                break;

            case NPCID.RuneWizard:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, Main.hardMode, "rareEnemy", "runeWizard");
                break;

            case NPCID.Nymph:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, "rareEnemy", "nymph");
                break;

            case NPCID.Moth:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, Main.hardMode, "rareEnemy", "moth");
                break;

            case NPCID.RainbowSlime:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, Main.hardMode, "rareEnemy", "rainbowSlime");
                break;

            case NPCID.Paladin:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, NPC.downedPlantBoss, "rareEnemy", "paladin");
                break;

            case NPCID.Medusa:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, Main.hardMode, "rareEnemy", "medusa");
                break;

            case NPCID.IceGolem:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, Main.hardMode, "rareEnemy", "iceGolem");
                break;

            case NPCID.SandElemental:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, Main.hardMode, "rareEnemy", "sandElemental");
                break;

            case NPCID.Nailhead:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, NPC.downedPlantBoss, "rareEnemy", "nailhead");
                break;

            case NPCID.Mothron:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3, "rareEnemy", "mothron");
                break;

            case NPCID.BigMimicCorruption:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, Main.hardMode, "rareEnemy", "mimicCorrupt");
                break;

            case NPCID.BigMimicHallow:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, Main.hardMode, "rareEnemy", "mimicHallow");
                break;

            case NPCID.BigMimicCrimson:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, Main.hardMode, "rareEnemy", "mimicCrimson");
                break;

            case NPCID.BigMimicJungle:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, Main.hardMode, "rareEnemy", "mimicJungle");
                break;

            case NPCID.GoblinSummoner:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, Main.hardMode && NPC.downedGoblins, "rareEnemy", "goblinSummoner");
                break;

            case NPCID.PirateShip:
                FargoUtils.TryDowned("Abominationn", Color.Orange, NPC.downedPirates, "flyingDutchman");
                break;

            case NPCID.DungeonSlime:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, NPC.downedBoss3, "rareEnemy", "dungeonSlime");
                break;

            case NPCID.PirateCaptain:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, Main.hardMode && NPC.downedPirates, "rareEnemy", "pirateCaptain");
                break;

            case NPCID.SkeletonSniper:
            case NPCID.TacticalSkeleton:
            case NPCID.SkeletonCommando:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, NPC.downedPlantBoss, "rareEnemy", "skeletonGun");
                break;

            case NPCID.Necromancer:
            case NPCID.NecromancerArmored:
            case NPCID.DiabolistRed:
            case NPCID.DiabolistWhite:
            case NPCID.RaggedCaster:
            case NPCID.RaggedCasterOpenCoat:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, NPC.downedPlantBoss, "rareEnemy", "skeletonMage");
                break;

            case NPCID.BoneLee:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, NPC.downedPlantBoss, "rareEnemy", "boneLee");
                break;

            case NPCID.HeadlessHorseman:
                FargoUtils.TryDowned("Abominationn", Color.Orange, "headlessHorseman");
                break;

            case NPCID.Pumpking:
                FargoUtils.TryDowned("Abominationn", Color.Orange, NPC.downedHalloweenKing, "pumpking");
                break;

            case NPCID.MourningWood:
                FargoUtils.TryDowned("Abominationn", Color.Orange, NPC.downedHalloweenTree, "mourningWood");
                break;

            case NPCID.IceQueen:
                FargoUtils.TryDowned("Abominationn", Color.Orange, NPC.downedChristmasIceQueen, "iceQueen");
                break;

            case NPCID.SantaNK1:
                FargoUtils.TryDowned("Abominationn", Color.Orange, NPC.downedChristmasSantank, "santank");
                break;

            case NPCID.Everscream:
                FargoUtils.TryDowned("Abominationn", Color.Orange, NPC.downedChristmasTree, "everscream");
                break;

            case NPCID.ZombieMerman:
            case NPCID.EyeballFlyingFish:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, "rareEnemy", "zombieMerman", "eyeFish");
                break;

            case NPCID.GoblinShark:
            case NPCID.BloodEelHead:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, Main.hardMode, "rareEnemy", "goblinShark", "bloodEel");
                break;

            case NPCID.BloodNautilus:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, "rareEnemy", "dreadnautilus");
                break;

            case NPCID.Gnome:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, "rareEnemy", "gnome");
                break;

            case NPCID.RedDevil:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, "rareEnemy", "redDevil");
                break;

            case NPCID.GoblinScout:
                FargoUtils.TryDowned("Deviantt", Color.HotPink, "rareEnemy", "goblinScout");
                break;

            default:
                break;
        }
    }

    public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers)
    {
        if (FargoServerConfig.Instance.RottenEggs && item.type == ItemID.Flymeal && npc.isLikeATownNPC)
        {
            modifiers.SourceDamage *= 20;
        }
    }

    public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
    {
        if (FargoServerConfig.Instance.RottenEggs && projectile.type == ProjectileID.RottenEgg && npc.isLikeATownNPC)
        {
            modifiers.ScalingArmorPenetration += 1f;
            modifiers.SourceDamage *= 20;
        }
    }
    
    public override bool PreChatButtonClicked(NPC npc, bool firstButton)
    {
        // No angler check enables luiafk compatibility
        /*if (FargoServerConfig.Instance.AnglerQuestInstantReset && (FargoWorld.IsAnglerQuestComplete || Main.anglerQuestFinished))
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Main.AnglerQuestSwap();
            }
            else if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                // Broadcast swap request to server
                var netMessage = Mod.GetPacket();
                netMessage.Write((byte)PacketID.AnglerReset);
                netMessage.Send();
            }
        }*/
        return base.PreChatButtonClicked(npc, firstButton);
    }

    public override void OnChatButtonClicked(NPC npc, bool firstButton)
    {
        // Done both in GetAnglerReward detour in FargowiltasDetours, and here, just to ensure it always happens
        // No angler check enables luiafk compatibility
        if (FargoServerConfig.Instance.AnglerQuestInstantReset && (FargoWorld.IsAnglerQuestComplete || Main.anglerQuestFinished))
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Main.AnglerQuestSwap();
            }
            else if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                // Broadcast swap request to server
                var netMessage = Mod.GetPacket();
                netMessage.Write((byte)PacketID.AnglerReset);
                netMessage.Send();
            }
        }
    }

    public override void DrawEffects(NPC npc, ref Color drawColor)
    {
        if (!npc.canDisplayBuffs)
            return;

        if (woodDrop && Main.rand.NextBool(10))
        {
            int WoodDustType()
            {
                if (npc.lastInteraction != 255)
                {
                    Player p = Main.player[npc.lastInteraction];
                    if (p.ZoneUnderworldHeight) return Main.rand.NextBool(3) ? DustID.Torch : DustID.Smoke;
                    if (p.ZoneGlowshroom) return DustID.Bone; //yes this is the actual dust it uses
                    if (p.ZoneRockLayerHeight) return DustID.Stone;
                    if (Main.pumpkinMoon) return DustID.SpookyWood;
                    if (p.ZoneDesert) return DustID.t_Cactus;
                    if (p.ZoneHallow) return DustID.Pearlwood;
                    if (p.ZoneCrimson) return DustID.Shadewood;
                    if (p.ZoneCorrupt) return DustID.Ebonwood;
                    if (p.ZoneJungle) return DustID.RichMahogany;
                    if (p.ZoneSnow) return DustID.BorealWood;
                    if (p.ZoneBeach) return DustID.PalmWood;
                }
                return DustID.WoodFurniture;
            }
            Dust.NewDustDirect(npc.position, npc.width, npc.height, WoodDustType());
        }
    }

    private void Swarm(NPC npc, int boss, int minion, int bossbag, int trophy, int reward)
    {
        if (bossbag >= 0 && bossbag != ItemID.DefenderMedal)
        {
            int stack = Fargowiltas.SwarmItemsUsed * 5 - 1;
            npc.DropItemInstanced(npc.Center, npc.Size, bossbag, itemStack: stack);
        }
        else if (bossbag >= 0 && bossbag == ItemID.DefenderMedal)
        {
            npc.DropItemInstanced(npc.Center, npc.Size, bossbag, itemStack: 5 * (Fargowiltas.SwarmItemsUsed * 5 - 1));
        }

        // Drop swarm reward for every 10 items used
        if (Fargowiltas.SwarmItemsUsed >= 10 && reward > 0)
            Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, reward, Stack: Fargowiltas.SwarmItemsUsed / 10);


        //drop trophy for every 3 items
        if (Fargowiltas.SwarmItemsUsed >= 3 && trophy > 0)
            Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, trophy, Stack: Fargowiltas.SwarmItemsUsed / 3);

        if (minion != -1)
        {
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                if (Main.npc[i].active && Main.npc[i].type == minion)
                {
                    Main.npc[i].SimpleStrikeNPC(Main.npc[i].lifeMax, -Main.npc[i].direction, true, 0, null, false, 0, true);
                }
            }
        }
    }

    public static void SpawnWalls(Player player)
    {
        int startingPos;

        if (LastWoFIndex == -1)
        {
            startingPos = (int)player.position.X;
        }
        else
        {
            startingPos = (int)Main.npc[LastWoFIndex].position.X;
        }

        Vector2 pos = player.position;

        if (WoFDirection == 0)
        {
            //1 is to the right, -1 is left
            WoFDirection = player.position.X / 16 > Main.maxTilesX / 2 ? 1 : -1;
        }

        int wof = NPC.NewNPC(NPC.GetBossSpawnSource(Main.myPlayer), startingPos + 400 * WoFDirection, (int)pos.Y, NPCID.WallofFlesh, 0);
        Main.npc[wof].GetGlobalNPC<FargoGlobalNPC>().SwarmActive = true;

        LastWoFIndex = wof;
    }
}