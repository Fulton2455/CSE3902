
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;

namespace _3902sprint0
{
    public static class SoundManager
    {
        private const float DefaultMasterVolume = 1.0f;
        private const float DefaultSfxVolume = 1.0f;

        // Current audio settings.
        public static float MasterVolume { get; private set; }
            = DefaultMasterVolume;

        public static float SfxVolume { get; private set; }
            = DefaultSfxVolume;

        public static bool IsMuted { get; private set; }

        // Sound effect references.
        private static SoundEffect swordSwing;
        private static SoundEffect fireballShoot;
        private static SoundEffect explosion;
        private static SoundEffect playerHurt;
        private static SoundEffect playerDeath;
        private static SoundEffect enemyHit;

        public static void LoadContent(ContentManager content)
        {
            swordSwing = content.Load<SoundEffect>(
                "sounds/SwordSwing");

            fireballShoot = content.Load<SoundEffect>(
                "sounds/FireballShoot");

            explosion = content.Load<SoundEffect>(
                "sounds/Explosion");

            playerHurt = content.Load<SoundEffect>(
                "sounds/PlayerHurt");

            playerDeath = content.Load<SoundEffect>(
                "sounds/PlayerDeath");

            enemyHit = content.Load<SoundEffect>(
                "sounds/EnemyHit");
        }

        // Keep volume values within the valid range.
        public static void SetMasterVolume(float volume)
        {
            MasterVolume = MathHelper.Clamp(volume, 0f, 1f);
        }

        public static void SetSfxVolume(float volume)
        {
            SfxVolume = MathHelper.Clamp(volume, 0f, 1f);
        }

        public static void SetMuted(bool muted)
        {
            IsMuted = muted;
        }

        public static void ToggleMute()
        {
            IsMuted = !IsMuted;
        }

        // Restore the original audio settings.
        public static void ResetVolumeSettings()
        {
            MasterVolume = DefaultMasterVolume;
            SfxVolume = DefaultSfxVolume;
            IsMuted = false;
        }

        // Apply the current volume settings to all sound effects.
        private static void PlaySound(SoundEffect sound)
        {
            if (sound == null || IsMuted)
            {
                return;
            }

            float volume = MasterVolume * SfxVolume;

            if (volume <= 0f)
            {
                return;
            }

            sound.Play(volume, 0f, 0f);
        }

        public static void PlaySwordSwing()
        {
            PlaySound(swordSwing);
        }

        public static void PlayFireballShoot()
        {
            PlaySound(fireballShoot);
        }

        public static void PlayExplosion()
        {
            PlaySound(explosion);
        }

        public static void PlayPlayerHurt()
        {
            PlaySound(playerHurt);
        }

        public static void PlayPlayerDeath()
        {
            PlaySound(playerDeath);
        }

        public static void PlayEnemyHit()
        {
            PlaySound(enemyHit);
        }

        // Play a preview sound when audio settings are changed.
        public static void PlayPreviewSound()
        {
            PlaySound(swordSwing);
        }
    }
}
