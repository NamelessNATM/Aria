// Extracted from Monolith
public static class CountryExporter
{
	public static string StartExport(List<Country> countries)
	{
		string empty = string.Empty;
		using StringWriter stringWriter = new StringWriter();
		CountryWrite(stringWriter, countries, CreateCountryStats());
		return stringWriter.ToString();
	}

	private static List<string> CreateCountryStats()
	{
		List<string> list = new List<string>();
		list.Add(" name:{0}");
		list.Add(" airport:{0}");
		list.Add(" original_population:{0}");
		list.Add(" medical_budget:{0}");
		list.Add(" importance:{0}");
		list.Add(" wealthy:{0}");
		list.Add(" poverty:{0}");
		list.Add(" urban:{0}");
		list.Add(" rural:{0}");
		list.Add(" hot:{0}");
		list.Add(" cold:{0}");
		list.Add(" humid:{0}");
		list.Add(" arid:{0}");
		list.Add(" country_description:{0}");
		list.Add(" base_population_density:{0}");
		list.Add(" airport_pos:{0}");
		list.Add(" fort_pos:{0}");
		return list;
	}

	private static void CountryWrite(StringWriter sw, List<Country> countries, List<string> countryStats)
	{
		foreach (Country country in countries)
		{
			sw.WriteLine(" ");
			sw.WriteLine(country.id + ":");
			sw.WriteLine(countryStats[0], country.name);
			sw.WriteLine(countryStats[1], (!country.airport) ? "0" : "1");
			sw.WriteLine(countryStats[2], country.originalPopulation);
			sw.WriteLine(countryStats[3], country.medicalBudget);
			sw.WriteLine(countryStats[4], country.importance);
			sw.WriteLine(countryStats[5], (!country.wealthy) ? "0" : "1");
			sw.WriteLine(countryStats[6], (!country.poverty) ? "0" : "1");
			sw.WriteLine(countryStats[7], (!country.urban) ? "0" : "1");
			sw.WriteLine(countryStats[8], (!country.rural) ? "0" : "1");
			sw.WriteLine(countryStats[9], (!country.hot) ? "0" : "1");
			sw.WriteLine(countryStats[10], (!country.cold) ? "0" : "1");
			sw.WriteLine(countryStats[11], (!country.humid) ? "0" : "1");
			sw.WriteLine(countryStats[12], (!country.arid) ? "0" : "1");
			sw.WriteLine(countryStats[13], country.countryDescription);
			sw.WriteLine(countryStats[14], country.basePopulationDensity);
			sw.WriteLine(countryStats[15], country.airportPos);
			sw.WriteLine(countryStats[16], country.fortPos);
		}
		sw.WriteLine(" ");
	}
}
