using System;
using System.Collections.Generic;
using _3902sprint0.Environment;

namespace _3902sprint0
{
    /// <summary>What each cheat code does to the game, and the message to show for it.</summary>
    public sealed class CheatEffects
    {
        private const int RupeeBonus = 50;

        private readonly record struct Effect(string Message, Action Run);

        private readonly Dictionary<CheatCode, Effect> effects;
        private readonly Player player;
        private readonly Inventory inventory;

        public CheatEffects(Player player, Inventory inventory)
        {
            this.player = player;
            this.inventory = inventory;

            effects = new Dictionary<CheatCode, Effect>
            {
                [CheatCode.FullHeal] = new Effect("Full heal!", player.FullHeal),
                [CheatCode.ExplorerKit] = new Effect("Map, compass and keys!", GiveExplorerKit),
                [CheatCode.ResetCooldowns] = new Effect("Cooldowns reset!", inventory.ResetItems),
                [CheatCode.RichRupees] = new Effect("+" + RupeeBonus + " rupees!", GiveRupees)
            };
        }

        /// <summary>Runs the code's effect. False if the code has no effect defined.</summary>
        public bool TryApply(CheatCode code, out string message)
        {
            if (!effects.TryGetValue(code, out Effect effect))
            {
                message = null;
                return false;
            }

            effect.Run();
            message = effect.Message;
            return true;
        }

        // The map, the compass, and one key of every lock type.
        private void GiveExplorerKit()
        {
            inventory.AddMap();
            inventory.AddCompass();

            foreach (LockType type in Enum.GetValues(typeof(LockType)))
                inventory.AddKey(type);
        }

        // Added directly, so cheating does not count toward the rupee achievement.
        private void GiveRupees()
        {
            player.RupeeCount += RupeeBonus;
        }
    }
}