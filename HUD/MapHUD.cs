// Erik Zhang
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using _3902sprint0.Environment.Rooms;

namespace _3902sprint0
{
    /// <summary>
    /// Draws the dungeon minimap in the top-right corner of the screen,
    /// and on the inventory screen when asked for a different position.
    /// Without the map item only rooms the player has visited are shown.
    /// With the map item every reachable room is shown.
    /// With the compass the floor's objective room gets a red dot.
    /// The player's current room blinks green.
    /// </summary>
    public class MapHUD
    {
        private const int CellSize = 28;
        private const int Gap = 6;                  // space between cells; doors are drawn across it
        private const int Pitch = CellSize + Gap;
        private const int Padding = 10;             // panel border around the grid
        private const int DoorThickness = 6;

        private static readonly Color PanelColor = new Color(0, 0, 0, 150);
        private static readonly Color VisitedColor = new Color(90, 140, 220);
        private static readonly Color UnvisitedColor = new Color(70, 70, 100);
        private static readonly Color DoorColor = new Color(170, 170, 190);
        private static readonly Color PlayerColor = Color.LimeGreen;
        private static readonly Color TreasureColor = Color.Red;

        private readonly DungeonMap dungeon;
        private readonly DungeonLayout layout;
        private readonly RoomVisitTracker tracker;
        private readonly Texture2D pixel;
        private readonly string targetRoomId;
        private readonly Point topRight;

        /// <param name="topRight">Screen position of the panel's top-right corner.</param>
        public MapHUD(DungeonMap dungeon, DungeonLayout layout, RoomVisitTracker tracker,
            Texture2D whitePixel, Point topRight, string treasureRoomId)
        {
            this.dungeon = dungeon;
            this.layout = layout;
            this.tracker = tracker;
            this.pixel = whitePixel;
            this.targetRoomId = treasureRoomId;
            this.topRight = topRight;

            Size = new Point(
                layout.Width * Pitch - Gap + Padding * 2,
                layout.Height * Pitch - Gap + Padding * 2);
        }

        /// <summary>Width and height of the map panel, which depend on the floor's layout.</summary>
        public Point Size { get; }

        public void Draw(SpriteBatch spriteBatch, GameTime gameTime, bool hasMap, bool hasCompass)
        {
            Draw(spriteBatch, gameTime, hasMap, hasCompass, topRight);
        }

        /// <param name="panelTopRight">Where to put the panel's top-right corner this frame.</param>
        public void Draw(SpriteBatch spriteBatch, GameTime gameTime, bool hasMap, bool hasCompass, Point panelTopRight)
        {
            Rectangle panel = new Rectangle(panelTopRight.X - Size.X, panelTopRight.Y, Size.X, Size.Y);
            Point origin = new Point(panel.X + Padding, panel.Y + Padding);

            spriteBatch.Draw(pixel, panel, PanelColor);

            foreach (RoomData room in dungeon.Rooms)
            {
                if (!layout.TryGetCell(room.Id, out Point cell)) continue;

                bool visited = tracker.HasVisited(room.Id);
                if (!hasMap && !visited) continue;

                Rectangle r = CellRect(origin, cell);
                spriteBatch.Draw(pixel, r, visited ? VisitedColor : UnvisitedColor);

                foreach (var link in room.Links)
                    if (link.Value != null) DrawDoor(spriteBatch, r, link.Key);
            }

            if (hasCompass && targetRoomId != null && layout.TryGetCell(targetRoomId, out Point t))
                DrawMarker(spriteBatch, CellRect(origin, t), TreasureColor, 10);

            // Blink the player's room so it stands out.
            bool on = (int)(gameTime.TotalGameTime.TotalSeconds * 4) % 2 == 0;
            if (on && tracker.CurrentRoomId != null && layout.TryGetCell(tracker.CurrentRoomId, out Point c))
                DrawMarker(spriteBatch, CellRect(origin, c), PlayerColor, 14);
        }

        private static Rectangle CellRect(Point origin, Point cell)
        {
            return new Rectangle(
                origin.X + cell.X * Pitch,
                origin.Y + cell.Y * Pitch,
                CellSize, CellSize);
        }

        // A short bar across the gap on the side the link leaves from.
        private void DrawDoor(SpriteBatch spriteBatch, Rectangle r, RoomSide side)
        {
            int mid = (CellSize - DoorThickness) / 2;
            Rectangle d;
            switch (side)
            {
                case RoomSide.North: d = new Rectangle(r.X + mid, r.Y - Gap, DoorThickness, Gap); break;
                case RoomSide.South: d = new Rectangle(r.X + mid, r.Bottom, DoorThickness, Gap); break;
                case RoomSide.West: d = new Rectangle(r.X - Gap, r.Y + mid, Gap, DoorThickness); break;
                default: d = new Rectangle(r.Right, r.Y + mid, Gap, DoorThickness); break;
            }
            spriteBatch.Draw(pixel, d, DoorColor);
        }

        private void DrawMarker(SpriteBatch spriteBatch, Rectangle cell, Color color, int size)
        {
            var m = new Rectangle(
                cell.X + (CellSize - size) / 2,
                cell.Y + (CellSize - size) / 2,
                size, size);
            spriteBatch.Draw(pixel, m, color);
        }
    }
}
