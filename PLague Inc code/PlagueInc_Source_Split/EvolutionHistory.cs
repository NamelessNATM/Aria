// Extracted from Monolith
public class EvolutionHistory : MonoBehaviour
{
	public UIDragPanelContents panel;

	public UILabel techName;

	public UILabel techDate;

	public TechHex techHex;

	public void SetTech(Disease d, TechHistory techEvent, bool canAfford = false)
	{
		techHex.gameObject.SetActive(value: true);
		Technology technology = d.GetTechnology(techEvent.id);
		techName.text = CLocalisationManager.GetText(technology.name);
		techDate.text = string.Empty;
		if (!technology.isPreEvolved)
		{
			techDate.text = CUtils.FormatDateShort(new DateTime(World.instance.startDate).AddDays(techEvent.turn));
		}
		techHex.SetTech(d, technology, researched: true, canAfford);
	}

	public void SetEmpty(Disease d)
	{
		if (d != null)
		{
			techHex.SetTechEmpty(d);
		}
		techName.text = string.Empty;
		techDate.text = string.Empty;
	}
}
