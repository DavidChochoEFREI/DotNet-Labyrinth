using Labyrinth.Build;
using Labyrinth.Crawl;
using Labyrinth.Explore;

var laby = new Labyrinth.Labyrinth(new AsciiParser("""
    +--+--------+
    |  /        |
    |  +--+--+  |
    |     |k    |
    +--+  |  +--+
       |k  x    |
    +  +-------/|
    |           |
    +-----------+
    """));
var crawler = laby.NewCrawler();
var explorer = new Explorer(crawler);
var (x, y) = (crawler.X, crawler.Y);

Console.Clear();
Console.Write(laby);
var bottom = Console.CursorTop;
DrawCrawler(x, y, crawler.Direction);

explorer.PositionChanged += (_, e) =>
{
    Console.SetCursorPosition(x, y);
    Console.Write(' ');
    (x, y) = (e.X, e.Y);
    DrawCrawler(e.X, e.Y, e.Direction);
};
explorer.DirectionChanged += (_, e) => DrawCrawler(e.X, e.Y, e.Direction);

var isOut = explorer.GetOut(1000);

Console.SetCursorPosition(0, bottom);
Console.WriteLine(isOut ? "Out!" : "Still lost...");

static void DrawCrawler(int x, int y, Direction direction)
{
    Console.SetCursorPosition(x, y);
    Console.Write(
        direction == Direction.North ? '^' :
        direction == Direction.East ? '>' :
        direction == Direction.South ? 'v' : '<'
    );
    Thread.Sleep(50);
}
