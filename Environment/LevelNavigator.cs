using _3902sprint0.Environment;
using _3902sprint0.Environment.Rooms;
using _3902sprint0.Environment.Tiles;

namespace _3902sprint0
{
    /// <summary>
    /// Knows which dungeon level the player is on: its compass target, its minimap,
    /// and the one-way staircase to level 2.
    /// </summary>
    public sealed class LevelNavigator
    {
        public const string StartRoomId = "d1_c6";

        private const string Level2EntranceRoomId = "d2_a1";
        private const string Level2BossRoomId = "d2_d2";
        private const int MinimapMargin = 20;

        private readonly LevelProgression progression = new LevelProgression();
        private readonly RoomManager roomManager;
        private readonly CompassPointer level1Compass;
        private readonly CompassPointer level2Compass;
        private readonly MapHUD level1Map;
        private readonly MapHUD level2Map;
        private bool level2StairsUsed;

        public int CurrentLevel => progression.CurrentLevel;
        public RoomSide? CompassDirection { get; private set; }
        public MapHUD ActiveMap => CurrentLevel >= 2 ? level2Map : level1Map;

        /// <remarks>Create this after GameWorld has subscribed to the room events: the visit tracker must see the first RoomEntered.</remarks>
        public LevelNavigator(DungeonMap dungeon, RoomManager roomManager, Texture2D whitePixel)
        {
            this.roomManager = roomManager;

            // Each floor has its own compass destination: level 1 points to its diamond-key room,
            // level 2 to the stone boss room.
            level1Compass = new CompassPointer(dungeon);
            level2Compass = new CompassPointer(dungeon, Level2BossRoomId);
            CompassDirection = level1Compass.DirectionFrom(StartRoomId);

            var visitTracker = new RoomVisitTracker(roomManager);
            Point mapTopRight = new Point(ScreenScaler.VirtualWidth - MinimapMargin, MinimapMargin);

            level1Map = new MapHUD(dungeon, new DungeonLayout(dungeon, StartRoomId), visitTracker,
                whitePixel, mapTopRight, dungeon.FindDiamondKeyRoom());

            // The staircase is not a normal room door link, so level 2 has its own layout rooted at its entrance.
            level2Map = new MapHUD(dungeon, new DungeonLayout(dungeon, Level2EntranceRoomId), visitTracker,
                whitePixel, mapTopRight, Level2BossRoomId);
        }

        public void Update(GameTime gameTime)
        {
            progression.Update(gameTime);
        }

        /// <summary>Listens for the player taking any staircase in a newly created room.</summary>
        public void WatchStairs(RoomInstance instance)
        {
            foreach (var tile in instance.Room.Tiles)
            {
                if (tile is StairsTile stairs)
                    stairs.Traversed += OnStairsTraversed;
            }
        }

        public void OnRoomEntered(string roomId, bool hasCompass)
        {
            if (!hasCompass)
                return;

            CompassPointer active = CurrentLevel >= 2 ? level2Compass : level1Compass;
            CompassDirection = active.DirectionFrom(roomId);
        }

        // One-way for now. The guard stops repeated collision notifications from re-entering the room.
        private void OnStairsTraversed(StairsTile stairs)
        {
            if (level2StairsUsed)
                return;

            level2StairsUsed = true;
            progression.OnStairsTraversed(stairs);
            roomManager.EnterRoom(Level2EntranceRoomId);
        }
    }
}