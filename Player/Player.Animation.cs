using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using _3902sprint0.Environment;

namespace _3902sprint0
{
    // Animation: facing, poses and drawing.
    public partial class Player
    {
        private const float FlickerRate = 12f;
        private const float FlickerOpacity = 0.35f;

        private void UpdateActions(GameTime gameTime, Vector2 direction)
        {
            if (IsCelebrating)
            {
                Velocity = Vector2.Zero;
            }
            else
            {
                UpdateFacingAndAttack(direction);

                Move(gameTime, IsHurt ? Vector2.Zero : direction);
                Location = PlayerGeometry.ClampToWorld(Location, Width, Height);

                if (!IsAttacking)
                    newTerrain(gameTime);
            }

            PlayerSprite1.SetFacing(Facing);
            PlayerSprite1.SetLocation(Location);
            PlayerSprite1.UpdateSprite(gameTime);
            ReturnToLocomotion(direction);
        }

        private void UpdateFacingAndAttack(Vector2 direction)
        {
            if (IsBusy || IsHurt)
                return;

            if (Mouse.IsLeftClickPressed())
            {
                Facing = FacingExtensions.FromDirection(AimDirection, Facing);
                Attack();
            }
            else
            {
                Facing = FacingExtensions.FromDirection(direction, Facing);
            }
        }

        private void ReturnToLocomotion(Vector2 direction)
        {
            bool inTimedPose = IsBusy || IsHurt || IsCelebrating;
            if (inTimedPose && !PlayerSprite1.IsAnimationFinished())
                return;

            PlayerSprite1.SetAnimation(direction != Vector2.Zero
                ? PlayerSprite.AnimationState.Walk
                : PlayerSprite.AnimationState.Idle);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            bool flickerOff = invulnerable && ((int)(invulnerableTimer * FlickerRate) % 2 == 0);
            PlayerSprite1.Tint = flickerOff ? Color.White * FlickerOpacity : Color.White;
            PlayerSprite1.Draw(spriteBatch);
        }

        public void CelebratePickup()
        {
            if (IsDead)
                return;

            Velocity = Vector2.Zero;
            PlayerSprite1.SetAnimation(PlayerSprite.AnimationState.Pickup);
        }

        internal void PlayUseItemPose()
        {
            if (IsBusy || IsHurt || IsCelebrating || IsDead)
                return;

            Facing = FacingExtensions.FromDirection(AimDirection, Facing);
            PlayerSprite1.SetAnimation(PlayerSprite.AnimationState.UseItem);
        }
    }
}
