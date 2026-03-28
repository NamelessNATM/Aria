// Extracted from Monolith
public class LobbyPlagueEditorMenuItem : MonoBehaviour
{
	public UILabel nameLbl;

	public UIToggle mainTgl;

	public UISprite bgSpr;

	public UISprite iconSpr;

	public void UpdateContent(Disease.EDiseaseType diseaseType)
	{
		nameLbl.text = CGameManager.GetDiseaseNameLoc(diseaseType);
		iconSpr.spriteName = CGameManager.GetDiseaseSprite(diseaseType);
	}

	public void UpdateContent(Gene gene)
	{
		nameLbl.text = CLocalisationManager.GetText(gene.geneName);
		bgSpr.spriteName = CGameManager.GetGeneBackgroundSprite(gene.id, isLocked: false);
		iconSpr.gameObject.SetActive(value: true);
		if (gene.id == "_empty")
		{
			iconSpr.spriteName = "gene_empty_0";
		}
		else
		{
			iconSpr.spriteName = gene.geneGraphic.Replace("'", string.Empty) + "_0";
		}
	}
}
