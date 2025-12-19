using furrUtilities.Content.Projectiles;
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
    public class fruitPanettone : ModItem
    {
        // The Display Name and Tooltip of this item can be edited in the 'Localization/en-US_Mods.furrUtilities.hjson' file.
        public override void SetDefaults()
        {
            Item.damage = 15;
            Item.DamageType = DamageClass.Ranged;
            Item.shoot = ModContent.ProjectileType<panettoneProjectile>();
            Item.shootSpeed = 15;
            Item.knockBack = 2;
            Item.noMelee = true;
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;

            Item.width = 45;
            Item.height = 18;

            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noUseGraphic = true;

            Item.value = Item.buyPrice(silver: 1);
            Item.rare = ItemRarityID.Blue;
            Item.autoReuse = true;
        }
    }
}
