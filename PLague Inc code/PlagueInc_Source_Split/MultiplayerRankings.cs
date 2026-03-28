// Extracted from Monolith
public class MultiplayerRankings : MonoBehaviour
{
	public const bool IS_TEST_DATA = false;

	public static MultiplayerRankings instance;

	private string mpVersusGameRankingsURL = "http://s.ndemiccreations.com/plague/ranktable";

	public int entriesPerPage;

	private int pageCount = 250;

	public MultiplayerRankingsEntry myVersusRankingEntry;

	public Dictionary<int, MultiplayerRankingsEntry> myCoopRankingEntries = new Dictionary<int, MultiplayerRankingsEntry>();

	private int versusTotalPages;

	private Dictionary<int, int> coopTotalPages;

	private List<MultiplayerRankingsPage> versusPages;

	private Dictionary<int, List<MultiplayerRankingsPage>> coopPages;

	private bool hasInited;

	protected virtual void Awake()
	{
		instance = this;
	}

	public void Init()
	{
		if (hasInited)
		{
			return;
		}
		hasInited = true;
		myVersusRankingEntry = new MultiplayerRankingsEntry
		{
			rank = -1,
			name = (CNetworkManager.network.LocalPlayerInfo as CPlayerInfoSteam).name
		};
		myCoopRankingEntries = new Dictionary<int, MultiplayerRankingsEntry>();
		List<int> coopDifficulties = CGameManager.GetCoopDifficulties();
		for (int i = 0; i < coopDifficulties.Count; i++)
		{
			myCoopRankingEntries.Add(coopDifficulties[i], new MultiplayerRankingsEntry
			{
				rank = -1,
				name = (CNetworkManager.network.LocalPlayerInfo as CPlayerInfoSteam).name
			});
		}
		versusPages = new List<MultiplayerRankingsPage>();
		for (int j = 0; j < pageCount; j++)
		{
			versusPages.Add(new MultiplayerRankingsPage
			{
				index = j
			});
		}
		coopPages = new Dictionary<int, List<MultiplayerRankingsPage>>();
		coopTotalPages = new Dictionary<int, int>();
		for (int k = 0; k < coopDifficulties.Count; k++)
		{
			coopPages.Add(coopDifficulties[k], new List<MultiplayerRankingsPage>());
			coopTotalPages.Add(coopDifficulties[k], 0);
		}
		for (int l = 0; l < pageCount; l++)
		{
			for (int m = 0; m < coopDifficulties.Count; m++)
			{
				coopPages[coopDifficulties[m]].Add(new MultiplayerRankingsPage
				{
					index = l
				});
			}
		}
		LoadMyMultiplayerRanking(IGame.GameType.VersusMP, 0);
		for (int n = 0; n < coopDifficulties.Count; n++)
		{
			LoadMyMultiplayerRanking(IGame.GameType.CoopMP, coopDifficulties[n]);
		}
	}

	public MultiplayerRankingsEntry GetMyRankingEntry(IGame.GameType gameType, int difficulty)
	{
		if (gameType == IGame.GameType.VersusMP)
		{
			return myVersusRankingEntry;
		}
		return myCoopRankingEntries[difficulty];
	}

	public int GetTotalPages(IGame.GameType gameType, int difficulty)
	{
		return gameType switch
		{
			IGame.GameType.CoopMP => coopTotalPages[difficulty], 
			IGame.GameType.VersusMP => versusTotalPages, 
			_ => 0, 
		};
	}

	public void LoadMyMultiplayerRanking(IGame.GameType gameType, int difficulty)
	{
		LoadMultiplayerRankings(gameType, difficulty, (CNetworkManager.network.LocalPlayerInfo as CPlayerInfoSteam).PlayerID);
	}

	public void LoadMultiplayerRankings(IGame.GameType gameType, int difficulty, int pageId, Action<MultiplayerRankingsPage, MultiplayerRankingsEntry> ReturnComplete = null)
	{
		StartCoroutine(LoadMultiplayerRankingsCo(gameType, difficulty, string.Empty, pageId, ReturnComplete));
	}

	public void LoadMultiplayerRankings(IGame.GameType gameType, int difficulty, string playerID, int pageIndex = -1, Action<MultiplayerRankingsPage, MultiplayerRankingsEntry> ReturnComplete = null)
	{
		StartCoroutine(LoadMultiplayerRankingsCo(gameType, difficulty, playerID, pageIndex, ReturnComplete));
	}

	private IEnumerator LoadMultiplayerRankingsCo(IGame.GameType gameType, int difficulty, string playerID, int pageIndex, Action<MultiplayerRankingsPage, MultiplayerRankingsEntry> ReturnComplete = null)
	{
		WWW www = new WWW(mpVersusGameRankingsURL + "?rnd=" + UnityEngine.Random.Range(0, 9999999) + ((playerID.Length <= 0) ? string.Empty : ("&steamID=" + playerID)) + ((pageIndex <= -1) ? string.Empty : ("&page=" + pageIndex)) + "&count=" + entriesPerPage + "&v=2" + ((gameType != IGame.GameType.CoopMP) ? string.Empty : ("&type=coop&difficulty=" + difficulty)));
		yield return www;
		if (www.isDone && string.IsNullOrEmpty(www.error))
		{
			string result = www.text;
			JSONNode nodeMsg = JSON.Parse(result);
			UpdateTotalPages(gameType, difficulty, nodeMsg["totalPages"].AsInt);
			int resultantPageId = nodeMsg["page"].AsInt;
			MultiplayerRankingsPage page = PopulatePage(gameType, difficulty, resultantPageId, nodeMsg["scores"].AsArray);
			MultiplayerRankingsEntry targetRankingEntry = null;
			if (playerID.Length > 0)
			{
				int targetRank = nodeMsg["rank"].AsInt;
				targetRankingEntry = new MultiplayerRankingsEntry
				{
					name = string.Empty,
					rank = ((targetRank != 0) ? targetRank : (-1)),
					rating = nodeMsg["score"].AsInt
				};
				if (playerID == (CNetworkManager.network.LocalPlayerInfo as CPlayerInfoSteam).PlayerID)
				{
					targetRankingEntry = SetMyRank(gameType, difficulty, targetRankingEntry);
					if (targetRankingEntry.rank > 100)
					{
						LoadMultiplayerRankings(gameType, difficulty, 0);
					}
				}
			}
			ReturnComplete?.Invoke(page, targetRankingEntry);
		}
		else
		{
			UnityEngine.Debug.LogError("Error game info: " + www.error);
		}
	}

	private MultiplayerRankingsEntry SetMyRank(IGame.GameType gameType, int difficulty, MultiplayerRankingsEntry targetRankingEntry)
	{
		switch (gameType)
		{
		case IGame.GameType.VersusMP:
			myVersusRankingEntry.rank = targetRankingEntry.rank;
			myVersusRankingEntry.rating = targetRankingEntry.rating;
			return myVersusRankingEntry;
		case IGame.GameType.CoopMP:
			myCoopRankingEntries[difficulty].rank = targetRankingEntry.rank;
			myCoopRankingEntries[difficulty].rating = targetRankingEntry.rating;
			return myCoopRankingEntries[difficulty];
		default:
			return null;
		}
	}

	private void UpdateTotalPages(IGame.GameType gameType, int difficulty, int totalPages)
	{
		switch (gameType)
		{
		case IGame.GameType.CoopMP:
			coopTotalPages[difficulty] = totalPages;
			break;
		case IGame.GameType.VersusMP:
			versusTotalPages = totalPages;
			break;
		}
	}

	private MultiplayerRankingsPage PopulatePage(IGame.GameType gameType, int difficulty, int pageId, JSONArray dataList)
	{
		MultiplayerRankingsPage multiplayerRankingsPage = null;
		switch (gameType)
		{
		case IGame.GameType.VersusMP:
			multiplayerRankingsPage = versusPages[pageId];
			break;
		case IGame.GameType.CoopMP:
			multiplayerRankingsPage = coopPages[difficulty][pageId];
			break;
		}
		multiplayerRankingsPage.isLoaded = true;
		multiplayerRankingsPage.entries.Clear();
		int num = entriesPerPage * pageId;
		for (int i = 0; i < dataList.Count; i++)
		{
			JSONArray asArray = dataList[i].AsArray;
			int result = 0;
			switch (gameType)
			{
			case IGame.GameType.VersusMP:
				int.TryParse(asArray[1], out result);
				multiplayerRankingsPage.entries.Add(new MultiplayerRankingsEntry
				{
					rank = num + i + 1,
					name = asArray[0],
					rating = result
				});
				break;
			case IGame.GameType.CoopMP:
				int.TryParse(asArray[2], out result);
				multiplayerRankingsPage.entries.Add(new MultiplayerRankingsEntry
				{
					rank = num + i + 1,
					name = string.Concat(asArray[0], " & ", asArray[1]),
					rating = result
				});
				break;
			}
		}
		return multiplayerRankingsPage;
	}

	public void GetPage(IGame.GameType gameType, int difficulty, int pageIndex, Action<MultiplayerRankingsPage> returnPage)
	{
		List<MultiplayerRankingsPage> list = new List<MultiplayerRankingsPage>();
		switch (gameType)
		{
		case IGame.GameType.VersusMP:
			list = versusPages;
			break;
		case IGame.GameType.CoopMP:
			list = coopPages[difficulty];
			break;
		}
		if (pageIndex < list.Count)
		{
			MultiplayerRankingsPage multiplayerRankingsPage = list[pageIndex];
			if (multiplayerRankingsPage.isLoaded)
			{
				returnPage(multiplayerRankingsPage);
				return;
			}
			LoadMultiplayerRankings(gameType, difficulty, string.Empty, pageIndex, delegate(MultiplayerRankingsPage resPage, MultiplayerRankingsEntry resEntry)
			{
				returnPage(resPage);
			});
		}
		else
		{
			returnPage(null);
		}
	}

	public void ClearPage(int pageIndex)
	{
		if (pageIndex < versusPages.Count)
		{
			versusPages[pageIndex].isLoaded = false;
		}
	}

	public void ClearAllPages()
	{
		for (int i = 0; i < versusPages.Count; i++)
		{
			ClearPage(i);
		}
	}
}
