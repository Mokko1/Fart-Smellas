using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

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
    }
}
