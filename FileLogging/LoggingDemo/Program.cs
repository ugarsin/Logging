using System;
using Microsoft.Extensions.Logging;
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

        // 2. Hook Serilog into Microsoft.Extensions.Logging
        using var loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.AddSerilog(); // use Serilog as the provider
        });

        // ✅ Explicitly using Microsoft.Extensions.Logging.ILogger
        Microsoft.Extensions.Logging.ILogger logger = loggerFactory.CreateLogger<Program>();

        // 3. Log some messages
        logger.LogInformation("Application started at {time}", DateTime.Now);
        logger.LogWarning("This is a warning message");
        logger.LogError("This is an error message");

        try
        {
            throw new InvalidOperationException("Simulated exception");
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "A critical exception occurred!");
        }

        logger.LogInformation("Application finished at {time}", DateTime.Now);
    }
}
