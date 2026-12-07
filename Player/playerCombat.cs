using System;
using Microsoft.Xna.Framework;
using _3902sprint0.Environment;

namespace _3902sprint0
{
    public class PlayerCombat
    {
        private const double HurtInvulnerableSeconds = 1.2;
        private const double PowerUpInvulnerableSeconds = 3.0;
        private const double InvisibleSeconds = 3.0;
        private const float KnockbackSpeed = 260f;

        private readonly Player p;

        public PlayerCombat(Player player)
        {
            p = player;
        }


        public void Heal(int amount)
        {
            if (IsDying())
                return;

            p.Health = Math.Min(p.Health + amount, p.playerMaxHealth);
        }

        public void ActivateShield()
        {
            p.ShieldHealth = p.MaxShieldHealth;
        }

        public void RemoveShield()
        {
            p.ShieldHealth = 0;
        }

        public void TakeDamage(int amount, Vector2? sourcePosition)
        {
            if (IsDying() || p.invulnerable || amount <= 0)
                return;

            amount = AbsorbWithShield(amount);
            if (amount <= 0)
                return;

            p.Health -= amount;

            if (p.Health <= 0)
            {
                p.Health = 0;
                Die();
                return;
            }

            StartHurt(sourcePosition);
        }

        private int AbsorbWithShield(int amount)
        {
            if (p.ShieldHealth <= 0)
                return amount;

            int absorbed = Math.Min(p.ShieldHealth, amount);
            p.ShieldHealth -= absorbed;
            return amount - absorbed;
        }

        private void StartHurt(Vector2? sourcePosition)
        {
            SoundManager.PlayPlayerHurt();
            p.PlayerSprite1.SetAnimation(PlayerSprite.AnimationState.Hurt);
            p.invulnerable = true;
            p.invulnerableTimer = HurtInvulnerableSeconds;

            if (!sourcePosition.HasValue)
                return;

            Vector2 away = p.getPosition() - sourcePosition.Value;
            if (away != Vector2.Zero)
                p.Velocity = Vector2.Normalize(away) * KnockbackSpeed;
        }


        public void BecomeInvulnerable()
        {
            p.invulnerable = true;
            p.invulnerableTimer = PowerUpInvulnerableSeconds;
        }

        public void BecomeInvisible()
        {
            p.invisible = true;
            p.invisibleTimer = InvisibleSeconds;
        }

        public void UpdateInvulnerability(GameTime gameTime)
        {
            if (!p.invulnerable)
                return;

            p.invulnerableTimer -= gameTime.ElapsedGameTime.TotalSeconds;
            if (p.invulnerableTimer <= 0)
                p.invulnerable = false;
        }

        public void UpdateInvisibility(GameTime gameTime)
        {
            if (!p.invisible)
                return;

            p.invisibleTimer -= gameTime.ElapsedGameTime.TotalSeconds;
            if (p.invisibleTimer <= 0)
                p.invisible = false;
        }


        public void FireballHitCheck()
        {
            if (p.currentRoom == null)
                return;

            CheckFireball2Hits();
            CheckFireballHits();
        }

        private void CheckFireball2Hits()
        {
            if (p.fireballManager.Fireballs2 == null)
                return;

            foreach (Fireball2 fireball in p.fireballManager.Fireballs2)
            {
                if (!IsHostileHit(fireball.IsActive, fireball.IsHostile, fireball.Bounds))
                    continue;

                TakeDamage(fireball.Damage, null);
                fireball.Hit();
            }
        }

        private void CheckFireballHits()
        {
            if (p.fireballManager.Fireballs == null)
                return;

            foreach (Fireball fireball in p.fireballManager.Fireballs)
            {
                if (!IsHostileHit(fireball.IsActive, fireball.IsHostile, fireball.Bounds))
                    continue;

                TakeDamage(fireball.Damage, null);
                fireball.Hit();
            }
        }

        private bool IsHostileHit(bool isActive, bool isHostile, Rectangle projectileBounds)
        {
            return isActive && isHostile && p.Bounds.Intersects(projectileBounds);
        }


        public void Attack()
        {
            p.PlayerSprite1.SetAnimation(PlayerSprite.AnimationState.Attack);
            SoundManager.PlaySwordSwing();
        }

        public void Die()
        {
            SoundManager.PlayPlayerDeath();
            p.PlayerSprite1.SetAnimation(PlayerSprite.AnimationState.Death);
            p.Velocity = Vector2.Zero;
        }

        public void Revive()
        {
            p.PlayerSprite1.SetAnimation(PlayerSprite.AnimationState.Walk);
            p.Health = p.playerMaxHealth;
            RemoveShield();
        }

        private bool IsDying()
        {
            return p.PlayerSprite1.IsAnimation(PlayerSprite.AnimationState.Death);
        }
    }
}