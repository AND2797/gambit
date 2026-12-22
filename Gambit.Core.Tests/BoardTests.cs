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

    [Fact]
    public void BoardEqualityTest()
    {
        var board = new Board();
        var board2 = new Board();
        
        var square = new Square(4, 3);
        var piece = new Piece(PieceType.Bishop, PieceColour.Black);
        
        board.PutPiece(piece, square);
        board2.PutPiece(piece, square);
        
        Assert.Equal(board, board2);
        
        var piece2 = new Piece(PieceType.Bishop, PieceColour.White);
        board2.PutPiece(piece2, square);
        Assert.NotEqual(board2, board);

    }
}