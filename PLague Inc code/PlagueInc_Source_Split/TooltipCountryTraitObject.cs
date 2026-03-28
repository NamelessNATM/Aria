// Extracted from Monolith
public class TooltipCountryTraitObject : TooltipBase
{
	[Tooltip("The naming scheme of the localisation tags for these tooltips, where {0} will be replaced with trait names.")]
	public string localisationTagFormat = "IG_MouseOver_Help_Country_Trait_{0}";

	public CountryIcon icon;

	public override bool Refresh()
	{
		if (icon.trait == Country.Trait.None)
		{
			return false;
		}
		LocalisationTag = string.Format(localisationTagFormat, icon.trait.ToString());
		return true;
	}
}
