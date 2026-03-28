// Extracted from Monolith
	private enum ReplaySpeed
	{
		PAUSED = 0,
		PLAY = 4,
		FAST = 8,
		SUPER_FAST = 15
	}

	public float countryChangeSpeed = 1f;

	public string nonSimianShareLink = "http://www.ndemiccreations.com/en/25-plague-inc-evolved";

	[Header("Evolution History UI")]
	public GameObject techHistoryItemPrefab;

	public GameObject abilityHistoryItemPrefab;

	public UIGrid historyGrid;

	[Header("Chat")]
	public Transform chatHolder;

	public CChatOverlay chatOverlayPfb;

	[Header("UI Elements")]
	public UILabel replayTurnLabel;

	public UILabel mainTitle;

	public UILabel resultTitle;

	public UILabel resultDescription;

	public UIButton retry;

	public UIButton exit;

	public UISprite background;

	public UILabel shareMessageLabel;

	public GameObject zombieParent;

	public UILabel p1_nameText;

	public UILabel p2_nameText;

	public UILabel p1_healthyText;

	public UILabel p1_infectedText;

	public UILabel p1_deadText;

	public UILabel zombieText;

	public UILabel p2_healthyText;

	public UILabel p2_infectedText;

	public UILabel p2_deadText;

	public UILabel p2_zombieText;

	public UIImageButton shareFacebook;

	public UIImageButton shareEmail;

	public UIImageButton shareTwitter;

	public UIImageButton restartReplay;

	public UIButton pauseReplay;

	public UIButton playReplay;

	public UIButton fastReplay;

	public UIButton superFastReplay;

	public UIToggle pauseReplayTgl;

	public UIToggle playReplayTgl;

	public UIToggle fastReplayTgl;

	public UIToggle superFastReplayTgl;

	public GameObject replayButtonContainer;

	public GameObject noReplayAvailableContainer;

	public GameObject graphParent;

	public GameObject graphButtons;

	public GameObject mapParent;

	public UIButton togglePlayerView;

	public UIButton switchReplayGraph;

	public UIButton switchReplayMiniGraph;

	public UILabel p1LogOverlay;

	public UILabel p2LogOverlay;

	public GraphRenderer miniGraphRenderer;

	private CConfirmOverlay confirm;

	private bool replayStarted;

	private float countryChange;

	private int lastReplayTurn = -1;

	private int lastEventTurn = -1;

	private int lastEventFound;

	private float restartTime;

	private List<Disease> playerDiseases;

	private Disease disease_p1;

	private Disease disease_p2;

	private string socialTxt = string.Empty;

	private Coroutine process;

	private int currentPlayerViewing;

	private Action<CActionManager.ActionType> inputSpeed1Action;

	private Action<CActionManager.ActionType> inputSpeed2Action;

	private Action<CActionManager.ActionType> inputSpeed3Action;

	private bool bothDiseasesCured;

	private int dominantPlayer = -1;

	private int winningPlayer = -1;

	public CChatOverlay chatOverlay { get; private set; }

	public CUIManager.Unlock Unlocked { get; set; }

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(retry.onClick, OnClickRetry);
		retry.isEnabled = false;
		EventDelegate.Set(exit.onClick, OnClickExit);
		inputSpeed1Action = delegate
		{
			SetReplaySpeed(ReplaySpeed.PLAY);
		};
		inputSpeed2Action = delegate
		{
			SetReplaySpeed(ReplaySpeed.FAST);
		};
		inputSpeed3Action = delegate
		{
			SetReplaySpeed(ReplaySpeed.SUPER_FAST);
		};
		CActionManager.instance.AddListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
		CActionManager.instance.AddListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
		CActionManager.instance.AddListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
		CActionManager.instance.AddListener("INPUT_CONTINUE", PressContinue, base.gameObject);
		confirm = CUIManager.instance.redConfirmOverlay;
	}

	public override void Setup()
	{
		base.Setup();
		if ((bool)chatOverlayPfb && chatOverlay == null && !CGameManager.IsAIGame)
		{
			chatOverlay = UnityEngine.Object.Instantiate(chatOverlayPfb);
			chatOverlay.transform.parent = chatHolder;
			chatOverlay.transform.localPosition = Vector3.zero;
			chatOverlay.transform.localScale = Vector3.one;
		}
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			chatOverlay.Init(CGameManager.game, isShowChatItemBG: true, isInitOpen: false, 0, string.Empty);
			chatOverlay.Clear();
			playerDiseases = GetPlayerDiseases();
			disease_p1 = playerDiseases[0];
			disease_p2 = playerDiseases[1];
			currentPlayerViewing = 0;
			graphParent.SetActive(value: false);
			graphButtons.SetActive(value: false);
			mapParent.SetActive(value: true);
			if (CNetworkManager.network.IsServer)
			{
				retry.isEnabled = true;
			}
			CacheGameOutcome();
			AddHandlers();
			UpdateDiseaseUI();
			UpdateGameOutcomeUI();
			Camera_Zoom.instance.SetCameraToDefault();
			UpdateReplayDataUI();
			if (process != null)
			{
				StopCoroutine(process);
			}
			process = StartCoroutine(UpdateEvolutionHistoryUI());
			if (Unlocked.disease.HasValue || Unlocked.gene != null)
			{
				CUIManager.instance.ShowUnlockPopup(Unlocked);
			}
		}
		else
		{
			RemoveHandlers();
		}
	}

	private void Update()
	{
		if (playerDiseases == null)
		{
			return;
		}
		Disease diseaseForCurrentPlayer = GetDiseaseForCurrentPlayer();
		Disease diseaseForOtherPlayer = GetDiseaseForOtherPlayer();
		countryChange -= Time.deltaTime;
		if (countryChange < 0f)
		{
			countryChange += countryChangeSpeed;
			if ((bool)CInterfaceManager.instance)
			{
				CInterfaceManager.instance.UpdateCountryState();
			}
			p1_nameText.text = diseaseForCurrentPlayer.name;
			p1_healthyText.text = diseaseForCurrentPlayer.totalUninfected.ToString();
			p1_infectedText.text = diseaseForCurrentPlayer.totalInfected.ToString();
			p1_deadText.text = diseaseForCurrentPlayer.totalKilled.ToString();
			p2_nameText.text = diseaseForOtherPlayer.name;
			p2_healthyText.text = diseaseForOtherPlayer.totalUninfected.ToString();
			p2_infectedText.text = diseaseForOtherPlayer.totalInfected.ToString();
			p2_deadText.text = diseaseForOtherPlayer.totalKilled.ToString();
		}
		if (World.instance == null || !replayStarted)
		{
			return;
		}
		if (lastReplayTurn != World.instance.DiseaseTurn)
		{
			lastReplayTurn = World.instance.DiseaseTurn;
			replayTurnLabel.text = CLocalisationManager.GetText("FE_EndGame_Days").Replace("%days", lastReplayTurn.ToString());
		}
		if (lastEventTurn >= World.instance.eventTurn)
		{
			return;
		}
		for (int i = lastEventTurn; i < World.instance.eventTurn; i++)
		{
			List<ReplayData.ReplayEvent> replayEvents = CGameManager.game.ReplayData.replayEvents;
			List<ReplayData.ReplayEvent> list = null;
			for (int j = lastEventFound; j < replayEvents.Count; j++)
			{
				if (replayEvents[j].eventTurn == i)
				{
					if (list == null)
					{
						list = new List<ReplayData.ReplayEvent>();
					}
					list.Add(replayEvents[j]);
					lastEventFound = j;
				}
				else if (replayEvents[j].eventTurn <= i)
				{
				}
			}
			if (list == null)
			{
				continue;
			}
			foreach (ReplayData.ReplayEvent item in list)
			{
				if (item.type == ReplayData.ReplayEventType.TECH_EVOLVED || item.type == ReplayData.ReplayEventType.TECH_DEEVOLVED)
				{
					Technology technology = GetDiseaseForCurrentPlayer().GetTechnology(item.param);
					string newValue = technology.name;
					string tagName = ((item.type != ReplayData.ReplayEventType.TECH_EVOLVED) ? "MP_Replay_Tech_Devolved" : "MP_Replay_Tech_Evolved");
					if (item.diseaseID == playerDiseases[0].id)
					{
						UILabel uILabel = p1LogOverlay;
						uILabel.text = uILabel.text + CLocalisationManager.GetText(tagName).Replace("%tech", newValue) + "\n";
					}
					else
					{
						UILabel uILabel2 = p2LogOverlay;
						uILabel2.text = uILabel2.text + CLocalisationManager.GetText(tagName).Replace("%tech", newValue) + "\n";
					}
				}
			}
		}
		lastEventTurn = World.instance.eventTurn;
	}

	private void PressContinue(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			chatOverlay.Toggle();
		}
	}

	public void OnClickShareFacebook()
	{
		CSocialShare.instance.ShareMessageFacebook(GetMessage(), GetLink());
	}

	public void OnClickShareEmail()
	{
		CSocialShare.instance.ShareMessageEmail(GetMessage(), GetLink());
	}

	public void OnClickShareTwitter()
	{
		CSocialShare.instance.ShareMessageTwitter(GetMessage(), GetLink());
	}

	public void OnClickRetry()
	{
		StartCoroutine(RunRetrySequence());
	}

	public void OnClickExit()
	{
		IGameScreen screen = CUIManager.instance.GetScreen("MainMenuScreen");
		string value = null;
		if (CGameManager.game.CurrentLoadedScenario != null)
		{
			if (CGameManager.gameType == IGame.GameType.Official)
			{
				value = "Menu_Sub_Official";
			}
			else if (CGameManager.gameType == IGame.GameType.Custom)
			{
				value = "Menu_Sub_Custom";
			}
		}
		bool flag = false;
		if (CGameManager.gameType == IGame.GameType.SpeedRun)
		{
			flag = true;
		}
		bool isMultiplayerGame = CGameManager.IsMultiplayerGame;
		CNetworkManager.network.TerminateAndReinitialise();
		CGameManager.ClearGame();
		DynamicMusic.instance.FadeOut();
		CUIManager.instance.SetupScreens();
		if (!string.IsNullOrEmpty(value))
		{
			CUIManager.instance.ClearHistory();
			List<IGameSubScreen> list = new List<IGameSubScreen>();
			list.Add(screen.GetSubScreen("Main_Sub_Main"));
			CUIManager.instance.SaveBreadcrumb(screen, list);
			list.Clear();
			list.Add(screen.GetSubScreen("Main_Sub_NewGame"));
			CUIManager.instance.SaveBreadcrumb(screen, list);
			list.Add(screen.GetSubScreen(value));
			CUIManager instance = CUIManager.instance;
			List<IGameSubScreen> list2 = list;
			instance.SetActiveScreen(screen, 0f, 0f, list2);
		}
		else if (flag)
		{
			CUIManager.instance.ClearHistory();
			List<IGameSubScreen> list3 = new List<IGameSubScreen>();
			list3.Add(screen.GetSubScreen("Main_Sub_Main"));
			CUIManager.instance.SaveBreadcrumb(screen, list3);
			list3.Clear();
			list3.Add(screen.GetSubScreen("Main_Sub_NewGame"));
			CUIManager.instance.SaveBreadcrumb(screen, list3);
			list3.Add(screen.GetSubScreen("Menu_Sub_Speedrun"));
			CUIManager instance2 = CUIManager.instance;
			List<IGameSubScreen> list2 = list3;
			instance2.SetActiveScreen(screen, 0f, 0f, list2);
		}
		else if (isMultiplayerGame)
		{
			CUIManager.instance.ClearHistory();
			List<IGameSubScreen> list4 = new List<IGameSubScreen>();
			list4.Add(screen.GetSubScreen("Main_Sub_Main"));
			CUIManager.instance.SaveBreadcrumb(screen, list4);
			list4.Clear();
			list4.Add(screen.GetSubScreen("MultiplayerLobby"));
			CUIManager instance3 = CUIManager.instance;
			List<IGameSubScreen> list2 = list4;
			instance3.SetActiveScreen(screen, 0f, 0f, list2);
		}
		else
		{
			CUIManager.instance.SetActiveScreen(screen, 0f, 0f);
		}
	}

	public void OnClickPauseReplay()
	{
		CGameManager.game.SetSpeed(0);
	}

	public void OnClickPlayReplay()
	{
		CGameManager.game.SetSpeed(4);
	}

	public void OnClickFastReplay()
	{
		CGameManager.game.SetSpeed(8);
	}

	public void OnClickSuperFastReplay()
	{
		CGameManager.game.SetSpeed(15);
	}

	private void SetReplaySpeed(ReplaySpeed speed)
	{
		pauseReplayTgl.value = speed == ReplaySpeed.PAUSED;
		playReplayTgl.value = speed == ReplaySpeed.PLAY;
		fastReplayTgl.value = speed == ReplaySpeed.FAST;
		superFastReplayTgl.value = speed == ReplaySpeed.SUPER_FAST;
		CGameManager.game.SetSpeed((int)speed);
	}

	public void OnClickRestartReplay()
	{
		if (CGameManager.game.HasReplayData && Time.realtimeSinceStartup - restartTime > 1f && replayStarted && lastReplayTurn > 0)
		{
			lastEventTurn = -1;
			lastEventFound = 0;
			InitEvoLogs();
			replayStarted = false;
			restartTime = Time.realtimeSinceStartup;
			CInterfaceManager.instance.Cleanup();
			replayTurnLabel.text = CLocalisationManager.GetText("FE_EndGame_Days").Replace("%days", "0");
			Invoke("StartReplay", 0.1f);
		}
	}

	private void OnPlayerViewClicked()
	{
		currentPlayerViewing = ((currentPlayerViewing != 1) ? 1 : 0);
		UpdateDiseaseUI();
		UpdateGameOutcomeUI();
		UpdateReplayDataUI();
		if (process != null)
		{
			StopCoroutine(process);
		}
		process = StartCoroutine(UpdateEvolutionHistoryUI());
	}

	private void OnSwitchReplayGraphClicked()
	{
		ToggleGraph();
	}

	private void StartReplay()
	{
		CGameManager.game.ReplayGame();
		SetReplaySpeed(ReplaySpeed.PLAY);
		playerDiseases = GetPlayerDiseases();
		replayStarted = true;
		restartTime = Time.realtimeSinceStartup;
	}

	private void ToggleGraph()
	{
		if (mapParent.activeSelf)
		{
			RefreshData();
			graphParent.SetActive(value: true);
			graphButtons.SetActive(value: true);
			OpenAllAccordianGroups(b: true);
			mapParent.SetActive(value: false);
		}
		else if (!CGameManager.game.HasReplayData)
		{
			CConfirmOverlay cConfirmOverlay = confirm;
			CConfirmOverlay.PressDelegate pressA = delegate
			{
				confirm.Hide();
			};
			cConfirmOverlay.ShowLocalised("IG_Cloud_Save_Replay_Title", "IG_Cloud_Save_Replay_Text", "OK", null, pressA);
		}
		else
		{
			graphParent.SetActive(value: false);
			graphButtons.SetActive(value: false);
			mapParent.SetActive(value: true);
		}
	}

	private Disease GetDiseaseForCurrentPlayer()
	{
		return playerDiseases[currentPlayerViewing];
	}

	private Disease GetDiseaseForOtherPlayer()
	{
		int index = ((currentPlayerViewing == 0) ? 1 : 0);
		return playerDiseases[index];
	}

	private void AddHandlers()
	{
		EventDelegate.Add(retry.onClick, OnClickRetry);
		EventDelegate.Add(exit.onClick, OnClickExit);
		EventDelegate.Add(shareFacebook.onClick, OnClickShareFacebook);
		EventDelegate.Add(shareTwitter.onClick, OnClickShareTwitter);
		EventDelegate.Add(shareEmail.onClick, OnClickShareEmail);
		EventDelegate.Add(restartReplay.onClick, OnClickRestartReplay);
		EventDelegate.Add(pauseReplay.onClick, OnClickPauseReplay);
		EventDelegate.Add(playReplay.onClick, OnClickPlayReplay);
		EventDelegate.Add(fastReplay.onClick, OnClickFastReplay);
		EventDelegate.Add(superFastReplay.onClick, OnClickSuperFastReplay);
		EventDelegate.Add(togglePlayerView.onClick, OnPlayerViewClicked);
		EventDelegate.Add(switchReplayGraph.onClick, OnSwitchReplayGraphClicked);
		EventDelegate.Add(switchReplayMiniGraph.onClick, OnSwitchReplayGraphClicked);
	}

	private void RemoveHandlers()
	{
		EventDelegate.Remove(retry.onClick, OnClickRetry);
		EventDelegate.Remove(exit.onClick, OnClickExit);
		EventDelegate.Remove(shareFacebook.onClick, OnClickShareFacebook);
		EventDelegate.Remove(shareTwitter.onClick, OnClickShareTwitter);
		EventDelegate.Remove(shareEmail.onClick, OnClickShareEmail);
		EventDelegate.Remove(restartReplay.onClick, OnClickRestartReplay);
		EventDelegate.Remove(pauseReplay.onClick, OnClickPauseReplay);
		EventDelegate.Remove(playReplay.onClick, OnClickPlayReplay);
		EventDelegate.Remove(fastReplay.onClick, OnClickFastReplay);
		EventDelegate.Remove(superFastReplay.onClick, OnClickSuperFastReplay);
		EventDelegate.Remove(togglePlayerView.onClick, OnPlayerViewClicked);
		EventDelegate.Remove(switchReplayGraph.onClick, OnSwitchReplayGraphClicked);
		EventDelegate.Remove(switchReplayMiniGraph.onClick, OnSwitchReplayGraphClicked);
	}

	private void UpdateDiseaseUI()
	{
		bool active = GetDiseaseForCurrentPlayer().diseaseType == Disease.EDiseaseType.NECROA;
		zombieParent.SetActive(active);
	}

	private void CacheGameOutcome()
	{
		Disease diseaseForCurrentPlayer = GetDiseaseForCurrentPlayer();
		Disease diseaseForOtherPlayer = GetDiseaseForOtherPlayer();
		bothDiseasesCured = diseaseForCurrentPlayer.cureFlag && diseaseForOtherPlayer.cureFlag;
		if (diseaseForCurrentPlayer is MPDisease)
		{
			if ((diseaseForCurrentPlayer as MPDisease).currentScore >= (diseaseForOtherPlayer as MPDisease).currentScore)
			{
				dominantPlayer = diseaseForCurrentPlayer.id;
			}
			else if ((diseaseForOtherPlayer as MPDisease).currentScore >= (diseaseForCurrentPlayer as MPDisease).currentScore)
			{
				dominantPlayer = diseaseForOtherPlayer.id;
			}
		}
		if (World.instance.winner != null)
		{
			winningPlayer = World.instance.winner.id;
		}
		else
		{
			winningPlayer = -1;
		}
	}

	private void UpdateGameOutcomeUI()
	{
		Disease diseaseForCurrentPlayer = GetDiseaseForCurrentPlayer();
		Disease diseaseForOtherPlayer = GetDiseaseForOtherPlayer();
		replayTurnLabel.text = CLocalisationManager.GetText("FE_EndGame_Days").Replace("%days", "0");
		bool flag = currentPlayerViewing == dominantPlayer;
		if ((bothDiseasesCured && flag) || diseaseForCurrentPlayer.id == winningPlayer)
		{
			background.spriteName = "Red_Bg_01";
			mainTitle.text = CLocalisationManager.GetText("FE_EndGame_MainTitle_Victory");
			resultTitle.text = CLocalisationManager.GetText("FE_EndGame_Title_Victory");
			if (diseaseForCurrentPlayer.daysToGameWin <= 0)
			{
				socialTxt = GetSocialText(((CGameManager.gameType != IGame.GameType.VersusMP) ? "MP_Coop" : "MP") + "_Social_End_Game_Win");
				resultDescription.text = CLocalisationManager.GetText("FE_EndGame_Victory_Default_2").Replace("%name", diseaseForCurrentPlayer.name);
				Scenario currentLoadedScenario = CGameManager.game.CurrentLoadedScenario;
				if (currentLoadedScenario != null && !string.IsNullOrEmpty(currentLoadedScenario.scenarioInformation.scenEndGameTagline) && currentLoadedScenario.scenarioInformation.scenEndGameTagline != "0")
				{
					resultDescription.text = CLocalisationManager.GetText(currentLoadedScenario.scenarioInformation.scenEndGameTagline).Replace("%@", diseaseForCurrentPlayer.name);
				}
				if (currentLoadedScenario != null && !string.IsNullOrEmpty(currentLoadedScenario.scenarioInformation.scenEndGameScreenTitlePc) && currentLoadedScenario.scenarioInformation.scenEndGameScreenTitlePc != "0")
				{
					mainTitle.text = CLocalisationManager.GetText(currentLoadedScenario.scenarioInformation.scenEndGameScreenTitlePc).Replace("%@", diseaseForCurrentPlayer.name);
				}
			}
			else
			{
				socialTxt = GetSocialText(((CGameManager.gameType != IGame.GameType.VersusMP) ? "MP_Coop" : "MP") + "_Social_End_Game_Win");
				resultDescription.text = CLocalisationManager.GetText("FE_EndGame_Victory_Default_2").Replace("%name", diseaseForCurrentPlayer.name);
			}
		}
		else
		{
			background.spriteName = "Blue_Bg_01";
			mainTitle.text = CLocalisationManager.GetText("FE_EndGame_MainTitle_Defeat");
			resultTitle.text = CLocalisationManager.GetText("FE_EndGame_Title_Defeat");
			socialTxt = GetSocialText(((CGameManager.gameType != IGame.GameType.VersusMP) ? "MP_Coop" : "MP") + "_Social_End_Game_Lose");
		}
		p1_healthyText.text = GetDiseaseForCurrentPlayer().totalUninfected.ToString();
		p1_infectedText.text = GetDiseaseForCurrentPlayer().totalInfected.ToString();
		p1_deadText.text = GetDiseaseForCurrentPlayer().totalDead.ToString();
		p2_healthyText.text = GetDiseaseForOtherPlayer().totalUninfected.ToString();
		p2_infectedText.text = GetDiseaseForOtherPlayer().totalInfected.ToString();
		p2_deadText.text = GetDiseaseForOtherPlayer().totalDead.ToString();
		shareMessageLabel.text = socialTxt;
		DrawGraph();
	}

	private void DrawGraph()
	{
		miniGraphRenderer.ResetGraphs();
		miniGraphRenderer.AddGraph("MP_Population_Small", miniGraphRenderer.areaGraphPrefab, new Dictionary<string, Color>
		{
			{ "Dead", deadColor },
			{ "P1_Infected", p1InfectedColor },
			{ "Joint_Infected", jointInfectedColor },
			{ "P2_Infected", p2InfectedColor },
			{ "Healthy", healthyColor }
		});
		Graph graph = miniGraphRenderer.Graphs["MP_Population_Small"];
		Disease forDisease = playerDiseases[0];
		Disease forDisease2 = playerDiseases[1];
		List<GameStats> history = CGameManager.game.GetHistory(forDisease);
		List<GameStats> history2 = CGameManager.game.GetHistory(forDisease2);
		ProcessedStats result = new ProcessedStats();
		ProcessedStats result2 = new ProcessedStats();
		RecycleStatsContainer(ref result, history.Count);
		ProcessStats(ref result, history);
		RecycleStatsContainer(ref result2, history2.Count);
		ProcessStats(ref result2, history2);
		float[] yData = result.infected.ToArray();
		float[] yData2 = result2.infected.ToArray();
		float[] yData3 = result.shared.ToArray();
		float[] yData4 = result.dead.ToArray();
		graph.Datasets["Healthy"].XData = result.scale.ToArray();
		graph.Datasets["Healthy"].YData = result.healthy.ToArray();
		graph.Datasets["P2_Infected"].XData = result.scale.ToArray();
		graph.Datasets["P2_Infected"].YData = yData2;
		graph.Datasets["Joint_Infected"].XData = result.scale.ToArray();
		graph.Datasets["Joint_Infected"].YData = yData3;
		graph.Datasets["P1_Infected"].XData = result.scale.ToArray();
		graph.Datasets["P1_Infected"].YData = yData;
		graph.Datasets["Dead"].XData = result.scale.ToArray();
		graph.Datasets["Dead"].YData = yData4;
		graph.Valid = graph.Refresh();
	}

	private void ProcessStats(ref ProcessedStats result, List<GameStats> stats)
	{
		if (stats.Count != 0)
		{
			for (int i = 0; i < stats.Count; i++)
			{
				MPGameStats mPGameStats = (MPGameStats)stats[i];
				result.scale[i] = mPGameStats.turn;
				result.infectivity[i] = Mathf.Clamp(mPGameStats.infectiousness, 0, 200);
				result.severity[i] = Mathf.Clamp(mPGameStats.severity, 0, 200);
				result.lethality[i] = Mathf.Clamp(mPGameStats.lethality, 0, 200);
				result.geneticDomination[i] = mPGameStats.geneticDomination;
				Population population = new Population(mPGameStats, Population.Type.Multiplayer);
				result.healthy[i] = population.Fudged[Population.Demographic.Healthy];
				result.infected[i] = population.Fudged[Population.Demographic.Infected];
				result.dead[i] = population.Fudged[Population.Demographic.Dead];
				result.shared[i] = population.Fudged[Population.Demographic.Shared];
			}
		}
	}

	private void RecycleStatsContainer(ref ProcessedStats result, int toSize)
	{
		if (result == null)
		{
			result = new ProcessedStats();
		}
		while (result.scale.Count < toSize)
		{
			result.scale.Add(0f);
			result.cureProgressFullValues.Add(0f);
			result.cureProgressValues.Add(0f);
			result.cureRequirements.Add(0f);
			result.cureRequirementsFullValues.Add(0f);
			result.dead.Add(0f);
			result.healthy.Add(0f);
			result.infected.Add(0f);
			result.infectivity.Add(0f);
			result.lethality.Add(0f);
			result.severity.Add(0f);
			result.zombie.Add(0f);
			result.geneticDomination.Add(0f);
			result.shared.Add(0f);
		}
	}

	private void UpdateReplayDataUI()
	{
		WorldMapController.instance.SetSelectedCountry();
		if (CGameManager.game.HasReplayData)
		{
			replayButtonContainer.SetActive(value: true);
			noReplayAvailableContainer.SetActive(value: false);
			Invoke("StartReplay", 0.1f);
		}
		else if (mapParent.activeSelf)
		{
			replayButtonContainer.SetActive(value: false);
			noReplayAvailableContainer.SetActive(value: true);
			RefreshData();
			ToggleGraph();
		}
		InitEvoLogs();
	}

	private void InitEvoLogs()
	{
		CNetworkSteam cNetworkSteam = CNetworkManager.network as CNetworkSteam;
		p1LogOverlay.text = CLocalisationManager.GetText("MP_Tech_Activity_Log_Header").Replace("%name", cNetworkSteam.PlayerInfos[0].name) + "\n-----------------\n";
		if (cNetworkSteam.PlayerInfos.Count > 1)
		{
			p2LogOverlay.text = CLocalisationManager.GetText("MP_Tech_Activity_Log_Header").Replace("%name", cNetworkSteam.PlayerInfos[1].name) + "\n-----------------\n";
		}
		else
		{
			p2LogOverlay.text = "In Dev test mode - second player is fake.";
		}
	}

	private IEnumerator UpdateEvolutionHistoryUI()
	{
		ClearEvolutionHistoryItems();
		List<History> allHistory = null;
		if (World.instance is MPWorld)
		{
			allHistory = new List<History>(((MPWorld)World.instance).allHistory);
		}
		else if (World.instance is CoopWorld)
		{
			allHistory = new List<History>(((CoopWorld)World.instance).allHistory);
		}
		allHistory.Sort((History a, History b) => a.sort - b.sort);
		for (int i = 0; i < allHistory.Count; i++)
		{
			History history = allHistory[i];
			MPEndscreenTechHex instance2 = null;
			instance2 = ((!(history is TechHistory)) ? NGUITools.AddChild(historyGrid.gameObject, abilityHistoryItemPrefab).GetComponent<MPEndscreenTechHex>() : NGUITools.AddChild(historyGrid.gameObject, techHistoryItemPrefab).GetComponent<MPEndscreenTechHex>());
			instance2.SetHistory(history, history.disease == disease_p1);
			instance2.name = i.ToString();
		}
		historyGrid.Reposition();
		yield return null;
		historyGrid.Reposition();
	}

	private void ClearEvolutionHistoryItems()
	{
		for (int i = 0; i < historyGrid.transform.childCount; i++)
		{
			UnityEngine.Object.Destroy(historyGrid.transform.GetChild(i).gameObject);
		}
	}

	private IEnumerator RunRetrySequence()
	{
		uint existingDifficulty = CGameManager.game.Difficulty;
		Disease p1Disease = playerDiseases[0];
		Disease p2Disease = playerDiseases[1];
		CGameManager.ClearGame();
		CGameManager.InitialiseGame(CGameManager.gameType);
		CNetworkManager.InitialiseSteam();
		yield return null;
		IGame mpGame = CGameManager.game;
		yield return new WaitForSeconds(1f);
		mpGame.CreateGame();
		mpGame.Difficulty = existingDifficulty;
		mpGame.AddDisease(p1Disease.name, p1Disease.diseaseType, null, 0);
		mpGame.AddDisease(p2Disease.name, p2Disease.diseaseType, null, 0);
		mpGame.ConnectGameSession();
		yield return null;
		CInterfaceManager.instance.SetupOnlineGame();
		CInterfaceManager.instance.InitialiseCountryViews();
		yield return null;
		World.instance.SetNexus(p1Disease, p1Disease.nexus);
		World.instance.SetNexus(p2Disease, p2Disease.nexus);
	}

	private string GetSocialText(string toLocalise)
	{
		string text = CLocalisationManager.GetText(toLocalise);
		text = text.Replace("%player1", GetDiseaseForCurrentPlayer().diseaseName);
		text = text.Replace("%player2", GetDiseaseForOtherPlayer().diseaseName);
		text = text.Replace("%plague1", CGameManager.GetDiseaseName(GetDiseaseForCurrentPlayer().diseaseType));
		text = text.Replace("%plague2", CGameManager.GetDiseaseName(GetDiseaseForOtherPlayer().diseaseType));
		return text.Replace("%days", GetDiseaseForCurrentPlayer().turnNumber.ToString());
	}

	private string GetMessage()
	{
		return socialTxt;
	}

	private string GetLink()
	{
		return nonSimianShareLink;
	}
}
