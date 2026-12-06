using System;
using System.Collections.Generic;

namespace _3902sprint0
{
    public class AchievementRecord
    {
        public bool Unlocked { get; set; }
        public int Progress { get; set; }
        public DateTime? UnlockedAt { get; set; }
    }

    public class AchievementSave
    {
        public Dictionary<string, AchievementRecord> Achievements { get; set; } = new();
    }
}
