// Erik Zhang
using System;

namespace _3902sprint0
{
    /// <summary>
    /// The inventory screen, opened with the inventory key like the item subscreen
    /// in Zelda. Gameplay is frozen while it is open. It slides down from the top,
    /// and the move keys, the number keys or a mouse click choose the item that the
    /// use-item key activates during play.
    /// </summary>
    public class InventoryScreen
    {
        private const float SlideSeconds = 0.25f;

        private readonly Inventory inventory;
        private readonly ControlBindings controls;
        private readonly InventoryScreenRenderer renderer;

        private KeyboardState previousKeyboard;
        private MouseState previousMouse;
        private float slideTimer;

        public InventoryScreen(Inventory inventory, ControlBindings controls, InventoryScreenRenderer renderer)
        {
            this.inventory = inventory;
            this.controls = controls;
            this.renderer = renderer;
        }

        // Called each time the screen opens: restart the slide and ignore keys that are already held.
        public void Open()
        {
            slideTimer = 0f;
            previousKeyboard = Keyboard.GetState();
            previousMouse = Mouse.GetState();
        }

        public void Update(GameTime gameTime)
        {
            slideTimer = Math.Min(
                SlideSeconds,
                slideTimer + (float)gameTime.ElapsedGameTime.TotalSeconds);

            KeyboardState keyboard = Keyboard.GetState();
            MouseState mouse = Mouse.GetState();

            MoveCursor(keyboard);
            SelectNumberedSlot(keyboard);
            SelectClickedSlot(mouse);

            previousKeyboard = keyboard;
            previousMouse = mouse;
        }

        public void Draw(SpriteBatch spriteBatch, GameTime gameTime, MapHUD map, int level)
        {
            renderer.Draw(spriteBatch, gameTime, SlideOffset, map, level);
        }

        // How far above its resting place the screen is drawn. Starts one screen
        // height up and eases to 0 as the slide finishes.
        private int SlideOffset
        {
            get
            {
                float remaining = 1f - slideTimer / SlideSeconds;
                return -(int)(remaining * remaining * ScreenScaler.VirtualHeight);
            }
        }

        private void MoveCursor(KeyboardState keyboard)
        {
            int step = 0;

            if (WasPressed(keyboard, controls.MoveLeftKey, controls.MoveLeftAltKey))
                step = -1;
            else if (WasPressed(keyboard, controls.MoveRightKey, controls.MoveRightAltKey))
                step = 1;
            else if (WasPressed(keyboard, controls.MoveUpKey, controls.MoveUpAltKey))
                step = -InventoryScreenLayout.Columns;
            else if (WasPressed(keyboard, controls.MoveDownKey, controls.MoveDownAltKey))
                step = InventoryScreenLayout.Columns;

            // Select ignores empty slots, so the cursor always stays on an item.
            if (step != 0)
                inventory.Select(inventory.SelectedIndex + step);
        }

        private void SelectNumberedSlot(KeyboardState keyboard)
        {
            for (int slot = 0; slot < controls.ItemSlotKeys.Length; slot++)
            {
                if (WasPressed(keyboard, controls.ItemSlotKeys[slot]))
                    inventory.Select(slot);
            }
        }

        private void SelectClickedSlot(MouseState mouse)
        {
            bool clicked = mouse.LeftButton == ButtonState.Pressed
                && previousMouse.LeftButton == ButtonState.Released;

            if (!clicked)
                return;

            // Undo the slide so the click lines up with the open-screen layout.
            Vector2 pointer = ScreenScaler.ToVirtual(mouse.X, mouse.Y);
            Point point = new Point((int)pointer.X, (int)pointer.Y - SlideOffset);

            inventory.Select(InventoryScreenLayout.SlotAt(point));
        }

        private bool WasPressed(KeyboardState keyboard, Keys primary, Keys alternate)
        {
            return WasPressed(keyboard, primary) || WasPressed(keyboard, alternate);
        }

        private bool WasPressed(KeyboardState keyboard, Keys key)
        {
            return keyboard.IsKeyDown(key) && previousKeyboard.IsKeyUp(key);
        }
    }
}
