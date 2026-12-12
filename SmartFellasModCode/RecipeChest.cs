using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData.HomeRenovations;

namespace SmartFellasMod
{
    internal sealed class RecipeChest
    {
        private readonly IMonitor Monitor;

        public Texture2D skullHUDTexture;
        public Texture2D skullbackgroundHUDTexture;

        public RecipeChest(IMonitor monitor)
        {
            this.Monitor = monitor;
        }

        /// <summary>
        /// When interacting with an object that has a SmartFellas_LearnRecipe property, attempt to learn the recipe
        /// </summary>
        /// <param name="location">Current player location</param>
        /// <param name="args">Unused, required for function call</param>
        /// <param name="player">Reference to the player who interacted</param>
        /// <param name="tile">Tile interacted with as a point</param>
        /// <returns>True if the item could have a recipe learned off of it, does not mean a recipe was learned, however.</returns>
        public bool LearnRecipe(GameLocation location, string[] args, Farmer  player, Point tile)
        {

            //  Return if somehow not interacting with something that triggered this or doesn't have the property
            if (!(location.Map.GetLayer("Buildings").Tiles[tile.X, tile.Y] is { } mapTile))
                return false;
            if (!(mapTile.Properties.TryGetValue("Recipe", out var recipeValue)))
                return false;

            string recipe = recipeValue.ToString();

            // If the player doesn't have the recipe, give it to them
            if (!player.craftingRecipes.ContainsKey(ModConstants.ContentPackId + "_" + recipe))
            {
                Game1.player.craftingRecipes.Add(ModConstants.ContentPackId + "_" + recipe, 0);

                Game1.playSound("newRecipe");
                Game1.drawObjectDialogue("You learned how to make the " + recipe.Replace('_', ' ') + "!");
            } else
            {
                Game1.drawObjectDialogue("You learned how to make the " + recipe.Replace('_', ' ') + "- wait you already knew that recipe.");
            }
            return true;
        }
    }
}
