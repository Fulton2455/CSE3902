// Connor Fulton
namespace _3902sprint0.Environment.Doors
{
    public class DiamondLockedDoorTile : LockedDoorTile
    {
        public DiamondLockedDoorTile(Texture2D spriteSheet, Rectangle bounds, DoorArt art)
            : base(spriteSheet, bounds, art, LockType.Diamond) { }
    }
}