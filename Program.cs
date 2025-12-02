using System.Text.Json;

namespace JSON_Lista
{
    public class Program
    {
        static void Main(string[] args)
        {
            //Skapar en lista med namn
            List<string> names = new List<string>()
        {
            "Mikael",
            "Georgia",
            "André",
            "Jonathan"
        };

            // Serialiserar listan till JSON-text
            string jsonText = JsonSerializer.Serialize(names);
            // gör om listan till en text i JSON-format

            // Bestämmer var filen ska sparas
            string filePath = "names.json";
            // filen skapas där programmet körs (bin/Debug…)

            // Skriver JSON-texten till filen
            File.WriteAllText(filePath, jsonText);
            // sparar texten i en JSON-fil

            //  Bekräftelse till användaren
            Console.WriteLine("✔ Namnlistan har sparats i names.json!");
        }
    }
}
    
