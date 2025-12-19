using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace furrUtilities.Content.Items.Weapons.Ranged.Rework
{
    // This is a basic item template.
    // Please see tModLoader's ExampleMod for every other example:
    // https://github.com/tModLoader/tModLoader/tree/stable/ExampleMod
    public class TheUndertaker : GlobalItem
    {
        // The Display Name and Tooltip of this item can be edited in the 'Localization/en-US_Mods.furrUtilities.hjson' file.
        public override void SetDefaults(Item item)
        {
            if (item.type == ItemID.TheUndertaker)
            {
                item.UseSound = null;
                item.damage = 16;
                item.useTime = 7;
                item.useAnimation = 40;
                item.reuseDelay = 80;
            }
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (item.type == ItemID.TheUndertaker)
            {
                SoundEngine.PlaySound(SoundID.Item11);
                return true;
            }
            else
            {
                return true;
            }
        }
    }
}
