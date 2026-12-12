using System;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework.Content;
using _3902sprint0.Environment;
using _3902sprint0.Environment.Rooms;
using _3902sprint0.NPCs;
using _3902sprint0.NeutralProjectiles;

namespace _3902sprint0
{
    /// <summary>
    /// One run of the game. Wires the player, rooms, enemies and items together and runs their
    /// update and draw. Level flow lives in LevelNavigator and the HUD in GameHud.
    /// </summary>
    public class GameWorld
    {
        private const float VictoryDelaySeconds = 1.5f;   // long enough to see the pickup pose
        private static readonly Vector2 PlayerSpawnPosition = new Vector2(300, 300);
        private static readonly Vector2 StartChestPosition = new Vector2(600, 300);
        private static readonly Vector2 EffectMessageOffset = new Vector2(0, 90);

        private readonly AchievementManager achievements;
        private readonly DebugOverlay debugOverlay;
        private readonly LevelNavigator level;
        private readonly GameHud hud;

        private readonly Inventory inventory;
        private readonly InventoryScreen inventoryScreen;
        private readonly RoomManager roomManager;
        private readonly FloorRenderer floorRenderer;
        private readonly ShutterController shutterController;
        private readonly ExplosionWallBreaker explosionWallBreaker;
        private readonly CheatCodes cheats;

        private readonly ChestManager chests;
        private readonly ItemConfirmationWindow confirmationWindow;
        private readonly RupeeManager rupees;
        private readonly BombManager bombManager;
        private readonly fireballManager fireballs;
        private readonly BoomerangManager boomerangs;
        private readonly NeutralProjectileManager neutralProjectiles;

        private readonly EnemyManager enemyManager;
        private readonly CombatResolver combatResolver;
        private readonly NpcManager npcManager;

        private float victoryTimer = -1f;   // negative until the relic is taken

        public Player Player { get; }
        public bool IsDeathAnimationFinished => Player.HasFinishedDying;
        public Color BackgroundColor => Player.Terrain.terrainColor;

        /// <summary>True a moment after the relic was taken, so the pickup pose gets to play.</summary>
        public bool IsVictoryComplete => victoryTimer == 0f;

        public GameWorld(
            GraphicsDevice graphicsDevice,
            ContentManager content,
            GameAssets assets,
            AchievementManager achievements,
            ControlBindings controls)
        {
            this.achievements = achievements;
            debugOverlay = new DebugOverlay(graphicsDevice);
            EffectMessage.Load(assets.GameFont);
            ChestMessage.Load(assets.GameFont);

            // Inventory and item systems
            inventory = new Inventory();
            var inventoryHUD = new InventoryHUD(inventory, assets.WhitePixel, assets.GameFont);
            fireballs = new fireballManager(assets.FireballTexture, assets.DetonateTexture);

            Texture2D boomerangTexture = content.Load<Texture2D>("items/boomerang");
            boomerangs = new BoomerangManager(boomerangTexture);

            var database = new ItemDatabase(
                assets.MagicSwordTexture, assets.FireScrollTexture, fireballs,
                assets.ShieldOfInvulnerabilityTexture, assets.RobeOfInvisibilityTexture,
                assets.PanaceaTexture, assets.MagicArmorTexture, assets.DeckOfCardsTexture,
                boomerangTexture, boomerangs);

            // Dungeon and rooms
            Rectangle roomBounds = ScreenScaler.GetRoomBounds();
            DungeonMap dungeon = DungeonMap.LoadFromDirectory(
                Path.Combine(AppContext.BaseDirectory, "Content", "rooms"));

            var roomTextures = new RoomTextures(
                assets.EnvironmentSpriteSheet,
                content.Load<Texture2D>("environment/doors"),
                content.Load<Texture2D>("items/smallKey"),
                content.Load<Texture2D>("items/relic"));

            roomManager = new RoomManager(dungeon, new RoomBuilder(roomTextures, roomBounds));
            roomManager.RoomCreated += OnRoomCreated;
            roomManager.RoomEntered += OnRoomEntered;
            roomManager.RelicCollected += OnRelicCollected;

            // Must come after the subscriptions above, and before roomManager.Begin raises the first RoomEntered.
            level = new LevelNavigator(dungeon, roomManager, assets.WhitePixel);

            Room startRoom = roomManager.Preload(LevelNavigator.StartRoomId);
            floorRenderer = new FloorRenderer(content.Load<Texture2D>("environment/floor_tiles"), roomBounds);

            // Chests and the player
            chests = new ChestManager(assets.ChestTexture, inventory, database, startRoom, roomBounds);
            chests.SetMouseController(new Mousecontroller(controls));

            Player = new Player(PlayerSpawnPosition, inventory, inventoryHUD, fireballs, chests, controls);
            Player.InitializeSprite(assets.KnightTexture);

            inventoryScreen = new InventoryScreen(
                inventory, controls,
                new InventoryScreenRenderer(inventory, Player, controls, assets, roomTextures.SmallKey));

            rupees = new RupeeManager(assets.RupeeTexture, roomBounds);
            rupees.SetPlayer(Player);
            chests.SetPlayer(Player);

            // Shared keep/discard popup. It must be set before any chest is created, including the one below.
            confirmationWindow = new ItemConfirmationWindow(assets.WhitePixel, assets.GameFont);
            chests.SetConfirmationWindow(confirmationWindow);
            chests.CreateChest(StartChestPosition);

            hud = new GameHud(graphicsDevice, assets, Player, inventory, inventoryHUD);
            cheats = new CheatCodes(Player, inventory);
            // Bombs
            bombManager = new BombManager(assets.BombTexture, assets.DetonateTexture);
            bombManager.SetPlayer(Player);
            Player.SetBombManager(bombManager);

            // Enemies
            enemyManager = new EnemyManager(
                Player, assets.EnemySlimeTexture, assets.EnemyZombieTexture, assets.EnemyMageTexture,
                assets.EnemyBatTexture, assets.EnemyToadTexture, assets.ShockwavePixel, fireballs);

            Player.SetEnemyManager(enemyManager);
            enemyManager.SetBombManager(bombManager);
            enemyManager.SetBoomerangManager(boomerangs);
            enemyManager.SetStoneTextures(assets.EnemyStoneBossTexture, assets.EnemyStatueTexture);
            enemyManager.SetMovementBounds(roomBounds);
            chests.SetMovementBounds(roomBounds);
            fireballs.SetAcidTexture(assets.AcidTexture);

            // Room behavior
            new RoomPopulator(roomManager, enemyManager);
            new RoomTerrainApplier(roomManager, Player);
            shutterController = new ShutterController(roomManager, HasLivingEnemies, () => Player.Bounds);
            explosionWallBreaker = new ExplosionWallBreaker(roomManager, bombManager);

            combatResolver = new CombatResolver(Player, enemyManager);
            npcManager = new NpcManager(Player, inventory, roomManager, assets.WhitePixel, assets.GameFont,
                assets.PanaceaTexture, assets.FireScrollTexture, fireballs, assets.OldManTexture);
            neutralProjectiles = new NeutralProjectileManager(Player, roomManager, assets.FireballTexture);

            // Place the player, hand the room to player/enemies/fireballs, spawn enemies.
            roomManager.Begin(Player, inventory);
        }

        public void Update(GameTime gameTime)
        {
            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (victoryTimer > 0f)
                victoryTimer = Math.Max(0f, victoryTimer - elapsed);

            level.Update(gameTime);
            EffectMessage.Update(gameTime);
            ChestMessage.Update(gameTime);

            roomManager.CurrentRoom.Update(gameTime);
            chests.Update(gameTime);
            Player.Update(gameTime);
            cheats.Update(gameTime);
            roomManager.Update();
            npcManager.Update(gameTime);
            neutralProjectiles.Update(gameTime);
            shutterController.Update();

            if (Player.HasCompass)
                Achievements.CompassFound();

            bombManager.Update(gameTime);
            explosionWallBreaker.Update();
            rupees.Update(gameTime);
            fireballs.Update(gameTime);
            boomerangs.Update(gameTime, BoomerangItem.GetPlayerCenter(Player));
            enemyManager.update(gameTime, Player.GetTerrainAcceleration());
            achievements.Update(gameTime);
            combatResolver.Update();
            hud.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch, GameTime gameTime)
        {
            DrawWorld(spriteBatch, gameTime);
            hud.Draw(spriteBatch, gameTime, level);
            DrawOverlays(spriteBatch);
        }

        private void DrawWorld(SpriteBatch spriteBatch, GameTime gameTime)
        {
            floorRenderer.Draw(spriteBatch, Player.Terrain.currentState);
            roomManager.CurrentRoom.Draw(spriteBatch);
            roomManager.DrawPickups(spriteBatch, gameTime);
            Player.Draw(spriteBatch);
            npcManager.Draw(spriteBatch);
            neutralProjectiles.Draw(spriteBatch);
            fireballs.Draw(spriteBatch);
            boomerangs.Draw(spriteBatch);
            chests.Draw(spriteBatch);
            enemyManager.draw(spriteBatch);
            bombManager.Draw(spriteBatch);
        }

        private void DrawOverlays(SpriteBatch spriteBatch)
        {
            debugOverlay.Draw(spriteBatch, Player, roomManager.CurrentRoom, enemyManager, fireballs, chests);
            achievements.Draw(spriteBatch);
            EffectMessage.Draw(spriteBatch, Player.getPosition() - EffectMessageOffset);
            ChestMessage.Draw(spriteBatch);
            rupees.Draw(spriteBatch);

            // Last, so enemies, the player and the HUD all appear beneath it.
            confirmationWindow.Draw(spriteBatch);
        }

        // Inventory screen. Game1 calls these instead of Update/Draw while the screen manager
        // is in the Inventory state, so gameplay stays frozen.
        public void OpenInventory() => inventoryScreen.Open();

        public void UpdateInventory(GameTime gameTime) => inventoryScreen.Update(gameTime);

        public void DrawInventory(SpriteBatch spriteBatch, GameTime gameTime)
        {
            inventoryScreen.Draw(spriteBatch, gameTime, level.ActiveMap, level.CurrentLevel);
        }

        private void OnRoomCreated(RoomInstance instance)
        {
            level.WatchStairs(instance);
        }

        private void OnRoomEntered(RoomInstance instance)
        {
            Player.SetRoom(instance.Room);
            chests.SetRoom(instance.Room, instance.Data.Id);
            rupees.SetRoom(instance.Room, instance.Data.Id);
            level.OnRoomEntered(instance.Data.Id, Player.HasCompass);

            fireballs.SetRoom(instance.Room);
            boomerangs.SetRoom(instance.Room);   // also removes any boomerang in flight

            inventory.ResetItemToggle();
            Player.ResetDamage();
            fireballs.Clear();
            bombManager.Clear();
        }

        private void OnRelicCollected()
        {
            victoryTimer = VictoryDelaySeconds;
            Player.CelebratePickup();
        }

        private bool HasLivingEnemies()
        {
            return enemyManager.Enemies.Any(e => !e.IsDying && !e.IsDead);
        }
    }
}