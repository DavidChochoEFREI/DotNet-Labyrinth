using Labyrinth.Crawl;
using Labyrinth.Tiles;

namespace Labyrinth.Explore
{
    /// <summary>
    /// Explore a labyrinth with a crawler, trying to get out of it.
    /// </summary>
    /// <param name="crawler">Crawler used to move in the labyrinth.</param>
    /// <param name="random">Random generator for moves (shared one if null).</param>
    public class Explorer(ICrawler crawler, Random? random = null)
    {
        private enum Move { Walk, TurnLeft, TurnRight }

        /// <summary>
        /// Moves randomly until an outside tile is faced or <paramref name="n"/> moves are done.
        /// </summary>
        /// <param name="n">Maximum number of moves (walks and turns).</param>
        /// <returns>True if the crawler faces the outside, false otherwise.</returns>
        public bool GetOut(int n)
        {
            for (int i = 0; i < n && crawler.FacingTile is not Outside; i++)
            {
                switch ((Move)_random.Next(3))
                {
                    case Move.Walk when crawler.FacingTile.IsTraversable:
                        crawler.Walk();
                        break;
                    case Move.TurnLeft:
                        crawler.Direction.TurnLeft();
                        break;
                    case Move.TurnRight:
                        crawler.Direction.TurnRight();
                        break;
                }
            }
            return crawler.FacingTile is Outside;
        }

        private readonly Random _random = random ?? Random.Shared;
    }
}
