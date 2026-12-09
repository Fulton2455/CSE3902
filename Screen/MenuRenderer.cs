
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    // Draws menu backgrounds, titles, buttons and audio settings.
    public class MenuRenderer
    {
        private static readonly Color OpaqueBackground =
            Color.Black;

        private static readonly Color OverlayBackground =
            Color.Black * 0.75f;

        private static readonly Color ButtonColor =
            Color.Gray;

        private static readonly Color ButtonHoverColor =
            Color.DarkGray;

        private static readonly Color TextColor =
            Color.White;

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
            Color background = menu.HasOpaqueBackground
                ? OpaqueBackground
                : OverlayBackground;

            spriteBatch.Draw(
                pixel,
                new Rectangle(0, 0, screenSize.X, screenSize.Y),
                background);

            DrawTitle(spriteBatch, screenSize, menu);

            if (menu.UsesAudioLayout)
            {
                DrawAudioSettings(spriteBatch, screenSize);
            }

            if (menu.UsesKeybindingsLayout)
            {
                DrawKeybindings(
                    spriteBatch, screenSize, menu, hoveredIndex);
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
                    i == hoveredIndex);
            }
        }


        private void DrawTitle(
            SpriteBatch spriteBatch,
            Point screenSize,
            MenuDefinition menu)
        {
            DrawCenteredText(
                spriteBatch,
                menu.Title,
                screenSize.X / 2f,
                MenuLayout.TitleTop(screenSize, menu));
        }

        private void DrawButton(
            SpriteBatch spriteBatch,
            Rectangle bounds,
            string label,
            bool hovered)
        {
            spriteBatch.Draw(
                pixel,
                bounds,
                hovered ? ButtonHoverColor : ButtonColor);

            Vector2 size = font.MeasureString(label);

            Vector2 position = new Vector2(
                bounds.Center.X - size.X / 2f,
                bounds.Center.Y - size.Y / 2f);

            spriteBatch.DrawString(
                font, label, position, TextColor);
        }

        // Display the current mute state.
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

        // Draw a volume label, percentage and progress bar.
        private void DrawVolumeRow(
            SpriteBatch spriteBatch,
            Point screenSize,
            int row,
            string label,
            float volume)
        {
            int top = MenuLayout.AudioRowTop(
                screenSize, row);

            float centerX = screenSize.X / 2f;

            DrawCenteredText(
                spriteBatch,
                label,
                centerX,
                top - 35);

            int percentage = (int)System.Math.Round(
                volume * 100f);

            DrawCenteredText(
                spriteBatch,
                percentage + "%",
                centerX,
                top);

            Rectangle barBounds = MenuLayout.AudioVolumeBar(
                screenSize, row);

            spriteBatch.Draw(
                pixel, barBounds, Color.DarkGray);

            int fillWidth = (int)System.Math.Round(
                barBounds.Width * volume);

            if (fillWidth > 0)
            {
                Rectangle fillBounds = new Rectangle(
                    barBounds.X,
                    barBounds.Y,
                    fillWidth,
                    barBounds.Height);

                spriteBatch.Draw(
                    pixel, fillBounds, Color.White);
            }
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

            spriteBatch.DrawString(
                font, text, position, TextColor);
        }


        // Draw action names and their current bindings.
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

                if (i < 8)
                {
                    Vector2 position =
                        MenuLayout.KeybindingLabelPosition(
                            screenSize, i);

                    position.Y -= font.MeasureString(
                        button.Label).Y / 2f;

                    spriteBatch.DrawString(
                        font, button.Label, position, TextColor);
                }

                DrawButton(
                    spriteBatch,
                    bounds,
                    GetBindingLabel(button),
                    i == hoveredIndex);
            }
        }

        // Read the current binding from the shared settings.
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

                case MenuAction.RebindAttack:
                    return controls.AttackButton + " Mouse";

                case MenuAction.RebindSecondary:
                    return controls.SecondaryButton + " Mouse";

                default:
                    return button.Label;
            }
        }

        // Draw feedback while the player changes a binding.
        public void DrawRebindingStatus(
            SpriteBatch spriteBatch,
            Point screenSize,
            KeybindingsController keybindings)
        {
            if (string.IsNullOrEmpty(keybindings.StatusMessage))
                return;

            Color statusColor = Color.White;

            if (keybindings.IsRebinding)
            {
                statusColor = Color.Yellow;
            }

            if (keybindings.StatusMessage.Contains("ALREADY IN USE"))
            {
                statusColor = Color.Red;
            }

            string message = keybindings.StatusMessage;

            Vector2 size = font.MeasureString(message);

            Vector2 position = new Vector2(
                screenSize.X / 2f - size.X / 2f,
                screenSize.Y - 65);

            spriteBatch.DrawString(
                font,
                message,
                position,
                statusColor);
        }

    }
}
