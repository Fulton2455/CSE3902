using System;

namespace _3902sprint0
{
    public class AchievementDefinition
    {
        public string Id { get; }
        public string Title { get; }
        public string Description { get; }
        public int Goal { get; }

        public AchievementDefinition(string id, string title, string description, int goal = 1)
        {
            Id = id;
            Title = title;
            Description = description;
            Goal = Math.Max(1, goal);
        }
    }
}
