using SchemaValidator.Models;
using SchemaValidator.Core;
using SchemaValidator.Formatting;

namespace SchemaValidator.Examples
{
    public static class BasicSchemaExample
    {
        public static void Run()
        {
            var schema = new SchemaDefinition();
            schema.Fields["username"] = new SchemaField
            {
                Name = "username",
                FieldType = typeof(string),
                Required = true
            };

            schema.Fields["level"] = new SchemaField
            {
                Name = "level",
                FieldType = typeof(int),
                Required = true,
                Min = 1,
                Max = 100
            };

            schema.Fields["isPremium"] = new SchemaField
            {
                Name = "isPremium",
                FieldType = typeof(bool),
                Required = false
            };

            var response = new Dictionary<string, object?>
            {
                ["username"] = "ExampleUser",
                ["level"] = 150,
                ["region"] = "NA"
            };

            var result = SchemaValidatorEngine.Validate(response, schema);

            Console.WriteLine(ValidationFormatter.Format(result));
        }
    }
}
