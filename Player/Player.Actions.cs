using Microsoft.Xna.Framework;
using _3902sprint0.Environment;

namespace _3902sprint0
{
    // Actions: forwards calls to the combat, item, movement and terrain helpers.
    public partial class Player
    {
        // Combat
        public void heal(int amount) { combat.Heal(amount); }
        public void ActivateShield() { combat.ActivateShield(); }
        public void RemoveShield() { combat.RemoveShield(); }
        public void TakeDamage(int amount) { combat.TakeDamage(amount, null); }
        public void TakeDamage(int amount, Vector2 sourcePosition) { combat.TakeDamage(amount, sourcePosition); }
        public void becomeInvulnerable() { combat.BecomeInvulnerable(); }
        public void becomeInvisible() { combat.BecomeInvisible(); }
        internal void UpdateInvisibility(GameTime gameTime) { combat.UpdateInvisibility(gameTime); }
        internal void fireballHitCheck() { combat.FireballHitCheck(); }
        internal void Attack() { combat.Attack(); }
        internal void Die() { combat.Die(); }
        internal void Revive() { combat.Revive(); }

        // Items
        internal void RegenerateMana(GameTime gameTime) { items.RegenerateMana(gameTime); }
        internal void useItem(GameTime gameTime) { items.UseItem(gameTime); }
        public void ForceChestItem() { items.ForceChestItem(); }
        internal void SpawnActiveBomb() { bombManager?.SpawnActiveBomb(); }

        // Movement and terrain
        public float GetTerrainAcceleration() { return movement.GetTerrainAcceleration(); }
        public float getTerrainspeed() { return Speed; }
        internal void Move(GameTime gameTime, Vector2 movementDirection) { movement.Move(gameTime, movementDirection); }
        internal void MoveAxis(Vector2 delta) { movement.MoveAxis(delta); }
        internal void newTerrain(GameTime gameTime) { terrainHandler.UpdateTerrain(gameTime); }

        // Input
        public bool IsQuit() { return Keyboard.isQuit(); }
    }
}
