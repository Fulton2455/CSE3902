namespace _3902sprint0
{
    /// <summary>
    /// Connects the cheat-code sequences to their effects.
    /// </summary>
    public sealed class CheatCodes
    {
        private readonly KeySequenceListener listener;
        private readonly CheatEffects effects;

        public CheatCodes(Player player, Inventory inventory)
        {
            effects = new CheatEffects(player, inventory);
            listener = new KeySequenceListener(aliases: CheatCodeSequences.Aliases);

            foreach (var entry in CheatCodeSequences.All)
            {
                CheatCode code = entry.Key;
                listener.Register(code.ToString(), () => Trigger(code), entry.Value);
            }
        }

        public void Update(GameTime gameTime)
        {
            listener.Update(gameTime);
        }

        private void Trigger(CheatCode code)
        {
            if (effects.TryApply(code, out string message))
                EffectMessage.Show(message, Color.Gold);
        }
    }
}