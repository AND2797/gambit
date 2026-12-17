namespace Gambit.Core.Tests;
public class SquareTests
{
    [Fact]
    public void SquaresWithSameFileAndRankAreEqual()
    {
        var square1 = new Square(3, 4);
        var square2 = new Square(3, 4);
        Assert.Equal(square1, square2);
        Assert.True(square1 == square2);
    }

    [Theory]
    [InlineData(-1, 4)]
    [InlineData(8, 4)]
    [InlineData(3, -1)]
    [InlineData(3, 8)]
    public void InvalidFileOrRankShouldThrow(int file, int rank)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Square(file, rank));
    }

}
