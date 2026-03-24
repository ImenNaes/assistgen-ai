using AssistGen.Core;
using AssistGen_AI.Models;
using Microsoft.AspNetCore.Mvc;

namespace AssistGenAI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AiResponsesController : ControllerBase
    {
        private readonly IMessageSanitizer _sanitizer;
        private readonly IGenAiService _genAi;
        private readonly IBusinessRulesEngine _rules;
        private readonly IAuditLogger _audit;

        public AiResponsesController(IMessageSanitizer sanitizer, IGenAiService genAi, IBusinessRulesEngine rules, IAuditLogger audit)
        {
            _sanitizer = sanitizer;
            _genAi = genAi;
            _rules = rules;
            _audit = audit;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateResponseAsync([FromBody] GenerationRequest request)
        {
            var correlationId = Guid.NewGuid().ToString();

            var sanitized = _sanitizer.Sanitize(request.CustomerMessage);
            var category = _rules.Classify(sanitized);

            var raw = await _genAi.GenerateAsync(
            request.Template,   
            sanitized,
            category,
            correlationId);

            var compliant = _rules.ApplyRules(raw, category);

            await _audit.LogAsync(new AuditModel
            {
                CorrelationId = correlationId,
                AgentId = request.AgentId,
                Category = category,
                Timestamp = DateTime.UtcNow
            });

            return Ok(new GeneratedResponse
            {
                CorrelationId = correlationId,
                Content = compliant
            });
        }
    }
}
