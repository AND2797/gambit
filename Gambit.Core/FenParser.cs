namespace Gambit.Core;

public static class FenParser
{
    private static Dictionary<char,PieceType> _pieceDictionary = new Dictionary<char, PieceType>
    {
        { 'K', PieceType.King },
        { 'Q', PieceType.Queen },
        { 'R', PieceType.Rook },
        { 'B', PieceType.Bishop },
        { 'N', PieceType.Knight },
        { 'P', PieceType.Pawn },
    };
    public static Board Parse(string fen)
    {
        var board = new Board();

        int curr_rank = 7;
        int curr_file = 0;
        for (var i = 0; i < fen.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(fen[i].ToString()))
            {
                // only handling piece positions at the moment. 
                break;
            }
            /*
             * for each char
             *  if char == number
             *    skip positions
             *  if alphabet
             *    put piece
             * if '/'
             *    increase_rank
             * 
             */
            int skipPositions;
            var isDigit = int.TryParse(fen[i].ToString(), out skipPositions);
            if (skipPositions > 0)
            {
                curr_file += skipPositions;
            }
            if (fen[i] == '/')
            {
                curr_rank--;
                curr_file = 0;
                continue;
            }
            if (!isDigit)
            {
                var colour = char.IsLower(fen[i]) ? PieceColour.Black : PieceColour.White;
                var piece = new Piece(_pieceDictionary[char.ToUpper(fen[i])], colour);
                var square = new Square(curr_file, curr_rank);
                board.PutPiece(piece, square);
                curr_file += 1;
            }
        }

        return board;
    }
    
    
    
    
}