
using _3902sprint0.Environment;
namespace _3902sprint0
{
    public class FlyingEnemyTileInteraction : IEnemyTileInteraction
    {
        public bool InteractWith(ITile tile)
        {
            if (tile is IHazard)
            {
                return false;
            }
            return true;
        }
        public bool CanPush(ITile tile)
        {
            return false;
        }
    }
}
