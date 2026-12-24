using ReLogic.Reflection;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Common.Systems.Collections;

[ReinitializeDuringResizeArrays]
public static class FargoBuffSets
{
    public static bool[] BuffDisplayBlacklist = BuffID.Sets.Factory.CreateNamedSet(nameof(BuffDisplayBlacklist)).RegisterBoolSet(false,
        BuffID.Campfire,
        BuffID.HeartLamp,
        BuffID.Sunflower,
        BuffID.PeaceCandle,
        BuffID.StarInBottle,
        BuffID.Tipsy,
        BuffID.MonsterBanner,
        BuffID.Werewolf,
        BuffID.Merfolk,
        BuffID.CatBast,
        BuffID.BrainOfConfusionBuff,
        BuffID.NeutralHunger,
        BuffID.WaterCandle,
        BuffID.ShadowCandle,
        BuffID.WindPushed,
        BuffID.Shimmer,
        BuffID.NoBuilding,
        BuffID.Horrified
        );
}
