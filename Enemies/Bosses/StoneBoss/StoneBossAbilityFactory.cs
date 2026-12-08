using System;
using System.Collections.Generic;

namespace _3902sprint0
{
    /// <summary>Creates the boss's ability set from the player's inventory snapshot.</summary>
    internal static class StoneBossAbilityFactory
    {
        internal static List<BossAbility> BuildAbilities(IEnumerable<IItem> playerItems)
        {
            List<BossAbility> result = new List<BossAbility>();
            if (playerItems == null)
                return result;

            foreach (IItem item in playerItems)
            {
                BossAbility ability = CreateAbilityFor(item);
                if (ability == null)
                    continue;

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

        private static BossAbility CreateAbilityFor(IItem item)
        {
            if (item is MagicSword)
                return new SpeedSwordAbility();
            if (item is MagicAttackSword)
                return new AttackSwordAbility();
            if (item is FireScrollBlast)
                return new FireScrollAbility();
            if (item is FireScrollDart)
                return new FastFireScrollAbility();
            if (item is ShieldOfInvulnerability)
                return new InvulnerabilityAbility();
            if (item is RobeOfInvisibility)
                return new InvisibilityAbility();
            if (item is PanaceaBottle)
                return new PanaceaAbility();
            if (item is MagicArmor)
                return new MagicArmorAbility();
            if (item is DeckOfCards)
                return new DeckOfCardsAbility();

            return null;
        }

        internal static float ComputeManaReserve(List<BossAbility> abilities)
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
