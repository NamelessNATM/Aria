// Extracted from Monolith
public class LobbyPlayerStatsUI : MonoBehaviour
{
	public UILabel mpRatingLabel;

	public UILabel mpGamesPlayedLabel;

	public UILabel mpGamesWonLabel;

	public UILabel mpGamesDrawnLabel;

	public UILabel mpBacteriaLabel;

	public UILabel mpBacteriaNumberLabel;

	public UISprite mpBacteriaIcon;

	public LobbyPlayerGeneItem[] geneItems;

	public void Populate(IGame.GameType gameType, int playerId, IPlayerInfo player, List<Disease.EDiseaseType> possibleDiseases, List<Gene> possibleGenes)
	{
		mpRatingLabel.text = string.Empty;
		switch (gameType)
		{
		case IGame.GameType.CoopMP:
			mpGamesPlayedLabel.text = player.playerStats.MP_Coop_GamesPlayed.ToString();
			mpGamesWonLabel.text = player.playerStats.MP_Coop_GamesWon.ToString();
			mpGamesDrawnLabel.text = "-";
			break;
		case IGame.GameType.VersusMP:
			mpGamesPlayedLabel.text = player.playerStats.MP_GamesPlayed.ToString();
			mpGamesWonLabel.text = player.playerStats.MP_GamesWon.ToString();
			mpGamesDrawnLabel.text = player.playerStats.MP_GamesDrawn.ToString();
			break;
		}
		List<DiseaseStat> list = new List<DiseaseStat>();
		foreach (Disease.EDiseaseType possibleDisease in possibleDiseases)
		{
			switch (gameType)
			{
			case IGame.GameType.CoopMP:
				switch (possibleDisease)
				{
				case Disease.EDiseaseType.BACTERIA:
					list.Add(new DiseaseStat
					{
						diseaseType = possibleDisease,
						useCount = player.playerStats.MP_Coop_DISEASE_BACTERIA
					});
					break;
				case Disease.EDiseaseType.VIRUS:
					list.Add(new DiseaseStat
					{
						diseaseType = possibleDisease,
						useCount = player.playerStats.MP_Coop_DISEASE_VIRUS
					});
					break;
				case Disease.EDiseaseType.BIO_WEAPON:
					list.Add(new DiseaseStat
					{
						diseaseType = possibleDisease,
						useCount = player.playerStats.MP_Coop_DISEASE_BIO_WEAPON
					});
					break;
				case Disease.EDiseaseType.FUNGUS:
					list.Add(new DiseaseStat
					{
						diseaseType = possibleDisease,
						useCount = player.playerStats.MP_Coop_DISEASE_FUNGUS
					});
					break;
				case Disease.EDiseaseType.PARASITE:
					list.Add(new DiseaseStat
					{
						diseaseType = possibleDisease,
						useCount = player.playerStats.MP_Coop_DISEASE_PARASITE
					});
					break;
				}
				break;
			case IGame.GameType.VersusMP:
				switch (possibleDisease)
				{
				case Disease.EDiseaseType.BACTERIA:
					list.Add(new DiseaseStat
					{
						diseaseType = possibleDisease,
						useCount = player.playerStats.MP_Disease_BACTERIA
					});
					break;
				case Disease.EDiseaseType.VIRUS:
					list.Add(new DiseaseStat
					{
						diseaseType = possibleDisease,
						useCount = player.playerStats.MP_Disease_VIRUS
					});
					break;
				case Disease.EDiseaseType.BIO_WEAPON:
					list.Add(new DiseaseStat
					{
						diseaseType = possibleDisease,
						useCount = player.playerStats.MP_Disease_BIO_WEAPON
					});
					break;
				case Disease.EDiseaseType.FUNGUS:
					list.Add(new DiseaseStat
					{
						diseaseType = possibleDisease,
						useCount = player.playerStats.MP_Disease_FUNGUS
					});
					break;
				case Disease.EDiseaseType.PARASITE:
					list.Add(new DiseaseStat
					{
						diseaseType = possibleDisease,
						useCount = player.playerStats.MP_Disease_PARASITE
					});
					break;
				}
				break;
			}
		}
		list.Sort((DiseaseStat gs1, DiseaseStat gs2) => gs2.useCount.CompareTo(gs1.useCount));
		DiseaseStat diseaseStat = list[0];
		if (diseaseStat.useCount == 0)
		{
			diseaseStat = list.Find((DiseaseStat _d) => _d.diseaseType == Disease.EDiseaseType.BACTERIA);
		}
		mpBacteriaLabel.text = CGameManager.GetDiseaseNameLoc(diseaseStat.diseaseType);
		mpBacteriaNumberLabel.text = diseaseStat.useCount.ToString();
		mpBacteriaIcon.spriteName = CGameManager.GetDiseaseSprite(diseaseStat.diseaseType) + ((playerId != 1) ? string.Empty : "_P2");
		List<GeneStat> list2 = new List<GeneStat>();
		foreach (Gene possibleGene in possibleGenes)
		{
			int pData = 0;
			SteamUserStats.GetUserStat((player as CPlayerInfoSteam).steamID, "GENE_" + ((gameType != IGame.GameType.CoopMP) ? string.Empty : "Coop_") + possibleGene.id, out pData);
			if (pData > 1)
			{
				list2.Add(new GeneStat
				{
					gene = possibleGene,
					useCount = pData - 1
				});
			}
		}
		for (int i = 0; i < list2.Count; i++)
		{
			UnityEngine.Debug.Log("geneStats[" + i + "]:" + list2[i].gene.id + ", count:" + list2[i].useCount);
		}
		list2.Sort((GeneStat gs1, GeneStat gs2) => gs2.useCount.CompareTo(gs1.useCount));
		for (int j = 0; j < geneItems.Length; j++)
		{
			LobbyPlayerGeneItem lobbyPlayerGeneItem = geneItems[j];
			if (j < list2.Count)
			{
				lobbyPlayerGeneItem.Refresh(list2[j].gene, playerId);
			}
			else
			{
				lobbyPlayerGeneItem.gameObject.SetActive(value: false);
			}
		}
	}
}
