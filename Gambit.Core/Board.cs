
namespace Gambit.Core;
// Change Board and piece to record only struct.
public class Board
{
    private Piece?[,] board;

    public Board()
    {
        board = new Piece[8, 8];
    }

    public Piece? GetPiece(Square square)
    {
        return board[square.File, square.Rank];
    }
}
