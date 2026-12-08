namespace _3902sprint0
{
    public static class Achievements
    {
        private const string TestUnlock = "test_unlock";
        private const string FirstChest = "first_chest";
        private const string FoundCompass = "found_compass";
        private const string Rupees = "rupees_4";
        private const string Bomber = "bomber";
        private const string ToadKiller = "toad_killer";
        private const string ItemCollector = "item_collector";
        private const string RelicCollector = "relic_collector";

        private const string EnemySlayer = "enemy_slayer";


        private static AchievementManager manager;

        public static void Initialize(AchievementManager achievementManager)
        {
            manager = achievementManager;
            
            manager.Register(new AchievementDefinition(FirstChest, "Treasure Hunter", "Open your first chest"));
            manager.Register(new AchievementDefinition(FoundCompass, "Navigator", "Find the compass"));
            manager.Register(new AchievementDefinition(Rupees, "Rich", "Collect 100 rupees", goal: 100));
            manager.Register(new AchievementDefinition(Bomber, "Bomber", "Destroy a wall with a bomb"));
            manager.Register(new AchievementDefinition(ToadKiller, "Toad Slayer", "Defeat the toad"));
            manager.Register(new AchievementDefinition(EnemySlayer, "Killer", "kill 100 enemies", goal: 100));

            manager.Register(new AchievementDefinition(ItemCollector, "Item Collector", "fill your inventory", goal: 8));
            manager.Register(new AchievementDefinition(RelicCollector, "Relic Collector", "Collect The Relic"));
        }


        public static void RoomEntered() => manager?.Unlock(TestUnlock);

        public static void RelicCollected() => manager?.Unlock(RelicCollector);

        public static void ChestOpened() => manager?.Unlock(FirstChest);

        public static void CompassFound() => manager?.Unlock(FoundCompass);

        public static void RupeeCollected(int amount = 1) => manager?.AddProgress(Rupees, amount);

        public static void Bombed() => manager?.Unlock(Bomber);

        public static void ToadKilled() => manager?.Unlock(ToadKiller);

        public static void Slayer(int amount = 1) => manager?.AddProgress(EnemySlayer, amount);

        public static void ItemCollected() => manager?.AddProgress(ItemCollector, 1);


    }
}
