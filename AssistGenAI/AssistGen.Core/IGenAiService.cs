namespace AssistGen.Core
{
    public interface IGenAiService
    {
        Task<string> GenerateAsync(
        string template,
        string sanitizedMessage,
        string category,
        string correlationId);
    }
}
