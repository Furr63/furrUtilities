using furrUtilities.Content.Projectiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace furrUtilities.Content.Items.Weapons.Mage
{
    // This is a basic item template.
    // Please see tModLoader's ExampleMod for every other example:
    // https://github.com/tModLoader/tModLoader/tree/stable/ExampleMod
    public class frigidBook : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 280;
            Item.DamageType = DamageClass.Magic;
            Item.shoot = ModContent.ProjectileType<frigidIce>();
            Item.shootSpeed = 20;
            Item.knockBack = 30;
            Item.mana = 70;

            Item.width = 20;
            Item.height = 20;
            Item.scale = 1;

            Item.UseSound = SoundID.Item9;
            Item.useTime = 100;
            Item.useAnimation = 100;
            Item.staff[Type] = true;
            Item.noMelee = true;
            Item.useStyle = ItemUseStyleID.Shoot;

            Item.value = Item.buyPrice(silver: 1);
            Item.rare = ItemRarityID.Blue;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < 10; i++)
            {
                if (Main.rand.NextFloat() < 0.7f)
                {
                    Dust dust;
                    float SpeedY = velocity.Y * (1 + (Main.rand.Next(-50, 50) * 0.01f));
                    float SpeedX = velocity.X * (1 + (Main.rand.Next(-50, 50) * 0.01f));
                    // You need to set position depending on what you are doing. You may need to subtract width/2 and height/2 as well to center the spawn rectangle.
                    dust = Main.dust[Terraria.Dust.NewDust(position, 0, 0, DustID.Ice, SpeedX, SpeedY, 0, new Color(255, 255, 255), 1.3f)];
                    dust.noGravity = true;
                    dust.fadeIn = Main.rand.Next(70, 100) * 0.01f;
                }
            }
            return true;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.FrostCore, 1);
            recipe.AddIngredient(ItemID.Boulder, 1);
            recipe.AddIngredient(ItemID.Book, 1);
            recipe.AddTile(TileID.Bookcases);
            recipe.Register();
        }
    }
}
