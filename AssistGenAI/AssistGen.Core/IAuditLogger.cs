namespace AssistGen.Core
{
    public interface IAuditLogger
    {
        Task LogAsync(AuditModel request);
    }
    public class AuditModel
    {
        public string CorrelationId { get; set; } = default!;
        public string AgentId { get; set; } = default!;
        public string Category { get; set; } = default!;
        public DateTime Timestamp { get; set; }
    }
}
