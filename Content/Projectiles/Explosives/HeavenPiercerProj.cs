using Fargowiltas.Content.Items.Explosives;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics;
using Terraria.Graphics.CameraModifiers;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Fargowiltas.Content.Projectiles;

public class HeavenPiercerProj : ModProjectile
{
    public static VertexStrip trail = new VertexStrip();
    public static bool digging;
    public Vector2 hit_spot;
    public float starSpin;
    public float starSize;
    public float[] ray_dirs;
    public float[] rayLongs;

    public override string Texture => "Fargowiltas/Content/Items/Explosives/HeavenPiercer";

    public override void SetDefaults()
    {
        Projectile.width = 14; Projectile.height = 14;
        Projectile.penetrate = -1;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.netImportant = true;
    }

    public override bool? CanDamage()
    {
        return false;
    }

    public override bool? CanCutTiles()
    {
        return false;
    }

    public override bool ShouldUpdatePosition()
    {
        return Projectile.ai[0] == 1;
    }

    public override void AI()
    {
        Player player = Main.player[Projectile.owner];
        if (!player.active || player.dead || player.Distance(Projectile.Center) > 3000)
        {
            Projectile.Kill();
            return;
        }

        Projectile.timeLeft = 2;
        Projectile.tileCollide = Projectile.ai[0] == 1;
        Projectile.extraUpdates = Projectile.ai[0] == 1 ? 2 : 0;
        Projectile.ai[1]++;

        if (Projectile.ai[0] == 0)
        {
            if (player.CCed || player.noBuilding || player.HeldItem.type != ModContent.ItemType<HeavenPiercer>())
            {
                Projectile.Kill();
            }
            else
            {
                if (Projectile.owner == Main.myPlayer)
                {
                    float mouse_angle = (Main.MouseWorld - player.MountedCenter).ToRotation();
                    if (Math.Abs(MathHelper.WrapAngle(mouse_angle - Projectile.ai[2])) > 0.02f)
                    {
                        Projectile.ai[2] = mouse_angle;
                        Projectile.netUpdate = true;
                    }
                }

                player.ChangeDir(Math.Cos(Projectile.ai[2]) >= 0 ? 1 : -1);
                player.heldProj = Projectile.whoAmI;
                player.itemTime = 2;
                player.itemAnimation = 2;
                float arm = Projectile.ai[2] - player.direction * 2.5f * MathHelper.SmoothStep(0f, 1f, Math.Min(Projectile.ai[1] / 18, 1f)) - MathHelper.PiOver2;
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, arm);
                Projectile.Center = player.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, arm) + Projectile.ai[2].ToRotationVector2() * 90;

                if (Projectile.ai[1] >= 24 && Projectile.owner == Main.myPlayer)
                {
                    Vector2 start = player.MountedCenter;
                    if (Collision.CanHitLine(start, 1, 1, start + Projectile.ai[2].ToRotationVector2() * 90, 1, 1))
                        start += Projectile.ai[2].ToRotationVector2() * 90;

                    Projectile.Center = start;
                    Projectile.velocity = Projectile.ai[2].ToRotationVector2() * 20;
                    Projectile.ai[0] = 1;
                    Projectile.ai[1] = 0;
                    Projectile.netUpdate = true;
                    SoundEngine.PlaySound(SoundID.Item1, player.Center);
                }
            }
        }
        else if (Projectile.ai[0] == 1)
        {
            if (Projectile.ai[1] >= 60)
            {
                Projectile.ai[0] = 5;
                Projectile.ai[1] = 0;
                Projectile.netUpdate = true;
            }
        }
        else if (Projectile.ai[0] == 2)
        {
            MoveBack(player, 35f - Projectile.ai[1] * 5.4f);
            if (Projectile.ai[1] >= 6)
            {
                Projectile.ai[0] = 3;
                Projectile.ai[1] = 0;
                Projectile.netUpdate = true;
            }
        }
        else if (Projectile.ai[0] == 3)
        {
            MoveBack(player, MathHelper.SmoothStep(1f, 6f, Projectile.ai[1] / 20));
            if (Projectile.ai[1] == 5)
                SoundEngine.PlaySound(SoundID.Item132, Projectile.Center);
            if (Projectile.ai[1] >= 20)
            {
                Projectile.ai[0] = 4;
                Projectile.ai[1] = 0;
                Projectile.netUpdate = true;
            }
        }
        else if (Projectile.ai[0] == 4)
        {
            MoveBack(player, 6);
            if (Projectile.ai[1] >= 6)
            {
                Projectile.ai[0] = 5;
                Projectile.ai[1] = 0;
                Projectile.netUpdate = true;
            }
        }
        else if (Projectile.ai[0] == 5)
        {
            Vector2 grip = Projectile.Center - Projectile.ai[2].ToRotationVector2() * 90;
            Vector2 toHand = player.MountedCenter - grip;
            float speed = Math.Min(6 + Projectile.ai[1] * 3.6f, 96);
            if (toHand.Length() <= Math.Max(speed, 8f))
            {
                SoundEngine.PlaySound(SoundID.Item7, player.Center);
                Projectile.Kill();
            }
            else
            {
                grip += Vector2.Normalize(toHand) * speed;
                Projectile.ai[2] = Projectile.ai[2].AngleLerp((grip - player.MountedCenter).ToRotation(), 0.25f);
                Projectile.Center = grip + Projectile.ai[2].ToRotationVector2() * 90;
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (grip - player.MountedCenter).ToRotation() - MathHelper.PiOver2);
            }
        }

        if ((Projectile.ai[0] == 2 || Projectile.ai[0] == 3 || Projectile.ai[0] == 4) && Projectile.localAI[1] == 0)
        {
            Projectile.localAI[1] = 1;
            hit_spot = Projectile.Center;
            starSpin = Main.rand.NextFloat(MathHelper.TwoPi);
            starSize = Main.rand.NextFloat(0.8f, 1.2f);
            ray_dirs = new float[16];
            rayLongs = new float[16];

            float spin = Main.rand.NextFloat(MathHelper.TwoPi);
            for (int i = 0; i < 16; i++)
            {
                ray_dirs[i] = spin + MathHelper.TwoPi * (i + Main.rand.NextFloat(-0.35f, 0.35f)) / 16;
                rayLongs[i] = (i % 2 == 0 ? 320f : 200f) * Main.rand.NextFloat(0.7f, 1.3f);
            }

            SoundEngine.PlaySound(SoundID.Item116, Projectile.Center);
            if (!Main.dedServ)
                Main.instance.CameraModifiers.Add(new PunchCameraModifier(hit_spot, Projectile.ai[2].ToRotationVector2(), 10f, 7f, 20, 1200f, "HeavenPiercerProj"));
        }
        if (Projectile.localAI[1] == 1 && Projectile.localAI[0] < 18)
            Projectile.localAI[0]++;
        GetGlow(out float glow, out float size);
        Lighting.AddLight(Projectile.Center - Projectile.ai[2].ToRotationVector2() * 68, Color.Gold.ToVector3() * glow);
        if (Projectile.localAI[1] == 1 && Projectile.localAI[0] < 18)
            Lighting.AddLight(hit_spot, Color.Gold.ToVector3() * 4f * (1f - Projectile.localAI[0] / 18));
    }

    public void GetGlow(out float glow, out float size)
    {
        glow = 0;
        size = 0;

        if (Projectile.ai[0] == 0)
        {
            glow = Math.Min(Projectile.ai[1] / 24, 1f);
            size = MathHelper.Lerp(2f, 6f, glow);
        }
        else if (Projectile.ai[0] == 1)
        {
            glow = 1;
            size = 6;
        }
        else if (Projectile.ai[0] == 2)
        {
            glow = Math.Max(1f - Projectile.ai[1] / 6, 0f);
            size = 6;
        }
        else if (Projectile.ai[0] == 5)
        {
            glow = Projectile.localAI[1] == 1 ? 0f : Math.Max(1f - Projectile.ai[1] / 6f, 0f);
            size = 6;
        }
    }

    public void MoveBack(Player player, float distance)
    {
        Vector2 toHand = player.MountedCenter - (Projectile.Center - Projectile.ai[2].ToRotationVector2() * 90);
        if (toHand != Vector2.Zero)
            Projectile.Center += Vector2.Normalize(toHand) * Math.Min(distance, toHand.Length());
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        if (Projectile.ai[0] != 1)
            return false;

        bool hitX = Projectile.velocity.X != oldVelocity.X;
        bool hitY = Projectile.velocity.Y != oldVelocity.Y;
        Point dir = hitX && (!hitY || Math.Abs(oldVelocity.X) >= Math.Abs(oldVelocity.Y)) ? new Point(Math.Sign(oldVelocity.X), 0) : new Point(0, Math.Sign(oldVelocity.Y));

        Projectile.Center += Projectile.velocity;
        Projectile.velocity = Vector2.Zero;
        Projectile.numUpdates = -1;
        Projectile.ai[2] = oldVelocity.ToRotation();
        Projectile.ai[0] = 2;
        Projectile.ai[1] = 0;
        Projectile.netUpdate = true;

        Player player = Main.player[Projectile.owner];
        if (Projectile.owner == Main.myPlayer && !player.noBuilding)
        {
            var pickaxe = player.GetBestPickaxe() ?? ContentSamples.ItemsByType[ItemID.CopperPickaxe];
            Point position = (Projectile.Center + dir.ToVector2() * (Projectile.width / 2 + 2)).ToTileCoordinates();
            int radius = 11;

            digging = true;
            for (int x = -radius; x < radius; x++)
            {
                for (int y = -radius; y < radius; y++)
                {
                    int xPosition = x + position.X;
                    int yPosition = y + position.Y;

                    if ((x + 0.5f) * (x + 0.5f) + (y + 0.5f) * (y + 0.5f) > radius * radius || !WorldGen.InWorld(xPosition, yPosition))
                        continue;
                    if (Main.tile[xPosition, yPosition].HasTile && FargoGlobalProjectile.InstaDestructionCheck(xPosition, yPosition, player, pickaxe))
                    {
                        WorldGen.KillTile(xPosition, yPosition);
                        if (Main.netMode == NetmodeID.MultiplayerClient)
                            NetMessage.SendData(MessageID.TileManipulation, number: 0, number2: xPosition, number3: yPosition);
                    }
                    if (player.Center.Y <= Main.worldSurface * 16 && Main.tile[xPosition, yPosition].WallType > WallID.None && FargoGlobalProjectile.OkayToDestroyTileAt(xPosition, yPosition, true))
                    {
                        WorldGen.KillWall(xPosition, yPosition);
                        if (Main.netMode == NetmodeID.MultiplayerClient)
                            NetMessage.SendData(MessageID.TileManipulation, number: 2, number2: xPosition, number3: yPosition);
                    }
                }
            }
            digging = false;
        }
        return false;
    }

    public void GetSpot(out float rot, out Vector2 pos)
    {
        rot = Projectile.ai[2];
        pos = Projectile.Center;
        if (Projectile.ai[0] == 3)
        {
            rot = Projectile.ai[2] + (Math.Cos(Projectile.ai[2]) >= 0 ? 1 : -1) * MathHelper.TwoPi * MathHelper.SmoothStep(0f, 1f, Projectile.ai[1] / 20);
            pos = Projectile.Center - Projectile.ai[2].ToRotationVector2() * 68 + rot.ToRotationVector2() * 68;
        }
    }

    public override bool PreDraw(ref Color lightColor)
    {
        GetSpot(out float rot, out Vector2 pos);
        Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, pos - Main.screenPosition, null, lightColor, rot + 1.11f, new Vector2(64, 2), Projectile.scale, SpriteEffects.None);
        return false;
    }

    public void draw_stuff(Matrix matrix)
    {
        Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, RasterizerState.CullNone, null, matrix);
        Main.spriteBatch.End();

        if (Projectile.ai[0] == 3)
        {
            float progress = MathHelper.SmoothStep(0f, 1f, Projectile.ai[1] / 20);
            float earlier = MathHelper.SmoothStep(0f, 1f, Math.Max(Projectile.ai[1] - 4, 0) / 20);
            Vector2[] points = new Vector2[24];
            float[] rots = new float[24];

            for (int i = 0; i < 24; i++)
            {
                float angle = Projectile.ai[2] + (Math.Cos(Projectile.ai[2]) >= 0 ? 1 : -1) * MathHelper.TwoPi * MathHelper.Lerp(progress, earlier, i / 23f);
                points[i] = Projectile.Center - Projectile.ai[2].ToRotationVector2() * 68 + angle.ToRotationVector2() * 68 * 0.75f;
                rots[i] = angle + (Math.Cos(Projectile.ai[2]) >= 0 ? 1 : -1) * MathHelper.PiOver2;
            }

            Shader1();
            trail.PrepareStripWithProceduralPadding(points, rots,
                p => { Color c = Color.Lerp(Color.White, Color.Gold, p) * (1f - p); c.A /= 2; return c; },
                p => 14f,
                -Main.screenPosition, true);
            Done();
        }
        if (Projectile.localAI[1] == 1 && Projectile.localAI[0] < 18)
        {
            float t = Projectile.localAI[0];
            float grow = 1 - (float)Math.Pow(1 - t / 18, 3);
            float a = 1 - t / 18;

            if (t < 6)
                Circle(40 + t * 10, 40 + t * 10, Color.White, 1 - t / 6);
            Circle(14 + 246 * grow, 44 - t * 2.2f, Color.Gold, a);
            Circle(6 + 174 * grow, 30 - t * 1.5f, Color.LightYellow, a);
            if (t > 3.5f)
            {
                float a2 = (t - 3.5f) / 14.5f;
                Circle(10 + a2 * 210, 26 - a2 * 24, Color.Orange, 1 - a2);
            }

            Vector2[] points = new Vector2[12];
            float[] rots = new float[12];
            for (int j = 0; j < 16; j++)
            {
                for (int i = 0; i < 12; i++)
                {
                    points[i] = hit_spot + ray_dirs[j].ToRotationVector2() * (rayLongs[j] * grow) * i / 11f;
                    rots[i] = ray_dirs[j];
                }
                Shader1();
                trail.PrepareStripWithProceduralPadding(points, rots, p => { Color c = Color.Lerp(Color.White, Color.Gold, p) * a; c.A /= 2; return c; }, p => 22f * a * (1f - p), -Main.screenPosition, true);
                Done();
            }

            float len1 = 360 * starSize * (0.4f + 0.6f * a);
            float len2 = 260 * starSize * (0.4f + 0.6f * a);
            StarLine(starSpin, len1, 48 * a, Color.Gold, a);
            StarLine(starSpin, len1 * 0.65f, 22 * a, Color.White, a);
            StarLine(starSpin + 1.57f, len2, 48 * a, Color.Gold, a);
            StarLine(starSpin + 1.57f, len2 * 0.65f, 22 * a, Color.White, a);
            StarLine(starSpin + 3.14f, len1, 48 * a, Color.Gold, a);
            StarLine(starSpin + 3.14f, len1 * 0.65f, 22 * a, Color.White, a);
            StarLine(starSpin + 4.71f, len2, 48 * a, Color.Gold, a);
            StarLine(starSpin + 4.71f, len2 * 0.65f, 22 * a, Color.White, a);
        }

        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, null, matrix);
        GetSpot(out float rot, out Vector2 pos);
        GetGlow(out float glow, out float size);
        if (glow > 0f)
        {
            for (int j = 1; j <= 2; j++)
            {
                for (int i = 0; i < 8; i++)
                {
                    Vector2 offset = (MathHelper.TwoPi * i / 8).ToRotationVector2() * size * j / 2f;
                    Main.EntitySpriteDraw(TextureAssets.Projectile[Type].Value, pos + offset - Main.screenPosition, null, new Color(255, 220, 110, 0) * (glow * 0.2f), rot + 1.11f, new Vector2(64, 2), Projectile.scale, SpriteEffects.None);
                }
            }
        }
        Main.spriteBatch.End();
    }

    public void StarLine(float angle, float length, float width, Color color, float opacity)
    {
        Vector2[] points = new Vector2[16];
        float[] rots = new float[16];

        for (int i = 0; i < 16; i++)
        {
            points[i] = hit_spot + angle.ToRotationVector2() * length * i / 15f;
            rots[i] = angle;
        }
        Shader1();
        trail.PrepareStripWithProceduralPadding(points, rots, p => { Color c = color * opacity; c.A /= 2; return c; }, p => width * (1f - p) * (1f - p), -Main.screenPosition, true);
        Done();
    }

    public void Circle(float radius, float width, Color color, float opacity)
    {
        Vector2[] points = new Vector2[65];
        float[] rots = new float[65];

        for (int j = 0; j < 4; j++)
        {
            for (int i = 0; i < 65; i++)
            {
                float angle = MathHelper.PiOver2 * j + MathHelper.TwoPi * i / 64;
                points[i] = hit_spot + angle.ToRotationVector2() * radius;
                rots[i] = angle + MathHelper.PiOver2;
            }
            Shader1();
            trail.PrepareStrip(points, rots, p => { Color c = color * (0.15f * opacity); c.A /= 2; return c; }, p => width, -Main.screenPosition, 65, true);
            Done();
        }
    }

    public static void Shader1()
    {
        MiscShaderData shader = GameShaders.Misc["MagicMissile"];
        shader.UseSaturation(-2.8f);
        shader.UseOpacity(2f);
        shader.Apply();
    }

    public static void Done()
    {
        trail.DrawTrail();
        Main.pixelShader.CurrentTechnique.Passes[0].Apply();
    }
}

public class HeavenPiercerTileDust : GlobalTile
{
    public override bool CreateDust(int i, int j, int type, ref int dustType)
    {
        if (!HeavenPiercerProj.digging)
            return true;
        if (dustType >= 0)
            dustType = Main.rand.NextFromList(DustID.FireworkFountain_Yellow, DustID.SolarFlare, DustID.IchorTorch);
        return Main.rand.NextBool(50);
    }
}

public class HeavenPiercerWallDust : GlobalWall
{
    public override bool CreateDust(int i, int j, int type, ref int dustType)
    {
        if (!HeavenPiercerProj.digging)
            return true;
        if (dustType >= 0)
            dustType = Main.rand.NextFromList(DustID.FireworkFountain_Yellow, DustID.SolarFlare, DustID.IchorTorch);
        return Main.rand.NextBool(50);
    }
}
public class HeavenPiercerPixels : ModSystem
{
    public static RenderTarget2D screen_1;
    public static RenderTarget2D screen2;
    public static bool drawn;

    public override void Load()
    {
        if (Main.dedServ)
            return;

        On_Main.CheckMonoliths += Render;
        On_Main.DrawProjectiles += DrawIt;
    }

    public override void Unload()
    {
        if (Main.dedServ)
            return;

        Main.QueueMainThreadAction(() =>
        {
            screen_1?.Dispose();
            screen2?.Dispose();
            screen_1 = null;
            screen2 = null;
        });
    }

    public static void Render(On_Main.orig_CheckMonoliths orig)
    {
        orig();
        drawn = false;
        if (Main.gameMenu)
            return;

        GraphicsDevice device = Main.instance.GraphicsDevice;
        RenderTargetBinding[] old = null;

        foreach (Projectile projectile in Main.ActiveProjectiles)
        {
            if (projectile.type != ModContent.ProjectileType<HeavenPiercerProj>())
                continue;

            if (!drawn)
            {
                if (screen_1 == null || screen_1.IsDisposed || screen_1.Width != Main.screenWidth || screen_1.Height != Main.screenHeight)
                {
                    screen_1?.Dispose();
                    screen_1 = new RenderTarget2D(Main.instance.GraphicsDevice, Main.screenWidth, Main.screenHeight);
                }
                old = device.GetRenderTargets();
                device.SetRenderTarget(screen_1);
                device.Clear(Color.Transparent);
                drawn = true;
            }

            device.BlendState = BlendState.AlphaBlend;
            device.DepthStencilState = DepthStencilState.None;
            device.RasterizerState = RasterizerState.CullNone;
            device.SamplerStates[0] = SamplerState.LinearWrap;
            ((HeavenPiercerProj)projectile.ModProjectile).draw_stuff(Main.GameViewMatrix.TransformationMatrix);
        }

        if (!drawn)
            return;
        int width = Math.Max((int)(Main.screenWidth / (2 * Main.GameViewMatrix.Zoom.X)), 1);
        int height = Math.Max((int)(Main.screenHeight / (2 * Main.GameViewMatrix.Zoom.Y)), 1);
        if (screen2 == null || screen2.IsDisposed || screen2.Width != width || screen2.Height != height)
        {
            screen2?.Dispose();
            screen2 = new RenderTarget2D(Main.instance.GraphicsDevice, width, height);
        }
        device.SetRenderTarget(screen2);
        device.Clear(Color.Transparent);
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Opaque, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone);
        Main.spriteBatch.Draw(screen_1, new Rectangle(0, 0, width, height), Color.White);
        Main.spriteBatch.End();

        device.SetRenderTargets(old);
    }

    public static void DrawIt(On_Main.orig_DrawProjectiles orig, Main self)
    {
        if (drawn && screen2 != null && !screen2.IsDisposed)
        {
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone);
            Main.spriteBatch.Draw(screen2, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Color.White);
            Main.spriteBatch.End();
        }
        orig(self);
    }
}
