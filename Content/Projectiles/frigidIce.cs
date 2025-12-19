using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace furrUtilities.Content.Projectiles
{
    public class frigidIce : ModProjectile
    {
        private static Asset<Texture2D> projectileTexture;
        public Color Color;

        public override void Load()
        {
            projectileTexture = Mod.Assets.Request<Texture2D>("Content/Projectiles/frigidIce");
        }
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 6;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Magic;
            Projectile.friendly = true;
            Projectile.timeLeft = 120;
            Projectile.width = 30;
            Projectile.scale *= 1.3f;
            Projectile.height = 30;
            Projectile.tileCollide = true;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            int frameHeight = projectileTexture.Height() / Main.projFrames[Projectile.type];
            int startY = frameHeight * Projectile.frame;

            // Get this frame on texture
            Rectangle sourceRectangle = new Rectangle(0, startY, projectileTexture.Width(), frameHeight);

            Main.EntitySpriteDraw(
                projectileTexture.Value,
                Projectile.Center - Main.screenPosition,
                sourceRectangle,
                Color = new Color(255, 255, 255),
                Projectile.rotation,
                sourceRectangle.Size() * 0.5f,
                Projectile.scale,
                SpriteEffects.None,
                0
            );
            return false;
        }
        public override void AI()
        {
            if (Projectile.ai[1] == 0)
            {
                var rand = new Random();
                SoundEngine.PlaySound(SoundID.Item14);
                Projectile.frame = rand.Next(1, 6);
                Projectile.ai[1] = rand.NextSingle() - 0.5f;
            }
            Projectile.rotation += Projectile.ai[1];
            Projectile.velocity.Y += 0.8f;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            var rand = new Random();
            Projectile.velocity.Y = rand.Next(5, 12) * -1;
            Projectile.ai[1] = rand.NextSingle() - 0.5f;
            for (int i = 0; i < 20; i++)
            {
                if (Main.rand.NextFloat() < 0.7f)
                {
                    Dust dust;
                    //float SpeedY = -1 + (Main.rand.Next(-50, 50) * 0.01f);
                    //float SpeedX = Main.rand.Next(-50, 50) * 0.01f;
                    float SpeedX = Main.rand.Next(-30, 30) * 0.1f;
                    float SpeedY = -2;
                    Vector2 Position = new Vector2(Projectile.Center.X - (Projectile.width / 2), Projectile.Center.Y + (Projectile.height / 2));
                    // You need to set position depending on what you are doing. You may need to subtract width/2 and height/2 as well to center the spawn rectangle.
                    dust = Main.dust[Terraria.Dust.NewDust(Position, Projectile.width, 0, DustID.Ice, SpeedX, SpeedY, 0, new Color(255, 255, 255), 1.3f)];
                    dust.noGravity = true;
                    dust.fadeIn = Main.rand.Next(70, 100) * 0.01f;
                }
            }
            SoundEngine.PlaySound(SoundID.Item10);
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            var rand = new Random();
            for (int i = 0; i < 20; i++)
            {
                if (Main.rand.NextFloat() < 0.7f)
                {
                    Dust dust;
                    //float SpeedY = -1 + (Main.rand.Next(-50, 50) * 0.01f);
                    //float SpeedX = Main.rand.Next(-50, 50) * 0.01f;
                    float SpeedX = Main.rand.Next(-30, 30) * 0.1f;
                    float SpeedY = -2;
                    // You need to set position depending on what you are doing. You may need to subtract width/2 and height/2 as well to center the spawn rectangle.
                    dust = Main.dust[Terraria.Dust.NewDust(Projectile.Center, 0, 0, DustID.Ice, SpeedX, SpeedY, 0, new Color(255, 255, 255), 1.6f)];
                    dust.noGravity = true;
                    dust.fadeIn = Main.rand.Next(70, 100) * 0.01f;
                }
            }
            for (int i = 0; i < 5; i++)
            {
                Projectile.NewProjectile(
                    Projectile.GetSource_FromThis(),
                    Projectile.position,
                    new Vector2(rand.Next(-20, 20) * 0.1f, -2),
                    ProjectileID.FrostArrow,
                    Projectile.damage / 4, //if the damage ever is zero this will deal so much damage terraria will be unable to handle it
                    0,
                    Projectile.owner);
            }
        }
    }
}