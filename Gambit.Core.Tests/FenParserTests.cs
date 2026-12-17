namespace Gambit.Core.Tests;

public class FenParserTests
{
   [Fact]
   public void StartingFenProducesValidBoard()
   {
      var board = FenParser.Parse("8/8/8/8/4P3/8/8/8");

   }
}