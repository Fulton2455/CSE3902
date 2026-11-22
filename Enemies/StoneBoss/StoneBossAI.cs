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
    public class StoneBossAI : IEnemyAI
    {
        private enum BossState
        {
            Stalk,
            Cast,
            MeleeWindup,
            MeleeStrike,
            Recover
        }

        // Jerky movement: lurch toward the player, then freeze.
        private const float StepTime = 0.4f;
        private const float HoldTime = 0.65f;
        private const float StopDistance = 110f;

        // Decision making.
        private const float DecisionInterval = 0.25f;
        private const float MinimumScore = 1f;
        private const float RecoverTime = 0.35f;

        // Melee (the statue's sword swing).
        private const float MeleeTriggerRange = 140f;
        private const float MeleeHitRange = 160f;
        private const float MeleeWindupTime = 0.6f;
        private const float MeleeStrikeTime = 0.3f;
        private const float MeleeCooldownTime = 1.8f;
        private const int BaseMeleeDamage = 2;
        private const float MeleeScore = 80f;

        // Awakening statues.
        private const float AwakenCastTime = 1.0f;
        private const float AwakenCooldownTime = 6f;
        private const float AwakenFallbackTime = 30f;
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

        private bool isStepping;
        private float stepTimer = HoldTime;

        private BossAbility pendingAbility;
        private bool pendingAwaken;

        public bool IsPaused => state != BossState.Stalk || !isStepping;

        /// <param name="playerItems">The player's inventory at the moment the boss is created.</param>
        public StoneBossAI(EnemyManager enemyManager, fireballManager fireballManager, IEnumerable<Iitem> playerItems)
        {
            this.enemyManager = enemyManager;

            context = new StoneBossContext(fireballManager);
            abilities = BuildAbilities(playerItems);
            context.SetAbilities(abilities);
            context.ManaReserve = ComputeManaReserve(abilities);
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

        // ------------------------------------------------------------------ stalking

        private void UpdateStalk(Enemy enemy, Player player, GameTime gameTime, float terrainAcceleration)
        {
            // Like the other chasers, the statue loses track of an invisible player.
            if (player.IsInvisivble)
            {
                wanderAI.Update(enemy, player, gameTime, terrainAcceleration);
                return;
            }

            if (decisionTimer <= 0f && ChooseAction(enemy))
                return;

            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            stepTimer -= elapsed;

            if (isStepping)
            {
                enemy.MoveInDirection(context.PlayerCenter - enemy.Position, gameTime, terrainAcceleration);

                if (stepTimer <= 0f)
                {
                    isStepping = false;
                    stepTimer = HoldTime;
                    enemy.StopMovement();
                    enemy.FaceTowards(context.PlayerCenter);
                }
            }
            else
            {
                enemy.StopMovement();

                if (stepTimer <= 0f && context.Distance > StopDistance)
                {
                    isStepping = true;
                    stepTimer = StepTime;
                }
            }
        }

        // ------------------------------------------------------------------ deciding

        /// <summary>Scores every option and starts the best one. Returns true if something was started.</summary>
        private bool ChooseAction(Enemy enemy)
        {
            decisionTimer = DecisionInterval;

            BossAbility bestAbility = null;
            float bestScore = MinimumScore;

            foreach (BossAbility ability in abilities)
            {
                if (!ability.CanUse(context))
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

        /// <summary>
        /// A statue wakes each time the boss drops below another health threshold (80/60/40/20%).
        /// If the player has no awake statue to deal with for too long, one is woken anyway.
        /// </summary>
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

        // ------------------------------------------------------------------ casting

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
                // Mana may have been spent or drained during the wind-up.
                if (pendingAbility.CanUse(context))
                    pendingAbility.Use(context);

                pendingAbility = null;
            }

            EnterRecover(enemy);
        }

        // ------------------------------------------------------------------ melee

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

            // The swing lands at the end of the wind-up; a player who has moved out of reach dodges it.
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

        // ------------------------------------------------------------------ recovering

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
            isStepping = false;
            stepTimer = HoldTime * 0.5f;
        }

        // ------------------------------------------------------------------ setup

        /// <summary>Gives the boss one ability for each kind of item the player is carrying.</summary>
        private static List<BossAbility> BuildAbilities(IEnumerable<Iitem> playerItems)
        {
            List<BossAbility> result = new List<BossAbility>();
            if (playerItems == null)
                return result;

            foreach (Iitem item in playerItems)
            {
                BossAbility ability = CreateAbilityFor(item);
                if (ability == null)
                    continue;

                // The player can hold duplicates of an item; the boss only needs one of each.
                bool alreadyOwned = false;
                foreach (BossAbility existing in result)
                {
                    if (existing.GetType() == ability.GetType())
                    {
                        alreadyOwned = true;
                        break;
                    }
                }

                if (!alreadyOwned)
                    result.Add(ability);
            }

            return result;
        }

        private static BossAbility CreateAbilityFor(Iitem item)
        {
            if (item is MagicSword)
                return new SpeedSwordAbility();
            if (item is magicAttackSword)
                return new AttackSwordAbility();
            if (item is FireScroll)
                return new FireScrollAbility();
            if (item is FireScroll2)
                return new FastFireScrollAbility();
            if (item is ShieldOfInvulnerability)
                return new InvulnerabilityAbility();
            if (item is RobeOfInvisibility)
                return new InvisibilityAbility();
            if (item is PanaceaBottle)
                return new PanaceaAbility();
            if (item is magicArmor)
                return new MagicArmorAbility();
            if (item is deckOfCards)
                return new DeckOfCardsAbility();

            return null;
        }

        private static float ComputeManaReserve(List<BossAbility> abilities)
        {
            int reserve = 0;
            foreach (BossAbility ability in abilities)
            {
                if (ability.IsDefensive)
                    reserve = Math.Max(reserve, ability.ManaCost);
            }
            return reserve;
        }
    }
}
