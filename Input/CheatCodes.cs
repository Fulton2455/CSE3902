using System;
using Microsoft.Xna.Framework.Input;
using _3902sprint0.Environment;

namespace _3902sprint0
{
    /// <summary>
    /// The cheat-code table: which key sequence does what. The sequence matching itself
    /// lives in KeySequenceListener.
    /// </summary>
    public sealed class CheatCodes
    {
        private readonly KeySequenceListener listener = new KeySequenceListener();
        private readonly Player player;
        private readonly Inventory inventory;

        public CheatCodes(Player player, Inventory inventory)
        {
            this.player = player;
            this.inventory = inventory;

            RegisterCodes();
            listener.SequenceTriggered += Announce;
        }

        public void Update(GameTime gameTime)
        {
            listener.Update(gameTime);
        }

        private void RegisterCodes()
        {
            // Up Up Down Down Left Right Left Right
            listener.Register("Full heal", player.FullHeal,
                Keys.Up, Keys.Up, Keys.Down, Keys.Down, Keys.Left, Keys.Right, Keys.Left, Keys.Right);

            // Left Left Right Right Up Down Up Down
            listener.Register("Explorer kit", GiveExplorerKit,
                Keys.Left, Keys.Left, Keys.Right, Keys.Right, Keys.Up, Keys.Down, Keys.Up, Keys.Down);

            // Up Up Left Left Down Down Right Right
            listener.Register("Reset cooldowns", inventory.ResetItems,
                Keys.Up, Keys.Up, Keys.Left, Keys.Left, Keys.Down, Keys.Down, Keys.Right, Keys.Right);
        }

        // The map, the compass, and one key of every lock type.
        private void GiveExplorerKit()
        {
            inventory.AddMap();
            inventory.AddCompass();

            foreach (LockType type in Enum.GetValues(typeof(LockType)))
                inventory.AddKey(type);
        }

        // TODO: show this on screen through EffectMessage and write it to the event log.
        private static void Announce(string codeName)
        {
            System.Diagnostics.Debug.WriteLine($"Cheat activated: {codeName}");
        }
    }
}