namespace SchemaValidator.Models
{
    public class ValidationResult
    {
        public List<string> MissingFields { get; } = new();
        public List<string> UnexpectedFields { get; } = new();
        public List<string> TypeErrors { get; } = new();
        public List<string> ValueErrors { get; } = new();

        public bool IsValid =>
            MissingFields.Count == 0 &&
            UnexpectedFields.Count == 0 &&
            TypeErrors.Count == 0 &&
            ValueErrors.Count == 0;
    }
}
