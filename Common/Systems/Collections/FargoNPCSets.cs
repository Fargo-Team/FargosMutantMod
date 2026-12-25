using ReLogic.Reflection;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Common.Systems.Collections;

[ReinitializeDuringResizeArrays]
public static class FargoNPCSets
{
    public static int[] SwarmHealth = NPCID.Sets.Factory.CreateIntSet(0);
    public static bool[] ShouldGrantBossZen = NPCID.Sets.Factory.CreateBoolSet(false, NPCID.EaterofWorldsHead);
}
