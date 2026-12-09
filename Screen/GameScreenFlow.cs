
namespace _3902sprint0
{
    // Manages screen transitions.
    public class GameScreenFlow
    {
        private readonly IGameSession session;

        private GameScreenState screenBeforeSettings =
            GameScreenState.Start;

        public GameScreenState Current { get; private set; }
            = GameScreenState.Start;

        public GameScreenFlow(IGameSession session)
        {
            this.session = session;
        }

        public void Apply(MenuAction action)
        {
            switch (action)
            {
                case MenuAction.StartGame:
                case MenuAction.Restart:
                    session.StartNewGame();
                    Current = GameScreenState.Playing;
                    break;

                case MenuAction.Resume:
                    Current = GameScreenState.Playing;
                    break;

                case MenuAction.OpenSettings:
                    screenBeforeSettings = Current;
                    Current = GameScreenState.Settings;
                    break;

                case MenuAction.OpenKeybindings:
                    if (Current == GameScreenState.Settings)
                    {
                        Current = GameScreenState.Keybindings;
                    }
                    break;

                case MenuAction.OpenAchievements:
                    screenBeforeSettings = Current;
                    Current = GameScreenState.Achievements;
                    break;

                case MenuAction.Back:
                    ReturnToPreviousScreen();
                    break;

                case MenuAction.MainMenu:
                    Current = GameScreenState.Start;
                    break;

                case MenuAction.Quit:
                    session.QuitGame();
                    break;
            }
        }

        // Keybindings returns to Settings instead of the main menu.
        private void ReturnToPreviousScreen()
        {
            if (Current == GameScreenState.Keybindings)
            {
                Current = GameScreenState.Settings;
            }
            else
            {
                Current = screenBeforeSettings;
            }
        }

        public void TogglePause()
        {
            if (Current == GameScreenState.Playing)
            {
                Current = GameScreenState.Paused;
            }
            else if (Current == GameScreenState.Paused)
            {
                Current = GameScreenState.Playing;
            }
        }

        // Opens the inventory screen from gameplay, or closes it back to gameplay.
        public void ToggleInventory()
        {
            if (Current == GameScreenState.Playing)
            {
                Current = GameScreenState.Inventory;
            }
            else if (Current == GameScreenState.Inventory)
            {
                Current = GameScreenState.Playing;
            }
        }

        public void ShowDeathScreen()
        {
            ShowEndScreen(GameScreenState.Death);
        }

        public void ShowVictoryScreen()
        {
            ShowEndScreen(GameScreenState.Victory);
        }

        private void ShowEndScreen(GameScreenState endScreen)
        {
            if (Current == GameScreenState.Playing)
            {
                Current = endScreen;
            }
        }
    }
}
