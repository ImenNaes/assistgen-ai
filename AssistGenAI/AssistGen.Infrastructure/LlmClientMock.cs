using AssistGen.Core;
using Microsoft.Extensions.Logging;

namespace AssistGen.Infrastructure
{
    public class LlmClientMock : ILLMClient
    {
        private readonly ILogger<LlmClientMock> _logger;

        public LlmClientMock(ILogger<LlmClientMock> logger)
        {
            _logger = logger;
        }

        public Task<string> CompleteAsync(
        string systemPrompt,
        string userPrompt,
        string correlationId)
        {
            _logger.LogInformation("Mock LLM called with CorrelationId={CorrelationId}", correlationId);
            var response = $"Réponse générée à partir du template et du message sanitizé.\n\n{userPrompt}";
            return Task.FromResult(response);
        }
    }
}
