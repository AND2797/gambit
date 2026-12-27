namespace Gambit.Core;

public static class UciParser
{
    /// <summary>
    /// Parses one line of engine output.
    /// Returns null if the line has no final score or no best line.
    /// </summary>
    public static EngineEval? Parse(string line)
    {
        var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length < 2 || words[0] != "info" || words[1] == "string")
        {
            return null;
        }

        var depth = 0;
        int? centiPawns = null;
        int? mateIn = null;

        for (var i = 1; i < words.Length; i++)
        {
            switch (words[i])
            {
                case "depth":
                    depth = int.Parse(words[i + 1]);
                    break;
                case "cp":
                    centiPawns = int.Parse(words[i + 1]);
                    break;
                case "mate":
                    mateIn = int.Parse(words[i + 1]);
                    break;
                case "lowerbound" or "upperbound":
                    // the search at this depth isn't finished, so the score is only a limit
                    return null;
                case "pv":
                    // pv is always last, the rest of the line is moves
                    var bestLines = words[(i + 1)..].ToList();
                    var hasScore = centiPawns is not null || mateIn is not null;
                    return hasScore && bestLines.Count > 0
                        ? new EngineEval(depth, centiPawns, mateIn, bestLines)
                        : null;
            }
        }

        return null;
    }
}
