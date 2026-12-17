namespace Gambit.Core.Tests;

public class BoardTests
{
    [Fact]
    public void NewBoardHasNullSquares()
    {
        var board = new Board();
        for (var file = 0; file < 8; file++)
        {
            for (var rank = 0; rank < 8; rank++)
            {
                Assert.Null(board.GetPiece(new Square(file, rank)));
            }
        }
        
    }
}