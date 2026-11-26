using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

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

    public class AchievementManager
    {
        private const float PopupSeconds = 3.5f;
        private const float SlideSeconds = 0.35f;

        private readonly Dictionary<string, AchievementDefinition> definitions = new();
        private readonly Queue<AchievementDefinition> popupQueue = new();
        private readonly string savePath;
        private readonly Texture2D pixel;
        private readonly SpriteFont font;
        private readonly Rectangle screenArea;

        private AchievementSave save = new();
        private AchievementDefinition currentPopup;
        private float popupTimer;

        public event Action<AchievementDefinition> Unlocked;

        public AchievementManager(
            string playerId,
            Texture2D pixel,
            SpriteFont font,
            Rectangle screenArea)
        {
            this.pixel = pixel;
            this.font = font;
            this.screenArea = screenArea;

            string dir = Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData),
                "3902sprint0",
                "achievements");
            Directory.CreateDirectory(dir);

            savePath = Path.Combine(dir, Sanitize(playerId) + ".json");
            Load();
        }

        public void Register(AchievementDefinition definition)
        {
            definitions[definition.Id] = definition;
        }

        public IReadOnlyCollection<AchievementDefinition> Definitions => definitions.Values;

        public bool IsUnlocked(string id) =>
            save.Achievements.TryGetValue(id, out var r) && r.Unlocked;

        public int GetProgress(string id) =>
            save.Achievements.TryGetValue(id, out var r) ? r.Progress : 0;

        public void Unlock(string id)
        {
            if (!definitions.TryGetValue(id, out var def) || IsUnlocked(id))
                return;

            var record = GetOrCreate(id);
            record.Unlocked = true;
            record.Progress = def.Goal;
            record.UnlockedAt = DateTime.UtcNow;

            popupQueue.Enqueue(def);
            Save();
            Unlocked?.Invoke(def);
        }

        public void AddProgress(string id, int amount = 1)
        {
            if (!definitions.TryGetValue(id, out var def) || IsUnlocked(id))
                return;

            var record = GetOrCreate(id);
            record.Progress = Math.Min(def.Goal, record.Progress + amount);

            if (record.Progress >= def.Goal)
                Unlock(id);
            else
                Save();
        }

        public void Update(GameTime gameTime)
        {
            if (currentPopup == null)
            {
                if (popupQueue.Count == 0)
                    return;

                currentPopup = popupQueue.Dequeue();
                popupTimer = 0f;
            }

            popupTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (popupTimer >= PopupSeconds)
                currentPopup = null;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (currentPopup == null)
                return;

            const int margin = 12;
            const int padding = 12;

            string header = "Achievement Unlocked!";
            int lineHeight = font.LineSpacing;

            float textWidth = Math.Max(
                font.MeasureString(header).X,
                Math.Max(
                    font.MeasureString(currentPopup.Title).X,
                    font.MeasureString(currentPopup.Description).X));
            int width = (int)textWidth + padding * 2;
            int height = lineHeight * 3 + padding * 2;
            float slideIn = MathHelper.Clamp(popupTimer / SlideSeconds, 0f, 1f);
            float slideOut = MathHelper.Clamp((PopupSeconds - popupTimer) / SlideSeconds, 0f, 1f);
            float t = Math.Min(slideIn, slideOut);

            int restY = screenArea.Bottom - height - margin;
            int hiddenY = screenArea.Bottom + margin;
            int y = (int)MathHelper.Lerp(hiddenY, restY, t);
            int x = screenArea.Center.X - width / 2;

            var box = new Rectangle(x, y, width, height);
            spriteBatch.Draw(pixel, box, new Color(20, 20, 20) * 0.9f);

            var gold = Color.Gold;
            spriteBatch.Draw(pixel, new Rectangle(box.X, box.Y, box.Width, 2), gold);
            spriteBatch.Draw(pixel, new Rectangle(box.X, box.Bottom - 2, box.Width, 2), gold);
            spriteBatch.Draw(pixel, new Rectangle(box.X, box.Y, 2, box.Height), gold);
            spriteBatch.Draw(pixel, new Rectangle(box.Right - 2, box.Y, 2, box.Height), gold);

            spriteBatch.DrawString(font, header,
                new Vector2(box.X + padding, box.Y + padding), gold);
            spriteBatch.DrawString(font, currentPopup.Title,
                new Vector2(box.X + padding, box.Y + padding + lineHeight), Color.White);
            spriteBatch.DrawString(font, currentPopup.Description,
                new Vector2(box.X + padding, box.Y + padding + lineHeight * 2), Color.LightGray);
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

        private void Load()
        {
            try
            {
                if (File.Exists(savePath))
                {
                    save = JsonSerializer.Deserialize<AchievementSave>(
                        File.ReadAllText(savePath)) ?? new AchievementSave();
                }
            }
            catch (Exception)
            {
                save = new AchievementSave();
            }
        }

        private void Save()
        {
            try
            {
                
                string temp = savePath + ".tmp";
                File.WriteAllText(temp, JsonSerializer.Serialize(
                    save, new JsonSerializerOptions { WriteIndented = true }));
                File.Move(temp, savePath, overwrite: true);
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
