using AssistGen.Core;
using Microsoft.Extensions.Logging;

namespace AssistGen.Infrastructure
{
    public class AuditLogger : IAuditLogger
    {
        private readonly ILogger<AuditLogger> _logger;

        public AuditLogger(ILogger<AuditLogger> logger)
        {
            _logger = logger;
        }

        public Task LogAsync(AuditModel data)
        {
            _logger.LogInformation(
            "AI_CALL | CorrelationId={CorrelationId} AgentId={AgentId} Category={Category} Timestamp={Timestamp}",
            data.CorrelationId,
            data.AgentId,
            data.Category,
            data.Timestamp);
            return Task.CompletedTask;
        }
    }
}
