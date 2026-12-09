using Microsoft.Xna.Framework.Input;

namespace _3902sprint0
{

    /// <summary>
    /// Controller class that handles keyboard input for player movement and actions. It implements the IController interface and provides methods to update the player's direction based on keyboard input and check the quit, die, revive, bomb and use-item keys.
    /// Which keys trigger each action comes from ControlBindings, so they can be changed at runtime.
    /// </summary>
    public class KeyboardController : IController
    {
        private readonly ControlBindings bindings;

        // stores the current direction of movement based on keyboard input.
        public Vector2 direction  { get; private set; }
        private KeyboardState currentState;
        private KeyboardState previousState;

        public KeyboardController() : this(new ControlBindings())
        {
        }

        public KeyboardController(ControlBindings bindings)
        {
            this.bindings = bindings;
        }

        // starts the proccess of exiting the game if the quit key is pressed
        public bool isQuit()
        {
            return Keyboard.GetState().IsKeyDown(bindings.QuitKey);
        }

        // starts the proccess of dying if the die key is pressed
        public bool die()
        {
            return Keyboard.GetState().IsKeyDown(bindings.DieKey);
        }

        public bool forceItem()
        {
            return Keyboard.GetState().IsKeyDown(bindings.ForceItemKey);
        }

        public bool revive()
        {
            return Keyboard.GetState().IsKeyDown(bindings.ReviveKey);
        }

        public string terrain()
        {
            return "null";
        }

        // true on the frame the use-item key is pressed; it uses the item selected on the inventory screen
        public bool UseItemPressed()
        {
            return WasPressed(bindings.UseItemKey);
        }

        public bool Bomb()
        {
            return WasPressed(bindings.BombKey);
        }

        /// <summary>
        /// Updates the controller's state based on keyboard input.
        /// </summary>
        public void update()
        {
            previousState = currentState;
            currentState = Keyboard.GetState();
            direction = Vector2.Zero;

            if (IsEitherDown(bindings.MoveUpKey, bindings.MoveUpAltKey))
                direction += new Vector2(0, -1);

            if (IsEitherDown(bindings.MoveDownKey, bindings.MoveDownAltKey))
                direction += new Vector2(0, 1);

            if (IsEitherDown(bindings.MoveLeftKey, bindings.MoveLeftAltKey))
                direction += new Vector2(-1, 0);

            if (IsEitherDown(bindings.MoveRightKey, bindings.MoveRightAltKey))
                direction += new Vector2(1, 0);

            // Normalize the direction vector to ensure consistent movement speed in all directions.
            if (direction != Vector2.Zero)
                direction.Normalize();
        }

        private bool IsEitherDown(Keys primary, Keys alternate)
        {
            return currentState.IsKeyDown(primary) || currentState.IsKeyDown(alternate);
        }

        // true only on the first frame the key is held
        private bool WasPressed(Keys key)
        {
            return currentState.IsKeyDown(key) && previousState.IsKeyUp(key);
        }
    }

}