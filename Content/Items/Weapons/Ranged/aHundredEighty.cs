using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace furrUtilities.Content.Items.Weapons.Ranged
{
	// This is a basic item template.
	// Please see tModLoader's ExampleMod for every other example:
	// https://github.com/tModLoader/tModLoader/tree/stable/ExampleMod
	public class aHundredEighty : ModItem
	{
		// The Display Name and Tooltip of this item can be edited in the 'Localization/en-US_Mods.furrUtilities.hjson' file.
		public override void SetDefaults()
		{
			Item.damage = 30;
			Item.DamageType = DamageClass.Ranged;
			Item.shoot = ProjectileID.WandOfSparkingSpark;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 10;
			Item.knockBack = 2;
			Item.noMelee = true;

			Item.width = 45;
			Item.height = 18;

			Item.useTime = 10;
			Item.useAnimation = 30;
			Item.reuseDelay = 20;
			Item.useStyle = ItemUseStyleID.Shoot;

			Item.value = Item.buyPrice(silver: 1);
			Item.rare = ItemRarityID.Blue;
			Item.autoReuse = false;
		}
		public override Vector2? HoldoutOffset()
		{
			return new Vector2(-10, -2);
		}
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Projectile.NewProjectileDirect(source, position, velocity * -1, type, damage, knockback);
			SoundEngine.PlaySound(SoundID.Item11);
			return false;
		}
	}
}
