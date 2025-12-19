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
	public class sintonizedExplosion : ModProjectile
	{
		private static Asset<Texture2D> projectileTexture;
		public override void Load()
		{
			projectileTexture = Mod.Assets.Request<Texture2D>("Content/Projectiles/sintonizedExplosion");
		}
		public override void SetStaticDefaults()
		{
			Main.projFrames[Projectile.type] = 13;
		}
		public override void SetDefaults()
		{
			Projectile.penetrate = -1;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.friendly = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 10;
			Projectile.timeLeft = 60;
			Projectile.width = 40;
			Projectile.scale *= 2;
			Projectile.height = 40;
			Projectile.tileCollide = false;
		}
		public override bool PreDraw(ref Color lightColor)
		{
			Color lightDisco = new Color(
				Terraria.Main.DiscoR,
				Terraria.Main.DiscoG,
				Terraria.Main.DiscoB,
				0.5f);
			Vector2 vector = projectileTexture.Size() / 2f;
			Vector2 value = new Vector2((float)(Projectile.width / 2) - vector.X, Projectile.height - projectileTexture.Height());
			Vector2 vector2 = Projectile.position - Main.screenPosition + vector + value;
			// THANKS HEAVENS FOR THE BLESSING OF EXAMPLE MOD
			// Calculating frameHeight and current Y pos dependence of frame
			// If texture without animation frameHeight is always texture.Height and startY is always 0
			int frameHeight = projectileTexture.Height() / Main.projFrames[Projectile.type];
			int startY = frameHeight * Projectile.frame;

			// Get this frame on texture
			Rectangle sourceRectangle = new Rectangle(0, startY, projectileTexture.Width(), frameHeight);

			Main.EntitySpriteDraw(
				projectileTexture.Value,
				Projectile.Center - Main.screenPosition,
				sourceRectangle,
				lightDisco,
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
				for (int i = 0; i < 15; i++)
				{
					var velocity = new Vector2(Main.rand.Next(-50, 50) * 0.1f,
										   Main.rand.Next(-50, 50) * 0.1f);
					Dust dust;
					dust = Dust.NewDustPerfect(Projectile.Center, DustID.RainbowTorch, velocity, 0, Main.DiscoColor, 3f);
					dust.noGravity = true;
				}
				Projectile.ai[1] = rand.NextSingle() - 0.5f;
			}
			Projectile.rotation += Projectile.ai[1] * 0.2f;
			Projectile.position.Y -= 0.01f;
			if (++Projectile.frameCounter >= 5)
			{
				Projectile.frameCounter = 0;
				if (Projectile.frame < 13)
				{
					Projectile.frame += 1;
				}
			}
			Lighting.AddLight(Projectile.position, Terraria.Main.DiscoR * 0.0039f, Terraria.Main.DiscoG * 0.0039f, Terraria.Main.DiscoB * 0.0039f);
		}
	}
}