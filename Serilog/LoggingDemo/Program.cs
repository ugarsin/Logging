using System;
using Serilog;

class Program
{
    static void Main(string[] args)
    {
        // 1. Configure Serilog (console + file sink)
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug() // set minimum log level
            .WriteTo.Console()    // log to console
            .WriteTo.File("logs/app.log", rollingInterval: RollingInterval.Day) // log to file (daily rolling)
            .CreateLogger();

        try
        {
            // 2. Log some messages directly with Serilog
            Log.Information("Application started at {Time}", DateTime.Now);
            Log.Warning("This is a warning message");
            Log.Error("This is an error message");

            // Simulate exception
            throw new InvalidOperationException("Simulated exception");
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "A critical exception occurred!");
        }
        finally
        {
            Log.Information("Application finished at {Time}", DateTime.Now);

            // 3. Make sure to flush and close
            Log.CloseAndFlush();
        }
    }
}
