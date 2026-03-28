// Extracted from Monolith
public class TooltipObject : TooltipBase
{
	public string localisationTag;

	public override string LocalisationTag
	{
		get
		{
			return localisationTag;
		}
		set
		{
			localisationTag = value;
		}
	}
}
[Obsolete("This is now default behaviour for tooltips.")]
