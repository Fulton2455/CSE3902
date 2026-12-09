namespace _3902sprint0
{
    // Handles audio settings and provides sound feedback.
    public static class AudioSettingsController
    {
        private const float VolumeStep = 0.1f;

        public static bool TryApply(MenuAction action)
        {
            switch (action)
            {
                case MenuAction.IncreaseMasterVolume:
                    SoundManager.SetMasterVolume(
                        SoundManager.MasterVolume + VolumeStep);
                    break;

                case MenuAction.DecreaseMasterVolume:
                    SoundManager.SetMasterVolume(
                        SoundManager.MasterVolume - VolumeStep);
                    break;

                case MenuAction.IncreaseSfxVolume:
                    SoundManager.SetSfxVolume(
                        SoundManager.SfxVolume + VolumeStep);
                    break;

                case MenuAction.DecreaseSfxVolume:
                    SoundManager.SetSfxVolume(
                        SoundManager.SfxVolume - VolumeStep);
                    break;

                case MenuAction.ToggleMute:
                    SoundManager.ToggleMute();
                    break;

                case MenuAction.ResetAudioSettings:
                    SoundManager.ResetVolumeSettings();
                    break;

                default:
                    return false;
            }

            // Preview the sound using the updated volume.
            SoundManager.PlayPreviewSound();

            return true;
        }
    }
}

