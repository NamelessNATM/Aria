// Extracted from Monolith
public class TooltipDiseaseGenesObject : TooltipBase
{
	private string format = "{0} - {1}";

	public Gene gene;

	public override string Text
	{
		get
		{
			string text = CLocalisationManager.GetText(gene.geneName);
			string text2 = CLocalisationManager.GetText(gene.geneDescription);
			return string.Format(format, text, text2);
		}
	}
}
