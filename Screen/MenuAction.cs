namespace _3902sprint0
{
    public enum MenuAction
    {
        None,
        StartGame,
        OpenSettings,
        Back,
        Resume,
        Restart,
        MainMenu,
        OpenAchievements,
        Quit,

        // Audio settings.
        IncreaseMasterVolume,
        DecreaseMasterVolume,
        IncreaseSfxVolume,
        DecreaseSfxVolume,
        ToggleMute,
        ResetAudioSettings,

        // Keybinding settings.
        OpenKeybindings,
        RebindMoveUp,
        RebindMoveDown,
        RebindMoveLeft,
        RebindMoveRight,
        RebindBomb,
        RebindPause,
        RebindInventory,
        RebindUseItem,
        RebindAttack,
        RebindSecondary,
        ResetKeybindings
    }
}
