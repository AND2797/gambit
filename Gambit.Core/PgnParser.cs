using Chess;

namespace Gambit.Core;

public static class PgnParser
{
    /// <summary>
    /// Returns every position in the game, starting position first.
    /// Returns an empty list if the PGN is invalid or has no moves.
    /// </summary>
    public static List<Position> ParsePgn(string pgn)
    {
        var positions = new List<Position>();

        ChessBoard? board;
        try
        {
            if (!ChessBoard.TryLoadFromPgn(pgn, out board))
            {
                return positions;
            }
        }
        catch (ArgumentException)
        {
            return positions;
        }

        if (board.ExecutedMoves.Count == 0)
        {
            return positions;
        }

        var moves = board.ExecutedMoves;
        // Gera's MoveIndex is -1 for the starting position
        for (var mov = -1; mov < moves.Count; mov++)
        {
            board.MoveIndex = mov;
            var currSan = mov >= 0 ? moves[mov].San : null;
            positions.Add(new Position(board.ToFen(), currSan));
        }

        return positions;
    }
}
