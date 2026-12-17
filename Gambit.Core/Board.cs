
namespace Gambit.Core;
public class Board
{
    private Piece?[,] _board;

    public Board()
    {
        _board = new Piece?[8, 8];
    }

    public Piece? GetPiece(Square square)
    {
        return _board[square.File, square.Rank];
    }
}
