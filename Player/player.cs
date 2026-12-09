using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using _3902sprint0.Environment;

namespace _3902sprint0
{
    // Core: dependencies, construction and the per-frame update loop.
    public partial class Player : IDamageable
    {
        internal KeyboardController Keyboard;
        internal Mousecontroller Mouse;
        internal Inventory inventory;
        internal InventoryHUD inventoryHUD;
        internal fireballManager fireballManager;
        internal ChestManager chestManager;
        internal EnemyManager enemyManager;
        internal Room currentRoom;
        internal PlayerSprite PlayerSprite1;
        public terrain Terrain;
        private BombManager bombManager;

        private readonly PlayerMovement movement;
        private readonly PlayerCombat combat;
        private readonly PlayerItems items;
        private readonly SwitchTerrain terrainHandler;


        public Player(
            Vector2 startingLocation,
            Inventory inventory,
            InventoryHUD inventoryHUD,
            fireballManager fireballManager,
            ChestManager chestManager,
            ControlBindings controls)
        {
            Location = startingLocation;

            PlayerSprite1 = new PlayerSprite();

            // Use the shared control bindings from Game1.
            Keyboard = new KeyboardController(controls);
            Mouse = new Mousecontroller(controls);

            this.inventory = inventory;
            this.inventoryHUD = inventoryHUD;
            this.fireballManager = fireballManager;
            this.chestManager = chestManager;

            movement = new PlayerMovement(this);
            combat = new PlayerCombat(this);
            items = new PlayerItems(this);
            terrainHandler = new SwitchTerrain(this);

            Health = playerMaxHealth;

            Terrain = new terrain();
            Terrain.currentState = terrain.terrainState.Stone;
        }
        public void ResetDamage() { damage = DefaultDamage; }

        public void SetEnemyManager(EnemyManager enemyManager)
        {
            this.enemyManager = enemyManager;
            Terrain.SetEnemyManager(enemyManager);
        }

        public void SetRoom(Room room) { currentRoom = room; }
        public void SetBombManager(BombManager bombManager) { this.bombManager = bombManager; }

        public void InitializeSprite(Texture2D texture)
        {
            PlayerSprite1.SetLocation(Location);
            PlayerSprite1.Initialize(texture);
        }

        public void Update(GameTime gameTime)
        {
            UpdateTimersAndHits(gameTime);
            ReadInput();

            if (Keyboard.Bomb())
                SpawnActiveBomb();

            if (UpdateWhileDead(gameTime))
                return;

            useItem(gameTime);
            if (Keyboard.forceItem())
                ForceChestItem();
            items.Update(gameTime);

            if (Keyboard.die())
            {
                KillInstantly();
                PlayerSprite1.UpdateSprite(gameTime);
                return;
            }

            UpdateActions(gameTime, Keyboard.direction);
        }

        private void UpdateTimersAndHits(GameTime gameTime)
        {
            UpdateInventoryItems(gameTime);
            combat.UpdateInvulnerability(gameTime);
            combat.UpdateInvisibility(gameTime);
            combat.FireballHitCheck();
        }

        private void UpdateInventoryItems(GameTime gameTime)
        {
            foreach (IItem item in inventory.Items)
                item.Update(gameTime);
        }

        private void ReadInput()
        {
            Keyboard.update();
            Mouse.update(Location);
            AimDirection = Mouse.AimDirection;
        }

        private bool UpdateWhileDead(GameTime gameTime)
        {
            if (!IsDying)
                return false;

            if (Keyboard.revive())
            {
                Revive();
                return false;
            }

            Velocity = Vector2.Zero;
            PlayerSprite1.UpdateSprite(gameTime);
            return true;
        }

        private void KillInstantly()
        {
            Velocity = Vector2.Zero;
            Health = 0;
            Die();
        }
    }
}
