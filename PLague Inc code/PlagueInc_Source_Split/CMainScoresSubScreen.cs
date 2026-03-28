// Extracted from Monolith
public class CMainScoresSubScreen : CMainSubScreen
{
	public static CMainScoresSubScreen instance;

	public UIDropdownPopupList modeList;

	public UIDropdownPopupList plagueList;

	public UIDropdownPopupList scenarioList;

	public UIDropdownPopupList rankList;

	public UIDropdownPopupList difficultyList;

	public GameObject rankingParent;

	public GameObject plagueParent;

	public GameObject scenarioParent;

	public GameObject difficultyParent;

	public GameObject refreshing;

	public UITable scoreParent;

	public ScoreObject scoreTemplate;

	[Header("Multiplayer")]
	public UITexture mpAvatarTexture;

	public UIButton mpRefreshButton;

	public GameObject mpPagesObject;

	public UILabel mpCurrentPageLabel;

	public UILabel mpTotalPagesLabel;

	public UIButton mpPrevPageButton;

	public UIButton mpNextPageButton;

	public GameObject mpViewerRankObject;

	public UILabel mpRankLabel;

	public UISprite mpBadgeSprite;

	public UIButton mpGoToRankButton;

	private int mpVersusCurrentPageIndex = -1;

	private Dictionary<int, int> mpCoopCurrentPageIndex;

	private float jumpToScrollOnLoaded = -1f;

	private bool isFromStartup;

	private List<ScoreObject> scores = new List<ScoreObject>();

	public static Dictionary<ERank, string> RankNames = new Dictionary<ERank, string>
	{
		{
			ERank.Global,
			null
		},
		{
			ERank.Friends,
			"FE_Ranking_Friends"
		},
		{
			ERank.User,
			"FE_Ranking_Global"
		}
	};

	private IGame.GameType modeType;

	private Disease.EDiseaseType plagueType;

	private ERank rankType = ERank.Friends;

	private string scenarioType = "black_death";

	private int difficulty = 1;

	public UIScrollBar scrollBar;

	private List<IScores.Score> highScores = new List<IScores.Score>();

	public override void Initialise()
	{
		base.Initialise();
		instance = this;
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		GetModeList(list, list2);
		modeList.AddListElements(null, list, list2);
		modeList.SetByValue(modeType.ToString());
		list.Clear();
		list2.Clear();
		GetDiseaseList(list, list2);
		plagueList.AddListElements(null, list, list2);
		plagueList.SetByValue(plagueType.ToString());
		list.Clear();
		list2.Clear();
		GetRankList(list, list2);
		rankList.AddListElements(null, list, list2);
		rankList.SetByValue(rankType.ToString());
		list.Clear();
		list2.Clear();
		GetScenarioList(list, list2);
		scenarioList.AddListElements(null, list, list2);
		scenarioList.SetByValue(scenarioType);
		list.Clear();
		list2.Clear();
		GetDifficultyList(list, list2);
		difficultyList.AddListElements(null, list, list2);
		difficultyList.SetByValue(difficulty.ToString());
		EventDelegate.Set(modeList.onSelect, SelectMode);
		EventDelegate.Set(plagueList.onSelect, SelectDisease);
		EventDelegate.Set(scenarioList.onSelect, SelectScenario);
		EventDelegate.Set(rankList.onSelect, SelectRank);
		EventDelegate.Set(difficultyList.onSelect, SelectDifficulty);
		EventDelegate.Set(mpRefreshButton.onClick, RefreshMultiplayer);
		EventDelegate.Set(mpPrevPageButton.onClick, DoPreviousPage);
		EventDelegate.Set(mpNextPageButton.onClick, DoNextPage);
		EventDelegate.Set(mpGoToRankButton.onClick, delegate
		{
			GoToMyRank();
		});
		mpCoopCurrentPageIndex = new Dictionary<int, int>();
		for (int i = 0; i < CGameManager.GetCoopDifficulties().Count; i++)
		{
			mpCoopCurrentPageIndex.Add(CGameManager.GetCoopDifficulties()[i], 0);
		}
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			if (IsMultiplayer())
			{
				isFromStartup = true;
				modeList.SetByValue(modeType.ToString());
			}
			else
			{
				RefreshScores();
			}
			SetDropdownsAndUI();
		}
	}

	private void GetDifficultyList(List<string> names, IList<string> vals)
	{
		List<int> coopDifficulties = CGameManager.GetCoopDifficulties();
		for (int i = 0; i < coopDifficulties.Count; i++)
		{
			vals.Add(coopDifficulties[i].ToString());
			names.Add(CGameManager.Difficulties[coopDifficulties[i]]);
		}
	}

	public void GetModeList(List<string> names, IList<string> vals)
	{
		vals.Add(IGame.GameType.Classic.ToString());
		vals.Add(IGame.GameType.SpeedRun.ToString());
		vals.Add(IGame.GameType.Official.ToString());
		vals.Add(IGame.GameType.VersusMP.ToString());
		vals.Add(IGame.GameType.CoopMP.ToString());
		names.Add(CGameManager.GameTypeNames[IGame.GameType.Classic]);
		names.Add(CGameManager.GameTypeNames[IGame.GameType.SpeedRun]);
		names.Add(CGameManager.GameTypeNames[IGame.GameType.Official]);
		names.Add(CGameManager.GameTypeNames[IGame.GameType.VersusMP]);
		names.Add(CGameManager.GameTypeNames[IGame.GameType.CoopMP]);
	}

	public void GetDiseaseList(IList<string> names, IList<string> vals)
	{
		List<Disease.EDiseaseType> enumList = CUtils.GetEnumList<Disease.EDiseaseType>();
		for (int i = 0; i < enumList.Count; i++)
		{
			names.Add(CGameManager.GetDiseaseName(enumList[i]));
			vals.Add(enumList[i].ToString());
		}
	}

	public void GetRankList(List<string> names, List<string> vals)
	{
		vals.Add(ERank.Friends.ToString());
		vals.Add(ERank.User.ToString());
		names.Add(RankNames[ERank.Friends]);
		names.Add(RankNames[ERank.User]);
	}

	public void GetScenarioList(List<string> names, List<string> vals)
	{
		foreach (ScenarioInformation officialScenario in CGameManager.OfficialScenarios)
		{
			vals.Add(officialScenario.id);
			names.Add(officialScenario.scenTitle);
		}
	}

	private bool IsMultiplayer()
	{
		return modeType == IGame.GameType.VersusMP || modeType == IGame.GameType.CoopMP;
	}

	public void SetDropdownsAndUI()
	{
		mpRefreshButton.gameObject.SetActive(IsMultiplayer());
		mpPagesObject.gameObject.SetActive(value: false);
		mpViewerRankObject.gameObject.SetActive(IsMultiplayer());
		if (IsMultiplayer())
		{
			rankingParent.SetActive(value: false);
			plagueParent.SetActive(value: false);
			scenarioParent.SetActive(value: false);
			difficultyParent.SetActive(modeType == IGame.GameType.CoopMP);
			mpAvatarTexture.mainTexture = CNetworkManager.network.LocalPlayerInfo.largeAvatar;
			RefreshMyRank();
			mpBadgeSprite.spriteName = CNetworkManager.network.LocalPlayerInfo.GetHighestMultiplayerBadge(modeType, difficulty);
		}
		else
		{
			rankingParent.gameObject.SetActive(value: true);
			bool flag = modeType == IGame.GameType.Official;
			plagueParent.SetActive(!flag);
			scenarioParent.SetActive(flag);
			difficultyParent.SetActive(value: false);
		}
	}

	public string GetLeaderboardName()
	{
		if (modeType == IGame.GameType.Official)
		{
			return modeType.ToString().ToLower() + "_" + scenarioType.ToUpper();
		}
		return modeType.ToString().ToLower() + "_" + plagueType.ToString().ToUpper();
	}

	private int GetCurrentPageIndex()
	{
		if (modeType == IGame.GameType.VersusMP)
		{
			return mpVersusCurrentPageIndex;
		}
		if (modeType == IGame.GameType.CoopMP)
		{
			return mpCoopCurrentPageIndex[difficulty];
		}
		return 0;
	}

	private void SetCurrentPageIndex(int val)
	{
		if (modeType == IGame.GameType.VersusMP)
		{
			mpVersusCurrentPageIndex = val;
		}
		else if (modeType == IGame.GameType.CoopMP)
		{
			mpCoopCurrentPageIndex[difficulty] = val;
		}
	}

	private void SelectMode()
	{
		IGame.GameType gameType = (IGame.GameType)(int)Enum.Parse(typeof(IGame.GameType), UIDropdownPopupList.current.value);
		bool flag = modeType != gameType;
		modeType = gameType;
		if (IsMultiplayer())
		{
			if (GetCurrentPageIndex() < 0)
			{
				SetCurrentPageIndex(0);
			}
			RefreshPageButtons();
		}
		else
		{
			SetCurrentPageIndex(-1);
		}
		SetDropdownsAndUI();
		if (isFromStartup && IsMultiplayer())
		{
			GoToMyRank(isForce: true);
			isFromStartup = false;
		}
		else
		{
			RefreshScores();
		}
	}

	private void RefreshScores()
	{
		RefreshPageButtons();
		SetRefreshing();
		if (IsMultiplayer())
		{
			int pageIndex = ((modeType != IGame.GameType.CoopMP) ? mpVersusCurrentPageIndex : mpCoopCurrentPageIndex[difficulty]);
			MultiplayerRankings.instance.LoadMultiplayerRankings(modeType, (modeType == IGame.GameType.CoopMP) ? difficulty : 0, (CNetworkManager.network.LocalPlayerInfo as CPlayerInfoSteam).PlayerID, pageIndex, delegate(MultiplayerRankingsPage page, MultiplayerRankingsEntry entry)
			{
				RefreshMyRank();
				List<IScores.Score> list = new List<IScores.Score>();
				for (int i = 0; i < page.entries.Count; i++)
				{
					MultiplayerRankingsEntry multiplayerRankingsEntry = page.entries[i];
					list.Add(new IScores.Score
					{
						game = IGame.GameType.VersusMP,
						rank = multiplayerRankingsEntry.rank,
						name = multiplayerRankingsEntry.name,
						score = multiplayerRankingsEntry.rating,
						isUser = (multiplayerRankingsEntry.rank == MultiplayerRankings.instance.GetMyRankingEntry(modeType, difficulty).rank)
					});
				}
				SetScores(list);
				mpPagesObject.gameObject.SetActive(value: true);
			});
		}
		else
		{
			CGameManager.scores.LoadLeaderboardData(GetLeaderboardName(), rankType, SetScores);
		}
	}

	public void PreselectMode(IGame.GameType gameMode)
	{
		modeType = gameMode;
	}

	private void SetRefreshing()
	{
		for (int i = 0; i < scores.Count; i++)
		{
			scores[i].gameObject.SetActive(value: false);
		}
		refreshing.SetActive(value: true);
	}

	private void SelectDisease()
	{
		plagueType = (Disease.EDiseaseType)(int)Enum.Parse(typeof(Disease.EDiseaseType), UIDropdownPopupList.current.value);
		CGameManager.scores.LoadLeaderboardData(GetLeaderboardName(), rankType, SetScores);
		SetRefreshing();
	}

	private void SelectScenario()
	{
		scenarioType = UIDropdownPopupList.current.value;
		CGameManager.scores.LoadLeaderboardData(GetLeaderboardName(), rankType, SetScores);
		SetRefreshing();
	}

	private void SelectRank()
	{
		rankType = (ERank)(int)Enum.Parse(typeof(ERank), UIDropdownPopupList.current.value);
		CGameManager.scores.LoadLeaderboardData(GetLeaderboardName(), rankType, SetScores);
		SetRefreshing();
	}

	private void SelectDifficulty()
	{
		difficulty = int.Parse(UIDropdownPopupList.current.value);
		RefreshMultiplayer();
	}

	private void RefreshMultiplayer()
	{
		MultiplayerRankings.instance.ClearAllPages();
		RefreshPageButtons();
		RefreshScores();
	}

	private void RefreshMyRank()
	{
		MultiplayerRankingsEntry myRankingEntry = MultiplayerRankings.instance.GetMyRankingEntry(modeType, difficulty);
		IPlayerInfo localPlayerInfo = CNetworkManager.network.LocalPlayerInfo;
		int num = 0;
		if (modeType == IGame.GameType.CoopMP)
		{
			switch (difficulty)
			{
			case 0:
				num = localPlayerInfo.playerStats.MP_Coop_BestScore_v4_0;
				break;
			case 1:
				num = localPlayerInfo.playerStats.MP_Coop_BestScore_v4_1;
				break;
			case 2:
				num = localPlayerInfo.playerStats.MP_Coop_BestScore_v4_2;
				break;
			}
		}
		else
		{
			num = localPlayerInfo.playerStats.MP_HighestRating;
		}
		mpRankLabel.text = CLocalisationManager.GetText("FE_Top_Score") + ": " + num;
		mpGoToRankButton.gameObject.SetActive(myRankingEntry.rank > -1);
	}

	private void DoPreviousPage()
	{
		ChangePageIndex(-1);
	}

	private void DoNextPage()
	{
		ChangePageIndex(1);
	}

	private void SetPageIndex(int pageIndex)
	{
		SetCurrentPageIndex(pageIndex);
		ChangePageIndex(0);
	}

	private void ChangePageIndex(int change)
	{
		SetCurrentPageIndex(GetCurrentPageIndex() + change);
		if (GetCurrentPageIndex() < 0)
		{
			SetCurrentPageIndex(0);
		}
		if (GetCurrentPageIndex() >= MultiplayerRankings.instance.GetTotalPages(modeType, difficulty))
		{
			SetCurrentPageIndex(MultiplayerRankings.instance.GetTotalPages(modeType, difficulty) - 1);
		}
		RefreshPageButtons();
		RefreshScores();
	}

	private void RefreshPageButtons()
	{
		mpPrevPageButton.gameObject.SetActive(GetCurrentPageIndex() > 0);
		mpNextPageButton.gameObject.SetActive(GetCurrentPageIndex() < MultiplayerRankings.instance.GetTotalPages(modeType, difficulty) - 1);
		if (mpCurrentPageLabel != null)
		{
			mpCurrentPageLabel.text = (GetCurrentPageIndex() + 1).ToString();
		}
		if (mpTotalPagesLabel != null)
		{
			mpTotalPagesLabel.text = MultiplayerRankings.instance.GetTotalPages(modeType, difficulty).ToString();
		}
	}

	private void GoToMyRank(bool isForce = false)
	{
		if (MultiplayerRankings.instance.GetMyRankingEntry(modeType, difficulty).rank > -1)
		{
			float num = (float)MultiplayerRankings.instance.GetMyRankingEntry(modeType, difficulty).rank / (float)MultiplayerRankings.instance.entriesPerPage;
			int num2 = Mathf.FloorToInt(num);
			float value = num % 1f - 0.01f;
			if (num2 != GetCurrentPageIndex() || isForce)
			{
				SetPageIndex(num2);
				jumpToScrollOnLoaded = value;
			}
			else
			{
				scrollBar.value = value;
			}
		}
		else if (isForce)
		{
			SetPageIndex(0);
		}
	}

	public void SetScores(List<IScores.Score> scores)
	{
		highScores.Clear();
		if (scores == null || scores.Count < 1)
		{
			UnityEngine.Debug.Log("Zero scores found, defaulting to global");
			CGameManager.scores.LoadLeaderboardData(GetLeaderboardName(), ERank.Global, SetGlobalScores);
		}
		else
		{
			refreshing.SetActive(value: false);
			highScores = scores;
			RelistScores();
		}
	}

	public void SetGlobalScores(List<IScores.Score> scores)
	{
		highScores.Clear();
		refreshing.SetActive(value: false);
		if (scores == null || scores.Count < 1)
		{
			UnityEngine.Debug.Log("Zero scores found");
			return;
		}
		highScores = scores;
		RelistScores();
	}

	private void RelistScores()
	{
		ScoreObject scoreObject = null;
		int i;
		for (i = 0; i < highScores.Count; i++)
		{
			if (i < scores.Count)
			{
				scoreObject = scores[i];
				scoreObject.gameObject.SetActive(value: true);
			}
			else
			{
				scoreObject = NGUITools.AddChild(scoreParent.gameObject, scoreTemplate.gameObject).GetComponent<ScoreObject>();
				scores.Add(scoreObject);
			}
			IScores.Score score = highScores[i];
			if (score.game == IGame.GameType.VersusMP)
			{
				scoreObject.SetData(score.GetRank().ToString(), score.GetName(), string.Empty, score.GetScore().ToString(), score.isUser);
			}
			else
			{
				scoreObject.SetData(score.GetPercentageRank() + "%", score.GetName(), string.Empty, score.GetScore().ToString(), score.isUser);
			}
		}
		scoreParent.Reposition();
		scrollBar.value = 0f;
		for (; i < scores.Count; i++)
		{
			scores[i].gameObject.SetActive(value: false);
		}
		if (jumpToScrollOnLoaded > -1f)
		{
			if (jumpToScrollOnLoaded > 0.15f)
			{
				StartCoroutine(DoDelayedScrollbar(jumpToScrollOnLoaded));
			}
			jumpToScrollOnLoaded = -1f;
		}
	}

	private IEnumerator DoDelayedScrollbar(float amount)
	{
		yield return null;
		scrollBar.value = amount;
	}
}
