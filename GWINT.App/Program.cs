using GWINT.Core.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GWINT.App
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            try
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
            catch (FileNotFoundException ex)
            {
                Console.WriteLine("Nie znaleziono pliku z kartami");
                Console.WriteLine(ex.Message);
            }
            catch (DirectoryNotFoundException ex)
            {
                Console.WriteLine("Nie znaleziono katalogu z kartami");
                Console.WriteLine(ex.Message);
            }
            catch (JsonException ex)
            {
                Console.WriteLine("Nieprawidłowy format danych w pliku JSON.");
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Nieprawidłowe dane karty");
                Console.WriteLine(ex.Message);
            }
        }
    }
}