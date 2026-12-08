using Labyrinth.Items;
using Labyrinth.Tiles;

namespace Labyrinth.Build
{
    public interface IBuilder
    {
        static readonly (int, int) InvalidPosition = (-1, -1);

        /// <summary>
        /// Raised each time a starting position is found while building.
        /// </summary>
        event EventHandler<StartEventArgs>? StartPositionFound;

        Tile[,] Build();
    }
}
