// Extracted from Monolith
public class MPEvolutionHistory : MonoBehaviour
{
	public UIDragPanelContents panel;

	public UILabel techName;

	public UILabel techDate;

	public MPTechHex techHex;

	public void SetTech(Disease d, int playerId, TechHistory techEvent, bool canAfford = false)
	{
		techHex.gameObject.SetActive(value: true);
		Technology technology = d.GetTechnology(techEvent.id);
		techName.text = CLocalisationManager.GetText(technology.name);
		techDate.text = string.Empty;
		if (!technology.isPreEvolved)
		{
			techDate.text = CUtils.FormatDateShort(new DateTime(World.instance.startDate).AddDays(techEvent.turn));
		}
		techHex.SetTech(d, playerId, technology, researched: true, canAfford);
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
