namespace AssistGen_AI.Models
{
    public class GenerationRequest
    {
        public string Template { get; set; } = default!;
        public string CustomerMessage { get; set; } = default!;
        public string AgentId { get; set; } = default!;
    }
}
