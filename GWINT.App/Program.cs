using GWINT.Core.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GWINT.App
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            string baseDirectory = AppContext.BaseDirectory;
            string filePath = Path.Combine(baseDirectory, "Data", "cards.json");
            string json = File.ReadAllText(filePath);
            JsonSerializerOptions options = new JsonSerializerOptions();
            options.Converters.Add(new JsonStringEnumConverter());
            CardDatabase? database = JsonSerializer.Deserialize<CardDatabase>(json, options);

            if (database != null)
            {
                Console.WriteLine("Liczba wczytanych kart: " + database.Cards.Count);
                foreach (Card card in database.Cards)
                {
                    Console.WriteLine($"{card.Name} {card.Faction} {card.Type}");
                }
            }
        }
    }
}