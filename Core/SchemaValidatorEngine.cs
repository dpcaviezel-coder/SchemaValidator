using SchemaValidator.Models;

namespace SchemaValidator.Core
{
    public static class SchemaValidatorEngine
    {
        public static ValidationResult Validate(
            IDictionary<string, object?> response,
            SchemaDefinition schema)
        {
            var result = new ValidationResult();

            // Check required fields
            foreach (var field in schema.Fields.Values)
            {
                if (field.Required && !response.ContainsKey(field.Name))
                    result.MissingFields.Add(field.Name);
            }

            // Check unexpected fields
            foreach (var key in response.Keys)
            {
                if (!schema.Fields.ContainsKey(key))
                    result.UnexpectedFields.Add(key);
            }

            // Check types and values
            foreach (var field in schema.Fields.Values)
            {
                if (!response.TryGetValue(field.Name, out var value))
                    continue;

                // Type check
                if (value != null && value.GetType() != field.FieldType)
                    result.TypeErrors.Add($"{field.Name}: expected {field.FieldType.Name}, got {value.GetType().Name}");

                // Allowed single value
                if (field.AllowedValue != null && !Equals(value, field.AllowedValue))
                    result.ValueErrors.Add($"{field.Name}: value {value} is not allowed");

                // Allowed values list
                if (field.AllowedValues != null && !field.AllowedValues.Contains(value))
                    result.ValueErrors.Add($"{field.Name}: value {value} not in allowed set");

                // Min/max numeric range
                if (value is IConvertible)
                {
                    try
                    {
                        double numeric = Convert.ToDouble(value);

                        if (field.Min != null && numeric < field.Min)
                            result.ValueErrors.Add($"{field.Name}: {numeric} < min {field.Min}");

                        if (field.Max != null && numeric > field.Max)
                            result.ValueErrors.Add($"{field.Name}: {numeric} > max {field.Max}");
                    }
                    catch { }
                }
            }

            return result;
        }
    }
}
