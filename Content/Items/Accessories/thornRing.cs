using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace furrUtilities.Content.Items.Accessories
{
    public class thornRing : ModItem
    {

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.rare = ItemRarityID.Blue;
            Item.height = 40;
            Item.accessory = true;
            Item.value = Item.sellPrice(gold: 1, silver: 30);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Generic) += 60 / 100f;
            if (player.statLife > (player.statLifeMax2*0.3))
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

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
        {
           return incomingItem.type == ModContent.ItemType<bloodRing>(); 
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.IronShortsword);
            recipe.AddRecipeGroup(RecipeGroupID.Wood,8);
            recipe.AddCondition(Condition.InGraveyard);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();

            recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.LeadShortsword);
            recipe.AddRecipeGroup(RecipeGroupID.Wood,8);
            recipe.AddCondition(Condition.InGraveyard);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}