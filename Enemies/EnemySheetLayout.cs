// Connor Fulton
using System.Collections.Generic;

namespace _3902sprint0
{
    // Where one animation sits on the sheet.
    internal readonly struct ClipLayout
    {
        public int StartColumn { get; }
        public int FrameCount { get; }
        public bool Loops { get; }
        public bool IsDirectional { get; }
        public int Row { get; }              // used only when not directional

        public ClipLayout(int startColumn, int frameCount, bool loops, bool isDirectional, int row)
        {
            StartColumn = startColumn;
            FrameCount = frameCount;
            Loops = loops;
            IsDirectional = isDirectional;
            Row = row;
        }

        public static ClipLayout Directional(int startColumn, int frameCount, bool loops)
            => new ClipLayout(startColumn, frameCount, loops, true, 0);

        public static ClipLayout OnRow(int row, int startColumn, int frameCount, bool loops)
            => new ClipLayout(startColumn, frameCount, loops, false, row);
    }

    // The layout of an enemy sprite sheet: frame size, enraged rows, and every clip's position.
    internal sealed class EnemySheetLayout
    {
        private const int StandardFrameSize = 64;
        private const int BossFrameSize = 128;
        private const int EnragedRowOffset = 10;

        private static readonly Dictionary<EnemyAnimation, ClipLayout> clips = new Dictionary<EnemyAnimation, ClipLayout>
        {
            [EnemyAnimation.Walk]      = ClipLayout.Directional(0, 8, true),
            [EnemyAnimation.Idle]      = ClipLayout.OnRow(9, 0, 8, true),
            [EnemyAnimation.Attack]    = ClipLayout.Directional(8, 3, false),
            [EnemyAnimation.Death]     = ClipLayout.OnRow(8, 0, 8, false),
            [EnemyAnimation.Telegraph] = ClipLayout.Directional(11, 4, false),
            [EnemyAnimation.Leap]      = ClipLayout.Directional(15, 4, false),
            [EnemyAnimation.Spit]      = ClipLayout.Directional(19, 4, false),
            [EnemyAnimation.Summon]    = ClipLayout.Directional(23, 4, false),
            [EnemyAnimation.Recover]   = ClipLayout.Directional(27, 4, false)
        };

        private static readonly EnemySheetLayout Standard = new EnemySheetLayout(StandardFrameSize);
        private static readonly EnemySheetLayout Boss = new EnemySheetLayout(BossFrameSize);

        public int FrameSize { get; }
        public int EnragedRows => EnragedRowOffset;

        private EnemySheetLayout(int frameSize)
        {
            FrameSize = frameSize;
        }

        public static EnemySheetLayout For(EnemyType type)
        {
            bool isBoss = type == EnemyType.ToadBoss || type == EnemyType.StoneBoss;
            return isBoss ? Boss : Standard;
        }

        public ClipLayout Clip(EnemyAnimation animation) => clips[animation];

        // Sheet rows for the eight facings.
        public int DirectionRow(Direction direction)
        {
            switch (direction)
            {
                case Direction.Up: return 4;
                case Direction.UpRight: return 3;
                case Direction.Right: return 2;
                case Direction.DownRight: return 1;
                case Direction.Down: return 0;
                case Direction.DownLeft: return 7;
                case Direction.Left: return 6;
                case Direction.UpLeft: return 5;
                default: return 0;
            }
        }
    }
}