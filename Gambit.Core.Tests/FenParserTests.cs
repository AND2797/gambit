using Xunit.Abstractions;

namespace Gambit.Core.Tests;

public class FenParserTests
{
   [Fact]
   public void StartingFenProducesValidBoard()
   {
      var board = FenParser.Parse("8/8/8/8/4P3/8/8/8");
      var expectedBoard = new Board();
      expectedBoard.PutPiece(new Piece(PieceType.Pawn, PieceColour.White),
         new Square(4, 3));
      Console.WriteLine(expectedBoard);
      Console.WriteLine(board);
      Assert.Equal(expectedBoard, board);
   }
}