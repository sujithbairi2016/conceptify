using Microsoft.AspNetCore.Mvc;
using ConceptifyAPI.Services;

namespace ConceptifyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogController : ControllerBase
    {
        private readonly LoggerService _logger;

        public LogController(LoggerService logger)
        {
            _logger = logger;
        }

        [HttpPost("action")]
        public async Task<IActionResult> LogAction([FromBody] FrontendLogEntry log)
        {
            try
            {
                await _logger.LogAction(
                    log.UserId ?? "anonymous",
                    log.Action ?? "Unknown",
                    log.Page ?? "Unknown",
                    log.Data,
                    HttpContext.Connection.RemoteIpAddress?.ToString()
                );
                return Ok();
            }
            catch
            {
                return Ok(); // Don't fail if logging fails
            }
        }

        [HttpPost("error")]
        public async Task<IActionResult> LogError([FromBody] FrontendErrorLog log)
        {
            try
            {
                await _logger.LogError(
                    log.UserId ?? "anonymous",
                    $"{log.Page} - {log.Action}",
                    log.Error ?? "Unknown error",
                    log.Stack
                );
                return Ok();
            }
            catch
            {
                return Ok();
            }
        }
    }

    public class FrontendLogEntry
    {
        public string? UserId { get; set; }
        public string? UserEmail { get; set; }
        public string? Action { get; set; }
        public string? Page { get; set; }
        public object? Data { get; set; }
        public string? Timestamp { get; set; }
    }

    public class FrontendErrorLog
    {
        public string? UserId { get; set; }
        public string? Action { get; set; }
        public string? Page { get; set; }
        public string? Error { get; set; }
        public string? Stack { get; set; }
        public object? Context { get; set; }
    }
}
