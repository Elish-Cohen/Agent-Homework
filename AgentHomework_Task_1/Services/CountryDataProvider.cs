using System.Text.Json;
using AgentHomework.Models;

namespace AgentHomework.Services;

public static class CountryDataProvider
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static Dictionary<string, CountryInfo>? _countries;

    private static Dictionary<string, CountryInfo> GetCountries()
    {
        if (_countries != null)
        {
            return _countries;
        }

        var filePath = Path.Combine(AppContext.BaseDirectory, "Data", "countries.json");

        try
        {
            var json = File.ReadAllText(filePath);

            _countries = JsonSerializer.Deserialize<Dictionary<string, CountryInfo>>(json, JsonOptions)
                ?? new Dictionary<string, CountryInfo>();
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Could not read country data file ({filePath}): {ex.Message}");
            _countries = new Dictionary<string, CountryInfo>();
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Country data file is invalid JSON: {ex.Message}");
            _countries = new Dictionary<string, CountryInfo>();
        }

        return _countries;
    }

    public static bool TryGetCountry(string name, out CountryInfo countryInfo)
    {
        var countries = GetCountries();

        if (countries.TryGetValue(name, out countryInfo!))
        {
            return true;
        }

        foreach (var entry in countries)
        {
            if (string.Equals(entry.Key, name, StringComparison.OrdinalIgnoreCase))
            {
                countryInfo = entry.Value;
                return true;
            }
        }

        countryInfo = new CountryInfo();
        return false;
    }
}
