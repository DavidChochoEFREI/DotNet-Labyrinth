using Labyrinth.Build;
using Labyrinth.Crawl;
using Labyrinth.Explore;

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

    [Test]
    public void GetOutFacingOutsideDoesNotMove()
    {
        var crawler = NewCrawler("""
            +-x+
            |  |
            +--+
            """);
        var test = new Explorer(crawler, new SequenceRandom(Walk));

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.GetOut(10), Is.True);
        Assert.That(crawler.X, Is.EqualTo(2));
        Assert.That(crawler.Y, Is.EqualTo(0));
        Assert.That(crawler.Direction, Is.EqualTo(Direction.North));
    }

    [Test]
    public void GetOutStopsWhenFacingOutside()
    {
        var crawler = NewCrawler("""
            +---+
            | x |
            +- -+
            """);
        var test = new Explorer(crawler, new SequenceRandom(TurnRight, TurnRight, Walk, TurnLeft));

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.GetOut(10), Is.True);
        Assert.That(crawler.X, Is.EqualTo(2));
        Assert.That(crawler.Y, Is.EqualTo(2));
        Assert.That(crawler.Direction, Is.EqualTo(Direction.South));
    }

    [Test]
    public void GetOutStopsAfterNMoves()
    {
        var crawler = NewCrawler("""
            +---+
            | x |
            +- -+
            """);
        var test = new Explorer(crawler, new SequenceRandom(TurnLeft));

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.GetOut(3), Is.False);
        Assert.That(crawler.X, Is.EqualTo(2));
        Assert.That(crawler.Y, Is.EqualTo(1));
        Assert.That(crawler.Direction, Is.EqualTo(Direction.East));
    }

    [Test]
    public void GetOutDoesNotWalkIntoWalls()
    {
        var crawler = NewCrawler("""
            +---+
            | x |
            +- -+
            """);
        var test = new Explorer(crawler, new SequenceRandom(Walk));

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.GetOut(5), Is.False);
        Assert.That(crawler.X, Is.EqualTo(2));
        Assert.That(crawler.Y, Is.EqualTo(1));
    }
}
