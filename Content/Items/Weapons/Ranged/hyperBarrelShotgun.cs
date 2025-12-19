using System.Diagnostics.CodeAnalysis;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace furrUtilities.Content.Items.Weapons.Ranged
{
	// This is a basic item template.
	// Please see tModLoader's ExampleMod for every other example:
	// https://github.com/tModLoader/tModLoader/tree/stable/ExampleMod
	public class hyperBarrelShotgun : ModItem
	{
		// The Display Name and Tooltip of this item can be edited in the 'Localization/en-US_Mods.furrUtilities.hjson' file.
		public override void SetDefaults()
		{
			Item.damage = 1;
			Item.DamageType = DamageClass.Ranged;
			Item.shoot = ProjectileID.WandOfSparkingSpark;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 10;
			Item.knockBack = 6;
			Item.noMelee = true;

			Item.width = 45;
			Item.height = 18;

			Item.useTime = 110;
			Item.useAnimation = 110;
			Item.useStyle = ItemUseStyleID.Shoot;

			Item.value = Item.buyPrice(silver: 1);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item36;
			Item.autoReuse = false;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			const int bullets = 50;
			for (int i = 0; i < bullets; i++)
			{
				Vector2 speed = new Vector2(0, 0);
				if (i < 10)
				{
					speed = velocity.RotatedByRandom(MathHelper.ToRadians(10));
				}
				else
				{
					speed = velocity.RotatedByRandom(MathHelper.ToRadians(70));
				}
				speed *= 1f - Main.rand.NextFloat(0.2f);
				Projectile.NewProjectileDirect(source, position, speed, type, damage, knockback);
			}
			return false;
		}
		public override Vector2? HoldoutOffset()
		{
			return new Vector2(-2f, -2f);
		}
		public override void AddRecipes()
		{
			Recipe recipe = CreateRecipe();
			recipe.AddIngredient(ItemID.Musket, 3);
			recipe.AddIngredient(ItemID.FlintlockPistol, 2);
			recipe.AddIngredient(ItemID.Boomstick, 1);
			recipe.AddIngredient(ItemID.IllegalGunParts, 1);
			recipe.AddTile(TileID.Anvils);
			recipe.Register();
		}
	}
}
