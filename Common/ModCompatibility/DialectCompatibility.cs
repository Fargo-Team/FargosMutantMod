using Fargowiltas.Common.Configs;
using Fargowiltas.Common.Systems;
using Fargowiltas.Content.NPCs;
using Fargowiltas.Content.UI;
using MonoMod.RuntimeDetour;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace Fargowiltas.Common.ModCompatibility;

public class DialectCompatibility : ModSystem
{
    private Hook? anglerOnClickHook;
    private Hook? reforgeOnClickHook;
    private delegate void orig_AnglerOnClick(object self, NPC npc, Player player);
    private delegate void orig_ReforgeOnClick(object self, NPC npc, Player player);

    public override void Load()
    {
        if (ModLoader.TryGetMod("BetterDialogue", out Mod dialect))
        {
            Type? angler = dialect.Code.GetType("BetterDialogue.UI.VanillaChatButtons.AnglerQuestButton");
            if (angler != null)
            {
                MethodInfo? method = angler.GetMethod("OnClick", FargoUtils.UniversalBindingFlags);
                if (method != null)
                {
                    anglerOnClickHook = new Hook(method, AnglerOnClick);
                    anglerOnClickHook.Apply();
                }
                    
            }

            Type? reforge = dialect.Code.GetType("BetterDialogue.UI.VanillaChatButtons.GoblinTinkererReforgeButton");
            if (reforge != null)
            {
                MethodInfo? method = reforge.GetMethod("OnClick", FargoUtils.UniversalBindingFlags);
                if (method != null)
                {
                    reforgeOnClickHook = new Hook(method, ReforgeOnClick);
                    reforgeOnClickHook.Apply();
                }
            }
        }
    }

    public override void Unload()
    {
        anglerOnClickHook?.Dispose();
        reforgeOnClickHook?.Dispose();
    }

    private void AnglerOnClick(orig_AnglerOnClick orig, object self, NPC npc, Player player)
    {
        orig(self, npc, player);
        FargoGlobalNPC.AnglerReset();
    }


    private void ReforgeOnClick(orig_ReforgeOnClick orig, object self, NPC npc, Player player)
    {
        if (FargoClientConfig.Instance.AutoReforge)
        {
            FargoUIManager.Open<AutoReforgeUI>();
            return;
        }
        orig(self, npc, player);
    }

}
