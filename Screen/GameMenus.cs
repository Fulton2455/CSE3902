
using System.Collections.Generic;

namespace _3902sprint0
{
    // Defines the menu and available actions for each screen.
    public static class GameMenus
    {
        private static readonly Dictionary<GameScreenState, MenuDefinition> menus =
            new Dictionary<GameScreenState, MenuDefinition>
            {
                [GameScreenState.Start] = new MenuDefinition(
                    "A KNIGHT'S QUEST", true,
                    new MenuButton("START", MenuAction.StartGame),
                    new MenuButton("SETTINGS", MenuAction.OpenSettings),
                    new MenuButton("QUIT", MenuAction.Quit),
                    new MenuButton("ACHIEVEMENTS", MenuAction.OpenAchievements)),

                [GameScreenState.Achievements] = new MenuDefinition(
                    "ACHIEVEMENTS", true,
                    new MenuButton("BACK", MenuAction.Back)),



                [GameScreenState.Settings] = new MenuDefinition(
                    "SETTINGS", true, true,

                    new MenuButton("+",
                        MenuAction.IncreaseMasterVolume),

                    new MenuButton("-",
                        MenuAction.DecreaseMasterVolume),

                    new MenuButton("+",
                        MenuAction.IncreaseSfxVolume),

                    new MenuButton("-",
                        MenuAction.DecreaseSfxVolume),

                    new MenuButton("MUTE",
                        MenuAction.ToggleMute),

                    new MenuButton("RESET AUDIO",
                        MenuAction.ResetAudioSettings),

                    new MenuButton("KEYBINDINGS",
                        MenuAction.OpenKeybindings),

                    new MenuButton("BACK",
                        MenuAction.Back)),

                [GameScreenState.Paused] = new MenuDefinition(
                    "PAUSED", false,
                    new MenuButton("RESUME", MenuAction.Resume),
                    new MenuButton("RESTART", MenuAction.Restart),
                    new MenuButton("SETTINGS", MenuAction.OpenSettings),
                    new MenuButton("MAIN MENU", MenuAction.MainMenu)),

                [GameScreenState.Death] = new MenuDefinition(
                    "GAME OVER", false,
                    new MenuButton("RESTART", MenuAction.Restart),
                    new MenuButton("MAIN MENU", MenuAction.MainMenu)),

                [GameScreenState.Victory] = new MenuDefinition(
                    "RELIC FOUND!", false,
                    new MenuButton("PLAY AGAIN", MenuAction.Restart),
                    new MenuButton("MAIN MENU", MenuAction.MainMenu)),

                [GameScreenState.Keybindings] = new MenuDefinition(
                    "KEYBINDINGS", true, false, true,

                    new MenuButton("MOVE UP",
                        MenuAction.RebindMoveUp),

                    new MenuButton("MOVE DOWN",
                        MenuAction.RebindMoveDown),

                    new MenuButton("MOVE LEFT",
                        MenuAction.RebindMoveLeft),

                    new MenuButton("MOVE RIGHT",
                        MenuAction.RebindMoveRight),

                    new MenuButton("BOMB",
                        MenuAction.RebindBomb),

                    new MenuButton("PAUSE",
                        MenuAction.RebindPause),

                    new MenuButton("INVENTORY",
                        MenuAction.RebindInventory),

                    new MenuButton("USE ITEM",
                        MenuAction.RebindUseItem),

                    new MenuButton("ATTACK",
                        MenuAction.RebindAttack),

                    new MenuButton("INTERACT",
                        MenuAction.RebindSecondary),

                    new MenuButton("RESET KEYBINDINGS",
                        MenuAction.ResetKeybindings),

                    new MenuButton("BACK",
                        MenuAction.Back)),

            };

        // Returns false for screens without a menu.
        public static bool TryGet(
            GameScreenState state, out MenuDefinition menu)
        {
            return menus.TryGetValue(state, out menu);
        }
    }
}
