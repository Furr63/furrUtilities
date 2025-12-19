using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;

namespace furrUtilities.Content.Items.Accessories
{
    public class spelunkersLantern : ModItem
    {
        public override void SetStaticDefaults(){
            Main.RegisterItemAnimation(Item.type,new DrawAnimationVertical(30,2));
        }

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.rare = ItemRarityID.Blue;
            Item.defense = 1;
            Item.accessory = true;
            Item.value = Item.sellPrice(gold: 1, silver: 30);
        }


        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddBuff(BuffID.Spelunker,60);
            
            Lighting.AddLight(player.Center,
            1f,
            1f,
            0f);
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SpelunkerPotion, 30);
            recipe.AddRecipeGroup(RecipeGroupID.Wood,6);
            recipe.AddIngredient(ItemID.Chain, 3);
            recipe.Register();
        }
    }
}