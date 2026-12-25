namespace Gambit.Core;

public record Position(string Fen, string? MoveText)
{
   public string Fen { get; set; } = Fen;
   public string? MoveText{ get; set; } = MoveText;
}