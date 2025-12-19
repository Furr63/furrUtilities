using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace furrUtilities.Content.Items.Accessories
{
    public class bloodRing : ModItem
    {

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.defense = -999;
            Item.rare = ItemRarityID.Orange;
            Item.accessory = true;
            Item.value = Item.sellPrice(gold: 1, silver: 30);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) += 1;
            if (player.statLife > 1)
            {
                /* player.Hurt(
                    PlayerDeathReason.ByCustomReason(
                        "fool"
                        )
                    ,1,0,false,false,0,false,0,0,0
                    ); */
                player.statLife -= 1;
            }
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<thornRing>(1);
            recipe.AddCondition(Condition.InGraveyard);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}