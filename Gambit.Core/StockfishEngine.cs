using System.Diagnostics;

namespace Gambit.Core;

public class StockfishEngine: IDisposable
{
   private string _stockfishBin = "/opt/homebrew/bin/stockfish";

   private Process _process;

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
      _process.Start();
   }

   public async Task StartUciAsync()
   {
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
            throw new Exception("eval returned null line");
         }
         if (line.StartsWith("info depth"))
         {
            latestEval = UciParser.Parse(line);
         }
         if (line.StartsWith("bestmove"))
         {
            break;
         }
      }
      return latestEval;
   }

   public void Dispose()
   {
      _process.Dispose();
   }
   
}