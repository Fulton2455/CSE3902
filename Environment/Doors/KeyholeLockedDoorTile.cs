// Connor Fulton
namespace _3902sprint0.Environment.Doors
{
    public class KeyholeLockedDoorTile : LockedDoorTile
    {
        public KeyholeLockedDoorTile(Texture2D spriteSheet, Rectangle bounds, DoorArt art)
            : base(spriteSheet, bounds, art, LockType.Keyhole) { }
    }
}