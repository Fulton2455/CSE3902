
using Microsoft.Xna.Framework;

namespace _3902sprint0
{
    // Handles menu button selection and interaction.
    public class MenuController
    {
        public const int NoSelection = -1;

        public int HoveredIndex { get; private set; }
            = NoSelection;

        public MenuAction Update(
            MenuDefinition menu,
            Point screenSize,
            Point pointer,
            bool clicked)
        {
            HoveredIndex = FindButtonAt(
                menu, screenSize, pointer);

            if (HoveredIndex == NoSelection || !clicked)
            {
                return MenuAction.None;
            }

            return menu.Buttons[HoveredIndex].Action;
        }

        private static int FindButtonAt(
            MenuDefinition menu,
            Point screenSize,
            Point pointer)
        {
            for (int i = 0; i < menu.Buttons.Count; i++)
            {
                Rectangle bounds = MenuLayout.ButtonBounds(
                    screenSize, i, menu);

                if (bounds.Contains(pointer))
                {
                    return i;
                }
            }

            return NoSelection;
        }
    }
}
