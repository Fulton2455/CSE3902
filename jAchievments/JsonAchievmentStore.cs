using System;
using System.IO;
using System.Text.Json;

namespace _3902sprint0
{
    public class JsonAchievementStore : IAchievementStore
    {
        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

        private readonly string path;

        public JsonAchievementStore(string playerId)
        {
            string directory = Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData),
                "3902sprint0",
                "achievements");
            Directory.CreateDirectory(directory);

            path = Path.Combine(directory, Sanitize(playerId) + ".json");
        }

        public AchievementSave Load()
        {
            try
            {
                if (File.Exists(path))
                {
                    return JsonSerializer.Deserialize<AchievementSave>(File.ReadAllText(path))
                        ?? new AchievementSave();
                }
            }
            catch (Exception)
            {
            }

            return new AchievementSave();
        }

        public void Save(AchievementSave save)
        {
            try
            {
                string temp = path + ".tmp";
                File.WriteAllText(temp, JsonSerializer.Serialize(save, Options));
                File.Move(temp, path, overwrite: true);
            }
            catch (Exception)
            {
            }
        }

        private static string Sanitize(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');

            return string.IsNullOrWhiteSpace(name) ? "default" : name;
        }
    }
}
