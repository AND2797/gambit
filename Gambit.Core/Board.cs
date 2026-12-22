
namespace Gambit.Core;
public class Board : IEquatable<Board>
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

    public void PutPiece(Piece piece, Square square)
    {
        _board[square.File, square.Rank] = piece;
    }

    public override string ToString()
    {
        var boardString = string.Empty;
        for (var i = 0; i < 8; i++)
        {
            for (var j = 0; j < 8; j++)
            {
                boardString += _board[i, j]?.ToString() ?? "-";
            }
            boardString += Environment.NewLine;
        }
        return boardString;
    }

    public bool Equals(Board? board)
    {
        if (board == null)
        {
            return false;
        }

        for (var i = 0; i < 8; i++)
        {
            for (var j = 0; j < 8; j++)
            {
                var square = new Square(j, i);
                if (GetPiece(square) != board.GetPiece(square))
                {
                    return false;
                }
            }
        }
        return true;
    }

}
