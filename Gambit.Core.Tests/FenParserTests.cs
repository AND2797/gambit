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

   [Theory]
   [InlineData(0, 0, PieceType.Rook, PieceColour.White)] // a1
   [InlineData(3, 0, PieceType.Queen, PieceColour.White)] // d1
   [InlineData(4, 0, PieceType.King, PieceColour.White)] // e1
   [InlineData(7, 1, PieceType.Pawn, PieceColour.White)] // h2
   [InlineData(0, 6, PieceType.Pawn, PieceColour.Black)] // a7
   [InlineData(1, 7, PieceType.Knight, PieceColour.Black)] // b8
   [InlineData(3, 7, PieceType.Queen, PieceColour.Black)] // d8
   [InlineData(5, 7, PieceType.Bishop, PieceColour.Black)] // f8
   public void StartingPositionPutsPiecesOnTheRightSquares(int file, int rank, PieceType type, PieceColour colour)
   {
      var board = FenParser.Parse("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1");

      Assert.Equal(new Piece(type, colour), board.GetPiece(new Square(file, rank)));
   }

   [Fact]
   public void PiecesAfterEmptySquaresAreOnTheRightFile()
   {
      var board = FenParser.Parse("8/8/8/2p1P2k/8/8/8/8");

      var expectedBoard = new Board();
      expectedBoard.PutPiece(new Piece(PieceType.Pawn, PieceColour.Black), new Square(2, 4));
      expectedBoard.PutPiece(new Piece(PieceType.Pawn, PieceColour.White), new Square(4, 4));
      expectedBoard.PutPiece(new Piece(PieceType.King, PieceColour.Black), new Square(7, 4));
      Assert.Equal(expectedBoard, board);
   }

   [Fact]
   public void FieldsAfterThePiecesAreIgnored()
   {
      Assert.Equal(
         FenParser.Parse("8/8/8/8/4P3/8/8/8"),
         FenParser.Parse("8/8/8/8/4P3/8/8/8 b KQkq e3 0 1"));
   }
}
