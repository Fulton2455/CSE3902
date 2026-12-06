using System;
using System.Collections.Generic;

namespace _3902sprint0
{
    /// <summary>
    /// The rules of achievements: which exist, how far along each is, and when one unlocks.
    /// Knows nothing about drawing or about how data is stored; it talks to an
    /// IAchievementStore and announces unlocks through the Unlocked event.
    /// </summary>
    public class AchievementTracker
    {
        private readonly Dictionary<string, AchievementDefinition> definitions = new();
        private readonly IAchievementStore store;
        private readonly AchievementSave save;

        /// <summary>Raised once, the moment an achievement unlocks.</summary>
        public event Action<AchievementDefinition> Unlocked;

        public AchievementTracker(IAchievementStore store)
        {
            this.store = store;
            save = store.Load();
        }

        /// <summary>All registered achievements, in the order they were registered.</summary>
        public IReadOnlyCollection<AchievementDefinition> Definitions => definitions.Values;

        /// <summary>Call once at startup for every achievement the game has.</summary>
        public void Register(AchievementDefinition definition)
        {
            definitions[definition.Id] = definition;
        }

        public bool IsUnlocked(string id) =>
            save.Achievements.TryGetValue(id, out var record) && record.Unlocked;

        public int GetProgress(string id) =>
            save.Achievements.TryGetValue(id, out var record) ? record.Progress : 0;

        /// <summary>Unlocks immediately. Does nothing if unknown or already unlocked.</summary>
        public void Unlock(string id)
        {
            if (!definitions.TryGetValue(id, out var definition) || IsUnlocked(id))
                return;

            var record = GetOrCreate(id);
            record.Unlocked = true;
            record.Progress = definition.Goal;
            record.UnlockedAt = DateTime.UtcNow;

            store.Save(save);
            Unlocked?.Invoke(definition);
        }

        /// <summary>Adds progress and unlocks automatically once the goal is reached.</summary>
        public void AddProgress(string id, int amount = 1)
        {
            if (!definitions.TryGetValue(id, out var definition) || IsUnlocked(id))
                return;

            var record = GetOrCreate(id);
            record.Progress = Math.Min(definition.Goal, record.Progress + amount);

            if (record.Progress >= definition.Goal)
                Unlock(id);
            else
                store.Save(save);
        }

        private AchievementRecord GetOrCreate(string id)
        {
            if (!save.Achievements.TryGetValue(id, out var record))
            {
                record = new AchievementRecord();
                save.Achievements[id] = record;
            }

            return record;
        }
    }
}