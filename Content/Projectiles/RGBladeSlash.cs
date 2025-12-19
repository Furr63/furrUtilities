using System;
using Terraria;
using Terraria.ModLoader;

namespace furrUtilities.Content.Projectiles
{
    public class RGBladeSlash : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Projectile.DamageType = DamageClass.Melee;
            Projectile.friendly = true;
            Projectile.timeLeft = 120;
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Projectile.timeLeft > 30)
            {
                Projectile.timeLeft = 10;
            }
            Projectile.alpha = (int)(Projectile.timeLeft * 25.5);
            Main.NewText(Projectile.timeLeft);
            var player = Main.player[Projectile.owner];
            Projectile.position = player.Center;
            Projectile.scale += 0.01f;
            Projectile.rotation = (float)Math.Atan2(Main.MouseScreen.Y - Projectile.Center.Y, Main.MouseScreen.X - Projectile.Center.X);
        }
    }
}