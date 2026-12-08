// Connor Fulton
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _3902sprint0
{
    // Plays animation clips from an enemy sprite sheet and draws the current frame.
    // It decides nothing about the enemy: the owner chooses what plays and reacts when it finishes.
    internal sealed class EnemySprite
    {
        private const float FrameSeconds = 0.1f;
        private const float HitFlashSeconds = 0.15f;

        private readonly Texture2D sheet;
        private readonly EnemySheetLayout layout;

        private int frame;
        private float frameTimer;
        private float hitFlashTimer;
        private float timedDuration;
        private float timedElapsed;

        public EnemyAnimation Current { get; private set; } = EnemyAnimation.Idle;

        /// <summary>True once a non-looping clip has reached its last frame.</summary>
        public bool IsFinished { get; private set; }

        /// <summary>True while a clip is stretched over a fixed duration (boss moves).</summary>
        public bool IsTimed { get; private set; }

        /// <summary>While true the clip holds its current frame (dormant statues).</summary>
        public bool Frozen { get; set; }

        public EnemySprite(Texture2D sheet, EnemySheetLayout layout)
        {
            this.sheet = sheet;
            this.layout = layout;
        }

        public void Play(EnemyAnimation animation)
        {
            if (Current == animation)
                return;

            Current = animation;
            frame = 0;
            frameTimer = 0f;
            IsFinished = false;
        }

        // Plays a clip stretched to 'duration' seconds.
        public void PlayFor(EnemyAnimation animation, float duration)
        {
            Play(animation);
            IsTimed = true;
            timedDuration = Math.Max(duration, 0.01f);
            timedElapsed = 0f;
            frame = 0;
            IsFinished = false;
        }

        public void EndTimed()
        {
            IsTimed = false;
        }

        public void FlashHit()
        {
            hitFlashTimer = HitFlashSeconds;
        }

        public void Update(GameTime gameTime)
        {
            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            hitFlashTimer = Math.Max(0f, hitFlashTimer - elapsed);

            if (Frozen)
                return;

            ClipLayout clip = layout.Clip(Current);

            if (IsTimed)
            {
                timedElapsed += elapsed;
                int timedFrame = (int)(timedElapsed / timedDuration * clip.FrameCount);
                frame = Math.Min(timedFrame, clip.FrameCount - 1);
                return;
            }

            frameTimer += elapsed;
            if (frameTimer < FrameSeconds)
                return;

            frameTimer -= FrameSeconds;
            NextFrame(clip);
        }

        public void Draw(SpriteBatch spriteBatch, Rectangle destination, Direction direction, bool enraged, Color tint)
        {
            Color color = hitFlashTimer > 0f ? Color.Red : tint;
            spriteBatch.Draw(sheet, destination, SourceRectangle(direction, enraged), color);
        }

        private void NextFrame(ClipLayout clip)
        {
            frame++;
            if (frame < clip.FrameCount)
                return;

            if (clip.Loops)
            {
                frame = 0;
                return;
            }

            frame = clip.FrameCount - 1;
            IsFinished = true;
        }

        private Rectangle SourceRectangle(Direction direction, bool enraged)
        {
            ClipLayout clip = layout.Clip(Current);
            int row = clip.IsDirectional ? layout.DirectionRow(direction) : clip.Row;
            if (enraged)
                row += layout.EnragedRows;

            int size = layout.FrameSize;
            return new Rectangle((clip.StartColumn + frame) * size, row * size, size, size);
        }
    }
}