using Labyrinth.Crawl;
using Labyrinth.Items;
using Labyrinth.Tiles;

namespace Labyrinth.Explore
{
    /// <summary>
    /// Explore a labyrinth with a crawler, trying to get out of it.
    /// </summary>
    /// <remarks>
    /// Items of the traversed tiles are collected and keys are tried on the locked doors.
    /// </remarks>
    /// <param name="crawler">Crawler used to move in the labyrinth.</param>
    /// <param name="random">Random generator for moves (shared one if null).</param>
    public class Explorer(ICrawler crawler, Random? random = null)
    {
        private enum Move { Walk, TurnLeft, TurnRight }

        /// <summary>
        /// Raised after the crawler walked to a new position.
        /// </summary>
        public event EventHandler<CrawlingEventArgs>? PositionChanged;

        /// <summary>
        /// Raised after the crawler turned.
        /// </summary>
        public event EventHandler<CrawlingEventArgs>? DirectionChanged;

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
                    case Move.Walk when crawler.FacingTile.IsTraversable || TryOpen(crawler.FacingTile):
                        WalkAndCollect();
                        PositionChanged?.Invoke(this, NewCrawlingEventArgs());
                        break;
                    case Move.TurnLeft:
                        crawler.Direction.TurnLeft();
                        DirectionChanged?.Invoke(this, NewCrawlingEventArgs());
                        break;
                    case Move.TurnRight:
                        crawler.Direction.TurnRight();
                        DirectionChanged?.Invoke(this, NewCrawlingEventArgs());
                        break;
                }
            }
            return crawler.FacingTile is Outside;
        }

        /// <summary>
        /// Gets the items collected so far.
        /// </summary>
        public IEnumerable<ICollectable> Bag => _bag.Items;

        /// <summary>
        /// Tries the collected keys one after the other on a locked door until it opens.
        /// </summary>
        /// <param name="tile">Tile to open (only a locked door can be opened).</param>
        /// <returns>True if the tile is a door that has been opened, false otherwise.</returns>
        private bool TryOpen(Tile tile)
        {
            if (tile is not Door { IsLocked: true } door)
            {
                return false;
            }
            // A wrong key goes back at the end of the bag, so each try uses the next one
            for (int tries = _bag.Items.Count(); tries > 0 && door.IsLocked; tries--)
            {
                door.Open(_bag);
            }
            return door.IsOpened;
        }

        private void WalkAndCollect()
        {
            var isDoor = crawler.FacingTile is Door;
            var inventory = crawler.Walk();

            // The key left in an opened door is not collected (it would lock the door again)
            while (!isDoor && inventory.HasItems)
            {
                _bag.MoveItemFrom(inventory);
            }
        }

        private CrawlingEventArgs NewCrawlingEventArgs() =>
            new(crawler.X, crawler.Y, (Direction)crawler.Direction.Clone());

        private readonly Random _random = random ?? Random.Shared;
        private readonly MyInventory _bag = new();
    }
}
