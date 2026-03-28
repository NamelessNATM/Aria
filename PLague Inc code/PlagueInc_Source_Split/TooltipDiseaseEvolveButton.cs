// Extracted from Monolith
public class TooltipDiseaseEvolveButton : TooltipObject
{
	public Technology Technology { get; set; }

	public override bool Refresh()
	{
		if (Technology == null)
		{
			return false;
		}
		Variables["tech"] = Localised(Technology.name);
		return true;
	}
}
