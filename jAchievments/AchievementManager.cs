using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    public class AchievementManager
    {
        private readonly AchievementTracker tracker;
        private readonly AchievementPopup popup;

        public AchievementManager(
            string playerId,
            Texture2D pixel,
            SpriteFont font,
            Rectangle screenArea)
            : this(new JsonAchievementStore(playerId), pixel, font, screenArea)
        {
        }

        public AchievementManager(
            IAchievementStore store,
            Texture2D pixel,
            SpriteFont font,
            Rectangle screenArea)
        {
            tracker = new AchievementTracker(store);
            popup = new AchievementPopup(tracker, pixel, font, screenArea);
        }

        public event Action<AchievementDefinition> Unlocked
        {
            add => tracker.Unlocked += value;
            remove => tracker.Unlocked -= value;
        }

        public IReadOnlyCollection<AchievementDefinition> Definitions => tracker.Definitions;

        public void Register(AchievementDefinition definition) => tracker.Register(definition);

        public bool IsUnlocked(string id) => tracker.IsUnlocked(id);

        public int GetProgress(string id) => tracker.GetProgress(id);

        public void Unlock(string id) => tracker.Unlock(id);

        public void AddProgress(string id, int amount = 1) => tracker.AddProgress(id, amount);

        public void Update(GameTime gameTime) => popup.Update(gameTime);

        public void Draw(SpriteBatch spriteBatch) => popup.Draw(spriteBatch);
    }
}
