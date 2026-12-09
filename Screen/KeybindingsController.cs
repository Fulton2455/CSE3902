
using Microsoft.Xna.Framework.Input;

namespace _3902sprint0
{
    // Handles runtime keyboard and mouse rebinding.
    public class KeybindingsController
    {
        private readonly ControlBindings controls;

        private KeyboardState previousKeyboard;
        private MouseState previousMouse;

        public MenuAction ActiveAction { get; private set; }
            = MenuAction.None;

        public bool IsRebinding =>
            ActiveAction != MenuAction.None;

        public string StatusMessage { get; private set; } = "";

        public KeybindingsController(ControlBindings controls)
        {
            this.controls = controls;
        }

        // Handle actions from the keybindings menu.
        public bool TryApply(MenuAction action)
        {
            switch (action)
            {
                case MenuAction.RebindMoveUp:
                case MenuAction.RebindMoveDown:
                case MenuAction.RebindMoveLeft:
                case MenuAction.RebindMoveRight:
                case MenuAction.RebindBomb:
                case MenuAction.RebindPause:
                case MenuAction.RebindInventory:
                case MenuAction.RebindUseItem:
                case MenuAction.RebindAttack:
                case MenuAction.RebindSecondary:
                    BeginRebinding(action);
                    return true;

                case MenuAction.ResetKeybindings:
                    controls.ResetToDefault();
                    CancelRebinding();
                    StatusMessage = "DEFAULTS RESTORED";
                    return true;

                default:
                    return false;
            }
        }

        private void BeginRebinding(MenuAction action)
        {
            ActiveAction = action;

            // Ignore the input that opened the binding button.
            previousKeyboard = Keyboard.GetState();
            previousMouse = Mouse.GetState();

            StatusMessage = IsMouseAction()
                ? "PRESS MOUSE BUTTON..."
                : "PRESS KEY...";
        }

        public void CancelRebinding()
        {
            ActiveAction = MenuAction.None;
            StatusMessage = "";
        }

        public void Update()
        {
            if (!IsRebinding)
                return;

            KeyboardState keyboard = Keyboard.GetState();
            MouseState mouse = Mouse.GetState();

            // Escape cancels the current binding operation.
            if (keyboard.IsKeyDown(Keys.Escape) &&
                previousKeyboard.IsKeyUp(Keys.Escape))
            {
                CancelRebinding();
                return;
            }

            if (IsMouseAction())
            {
                CaptureMouse(mouse);
            }
            else
            {
                CaptureKeyboard(keyboard);
            }

            previousKeyboard = keyboard;
            previousMouse = mouse;
        }

        private bool IsMouseAction()
        {
            return ActiveAction == MenuAction.RebindAttack ||
                   ActiveAction == MenuAction.RebindSecondary;
        }

        // Capture a newly pressed keyboard key.
        private void CaptureKeyboard(KeyboardState keyboard)
        {
            foreach (Keys key in keyboard.GetPressedKeys())
            {
                if (!previousKeyboard.IsKeyUp(key))
                    continue;

                if (HasKeyboardConflict(key))
                {
                    StatusMessage = "KEY ALREADY IN USE";
                    return;
                }

                ApplyKeyboardBinding(key);
                CompleteRebinding();
                return;
            }
        }

        private void ApplyKeyboardBinding(Keys key)
        {
            switch (ActiveAction)
            {
                case MenuAction.RebindMoveUp:
                    controls.MoveUpKey = key;
                    break;

                case MenuAction.RebindMoveDown:
                    controls.MoveDownKey = key;
                    break;

                case MenuAction.RebindMoveLeft:
                    controls.MoveLeftKey = key;
                    break;

                case MenuAction.RebindMoveRight:
                    controls.MoveRightKey = key;
                    break;

                case MenuAction.RebindBomb:
                    controls.BombKey = key;
                    break;

                case MenuAction.RebindPause:
                    controls.PauseKey = key;
                    break;

                case MenuAction.RebindInventory:
                    controls.InventoryKey = key;
                    break;

                case MenuAction.RebindUseItem:
                    controls.UseItemKey = key;
                    break;
            }
        }

        // Prevent different gameplay actions from sharing a key.
        private bool HasKeyboardConflict(Keys key)
        {
            if (ActiveAction != MenuAction.RebindMoveUp &&
                (key == controls.MoveUpKey ||
                 key == controls.MoveUpAltKey))
                return true;

            if (ActiveAction != MenuAction.RebindMoveDown &&
                (key == controls.MoveDownKey ||
                 key == controls.MoveDownAltKey))
                return true;

            if (ActiveAction != MenuAction.RebindMoveLeft &&
                (key == controls.MoveLeftKey ||
                 key == controls.MoveLeftAltKey))
                return true;

            if (ActiveAction != MenuAction.RebindMoveRight &&
                (key == controls.MoveRightKey ||
                 key == controls.MoveRightAltKey))
                return true;

            if (ActiveAction != MenuAction.RebindBomb &&
                key == controls.BombKey)
                return true;

            if (ActiveAction != MenuAction.RebindPause &&
                key == controls.PauseKey)
                return true;

            if (ActiveAction != MenuAction.RebindInventory &&
                key == controls.InventoryKey)
                return true;

            if (ActiveAction != MenuAction.RebindUseItem &&
                key == controls.UseItemKey)
                return true;

            // Reserve existing debug and inventory keys.
            if (key == controls.DieKey ||
                key == controls.ReviveKey ||
                key == controls.ForceItemKey ||
                key == controls.QuitKey ||
                key == controls.IceTerrainKey ||
                key == controls.SwampTerrainKey ||
                key == controls.StoneTerrainKey)
                return true;

            foreach (Keys itemKey in controls.ItemSlotKeys)
            {
                if (key == itemKey)
                    return true;
            }

            return false;
        }

        // Capture a newly pressed mouse button.
        private void CaptureMouse(MouseState mouse)
        {
            if (mouse.LeftButton == ButtonState.Pressed &&
                previousMouse.LeftButton == ButtonState.Released)
            {
                ApplyMouseBinding(MouseButton.Left);
            }
            else if (mouse.RightButton == ButtonState.Pressed &&
                     previousMouse.RightButton == ButtonState.Released)
            {
                ApplyMouseBinding(MouseButton.Right);
            }
            else if (mouse.MiddleButton == ButtonState.Pressed &&
                     previousMouse.MiddleButton == ButtonState.Released)
            {
                ApplyMouseBinding(MouseButton.Middle);
            }
        }

        private void ApplyMouseBinding(MouseButton button)
        {
            if (ActiveAction == MenuAction.RebindAttack)
            {
                if (button == controls.SecondaryButton)
                {
                    StatusMessage = "BUTTON ALREADY IN USE";
                    return;
                }

                controls.AttackButton = button;
            }
            else if (ActiveAction == MenuAction.RebindSecondary)
            {
                if (button == controls.AttackButton)
                {
                    StatusMessage = "BUTTON ALREADY IN USE";
                    return;
                }

                controls.SecondaryButton = button;
            }

            CompleteRebinding();
        }

        private void CompleteRebinding()
        {
            ActiveAction = MenuAction.None;
            StatusMessage = "BINDING UPDATED";
        }
    }
}
