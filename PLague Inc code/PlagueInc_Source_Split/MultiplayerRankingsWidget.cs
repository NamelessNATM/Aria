// Extracted from Monolith
public class MultiplayerRankingsWidget : MonoBehaviour
{
	[Header("Settings")]
	public int entriesToShow;

	[Header("UI")]
	public MultiplayerRankingsEntryItem entryPrefab;

	public UILabel nameLabel;

	public UILabel rankLabel;

	public UISprite badgeSprite;

	public GameObject loadingObject;

	public UITable contentTable;

	public UIButton leaderboardButton;

	private List<MultiplayerRankingsEntryItem> entryItems = new List<MultiplayerRankingsEntryItem>();

	private IGame.GameType gameType;

	private int difficulty;

	private void Awake()
	{
		EventDelegate.Set(leaderboardButton.onClick, OpenLeaderboard);
	}

	private void CreateEntries()
	{
		for (int i = 0; i < entriesToShow; i++)
		{
			MultiplayerRankingsEntryItem multiplayerRankingsEntryItem = UnityEngine.Object.Instantiate(entryPrefab);
			multiplayerRankingsEntryItem.transform.parent = contentTable.transform;
			multiplayerRankingsEntryItem.transform.localScale = entryPrefab.transform.localScale;
			multiplayerRankingsEntryItem.gameObject.SetActive(value: false);
			entryItems.Add(multiplayerRankingsEntryItem);
		}
	}

	private void OpenLeaderboard()
	{
		CUIManager.instance.SaveBreadcrumbCurrent();
		MultiplayerLobbyScreen.instance.gameScreen.HideSubScreen("main");
		CMainScoresSubScreen.instance.PreselectMode(gameType);
		CUIManager.instance.SetSubScreen(MultiplayerLobbyScreen.instance.gameScreen.GetSubScreen("Main_Sub_Highscore"));
	}

	public void Refresh(IGame.GameType gameType, int difficulty)
	{
		this.gameType = gameType;
		this.difficulty = difficulty;
		MultiplayerRankingsEntry myRankingEntry = MultiplayerRankings.instance.GetMyRankingEntry(gameType, difficulty);
		nameLabel.text = myRankingEntry.name;
		rankLabel.text = ((myRankingEntry.rank <= -1) ? CLocalisationManager.GetText("MP_Unranked") : (CLocalisationManager.GetText("FE_Rank") + ": " + myRankingEntry.rank));
		nameLabel.text = CUtils.CharacterLimit(nameLabel.text, 20, "...");
		badgeSprite.spriteName = CNetworkManager.network.LocalPlayerInfo.GetHighestMultiplayerBadge(gameType, difficulty);
		RefreshEntries();
	}

	private void ClearEntries()
	{
		for (int num = entryItems.Count - 1; num >= 0; num--)
		{
			entryItems[num].gameObject.SetActive(value: false);
		}
	}

	private void RefreshEntries()
	{
		ClearEntries();
		if (entryItems.Count == 0)
		{
			CreateEntries();
		}
		loadingObject.SetActive(value: true);
		MultiplayerRankings.instance.GetPage(gameType, difficulty, 0, DrawEntries);
	}

	private void DrawEntries(MultiplayerRankingsPage page)
	{
		loadingObject.SetActive(value: false);
		for (int i = 0; i < entriesToShow; i++)
		{
			bool flag = i < page.entries.Count;
			entryItems[i].gameObject.SetActive(flag);
			if (flag)
			{
				entryItems[i].Populate(page.entries[i]);
			}
		}
		contentTable.Reposition();
	}
}
