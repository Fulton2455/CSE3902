using System.Collections.Generic;
using Microsoft.Xna.Framework.Input;

namespace _3902sprint0
{
    /// <summary>
    /// The key sequence that types each cheat code. Defined with arrow keys but WASD works as well.
    /// </summary>
    public static class CheatCodeSequences
    {
        public static IReadOnlyDictionary<CheatCode, Keys[]> All { get; } =
            new Dictionary<CheatCode, Keys[]>
            {
                [CheatCode.FullHeal] = new[]
                    { Keys.Up, Keys.Up, Keys.Down, Keys.Down, Keys.Left, Keys.Right, Keys.Left, Keys.Right },

                [CheatCode.ExplorerKit] = new[]
                    { Keys.Left, Keys.Left, Keys.Right, Keys.Right, Keys.Up, Keys.Down, Keys.Up, Keys.Down },

                [CheatCode.ResetCooldowns] = new[]
                    { Keys.Up, Keys.Up, Keys.Left, Keys.Left, Keys.Down, Keys.Down, Keys.Right, Keys.Right },

                [CheatCode.RichRupees] = new[]
                    { Keys.Down, Keys.Down, Keys.Right, Keys.Right, Keys.Up, Keys.Up, Keys.Left, Keys.Left }
            };

        /// <summary>Keys that count as another key while a code is being typed.</summary>
        public static IReadOnlyDictionary<Keys, Keys> Aliases { get; } =
            new Dictionary<Keys, Keys>
            {
                [Keys.W] = Keys.Up,
                [Keys.A] = Keys.Left,
                [Keys.S] = Keys.Down,
                [Keys.D] = Keys.Right
            };
    }
}