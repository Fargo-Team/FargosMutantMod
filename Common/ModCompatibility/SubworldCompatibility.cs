using Fargowiltas.Common.Configs;
using Fargowiltas.Common.Systems;
using Fargowiltas.Content.NPCs;
using Fargowiltas.Content.UI;
using MonoMod.RuntimeDetour;
using SubworldLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.IO;

namespace Fargowiltas.Common.ModCompatibility;

[ExtendsFromMod("SubworldLibrary")]
[JITWhenModsEnabled("SubworldLibrary")]
public class SubworldCompatibility : ICopyWorldData
{
    public void CopyMainWorldData()
    {
        TagCompound downedBools = new();
        foreach (KeyValuePair<string, bool> pair in FargoWorld.DownedBools)
            downedBools[pair.Key] = pair.Value;

        SubworldSystem.CopyWorldData("Fargowiltas.DownedBools", downedBools);

        List<TagCompound> potions = [];
        foreach (KeyValuePair<ItemDefinition, int> pair in PotionBagSystem._potions)
        {
            potions.Add(new TagCompound
            {
                ["item"] = pair.Key.SerializeData(),
                ["count"] = pair.Value
            });
        }

        SubworldSystem.CopyWorldData("Fargowiltas.PotionBagPotions", potions);
    }

    public void ReadCopiedMainWorldData()
    {
        TagCompound downedBools = SubworldSystem.ReadCopiedWorldData<TagCompound>("Fargowiltas.DownedBools");
        FargoWorld.DownedBools = downedBools.ToDictionary(pair => pair.Key, pair => Convert.ToBoolean(pair.Value));

        List<TagCompound> potions = SubworldSystem.ReadCopiedWorldData<List<TagCompound>>("Fargowiltas.PotionBagPotions");
        PotionBagSystem._potions = potions.ToDictionary(entry => ItemDefinition.Load(entry.GetCompound("item")), entry => entry.GetInt("count"));
    }

    public void Load(Mod mod) { }
    public void Unload() { }
}