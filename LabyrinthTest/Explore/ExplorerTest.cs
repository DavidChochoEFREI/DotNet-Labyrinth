using Labyrinth.Build;
using Labyrinth.Crawl;
using Labyrinth.Explore;
using Labyrinth.Items;

namespace LabyrinthTest.Explore;

[TestFixture(Description = "Explorer unit test class")]
public class ExplorerTest
{
    private const int Walk = 0, TurnLeft = 1, TurnRight = 2;

    /// <summary>
    /// Random generator mock returning a predefined sequence of values.
    /// </summary>
    private class SequenceRandom(params int[] values) : Random
    {
        private int _index;

        public override int Next(int maxValue) => values[_index++ % values.Length];
    }

    private static ICrawler NewCrawler(string map) =>
        new Labyrinth.Labyrinth(new AsciiParser(map)).NewCrawler();

    private List<(int, int, Direction)> _positions;
    private List<(int, int, Direction)> _directions;

    private Explorer NewExplorer(ICrawler crawler, params int[] moves)
    {
        var explorer = new Explorer(crawler, new SequenceRandom(moves));

        explorer.PositionChanged += (_, e) => _positions.Add((e.X, e.Y, e.Direction));
        explorer.DirectionChanged += (_, e) => _directions.Add((e.X, e.Y, e.Direction));
        return explorer;
    }

    [SetUp]
    public void SetUp()
    {
        _positions = [];
        _directions = [];
    }

    [Test]
    public void GetOutFacingOutsideDoesNotMove()
    {
        var crawler = NewCrawler("""
            +-x+
            |  |
            +--+
            """);
        var test = NewExplorer(crawler, Walk);

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.GetOut(10), Is.True);
        Assert.That(_positions, Is.Empty);
        Assert.That(_directions, Is.Empty);
    }

    [Test]
    public void GetOutStopsWhenFacingOutside()
    {
        var crawler = NewCrawler("""
            +---+
            | x |
            +- -+
            """);
        var test = NewExplorer(crawler, TurnRight, TurnRight, Walk, TurnLeft);

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.GetOut(10), Is.True);
        Assert.That(_directions, Is.EqualTo(new[] {
            (2, 1, Direction.East),
            (2, 1, Direction.South)
        }));
        Assert.That(_positions, Is.EqualTo(new[] { (2, 2, Direction.South) }));
    }

    [Test]
    public void GetOutStopsAfterNMoves()
    {
        var crawler = NewCrawler("""
            +---+
            | x |
            +- -+
            """);
        var test = NewExplorer(crawler, TurnLeft);

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.GetOut(3), Is.False);
        Assert.That(_directions, Is.EqualTo(new[] {
            (2, 1, Direction.West),
            (2, 1, Direction.South),
            (2, 1, Direction.East)
        }));
        Assert.That(_positions, Is.Empty);
    }

    [Test]
    public void GetOutDoesNotWalkIntoWalls()
    {
        var crawler = NewCrawler("""
            +---+
            | x |
            +- -+
            """);
        var test = NewExplorer(crawler, Walk);

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.GetOut(5), Is.False);
        Assert.That(_positions, Is.Empty);
        Assert.That(_directions, Is.Empty);
    }

    [Test]
    public void GetOutCollectsItemsOfTraversedRooms()
    {
        var crawler = NewCrawler("""
            +---+
            |xk |
            +--/+
            """);
        var test = NewExplorer(crawler, TurnRight, Walk, TurnLeft, TurnLeft);

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.GetOut(2), Is.False);
        Assert.That(_positions, Is.EqualTo(new[] { (2, 1, Direction.East) }));
        Assert.That(test.Bag.Count(), Is.EqualTo(1));
        Assert.That(test.Bag.First(), Is.TypeOf<Key>());
    }

    [Test]
    public void GetOutDoesNotPassALockedDoorWithoutKey()
    {
        var crawler = NewCrawler("""
            +---+
            |x/k|
            +---+
            """);
        var test = NewExplorer(crawler, TurnRight, Walk, Walk);

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.GetOut(3), Is.False);
        Assert.That(_positions, Is.Empty);
        Assert.That(test.Bag, Is.Empty);
    }

    [Test]
    public void GetOutOpensADoorWithTheCollectedKey()
    {
        var crawler = NewCrawler("""
            +--+
            |xk|
            +-/+
            """);
        var test = NewExplorer(crawler, TurnRight, Walk, TurnRight, Walk);

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.GetOut(10), Is.True);
        Assert.That(_positions, Is.EqualTo(new[] {
            (2, 1, Direction.East),
            (2, 2, Direction.South)
        }));
        Assert.That(test.Bag, Is.Empty);
    }

    [Test]
    public void GetOutTriesCollectedKeysUntilTheDoorOpens()
    {
        var crawler = NewCrawler("""
            +---+
            |xkk/
            +--/+
            """);
        var test = NewExplorer(crawler, TurnRight, Walk, Walk, Walk);

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.GetOut(10), Is.True);
        Assert.That(_positions, Is.EqualTo(new[] {
            (2, 1, Direction.East),
            (3, 1, Direction.East),
            (4, 1, Direction.East)
        }));
        Assert.That(test.Bag.Count(), Is.EqualTo(1));
    }
}
