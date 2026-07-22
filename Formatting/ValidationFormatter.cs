using SchemaValidator.Models;

namespace SchemaValidator.Formatting
{
    public static class ValidationFormatter
    {
        public static string Format(ValidationResult result)
        {
            var lines = new List<string>();

            lines.Add("=== SCHEMA VALIDATION ===");

            if (result.IsValid)
            {
                lines.Add("VALID ✔");
                return string.Join("\n", lines);
            }

            if (result.MissingFields.Count > 0)
            {
                lines.Add("Missing Fields:");
                foreach (var f in result.MissingFields)
                    lines.Add($"  - {f}");
            }

            if (result.UnexpectedFields.Count > 0)
            {
                lines.Add("Unexpected Fields:");
                foreach (var f in result.UnexpectedFields)
                    lines.Add($"  + {f}");
            }

            if (result.TypeErrors.Count > 0)
            {
                lines.Add("Type Errors:");
                foreach (var e in result.TypeErrors)
                    lines.Add($"  * {e}");
            }

            if (result.ValueErrors.Count > 0)
            {
                lines.Add("Value Errors:");
                foreach (var e in result.ValueErrors)
                    lines.Add($"  ! {e}");
            }

            return string.Join("\n", lines);
        }
    }
}
