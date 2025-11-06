using System.Text.Json;

namespace SysTxtJson
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // ---------------------------------------------------------
            // using JsonDocument

            string jsonString =
                """
                {
                  "Name": "John Doe", 
                  "Age": 30,
                  "Address": {"Place":"Main Road 1","ZipCode":"ABC123"}, 
                  "InvoiceList": [{"ID":"22222"},{"ID":"33333"}] 
                }                
                """;

            using (JsonDocument doc = JsonDocument.Parse(jsonString))
            {
                string? name = doc.RootElement.GetProperty("Name").GetString();
                int age = doc.RootElement.GetProperty("Age").GetInt32();
                string? zipCode = doc.RootElement.GetProperty("Address").GetProperty("ZipCode").GetString();
                Console.WriteLine($"User: Name={name} Age={age} zipCode={zipCode}");
                foreach (JsonElement invoice in doc.RootElement.GetProperty("InvoiceList").EnumerateArray())
                {
                    string? id = invoice.GetProperty("ID").GetString();
                    Console.WriteLine($"  > Invoice ID: {id}");
                }
            }

            // ---------------------------------------------------------
            // using JsonSerializer + Dictionary (this only works if all the keys and values are strings)

            string jsonStringKV =
               """
                {
                  "Name": "John Doe", 
                  "Age": "30",
                  "Address": "Main road 1"
                }                
                """;

            var jsonDict = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonStringKV);

            Console.WriteLine($"User: Name={jsonDict["Name"]} Age={jsonDict["Age"]} Address={jsonDict["Address"]}");

        }
    }
}
