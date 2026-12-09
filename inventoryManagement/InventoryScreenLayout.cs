// Erik Zhang
namespace _3902sprint0
{
    // Positions on the inventory screen, shared by mouse input and drawing.
    // Every position is for the fully open screen; while the screen slides in,
    // InventoryScreen and InventoryScreenRenderer shift them by the slide offset.
    public static class InventoryScreenLayout
    {
        public const int Columns = 4;
        public const int CellSize = 160;
        private const int CellGap = 24;

        // Sections sit in two columns: the selected item and supplies on the left,
        // the item grid and dungeon map on the right.
        private const int Margin = 112;
        private const int ColumnGap = 64;
        private const int LeftColumnWidth = 600;
        private const int TopRowY = 150;
        private const int TopRowHeight = 440;
        private const int BottomRowY = 630;
        private const int BottomRowHeight = 520;

        private const int RightColumnX = Margin + LeftColumnWidth + ColumnGap;
        private const int RightColumnWidth = ScreenScaler.VirtualWidth - Margin - RightColumnX;

        // Distance from the top of a section to the top of its content, below the heading.
        public const int ContentOffsetY = 64;

        public static readonly Rectangle SelectedItemSection =
            new Rectangle(Margin, TopRowY, LeftColumnWidth, TopRowHeight);

        public static readonly Rectangle ItemGridSection =
            new Rectangle(RightColumnX, TopRowY, RightColumnWidth, TopRowHeight);

        public static readonly Rectangle SuppliesSection =
            new Rectangle(Margin, BottomRowY, LeftColumnWidth, BottomRowHeight);

        public static readonly Rectangle MapSection =
            new Rectangle(RightColumnX, BottomRowY, RightColumnWidth, BottomRowHeight);

        // The grid of inventory slots, centered in its section below the heading.
        public static Rectangle SlotBounds(int slot)
        {
            int gridWidth = Columns * CellSize + (Columns - 1) * CellGap;
            int left = ItemGridSection.Center.X - gridWidth / 2;
            int top = ItemGridSection.Y + ContentOffsetY;

            int column = slot % Columns;
            int row = slot / Columns;

            return new Rectangle(
                left + column * (CellSize + CellGap),
                top + row * (CellSize + CellGap),
                CellSize,
                CellSize);
        }

        // The slot under a point on the fully open screen, or -1 for none.
        public static int SlotAt(Point point)
        {
            for (int slot = 0; slot < Inventory.MaxItems; slot++)
            {
                if (SlotBounds(slot).Contains(point))
                {
                    return slot;
                }
            }

            return -1;
        }
    }
}
