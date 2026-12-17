namespace Gambit.Core;

public readonly record struct Square
{
    public int File { get; }
    public int Rank { get; }

    public Square(int file, int rank)
    {
        
        ArgumentOutOfRangeException.ThrowIfNegative(file);
        ArgumentOutOfRangeException.ThrowIfNegative(rank);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(file, 7);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rank, 7);
        
        File = file;
        Rank = rank;
    }
    
}