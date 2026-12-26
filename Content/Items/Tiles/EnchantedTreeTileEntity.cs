using Fargowiltas.Common.Systems;
using Fargowiltas.Common.Systems.Collections;
using Fargowiltas.Content.Items.Misc;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.IO;
using static Fargowiltas.Content.Items.Tiles.EnchantedTreeTileEntity;

namespace Fargowiltas.Content.Items.Tiles;

public class EnchantedTreeTileEntity : ModTileEntity
{
    public List<Fruit> Fruits = [];
    //timer for drawing disco backglow
    public float drawTimer = 0;
    public class Fruit
    {
        public Vector2 center;
        public Vector2 velocity;
        public Vector2 targetPosition;
        public int type; //item sprite to draw
        public bool grabbed; //if the current client is dragging it around
        public int grabCooldown; //dont allow grabbing (on new fruit & right after duping)
        public int previousItem; //index to draw lines to
        public int layer; //how many branches deep it is, use to despawn other branches of the same depth
        public float despawnTimer; //fade out to despawn
        public Fruit(int type, Vector2 position, Vector2 targetPosition, Vector2 velocity, int previousItem = 0, int layer = 0)
        {

            this.type = type;
            this.center = position;
            this.velocity = velocity;
            this.targetPosition = targetPosition;
            grabbed = false;
            grabCooldown = 20;
            this.previousItem = previousItem;
            this.layer = layer;
            despawnTimer = 0;
        }
    }
    public override void Update()
    {
        /*for (int i = 0; i < Fruits.Count; i++)
        {
            Fruit fruit = Fruits[i];

        }*/
    }
    public override bool IsTileValidForEntity(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Main.tile.Width || y >= Main.tile.Height)
            return false;
        Tile tile = Main.tile[x, y];
        return tile.HasTile && tile.TileType == ModContent.TileType<EnchantedTreeSheet>();
    }
    public override int Hook_AfterPlacement(int i, int j, int type, int style, int direction, int alternate)
    {
        Point16 tileOrigin = new(0, 3);
        int placedEntity = Place(i - tileOrigin.X, j - tileOrigin.Y);
        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            //Main.NewText("yo");
            int width = 3;
            int height = 4;
            NetMessage.SendTileSquare(Main.myPlayer, i, j, width, height);
            NetMessage.SendData(MessageID.TileEntityPlacement, number: i, number2: j, number3: Type);
        }
        return placedEntity;
    }
    public override void OnNetPlace()
    {
        if (Main.netMode == NetmodeID.Server)
        {
            NetMessage.SendData(MessageID.TileEntitySharing, number: ID, number2: Position.X, number3: Position.Y);
        }
    }
    public int ItemType = -1;
    public int Prefix = 0;
    public int CursorInsertCooldown = 0;
    public override void SaveData(TagCompound tag)
    {
        tag["ItemDefinition"] = new ItemDefinition(ItemType);
        tag["Prefix"] = Prefix;
    }
    public override void LoadData(TagCompound tag)
    {
        ItemType = tag.Get<ItemDefinition>("ItemDefinition").Type;
        Prefix = tag.GetAsInt("Prefix");
        if (ItemType != -1)
        {
            Fruits.Add(new(ItemType, Position.ToWorldCoordinates() + new Vector2(16, -12), Position.ToWorldCoordinates() + new Vector2(16, -80), Vector2.Zero));
            //if (Main.netMode == NetmodeID.Server)
            //{
            //    FargoNet.SendEnchantedTreeFruitPacket(EnchantedTreeSheet.EnchantedTrees.IndexOf(FargoUtils.GetTopLeftTileInMultitile(Position.X, Position.Y)));
            //}
        }
    }
    
    //same concept as save and load
    public override void NetSend(BinaryWriter writer)
    {
        writer.Write(ItemType);
        writer.Write(Prefix);

        writer.Write(Fruits.Count);
        for (int i = 0; i < Fruits.Count; i++)
        {
            Fruit fruit = Fruits[i];
            writer.Write(fruit.type);
            writer.WritePackedVector2(fruit.center);
            writer.WritePackedVector2(fruit.targetPosition);
            writer.WritePackedVector2(fruit.velocity);
            writer.Write(fruit.previousItem);
            writer.Write(fruit.layer);
            writer.Write((byte)fruit.grabCooldown);
            writer.Write((byte)fruit.despawnTimer);
        }
    }
    public override void NetReceive(BinaryReader reader)
    {
        ItemType = reader.ReadInt32();
        Prefix = reader.ReadInt32();

        int count = reader.ReadInt32();
        //Main.NewText(count);
        Fruits = [];
        for (int i = 0; i < count; i++)
        {
            Fruit fruit = new(reader.ReadInt32(), reader.ReadPackedVector2(), reader.ReadPackedVector2(), reader.ReadPackedVector2(), reader.ReadInt32(), reader.ReadInt32())
            {
                grabCooldown = reader.ReadByte(),
                despawnTimer = reader.ReadByte()
            };
            Fruits.Add(fruit);
        }
    }



    public static bool IsItemDupable(int type)
    {
        if (FargoItemSets.DuplicatableItems[type] != DupeType.NotDupable && FargoItemSets.DuplicatableItems[type] != DupeType.NotDupableFromDupable) return true;
        ModItem moditem = ContentSamples.ItemsByType[type].ModItem;
        //is an enchant force or soul
        if (moditem != null)
        {
            string modName = moditem.Mod.Name;

            return (moditem.Name.EndsWith("Enchant") || moditem.Name.EndsWith("Force") || moditem.Name.EndsWith("Soul")) && Fargowiltas.SoulsMods.Contains(modName);
        }
        return false;
    }
    public static string GetText(string line) => Language.GetTextValue($"Mods.Fargowiltas.UI.EnchantedTree.{line}");

    public static void UpdateEnchantedTrees()
    {
        if (Main.netMode != NetmodeID.Server)
        {

            for (int t = 0; t < EnchantedTreeSheet.EnchantedTrees.Count; t++)
            {
                if (!FargoUtils.TryGetTileEntityAs(EnchantedTreeSheet.EnchantedTrees[t].X, EnchantedTreeSheet.EnchantedTrees[t].Y, out EnchantedTreeTileEntity tree))
                {
                    //Main.NewText(EnchantedTreeTileEntity.EnchantedTrees.Count);
                    return;
                }

                if (tree.CursorInsertCooldown > 0)
                {
                    tree.CursorInsertCooldown--;
                }

                Vector2 ejectTreeTopLeft = new Vector2(tree.Position.X, tree.Position.Y) * 16;
                Rectangle ejectTreeHitbox = new((int)ejectTreeTopLeft.X, (int)ejectTreeTopLeft.Y, 3 * 16, 4 * 16);
                bool hoveringTree = ejectTreeHitbox.Contains(Main.MouseWorld.ToPoint()) && Main.LocalPlayer.DistanceSQ(ejectTreeTopLeft) < 400f * 400f;

                if (hoveringTree && !Main.mapFullscreen)
                {
                    string text = "";
                    if (tree.Fruits.Count == 0)
                    {
                        if (IsItemDupable(Main.LocalPlayer.HeldItem.type))
                            text = $"[c/AAAAAA:{GetText("Insert")}] [i:{Main.LocalPlayer.HeldItem.type}]";
                    }
                    else
                    {
                        text = $"[c/AAAAAA:{GetText("Reclaim")}] [i:{tree.Fruits[0].type}]";
                    }
                    if (text != "")
                        Main.instance.MouseText(text, 0);
                }

                if (Main.playerInventory && tree.ItemType >= 0 && tree.CursorInsertCooldown <= 0 && Main.mouseRight && Main.mouseRightRelease && !Main.LocalPlayer.mouseInterface)
                {
                    if (hoveringTree)
                    {
                        int it = Item.NewItem(Main.LocalPlayer.GetSource_TileInteraction(tree.Position.X, tree.Position.Y), tree.Position.ToWorldCoordinates(), tree.ItemType, 1, prefixGiven: tree.Prefix);
                        NetMessage.SendData(MessageID.SyncItem, Main.LocalPlayer.whoAmI, number: it, number2: 1f);
                        tree.ItemType = -1;
                        for (int f = 0; f < tree.Fruits.Count; f++)
                        {
                            Fruit fruit = tree.Fruits[f];
                            if (fruit.despawnTimer == 0)
                            {
                                fruit.despawnTimer = 1;
                            }
                        }
                        if (Main.netMode == NetmodeID.MultiplayerClient)
                        {
                            FargoNet.SendEnchantedTreeFruitPacket(t);
                        }
                    }
                }

                for (int i = 0; i < tree.Fruits.Count; i++)
                {

                    EnchantedTreeTileEntity.Fruit fruit = tree.Fruits[i];
                    //radius for a dist check so width / 2
                    float size = 30 * 30;

                    int cost = ContentSamples.ItemsByType[fruit.type].value * 2;
                    //cost = Math.Clamp(cost, 1, 9999);
                    if (!Main.LocalPlayer.controlUseItem)
                    {
                        fruit.grabbed = false;
                    }
                    if (!Main.mapFullscreen && Main.MouseWorld.DistanceSQ(fruit.center) <= size)
                    {
                        string text = Lang.GetItemNameValue(fruit.type);
                        bool expand2 = FargoItemSets.DuplicatableRecipes.TryGetValue(fruit.type, out List<int> value) && value.Count > 0;
                        if (expand2)
                        {
                            for (int k = 0; k < tree.Fruits.Count; k++)
                            {
                                Fruit fruit2 = tree.Fruits[k];
                                if (fruit2.previousItem == i && k != i)
                                    expand2 = false;
                            }
                            if (expand2)
                                text += "\n" + $"[c/AAAAAA:{GetText("Ingredients")}]";
                        }
                        text += "\n" + $"[c/AAAAAA:{GetText("Duplicate")}]\n" + ReforgeUtils.GetPriceString(cost, false, true);
                        Main.instance.MouseText(text, 0);
                    }
                    if (Main.MouseWorld.DistanceSQ(fruit.center) <= size && Main.LocalPlayer.controlUseItem && fruit.grabCooldown == 0 &&
                        (Main.LocalPlayer.FargoMutant().grabbedFruit == null || Main.LocalPlayer.FargoMutant().grabbedFruit == fruit))
                    {
                        fruit.grabbed = true;
                        Main.LocalPlayer.FargoMutant().grabbedFruit = fruit;
                    }

                    fruit.center += fruit.velocity;
                    if (fruit.grabCooldown > 0)
                    {
                        fruit.grabCooldown--;
                    }
                    //fruit.velocity = Vector2.Lerp(fruit.velocity, fruit.center.AngleTo(fruit.targetPosition).ToRotationVector2() * fruit.center.Distance(fruit.targetPosition), 0.05f);
                    fruit.center = Vector2.Lerp(fruit.center, fruit.targetPosition, 0.05f);

                    if (fruit.grabbed)
                    {

                        bool expand = true;
                        bool netsync = false;
                        for (int k = 0; k < tree.Fruits.Count; k++)
                        {
                            Fruit fruit2 = tree.Fruits[k];
                            if (fruit2.previousItem == i && k != i) 
                                expand = false;
                            else if (fruit2.layer > fruit.layer && fruit2.despawnTimer == 0)
                            {
                                netsync = true;
                                fruit2.despawnTimer = 1;
                            }
                        }
                        if (expand && FargoItemSets.DuplicatableRecipes.TryGetValue(fruit.type, out List<int> value) && value.Count > 0)
                        {
                            SoundEngine.PlaySound(SoundID.Item130, fruit.center);
                            netsync = true;
                            for (int d = 0; d < value.Count; d++)
                            {
                                Vector2 position = fruit.targetPosition + new Vector2(0, 350) - new Vector2(0, 500).RotatedBy(MathHelper.ToRadians((d) * 7 - value.Count * 7 / 2 + 3f));
                                tree.Fruits.Add(new Fruit(value[d], fruit.center, position, Vector2.Zero, i, fruit.layer + 1));
                            }
                        }
                        if (netsync && Main.netMode == NetmodeID.MultiplayerClient)
                        {

                            FargoNet.SendEnchantedTreeFruitPacket(t);
                            //NetMessage.SendData(MessageID.TileEntitySharing, -1, -1, null, tree.ID, tree.Position.X, tree.Position.Y);
                        }
                        //fruit.velocity = Vector2.Lerp(fruit.velocity, fruit.center.AngleTo(Main.MouseWorld).ToRotationVector2() * fruit.center.Distance(Main.MouseWorld), 0.07f);
                        fruit.center = Vector2.Lerp(fruit.center, Main.MouseWorld, 0.07f);
                        if (fruit.center.DistanceSQ(fruit.targetPosition) > 100 * 100)
                        {
                            fruit.grabbed = false;
                            Main.LocalPlayer.FargoMutant().grabbedFruit = null;
                            fruit.grabCooldown = 30;

                            if (Main.LocalPlayer.BuyItem(cost))
                            {
                                if (Main.netMode != NetmodeID.Server)
                                {
                                    int item = Item.NewItem(Main.LocalPlayer.GetSource_TileInteraction(tree.Position.X, tree.Position.Y, "EnchantedTreeDuplication"), fruit.center, fruit.type, prefixGiven: tree.Prefix);

                                    Main.item[item].GetGlobalItem<FargoGlobalItem>().Grabbed = Main.myPlayer;
                                    Main.item[item].GetGlobalItem<FargoGlobalItem>().FromEnchantedTree = true;
                                    //FargoNet.SyncItemFromFruitPacket(Main.item[item].type, Main.myPlayer, tree.Position.ToVector2(), fruit.center, item);
                                    NetMessage.SendData(MessageID.SyncItem, Main.myPlayer, number: item, number2: 1f);

                                }
                                else if (Main.netMode == NetmodeID.MultiplayerClient)
                                {
                                    //FargoNet.SyncItemFromFruitPacket(fruit.type, Main.myPlayer, tree.Position.ToVector2(), fruit.center);
                                }
                                SoundEngine.PlaySound(SoundID.Item176 with { Pitch = 0.2f }, fruit.center);
                            }
                            else
                            {
                                SoundEngine.PlaySound(SoundID.Item150 with { Pitch = 0f }, fruit.center);
                            }

                        }
                    }
                    if (fruit.despawnTimer > 0)
                    {
                        fruit.despawnTimer++;
                        if (fruit.despawnTimer > 20)
                        {
                            tree.Fruits.RemoveAt(i);
                        }
                    }
                }
            }
        }
    }
    public static void DrawEnchantedTrees()
    {
        for (int i = 0; i < EnchantedTreeSheet.EnchantedTrees.Count; i++)
        {
            if (FargoUtils.TryGetTileEntityAs(EnchantedTreeSheet.EnchantedTrees[i].X, EnchantedTreeSheet.EnchantedTrees[i].Y, out EnchantedTreeTileEntity tree))
            {
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.Camera.Sampler, DepthStencilState.None, Main.Camera.Rasterizer, null, transformMatrix: Main.Camera.GameViewMatrix.TransformationMatrix);
                Asset<Texture2D> line = TextureAssets.Extra[ExtrasID.FairyQueenLance];
                //draw lines
                for (int f = 0; f < tree.Fruits.Count; f++)
                {
                    Fruit fruit = tree.Fruits[f];
                    if (fruit.previousItem >= 0 && tree.Fruits.Count > fruit.previousItem && Main.LocalPlayer.DistanceSQ(fruit.center) < 1200 * 1200)
                    {
                        Vector2 pos = tree.Fruits[fruit.previousItem].center;
                        Main.EntitySpriteDraw(line.Value, pos - Main.screenPosition, null, Color.White * (1 - fruit.despawnTimer / 20f), pos.AngleTo(fruit.center), new Vector2(0, line.Height()) / 2, new Vector2(pos.DistanceSQ(fruit.center) / (line.Width() * line.Width()), 1), SpriteEffects.None);
                    }
                }

                //if (tree.Fruits.Count == 0) tree.Fruits.Add(new Fruit(ItemID.IronBrick, tree.Position.ToWorldCoordinates(), tree.Position.ToWorldCoordinates(), Vector2.Zero));
                //draw item after for on top
                for (int f = 0; f < tree.Fruits.Count; f++)
                {

                    Fruit fruit = tree.Fruits[f];
                    if (Main.LocalPlayer.DistanceSQ(fruit.center) < 1200 * 1200)
                        DrawItem(fruit.type, fruit.center, 1 - fruit.despawnTimer / 20f);

                }
                void DrawItem(int type, Vector2 position, float opacity = 1)
                {
                    //needed for animated item sprites
                    //Main.instance.LoadItem(type);
                    Main.GetItemDrawFrame(type, out _, out Rectangle frame);
                    Asset<Texture2D> item = TextureAssets.Item[type];
                    //disco backglow
                    for (int n = 0; n < 5; n++)
                    {
                        DrawData d = new(item.Value, position - Main.screenPosition + new Vector2((float)Math.Sin(tree.drawTimer + n * 2f) * 3, (float)Math.Cos(tree.drawTimer + n * 3f) * 3), frame, Color.White * 0.5f * opacity, 0, new Vector2(frame.Width, frame.Height) / 2, 1, SpriteEffects.None, 0);
                        d.shader = 108;
                        d.color = Main.DiscoColor * 0.5f * opacity;
                        Main.EntitySpriteDraw(d);
                    }
                    //real item
                    Main.EntitySpriteDraw(item.Value, position - Main.screenPosition, frame, Color.White * opacity, 0, new Vector2(frame.Width, frame.Height) / 2, 1, SpriteEffects.None, 0);
                }
                Main.spriteBatch.End();
            }
        }
    }
}
