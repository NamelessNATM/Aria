// Extracted from Monolith
public class TooltipCountryInfoObject : TooltipObject
{
	public GameObject screen;

	public override bool Refresh()
	{
		Country country = screen.GetComponent<CCountryScreen>().Country;
		if (country == null)
		{
			return false;
		}
		Variables["country"] = Localised(country.name);
		return true;
	}
}
