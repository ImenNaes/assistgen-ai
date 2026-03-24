namespace AssistGen.Core
{
    public interface ILLMClient
    {
        Task<string> CompleteAsync(
        string systemPrompt,
        string userPrompt,
        string correlationId);
    }
}
