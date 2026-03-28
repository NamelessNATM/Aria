// Extracted from Monolith
public class TooltipDefconObject : TooltipObject
{
	private string format = "{0} {1}/{2}";

	public DefconObject defcon;

	public override string Text => string.Format(format, base.Text, defcon.State, defcon.Max);
}
