// Extracted from Monolith
public class TooltipDate : TooltipObject
{
	public override bool Refresh()
	{
		if (World.instance == null)
		{
			return false;
		}
		Variables["days"] = World.instance.DiseaseTurn.ToString();
		return true;
	}
}
