// Extracted from Monolith
public class LobbyPlayerGeneItem : MonoBehaviour
{
	public UISprite bgSpr;

	public UISprite iconSpr;

	public UILabel nameLbl;

	public Gene gene { get; private set; }

	public void Refresh(Gene gene, int playerId)
	{
		this.gene = gene;
		nameLbl.text = CLocalisationManager.GetText(gene.geneName);
		bgSpr.spriteName = CGameManager.GetGeneBackgroundSprite(gene.id, isLocked: false, playerId);
		if (gene.id == "_empty")
		{
			iconSpr.gameObject.SetActive(value: false);
		}
		else if (gene.id == "_indev")
		{
			iconSpr.spriteName = "gene_in_development_0";
			iconSpr.gameObject.SetActive(value: true);
		}
		else
		{
			iconSpr.spriteName = gene.geneGraphic.Replace("'", string.Empty) + "_0";
			iconSpr.gameObject.SetActive(value: true);
		}
	}
}
