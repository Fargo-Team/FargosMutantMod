using Fargowiltas.Common.Configs;
using Fargowiltas.Content.Items.Summons.Deviantt;
using Fargowiltas.Content.Items.Tiles;
using Fargowiltas.Content.NPCs;
using Fargowiltas.Content.Projectiles;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;
using static Fargowiltas.Fargowiltas;
using static Terraria.ModLoader.ModContent;

namespace Fargowiltas;

public class FargoWorld : ModSystem
{
    internal static int AbomClearCD;
    internal static int WoodChopped;
    internal static byte PortableSundialCooldown;

    internal static bool Matsuri;
    internal static bool BlockPortaDialCooldown;

    internal static bool EternityMode;

    internal static bool MasochistMode;

    internal static bool IsAnglerQuestComplete;

    internal static bool[] CurrentSpawnRateTile;
    internal static Dictionary<string, bool> DownedBools = [];

    // Do not change the order or name of any of these value names, it will fuck up loading. Any new additions should be added at the end.
    private readonly string[] tags =
    [
        "lumberjack",
        "betsy",
        "boss",
        "rareEnemy",
        "pinky",
        "undeadMiner",
        "tim",
        "doctorBones",
        "mimic",
        "wyvern",
        "runeWizard",
        "nymph",
        "moth",
        "rainbowSlime",
        "paladin",
        "medusa",
        "clown",
        "iceGolem",
        "sandElemental",
        "mothron",
        "mimicHallow",
        "mimicCorrupt",
        "mimicCrimson",
        "mimicJungle",
        "goblinSummoner",
        "flyingDutchman",
        "dungeonSlime",
        "pirateCaptain",
        "skeletonGun",
        "skeletonMage",
        "boneLee",
        "darkMage",
        "ogre",
        "headlessHorseman",
        "babyGuardian",
        "squirrel",
        "worm",
        "nailhead",
        "zombieMerman",
        "eyeFish",
        "bloodEel",
        "goblinShark",
        "dreadnautilus",
        "gnome",
        "redDevil",
        "goblinScout",
        "pumpking",
        "mourningWood",
        "iceQueen",
        "santank",
        "everscream"
   ];
    public override void PreWorldGen()
    {

        foreach (string tag in tags)
        {
            DownedBools[tag] = false;
        }

        WoodChopped = 0;
    }

    private void SetWorldBool(SeasonSelections toggle, ref bool flag)
    {
        switch (toggle)
        {
            case SeasonSelections.AlwaysOn:
                flag = true;
                break;
            case SeasonSelections.AlwaysOff:
                flag = false;
                break;
            case SeasonSelections.Normal:
                break;
        }
    }

    private void ResetFlags()
    {
        AbomClearCD = 0;

        EternityMode = (bool?)Fargowiltas.SoulsMod?.Call("EternityMode") == true;

        MasochistMode = (bool?)Fargowiltas.SoulsMod?.Call("MasochistMode") == true;

        CurrentSpawnRateTile = new bool[Main.netMode == NetmodeID.Server ? 255 : 1];
    }

    public override void OnWorldLoad()
    {

        ResetFlags();
    }
    public override void ClearWorld()
    {
        foreach (string tag in tags)
        {
            DownedBools[tag] = false;
        }
        WoodChopped = 0;
        Matsuri = false;
        EternityMode = false;
        MasochistMode = false;
        FargoGlobalProjectile.CannotDestroyRectangle.Clear();
        EnchantedTreeSheet.EnchantedTrees = [];
    }
    public override void OnWorldUnload()
    {
        ResetFlags();
    }

    public override void SaveWorldData(TagCompound tag)
    {
        List<string> downed = [];

        foreach (string downedTag in tags)
        {
            if (DownedBools.TryGetValue(downedTag, out bool down) && down)
                downed.AddWithCondition(downedTag, down);
        }

        tag.Add("downed", downed);
        tag.Add("matsuri", Matsuri);

        tag.Add("FargoIndestructibleRectangles", FargoGlobalProjectile.CannotDestroyRectangle.ToList());

        tag.Add("PortableSundialCooldown", PortableSundialCooldown);
        tag.Add(nameof(WoodChopped), (ushort)WoodChopped);
    }

    public override void LoadWorldData(TagCompound tag)
    {
        IList<string> downed = tag.GetList<string>("downed");
        foreach (string downedTag in tags)
        {
            DownedBools[downedTag] = downed.Contains(downedTag);
        }
        Matsuri = tag.Get<bool>("matsuri");

        var savedRectangles = tag.GetList<Rectangle>("FargoIndestructibleRectangles");
        foreach (Rectangle rectangle in savedRectangles)
            FargoGlobalProjectile.CannotDestroyRectangle.Add(rectangle);

        PortableSundialCooldown = tag.Get<byte>("PortableSundialCooldown");
        WoodChopped = tag.Get<ushort>("WoodChopped");
    }

    public override void NetReceive(BinaryReader reader)
    {
        BitsByte bits = new();
        for (int i = 0; i < tags.Length; i++)
        {
            if (i % 8 == 0)
            {
                bits = reader.ReadBitsByte();
            }
            DownedBools[tags[i]] = bits[i % 8];
        }

        bits = reader.ReadBitsByte();
        Matsuri = bits[0];
        SwarmActive = bits[1];
        HardmodeSwarmActive = bits[2];
        LateHardmodeSwarmActive = bits[3];
        SwarmNoHyperActive = bits[4];
        EternityMode = bits[5];
        IsAnglerQuestComplete = bits[6];
        MasochistMode = bits[7];

        SwarmSpeedReduction = reader.ReadUInt16();
        AbomClearCD = reader.ReadUInt16();
        WoodChopped = reader.ReadUInt16();
    }

    public override void NetSend(BinaryWriter writer)
    {
        BitsByte bits = new();
        for (int i = 0; i < tags.Length; i++)
        {
            bool downed = DownedBools.TryGetValue(tags[i], out bool value) && value;
            bits[i % 8] = downed;
            if (i == tags.Length - 1)
            {
                for (int j = i + 1; j < 8; j++)
                {
                    bits[j] = false;
                }
                writer.Write(bits);
                break;
            }
            if (i != 0 && i % 8 == 0)
            {
                writer.Write(bits);
                bits = new();
            }
        }

        bits = new();
        bits[0] = Matsuri;
        bits[1] = SwarmActive;
        bits[2] = HardmodeSwarmActive;
        bits[3] = LateHardmodeSwarmActive;
        bits[4] = SwarmNoHyperActive;
        bits[5] = EternityMode;
        bits[6] = IsAnglerQuestComplete;
        bits[7] = MasochistMode;
        writer.Write(bits);
        writer.Write((ushort)SwarmSpeedReduction);

        writer.Write((ushort)AbomClearCD);
        writer.Write((ushort)WoodChopped);
    }


    public override void PostUpdateWorld()
    {
        // seasonals
        //SeasonSelections halloween = GetInstance<FargoConfig>().Halloween;
        //SeasonSelections xmas = GetInstance<FargoConfig>().Christmas;

        SetWorldBool(FargoServerConfig.Instance.Halloween, ref Main.halloween);
        SetWorldBool(FargoServerConfig.Instance.Christmas, ref Main.xMas);

        IsAnglerQuestComplete = Main.anglerQuestFinished;

        if (Matsuri)
        {
            LanternNight.NextNightIsLanternNight = true;
        }

        // swarm reset in case something goes wrong
        if (Main.netMode != NetmodeID.MultiplayerClient && SwarmActive
            && !FargoUtils.AnyBossAlive() && !Main.IsNPCActiveAndOneOfTypes(FargoGlobalNPC.dungeonGuardian, NPCID.DungeonGuardian) && !Main.IsNPCActiveAndOneOfTypes(FargoGlobalNPC.darkMage, NPCID.DD2DarkMageT1))
        {
            SwarmActive = false;
            HardmodeSwarmActive = false;
            SwarmNoHyperActive = false;
            SwarmSpeedReduction = 0;
            FargoGlobalNPC.LastWoFIndex = -1;
            FargoGlobalNPC.WoFDirection = 0;
            NetMessage.SendData(MessageID.WorldData);
        }

        if (AbomClearCD > 0)
        {
            AbomClearCD--;
        }
    }

    public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
    {
        ref bool current = ref CurrentSpawnRateTile[0];
        bool oldSpawnRateTile = current;
        current = tileCounts[TileType<RegalStatueSheet>()] > 0;

        if (Main.netMode == NetmodeID.MultiplayerClient && current != oldSpawnRateTile)
        {
            ModPacket packet = Instance.GetPacket();
            packet.Write((byte)PacketID.RegalStatue);
            packet.Write(current);
            packet.Send();
        }

        GnomeHatBuff.livingWoodTileCount = tileCounts[TileID.LivingWood];
    }

    public override void PreUpdateWorld()
    {
        bool rate = false;
        for (int i = 0; i < CurrentSpawnRateTile.Length; i++)
        {
            if (CurrentSpawnRateTile[i])
            {
                Player player = Main.player[i];
                if (player.active)
                {
                    if (!player.dead)
                    {
                        rate = true;
                    }
                }
                else
                {
                    CurrentSpawnRateTile[i] = false;
                }
            }
        }

        if (rate)
        {
            Main.checkForSpawns += 81;
        }
    }

    public override void ModifyTimeRate(ref double timeRate, ref double tileUpdateRate, ref double eventUpdateRate)
    {
        if (Main.gameMenu)
            return;
        int sleeping = Main.CurrentFrameFlags.SleepingPlayersCount;
        if (sleeping > 0 && sleeping == Main.CurrentFrameFlags.ActivePlayersCount)
        {
            double speed = FargoServerConfig.Instance.FasterBedSpeed / 5;
            timeRate *= speed;
            tileUpdateRate *= speed;
            eventUpdateRate *= speed;
        }
    }

    private bool NoBosses() => Main.npc.All(i => !i.active || !i.boss);

    public override void UpdateUI(GameTime gameTime)
    {
        base.UpdateUI(gameTime);
        //Fargowiltas.UserInterfaceManager.UpdateUI(gameTime);
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        base.ModifyInterfaceLayers(layers);
        //Fargowiltas.UserInterfaceManager.ModifyInterfaceLayers(layers);
    }

    public override void AddRecipes()
    {
        summonTracker.FinalizeSummonData();
        symbolTracker.FinalizeSymbols();
        statTracker.FinalizeStats();
    }

    public override void PreUpdateNPCs()
    {
        if (!Main.IsNPCActiveAndOneOfTypes(FargoGlobalNPC.dungeonGuardian, NPCID.DungeonGuardian))
        {
            FargoGlobalNPC.dungeonGuardian = -1;
        }
        if (!Main.IsNPCActiveAndOneOfTypes(FargoGlobalNPC.darkMage, NPCID.DD2DarkMageT1))
        {
            FargoGlobalNPC.darkMage = -1;
        }
        if (!FargoUtils.AnyBossAlive())
        {
            FargoGlobalNPC.Boss = -1;
        }
    }
    public override void PostUpdateEverything()
    {
        EternityMode = (bool?)Fargowiltas.SoulsMod?.Call("EternityMode") == true;
        MasochistMode = (bool?)Fargowiltas.SoulsMod?.Call("MasochistMode") == true;
    }
}