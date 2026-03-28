// Extracted from Monolith
public class TooltipCountryStatusObject : TooltipBase
{
	public string standardTag;

	public string zombiesTag;

	public string simianTag;

	[Range(0f, 3f)]
	public int decimalPlaces = 1;

	public Country Country { get; set; }

	public bool Apes { get; set; }

	public static Dictionary<string, string> CountryStatus(Country country, int decimalPlaces)
	{
		Population population = new Population(country, (!(country is MPCountry)) ? Population.Type.Necroa : Population.Type.Multiplayer);
		Population population2 = new Population(country, Population.Type.Simian);
		Dictionary<Population.Demographic, string> abbreviated = population.Abbreviated;
		Dictionary<Population.Demographic, string> abbreviated2 = population2.Abbreviated;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("healthy", abbreviated[Population.Demographic.Healthy]);
		dictionary.Add("infected", abbreviated[Population.Demographic.Infected]);
		dictionary.Add("dead", abbreviated[Population.Demographic.Dead]);
		dictionary.Add("zombies", abbreviated[Population.Demographic.Zombie]);
		dictionary.Add("ape_healthy", abbreviated2[Population.Demographic.ApeWild]);
		dictionary.Add("ape_infected", abbreviated2[Population.Demographic.ApeIntelligent]);
		dictionary.Add("ape_dead", abbreviated2[Population.Demographic.ApeDead]);
		return dictionary;
	}

	public override bool Refresh()
	{
		if (Country == null)
		{
			return false;
		}
		if (CInterfaceManager.ZombiesActive)
		{
			LocalisationTag = zombiesTag;
		}
		else if (Apes)
		{
			LocalisationTag = simianTag;
		}
		else
		{
			LocalisationTag = standardTag;
		}
		Variables = CountryStatus(Country, decimalPlaces);
		return true;
	}
}
