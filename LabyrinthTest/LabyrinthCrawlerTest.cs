using Labyrinth.Build;
using Labyrinth.Crawl;
using Labyrinth.Items;
using Labyrinth.Tiles;

namespace LabyrinthTest.Crawl;

[TestFixture(Description = "Integration test for the crawler implementation in the labyrinth")]
public class LabyrinthCrawlerTest
{
    #region Initialization
    [Test]
    public void InitWithCenteredX()
    {
        var laby = new Labyrinth.Labyrinth(new AsciiParser("""
                +--+
                | x|
                +--+
                """));
        var test = laby.NewCrawler();

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.X, Is.EqualTo(2));
        Assert.That(test.Y, Is.EqualTo(1));
        Assert.That(test.Direction, Is.EqualTo(Direction.North));
        Assert.That(test.FacingTile, Is.TypeOf<Wall>());
    }

    [Test]
    public void InitWithMultipleXUsesLastOne()
    {
        var laby = new Labyrinth.Labyrinth(new AsciiParser("""
           +--+
           |xx|
           | x|
           +--+
           """));
        var test = laby.NewCrawler();

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.X, Is.EqualTo(2));
        Assert.That(test.Y, Is.EqualTo(2));
        Assert.That(test.Direction, Is.EqualTo(Direction.North));
        Assert.That(test.FacingTile, Is.TypeOf<Room>());

    }

    [Test]
    public void InitWithNoXThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Labyrinth.Labyrinth(new AsciiParser("""
            +--+
            |  |
            +--+
            """))
        );
    }
    #endregion

    #region Labyrinth borders
    [Test]
    public void FacingNorthOnUpperTileReturnsOutside()
    {
        var laby = new Labyrinth.Labyrinth(new AsciiParser("""
           +-x+
           |  |
           +--+
           """));
        var test = laby.NewCrawler();

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.Direction, Is.EqualTo(Direction.North));
        Assert.That(test.FacingTile, Is.TypeOf(Outside.Singleton.GetType()));

    }

    [Test]
    public void FacingWestOnFarLeftTileReturnsOutside()
    {
        var laby = new Labyrinth.Labyrinth(new AsciiParser("""
           +--+
           x  |
           +--+
           """));
        var test = laby.NewCrawler();
        test.Direction.TurnLeft();
        using var all = Assert.EnterMultipleScope();

        Assert.That(test.Direction, Is.EqualTo(Direction.West));
        Assert.That(test.FacingTile, Is.TypeOf(Outside.Singleton.GetType()));

    }

    [Test]
    public void FacingEastOnFarRightTileReturnsOutside()
    {
        var laby = new Labyrinth.Labyrinth(new AsciiParser("""
           +--+
           |  x
           +--+
           """));
        var test = laby.NewCrawler();
        test.Direction.TurnRight();
        using var all = Assert.EnterMultipleScope();

        Assert.That(test.Direction, Is.EqualTo(Direction.East));
        Assert.That(test.FacingTile, Is.TypeOf(Outside.Singleton.GetType()));

    }

    [Test]
    public void FacingSouthOnBottomTileReturnsOutside()
    {
        var laby = new Labyrinth.Labyrinth(new AsciiParser("""
           +--+
           |  |
           +-x+
           """));
        var test = laby.NewCrawler();
        test.Direction.TurnLeft();
        test.Direction.TurnLeft();
        using var all = Assert.EnterMultipleScope();

        Assert.That(test.Direction, Is.EqualTo(Direction.South));
        Assert.That(test.FacingTile, Is.TypeOf(Outside.Singleton.GetType()));

    }
    #endregion

    #region Moves
    [Test]
    public void TurnLeftFacesWestTile()
    {
        var laby = new Labyrinth.Labyrinth(new AsciiParser("""
                                                           +--+
                                                           | x|
                                                           +--+
                                                           """));
        var test = laby.NewCrawler();
        test.Direction.TurnLeft();

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.Direction, Is.EqualTo(Direction.West));
    }

    [Test]
    public void WalkReturnsInventoryAndChangesPositionAndFacingTile()
    {
        var laby = new Labyrinth.Labyrinth(new AsciiParser("""
           +--+
           |  |
           | x|
           +--+
           """));
        var test = laby.NewCrawler();
        var inventory = test.Walk();

        using var all = Assert.EnterMultipleScope();
        
        Assert.That(inventory, Is.Not.Null);
        Assert.That(test.X, Is.EqualTo(2));
        Assert.That(test.Y, Is.EqualTo(1));
        Assert.That(test.FacingTile, Is.TypeOf(Wall.Singleton.GetType()));

    }

    [Test]
    public void TurnAndWalkReturnsInventoryChangesPositionAndFacingTile()
    {
        var laby = new Labyrinth.Labyrinth(new AsciiParser("""
           +--+
           |  |
           | x|
           +--+
           """));
        var test = laby.NewCrawler();
        test.Direction.TurnLeft();
        var inventory = test.Walk();

        using var all = Assert.EnterMultipleScope();
        
        Assert.That(inventory, Is.Not.Null);
        Assert.That(test.X, Is.EqualTo(1));
        Assert.That(test.Y, Is.EqualTo(2));
        Assert.That(test.FacingTile, Is.TypeOf(Wall.Singleton.GetType()));

    }

    [Test]
    public void WalkOnNonTraversableTileThrowsInvalidOperationException()
    {
        var laby = new Labyrinth.Labyrinth(new AsciiParser("""
           +--+
           | x|
           |  |
           +--+
           """));
        var test = laby.NewCrawler();
        Assert.Catch<InvalidOperationException>(() => test.Walk());

    }
    #endregion

    #region Items and doors
    [Test]
    public void WalkInARoomWithAnItem()
    {
        var laby = new Labyrinth.Labyrinth(new AsciiParser("""
                +--+
                |xk|
                +-/|
                """));
        var test = laby.NewCrawler();

        test.Direction.TurnRight();

        var inventory = test.Walk();

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.X, Is.EqualTo(2));
        Assert.That(test.Y, Is.EqualTo(1));
        Assert.That(inventory.HasItems, Is.True);
        Assert.That(inventory.ItemTypes.First(), Is.EqualTo(typeof(Key)));
    }

    [Test]
    public void WalkUseAWrongKeyToOpenADoor()
    {
        var laby = new Labyrinth.Labyrinth(new AsciiParser("""
                +-----+
                |kx/ k|
                +/----+
                """));
        var test = laby.NewCrawler();

        test.Direction.TurnLeft();

        var inventory = test.Walk();

        test.Direction.TurnLeft();

        var door = (Door)test.FacingTile;
        var opened = door.Open(inventory);

        using var all = Assert.EnterMultipleScope();

        Assert.That(opened, Is.False);
        Assert.That(door.IsLocked, Is.True);
        Assert.That(test.FacingTile.IsTraversable, Is.False);
        Assert.That(inventory.HasItems, Is.True);
        Assert.That(() => test.Walk(), Throws.InvalidOperationException);
    }

    [Test]
    public void WalkUseKeyToOpenADoorAndPass()
    {
        var laby = new Labyrinth.Labyrinth(new AsciiParser("""
                +--+
                |xk|
                +-/|
                """));
        var test = laby.NewCrawler();

        test.Direction.TurnRight();

        var inventory = test.Walk();

        test.Direction.TurnRight();
        ((Door)test.FacingTile).Open(inventory);

        test.Walk();

        using var all = Assert.EnterMultipleScope();

        Assert.That(test.X, Is.EqualTo(2));
        Assert.That(test.Y, Is.EqualTo(2));
        Assert.That(test.Direction, Is.EqualTo(Direction.South));
        Assert.That(test.FacingTile, Is.TypeOf<Outside>());
    }
    #endregion
}