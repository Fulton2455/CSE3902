
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    // Draws all game menus using a retro fantasy visual style.
    public class MenuRenderer
    {
        // General menu colors.
        private static readonly Color OpaqueBackground =
            new Color(16, 24, 16);

        private static readonly Color OverlayBackground =
            Color.Black * 0.75f;

        private static readonly Color PanelColor =
            new Color(25, 34, 25);

        private static readonly Color ButtonColor =
            new Color(34, 46, 33);

        private static readonly Color ButtonHoverColor =
            new Color(67, 83, 50);

        private static readonly Color BorderColor =
            new Color(140, 117, 71);

        private static readonly Color HoverBorderColor =
            new Color(228, 196, 123);

        private static readonly Color InnerBorderColor =
            new Color(70, 78, 48);

        private static readonly Color ShadowColor =
            Color.Black * 0.65f;

        private static readonly Color TextColor =
            new Color(229, 216, 181);

        private static readonly Color TitleColor =
            new Color(223, 193, 123);

        private static readonly Color HoverTextColor =
            new Color(255, 225, 160);

        // Death screen colors.
        private static readonly Color DeathTitleColor =
            new Color(206, 102, 87);

        private static readonly Color DeathPanelColor =
            new Color(38, 23, 23);

        private static readonly Color DeathButtonColor =
            new Color(56, 35, 35);

        private static readonly Color DeathHoverColor =
            new Color(92, 45, 40);

        private static readonly Color DeathBorderColor =
            new Color(148, 84, 73);

        // Victory screen colors.
        private static readonly Color VictoryTitleColor =
            new Color(255, 215, 100);

        private static readonly Color VictoryPanelColor =
            new Color(41, 39, 25);

        private static readonly Color VictoryButtonColor =
            new Color(57, 53, 29);

        private static readonly Color VictoryHoverColor =
            new Color(89, 75, 36);

        // Audio settings colors.
        private static readonly Color BarBackground =
            new Color(35, 39, 29);

        private static readonly Color BarFillColor =
            new Color(214, 183, 108);

        private const int BorderThickness = 2;
        private const int ShadowOffset = 4;

        private readonly Texture2D pixel;
        private readonly SpriteFont font;
        private readonly ControlBindings controls;

        public MenuRenderer(
            Texture2D pixel,
            SpriteFont font,
            ControlBindings controls)
        {
            this.pixel = pixel;
            this.font = font;
            this.controls = controls;
        }

        public void Draw(
            SpriteBatch spriteBatch,
            Point screenSize,
            MenuDefinition menu,
            int hoveredIndex)
        {
            DrawBackground(spriteBatch, screenSize, menu);
            DrawTitle(spriteBatch, screenSize, menu);

            if (menu.UsesAudioLayout)
            {
                DrawAudioSettings(spriteBatch, screenSize);
            }

            if (menu.UsesKeybindingsLayout)
            {
                DrawKeybindings(
                    spriteBatch,
                    screenSize,
                    menu,
                    hoveredIndex);

                return;
            }

            for (int i = 0; i < menu.Buttons.Count; i++)
            {
                Rectangle bounds = MenuLayout.ButtonBounds(
                    screenSize, i, menu);

                string label = GetButtonLabel(menu.Buttons[i]);

                DrawButton(
                    spriteBatch,
                    bounds,
                    label,
                    i == hoveredIndex,
                    menu.Title);
            }
        }

        // Background and menu panels.

        private void DrawBackground(
            SpriteBatch spriteBatch,
            Point screenSize,
            MenuDefinition menu)
        {
            Rectangle screenBounds = new Rectangle(
                0, 0, screenSize.X, screenSize.Y);

            Color background = menu.HasOpaqueBackground
                ? OpaqueBackground
                : OverlayBackground;

            spriteBatch.Draw(
                pixel, screenBounds, background);

            if (menu.HasOpaqueBackground)
            {
                DrawBackgroundPattern(spriteBatch, screenSize);
                DrawScreenBorder(spriteBatch, screenSize);
            }

            switch (menu.Title)
            {
                case "A KNIGHT'S QUEST":
                    DrawMainMenuEmblem(
                        spriteBatch, screenSize, menu);
                    break;

                case "PAUSED":
                case "GAME OVER":
                case "RELIC FOUND!":
                    DrawMenuPanel(
                        spriteBatch, screenSize, menu);
                    break;
            }
        }

        // Draw a subtle tiled background without extra assets.
        private void DrawBackgroundPattern(
            SpriteBatch spriteBatch,
            Point screenSize)
        {
            const int tileSize = 48;

            Color tileColor = new Color(19, 28, 19);
            Color lineColor = new Color(22, 32, 22);

            for (int y = 0; y < screenSize.Y; y += tileSize)
            {
                for (int x = 0; x < screenSize.X; x += tileSize)
                {
                    if ((x / tileSize + y / tileSize) % 2 == 0)
                    {
                        spriteBatch.Draw(
                            pixel,
                            new Rectangle(
                                x,
                                y,
                                Math.Min(tileSize, screenSize.X - x),
                                Math.Min(tileSize, screenSize.Y - y)),
                            tileColor);
                    }
                }
            }

            for (int x = 0; x < screenSize.X; x += tileSize)
            {
                spriteBatch.Draw(
                    pixel,
                    new Rectangle(x, 0, 1, screenSize.Y),
                    lineColor);
            }

            for (int y = 0; y < screenSize.Y; y += tileSize)
            {
                spriteBatch.Draw(
                    pixel,
                    new Rectangle(0, y, screenSize.X, 1),
                    lineColor);
            }
        }

        private void DrawScreenBorder(
            SpriteBatch spriteBatch,
            Point screenSize)
        {
            Rectangle outerBounds = new Rectangle(
                12,
                12,
                screenSize.X - 24,
                screenSize.Y - 24);

            Rectangle innerBounds = outerBounds;
            innerBounds.Inflate(-6, -6);

            DrawBorder(
                spriteBatch,
                outerBounds,
                BorderColor,
                3);

            DrawBorder(
                spriteBatch,
                innerBounds,
                InnerBorderColor,
                2);

            DrawCornerDecorations(
                spriteBatch,
                outerBounds,
                TitleColor);
        }

        // Size the panel using the existing menu layout.
        private void DrawMenuPanel(
            SpriteBatch spriteBatch,
            Point screenSize,
            MenuDefinition menu)
        {
            if (menu.Buttons.Count == 0)
                return;

            Rectangle firstButton = MenuLayout.ButtonBounds(
                screenSize, 0, menu);

            Rectangle lastButton = MenuLayout.ButtonBounds(
                screenSize, menu.Buttons.Count - 1, menu);

            const int horizontalPadding = 55;
            const int bottomPadding = 35;

            int panelTop = (int)MenuLayout.TitleTop(
                screenSize, menu) - 35;

            Rectangle panelBounds = new Rectangle(
                firstButton.X - horizontalPadding,
                panelTop,
                firstButton.Width + horizontalPadding * 2,
                lastButton.Bottom - panelTop + bottomPadding);

            Rectangle screenBounds = new Rectangle(
                12, 12,
                screenSize.X - 24,
                screenSize.Y - 24);

            panelBounds = Rectangle.Intersect(
                panelBounds, screenBounds);

            if (panelBounds.Width < 24 ||
                panelBounds.Height < 24)
                return;

            Color panelColor = PanelColor;
            Color border = BorderColor;

            if (menu.Title == "GAME OVER")
            {
                panelColor = DeathPanelColor;
                border = DeathBorderColor;
            }
            else if (menu.Title == "RELIC FOUND!")
            {
                panelColor = VictoryPanelColor;
                border = TitleColor;
            }

            Rectangle shadowBounds = panelBounds;
            shadowBounds.Offset(8, 8);

            spriteBatch.Draw(
                pixel, shadowBounds, ShadowColor);

            spriteBatch.Draw(
                pixel, panelBounds, panelColor);

            DrawBorder(
                spriteBatch,
                panelBounds,
                border,
                3);

            Rectangle innerBounds = panelBounds;
            innerBounds.Inflate(-8, -8);

            DrawBorder(
                spriteBatch,
                innerBounds,
                border * 0.55f,
                2);

            DrawCornerDecorations(
                spriteBatch,
                panelBounds,
                border);
        }

        // Titles and decorative elements.

        private void DrawTitle(
            SpriteBatch spriteBatch,
            Point screenSize,
            MenuDefinition menu)
        {
            Color color = GetTitleColor(menu.Title);

            float scale = 1f;

            switch (menu.Title)
            {
                case "A KNIGHT'S QUEST":
                    scale = 2f;
                    break;

                case "PAUSED":
                case "GAME OVER":
                case "RELIC FOUND!":
                    scale = 1.5f;
                    break;
            }

            Vector2 size = font.MeasureString(menu.Title);

            float titleTop = MenuLayout.TitleTop(
                screenSize, menu);

            float availableWidth = screenSize.X - 80f;

            bool hasStandardLayout =
                !menu.UsesAudioLayout &&
                !menu.UsesKeybindingsLayout &&
                menu.Buttons.Count > 0;

            Rectangle firstButton = Rectangle.Empty;

            if (hasStandardLayout)
            {
                firstButton = MenuLayout.ButtonBounds(
                    screenSize, 0, menu);

                float availableHeight =
                    firstButton.Top - titleTop - 12f;

                if (availableHeight > 0 && size.Y > 0)
                {
                    scale = Math.Min(
                        scale,
                        availableHeight / size.Y);
                }

                if (menu.Title == "PAUSED" ||
                    menu.Title == "GAME OVER" ||
                    menu.Title == "RELIC FOUND!")
                {
                    availableWidth = Math.Min(
                        availableWidth,
                        firstButton.Width + 70f);
                }
            }

            if (size.X > 0)
            {
                scale = Math.Min(
                    scale,
                    availableWidth / size.X);
            }

            Vector2 position = new Vector2(
                screenSize.X / 2f - size.X * scale / 2f,
                titleTop);

            DrawTextWithShadow(
                spriteBatch,
                menu.Title,
                position,
                color,
                scale);

            // Only draw decorations when there is enough space.
            if (hasStandardLayout &&
                menu.Title != "ACHIEVEMENTS")
            {
                int titleBottom =
                    (int)(position.Y + size.Y * scale);

                int gap = firstButton.Top - titleBottom;

                if (gap >= 24)
                {
                    DrawTitleDecoration(
                        spriteBatch,
                        screenSize,
                        titleBottom + gap / 2,
                        color);
                }
            }
        }

        private Color GetTitleColor(string title)
        {
            switch (title)
            {
                case "GAME OVER":
                    return DeathTitleColor;

                case "RELIC FOUND!":
                    return VictoryTitleColor;

                default:
                    return TitleColor;
            }
        }

        private void DrawTitleDecoration(
            SpriteBatch spriteBatch,
            Point screenSize,
            int y,
            Color color)
        {
            const int lineWidth = 125;
            const int centerGap = 15;

            int centerX = screenSize.X / 2;

            spriteBatch.Draw(
                pixel,
                new Rectangle(
                    centerX - centerGap - lineWidth,
                    y,
                    lineWidth,
                    2),
                color * 0.65f);

            spriteBatch.Draw(
                pixel,
                new Rectangle(
                    centerX + centerGap,
                    y,
                    lineWidth,
                    2),
                color * 0.65f);

            DrawDiamond(
                spriteBatch,
                centerX,
                y,
                color);
        }

        private void DrawDiamond(
            SpriteBatch spriteBatch,
            int centerX,
            int centerY,
            Color color)
        {
            for (int row = -3; row <= 3; row++)
            {
                int width = (4 - Math.Abs(row)) * 2;

                spriteBatch.Draw(
                    pixel,
                    new Rectangle(
                        centerX - width / 2,
                        centerY + row * 2,
                        width,
                        2),
                    color);
            }
        }

        // Draw small pixel ornaments in the panel corners.
        private void DrawCornerDecorations(
            SpriteBatch spriteBatch,
            Rectangle bounds,
            Color color)
        {
            const int size = 12;
            const int thickness = 3;

            int left = bounds.Left;
            int right = bounds.Right - size;
            int top = bounds.Top;
            int bottom = bounds.Bottom - size;

            spriteBatch.Draw(
                pixel,
                new Rectangle(left, top, size, thickness),
                color);

            spriteBatch.Draw(
                pixel,
                new Rectangle(left, top, thickness, size),
                color);

            spriteBatch.Draw(
                pixel,
                new Rectangle(right, top, size, thickness),
                color);

            spriteBatch.Draw(
                pixel,
                new Rectangle(
                    bounds.Right - thickness,
                    top,
                    thickness,
                    size),
                color);

            spriteBatch.Draw(
                pixel,
                new Rectangle(
                    left,
                    bounds.Bottom - thickness,
                    size,
                    thickness),
                color);

            spriteBatch.Draw(
                pixel,
                new Rectangle(left, bottom, thickness, size),
                color);

            spriteBatch.Draw(
                pixel,
                new Rectangle(
                    right,
                    bounds.Bottom - thickness,
                    size,
                    thickness),
                color);

            spriteBatch.Draw(
                pixel,
                new Rectangle(
                    bounds.Right - thickness,
                    bottom,
                    thickness,
                    size),
                color);
        }

        // Main menu pixel shield.

        private void DrawMainMenuEmblem(
            SpriteBatch spriteBatch,
            Point screenSize,
            MenuDefinition menu)
        {
            const int pixelSize = 6;

            string[] shield =
            {
                "GGGGGGGGGGG",
                "GDDDDDDDDDG",
                "GDLLLDLLLDG",
                "GDDDDWDDDDG",
                "GDDDDWDDDDG",
                "GDWWWWWWWDG",
                "GDDDDWDDDDG",
                "GDDDDWDDDDG",
                " GDDDWDDDG ",
                "  GDDWDDG  ",
                "   GDDDG   ",
                "    GDG    ",
                "     G     "
            };

            int width = shield[0].Length * pixelSize;
            int height = shield.Length * pixelSize;

            int startX = screenSize.X / 2 - width / 2;

            int startY = (int)MenuLayout.TitleTop(
                screenSize, menu) - height - 30;

            if (startY < 30)
                return;

            for (int row = 0; row < shield.Length; row++)
            {
                for (int col = 0; col < shield[row].Length; col++)
                {
                    char value = shield[row][col];

                    if (value == ' ')
                        continue;

                    Color color;

                    switch (value)
                    {
                        case 'G':
                            color = TitleColor;
                            break;

                        case 'W':
                            color = TextColor;
                            break;

                        case 'L':
                            color = ButtonHoverColor;
                            break;

                        default:
                            color = ButtonColor;
                            break;
                    }

                    spriteBatch.Draw(
                        pixel,
                        new Rectangle(
                            startX + col * pixelSize,
                            startY + row * pixelSize,
                            pixelSize,
                            pixelSize),
                        color);
                }
            }
        }

        // Button rendering.

        private void DrawButton(
            SpriteBatch spriteBatch,
            Rectangle bounds,
            string label,
            bool hovered,
            string menuTitle = "")
        {
            Color background = hovered
                ? ButtonHoverColor
                : ButtonColor;

            Color border = hovered
                ? HoverBorderColor
                : BorderColor;

            Color text = hovered
                ? HoverTextColor
                : TextColor;

            if (menuTitle == "GAME OVER")
            {
                background = hovered
                    ? DeathHoverColor
                    : DeathButtonColor;

                border = hovered
                    ? DeathTitleColor
                    : DeathBorderColor;
            }
            else if (menuTitle == "RELIC FOUND!")
            {
                background = hovered
                    ? VictoryHoverColor
                    : VictoryButtonColor;

                border = hovered
                    ? VictoryTitleColor
                    : BorderColor;
            }

            Rectangle shadowBounds = bounds;
            shadowBounds.Offset(
                ShadowOffset, ShadowOffset);

            spriteBatch.Draw(
                pixel, shadowBounds, ShadowColor);

            spriteBatch.Draw(
                pixel, bounds, background);

            DrawBorder(
                spriteBatch,
                bounds,
                border,
                BorderThickness);

            if (bounds.Width > 8 && bounds.Height > 8)
            {
                Rectangle innerBounds = bounds;
                innerBounds.Inflate(-4, -4);

                DrawBorder(
                    spriteBatch,
                    innerBounds,
                    border * 0.4f,
                    1);
            }

            // Scale long labels to fit their buttons.
            Vector2 size = font.MeasureString(label);

            float scale = 1f;

            if (size.X > 0 && size.Y > 0)
            {
                scale = Math.Min(
                    1f,
                    Math.Min(
                        (bounds.Width - 16f) / size.X,
                        (bounds.Height - 10f) / size.Y));
            }

            scale = Math.Max(0.1f, scale);

            Vector2 position = new Vector2(
                bounds.Center.X - size.X * scale / 2f,
                bounds.Center.Y - size.Y * scale / 2f);

            DrawTextWithShadow(
                spriteBatch,
                label,
                position,
                text,
                scale);

            if (hovered && bounds.Width >= 250)
            {
                DrawSelectionArrow(
                    spriteBatch, bounds, border);
            }
        }

        private void DrawSelectionArrow(
            SpriteBatch spriteBatch,
            Rectangle bounds,
            Color color)
        {
            const int pixelSize = 3;

            int x = bounds.X - 24;
            int y = bounds.Center.Y - pixelSize * 3;

            for (int row = 0; row < 7; row++)
            {
                int width = 4 - Math.Abs(row - 3);

                spriteBatch.Draw(
                    pixel,
                    new Rectangle(
                        x,
                        y + row * pixelSize,
                        width * pixelSize,
                        pixelSize),
                    color);
            }
        }

        private string GetButtonLabel(MenuButton button)
        {
            if (button.Action == MenuAction.ToggleMute)
            {
                return SoundManager.IsMuted
                    ? "MUTE: ON"
                    : "MUTE: OFF";
            }

            return button.Label;
        }

        // Audio settings.

        private void DrawAudioSettings(
            SpriteBatch spriteBatch,
            Point screenSize)
        {
            DrawVolumeRow(
                spriteBatch,
                screenSize,
                0,
                "MASTER VOLUME",
                SoundManager.MasterVolume);

            DrawVolumeRow(
                spriteBatch,
                screenSize,
                1,
                "SFX VOLUME",
                SoundManager.SfxVolume);
        }

        private void DrawVolumeRow(
            SpriteBatch spriteBatch,
            Point screenSize,
            int row,
            string label,
            float volume)
        {
            volume = MathHelper.Clamp(volume, 0f, 1f);

            int top = MenuLayout.AudioRowTop(
                screenSize, row);

            float centerX = screenSize.X / 2f;

            DrawCenteredText(
                spriteBatch,
                label,
                centerX,
                top - 35);

            int percentage = (int)Math.Round(
                volume * 100f);

            DrawCenteredText(
                spriteBatch,
                percentage + "%",
                centerX,
                top);

            Rectangle barBounds = MenuLayout.AudioVolumeBar(
                screenSize, row);

            spriteBatch.Draw(
                pixel,
                barBounds,
                BarBackground);

            Rectangle fillArea = barBounds;
            fillArea.Inflate(-2, -2);

            int fillWidth = (int)Math.Round(
                fillArea.Width * volume);

            if (fillWidth > 0 && fillArea.Height > 0)
            {
                Rectangle fillBounds = new Rectangle(
                    fillArea.X,
                    fillArea.Y,
                    fillWidth,
                    fillArea.Height);

                spriteBatch.Draw(
                    pixel,
                    fillBounds,
                    BarFillColor);
            }

            DrawBorder(
                spriteBatch,
                barBounds,
                BorderColor,
                1);
        }

        // Keybinding settings.

        private void DrawKeybindings(
            SpriteBatch spriteBatch,
            Point screenSize,
            MenuDefinition menu,
            int hoveredIndex)
        {
            for (int i = 0; i < menu.Buttons.Count; i++)
            {
                MenuButton button = menu.Buttons[i];

                Rectangle bounds = MenuLayout.ButtonBounds(
                    screenSize, i, menu);

                if (i < MenuLayout.KeybindingRowCount)
                {
                    Vector2 position =
                        MenuLayout.KeybindingLabelPosition(
                            screenSize, i);

                    Vector2 size =
                        font.MeasureString(button.Label);

                    float availableWidth =
                        bounds.Left - position.X - 35f;

                    float scale = 1f;

                    if (size.X > 0 && availableWidth > 0)
                    {
                        scale = Math.Min(
                            1f,
                            availableWidth / size.X);
                    }

                    position.Y -= size.Y * scale / 2f;

                    DrawTextWithShadow(
                        spriteBatch,
                        button.Label,
                        position,
                        TextColor,
                        scale);
                }

                DrawButton(
                    spriteBatch,
                    bounds,
                    GetBindingLabel(button),
                    i == hoveredIndex,
                    menu.Title);
            }
        }

        private string GetBindingLabel(MenuButton button)
        {
            switch (button.Action)
            {
                case MenuAction.RebindMoveUp:
                    return controls.MoveUpKey.ToString();

                case MenuAction.RebindMoveDown:
                    return controls.MoveDownKey.ToString();

                case MenuAction.RebindMoveLeft:
                    return controls.MoveLeftKey.ToString();

                case MenuAction.RebindMoveRight:
                    return controls.MoveRightKey.ToString();

                case MenuAction.RebindBomb:
                    return controls.BombKey.ToString();

                case MenuAction.RebindPause:
                    return controls.PauseKey.ToString();

                case MenuAction.RebindInventory:
                    return controls.InventoryKey.ToString();

                case MenuAction.RebindUseItem:
                    return controls.UseItemKey.ToString();

                case MenuAction.RebindAttack:
                    return controls.AttackButton + " Mouse";

                case MenuAction.RebindSecondary:
                    return controls.SecondaryButton + " Mouse";

                default:
                    return button.Label;
            }
        }

        public void DrawRebindingStatus(
            SpriteBatch spriteBatch,
            Point screenSize,
            KeybindingsController keybindings)
        {
            if (string.IsNullOrEmpty(keybindings.StatusMessage))
                return;

            Color statusColor = TextColor;

            if (keybindings.IsRebinding)
            {
                statusColor = HoverTextColor;
            }

            if (keybindings.StatusMessage.Contains(
                "ALREADY IN USE"))
            {
                statusColor = DeathTitleColor;
            }

            string message = keybindings.StatusMessage;

            Vector2 size = font.MeasureString(message);

            float scale = 1f;

            if (size.X > 0)
            {
                scale = Math.Min(
                    1f,
                    (screenSize.X - 60f) / size.X);
            }

            Vector2 position = new Vector2(
                screenSize.X / 2f - size.X * scale / 2f,
                screenSize.Y - 65);

            DrawTextWithShadow(
                spriteBatch,
                message,
                position,
                statusColor,
                scale);
        }

        // Shared drawing helpers.

        private void DrawBorder(
            SpriteBatch spriteBatch,
            Rectangle bounds,
            Color color,
            int thickness)
        {
            if (bounds.Width <= 0 ||
                bounds.Height <= 0 ||
                thickness <= 0)
                return;

            spriteBatch.Draw(
                pixel,
                new Rectangle(
                    bounds.X,
                    bounds.Y,
                    bounds.Width,
                    thickness),
                color);

            spriteBatch.Draw(
                pixel,
                new Rectangle(
                    bounds.X,
                    bounds.Bottom - thickness,
                    bounds.Width,
                    thickness),
                color);

            spriteBatch.Draw(
                pixel,
                new Rectangle(
                    bounds.X,
                    bounds.Y,
                    thickness,
                    bounds.Height),
                color);

            spriteBatch.Draw(
                pixel,
                new Rectangle(
                    bounds.Right - thickness,
                    bounds.Y,
                    thickness,
                    bounds.Height),
                color);
        }

        private void DrawTextWithShadow(
            SpriteBatch spriteBatch,
            string text,
            Vector2 position,
            Color color,
            float scale = 1f)
        {
            // Align text to whole pixels for sharper rendering.
            position.X = (float)Math.Round(position.X);
            position.Y = (float)Math.Round(position.Y);

            spriteBatch.DrawString(
                font,
                text,
                position + new Vector2(2, 2),
                ShadowColor,
                0f,
                Vector2.Zero,
                scale,
                SpriteEffects.None,
                0f);

            spriteBatch.DrawString(
                font,
                text,
                position,
                color,
                0f,
                Vector2.Zero,
                scale,
                SpriteEffects.None,
                0f);
        }

        private void DrawCenteredText(
            SpriteBatch spriteBatch,
            string text,
            float centerX,
            float top)
        {
            Vector2 size = font.MeasureString(text);

            Vector2 position = new Vector2(
                centerX - size.X / 2f,
                top);

            DrawTextWithShadow(
                spriteBatch,
                text,
                position,
                TextColor);
        }
    }
}
