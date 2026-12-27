using System.Diagnostics;

namespace Gambit.Core;

public class StockfishEngine: IDisposable
{
   private string _stockfishBin = "/opt/homebrew/bin/stockfish";

   private Process _process;

   public StockfishEngine()
   {
      _process = Process.Start(_stockfishBin);
   }

   public async Task StartUci()
   {
      await _process.StandardInput.WriteLineAsync("uci");
      var line = await _process.StandardOutput.ReadLineAsync();
      if (line == "uciok")
      {
         return;
      }
   } 

   public void Dispose()
   {
      _process.Dispose();
   }
   
}