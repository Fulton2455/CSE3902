
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    // Defines shared menu drawing and interaction positions.
    public static class MenuLayout
    {
        // Standard menu layout.
        private const int ButtonWidth = 320;
        private const int ButtonHeight = 70;
        private const int ButtonSpacing = 20;
        private const int ButtonBlockOffsetY = 70;
        private const int TitleOffsetAboveCenter = 180;

        // Audio settings layout.
        private const int AudioButtonSize = 60;
        private const int AudioRowSpacing = 110;
        private const int AudioControlWidth = 320;
        private const int AudioActionHeight = 45;
        private const int AudioActionSpacing = 10;

        // Keybindings layout.
        // Number of rebindable actions listed above the Reset and Back buttons.
        public const int KeybindingRowCount = 10;
        private const int KeybindingWidth = 420;
        private const int KeybindingButtonWidth = 200;
        private const int KeybindingRowHeight = 40;
        private const int KeybindingRowSpacing = 8;

        // Standard menu button positions.
        public static Rectangle ButtonBounds(
            Point screenSize, int index, int count)
        {
            int totalHeight =
                count * ButtonHeight +
                (count - 1) * ButtonSpacing;

            int x = screenSize.X / 2 - ButtonWidth / 2;

            int y = screenSize.Y / 2 - totalHeight / 2
                + index * (ButtonHeight + ButtonSpacing)
                + ButtonBlockOffsetY;

            return new Rectangle(
                x, y, ButtonWidth, ButtonHeight);
        }

        // Select the appropriate layout for each menu.
        public static Rectangle ButtonBounds(
            Point screenSize, int index, MenuDefinition menu)
        {
            if (menu.UsesAudioLayout)
            {
                return AudioButtonBounds(screenSize, index);
            }

            if (menu.UsesKeybindingsLayout)
            {
                return KeybindingButtonBounds(screenSize, index);
            }

            return ButtonBounds(
                screenSize, index, menu.Buttons.Count);
        }

        // Standard menu title position.
        public static float TitleTop(Point screenSize)
        {
            return screenSize.Y / 2f
                - TitleOffsetAboveCenter;
        }

        // Select the title position for each layout.
        public static float TitleTop(
            Point screenSize, MenuDefinition menu)
        {
            if (menu.UsesAudioLayout)
            {
                return AudioContentTop(screenSize) - 75;
            }

            if (menu.UsesKeybindingsLayout)
            {
                return KeybindingContentTop(screenSize) - 60;
            }

            return TitleTop(screenSize);
        }

        // Audio settings layout.

        private static int AudioContentTop(Point screenSize)
        {
            return screenSize.Y / 2 - 210;
        }

        public static Rectangle AudioButtonBounds(
            Point screenSize, int index)
        {
            int centerX = screenSize.X / 2;

            int left = centerX - AudioControlWidth / 2;

            int right = centerX + AudioControlWidth / 2
                - AudioButtonSize;

            int top = AudioContentTop(screenSize);

            switch (index)
            {
                case 0:
                    return new Rectangle(
                        right, top,
                        AudioButtonSize, AudioButtonSize);

                case 1:
                    return new Rectangle(
                        left, top,
                        AudioButtonSize, AudioButtonSize);

                case 2:
                    return new Rectangle(
                        right, top + AudioRowSpacing,
                        AudioButtonSize, AudioButtonSize);

                case 3:
                    return new Rectangle(
                        left, top + AudioRowSpacing,
                        AudioButtonSize, AudioButtonSize);

                default:
                    int y = top + AudioRowSpacing * 2
                        + (index - 4)
                        * (AudioActionHeight + AudioActionSpacing);

                    return new Rectangle(
                        left, y,
                        AudioControlWidth, AudioActionHeight);
            }
        }

        public static int AudioRowTop(
            Point screenSize, int row)
        {
            return AudioContentTop(screenSize)
                + row * AudioRowSpacing;
        }

        public static Rectangle AudioVolumeBar(
            Point screenSize, int row)
        {
            const int BarWidth = 160;
            const int BarHeight = 10;

            int x = screenSize.X / 2 - BarWidth / 2;

            int y = AudioRowTop(screenSize, row) + 42;

            return new Rectangle(
                x, y, BarWidth, BarHeight);
        }

        // Keybindings layout.
        private static int KeybindingContentTop(Point screenSize)
        {
            return screenSize.Y / 2 - 240;
        }

        // Defines the clickable area for each binding.
        public static Rectangle KeybindingButtonBounds(
            Point screenSize, int index)
        {
            int left = screenSize.X / 2
                - KeybindingWidth / 2;

            int top = KeybindingContentTop(screenSize);

            int y = top + index *
                (KeybindingRowHeight + KeybindingRowSpacing);

            // Individual keybinding buttons.
            if (index < KeybindingRowCount)
            {
                return new Rectangle(
                    left + KeybindingWidth - KeybindingButtonWidth,
                    y,
                    KeybindingButtonWidth,
                    KeybindingRowHeight);
            }

            // Reset and Back buttons.
            return new Rectangle(
                left,
                y + 10,
                KeybindingWidth,
                KeybindingRowHeight);
        }

        // Position of the action label beside its button.
        public static Vector2 KeybindingLabelPosition(
            Point screenSize, int index)
        {
            Rectangle bounds = KeybindingButtonBounds(
                screenSize, index);

            return new Vector2(
                screenSize.X / 2 - KeybindingWidth / 2,
                bounds.Center.Y);
        }
    }
}
