using Fargowiltas.Content.Items.Misc;
using Fargowiltas.Content.Items.Tiles;
using Fargowiltas.Content.NPCs.SquirrelNPC;
using ReLogic.Reflection;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static Fargowiltas.Content.Items.FargoGlobalItem;
using static Terraria.ModLoader.ModContent;

namespace Fargowiltas.Common.Systems.Collections;

[ReinitializeDuringResizeArrays]
public static class FargoItemSets
{
    public static bool[] IsMechanicalAccessory = ItemID.Sets.Factory.CreateNamedSet("IsMechanicalAccessory")
        .Description("Used to determine which mechanical accessories to place a 'Works in Piggy Bank' tooltip on")
        .RegisterBoolSet(false,
        ItemID.MechanicalLens,
        ItemID.WireKite,
        //ItemID.Ruler,
        ItemID.LaserRuler,
        ItemID.PaintSprayer,
        ItemID.ArchitectGizmoPack,
        ItemID.HandOfCreation,
        ItemID.ActuationAccessory,
        ItemID.EncumberingStone,
        ItemID.UncumberingStone, // encumbering stone inactive
        ItemID.DontHurtCrittersBook,
        ItemID.DontHurtCrittersBookInactive,
        ItemID.DontHurtComboBook,
        ItemID.DontHurtComboBookInactive,
        ItemID.DontHurtNatureBook,
        ItemID.DontHurtNatureBookInactive,
        ItemID.LucyTheAxe);

    public static bool[] IsInfoAccessory = ItemID.Sets.Factory.CreateNamedSet("IsInfoAccessory")
        .Description("Used to determine which info accessories to place a 'Works in Piggy Bank' tooltip on")
        .RegisterBoolSet(false,
        ItemID.CopperWatch,
        ItemID.TinWatch,
        ItemID.SilverWatch,
        ItemID.TungstenWatch,
        ItemID.GoldWatch,
        ItemID.PlatinumWatch,
        ItemID.Compass,
        ItemID.DepthMeter,
        ItemID.GPS,
        ItemID.PDA,
        ItemID.CellPhone,
        5358,
        5359,
        5360,
        5361,
        ItemID.GoblinTech,
        ItemID.DPSMeter,
        ItemID.MetalDetector,
        ItemID.Stopwatch,
        ItemID.LifeformAnalyzer,
        ItemID.FishermansGuide,
        ItemID.WeatherRadio,
        ItemID.Sextant,
        ItemID.Radar,
        ItemID.TallyCounter,
        ItemID.FishFinder,
        ItemID.REK);

    public static List<int>[] ShimmerTransformsFromItem = ItemID.Sets.Factory.CreateCustomSet<List<int>>(null);

    public static bool[] HerbFertilizerItem = ItemID.Sets.Factory.CreateBoolSet(HerbFertilizer.ValidItems.ToArray());


    public static DupeType[] DuplicatableItems = ItemID.Sets.Factory.CreateCustomSet<DupeType>(DupeType.NotDupable,
        ItemID.CellPhone, DupeType.MaterialsDupable,
        ItemID.PDA, DupeType.MaterialsDupable,
        ItemID.GPS, DupeType.MaterialsDupable,
        ItemID.FishFinder, DupeType.MaterialsDupable,
        ItemID.GoblinTech, DupeType.MaterialsDupable,
        ItemID.REK, DupeType.MaterialsDupable,
        ItemID.Shellphone, DupeType.MaterialsDupable,
        ItemID.ShellphoneDummy, DupeType.MaterialsDupable,
        ItemID.ShellphoneHell, DupeType.MaterialsDupable,
        ItemID.ShellphoneOcean, DupeType.MaterialsDupable,
        ItemID.ShellphoneSpawn, DupeType.MaterialsDupable,

        ItemID.RodofDiscord, DupeType.Dupable,
        ItemID.TorchGodsFavor, DupeType.Dupable,
        ItemID.WireKite, DupeType.MaterialsDupable, //grand design

        ItemID.TerrasparkBoots, DupeType.MaterialsDupable,
        ItemID.FrostsparkBoots, DupeType.MaterialsDupable,
        ItemID.LightningBoots, DupeType.MaterialsDupable,
        ItemID.LavaWaders, DupeType.MaterialsDupable,
        ItemID.HandOfCreation, DupeType.MaterialsDupable,
        ItemID.ArchitectGizmoPack, DupeType.MaterialsDupable,

        ItemID.Zenith, DupeType.MaterialsDupable,
        ItemID.TerraBlade, DupeType.MaterialsDupable,
        ItemID.TrueNightsEdge, DupeType.MaterialsDupable,
        ItemID.NightsEdge, DupeType.MaterialsDupable,

        ItemID.AnkhShield, DupeType.MaterialsDupable,
        ItemID.AnkhCharm, DupeType.MaterialsDupable,
        ItemID.ArmorBracing, DupeType.MaterialsDupable,
        ItemID.MedicatedBandage, DupeType.MaterialsDupable,
        ItemID.ThePlan, DupeType.MaterialsDupable,
        ItemID.CountercurseMantra, DupeType.MaterialsDupable,
        ItemID.ReflectiveShades, DupeType.MaterialsDupable,

        ItemID.ArcticDivingGear, DupeType.MaterialsDupable,
        ItemID.JellyfishDivingGear, DupeType.MaterialsDupable,
        ItemID.DivingGear, DupeType.MaterialsDupable,
        ItemID.CelestialShell, DupeType.MaterialsDupable,
        ItemID.CelestialStone, DupeType.MaterialsDupable,
        ItemID.MoonShell, DupeType.MaterialsDupable,
        ItemID.AnglerHat, DupeType.Dupable,
        ItemID.AnglerVest, DupeType.Dupable,
        ItemID.AnglerPants, DupeType.Dupable,
        ItemID.LavaproofTackleBag, DupeType.MaterialsDupable,
        ItemID.AnglerTackleBag, DupeType.MaterialsDupable,
        ItemID.GoldenFishingRod, DupeType.Dupable,
        ItemID.GoldenBugNet, DupeType.Dupable,

        ItemID.HorseshoeBundle, DupeType.MaterialsDupable,
        ItemID.BundleofBalloons, DupeType.MaterialsDupable,
        ItemID.BlueHorseshoeBalloon, DupeType.MaterialsDupable,
        ItemID.WhiteHorseshoeBalloon, DupeType.MaterialsDupable,
        ItemID.YellowHorseshoeBalloon, DupeType.MaterialsDupable,
        ItemID.CloudinaBalloon, DupeType.MaterialsDupable,
        ItemID.BlizzardinaBalloon, DupeType.MaterialsDupable,
        ItemID.SandstorminaBalloon, DupeType.MaterialsDupable,

        ItemType<WiresPainting>(), DupeType.Dupable,
        ItemType<Omnistation>(), DupeType.Dupable,
        ItemType<Omnistation2>(), DupeType.Dupable,
        ItemType<CrucibleCosmos>(), DupeType.MaterialsDupable,
        ItemType<LuminiteOmniforge>(), DupeType.MaterialsDupable,
        ItemType<ElementalAssembler>(), DupeType.MaterialsDupable,
        ItemType<MultitaskCenter>(), DupeType.MaterialsDupable,
        ItemType<PortableSundial>(), DupeType.MaterialsDupable,
        ItemType<BattleCry>(), DupeType.Dupable,
        ItemType<WarHorn>(), DupeType.MaterialsDupable,

        ItemID.SoulofFright, DupeType.NotDupableFromDupable,
        ItemID.SoulofSight, DupeType.NotDupableFromDupable,
        ItemID.SoulofMight, DupeType.NotDupableFromDupable,
        ItemID.SoulofNight, DupeType.NotDupableFromDupable,
        ItemID.SoulofLight, DupeType.NotDupableFromDupable,
        ItemID.HallowedBar, DupeType.NotDupableFromDupable,
        ItemID.LunarBar, DupeType.NotDupableFromDupable,
        ItemID.IronBar, DupeType.NotDupableFromDupable,
        ItemID.Bone, DupeType.NotDupableFromDupable,
        ItemID.Wire, DupeType.NotDupableFromDupable,
        ItemType<GizmoParts>(), DupeType.NotDupableFromDupable);

    public static Dictionary<int, List<int>> DuplicatableRecipes = [];

    public static bool[] NonBuffPotion = ItemID.Sets.Factory.CreateBoolSet(false,
        ItemID.RecallPotion,
        ItemID.PotionOfReturn,
        ItemID.WormholePotion,
        ItemID.TeleportationPotion,
        ItemType<BlackHolePotion>());

    //public static bool[] PotionCannotBeInfinite;
    public static int[] BuffStation = ItemID.Sets.Factory.CreateIntSet(-1,
        ItemID.SharpeningStation, BuffID.Sharpened,
        ItemID.AmmoBox, BuffID.AmmoBox,
        ItemID.CrystalBall, BuffID.Clairvoyance,
        ItemID.BewitchingTable, BuffID.Bewitched,
        ItemID.WarTable, BuffID.WarTable);
    public static List<ShopTooltip>[] RegisteredShopTooltips = ItemID.Sets.Factory.CreateCustomSet<List<ShopTooltip>>(null);

    public static bool[] TreeTreasureObtainable = ItemID.Sets.Factory.CreateBoolSet(false);
    public static bool[] ChizardHats = ItemID.Sets.Factory.CreateBoolSet(false, ItemID.GreenCap,
        ItemID.PharaohsMask,
        ItemID.CenxsTiara,
        ItemID.DevilHorns,
        ItemID.GiantBow,
        ItemID.NurseHat,
        ItemID.HeartHairpin,
        ItemID.SeashellHairpin,
        ItemID.ReindeerAntlers,
        ItemID.StarHairpin,
        ItemID.Tiara,
        ItemID.AnglerHat,
        ItemID.ArchaeologistsHat,
        ItemID.BeeHat,
        ItemID.BuccaneerBandana,
        ItemID.ClownHat,
        ItemID.CowboyHat,
        ItemID.Fez,
        ItemID.GoldCrown,
        ItemID.LeprechaunHat,
        ItemID.MagicHat,
        ItemID.MrsClauseHat,
        ItemID.PartyHat,
        ItemID.PeddlersHat,
        ItemID.PirateHat,
        ItemID.PlatinumCrown,
        ItemID.PlumbersHat,
        ItemID.PumpkinMask,
        ItemID.RainHat,
        ItemID.RedHat,
        ItemID.RobotHat,
        ItemID.RuneHat,
        ItemID.SantaHat,
        ItemID.ScarecrowHat,
        ItemID.SteampunkHat,
        ItemID.SummerHat,
        ItemID.TopHat,
        ItemID.UmbrellaHat,
        ItemID.TheBrideHat,
        ItemID.WizardHat,
        ItemID.WizardsHat,
        ItemID.GraduationCapBlack,
        ItemID.GraduationCapBlue,
        ItemID.GraduationCapMaroon,
        ItemID.ChefHat,
        ItemID.GolfHat,
        ItemID.ElfHat,
        ItemID.FuneralHat,
        ItemID.HerosHat,
        ItemID.UndertakerHat,
        ItemID.MaidHead,
        ItemID.MaidHead2,
        ItemID.MushroomHat,
        ItemID.PrettyPinkRibbon,
        ItemID.SailorHat,
        ItemID.RoyalTiara,
        ItemID.StarPrincessCrown,
        ItemID.TaxCollectorHat,
        ItemID.VictorianGothHat,
        ItemID.RoninHat,
        ItemID.RabbitOrder,
        ItemID.MushroomCap,
        ItemID.SnowHat,
        ItemID.TamOShanter,
        ItemID.JimsCap,
        ItemID.GangstaHat,
        ItemID.GarlandHat,
        ItemID.Fedora,
        ItemID.Eyebrella,
        ItemID.DizzyHat,
        ItemID.BallaHat,
        ItemID.Beanie,
        ItemID.LeinforsHat,

        //armor
        ItemID.MiningHelmet,
        ItemID.WoodHelmet,
        ItemID.RichMahoganyHelmet,
        ItemID.BorealWoodHelmet,
        ItemID.EbonwoodHelmet,
        ItemID.ShadewoodHelmet,
        ItemID.AshWoodHelmet,
        ItemID.AncientGoldHelmet,
        ItemID.AncientIronHelmet,
        ItemID.AncientNecroHelmet,
        ItemID.PearlwoodHelmet,
        ItemID.MythrilHelmet,
        ItemID.MythrilHat,
        ItemID.HuntressWig,
        ItemID.ApprenticeHat,
        ItemID.HallowedHelmet,
        ItemID.HallowedHeadgear,
        ItemID.HallowedHood,
        ItemID.ChlorophyteHeadgear,
        ItemID.TurtleHelmet
        );
}
public class FargoShimmerSetSystem : ModSystem
{
    public override void PostSetupContent()
    {
        for (int i = 0; i < FargoItemSets.ShimmerTransformsFromItem.Length; i++)
        {
            int shimmerItem = ItemID.Sets.ShimmerTransformToItem[i];
            if (shimmerItem > 0)
            {
                if (FargoItemSets.ShimmerTransformsFromItem[shimmerItem] == null)
                    FargoItemSets.ShimmerTransformsFromItem[shimmerItem] = [];

                FargoItemSets.ShimmerTransformsFromItem[shimmerItem].Add(i);
            }

        }
    }
}
public enum DupeType
{
    Dupable,
    MaterialsDupable,
    NotDupable,
    NotDupableFromDupable //if an item is marked as dupable materials, these items will be excluded
}
