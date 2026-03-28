// Extracted from Monolith
	private enum PlayerSummaryMode
	{
		PlagueDetails,
		Stats
	}

	private const int EDITING_DURATION_SECS = 60;

	private const int READY_DURATION_SECS = 10;

	private const int CONFIG_REFRESH_WAIT_TIME = 240;

	private const int CONFIG_REFRESH_ACTIVE_GAMES = 5;

	internal IGame.GameType gameType;

	private int nextRefreshTime = 999999;

	private int currentLobbyPlayers;

	private bool hasMeReadied;

	private bool hasOppReadied;

	private bool arePlayersReady;

	private bool hasInvitedFriend;

	public GameParameters lobbyParams;

	private UIState currentUIState;

	private UIState prevUIState;

	private IPlayerInfo myPlayer;

	private IPlayerInfo opponentPlayer;

	private string previewOpponentName;

	private Disease.EDiseaseType previewOpponentDisease;

	private Gene[] previewOpponentGenes;

	private PlayerSummaryMode currentPlayerSummaryMode;

	private bool isTogglingPlayerSummaryMode;

	public LobbyTipBarUI infoBarUI;

	public LobbyGameModeStatusUI gameModeStatusUI;

	public LobbyPlayerMySlotUI myPlayerSlotUI;

	public LobbyPlayerOpponentSlotUI opponentPlayerSlotUI;

	public LobbyPlagueEditorUI plagueEditorUI;

	public UILabel activeGamesLabel;

	public Texture2D opponentPlayerAIAvatar;

	[Header("Animations")]
	public Animator mainLobbyAnimator;

	public AnimatorOverrideController lobbyCoopFriendsAnimController;

	public AnimatorOverrideController lobbyCoopPracticeAnimController;

	public AnimatorOverrideController lobbyCoopQuickMatchAnimController;

	public RuntimeAnimatorController lobbyVersusController;

	public LobbyTipBarAnim lobbyTipBarAnim;

	[Header("Rankings")]
	public MultiplayerRankingsWidget rankingsWidget;

	private DateTime startSearchingTimeStamp;

	private DateTime startLastSearchTimeStamp;

	private DateTime startEditingCountdownTimeStamp;

	private DateTime startFinalReadiedCountdownTimeStamp;

	private TimeSpan editingDuration;

	private TimeSpan readyDuration;

	private bool hasGameStarted;

	private bool hasRefreshedConfig;

	private string lastPlayerPlayed = string.Empty;

	private bool isAIGame;

	private int p1Difficulty = 1;

	private int p2Difficulty = 1;

	private int currentRatingDifferential;

	private List<Disease.EDiseaseType> availableDiseases;

	private List<Gene> availableGenes;

	private int ndemicStatsActiveGames;

	private float ndemicStatsWaitTimes = -1f;

	private int ndemicWaitTimeRetrievalCount;

	private Coroutine pingNdemicActiveGamesCo;

	private Coroutine pingNdemicWaitTimeCo;

	private CNetworkSteam network;

	private IGame game;

	public static MultiplayerLobbyScreen instance;

	private string debugText = string.Empty;

	private Coroutine _recordFindLobbyTime;

	private float gameFindStartTime;

	private float lastClickMark;

	public override void Initialise()
	{
		base.Initialise();
		network = CNetworkManager.network as CNetworkSteam;
		editingDuration = TimeSpan.FromSeconds(60.0);
		readyDuration = TimeSpan.FromSeconds(10.0);
		InitUIHandlers();
		lobbyParams = new GameParameters();
		lobbyParams.multiplayerGameVersion = network.GameNetworkVersion;
		lobbyParams.friendMode = INetwork.FriendMode.Public;
		lobbyParams.numberOfPlayers = 2;
	}

	private void OnEnable()
	{
		CNetworkSteam cNetworkSteam = CNetworkManager.network as CNetworkSteam;
		if (cNetworkSteam != null)
		{
			cNetworkSteam.onNetworkStateChanged += network_onNetworkStateChanged;
			cNetworkSteam.onUserStatsReceived = (CNetworkSteam.OnUserStatsReceived)Delegate.Combine(cNetworkSteam.onUserStatsReceived, new CNetworkSteam.OnUserStatsReceived(network_onUserStatsReceived));
			cNetworkSteam.onGameVersionMismatch = (CNetworkSteam.OnGameVersionMismatch)Delegate.Combine(cNetworkSteam.onGameVersionMismatch, new CNetworkSteam.OnGameVersionMismatch(network_onGameVersionMismatch));
		}
	}

	private void OnDisable()
	{
		CNetworkSteam cNetworkSteam = CNetworkManager.network as CNetworkSteam;
		if (cNetworkSteam != null)
		{
			cNetworkSteam.onNetworkStateChanged -= network_onNetworkStateChanged;
			cNetworkSteam.onUserStatsReceived = (CNetworkSteam.OnUserStatsReceived)Delegate.Remove(cNetworkSteam.onUserStatsReceived, new CNetworkSteam.OnUserStatsReceived(network_onUserStatsReceived));
			cNetworkSteam.onGameVersionMismatch = (CNetworkSteam.OnGameVersionMismatch)Delegate.Remove(cNetworkSteam.onGameVersionMismatch, new CNetworkSteam.OnGameVersionMismatch(network_onGameVersionMismatch));
		}
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			debugText = string.Empty;
			LobbyDebug("****SET ACTIVE - GAME TYPE:" + gameType);
			if (gameType != IGame.GameType.VersusMP && gameType != IGame.GameType.CoopMP)
			{
				gameType = IGame.GameType.CoopMP;
			}
			if (gameType == IGame.GameType.VersusMP)
			{
				MultiplayerRankings.instance.LoadMyMultiplayerRanking(gameType, 0);
			}
			else if (gameType == IGame.GameType.CoopMP)
			{
				MultiplayerRankings.instance.LoadMyMultiplayerRanking(gameType, 0);
				MultiplayerRankings.instance.LoadMyMultiplayerRanking(gameType, 1);
				MultiplayerRankings.instance.LoadMyMultiplayerRanking(gameType, 2);
			}
			isAIGame = false;
			CGameManager.ClearGame();
			CGameManager.InitialiseGame(gameType);
			CGameManager.game.SetGameParameters(lobbyParams);
			availableGenes = new List<Gene>
			{
				new Gene
				{
					id = "_empty",
					geneName = "MP_Empty_Gene_Title",
					geneDescription = "MP_Empty_Gene_Description"
				}
			};
			availableGenes.AddRange(DataImporter.ImportGenes(CGameManager.LoadGameText("Genes/genes")));
			availableDiseases = new List<Disease.EDiseaseType>
			{
				Disease.EDiseaseType.BACTERIA,
				Disease.EDiseaseType.VIRUS,
				Disease.EDiseaseType.FUNGUS,
				Disease.EDiseaseType.PARASITE,
				Disease.EDiseaseType.BIO_WEAPON
			};
			startEditingCountdownTimeStamp = DateTime.MaxValue;
			plagueEditorUI.SetToDefaults();
			plagueEditorUI.Init(gameType, availableDiseases, availableGenes);
			ResetDifficultyToggles();
			lobbyTipBarAnim.Init(gameType);
			UpdatePlayerSummaryMode(PlayerSummaryMode.PlagueDetails);
			startSearchingTimeStamp = DateTime.Now;
			hasGameStarted = false;
			myPlayer = CNetworkManager.network.LocalPlayerInfo;
			opponentPlayer = null;
			StartCoroutine(InitHostPlayerSlot());
			network_onNetworkStateChanged((CNetworkManager.network as CNetworkSteam).NetworkState);
			if (pingNdemicActiveGamesCo != null)
			{
				StopCoroutine(pingNdemicActiveGamesCo);
			}
			pingNdemicActiveGamesCo = StartCoroutine(GetNdemicActiveGames());
		}
		else
		{
			DestroyGame();
			if (pingNdemicActiveGamesCo != null)
			{
				StopCoroutine(pingNdemicActiveGamesCo);
			}
			if (pingNdemicWaitTimeCo != null)
			{
				StopCoroutine(pingNdemicWaitTimeCo);
			}
		}
	}

	public void SetGameType(IGame.GameType gameType)
	{
		this.gameType = gameType;
	}

	public void CreateGame()
	{
		LobbyDebug(string.Concat("CreateGame - gameType:", gameType, ", game:", game));
		if (!(game != null))
		{
			game = CGameManager.InitialiseGame(gameType);
			game.SetGameParameters(lobbyParams);
		}
	}

	private void DestroyGame()
	{
		game = null;
	}

	private IEnumerator GetNdemicActiveGames()
	{
		while (true)
		{
			NdemicAnalytics.GetEvent(NdemicAnalytics.EventTypeGet.ActiveGames, delegate(string res)
			{
				ndemicStatsActiveGames = 0;
				int.TryParse(res, out ndemicStatsActiveGames);
				ndemicStatsActiveGames = Mathf.CeilToInt((float)ndemicStatsActiveGames * 1.43702f + 3f);
				activeGamesLabel.text = ndemicStatsActiveGames.ToString();
			});
			yield return new WaitForSeconds(10f);
		}
	}

	private void RetrieveNdemicWaitTime()
	{
		NdemicAnalytics.GetEvent(NdemicAnalytics.EventTypeGet.WaitTimes, delegate(string res)
		{
			ndemicStatsWaitTimes = -1f;
			float.TryParse(res, out ndemicStatsWaitTimes);
			UpdateAvgWaitTime();
			if (ndemicWaitTimeRetrievalCount == 0)
			{
				if (pingNdemicWaitTimeCo != null)
				{
					StopCoroutine(pingNdemicWaitTimeCo);
				}
				pingNdemicWaitTimeCo = StartCoroutine(GetNdemicWaitTimeCo());
			}
		});
	}

	private IEnumerator GetNdemicWaitTimeCo()
	{
		while (true)
		{
			float time = 20f;
			if (ndemicWaitTimeRetrievalCount == 0)
			{
				LobbyDebug("---ndemicStatsWaitTimes:" + ndemicStatsWaitTimes);
				time = 20f + UnityEngine.Random.Range(0f, 10f + ndemicStatsWaitTimes / 10f);
			}
			ndemicWaitTimeRetrievalCount++;
			LobbyDebug("INITIAL WAIT TIME TIME:" + time + ", ndemicStatsWaitTimes:" + ndemicStatsWaitTimes);
			yield return new WaitForSeconds(time);
			RetrieveNdemicWaitTime();
		}
	}

	private void UpdateAvgWaitTime()
	{
		if (ndemicWaitTimeRetrievalCount >= 1 && ndemicStatsWaitTimes > 0f && ndemicStatsWaitTimes < 480f)
		{
			string empty = string.Empty;
			float num = ndemicStatsWaitTimes;
			empty = ((!(num < 120f)) ? (CLocalisationManager.GetText("MP_Under") + " " + Mathf.FloorToInt(num / 60f) + " " + CLocalisationManager.GetText("MP_Minutes")) : (CLocalisationManager.GetText("MP_Under") + " 2 " + CLocalisationManager.GetText("MP_Minutes")));
			opponentPlayerSlotUI.avgWaitTimeLabel.text = CLocalisationManager.GetText("MP_Average_Wait_Time") + " " + empty;
		}
		else
		{
			opponentPlayerSlotUI.avgWaitTimeLabel.text = CLocalisationManager.GetText("MP_Average_Wait_Time") + " " + CLocalisationManager.GetText("MP_Calculating");
		}
	}

	private void network_onNetworkStateChanged(CNetworkManager.ENetworkState newState)
	{
		LobbyDebug("Lobby[" + base.gameObject.activeSelf + "] newState:" + newState);
		if (!base.gameObject.activeSelf)
		{
			return;
		}
		switch (newState)
		{
		case CNetworkManager.ENetworkState.Idle:
			currentLobbyPlayers = 0;
			UpdateUIState(UIState.LobbyEntrance);
			StopCoroutine("TryConnectGameSession");
			break;
		case CNetworkManager.ENetworkState.InLobby:
		{
			CNetworkSteam cNetworkSteam = CNetworkManager.network as CNetworkSteam;
			LobbyDebug(string.Concat("GetCurrentLobbyType():", cNetworkSteam.LobbyHandler.GetCurrentLobbyType(), ", network.LobbyHandler.ConnectedLobbyMembers.Count:", cNetworkSteam.LobbyHandler.ConnectedLobbyMembers.Count));
			if (cNetworkSteam.LobbyHandler.GetCurrentLobbyType() == INetwork.FriendMode.Friends)
			{
				lobbyParams.friendMode = INetwork.FriendMode.Friends;
				mainLobbyAnimator.runtimeAnimatorController = ((gameType != IGame.GameType.VersusMP) ? lobbyCoopFriendsAnimController : lobbyVersusController);
				if (cNetworkSteam.LobbyHandler.ConnectedLobbyMembers.Count == 2)
				{
					UpdateUIState(UIState.ConnectingToFriend);
				}
				else
				{
					UpdateUIState(UIState.WaitingForFriends);
				}
			}
			StopCoroutine("TryConnectGameSession");
			break;
		}
		case CNetworkManager.ENetworkState.InGame:
			OnOpponentValidated();
			break;
		case CNetworkManager.ENetworkState.JoinLobbyFailed:
			SetNextLobbyRefreshTime();
			break;
		default:
			StopCoroutine("TryConnectGameSession");
			break;
		}
	}

	private void network_onUserStatsReceived(CSteamID steamID)
	{
		LobbyDebug("network_onUserStatsReceived - steamID:" + steamID);
	}

	private void network_onGameVersionMismatch(bool isOlder)
	{
		LobbyDebug("network_onSteamGameVersionMismatch - isOlder:" + isOlder);
		ThrowMismatchMultiplayerVersionScreen();
	}

	private void Update()
	{
		network = CNetworkManager.network as CNetworkSteam;
		bool flag = null != network;
		if (network.IsOfflineGame)
		{
			return;
		}
		switch (network.NetworkState)
		{
		case CNetworkManager.ENetworkState.InLobby:
			if (network.NumberOfConnectedPlayers == 2)
			{
				if (currentLobbyPlayers != network.NumberOfConnectedPlayers)
				{
					OnOpponentJoined();
				}
			}
			else if (network.NumberOfConnectedPlayers == 1 && currentLobbyPlayers != network.NumberOfConnectedPlayers)
			{
				if (currentLobbyPlayers == 0)
				{
					OnCreatedLobby();
				}
				else
				{
					OnOpponentLeft();
				}
			}
			OnUpdateWaitingStatus();
			currentLobbyPlayers = network.NumberOfConnectedPlayers;
			break;
		case CNetworkManager.ENetworkState.InGame:
			if (network.NumberOfConnectedPlayers == 1)
			{
				if (currentLobbyPlayers != network.NumberOfConnectedPlayers)
				{
					OnOpponentLeft();
				}
			}
			else
			{
				OnUpdateReadyStatus();
			}
			currentLobbyPlayers = network.NumberOfConnectedPlayers;
			break;
		case CNetworkManager.ENetworkState.SearchingLobbies:
		case CNetworkManager.ENetworkState.JoinLobbyFailed:
			OnUpdateSearchingStatus();
			break;
		case CNetworkManager.ENetworkState.SearchLobbyTimeout:
		case CNetworkManager.ENetworkState.JoiningLobby:
		case CNetworkManager.ENetworkState.WaitingForReconnect:
			break;
		}
	}

	private void Awake()
	{
		instance = this;
	}

	public void LobbyDebug(string msg)
	{
		msg = "[" + DateTime.Now.ToString("hh:mm:ss fff") + "] " + msg;
		UnityEngine.Debug.Log(msg);
	}

	private void OnCreatedLobby()
	{
		LobbyDebug("OnCreatedLobby");
		SetNextLobbyRefreshTime();
	}

	private void OnUpdateSearchingStatus()
	{
		TimeSpan elapsed = DateTime.Now - startSearchingTimeStamp;
		opponentPlayerSlotUI.searchingTimeLabel.text = CLocalisationManager.GetText("MP_Finding_Match") + " " + FormatTimespan(elapsed);
		if (elapsed.TotalSeconds > (double)nextRefreshTime)
		{
			FindQuickMatch(isInitialSearch: false);
		}
	}

	private void OnUpdateWaitingStatus()
	{
		TimeSpan elapsed = DateTime.Now - startSearchingTimeStamp;
		int num = Mathf.FloorToInt(Time.realtimeSinceStartup - gameFindStartTime);
		if (num > 240 && ndemicStatsActiveGames > 5 && !hasRefreshedConfig)
		{
			hasRefreshedConfig = true;
			DynamicNewsLoader.instance.RefreshMultiplayerConfig();
		}
		else if (lobbyParams.friendMode == INetwork.FriendMode.Public)
		{
			opponentPlayerSlotUI.searchingTimeLabel.text = CLocalisationManager.GetText("MP_Finding_Match") + " " + FormatTimespan(elapsed);
			if (elapsed.TotalSeconds > (double)nextRefreshTime)
			{
				LobbyDebug("FindLobbyInBackground - spentWaiting.TotalSeconds:" + elapsed.TotalSeconds + ", nextRefreshTime:" + nextRefreshTime);
				currentRatingDifferential += CGameManager.multiplayerLobbyRatingSearchIncrement;
				FindQuickMatch(isInitialSearch: false);
			}
		}
		else
		{
			opponentPlayerSlotUI.searchingTimeLabel.text = CLocalisationManager.GetText("MP_P2_Slot_Status_Waiting_Friend");
		}
	}

	private void SetNextLobbyRefreshTime()
	{
		int num = UnityEngine.Random.Range(CGameManager.multiplayerLobbyMinRefresh, CGameManager.multiplayerLobbyMaxRefresh);
		LobbyDebug("SetNextLobbyRefreshTime() - advanceTime:" + num);
		if (num < 5)
		{
			num = 5;
		}
		nextRefreshTime += num;
	}

	private void OnOpponentJoined()
	{
		LobbyDebug("OnOpponentJoined - network.NumberOfConnectedPlayers:" + network.NumberOfConnectedPlayers);
		startEditingCountdownTimeStamp = DateTime.MaxValue;
		network.LobbyHandler.CancelFindLobby();
		nextRefreshTime = 9999999;
		StartCoroutine("TryConnectGameSession");
	}

	private void OnOpponentValidated()
	{
		LobbyDebug("OnOpponentValidated");
		hasGameStarted = false;
		hasOppReadied = false;
		hasMeReadied = false;
		arePlayersReady = false;
		if (lobbyParams.friendMode == INetwork.FriendMode.Public && startEditingCountdownTimeStamp == DateTime.MaxValue)
		{
			startEditingCountdownTimeStamp = DateTime.Now;
		}
		StartCoroutine(InitOpponentPlayerSlot());
		IPlayerInfo guestPlayerInfo = GetGuestPlayerInfo();
		if (guestPlayerInfo != null)
		{
			LobbyDebug("Guest joined: " + guestPlayerInfo.name + ", guest rating:" + guestPlayerInfo.playerStats.MP_Rating);
			CSoundManager.instance.PlaySFX("pause_request");
			int value = Mathf.FloorToInt(Time.realtimeSinceStartup - gameFindStartTime);
			if (network.LobbyHandler.GetCurrentLobbyType() == INetwork.FriendMode.Friends)
			{
				value = -1;
			}
			NdemicAnalytics.PostEvent(NdemicAnalytics.EventTypePost.GameStart, value, myPlayer.GetMultiplayerRating(), guestPlayerInfo.GetMultiplayerRating(), SteamUtils.GetIPCountry());
			UpdateUIState(UIState.WaitingToStart);
			UpdatePlayerSummaryMode(currentPlayerSummaryMode);
			if (gameType == IGame.GameType.CoopMP)
			{
				UpdateDifficulty(p1Difficulty);
			}
		}
		else
		{
			LobbyDebug("Guest could not be found");
			(CNetworkManager.network as CNetworkSteam).LobbyHandler.LeaveLobby();
			FindQuickMatch(isInitialSearch: true);
		}
	}

	private void OnOpponentLeft()
	{
		LobbyDebug("OnOpponentLeft - currentLobbyPlayers:" + currentLobbyPlayers + ", lobby:" + network.LobbyHandler.GetCurrentLobbyType());
		opponentPlayer = null;
		startEditingCountdownTimeStamp = DateTime.MaxValue;
		if (network.LobbyHandler.GetCurrentLobbyType() == INetwork.FriendMode.Friends)
		{
			CancelFromLobby();
			return;
		}
		NdemicAnalytics.PostEvent(NdemicAnalytics.EventTypePost.Disconnect, -1, -1, -1, string.Empty);
		Disease disease = CGameManager.localPlayerInfo.disease;
		CPlayerInfoSteam cPlayerInfoSteam = CGameManager.localPlayerInfo as CPlayerInfoSteam;
		NdemicAnalytics.RecordTechAnalytics(gameType, 0, cPlayerInfoSteam.PlayerID, cPlayerInfoSteam.name, cPlayerInfoSteam.GetMultiplayerRating(), isValidForStats: false, -1, disease?.technologies, disease?.genes, disease?.diseaseType ?? Disease.EDiseaseType.BACTERIA, (disease == null) ? string.Empty : disease.nexus.id, string.Empty, string.Empty);
		network.LobbyHandler.LeaveLobby();
		FindQuickMatch(isInitialSearch: true);
	}

	private void OnUpdateReadyStatus()
	{
		bool flag = hasMeReadied && hasOppReadied;
		if (arePlayersReady != flag && flag)
		{
			startFinalReadiedCountdownTimeStamp = DateTime.Now;
			UpdateUIState(UIState.PlayersReadied);
		}
		if ((hasMeReadied || hasOppReadied) && lobbyParams.friendMode == INetwork.FriendMode.Friends && startEditingCountdownTimeStamp == DateTime.MaxValue)
		{
			startEditingCountdownTimeStamp = DateTime.Now;
		}
		TimeSpan elapsed;
		if (flag)
		{
			elapsed = readyDuration - (DateTime.Now - startFinalReadiedCountdownTimeStamp);
			SetFixedDifficulty(GetDifficulty());
		}
		else
		{
			elapsed = editingDuration - (DateTime.Now - startEditingCountdownTimeStamp);
			if (gameType == IGame.GameType.VersusMP)
			{
				opponentPlayerSlotUI.editingInfo.SetActive(!hasOppReadied);
				opponentPlayerSlotUI.readyInfo.SetActive(hasOppReadied);
			}
			if (!hasMeReadied && !hasOppReadied)
			{
			}
		}
		string text = FormatSecondsTimespan(elapsed);
		if (elapsed.TotalSeconds <= 0.0)
		{
			if (flag)
			{
				if (!hasGameStarted)
				{
					StartCoroutine(StartGame());
				}
			}
			else if (!gameModeStatusUI.p1StatusToggle.value)
			{
				FinishEditPlague();
				gameModeStatusUI.p1StatusToggle.value = true;
			}
		}
		else if (elapsed.TotalSeconds <= 6000.0)
		{
			gameModeStatusUI.gameStatusPlaceholder.SetActive(value: false);
			gameModeStatusUI.gameStatusTimerLabel.gameObject.SetActive(value: true);
			gameModeStatusUI.gameStatusTimerLabel.text = text;
		}
		arePlayersReady = flag;
	}

	private IEnumerator TryConnectGameSession()
	{
		LobbyDebug("TryConnectGameSession - network.IsServer:" + network.IsServer);
		if (network.LobbyHandler.GetCurrentLobbyType() == INetwork.FriendMode.Friends)
		{
			UpdateUIState(UIState.ConnectingToFriend);
		}
		while (network.NetworkState != CNetworkManager.ENetworkState.InGame)
		{
			LobbyDebug("Trying to do ConnectGameSession - isServer: " + network.IsServer + ", currentLobbyId:" + network.LobbyHandler.CurrentLobbyID);
			LobbyDebug(string.Concat("------ gameType:", gameType, ", game:", game, ", CGameManager.gameType:", CGameManager.gameType));
			if (CGameManager.game.ConnectGameSession())
			{
				break;
			}
			yield return new WaitForSeconds(2f);
		}
	}

	private IEnumerator StartGame()
	{
		LobbyDebug("StartGame");
		hasGameStarted = true;
		lastPlayerPlayed = opponentPlayer.PlayerID;
		UpdateUIState(UIState.StartingGame);
		yield return new WaitForSeconds(0.1f);
		CGameManager.game.CreateMPGameSession(GetDiseaseName(), GetInsertedDiseaseType(), GetConvertedInsertedGenes(), GetDifficulty());
	}

	private IEnumerator InitHostPlayerSlot()
	{
		LobbyDebug("InitHostPlayerSlot");
		CNetworkSteam ntwrk = CNetworkManager.network as CNetworkSteam;
		while (null == ntwrk)
		{
			yield return false;
		}
		myPlayerSlotUI.diseaseNameInput.savedAs = "UIInput_MP_LobbyDiseaseName_" + ntwrk.LocalPlayerInfo.name;
		string defaultText = CLocalisationManager.GetText("MP_Name_Your_Plague");
		myPlayerSlotUI.diseaseNameInput.value = PlayerPrefs.GetString(myPlayerSlotUI.diseaseNameInput.savedAs, defaultText);
		myPlayerSlotUI.diseaseNameInput.defaultText = defaultText;
		myPlayerSlotUI.headerLabel.text = CLocalisationManager.GetText("MP_P1_Slot_Me").Replace("%name", CUtils.CharacterLimit(ntwrk.LocalPlayerInfo.name, 20, "..."));
		myPlayerSlotUI.badgeSprite.spriteName = ntwrk.LocalPlayerInfo.GetHighestMultiplayerBadge(gameType, GetDifficulty());
		RefreshMyPlayerPlagueSummary();
		while (null == ntwrk.LocalPlayerInfo.largeAvatar)
		{
			yield return false;
		}
		myPlayerSlotUI.avatar.mainTexture = ntwrk.LocalPlayerInfo.largeAvatar;
	}

	private void RefreshMyPlayerPlagueSummary()
	{
		myPlayerSlotUI.plagueDetailsUI.UpdatePlague(GetInsertedDiseaseType(), string.Empty, GetInsertedGenes(), 0);
	}

	private IEnumerator InitOpponentPlayerSlot()
	{
		UnityEngine.Debug.Log("INIT GUEST PLAYER SLOT");
		CNetworkSteam ntwrk = CNetworkManager.network as CNetworkSteam;
		while (null == ntwrk)
		{
			yield return false;
		}
		SteamLobbyHandler lobby = (CNetworkManager.network as CNetworkSteam).LobbyHandler;
		UnityEngine.Debug.Log("Check connected members: " + lobby.ConnectedLobbyMembers.Count);
		while (lobby.ConnectedLobbyMembers.Count < 2)
		{
			yield return false;
		}
		LobbyDebug("HAVE A GUEST!");
		string ID = ((!(lobby.ConnectedLobbyMembers[0] == (ntwrk.LocalPlayerInfo as CPlayerInfoSteam).steamID)) ? lobby.ConnectedLobbyMembers[0].m_SteamID.ToString() : lobby.ConnectedLobbyMembers[1].m_SteamID.ToString());
		opponentPlayer = ntwrk.GetPlayerInfo(ID);
		LobbyDebug("---opponentPlayer.played:" + opponentPlayer.playerStats.MP_GamesPlayed);
		opponentPlayerSlotUI.headerLabel.text = CLocalisationManager.GetText("MP_P2_Slot" + ((gameType != IGame.GameType.CoopMP) ? string.Empty : "_Coop")).Replace("%name", CUtils.CharacterLimit(opponentPlayer.name, 20, "..."));
		opponentPlayerSlotUI.badgeSprite.spriteName = opponentPlayer.GetHighestMultiplayerBadge(gameType, GetDifficulty());
		opponentPlayerSlotUI.badgeAnimator.SetTrigger((!isAIGame) ? "Badge_On" : "Badge_Off");
		while (null == opponentPlayer.largeAvatar)
		{
			yield return false;
		}
		opponentPlayerSlotUI.avatar.gameObject.SetActive(value: true);
		opponentPlayerSlotUI.avatar.mainTexture = opponentPlayer.largeAvatar;
		if (gameType == IGame.GameType.CoopMP)
		{
			opponentPlayerSlotUI.plagueDetailsUI.gameObject.SetActive(value: false);
			UpdateToggleAndDiseaseInfo();
		}
	}

	private void InitAIOpponentSlot()
	{
		string text = CLocalisationManager.GetText("MP_AI_Name");
		opponentPlayerSlotUI.headerLabel.text = text;
		opponentPlayerSlotUI.diseaseNameInput.defaultText = text;
		opponentPlayerSlotUI.plagueDetailsUI.UpdatePlague(GetAIInsertedDiseaseType(), GetAIDiseaseName(), GetAIConvertedInsertedGenes(), 1);
		opponentPlayerSlotUI.avatar.gameObject.SetActive(value: true);
		opponentPlayerSlotUI.avatar.mainTexture = opponentPlayerAIAvatar;
		opponentPlayerSlotUI.badgeAnimator.SetTrigger((!isAIGame) ? "Badge_On" : "Badge_Off");
	}

	public void ThrowConnectionErrorScreen()
	{
		IGameScreen screen = CUIManager.instance.GetScreen("MainMenuScreen");
		screen.HideAllSubScreens();
		screen.ShowInitialSubScreen();
		(screen as CMainMenuScreen).OnNetworkConnectionError();
	}

	public void ThrowMismatchMultiplayerVersionScreen()
	{
		CUIManager.instance.ClearHistory();
		CGameManager.ClearGame();
		DynamicMusic.instance.FadeOut();
		CUIManager.instance.SetupScreens();
		IGameScreen screen = CUIManager.instance.GetScreen("MainMenuScreen");
		List<IGameSubScreen> list = new List<IGameSubScreen>();
		list.Add(screen.GetSubScreen("Main_Sub_Main"));
		CUIManager.instance.SaveBreadcrumb(screen, list);
		list.Clear();
		list.Add(screen.GetSubScreen("MultiplayerLobby"));
		CUIManager.instance.SetActiveScreen(screen, 0f, 0f, list);
		CUIManager.instance.redSingleButtonConfirmOverlay.ShowLocalised("FE_Multiplayer_PopUp_Network_Connection_Error_Title", "FE_Multiplayer_PopUp_Network_Connection_Error_Text", "OK");
		CNetworkManager.network.TerminateAndReinitialise();
	}

	private void ClickPracticeMatch()
	{
		CUIManager.instance.SaveBreadcrumbCurrent();
		mainLobbyAnimator.runtimeAnimatorController = ((gameType != IGame.GameType.VersusMP) ? lobbyCoopPracticeAnimController : lobbyVersusController);
		isAIGame = true;
		UpdateUIState(UIState.StartingPractice);
		ResetDifficultyToggles();
		UpdateDifficultyPlayerIndicator(0);
		UpdateDifficultyPlayerIndicator(1);
		InitAIOpponentSlot();
	}

	private void StartPracticeMatch()
	{
		LobbyDebug("StartPracticeMatch: " + CGameManager.game);
		CreateGame();
		network.LobbyHandler.LeaveLobby();
		if (CGameManager.gameType == IGame.GameType.VersusMP)
		{
			MultiplayerGame multiplayerGame = CGameManager.game as MultiplayerGame;
			Analytics.Event("Start Verses Practice Match");
			multiplayerGame.CreatePracticeGame(GetDiseaseName(), GetInsertedDiseaseType(), GetConvertedInsertedGenes(), GetAIDiseaseName(), GetAIInsertedDiseaseType(), GetAIConvertedInsertedGenes());
		}
		else if (CGameManager.gameType == IGame.GameType.CoopMP)
		{
			CooperativeGame cooperativeGame = CGameManager.game as CooperativeGame;
			Analytics.Event("Start Coop Practice Match");
			cooperativeGame.CreatePracticeGame(GetDiseaseName(), GetInsertedDiseaseType(), GetConvertedInsertedGenes(), p1Difficulty, GetAIDiseaseName(), GetAIInsertedDiseaseType(), GetAIConvertedInsertedGenes());
		}
	}

	private void PressGoBack()
	{
		CUIManager.instance.ClearHistory();
		CUIManager.instance.SaveBreadcrumb(gameScreen, new List<IGameSubScreen> { gameScreen.GetSubScreen("Main_Sub_Main") });
		IGameSubScreen subScreen = gameScreen.GetSubScreen("Main_Sub_Multi");
		CUIManager.instance.SetSubScreen(subScreen);
	}

	public void PressQuickMatch()
	{
		CUIManager.instance.SaveBreadcrumbCurrent();
		mainLobbyAnimator.runtimeAnimatorController = ((gameType != IGame.GameType.VersusMP) ? lobbyCoopQuickMatchAnimController : lobbyVersusController);
		UpdateDifficulty(1);
		isAIGame = false;
		CreateGame();
		ndemicWaitTimeRetrievalCount = 0;
		RetrieveNdemicWaitTime();
		FindQuickMatch(isInitialSearch: true);
	}

	private void FindQuickMatch(bool isInitialSearch)
	{
		LobbyDebug("FindQuickMatch - isInitialSearch:" + isInitialSearch);
		if (!CNetworkManager.network.IsInternetAvailable)
		{
			nextRefreshTime = 9999999;
			ThrowConnectionErrorScreen();
			return;
		}
		lobbyParams.gameType = gameType;
		lobbyParams.hostPlayerID = CNetworkManager.network.LocalPlayerInfo.PlayerID;
		UnityEngine.Debug.Log("---lobbyParams.hostPlayerID:" + lobbyParams.hostPlayerID);
		lobbyParams.friendMode = INetwork.FriendMode.Public;
		lobbyParams.playerRating = CNetworkManager.network.LocalPlayerInfo.playerStats.MP_HighestRating;
		LobbyDebug("---my playerRating:" + lobbyParams.playerRating);
		if (isInitialSearch)
		{
			currentRatingDifferential = CGameManager.multiplayerLobbyRatingSearchStartBounds;
			startSearchingTimeStamp = DateTime.Now;
			nextRefreshTime = 0;
			if (_recordFindLobbyTime != null)
			{
				StopCoroutine(_recordFindLobbyTime);
			}
			_recordFindLobbyTime = StartCoroutine(RecordFindLobbyTime());
			hasRefreshedConfig = false;
		}
		SetNextLobbyRefreshTime();
		startLastSearchTimeStamp = DateTime.Now;
		UpdateUIState(UIState.SearchingForPlayers);
		network.LobbyHandler.FindLobby(lobbyParams, currentRatingDifferential, Time.realtimeSinceStartup - gameFindStartTime, lastPlayerPlayed, !isInitialSearch);
	}

	private IEnumerator RecordFindLobbyTime()
	{
		Analytics.Event("MP Attempt Find Lobby");
		gameFindStartTime = Time.realtimeSinceStartup;
		while (network.NetworkState == CNetworkManager.ENetworkState.SearchingLobbies)
		{
			yield return null;
		}
		if (network.NetworkState == CNetworkManager.ENetworkState.JoiningLobby || network.NetworkState == CNetworkManager.ENetworkState.InLobby)
		{
			float waitTime = Time.realtimeSinceStartup - gameFindStartTime;
			Analytics.Event("MP Wait Time", Mathf.FloorToInt(waitTime));
			Analytics.Event("MP Found Lobby", "Existing");
			yield break;
		}
		if (network.NetworkState == CNetworkManager.ENetworkState.CreatingLobby)
		{
			while (network.NetworkState == CNetworkManager.ENetworkState.CreatingLobby || network.NetworkState == CNetworkManager.ENetworkState.InLobby)
			{
				if (network.NumberOfConnectedPlayers > 1)
				{
					float waitTime2 = Time.realtimeSinceStartup - gameFindStartTime;
					Analytics.Event("MP Wait Time", Mathf.FloorToInt(waitTime2));
					Analytics.Event("MP Found Lobby", "Created");
					yield break;
				}
				yield return null;
			}
		}
		Analytics.Event("MP Find Fail", network.NetworkState.ToString());
	}

	private void CancelFromLobby()
	{
		LobbyDebug("CancelFromLobby");
		NdemicAnalytics.PostEvent(NdemicAnalytics.EventTypePost.Disconnect, -1, -1, -1, string.Empty);
		Disease disease = CGameManager.localPlayerInfo.disease;
		CPlayerInfoSteam cPlayerInfoSteam = CGameManager.localPlayerInfo as CPlayerInfoSteam;
		NdemicAnalytics.RecordTechAnalytics(gameType, 0, cPlayerInfoSteam.PlayerID, cPlayerInfoSteam.name, cPlayerInfoSteam.GetMultiplayerRating(), isValidForStats: false, -1, disease?.technologies, disease?.genes, disease?.diseaseType ?? Disease.EDiseaseType.BACTERIA, (disease == null) ? string.Empty : disease.nexus.id, string.Empty, string.Empty);
		CNetworkManager.network.TerminateAndReinitialise();
		UpdateUIState(UIState.LobbyEntrance);
	}

	private void UpdatePlayerSummaryMode(PlayerSummaryMode newMode)
	{
		LobbyDebug("UpdatePlayerSummaryMode - newMode:" + newMode);
		switch (newMode)
		{
		case PlayerSummaryMode.PlagueDetails:
			myPlayerSlotUI.slotAnimator.ResetTrigger("ShowStats");
			myPlayerSlotUI.slotAnimator.SetTrigger("ShowSummary");
			opponentPlayerSlotUI.slotAnimator.ResetTrigger("ShowStats");
			opponentPlayerSlotUI.slotAnimator.SetTrigger("ShowSummary");
			break;
		case PlayerSummaryMode.Stats:
			myPlayerSlotUI.slotAnimator.ResetTrigger("ShowSummary");
			myPlayerSlotUI.slotAnimator.SetTrigger("ShowStats");
			myPlayerSlotUI.statsUI.Populate(gameType, 0, myPlayer, availableDiseases, availableGenes);
			if (opponentPlayer != null)
			{
				opponentPlayerSlotUI.slotAnimator.ResetTrigger("ShowSummary");
				opponentPlayerSlotUI.slotAnimator.SetTrigger("ShowStats");
				opponentPlayerSlotUI.statsUI.Populate(gameType, 1, opponentPlayer, availableDiseases, availableGenes);
			}
			break;
		}
		currentPlayerSummaryMode = newMode;
	}

	private void EditPlague()
	{
		mainLobbyAnimator.SetTrigger("Lobby_Plague_Editor");
		plagueEditorUI.Show();
		gameModeStatusUI.p1StatusToggle.enabled = false;
		RefreshDifficultyVisibilities(currentUIState);
		CActionManager.instance.AddListener("INPUT_EXIT", ActionCloseEditPlague, base.gameObject);
		CActionManager.instance.AddListener("INPUT_CONTINUE", ActionCloseEditPlague, base.gameObject);
	}

	public void ActionCloseEditPlague(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			FinishEditPlague();
		}
	}

	private void FinishEditPlague()
	{
		if (plagueEditorUI.gameObject.activeSelf)
		{
			mainLobbyAnimator.SetTrigger("Lobby_Default");
			plagueEditorUI.Hide();
			RefreshMyPlayerPlagueSummary();
			PlayerPrefs.SetInt("MP_" + ((gameType != IGame.GameType.CoopMP) ? string.Empty : "Coop_") + "Last_Disease_Selected", (int)GetInsertedDiseaseType());
			PlayerPrefs.SetString("MP_" + ((gameType != IGame.GameType.CoopMP) ? string.Empty : "Coop_") + "Last_Gene_Selected_1", (GetInsertedGenes()[0] == null) ? string.Empty : GetInsertedGenes()[0].id);
			PlayerPrefs.SetString("MP_" + ((gameType != IGame.GameType.CoopMP) ? string.Empty : "Coop_") + "Last_Gene_Selected_2", (GetInsertedGenes()[1] == null) ? string.Empty : GetInsertedGenes()[1].id);
			PlayerPrefs.SetString("MP_" + ((gameType != IGame.GameType.CoopMP) ? string.Empty : "Coop_") + "Last_Gene_Selected_3", (GetInsertedGenes()[2] == null) ? string.Empty : GetInsertedGenes()[2].id);
			gameModeStatusUI.p1StatusToggle.enabled = true;
			RefreshDifficultyVisibilities(currentUIState);
			CActionManager.instance.RemoveListener("INPUT_EXIT", ActionCloseEditPlague, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_CONTINUE", ActionCloseEditPlague, base.gameObject);
			if (gameType == IGame.GameType.CoopMP)
			{
				UpdateToggleAndDiseaseInfo();
			}
		}
	}

	private void InitUIHandlers()
	{
		UnityEngine.Debug.Log("InitUIHandlers");
		EventDelegate.Set(gameModeStatusUI.backToMenuButton.onClick, delegate
		{
			PressGoBack();
		});
		EventDelegate.Set(gameModeStatusUI.quickMatchButton.onClick, delegate
		{
			PressQuickMatch();
		});
		EventDelegate.Set(gameModeStatusUI.inviteFriendButton.onClick, delegate
		{
			InviteFriend();
		});
		EventDelegate.Set(gameModeStatusUI.cancelSearchButton.onClick, delegate
		{
			CancelFromLobby();
		});
		EventDelegate.Set(gameModeStatusUI.quitGameButton.onClick, delegate
		{
			CancelFromLobby();
		});
		EventDelegate.Set(gameModeStatusUI.sendInviteButton.onClick, delegate
		{
			ShowInviteDialogue();
		});
		EventDelegate.Set(gameModeStatusUI.practiceMatchButton.onClick, delegate
		{
			ClickPracticeMatch();
		});
		EventDelegate.Set(gameModeStatusUI.startPracticeGameButton.onClick, delegate
		{
			StartPracticeMatch();
		});
		EventDelegate.Set(myPlayerSlotUI.editPlagueBtn.onClick, delegate
		{
			EditPlague();
		});
		EventDelegate.Set(myPlayerSlotUI.diseaseNameInput.onSubmit, delegate
		{
			string text = UIInput.current.value.Trim();
			if (text.Length == 0)
			{
				UIInput.current.value = UIInput.current.defaultText;
			}
		});
		EventDelegate.Add(myPlayerSlotUI.statsToggle.onChange, delegate
		{
			if (!isTogglingPlayerSummaryMode)
			{
				UpdatePlayerSummaryMode(myPlayerSlotUI.statsToggle.value ? PlayerSummaryMode.Stats : PlayerSummaryMode.PlagueDetails);
				isTogglingPlayerSummaryMode = true;
				opponentPlayerSlotUI.statsToggle.value = myPlayerSlotUI.statsToggle.value;
				isTogglingPlayerSummaryMode = false;
			}
		});
		EventDelegate.Add(opponentPlayerSlotUI.statsToggle.onChange, delegate
		{
			if (!isTogglingPlayerSummaryMode)
			{
				UpdatePlayerSummaryMode(opponentPlayerSlotUI.statsToggle.value ? PlayerSummaryMode.Stats : PlayerSummaryMode.PlagueDetails);
				isTogglingPlayerSummaryMode = true;
				myPlayerSlotUI.statsToggle.value = opponentPlayerSlotUI.statsToggle.value;
				isTogglingPlayerSummaryMode = false;
			}
		});
		EventDelegate.Add(gameModeStatusUI.difficultyToggles[0].mainToggle.onChange, delegate
		{
			if (gameModeStatusUI.difficultyToggles[0].mainToggle.value)
			{
				UpdateDifficulty(gameModeStatusUI.difficultyToggles[0].difficulty);
			}
		});
		EventDelegate.Add(gameModeStatusUI.difficultyToggles[1].mainToggle.onChange, delegate
		{
			if (gameModeStatusUI.difficultyToggles[1].mainToggle.value)
			{
				UpdateDifficulty(gameModeStatusUI.difficultyToggles[1].difficulty);
			}
		});
		EventDelegate.Add(gameModeStatusUI.difficultyToggles[2].mainToggle.onChange, delegate
		{
			if (gameModeStatusUI.difficultyToggles[2].mainToggle.value)
			{
				UpdateDifficulty(gameModeStatusUI.difficultyToggles[2].difficulty);
			}
		});
		EventDelegate.Set(plagueEditorUI.acceptChangesBtn.onClick, delegate
		{
			FinishEditPlague();
		});
		EventDelegate.Set(gameModeStatusUI.p1StatusToggle.onChange, delegate
		{
			hasMeReadied = gameModeStatusUI.p1StatusToggle.value;
			UnityEngine.Debug.Log("---CGameManager.game.networkView:" + CGameManager.game.networkView);
			UpdateToggleAndDiseaseInfo();
		});
	}

	private void UpdateToggleAndDiseaseInfo()
	{
		if (CGameManager.game.networkView != null)
		{
			CGameManager.game.networkView.RPC(NetworkChannel.Game, "RPCToggleReady", RPCTarget.Others, true, gameModeStatusUI.p1StatusToggle.value, GetDiseaseName(), (int)GetInsertedDiseaseType(), GetInsertedGeneIDs());
		}
	}

	public void HandleOtherToggleReady(bool val, string oppName, int diseaseType, string[] geneIDs)
	{
		UnityEngine.Debug.Log("HandleOtherToggleReady - geneIDs.Length:" + geneIDs.Length);
		hasOppReadied = val;
		previewOpponentName = oppName;
		previewOpponentDisease = (Disease.EDiseaseType)diseaseType;
		previewOpponentGenes = new Gene[geneIDs.Length];
		for (int i = 0; i < geneIDs.Length; i++)
		{
			UnityEngine.Debug.Log("geneIDs:" + geneIDs[i]);
			for (int j = 0; j < availableGenes.Count; j++)
			{
				if (availableGenes[j].id == geneIDs[i])
				{
					previewOpponentGenes[i] = availableGenes[j];
				}
			}
		}
		if (gameType == IGame.GameType.CoopMP)
		{
			opponentPlayerSlotUI.plagueDetailsUI.gameObject.SetActive(value: true);
		}
		opponentPlayerSlotUI.plagueDetailsUI.UpdatePlague(previewOpponentDisease, previewOpponentName, previewOpponentGenes, 1);
	}

	private void RefreshDifficultyVisibilities(UIState nextState)
	{
		gameModeStatusUI.difficultyPresetRoot.SetActive(value: false);
		gameModeStatusUI.difficultyTogglesRoot.SetActive(value: false);
		gameModeStatusUI.difficultyStatusLabel.gameObject.SetActive(value: false);
		if (gameType != IGame.GameType.CoopMP || plagueEditorUI.gameObject.activeSelf)
		{
			return;
		}
		if (lobbyParams.friendMode == INetwork.FriendMode.Public && !isAIGame)
		{
			gameModeStatusUI.difficultyPresetRoot.SetActive(value: true);
			return;
		}
		gameModeStatusUI.difficultyTogglesRoot.SetActive(value: true);
		if (nextState == UIState.PlayersReadied || nextState == UIState.StartingGame)
		{
			LobbyDifficultyToggle[] difficultyToggles = gameModeStatusUI.difficultyToggles;
			foreach (LobbyDifficultyToggle lobbyDifficultyToggle in difficultyToggles)
			{
				lobbyDifficultyToggle.mainToggle.enabled = false;
			}
			return;
		}
		LobbyDifficultyToggle[] difficultyToggles2 = gameModeStatusUI.difficultyToggles;
		foreach (LobbyDifficultyToggle lobbyDifficultyToggle2 in difficultyToggles2)
		{
			lobbyDifficultyToggle2.mainToggle.enabled = true;
		}
		gameModeStatusUI.difficultyStatusLabel.gameObject.SetActive(value: true);
	}

	private void ResetDifficultyToggles()
	{
		for (int i = 0; i < gameModeStatusUI.difficultyToggles.Length; i++)
		{
			gameModeStatusUI.difficultyToggles[i].mainToggle.value = p1Difficulty == i;
		}
	}

	private int GetDifficulty()
	{
		if (isAIGame)
		{
			return p1Difficulty;
		}
		return Mathf.Min(p1Difficulty, p2Difficulty);
	}

	private void UpdateDifficulty(int difficulty)
	{
		p1Difficulty = difficulty;
		UnityEngine.Debug.Log("Update difficulty - difficulty:" + difficulty);
		if (isAIGame)
		{
			lobbyParams.gameDifficulty = p1Difficulty;
		}
		else if (CGameManager.game.networkView != null)
		{
			CGameManager.game.networkView.RPC(NetworkChannel.Game, "RPCSetDifficulty", RPCTarget.Others, difficulty);
		}
		UpdateDifficultyPlayerIndicator(0, p1Difficulty);
	}

	private void UpdateDifficultyPlayerIndicator(int playerId, int selectedToggleId = -1)
	{
		LobbyDifficultyToggle[] difficultyToggles = gameModeStatusUI.difficultyToggles;
		foreach (LobbyDifficultyToggle lobbyDifficultyToggle in difficultyToggles)
		{
			if (playerId == 0)
			{
				lobbyDifficultyToggle.p1Indicator.SetActive(value: false);
			}
			if (playerId == 1)
			{
				lobbyDifficultyToggle.p2Indicator.SetActive(value: false);
			}
		}
		RefreshDifficultyText();
		if (!isAIGame && selectedToggleId > -1)
		{
			if (playerId == 0)
			{
				gameModeStatusUI.difficultyToggles[selectedToggleId].p1Indicator.SetActive(value: true);
			}
			if (playerId == 1)
			{
				gameModeStatusUI.difficultyToggles[selectedToggleId].p2Indicator.SetActive(value: true);
			}
		}
	}

	public void HandleOtherDifficulty(int difficulty)
	{
		p2Difficulty = difficulty;
		UpdateDifficultyPlayerIndicator(1, difficulty);
	}

	private void RefreshDifficultyText()
	{
		if (gameType == IGame.GameType.CoopMP && (lobbyParams.friendMode != INetwork.FriendMode.Public || isAIGame))
		{
			int num = Mathf.Min(p1Difficulty, p2Difficulty);
			int num2 = Mathf.Max(p1Difficulty, p2Difficulty);
			if (isAIGame)
			{
				num = (num2 = p1Difficulty);
			}
			UnityEngine.Debug.Log("--lowest:" + num + ", highest:" + num2);
			gameModeStatusUI.difficultyStatusLabel.text = CLocalisationManager.GetText((p1Difficulty != p2Difficulty && !isAIGame) ? "MP_CO_Difficulty_Select_Status_Match_False" : "MP_CO_Difficulty_Select_Status_Match_True").Replace("%difficulty1", CLocalisationManager.GetText(CGameManager.DifficultyNames[(uint)num])).Replace("%difficulty2", CLocalisationManager.GetText(CGameManager.DifficultyNames[(uint)num2]));
		}
		else
		{
			gameModeStatusUI.difficultyStatusLabel.text = string.Empty;
		}
	}

	private void SetFixedDifficulty(int fixedDifficulty)
	{
		gameModeStatusUI.difficultyPresetIcon.spriteName = GetDifficultyIcon(fixedDifficulty);
		gameModeStatusUI.difficultyPresetLabel.text = CLocalisationManager.GetText(CGameManager.DifficultyNames[(uint)fixedDifficulty]);
	}

	private string GetDifficultyIcon(int difficulty)
	{
		string text = "MP_Icon_Difficulty_";
		return difficulty switch
		{
			0 => text + "Casual", 
			1 => text + "Normal", 
			2 => text + "Brutal", 
			_ => string.Empty, 
		};
	}

	private string FormatTimespan(TimeSpan elapsed)
	{
		int minutes = elapsed.Minutes;
		return string.Concat(str2: elapsed.Seconds.ToString("D2"), str0: minutes.ToString("D2"), str1: ":");
	}

	private string FormatSecondsTimespan(TimeSpan elapsed)
	{
		return elapsed.Seconds.ToString("D2");
	}

	private string FormatSecondsTimespan(int seconds)
	{
		int num = Mathf.FloorToInt((float)seconds / 60f);
		return string.Concat(str2: (seconds % 60).ToString("D2"), str0: num.ToString("D2"), str1: ":");
	}

	private IPlayerInfo GetGuestPlayerInfo()
	{
		if ((CNetworkManager.network as CNetworkSteam).PlayerInfos.Count > 1)
		{
			return (CNetworkManager.network as CNetworkSteam).PlayerInfos[1];
		}
		return null;
	}

	private string ExtractGeneSpriteName(Gene geneDat)
	{
		return geneDat.geneGraphic.Replace("'", string.Empty) + "_0";
	}

	private string ExtractGeneCategory(Gene.EGeneCategory geneCat)
	{
		return CLocalisationManager.GetText(CGameManager.GeneCategoryNames[geneCat]);
	}

	private string ExtractGeneName(Gene geneDat)
	{
		return CLocalisationManager.GetText(geneDat.geneName);
	}

	private string ExtractGeneDescription(Gene geneDat)
	{
		return CLocalisationManager.GetText(geneDat.geneDescription);
	}

	private Disease.EDiseaseType GetInsertedDiseaseType()
	{
		return plagueEditorUI.insertedDiseaseType;
	}

	private Disease.EDiseaseType GetAIInsertedDiseaseType()
	{
		return Disease.EDiseaseType.BACTERIA;
	}

	private Gene[] GetInsertedGenes()
	{
		return plagueEditorUI.insertedGenes;
	}

	private string[] GetInsertedGeneIDs()
	{
		string[] array = new string[plagueEditorUI.insertedGenes.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = plagueEditorUI.insertedGenes[i].id;
		}
		return array;
	}

	private Gene[] GetConvertedInsertedGenes()
	{
		return plagueEditorUI.GetConvertedGenes();
	}

	private Gene[] GetAIConvertedInsertedGenes()
	{
		return new Gene[3]
		{
			new Gene
			{
				id = "_empty",
				geneName = "MP_Empty_Gene_Title",
				geneDescription = "MP_Empty_Gene_Description"
			},
			new Gene
			{
				id = "_empty",
				geneName = "MP_Empty_Gene_Title",
				geneDescription = "MP_Empty_Gene_Description"
			},
			new Gene
			{
				id = "_empty",
				geneName = "MP_Empty_Gene_Title",
				geneDescription = "MP_Empty_Gene_Description"
			}
		};
	}

	private string GetDiseaseName()
	{
		UnityEngine.Debug.Log("---hostPlayerSlotUI.diseaseName.value:" + myPlayerSlotUI.diseaseNameInput.value + ", hostPlayerSlotUI.diseaseName.defaultText:" + myPlayerSlotUI.diseaseNameInput.defaultText);
		if (!string.IsNullOrEmpty(myPlayerSlotUI.diseaseNameInput.value) && myPlayerSlotUI.diseaseNameInput.value != myPlayerSlotUI.diseaseNameInput.defaultText)
		{
			return myPlayerSlotUI.diseaseNameInput.value;
		}
		return (CNetworkManager.network.LocalPlayerInfo as CPlayerInfoSteam).name;
	}

	private string GetAIDiseaseName()
	{
		return CLocalisationManager.GetText("FE_Plagues_Default_Name");
	}

	private IEnumerator AutoFocusTextfieldCo()
	{
		yield return null;
		myPlayerSlotUI.diseaseNameInput.isSelected = true;
	}

	private void UpdateUIState(UIState to)
	{
		UnityEngine.Debug.Log(string.Concat("*****UpdateUIState - currentUIState:", currentUIState, ", to:", to, ", gameType:", gameType));
		gameModeStatusUI.gameStatusRoot.SetActive(value: false);
		gameModeStatusUI.COOPLabel.gameObject.SetActive(value: false);
		gameModeStatusUI.VSLabel.gameObject.SetActive(value: false);
		if (gameType == IGame.GameType.VersusMP)
		{
			gameModeStatusUI.VSLabel.gameObject.SetActive(value: true);
			gameModeStatusUI.gameModeIcon_A.spriteName = "Icon_Lobby_Versus_A";
			gameModeStatusUI.gameModeIcon_B.spriteName = "Icon_Lobby_Versus_B";
		}
		else if (gameType == IGame.GameType.CoopMP)
		{
			gameModeStatusUI.COOPLabel.gameObject.SetActive(value: true);
			gameModeStatusUI.gameModeIcon_A.spriteName = "Icon_Lobby_Coop_A";
			gameModeStatusUI.gameModeIcon_B.spriteName = "Icon_Lobby_Coop_B";
		}
		gameModeStatusUI.gameModeIcon_A.gameObject.SetActive(value: false);
		gameModeStatusUI.gameModeIcon_B.gameObject.SetActive(value: false);
		gameModeStatusUI.cancelSearchButton.gameObject.SetActive(value: false);
		gameModeStatusUI.quitGameButton.gameObject.SetActive(value: false);
		gameModeStatusUI.backToMenuButton.gameObject.SetActive(value: false);
		gameModeStatusUI.quickMatchButton.gameObject.SetActive(value: false);
		gameModeStatusUI.inviteFriendButton.gameObject.SetActive(value: false);
		gameModeStatusUI.practiceMatchButton.gameObject.SetActive(value: false);
		gameModeStatusUI.p1StatusToggle.gameObject.SetActive(value: false);
		gameModeStatusUI.startingGameRoot.gameObject.SetActive(value: false);
		gameModeStatusUI.sendInviteButton.gameObject.SetActive(value: false);
		gameModeStatusUI.startPracticeGameButton.gameObject.SetActive(value: false);
		gameModeStatusUI.gameStatusLabel.gameObject.SetActive(value: false);
		RefreshDifficultyVisibilities(to);
		activeGamesLabel.text = ndemicStatsActiveGames.ToString();
		opponentPlayerSlotUI.gameObject.SetActive(value: false);
		rankingsWidget.gameObject.SetActive(value: false);
		if (to == UIState.LobbyEntrance)
		{
			DestroyGame();
			FinishEditPlague();
			infoBarUI.gameObject.SetActive(value: false);
			gameModeStatusUI.gameObject.SetActive(value: true);
			gameModeStatusUI.gameModeIcon_A.gameObject.SetActive(value: true);
			gameModeStatusUI.gameModeIcon_B.gameObject.SetActive(value: true);
			gameModeStatusUI.quickMatchButton.gameObject.SetActive(value: true);
			gameModeStatusUI.inviteFriendButton.gameObject.SetActive(value: true);
			if (gameType == IGame.GameType.VersusMP)
			{
				gameModeStatusUI.practiceMatchButton.gameObject.SetActive(value: true);
			}
			gameModeStatusUI.backToMenuButton.gameObject.SetActive(value: true);
			myPlayerSlotUI.statsToggle.value = false;
			if (myPlayerSlotUI.gameObject.activeSelf)
			{
				myPlayerSlotUI.gameObject.SetActive(value: false);
			}
			rankingsWidget.gameObject.SetActive(value: true);
			rankingsWidget.Refresh(gameType, (gameType == IGame.GameType.CoopMP) ? 1 : 0);
		}
		else
		{
			infoBarUI.gameObject.SetActive(value: true);
			gameModeStatusUI.gameObject.SetActive(value: true);
			gameModeStatusUI.gameStatusRoot.SetActive(value: true);
			gameModeStatusUI.gameModeIcon_A.gameObject.SetActive(value: true);
			gameModeStatusUI.gameModeIcon_B.gameObject.SetActive(value: true);
			gameModeStatusUI.gameStatusTimerLabel.gameObject.SetActive(value: false);
			gameModeStatusUI.gameStatusPlaceholder.SetActive(value: true);
			if (!myPlayerSlotUI.gameObject.activeSelf)
			{
				myPlayerSlotUI.gameObject.SetActive(value: true);
			}
			myPlayerSlotUI.editPlagueBtn.gameObject.SetActive(value: true);
			myPlayerSlotUI.diseaseNameInput.enabled = true;
			myPlayerSlotUI.diseaseNameBtn.isEnabled = true;
			if ((prevUIState == UIState.LobbyEntrance || prevUIState == UIState.Init) && !CSteamControllerManager.instance.controllerActive)
			{
				StartCoroutine(AutoFocusTextfieldCo());
			}
			myPlayerSlotUI.statsToggle.gameObject.SetActive(value: true);
			opponentPlayerSlotUI.gameObject.SetActive(value: true);
			opponentPlayerSlotUI.diseaseNameInput.gameObject.SetActive(value: false);
			opponentPlayerSlotUI.badgeInfo.gameObject.SetActive(value: false);
			opponentPlayerSlotUI.badgeSprite.gameObject.SetActive(value: false);
			opponentPlayerSlotUI.headerLabel.gameObject.SetActive(value: false);
			opponentPlayerSlotUI.avatar.gameObject.SetActive(value: false);
			opponentPlayerSlotUI.preFriendInfo.SetActive(value: false);
			opponentPlayerSlotUI.editingInfo.SetActive(value: false);
			opponentPlayerSlotUI.readyInfo.SetActive(value: false);
			opponentPlayerSlotUI.searchingInfo.SetActive(value: false);
			opponentPlayerSlotUI.plagueDetailsUI.gameObject.SetActive(value: false);
			opponentPlayerSlotUI.statsToggle.gameObject.SetActive(value: false);
			opponentPlayerSlotUI.avgWaitTimeLabel.gameObject.SetActive(value: false);
			switch (to)
			{
			case UIState.SearchingForPlayers:
			case UIState.WaitingForFriends:
			case UIState.ConnectingToFriend:
				gameModeStatusUI.cancelSearchButton.gameObject.SetActive(value: true);
				gameModeStatusUI.cancelSearchLabel.text = CLocalisationManager.GetText("MP_Cancel_Search");
				gameModeStatusUI.gameModeIcon_A.gameObject.SetActive(value: true);
				gameModeStatusUI.gameModeIcon_B.gameObject.SetActive(value: true);
				opponentPlayerSlotUI.searchingTimeLabel.text = CLocalisationManager.GetText("MP_Finding_Match") + " 00:00";
				opponentPlayerSlotUI.searchingAnim.SetTrigger("MP_Search_Active");
				switch (to)
				{
				case UIState.WaitingForFriends:
					gameModeStatusUI.sendInviteButton.gameObject.SetActive(value: true);
					if (network.LobbyHandler.IsOwner)
					{
						gameModeStatusUI.sendInviteButton.isEnabled = true;
						gameModeStatusUI.sendInviteLoadingWidget.gameObject.SetActive(value: false);
					}
					else
					{
						gameModeStatusUI.sendInviteButton.isEnabled = false;
						gameModeStatusUI.sendInviteLoadingWidget.gameObject.SetActive(value: true);
					}
					opponentPlayerSlotUI.preFriendInfo.SetActive(!hasInvitedFriend);
					opponentPlayerSlotUI.searchingInfo.SetActive(hasInvitedFriend);
					opponentPlayerSlotUI.searchingTextLabel.text = CLocalisationManager.GetText("MP_P2_Slot_Status_Waiting_Friend");
					gameModeStatusUI.cancelSearchLabel.text = CLocalisationManager.GetText("Back");
					break;
				case UIState.ConnectingToFriend:
					opponentPlayerSlotUI.searchingInfo.SetActive(value: true);
					gameModeStatusUI.gameStatusLabel.text = CLocalisationManager.GetText("Loading...");
					gameModeStatusUI.inviteFriendButton.gameObject.SetActive(value: false);
					gameModeStatusUI.cancelSearchButton.gameObject.SetActive(value: false);
					if (!network.IsServer)
					{
						gameModeStatusUI.difficultyTogglesRoot.SetActive(value: false);
						gameModeStatusUI.difficultyStatusLabel.text = string.Empty;
					}
					opponentPlayerSlotUI.searchingTextLabel.text = CLocalisationManager.GetText("MP_Friend_Joined_Game");
					break;
				case UIState.SearchingForPlayers:
					opponentPlayerSlotUI.searchingInfo.SetActive(value: true);
					opponentPlayerSlotUI.headerLabel.text = string.Empty;
					opponentPlayerSlotUI.searchingTextLabel.text = string.Empty;
					opponentPlayerSlotUI.avgWaitTimeLabel.gameObject.SetActive(value: true);
					UpdateAvgWaitTime();
					gameModeStatusUI.gameStatusLabel.text = string.Empty;
					break;
				}
				break;
			case UIState.WaitingToStart:
			case UIState.PlayersReadied:
			case UIState.StartingGame:
				opponentPlayerSlotUI.badgeInfo.gameObject.SetActive(value: true);
				opponentPlayerSlotUI.badgeSprite.gameObject.SetActive(value: true);
				opponentPlayerSlotUI.headerLabel.gameObject.SetActive(value: true);
				opponentPlayerSlotUI.statsToggle.gameObject.SetActive(value: true);
				opponentPlayerSlotUI.avatar.gameObject.SetActive(value: true);
				switch (to)
				{
				case UIState.WaitingToStart:
					gameModeStatusUI.quitGameButton.gameObject.SetActive(value: true);
					gameModeStatusUI.p1StatusToggle.gameObject.SetActive(value: true);
					gameModeStatusUI.p1StatusToggle.value = false;
					if (gameType == IGame.GameType.CoopMP)
					{
						opponentPlayerSlotUI.plagueDetailsUI.gameObject.SetActive(value: true);
					}
					gameModeStatusUI.gameStatusLabel.text = string.Empty;
					myPlayerSlotUI.statsToggle.value = false;
					break;
				case UIState.PlayersReadied:
					myPlayerSlotUI.diseaseNameInput.enabled = false;
					myPlayerSlotUI.diseaseNameBtn.isEnabled = false;
					myPlayerSlotUI.editPlagueBtn.gameObject.SetActive(value: false);
					opponentPlayerSlotUI.plagueDetailsUI.gameObject.SetActive(value: true);
					myPlayerSlotUI.statsToggle.value = false;
					myPlayerSlotUI.statsToggle.gameObject.SetActive(value: false);
					opponentPlayerSlotUI.statsToggle.gameObject.SetActive(value: false);
					gameModeStatusUI.gameStatusLabel.text = string.Empty;
					gameModeStatusUI.p1StatusToggle.gameObject.SetActive(value: false);
					gameModeStatusUI.startingGameRoot.gameObject.SetActive(value: true);
					gameModeStatusUI.startingGameLbl.text = CLocalisationManager.GetText("MP_Lobby_Starting_Game");
					break;
				case UIState.StartingGame:
					myPlayerSlotUI.diseaseNameInput.enabled = false;
					myPlayerSlotUI.diseaseNameBtn.isEnabled = false;
					myPlayerSlotUI.editPlagueBtn.gameObject.SetActive(value: false);
					myPlayerSlotUI.statsToggle.gameObject.SetActive(value: false);
					opponentPlayerSlotUI.statsToggle.gameObject.SetActive(value: false);
					gameModeStatusUI.gameStatusLabel.text = string.Empty;
					opponentPlayerSlotUI.plagueDetailsUI.gameObject.SetActive(value: true);
					gameModeStatusUI.p1StatusToggle.gameObject.SetActive(value: false);
					gameModeStatusUI.startingGameRoot.gameObject.SetActive(value: true);
					gameModeStatusUI.startingGameLbl.text = CLocalisationManager.GetText("Loading...");
					break;
				}
				break;
			case UIState.StartingPractice:
				gameModeStatusUI.quitGameButton.gameObject.SetActive(value: true);
				opponentPlayerSlotUI.gameObject.SetActive(value: true);
				opponentPlayerSlotUI.diseaseNameInput.enabled = true;
				opponentPlayerSlotUI.badgeInfo.gameObject.SetActive(value: true);
				opponentPlayerSlotUI.headerLabel.gameObject.SetActive(value: true);
				opponentPlayerSlotUI.avatar.gameObject.SetActive(value: true);
				opponentPlayerSlotUI.plagueDetailsUI.gameObject.SetActive(value: true);
				gameModeStatusUI.startPracticeGameButton.gameObject.SetActive(value: true);
				gameModeStatusUI.gameStatusLabel.text = string.Empty;
				break;
			}
		}
		prevUIState = currentUIState;
		currentUIState = to;
	}

	private void InviteFriend()
	{
		UnityEngine.Debug.Log("[" + Time.realtimeSinceStartup + "] - InviteFriend()");
		CUIManager.instance.SaveBreadcrumbCurrent();
		mainLobbyAnimator.runtimeAnimatorController = ((gameType != IGame.GameType.VersusMP) ? lobbyCoopFriendsAnimController : lobbyVersusController);
		isAIGame = false;
		CreateGame();
		LobbyDebug("InviteFriend");
		if (!CNetworkManager.network.IsInternetAvailable)
		{
			ThrowConnectionErrorScreen();
			return;
		}
		lobbyParams.gameType = gameType;
		lobbyParams.friendMode = INetwork.FriendMode.Friends;
		hasInvitedFriend = false;
		startSearchingTimeStamp = DateTime.Now;
		UpdateUIState(UIState.WaitingForFriends);
		ResetDifficultyToggles();
		UpdateDifficultyPlayerIndicator(0, p1Difficulty);
		UpdateDifficultyPlayerIndicator(1);
		CNetworkSteam cNetworkSteam = CNetworkManager.network as CNetworkSteam;
		cNetworkSteam.LobbyHandler.CreateLobby(lobbyParams);
	}

	private void ShowInviteDialogue()
	{
		LobbyDebug("ShowInviteDialogue");
		bool flag = false;
		LobbyDebug("---my steam id:" + (CNetworkManager.network.LocalPlayerInfo as CPlayerInfoSteam).PlayerID);
		if (flag && (CNetworkManager.network.LocalPlayerInfo as CPlayerInfoSteam).steamID.m_SteamID == 76561198247962578L)
		{
			SteamMatchmaking.InviteUserToLobby((CNetworkManager.network as CNetworkSteam).LobbyHandler.CurrentLobbyID, new CSteamID(76561198008614787uL));
		}
		else if (flag && (CNetworkManager.network.LocalPlayerInfo as CPlayerInfoSteam).steamID.m_SteamID == 76561198008614787L)
		{
			SteamMatchmaking.InviteUserToLobby((CNetworkManager.network as CNetworkSteam).LobbyHandler.CurrentLobbyID, new CSteamID(76561198247962578uL));
		}
		else
		{
			SteamFriends.ActivateGameOverlayInviteDialog((CNetworkManager.network as CNetworkSteam).LobbyHandler.CurrentLobbyID);
		}
		hasInvitedFriend = true;
		UpdateUIState(UIState.WaitingForFriends);
	}

	private IEnumerator DelayedFindCo(float time)
	{
		lastClickMark = time;
		yield return new WaitForSeconds(time);
	}
}
