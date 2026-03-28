// Extracted from Monolith
public class TooltipPopulationBarAll : TooltipObject
{
	public Population Population { get; set; }

	public override bool Refresh()
	{
		if (Population == null)
		{
			return false;
		}
		foreach (KeyValuePair<Population.Demographic, ulong> total in Population.Totals)
		{
			string key = total.Key.ToString().ToLower();
			Variables[key] = $"{total.Value:#,##0}";
		}
		return true;
	}
}
