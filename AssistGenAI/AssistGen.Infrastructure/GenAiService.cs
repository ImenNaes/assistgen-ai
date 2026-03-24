using AssistGen.Core;

namespace AssistGen.Infrastructure
{
    public class GenAiService : IGenAiService
    {
        private readonly ILLMClient _llm;

        public GenAiService(ILLMClient llm)
        {
            _llm = llm;
        }

        public async Task<string> GenerateAsync(
        string template,
        string sanitizedMessage,
        string category,
        string correlationId)
        {
            var systemPrompt = """
            Tu es un assistant bancaire.
            - Tu ne donnes jamais de conseils financiers personnalisés.
            - Tu n'inventes aucune donnée client.
            """;

            var userPrompt = $"""
            Template :
            {template}
            Catégorie : {category}
            Message client (sanitized) :
            {sanitizedMessage}
            Génère une réponse claire.
            """;
            return await _llm.CompleteAsync(systemPrompt, userPrompt, correlationId);
        }
    }
}
