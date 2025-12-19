using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace furrUtilities.Content.Projectiles
{
	public class sintonizedWandProjectile : ModProjectile
	{
		private static Asset<Texture2D> projectileTexture;
		public override void Load()
		{
			projectileTexture = Mod.Assets.Request<Texture2D>("Content/Projectiles/sintonizedWandProjectile");
		}
		public override void SetDefaults()
		{
			Projectile.penetrate = 5;
			Projectile.DamageType = DamageClass.Magic;

			Projectile.friendly = true;
			Projectile.timeLeft = 60 * 3;
			Projectile.width = (int)projectileTexture.Size().X;
			Projectile.height = (int)projectileTexture.Size().Y;
			Projectile.scale = 1.5f;
		}
		public override bool PreDraw(ref Color lightColor)
		{
			Color lightDisco = new Color(
				Terraria.Main.DiscoR,
				Terraria.Main.DiscoG,
				Terraria.Main.DiscoB);
			Vector2 vector = projectileTexture.Size() / 2f;
			Vector2 value = new Vector2((float)(Projectile.width / 2) - vector.X, Projectile.height - projectileTexture.Height());
			Vector2 vector2 = Projectile.position - Main.screenPosition + vector + value;
			Main.EntitySpriteDraw(
				projectileTexture.Value,
				Projectile.Center - Main.screenPosition,
				null,
				lightDisco,
				Projectile.rotation,
				projectileTexture.Size() * 0.5f,
				Projectile.scale,
				SpriteEffects.None,
				0
			);

			return false;
		}
		public override void AI()
		{
			Projectile.velocity.Y *= 1.01f;
			Projectile.velocity.X *= 1.01f;
			Projectile.rotation += 1;
			Dust dust;
			dust = Terraria.Dust.NewDustPerfect(Projectile.Center, DustID.RainbowTorch, new Vector2(0f, 0f), 0, Main.DiscoColor, 1f);
			dust.noGravity = true;

			Lighting.AddLight(Projectile.position, Terraria.Main.DiscoR * 0.0039f, Terraria.Main.DiscoG * 0.0039f, Terraria.Main.DiscoB * 0.0039f);
		}
		public override void OnKill(int timeLeft)
		{
			Projectile.NewProjectile(
				Projectile.GetSource_FromThis(),
				Projectile.position,
				new Vector2(0, 0),
				ModContent.ProjectileType<sintonizedExplosion>(),
				Projectile.damage / 30, //if the damage ever is zero this will deal so much damage terraria will be unable to handle it
				0,
				Projectile.owner
			);
		}
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			Projectile.NewProjectile(
				Projectile.GetSource_FromThis(),
				target.position,
				new Vector2(0, 0),
				ModContent.ProjectileType<sintonizedExplosion>(),
				Projectile.damage / 10, //if the damage ever is zero this will deal so much damage terraria will be unable to handle it
				0,
				Projectile.owner
			);
		}
	}
}