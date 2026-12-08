using Labyrinth.Items;
using Labyrinth.Tiles;

namespace Labyrinth.Crawl;

public class StandardCrawler : ICrawler
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public Direction Direction { get; }

    public Tile FacingTile
    {
        get
        {
            var newX = X + Direction.DeltaX;
            var newY = Y + Direction.DeltaY;

            return newX >= 0 && newX < _tiles.GetLength(0) &&
                   newY >= 0 && newY < _tiles.GetLength(1)
                ? _tiles[newX, newY]
                : Outside.Singleton;
        }
    }

    public Inventory Walk()
    {
        var inventory = FacingTile.Pass();
        X += Direction.DeltaX;
        Y += Direction.DeltaY;
        return inventory;
    }

    public StandardCrawler(int x, int y, Direction direction, Tile[,] tiles)
    {
        X = x;
        Y = y;
        Direction = direction;
        _tiles = tiles;
    }
    
    private readonly Tile[,] _tiles;
 
}