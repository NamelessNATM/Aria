// Extracted from Monolith
public class LobbyPlayerPlagueDetailsUI : MonoBehaviour
{
	public UILabel diseaseNameLabel;

	public UILabel diseaseTypeLabel;

	public UISprite diseaseTypeIcon;

	public LobbyPlayerGeneItem[] geneItems;

	public void UpdatePlague(Disease.EDiseaseType diseaseType, string diseaseName, Gene[] genes, int playerId)
	{
		diseaseTypeLabel.text = CGameManager.GetDiseaseName(diseaseType);
		diseaseTypeIcon.spriteName = CGameManager.GetDiseaseSprite(diseaseType) + ((playerId != 1) ? string.Empty : "_P2");
		if (diseaseName.Length > 0)
		{
			diseaseNameLabel.text = diseaseName;
		}
		for (int i = 0; i < geneItems.Length; i++)
		{
			if (i < genes.Length)
			{
				geneItems[i].Refresh(genes[i], playerId);
			}
			else
			{
				UnityEngine.Debug.LogError("we don't have enough genes to display");
			}
		}
	}
}
