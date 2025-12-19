using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace furrUtilities.Content.Projectiles
{
    public class panettoneProjectile : ModProjectile
    {
        public override string Texture => "furrUtilities/Content/Items/Weapons/Ranged/fruitPanettone";
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.friendly = true;
            Projectile.timeLeft = 120;
            Projectile.width = 30;
            Projectile.scale = 1;
            Projectile.height = 30;
            Projectile.tileCollide = true;
        }
        public override void AI()
        {
            if (Projectile.ai[1] == 0)
            {
                SoundEngine.PlaySound(SoundID.Item14);
                Projectile.frame = Main.rand.Next(1, 6);
                Projectile.ai[1] = Main.rand.Next(-10, 10) * 0.1f;
            }
            Projectile.rotation += Projectile.ai[1];
            Projectile.velocity.Y += 0.4f;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            int[] Debuff = new int[5];
            int[] Duration = new int[5];
            for (int i = 0; i < 3; i++)
            {
                Duration[i] = 60 * 20;
                switch (Main.rand.Next(0, 24))
                {
                    case 1:
                    case 2:
                    case 3:
                        Debuff[i] = BuffID.Poisoned;
                        break;
                    case 4:
                    case 5:
                    case 6:
                        Debuff[i] = BuffID.OnFire;
                        break;
                    case 7:
                    case 8:
                    case 9:
                        Debuff[i] = BuffID.Frostburn;
                        break;
                    case 10:
                        Debuff[i] = BuffID.Bleeding;
                        break;
                    case 11:
                        Debuff[i] = BuffID.Midas;
                        Duration[i] = 60 * 40;
                        break;
                    case 12:
                        Debuff[i] = BuffID.Confused;
                        Duration[i] = 60 * 5;
                        break;
                    case 13:
                        Debuff[i] = BuffID.CursedInferno;
                        break;
                    case 14:
                    case 15:
                        Debuff[i] = BuffID.Ichor;
                        break;
                    case 16:
                        Debuff[i] = BuffID.Venom;
                        break;
                    case 17:
                        Debuff[i] = BuffID.Slimed;
                        Duration[i] = 60 * 5;
                        break;
                    case 18:
                        Debuff[i] = BuffID.Oiled;
                        break;
                    case 19:
                        Debuff[i] = BuffID.Stinky;
                        Duration[i] = 60 * 5;
                        break;
                    case 20:
                        Debuff[i] = BuffID.Wet;
                        Duration[i] = 60 * 5;
                        break;
                    case 21:
                        Debuff[i] = BuffID.Lovestruck;
                        Duration[i] = 60 * 5;
                        break;
                    case 22:
                        Debuff[i] = BuffID.ShadowFlame;
                        break;
                    case 23:
                        Debuff[i] = 169; //penetrated debuff hopefully this doesn't breaks the game lol
                        break;
                    default:
                        Debuff[i] = BuffID.OnFire;
                        break;
                }
                target.AddBuff(Debuff[i], Duration[i]);
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                if (Main.rand.NextFloat() < 0.7f)
                {
                    Dust dust;
                    float SpeedX = Main.rand.Next(-30, 30) * 0.1f;
                    float SpeedY = -2;
                    // You need to set position depending on what you are doing. You may need to subtract width/2 and height/2 as well to center the spawn rectangle.
                    dust = Main.dust[Terraria.Dust.NewDust(Projectile.Center, 0, 0, DustID.Dirt, SpeedX, SpeedY, 0, new Color(255, 255, 255), 1.6f)];
                    dust.noGravity = true;
                    dust.fadeIn = Main.rand.Next(70, 100) * 0.01f;
                }
            }
        }
    }
}