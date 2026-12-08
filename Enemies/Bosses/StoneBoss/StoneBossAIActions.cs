using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    public partial class StoneBossAI
    {
        private void BeginCast(Enemy enemy, float duration, BossAnimation animation)
        {
            state = BossState.Cast;
            stateTimer = duration;
            ResetStepping();

            enemy.StopMovement();
            enemy.FaceTowards(context.PlayerCenter);
            enemy.PlayTimedAnimation(animation, duration);
        }

        private void UpdateCast(Enemy enemy)
        {
            enemy.StopMovement();

            if (stateTimer > 0f)
                return;

            if (pendingAwaken)
            {
                pendingAwaken = false;

                if (enemyManager != null && enemyManager.AwakenStatueNearest(context.PlayerCenter))
                {
                    SoundManager.PlayExplosion();
                    statuesAwakened++;
                    awakenCooldown = AwakenCooldownTime;
                    timeSinceLastAwaken = 0f;
                }
            }
            else if (pendingAbility != null)
            {

                if (pendingAbility.CanUse(context))
                    pendingAbility.Use(context);

                pendingAbility = null;
            }

            EnterRecover(enemy);
        }

        private void BeginMelee(Enemy enemy)
        {
            state = BossState.MeleeWindup;
            stateTimer = MeleeWindupTime;
            ResetStepping();

            enemy.StopMovement();
            enemy.FaceTowards(context.PlayerCenter);
            enemy.PlayTimedAnimation(BossAnimation.Telegraph, stateTimer);
        }

        private void UpdateMeleeWindup(Enemy enemy, Player player)
        {
            enemy.StopMovement();

            if (stateTimer > 0f)
                return;


            if (Vector2.Distance(enemy.Position, context.PlayerCenter) <= MeleeHitRange)
            {
                int damage = (int)MathF.Round(BaseMeleeDamage + enemy.Buffs.DamageBonus, MidpointRounding.AwayFromZero);
                player.TakeDamage(Math.Max(1, damage));
            }

            SoundManager.PlaySwordSwing();
            meleeCooldown = MeleeCooldownTime;

            state = BossState.MeleeStrike;
            stateTimer = MeleeStrikeTime;
            enemy.PlayTimedAnimation(BossAnimation.Melee, stateTimer);
        }

        private void UpdateMeleeStrike(Enemy enemy)
        {
            enemy.StopMovement();

            if (stateTimer <= 0f)
                EnterRecover(enemy);
        }

        private void EnterRecover(Enemy enemy)
        {
            state = BossState.Recover;
            stateTimer = RecoverTime;
            enemy.PlayTimedAnimation(BossAnimation.Recover, RecoverTime);
        }

        private void UpdateRecover(Enemy enemy)
        {
            enemy.StopMovement();

            if (stateTimer > 0f)
                return;

            enemy.EndTimedAnimation();
            state = BossState.Stalk;
            decisionTimer = DecisionInterval;
            ResetStepping();
        }

        private void ResetStepping()
        {
            movementController.Reset();
        }

        private void TriggerArenaAttack(Player player)
        {
            if (enemyManager == null || player == null)
                return;
            Vector2 target = player.Bounds.Center.ToVector2();
            enemyManager.CreateStoneBossArenaAttack(target);
        }
    }
}
