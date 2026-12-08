namespace Labyrinth.Build
{
    /// <summary>
    /// Event data for a starting position found while building a labyrinth.
    /// </summary>
    /// <param name="x">X coordinate of the starting position.</param>
    /// <param name="y">Y coordinate of the starting position.</param>
    public class StartEventArgs(int x, int y) : EventArgs
    {
        /// <summary>
        /// Gets the X coordinate of the starting position.
        /// </summary>
        public int X { get; } = x;

        /// <summary>
        /// Gets the Y coordinate of the starting position.
        /// </summary>
        public int Y { get; } = y;
    }
}
