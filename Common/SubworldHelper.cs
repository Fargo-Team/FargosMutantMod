using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace Fargowiltas.Common;

public static class SubworldHelper
{
    public static Mod sw = Fargowiltas.SubworldLibrary;
    /// <summary> 
    /// Helper method that detects if a player is in any subworld from Subworld Library
    /// </summary>
    /// <returns></returns>
    public static bool AnySubworld()
    {   
        if (sw != null)
        {
            if (sw.Call("Current") != null)
            {
                //Main.NewText("in a subworld");
                return true;
            }
            //else
            //{
            //    Main.NewText("not in a subworld");
            //}
        }
        return false;
    }

    /// <summary>
    /// Helper method that detects if a player is in a specific subworld from Subworld Library<br>
    /// The ID for a subworld should look like this: MyMod/MySubworld</br>
    /// </summary>
    /// <param name="id">The ID of the subworld</param>
    /// <returns></returns>
    public static bool InSubworld(string id)
    {
        if (sw != null)
        {
            if ((bool)sw.Call("IsActive", id))
            {
                //Main.NewText($"in subworld {id}");
                return true;
            }
            //else
            //    Main.NewText($"not in subworld {id}");
        }
        return false;
    }
}
