namespace AssistGen.Core
{
    public interface IBusinessRulesEngine
    {
        string Classify(string sanitizedMessage);   
        string ApplyRules(string aiResponse, string category);
    }
}
