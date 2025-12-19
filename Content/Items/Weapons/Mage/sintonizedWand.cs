using furrUtilities.Content.Projectiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace furrUtilities.Content.Items.Weapons.Mage
{
	// This is a basic item template.
	// Please see tModLoader's ExampleMod for every other example:
	// https://github.com/tModLoader/tModLoader/tree/stable/ExampleMod
	public class sintonizedWand : ModItem
	{
		private static Asset<Texture2D> itemTexture;
		public override void Load()
		{
			itemTexture = Mod.Assets.Request<Texture2D>("Content/Items/Weapons/Mage/sintonizedWand");
		}
		// The Display Name and Tooltip of this item can be edited in the 'Localization/en-US_Mods.furrUtilities.hjson' file.
		public override void SetDefaults()
		{
			Item.damage = 36;
			Item.DamageType = DamageClass.Magic;
			Item.shoot = ModContent.ProjectileType<sintonizedWandProjectile>();
			Item.shootSpeed = 8;
			Item.knockBack = 6;
			Item.mana = 10;

			Item.width = 40;
			Item.height = 40;

			Item.UseSound = SoundID.Item9;
			Item.useTime = 40;
			Item.useAnimation = 40;
			Item.staff[Type] = true;
			Item.noMelee = true;
			Item.useStyle = ItemUseStyleID.Shoot;

			Item.value = Item.buyPrice(silver: 1);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item9;
			Item.autoReuse = true;
		}
		public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
		{
			Texture2D itemTexture = TextureAssets.Item[Item.type].Value;
			Color lightDisco = new Color(
				Terraria.Main.DiscoR,
				Terraria.Main.DiscoG,
				Terraria.Main.DiscoB,
				30);
			spriteBatch.Draw(
			itemTexture,
			position,
			frame,
			lightDisco,
			0f,
			origin,
			scale,
			SpriteEffects.None,
			0);

		}
		public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
		{

			Color lightDisco = new Color(
				Terraria.Main.DiscoR,
				Terraria.Main.DiscoG,
				Terraria.Main.DiscoB,
				30);

			Vector2 vector = itemTexture.Size() / 2f;
			Vector2 value = new Vector2((float)(Item.width / 2) - vector.X, Item.height - itemTexture.Height());
			Vector2 vector2 = Item.position - Main.screenPosition + vector + value;
			spriteBatch.Draw(
				itemTexture.Value,
				vector2,
				new Rectangle(0, 0, itemTexture.Width(), itemTexture.Height()),
				lightDisco,
				rotation,
				vector,
				scale,
				SpriteEffects.None,
				0);
		}
		public override void AddRecipes()
		{
			Recipe recipe = CreateRecipe();
			recipe.AddIngredient(ItemID.DiamondStaff, 1);
			recipe.AddIngredient(ItemID.Shiverthorn, 1);
			recipe.AddIngredient(ItemID.Waterleaf, 1);
			recipe.AddIngredient(ItemID.Deathweed, 1);
			recipe.AddIngredient(ItemID.Daybloom, 1);
			recipe.AddIngredient(ItemID.Moonglow, 1);
			recipe.AddTile(TileID.Anvils);
			recipe.Register();
		}
	}
}
