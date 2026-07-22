namespace SchemaValidator.Models
{
    public class SchemaDefinition
    {
        public Dictionary<string, SchemaField> Fields { get; } = new();
    }
}
