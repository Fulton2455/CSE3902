namespace _3902sprint0
{
    /// <summary>The always-on heads-up display: owns every HUD widget and draws them in order.</summary>
    public sealed class GameHud
    {
        private readonly Player player;
        private readonly Inventory inventory;
        private readonly InventoryHUD inventoryHUD;
        private readonly HealthHUD healthHUD;
        private readonly BombHUD bombHUD;
        private readonly LevelHUD levelHUD;
        private readonly CurrentSwordHUD swordHUD;
        private readonly RupeeHUD rupeeHUD;
        private readonly CompassHUD compassHUD;

        public GameHud(GraphicsDevice graphicsDevice, GameAssets assets, Player player,
            Inventory inventory, InventoryHUD inventoryHUD)
        {
            this.player = player;
            this.inventory = inventory;
            this.inventoryHUD = inventoryHUD;

            healthHUD = new HealthHUD(assets.HeartTexture);
            bombHUD = new BombHUD(assets.GameFont, assets.BombTexture, player.BombCount);
            levelHUD = new LevelHUD(assets.GameFont);
            swordHUD = new CurrentSwordHUD(graphicsDevice, assets.GameFont);
            rupeeHUD = new RupeeHUD(assets.GameFont, assets.RupeeTexture);
            compassHUD = new CompassHUD(assets.GameFont, assets.CompassTexture);
        }

        public void Update(GameTime gameTime)
        {
            inventoryHUD.Update(gameTime);
            bombHUD.UpdateCount(player.BombCount);
        }

        public void Draw(SpriteBatch spriteBatch, GameTime gameTime, LevelNavigator level)
        {
            inventoryHUD.Draw(spriteBatch);
            healthHUD.Draw(spriteBatch, player);
            bombHUD.Draw(spriteBatch);
            levelHUD.Draw(spriteBatch, level.CurrentLevel);
            swordHUD.Draw(spriteBatch, inventory);
            rupeeHUD.Draw(spriteBatch, player.RupeeCount);

            if (player.HasCompass)
                compassHUD.Draw(spriteBatch, level.CompassDirection);

            level.ActiveMap.Draw(spriteBatch, gameTime, player.HasMap, player.HasCompass);
        }
    }
}