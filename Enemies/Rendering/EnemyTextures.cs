// Connor Fulton
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    // The enemy sprite sheets, and which one each enemy type draws with.
    public sealed class EnemyTextures
    {
        public Texture2D Toad { get; init; }
        public Texture2D Slime { get; init; }
        public Texture2D Zombie { get; init; }
        public Texture2D Mage { get; init; }
        public Texture2D Bat { get; init; }
        public Texture2D StoneBoss { get; init; }   // optional: falls back to the toad sheet
        public Texture2D Statue { get; init; }      // optional: falls back to the zombie sheet

        public Texture2D For(EnemyType type)
        {
            switch (type)
            {
                case EnemyType.Chaser: return Zombie;
                case EnemyType.Fleeing: return Mage;
                case EnemyType.Erratic: return Bat;
                case EnemyType.ToadBoss: return Toad;
                case EnemyType.StoneBoss: return StoneBoss ?? Toad;
                case EnemyType.StoneStatue: return Statue ?? Zombie;
                default: return Slime;              // Basic, BossMinion and unknown types
            }
        }
    }
}