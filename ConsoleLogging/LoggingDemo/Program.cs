using Microsoft.Extensions.Logging;

class Program
{
    static void Main(string[] args)
    {
        // 1. Create a LoggerFactory and configure logging
        using var loggerFactory = LoggerFactory.Create(builder =>
        {
            builder
                .AddConsole()                 // log output to console
                .SetMinimumLevel(LogLevel.Debug); // minimum log level to show
        });

        // 2. Create a logger for this class
        ILogger logger = loggerFactory.CreateLogger<Program>();

        // 3. Log messages with different severities
        logger.LogTrace("This is a TRACE message (usually hidden).");
        logger.LogDebug("This is a DEBUG message (for developers).");
        logger.LogInformation("This is an INFO message (general flow).");
        logger.LogWarning("This is a WARNING message (something might be wrong).");
        logger.LogError("This is an ERROR message (something failed).");
        logger.LogCritical("This is a CRITICAL message (system is unusable).");

        // 4. Example with structured logging
        int userId = 42;
        string action = "Login";
        logger.LogInformation("User {UserId} performed {Action}", userId, action);

        // 5. Simulate exception logging
        try
        {
            throw new InvalidOperationException("Something went wrong in Main!");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception occurred while running the app.");
        }
    }
}
