using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    /// <summary>
    /// AI for the stone level boss: a statue of the player. It only ever has what the player had when
    /// the fight started (their items, a melee swing, and the power to wake the four stone statues).
    ///
    /// Movement is slow and jerky (short lurches separated by long holds). Every few tenths of a second
    /// it scores everything it could do (each item, melee, awakening a statue) against the current
    /// situation and starts the highest scoring option, if any scores at all.
    /// </summary>
    public partial class StoneBossAI : IEnemyAI
    {
        private enum BossState
        {
            Stalk,
            Cast,
            MeleeWindup,
            MeleeStrike,
            Recover
        }

        // Decision making.
        private const float DecisionInterval = 0.25f;
        private const float MinimumScore = 1f;
        private const float RecoverTime = 0.18f;

        // Melee (the statue's sword swing).
        private const float MeleeTriggerRange = 140f;
        private const float MeleeHitRange = 160f;
        private const float MeleeWindupTime = 0.6f;
        private const float MeleeStrikeTime = 0.3f;
        private const float MeleeCooldownTime = 1.8f;
        private const int BaseMeleeDamage = 2;
        private const float MeleeScore = 80f;

        // Awakening statues.
        private const float AwakenCastTime = 0.75f;
        private const float AwakenCooldownTime = 3.5f;
        private const float AwakenFallbackTime = 18f;
        private const float AwakenScore = 90f;
        private static readonly float[] AwakenHealthThresholds = { 0.8f, 0.6f, 0.4f, 0.2f };

        private readonly EnemyManager enemyManager;
        private readonly StoneBossContext context;
        private readonly List<BossAbility> abilities;
        private readonly BasicEnemyAI wanderAI = new BasicEnemyAI();

        private BossState state = BossState.Stalk;
        private float stateTimer;
        private float decisionTimer = 0.5f;
        private float meleeCooldown = 1f;
        private float awakenCooldown;
        private float timeSinceLastAwaken;
        private int statuesAwakened;
        private float arenaAttackTimer = 9f;
        private static readonly Random random = new Random();

        private readonly StoneBossMovementController movementController = new StoneBossMovementController();

        private BossAbility pendingAbility;
        private bool pendingAwaken;

        public bool IsPaused => state != BossState.Stalk || !movementController.IsStepping;

        
        public StoneBossAI(EnemyManager enemyManager, fireballManager fireballManager, IEnumerable<IItem> playerItems)
        {
            this.enemyManager = enemyManager;

            context = new StoneBossContext(fireballManager);
            abilities = StoneBossAbilityFactory.BuildAbilities(playerItems);
            context.SetAbilities(abilities);
            context.ManaReserve = StoneBossAbilityFactory.ComputeManaReserve(abilities);
        }

        public void Update(Enemy enemy, Player player, GameTime gameTime, float terrainAcceleration)
        {
            if (player == null || player.IsDead || enemy.IsDead)
            {
                enemy.StopMovement();
                return;
            }

            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;

            context.Refresh(enemy, player, elapsed);
            foreach (BossAbility ability in abilities)
            {
                ability.Update(context, elapsed);
            }
            context.RefreshStats();

            stateTimer -= elapsed;
            decisionTimer -= elapsed;
            meleeCooldown -= elapsed;
            awakenCooldown -= elapsed;
            timeSinceLastAwaken += elapsed;
            arenaAttackTimer -= elapsed;
            if (state == BossState.Stalk && arenaAttackTimer <= 0f)
            {
                TriggerArenaAttack(player);
                arenaAttackTimer = 12f + (float)random.NextDouble() * 4f;
            }

            switch (state)
            {
                case BossState.Stalk:
                    UpdateStalk(enemy, player, gameTime, terrainAcceleration);
                    break;
                case BossState.Cast:
                    UpdateCast(enemy);
                    break;
                case BossState.MeleeWindup:
                    UpdateMeleeWindup(enemy, player);
                    break;
                case BossState.MeleeStrike:
                    UpdateMeleeStrike(enemy);
                    break;
                case BossState.Recover:
                    UpdateRecover(enemy);
                    break;
            }
        }


    }
}
