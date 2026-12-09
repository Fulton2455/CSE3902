
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    // Coordinates menu input, rendering and screen transitions.
    public class GameScreenManager
    {
        private readonly Point screenSize;
        private readonly AchievementManager achievements;
        private readonly AchievementsListRenderer achievementsList;

        private readonly MenuInput input;
        private readonly MenuController controller =
            new MenuController();

        private readonly MenuRenderer renderer;
        private readonly GameScreenFlow flow;
        private readonly KeybindingsController keybindings;

        public GameScreenState State => flow.Current;

        public bool IsPlaying =>
            flow.Current == GameScreenState.Playing;

        public bool IsInventoryOpen =>
            flow.Current == GameScreenState.Inventory;

        public bool IsWorldVisible =>
            !(GameMenus.TryGet(flow.Current, out MenuDefinition menu)
            && menu.HasOpaqueBackground);

        public GameScreenManager(
            IGameSession session,
            ControlBindings controls,
            SpriteFont font,
            Texture2D pixel,
            Point screenSize,
            AchievementManager achievements)
        {
            this.achievements = achievements;
            this.screenSize = screenSize;

            achievementsList =
                new AchievementsListRenderer(pixel, font);

            input = new MenuInput(controls);

            renderer = new MenuRenderer(
                pixel, font, controls);

            flow = new GameScreenFlow(session);

            keybindings = new KeybindingsController(controls);
        }

        public void Update()
        {
            input.Update();

            // Rebinding takes priority over normal menu input.
            if (keybindings.IsRebinding)
            {
                keybindings.Update();
                return;
            }

            // The pause key backs out of the inventory instead of pausing on top of it.
            if (input.PausePressed)
            {
                if (IsInventoryOpen)
                {
                    flow.ToggleInventory();
                }
                else
                {
                    flow.TogglePause();
                }

                return;
            }

            if (input.InventoryPressed)
            {
                flow.ToggleInventory();
                return;
            }

            if (!GameMenus.TryGet(
                flow.Current, out MenuDefinition menu))
            {
                return;
            }

            MenuAction action = controller.Update(
                menu,
                screenSize,
                input.Pointer,
                input.Clicked);

            // Handle audio settings actions.
            if (AudioSettingsController.TryApply(action))
            {
                return;
            }

            // Handle keybinding settings actions.
            if (flow.Current == GameScreenState.Keybindings)
            {
                if (keybindings.TryApply(action))
                {
                    return;
                }

                if (action == MenuAction.Back)
                {
                    keybindings.CancelRebinding();
                }
            }

            flow.Apply(action);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (!GameMenus.TryGet(
                flow.Current, out MenuDefinition menu))
            {
                return;
            }

            renderer.Draw(
                spriteBatch,
                screenSize,
                menu,
                controller.HoveredIndex);

            if (flow.Current == GameScreenState.Keybindings)
            {
                renderer.DrawRebindingStatus(
                    spriteBatch,
                    screenSize,
                    keybindings);
            }

            if (flow.Current == GameScreenState.Achievements)
            {
                achievementsList.Draw(
                    spriteBatch,
                    screenSize,
                    achievements);
            }
        }

        public void ShowDeathScreen()
        {
            flow.ShowDeathScreen();
        }

        public void ShowVictoryScreen()
        {
            flow.ShowVictoryScreen();
        }
    }
}
