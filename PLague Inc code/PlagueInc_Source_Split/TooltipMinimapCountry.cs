// Extracted from Monolith
public class TooltipMinimapCountry : TooltipCountryStatusObject
{
	private string format = "{0}:\n{1}";

	public override string Text
	{
		get
		{
			base.Apes = MiniMapController.instance.apeMode;
			string text = CLocalisationManager.GetText(base.Country.name);
			return string.Format(format, text, base.Text);
		}
	}
}
