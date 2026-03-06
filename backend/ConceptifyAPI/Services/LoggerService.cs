using System.Text.Json;

namespace ConceptifyAPI.Services
{
    public class LoggerService
    {
        private readonly IConfiguration _configuration;
        private readonly string _logType;
        private readonly string _logPath;

        public LoggerService(IConfiguration configuration)
        {
            _configuration = configuration;
            _logType = _configuration["Logging:Type"] ?? "File";
            _logPath = _configuration["Logging:FilePath"] ?? "logs/app.log";
            
            if (_logType == "File")
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_logPath) ?? "logs");
            }
        }

        public async Task LogAction(string userId, string action, string endpoint, object? data = null, string? ipAddress = null)
        {
            var logEntry = new
            {
                Timestamp = DateTime.UtcNow,
                UserId = userId,
                Action = action,
                Endpoint = endpoint,
                Data = data,
                IpAddress = ipAddress
            };

            var logMessage = JsonSerializer.Serialize(logEntry);

            switch (_logType.ToLower())
            {
                case "file":
                    await LogToFile(logMessage);
                    break;
                case "console":
                    Console.WriteLine(logMessage);
                    break;
                case "appinsights":
                    // Application Insights integration
                    break;
                default:
                    await LogToFile(logMessage);
                    break;
            }
        }

        private async Task LogToFile(string message)
        {
            try
            {
                await File.AppendAllTextAsync(_logPath, message + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Logging error: {ex.Message}");
            }
        }

        public async Task LogError(string userId, string action, string error, string? stackTrace = null)
        {
            var logEntry = new
            {
                Timestamp = DateTime.UtcNow,
                UserId = userId,
                Action = action,
                Error = error,
                StackTrace = stackTrace,
                Level = "ERROR"
            };

            var logMessage = JsonSerializer.Serialize(logEntry);
            
            switch (_logType.ToLower())
            {
                case "file":
                    await LogToFile(logMessage);
                    break;
                default:
                    Console.WriteLine(logMessage);
                    break;
            }
        }
    }
}
