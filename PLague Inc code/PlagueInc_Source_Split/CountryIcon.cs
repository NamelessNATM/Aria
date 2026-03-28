// Extracted from Monolith
public class CountryIcon : MonoBehaviour
{
	public UISprite icon;

	public Country.Trait trait;

	public static void SetIcons(List<CountryIcon> icons, Country country)
	{
		Country.Trait[] traits = country.Traits;
		for (int i = 0; i < 4; i++)
		{
			icons[i].SetStatusIcon(traits[i]);
			icons[i].gameObject.SetActive(value: true);
		}
	}

	public static void HideIcons(List<CountryIcon> icons)
	{
		foreach (CountryIcon icon in icons)
		{
			icon.gameObject.SetActive(value: false);
		}
	}

	public void SetStatusIcon(Country.Trait trait)
	{
		this.trait = trait;
		icon.gameObject.SetActive(value: true);
		icon.spriteName = trait.ToString();
		icon.MarkAsChanged();
	}
}
