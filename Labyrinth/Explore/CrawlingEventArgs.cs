using Labyrinth.Crawl;

namespace Labyrinth.Explore
{
    /// <summary>
    /// Event data for a crawler position or direction change.
    /// </summary>
    /// <param name="x">X coordinate of the crawler.</param>
    /// <param name="y">Y coordinate of the crawler.</param>
    /// <param name="direction">Direction of the crawler.</param>
    public class CrawlingEventArgs(int x, int y, Direction direction) : EventArgs
    {
        /// <summary>
        /// Gets the X coordinate of the crawler.
        /// </summary>
        public int X { get; } = x;

        /// <summary>
        /// Gets the Y coordinate of the crawler.
        /// </summary>
        public int Y { get; } = y;

        /// <summary>
        /// Gets the direction of the crawler.
        /// </summary>
        public Direction Direction { get; } = direction;
    }
}
