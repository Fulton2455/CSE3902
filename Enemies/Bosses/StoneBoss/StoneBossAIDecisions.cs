using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    public partial class StoneBossAI
    {
        private void UpdateStalk(Enemy enemy, Player player, GameTime gameTime, float terrainAcceleration)
        {

            if (player.IsInvisivble)
            {
                wanderAI.Update(enemy, player, gameTime, terrainAcceleration);
                return;
            }

            if (decisionTimer <= 0f && ChooseAction(enemy))
                return;

            movementController.Update(enemy, context.PlayerCenter, context.Distance,
                gameTime, terrainAcceleration);
        }

        private bool ChooseAction(Enemy enemy)
        {
            decisionTimer = DecisionInterval;
            ActivateSecondaryToggle();

            BossAbility bestAbility = null;
            float bestScore = MinimumScore;

            foreach (BossAbility ability in abilities)
            {
                if (ability is ToggleAbility || !ability.CanUse(context))
                    continue;

                float score = ability.Score(context);
                if (score > bestScore)
                {
                    bestScore = score;
                    bestAbility = ability;
                }
            }

            bool awaken = false;
            float awakenScore = ScoreAwaken();
            if (awakenScore > bestScore)
            {
                bestScore = awakenScore;
                bestAbility = null;
                awaken = true;
            }

            bool melee = false;
            float meleeScore = ScoreMelee();
            if (meleeScore > bestScore)
            {
                bestScore = meleeScore;
                bestAbility = null;
                awaken = false;
                melee = true;
            }

            if (melee)
            {
                BeginMelee(enemy);
                return true;
            }

            if (awaken)
            {
                pendingAwaken = true;
                BeginCast(enemy, AwakenCastTime, BossAnimation.Summon);
                return true;
            }

            if (bestAbility != null)
            {
                pendingAbility = bestAbility;
                BeginCast(enemy, bestAbility.CastTime, bestAbility.CastAnimation);
                return true;
            }

            return false;
        }

        private float ScoreMelee()
        {
            if (meleeCooldown > 0f || context.Distance > MeleeTriggerRange)
                return 0f;

            return MeleeScore;
        }

        private float ScoreAwaken()
        {
            if (enemyManager == null || awakenCooldown > 0f || enemyManager.SleepingStatueCount() == 0)
                return 0f;

            int thresholdsCrossed = 0;
            foreach (float threshold in AwakenHealthThresholds)
            {
                if (context.HealthFraction <= threshold)
                    thresholdsCrossed++;
            }

            bool dueByHealth = statuesAwakened < thresholdsCrossed;
            bool dueByTime = timeSinceLastAwaken >= AwakenFallbackTime
                && enemyManager.AwakeStatueCount() == 0;

            return dueByHealth || dueByTime ? AwakenScore : 0f;
        }

        private void ActivateSecondaryToggle()
        {
            ToggleAbility bestToggle = null;
            float bestScore = 30f;
            foreach (BossAbility ability in abilities)
            {
                if (!(ability is ToggleAbility toggle) || !ability.CanUse(context))
                    continue;
                float score = ability.Score(context);
                if (score > bestScore)
                {
                    bestScore = score;
                    bestToggle = toggle;
                }
            }
            if (bestToggle != null)
                bestToggle.Use(context);
        }
    }
}
