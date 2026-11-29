namespace _3902sprint0
{

    public interface IAchievementStore
    {
        AchievementSave Load();

        void Save(AchievementSave save);
    }
}
