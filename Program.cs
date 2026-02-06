using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Week12_Deliverable
{
    public enum PokemonRarity
    {
        Common,
        Uncommon,
        Rare,
        Legendary
    }
    public class Pokemon
    {
        [JsonPropertyName("name")]
        public required string Name { get; set; } = string.Empty;
        [JsonPropertyName("url")]
        public required string URL { get; set; } = string.Empty;
        
        public PokemonRarity Rarity { get; set; }
        public DateTimeOffset DateRetrieved { get; set; } = DateTimeOffset.Now;
    }

    public class PokemonResponse
    {
        [JsonPropertyName("results")]
        public List<Pokemon> Results { get; set; } = new();
    }

    public class Program
    {
        private static readonly HttpClient _httpclient = new();
        public static async Task Main()
        {
            Random rng = new Random();
            Array rarityValues = Enum.GetValues(typeof(PokemonRarity));

            try
            {
                string url = "https://pokeapi.co/api/v2/pokemon";
                HttpResponseMessage response = await GetPokemonAsync(url);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();

                var pokemonResponse = JsonSerializer.Deserialize<PokemonResponse>(responseBody);

                if (pokemonResponse?.Results != null)
                {
                    foreach (Pokemon pokemon in pokemonResponse.Results)
                    {
                        pokemon.Rarity = (PokemonRarity)rarityValues.GetValue(rng.Next(rarityValues.Length));
                        Console.WriteLine($"Pokemon Name = {pokemon.Name} | Rarity: {pokemon.Rarity} | Retrieved: {pokemon.DateRetrieved}");
                    }
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"HTTP Error: {e.Message}");
            }
            catch (JsonException e)
            {
                Console.WriteLine($"Json Deserialization Error: {e.Message}");
            }
        }

        public static async Task SavePokemonDataAsync(string filePath, Pokemon pokemon)
        {
            string jsonString = JsonSerializer.Serialize(pokemon);
            await File.WriteAllTextAsync(filePath, jsonString);
        }

        public static async Task<HttpResponseMessage> GetPokemonAsync(string url)
        {
            return await _httpclient.GetAsync(url);
        }
    }
}