using AgentHomework.Services;

namespace AgentHomework.Tools;

public static class PopulationTool
{
    public static string Execute(string country)
    {
        if (!CountryDataProvider.TryGetCountry(country, out var countryInfo))
        {
            return "Country not found";
        }

        return countryInfo.Population.ToString();
    }
}