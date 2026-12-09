
using System.Collections.Generic;

namespace _3902sprint0
{
    // Defines the content and layout of a menu screen.
    public class MenuDefinition
    {
        public string Title { get; }
        public IReadOnlyList<MenuButton> Buttons { get; }

        public bool HasOpaqueBackground { get; }
        public bool UsesAudioLayout { get; }
        public bool UsesKeybindingsLayout { get; }

        public MenuDefinition(
            string title,
            bool hasOpaqueBackground,
            params MenuButton[] buttons)
            : this(title, hasOpaqueBackground, false, false, buttons)
        {
        }

        public MenuDefinition(
            string title,
            bool hasOpaqueBackground,
            bool usesAudioLayout,
            params MenuButton[] buttons)
            : this(title, hasOpaqueBackground,
                  usesAudioLayout, false, buttons)
        {
        }

        public MenuDefinition(
            string title,
            bool hasOpaqueBackground,
            bool usesAudioLayout,
            bool usesKeybindingsLayout,
            params MenuButton[] buttons)
        {
            Title = title;
            HasOpaqueBackground = hasOpaqueBackground;
            UsesAudioLayout = usesAudioLayout;
            UsesKeybindingsLayout = usesKeybindingsLayout;
            Buttons = buttons;
        }
    }
}
