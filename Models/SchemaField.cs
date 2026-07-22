namespace SchemaValidator.Models
{
    public class SchemaField
    {
        public string Name { get; init; } = string.Empty;
        public Type FieldType { get; init; } = typeof(object);
        public bool Required { get; init; } = false;
        public object? AllowedValue { get; init; } = null;
        public IEnumerable<object>? AllowedValues { get; init; } = null;
        public double? Min { get; init; } = null;
        public double? Max { get; init; } = null;
    }
}
