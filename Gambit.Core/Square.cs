namespace Gambit.Core;

public class Square
{
    public int File { get; set; }
    public int Rank { get; set; }

    public Square(int file, int rank)
    {
        if (file < 0 || file > 7 || rank < 0 || rank > 7)
        {
            var error = $"Invalid file, rank combination: file: {file}, rank: {rank}";
            throw new ArgumentOutOfRangeException(error);
        }
        
        File = file;
        Rank = rank;
    }
    
}