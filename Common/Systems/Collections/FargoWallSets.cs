using ReLogic.Reflection;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Common.Systems.Collections;

[ReinitializeDuringResizeArrays]
public static class FargoWallSets
{
    public static bool[] InstaCannotDestroy = WallID.Sets.Factory.CreateNamedSet(nameof(InstaCannotDestroy)).RegisterBoolSet();
    public static bool[] DungeonWall = WallID.Sets.Factory.CreateNamedSet(nameof(DungeonWall)).RegisterBoolSet(false,
        WallID.BlueDungeonSlabUnsafe,
        WallID.BlueDungeonTileUnsafe,
        WallID.BlueDungeonUnsafe,
        WallID.GreenDungeonSlabUnsafe,
        WallID.GreenDungeonTileUnsafe,
        WallID.GreenDungeonUnsafe,
        WallID.PinkDungeonSlabUnsafe,
        WallID.PinkDungeonTileUnsafe,
        WallID.PinkDungeonUnsafe);
}
