using AssistGen.Core;
using System.Text.RegularExpressions;

namespace AssistGen.Infrastructure
{
    public class RegexMessageSanitizer : IMessageSanitizer
    {
        private static readonly Regex IbanRegex =
        new(@"\b[A-Z]{2}\d{2}[A-Z0-9]{11,30}\b", RegexOptions.Compiled);

        private static readonly Regex CardRegex =
        new(@"\b\d{4}[- ]?\d{4}[- ]?\d{4}[- ]?\d{4}\b", RegexOptions.Compiled);

        private static readonly Regex EmailRegex =
        new(@"\b\S+@\S+\.\S+\b", RegexOptions.Compiled);

        public string Sanitize(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return message;

            return EmailRegex
            .Replace(CardRegex
            .Replace(IbanRegex
            .Replace(message, "<ACCOUNT_ID>"), "<CARD_NUMBER>"), "<CLIENT_EMAIL>");
        }
    }
}
