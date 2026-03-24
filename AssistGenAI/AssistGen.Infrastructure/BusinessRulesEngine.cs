using AssistGen.Core;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace AssistGen.Infrastructure
{
    public class BusinessRulesEngine : IBusinessRulesEngine
    {
        private readonly dynamic _rules;
        public BusinessRulesEngine()
        {
            var yaml = File.ReadAllText("../AssistGen.Rules/rules.yaml");
            var deserializer = new DeserializerBuilder()
                           .WithNamingConvention(CamelCaseNamingConvention.Instance)
                           .Build();
            _rules = deserializer.Deserialize<dynamic>(yaml);
        }

        public string Classify(string sanitizedMessage)
        {
            if (sanitizedMessage.Contains("carte", StringComparison.OrdinalIgnoreCase))
                return "Card";

            if (sanitizedMessage.Contains("virement", StringComparison.OrdinalIgnoreCase))
                return "Transfer";

            return "Unknown";
        }

        public string ApplyRules(string aiResponse, string category)
        {
            var result = aiResponse;

            foreach (var rule in _rules["rules"])
            {
                if (rule["category"] != category)
                    continue;

                if (rule.ContainsKey("append"))
                {
                    foreach (var text in rule["append"])
                        result += "\n" + text;
                }

                if (rule.ContainsKey("forbiddenWords"))
                {
                    foreach (var word in rule["forbiddenWords"])
                    {
                        if (result.Contains(word))
                            result = result.Replace(word, "[expression non conforme]");
                    }
                }
            }

            return result;
        }
    }

}
