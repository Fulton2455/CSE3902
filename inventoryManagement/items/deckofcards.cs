using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace _3902sprint0
{
    internal class DeckOfCards : IItem
    {
        public const int ManaCost = 8;

        private const float CooldownDuration = 1.5f;
        private float timeSinceUse = CooldownDuration;

        private const int ManaPenalty = -10;
        private const int ManaBonus = 12;
        private const int SmallHeal = 3;
        private const int MediumHeal = 4;
        private const int LargeHeal = 5;
        private const int SmallHurt = 1;
        private const int LargeHurt = 2;
        private const float LargeDamageBonus = 1f;
        private const float SmallDamageBonus = 0.5f;
        private const float DamagePenalty = -0.5f;
        private const int SpeedBonus = 100;
        private const int SpeedPenalty = -100;
        private const int BlastFireball = 1;
        private const int DartFireball = 2;
        private const int DoubleCount = 2;
        private const int TripleCount = 3;
        private const int BurstCount = 4;
        private const int StormCount = 6;

        private static readonly Random rng = new Random();
        private readonly ICardEffect[] effects;

        public string Name { get; set; }
        public Texture2D Texture { get; }
        public bool IsOffCooldown => timeSinceUse >= CooldownDuration;

        public DeckOfCards(Texture2D texture, fireballManager fireballManager)
        {
            Name = "Deck of Cards";
            Texture = texture;

            // Each entry is equally likely; list an effect twice to double its odds
            effects = new ICardEffect[]
            {
                new InvulnerableEffect(),
                new ManaEffect(ManaPenalty),
                new ManaEffect(ManaBonus),
                new HealEffect(SmallHeal),
                new HealEffect(MediumHeal),
                new HealEffect(LargeHeal),
                new HurtEffect(SmallHurt),
                new HurtEffect(LargeHurt),
                new DamageEffect(LargeDamageBonus),
                new DamageEffect(DamagePenalty),
                new DamageEffect(SmallDamageBonus),
                new FireballBurstEffect(fireballManager, BurstCount, DartFireball, "Fireball Burst!"),
                new CursedFireballEffect(fireballManager),
                new FireballBurstEffect(fireballManager, TripleCount, BlastFireball, "Triple Fireball"),
                new FireballBurstEffect(fireballManager, DoubleCount, DartFireball, "Double Fireball"),
                new FireballBurstEffect(fireballManager, StormCount, DartFireball, "Fireball Storm!"),
                new SpeedEffect(SpeedBonus),
                new SpeedEffect(SpeedPenalty),
                new SpeedEffect(SpeedBonus),
                new InvulnerableEffect(),
                new InvisibleEffect()
            };
        }

        public void CooldownReset()
        {
            timeSinceUse = CooldownDuration;
        }

        public void Update(GameTime gameTime)
        {
            timeSinceUse += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (timeSinceUse > CooldownDuration)
            {
                timeSinceUse = CooldownDuration;
            }
        }

        public void ApplyEffect(Player player)
        {
            SoundManager.PlaySwordSwing();
            effects[rng.Next(effects.Length)].Apply(player);
        }

        public void ResetToggle()
        {
        }

        public void Use(Player player, GameTime gameTime)
        {
            if (!IsOffCooldown || player.mana < ManaCost)
            {
                EffectMessage.Show("Out of Mana!", Color.LightGray);
                return;
            }

            player.mana -= ManaCost;
            ApplyEffect(player);
            timeSinceUse = 0f;
        }
    }
}