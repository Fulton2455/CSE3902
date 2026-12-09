namespace _3902sprint0
{
    public interface IItem
    {
        string Name { get; set; }
        Texture2D Texture { get; }
        void ApplyEffect(Player player);
        void Use(Player player, GameTime gameTime);
        void ResetToggle();
        void CooldownReset();
        void Update(GameTime gameTime);
        bool IsOffCooldown { get; }
    }
}
