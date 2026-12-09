// Connor Fulton
using Microsoft.Xna.Framework.Input;

namespace _3902sprint0
{
    // Mouse buttons that can be bound to an action.
    public enum MouseButton
    {
        Left,
        Right,
        Middle
    }

    // Stores configurable keyboard and mouse bindings.
    public class ControlBindings
    {
        // General and testing controls.
        public Keys PauseKey { get; set; } = Keys.Escape;
        public Keys DieKey { get; set; } = Keys.K;
        public Keys ReviveKey { get; set; } = Keys.Q;
        public Keys ForceItemKey { get; set; } = Keys.G;
        public Keys QuitKey { get; set; } = Keys.Escape;

        // Movement controls.
        public Keys MoveUpKey { get; set; } = Keys.W;
        public Keys MoveUpAltKey { get; set; } = Keys.Up;

        public Keys MoveDownKey { get; set; } = Keys.S;
        public Keys MoveDownAltKey { get; set; } = Keys.Down;

        public Keys MoveLeftKey { get; set; } = Keys.A;
        public Keys MoveLeftAltKey { get; set; } = Keys.Left;

        public Keys MoveRightKey { get; set; } = Keys.D;
        public Keys MoveRightAltKey { get; set; } = Keys.Right;

        // Terrain debug controls.
        public Keys IceTerrainKey { get; set; } = Keys.I;
        public Keys SwampTerrainKey { get; set; } = Keys.F;
        public Keys StoneTerrainKey { get; set; } = Keys.T;

        // Gameplay controls.
        public Keys BombKey { get; set; } = Keys.B;
        public Keys UseItemKey { get; set; } = Keys.Space;
        public Keys InventoryKey { get; set; } = Keys.Tab;

        // Jump the inventory screen's cursor to slots 1-8.
        public Keys[] ItemSlotKeys { get; } =
        {
            Keys.D1, Keys.D2, Keys.D3, Keys.D4,
            Keys.D5, Keys.D6, Keys.D7, Keys.D8
        };

        // Mouse controls.
        public MouseButton AttackButton { get; set; }
            = MouseButton.Left;

        public MouseButton SecondaryButton { get; set; }
            = MouseButton.Right;

        // Restore defaults without replacing the shared instance.
        public void ResetToDefault()
        {
            PauseKey = Keys.Escape;
            DieKey = Keys.K;
            ReviveKey = Keys.Q;
            ForceItemKey = Keys.G;
            QuitKey = Keys.Escape;

            MoveUpKey = Keys.W;
            MoveUpAltKey = Keys.Up;

            MoveDownKey = Keys.S;
            MoveDownAltKey = Keys.Down;

            MoveLeftKey = Keys.A;
            MoveLeftAltKey = Keys.Left;

            MoveRightKey = Keys.D;
            MoveRightAltKey = Keys.Right;

            IceTerrainKey = Keys.I;
            SwampTerrainKey = Keys.F;
            StoneTerrainKey = Keys.T;

            BombKey = Keys.B;
            UseItemKey = Keys.Space;
            InventoryKey = Keys.Tab;

            Keys[] defaultItemKeys =
            {
                Keys.D1, Keys.D2, Keys.D3, Keys.D4,
                Keys.D5, Keys.D6, Keys.D7, Keys.D8
            };

            for (int i = 0; i < ItemSlotKeys.Length; i++)
            {
                ItemSlotKeys[i] = defaultItemKeys[i];
            }

            AttackButton = MouseButton.Left;
            SecondaryButton = MouseButton.Right;
        }
    }
}
