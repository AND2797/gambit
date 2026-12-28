using System.Diagnostics;

namespace Gambit.Core;

public class StockfishEngine: IDisposable
{
   private string _stockfishBin = "/opt/homebrew/bin/stockfish";

   private Process _process;

   private bool Started { get; set; }

   public StockfishEngine()
   {
      _process = new Process
      {
         StartInfo = new ProcessStartInfo
         {
            FileName = _stockfishBin,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true,
         }
      };
   }

   public async Task StartUciAsync()
   {
      _process.Start();
      Started = true;
      await _process.StandardInput.WriteLineAsync("uci");
      while (true)
      {
         var line = await _process.StandardOutput.ReadLineAsync();
         if (line == "uciok")
         {
            Console.WriteLine("GOT OK FROM STOCKFISH");
            return;
         }

         if (line == null)
         {
            throw new Exception("Stock fish exit");
         }
      }
   }
   

   /// <summary>
   /// Analyses one position. The score is from white's side.
   /// Returns null if the game is already over in this position.
   /// </summary>
   public async Task<EngineEval?> AnalyseAsync(string fen, int depth)
   {
      var fenString = $"position fen {fen}";
      await _process.StandardInput.WriteLineAsync(fenString);
      await _process.StandardInput.WriteLineAsync($"go depth {depth}");
      EngineEval? latestEval = null;
      while (true)
      {
         var line = await _process.StandardOutput.ReadLineAsync();
         if (line == null)
         {
            throw new Exception("Stockfish exited during analysis");
         }
         if (line.StartsWith("bestmove"))
         {
            break;
         }
         latestEval = UciParser.Parse(line) ?? latestEval;
      }

      // Stockfish scores for the side to move
      var blackToMove = fen.Split(' ')[1] == "b";
      return blackToMove ? latestEval?.Flipped() : latestEval;
   }

   public void Dispose()
   {
      if (Started && !_process.HasExited)
      {
         _process.StandardInput.WriteLine("quit");
      }
      _process.Dispose();
   }
   
}