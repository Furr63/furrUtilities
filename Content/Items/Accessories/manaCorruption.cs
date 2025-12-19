using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace furrUtilities.Content.Items.Accessories
{
    public class manaCorruption : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.rare = ItemRarityID.Blue;
            Item.accessory = true;
            Item.value = Item.sellPrice(gold: 1, silver: 30);
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statLifeMax2 += -100;
            player.statManaMax2 += 150;
            player.manaCost -= 0.2f;
        }
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.ManaCrystal, 6);
            recipe.AddIngredient(ItemID.Chain, 3);
            recipe.AddIngredient(ItemID.LifeCrystal, 5);
            recipe.AddTile(TileID.DemonAltar);
            recipe.Register();
        }
    }
}