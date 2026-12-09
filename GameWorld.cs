using System;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using _3902sprint0.Environment;
using _3902sprint0.Environment.Rooms;
using _3902sprint0.Environment.Tiles;
using _3902sprint0.NPCs;
using _3902sprint0.NeutralProjectiles;

namespace _3902sprint0
{
    /// <summary>
    /// One run of the game: the player, rooms, enemies, items and HUD,
    /// and the rules for updating and drawing them.
    /// </summary>
    public class GameWorld
    {
        private const string StartRoomId = "d1_c6";
        private const int MinimapMargin = 20;
        private static readonly Vector2 RupeeSpawnPosition = new Vector2(500, 300);
        private static readonly Vector2 PlayerSpawnPosition = new Vector2(300, 300);
        private static readonly Vector2 StartChestPosition = new Vector2(600, 300);
        private static readonly Vector2 EffectMessageOffset = new Vector2(0, 90);

        private readonly DebugOverlay debugOverlay;
        private readonly LevelProgression levelProgression;

        private readonly RupeeManager rupees;

        private readonly Inventory inventory;
        private readonly InventoryHUD inventoryHUD;
        private readonly InventoryScreen inventoryScreen;
        private readonly HealthHUD healthHUD;
        private readonly LevelHUD levelHUD;
        private readonly CurrentSwordHUD currentSwordHUD;

        private readonly Rupee rupee;
        private readonly RupeeHUD rupeeHUD;

        private readonly fireballManager fireballs;
        private readonly BoomerangManager boomerangs;
        private readonly ChestManager chests;
        private readonly ItemConfirmationWindow confirmationWindow;
        private readonly EnemyManager enemyManager;
        private readonly RoomManager roomManager;
        private readonly FloorRenderer floorRenderer;

        private readonly ShutterController shutterController;
        private readonly ExplosionWallBreaker explosionWallBreaker;
        private readonly CombatResolver combatResolver;
        private readonly NpcManager npcManager;
        private readonly NeutralProjectileManager neutralProjectiles;

        private readonly BombManager bombManager;
        private readonly BombHUD bombHUD;

        private readonly CompassPointer level1CompassPointer;
        private readonly CompassPointer level2CompassPointer;
        private readonly Compass compass;
        private readonly CompassHUD compassHUD;
        private RoomSide? compassDirection;
        private readonly AchievementManager achievements;
        private bool level2StairsUsed;

        // Minimap
        private readonly RoomVisitTracker visitTracker;
        private readonly MapHUD level1MapHUD;
        private readonly MapHUD level2MapHUD;

        private bool relicCollected;

        public Player Player { get; }

        public bool IsDeathAnimationFinished => Player.HasFinishedDying;



        public Color BackgroundColor => Player.Terrain.terrainColor;

        private bool IsInChestRoom =>
            roomManager.Current.Data.Id == StartRoomId;

        public GameWorld(
        GraphicsDevice graphicsDevice,
        ContentManager content,
        GameAssets assets,
        AchievementManager achievements,
        ControlBindings controls)
        {
            this.achievements = achievements;

            debugOverlay = new DebugOverlay(graphicsDevice);
            levelProgression = new LevelProgression();

      

            // Compass
            compass = new Compass(assets.CompassTexture);
            compassHUD = new CompassHUD(assets.GameFont, assets.CompassTexture);

            EffectMessage.Load(assets.GameFont);
            ChestMessage.Load(assets.GameFont);

            currentSwordHUD = new CurrentSwordHUD(graphicsDevice, assets.GameFont);
            levelHUD = new LevelHUD(assets.GameFont);

            // Inventory and item systems
            inventory = new Inventory();
            inventoryHUD = new InventoryHUD(inventory, assets.WhitePixel, assets.GameFont);
            healthHUD = new HealthHUD(assets.HeartTexture);

            fireballs = new fireballManager(
                assets.FireballTexture,
                assets.DetonateTexture);

            Texture2D boomerangTexture = content.Load<Texture2D>("items/boomerang");
            boomerangs = new BoomerangManager(boomerangTexture);

            var database = new ItemDatabase(
                assets.MagicSwordTexture,
                assets.FireScrollTexture,
                fireballs,
                assets.ShieldOfInvulnerabilityTexture,
                assets.RobeOfInvisibilityTexture,
                assets.PanaceaTexture,
                assets.MagicArmorTexture,
                assets.DeckOfCardsTexture,
                boomerangTexture,
                boomerangs);

            Rectangle roomBounds = ScreenScaler.GetRoomBounds();

            // Dungeon and rooms
            DungeonMap dungeon = DungeonMap.LoadFromDirectory(
                Path.Combine(AppContext.BaseDirectory, "Content", "rooms"));

            // Each floor has its own compass destination. Level 1 points to its
            // diamond-key room; Level 2 points to the Stone Boss room.
            level1CompassPointer = new CompassPointer(dungeon, StartRoomId);
            level2CompassPointer = new CompassPointer(dungeon, "d2_a1", "d2_d2");
            compassDirection = level1CompassPointer.DirectionFrom(StartRoomId);

            var roomTextures = new RoomTextures(
                assets.EnvironmentSpriteSheet,
                content.Load<Texture2D>("environment/doors"),
                content.Load<Texture2D>("items/smallKey"),
                content.Load<Texture2D>("items/relic"));

            roomManager = new RoomManager(
                dungeon,
                new RoomBuilder(roomTextures, roomBounds));

            roomManager.RoomCreated += OnRoomCreated;
            roomManager.RoomEntered += OnRoomEntered;
            roomManager.RelicCollected += OnRelicCollected;

            // Minimap. Must subscribe before roomManager.Begin, which raises the first RoomEntered.
            visitTracker = new RoomVisitTracker(roomManager);
            Point mapTopRight = new Point(ScreenScaler.VirtualWidth - MinimapMargin, MinimapMargin);
            level1MapHUD = new MapHUD(
                dungeon,
                new DungeonLayout(dungeon, StartRoomId),
                visitTracker,
                assets.WhitePixel,
                mapTopRight,
                dungeon.FindDiamondKeyRoom());

            // The stair transition is not represented as a normal room door link,
            // so Level 2 needs its own layout rooted at its entrance.
            level2MapHUD = new MapHUD(
                dungeon,
                new DungeonLayout(dungeon, "d2_a1"),
                visitTracker,
                assets.WhitePixel,
                mapTopRight,
                "d2_d2");

            Room startRoom = roomManager.Preload(StartRoomId);

            floorRenderer = new FloorRenderer(
                content.Load<Texture2D>("environment/floor_tiles"),
                roomBounds);

            // Chests
            chests = new ChestManager(
                assets.ChestTexture,
                inventory,
                database,
                startRoom,
                roomBounds);

            chests.SetMouseController(
                new Mousecontroller(controls));

            // Player
            Player = new Player(
                PlayerSpawnPosition,
                inventory,
                inventoryHUD,
                fireballs,
                chests,
                controls);

            Player.InitializeSprite(assets.KnightTexture);

            // Inventory screen, opened with the inventory key.
            inventoryScreen = new InventoryScreen(
                inventory,
                controls,
                new InventoryScreenRenderer(inventory, Player, controls, assets, roomTextures.SmallKey));

            rupees = new RupeeManager(assets.RupeeTexture, roomBounds);
            rupees.SetPlayer(Player);
            chests.SetPlayer(Player);

            // Keep/discard popup shared by all chests. It must be set before any
            // chest is created, including the one created just below.
            confirmationWindow = new ItemConfirmationWindow(assets.WhitePixel, assets.GameFont);
            chests.SetConfirmationWindow(confirmationWindow);

            chests.CreateChest(StartChestPosition);
            rupeeHUD = new RupeeHUD(assets.GameFont, assets.RupeeTexture);
            // Bombs
            bombHUD = new BombHUD(
                assets.GameFont,
                assets.BombTexture,
                Player.BombCount);

            bombManager = new BombManager(
                assets.BombTexture,
                assets.DetonateTexture,
                inventory,
                database,
                startRoom,
                roomBounds);

            bombManager.SetPlayer(Player);
            Player.SetBombManager(bombManager);

            // Enemies
            enemyManager = new EnemyManager(
                Player,
                assets.EnemySlimeTexture,
                assets.EnemyZombieTexture,
                assets.EnemyMageTexture,
                assets.EnemyBatTexture,
                assets.EnemyToadTexture,
                assets.ShockwavePixel,
                fireballs);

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

            shutterController = new ShutterController(
                roomManager,
                HasLivingEnemies,
                () => Player.Bounds);

            explosionWallBreaker = new ExplosionWallBreaker(
                roomManager,
                bombManager);

            combatResolver = new CombatResolver(Player, enemyManager);

            npcManager = new NpcManager(Player, inventory, roomManager, assets.WhitePixel, assets.GameFont,
                assets.PanaceaTexture, assets.FireScrollTexture, fireballs, assets.OldManTexture);
            neutralProjectiles = new NeutralProjectileManager(Player, roomManager, assets.FireballTexture);

            // Step 2: place the player, hand the room to player/enemies/fireballs, spawn enemies.
            roomManager.Begin(Player, inventory);
        }

        public void Update(GameTime gameTime)
        {
            if (victoryTimer > 0f) victoryTimer = Math.Max(0f, victoryTimer - (float)gameTime.ElapsedGameTime.TotalSeconds);
            levelProgression.Update(gameTime);

            EffectMessage.Update(gameTime);
            ChestMessage.Update(gameTime);

            roomManager.CurrentRoom.Update(gameTime);

            // Chest behavior
            chests.Update(gameTime);

            Player.Update(gameTime);
            inventoryHUD.Update(gameTime);

            roomManager.Update();
            npcManager.Update(gameTime);
            neutralProjectiles.Update(gameTime);
            shutterController.Update();
            if (Player.HasCompass)
                Achievements.CompassFound();
            // Bomb behavior
            bombManager.Update(gameTime);
            explosionWallBreaker.Update();
            bombHUD.UpdateCount(Player.BombCount);

            rupees.Update(gameTime);

            // Compass only updates in the starting chest room.
            if (IsInChestRoom && Player.HasCompass)
                compass.Update(Player);

            fireballs.Update(gameTime);
            boomerangs.Update(gameTime, BoomerangItem.GetPlayerCenter(Player));

            enemyManager.update(
                gameTime,
                Player.GetTerrainAcceleration());
            achievements.Update(gameTime);
            combatResolver.Update();
        }

        public void Draw(SpriteBatch spriteBatch, GameTime gameTime)
        {
            floorRenderer.Draw(
                spriteBatch,
                Player.Terrain.currentState);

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

            // HUD
            inventoryHUD.Draw(spriteBatch);

            healthHUD.Draw(spriteBatch, Player);
            bombHUD.Draw(spriteBatch);

            levelHUD.Draw(
                spriteBatch,
                levelProgression.CurrentLevel);

            currentSwordHUD.Draw(spriteBatch, inventory);

            rupeeHUD.Draw(
                spriteBatch,
                Player.RupeeCount);

            if (Player.HasCompass)
                compassHUD.Draw(spriteBatch, compassDirection);

            ActiveMap.Draw(spriteBatch, gameTime, Player.HasMap, Player.HasCompass);

            debugOverlay.Draw(
                spriteBatch,
                Player,
                roomManager.CurrentRoom,
                enemyManager,
                fireballs,
                chests);
            achievements.Draw(spriteBatch);
            EffectMessage.Draw(
                spriteBatch,
                Player.getPosition() - EffectMessageOffset);

            ChestMessage.Draw(spriteBatch);
            rupees.Draw(spriteBatch);

            // Drawn last so enemies, the player and the HUD all appear beneath it.
            confirmationWindow.Draw(spriteBatch);
        }

        // Inventory screen. Game1 calls these instead of Update while the
        // screen manager is in the Inventory state, so gameplay stays frozen.
        public void OpenInventory()
        {
            inventoryScreen.Open();
        }

        public void UpdateInventory(GameTime gameTime)
        {
            inventoryScreen.Update(gameTime);
        }

        public void DrawInventory(SpriteBatch spriteBatch, GameTime gameTime)
        {
            inventoryScreen.Draw(spriteBatch, gameTime, ActiveMap, levelProgression.CurrentLevel);
        }

        private MapHUD ActiveMap => levelProgression.CurrentLevel >= 2
            ? level2MapHUD
            : level1MapHUD;

        private void OnRoomCreated(RoomInstance instance)
        {
            foreach (var tile in instance.Room.Tiles)
            {
                if (tile is StairsTile stairs)
                    stairs.Traversed += OnStairsTraversed;
            }
        }

        // The Level 2 staircase is a one-way transition for now. The guard prevents
        // repeated collision notifications from repeatedly entering the new room.
        private void OnStairsTraversed(StairsTile stairs)
        {
            if (level2StairsUsed)
                return;

            level2StairsUsed = true;
            levelProgression.OnStairsTraversed(stairs);
            roomManager.EnterRoom("d2_a1");
        }

        private void OnRoomEntered(RoomInstance instance)
        {
            Player.SetRoom(instance.Room);
            achievements.Unlock("test_unlock");
            // Update chest room
            chests.SetRoom(
                instance.Room,
                instance.Data.Id);
            rupees.SetRoom(instance.Room, instance.Data.Id);

            // Update compass direction
            if (Player.HasCompass)
            {
                CompassPointer activeCompass = levelProgression.CurrentLevel >= 2
                    ? level2CompassPointer
                    : level1CompassPointer;
                compassDirection = activeCompass.DirectionFrom(instance.Data.Id);
            }

            // Update fireballs and clear old room objects
            fireballs.SetRoom(instance.Room);
            boomerangs.SetRoom(instance.Room);   // also removes any boomerang in flight

            inventory.ResetItemToggle();
            Player.ResetDamage();

            fireballs.Clear();
            bombManager.Clear();
        }

        private const float VictoryDelaySeconds = 1.5f;   // long enough to see the pickup pose
        private float victoryTimer = -1f;                  // negative until the relic is taken

        /// <summary>True a moment after the relic was taken, so the pickup pose gets to play.</summary>
        public bool IsVictoryComplete => victoryTimer == 0f;

        private void OnRelicCollected()
        {
            victoryTimer = VictoryDelaySeconds;
            Player.CelebratePickup();
        }

        private bool HasLivingEnemies()
        {
            return enemyManager.Enemies.Any(
                e => !e.IsDying && !e.IsDead);
        }
    }
}