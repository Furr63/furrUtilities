using System;
using furrUtilities.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace furrUtilities.Content.Items.Weapons.Melee
{
    // This is a basic item template.
    // Please see tModLoader's ExampleMod for every other example:
    // https://github.com/tModLoader/tModLoader/tree/stable/ExampleMod
    public class RGBlade : ModItem
    {
        // The Display Name and Tooltip of this item can be edited in the 'Localization/en-US_Mods.furrUtilities.hjson' file.
        public override void SetDefaults()
        {
            Item.damage = 26;
            Item.DamageType = DamageClass.Melee;
            Item.shoot = ModContent.ProjectileType<RGBladeSlash>();
            Item.shootSpeed = 6;
            Item.knockBack = 6;

            Item.width = 40;
            Item.height = 40;

            Item.useTime = 40;
            Item.useAnimation = 40;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noUseGraphic = true;

            Item.value = Item.buyPrice(silver: 15);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<Content.Items.Weapons.Melee.sparkSword>(1);
            recipe.AddIngredient(ItemID.IceTorch, 50);
            recipe.AddIngredient(ItemID.GoldBar, 11);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();

            recipe = CreateRecipe();
            recipe.AddIngredient<Content.Items.Weapons.Melee.sparkSword>(1);
            recipe.AddIngredient(ItemID.IceTorch, 50);
            recipe.AddIngredient(ItemID.PlatinumBar, 11);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}
