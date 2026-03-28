// Extracted from Monolith
	public enum MultiplayerMessage
	{
		WaitingForPick,
		PickedDuplicates,
		PickedBanned,
		RandomPicks,
		AlreadyPicked
	}

	private const float NEXUS_PICK_TIME = 60f;

	private const float PING_DELAY = 5f;

	private const float ANALYTICS_DELAY = 10f;

	private const int FIRST_INFECTION_BONUS = 1;

	private const int FIRST_TOTAL_INFECTED_BONUS = 1;

	private const int MOST_INFECTED_BONUS = 1;

	private const int MOST_DEAD_BONUS = 2;

	private const int PING_SAMPLE_COUNT = 1;

	public IPlayerInfo myPlayer;

	public IPlayerInfo opponentPlayer;

	public MPDisease myDisease;

	public MPDisease theirDisease;

	protected INetworkView netView;

	private CNetworkSteam network;

	public Dictionary<string, GemAbility> gemAbilities;

	private int nexusPickAttempts;

	private bool isRepickingAllowed;

	private bool isRandomingBannedCountriesAllowed;

	private float nexusPickTimer;

	private bool requestedRandom;

	internal bool isFirstRound = true;

	internal bool hasTimerStarted;

	private List<string> dissalowedCountries;

	private Dictionary<IPlayerInfo, string> currentCountryPick;

	public bool WantRandomGame;

	private bool forcedRandomPick;

	private bool havePlayersSelectedSameCountry;

	private Dictionary<IPlayerInfo, string[]> geneStore;

	private bool isClientGameSessionReady;

	private bool isServerGameSessionReady;

	private string createGameDiseaseName;

	private Disease.EDiseaseType createGameDiseaseType;

	private Gene[] createGameGenes;

	private float lastTimerResumeMark;

	private int resumeSpeedCountdownTick;

	public bool IsAIGame;

	private MPAIController aiController;

	private Coroutine pingCoroutine;

	private Coroutine analyticsCoroutine;

	private IDictionary<string, bool> requestedEvolutions = new Dictionary<string, bool>();

	private IDictionary<string, bool> requestedDeEvolutions = new Dictionary<string, bool>();

	private CConfirmOverlay smallDialogue;

	public bool isInDisconnectResponse;

	public bool isInDesyncResponse;

	public bool isGameOutOfSync;

	public bool gameEndedIncomplete;

	private DateTime lastPing;

	private DateTime currentPing;

	public double ping;

	public double averagePing;

	private int pingSamples;

	private double weightedPing;

	public bool IsSPContinue { get; set; }

	public override int NumberOfPlayers => network.NumberOfConnectedPlayers;

	public override INetworkView networkView => netView;

	public bool IsAlowedToPickNexus => !HasRegisteredInterest(network.LocalPlayerInfo);

	public override Disease GetMyDisease()
	{
		return myDisease;
	}

	public override Disease GetTheirDisease()
	{
		return theirDisease;
	}

	public int GetNetworkViewID()
	{
		return netView.viewID;
	}

	public override World CreateWorld()
	{
		return new MPWorld();
	}

	public override void Initialise()
	{
		base.Initialise();
		Application.runInBackground = true;
		network = CNetworkManager.network as CNetworkSteam;
		isClientGameSessionReady = false;
		nexusPickAttempts = 0;
		dissalowedCountries = new List<string>();
		currentCountryPick = new Dictionary<IPlayerInfo, string>();
		isFirstRound = true;
		nexusPickTimer = 60f;
		geneStore = new Dictionary<IPlayerInfo, string[]>();
		IsAIGame = false;
		isInDisconnectResponse = false;
		isInDesyncResponse = false;
		isGameOutOfSync = false;
		gameEndedIncomplete = false;
		CCountrySelect.instance.mpPopupSubscreen.SetActive(b: false);
		ping = 0.0;
		averagePing = 0.0;
		pingSamples = 0;
		weightedPing = 0.0;
		if (!netView)
		{
			netView = base.gameObject.AddComponent<INetworkView>();
		}
		netView.viewID = 2;
		network.UnregisterNetworkView(netView);
		network.RegisterNetworkView(netView);
	}

	public override bool ConnectGameSession()
	{
		MultiplayerLobbyScreen.instance.LobbyDebug("Game.ConnectGameSession - network.IsServer:" + network.IsServer);
		if (network.IsServer)
		{
			network.LobbyHandler.SetCurrentLobbyScope(ELobbyType.k_ELobbyTypePrivate);
			network.ConnectGameSession();
			return true;
		}
		return false;
	}

	public override void CreateMPGameSession(string diseaseName, Disease.EDiseaseType diseaseType, Gene[] genes, int difficulty)
	{
		UnityEngine.Debug.Log(string.Concat("MPGame.CreateGameSession - diseaseName:", diseaseName, ", diseaseType:", diseaseType, ", genes:", genes.Length));
		IsAIGame = false;
		createGameDiseaseName = diseaseName;
		createGameDiseaseType = diseaseType;
		createGameGenes = genes;
		if (network.IsServer)
		{
			isServerGameSessionReady = true;
			CheckCreateGameSession();
		}
		else
		{
			netView.RPC(NetworkChannel.Game, "RPCCreateGameSessionReady", RPCTarget.Host, true);
		}
	}

	private void CheckCreateGameSession()
	{
		if (network.IsServer && isServerGameSessionReady && isClientGameSessionReady)
		{
			CreateGame();
			netView.RPC(NetworkChannel.Game, "RPCCreateGameSession", RPCTarget.Others, true);
		}
	}

	public void FinaliseGameSession()
	{
		CInterfaceManager.instance.SetupOnlineGame();
		CInterfaceManager.instance.SetPortRendererState(isActive: true);
		CGameManager.game.Difficulty = 1u;
		ChooseDisease(createGameDiseaseName, createGameDiseaseType);
		ChooseGenes(createGameGenes);
		CInterfaceManager.instance.SetDiseaseCreationProgress(1f);
		DynamicMusic.instance.FadeOut();
		CInterfaceManager.instance.InitialiseCountryViews();
		requestedEvolutions.Clear();
		requestedDeEvolutions.Clear();
		if (CNetworkManager.network.IsServer)
		{
			CUIManager.instance.SetActiveScreen("StartCountryScreen", 0f, 0f);
		}
	}

	public void CreatePracticeGame(string diseaseName, Disease.EDiseaseType diseaseType, Gene[] genes, string aiDiseaseName, Disease.EDiseaseType aiDiseaseType, Gene[] aiGenes)
	{
		CNetworkManager.network.SetIsOfflineGame(offline: true);
		IsAIGame = true;
		CreateGame();
		CInterfaceManager.instance.SetupOnlineGame();
		CInterfaceManager.instance.SetPortRendererState(isActive: true);
		CGameManager.game.Difficulty = 1u;
		ChooseDisease(diseaseName, diseaseType);
		ChooseGenes(genes);
		AddDisease(aiDiseaseName, aiDiseaseType, null, 0);
		CInterfaceManager.instance.SetDiseaseCreationProgress(1f);
		DynamicMusic.instance.FadeOut();
		CInterfaceManager.instance.InitialiseCountryViews();
		CUIManager.instance.SetActiveScreen("StartCountryScreen", 0f, 0f);
		CNetworkManager.network.NetworkState = CNetworkManager.ENetworkState.InGame;
	}

	public override void CreateGame(Scenario withScenario = null, Disease.EDiseaseType overrideDiseaseType = Disease.EDiseaseType.BACTERIA)
	{
		base.CreateGame(withScenario, overrideDiseaseType);
		myPlayer = network.LocalPlayerInfo;
		opponentPlayer = network.OpponentPlayerInfo;
		myPlayer.gameSpeed = 1;
		if (opponentPlayer != null)
		{
			opponentPlayer.gameSpeed = 1;
		}
		MultiplayerEventsPopup.instance.ClearEvents();
		gemAbilities = DataImporter.ImportGemAbilities(CGameManager.LoadGameText("Game/gems"));
		base.SetupParameters.allowedDiseaseTypes = new HashSet<Disease.EDiseaseType>();
		base.SetupParameters.allowedDiseaseTypes.Add(Disease.EDiseaseType.BACTERIA);
		base.SetupParameters.defaultDiseaseType = Disease.EDiseaseType.BACTERIA;
		base.SetupParameters.lockDiseaseType = true;
		base.SetupParameters.difficulty = "normal";
		base.SetupParameters.lockDifficulty = true;
		base.SetupParameters.lockAllGenes = false;
		base.SetupParameters.lockAllCheats = true;
		base.SetupParameters.defaultName = CGameManager.localPlayerInfo.name;
		base.Difficulty = 1u;
		cheatsUsed = new Disease.ECheatType[0];
		base.SetupParameters.fixedStartCountry = false;
		base.SetupParameters.startCountryID = string.Empty;
	}

	public override void UpdateExtraPopups(bool enabled)
	{
		UnityEngine.Debug.LogError("Cannot enable extra popups in a multiplayer game.");
	}

	public override void ChooseGenes(Gene[] genes)
	{
		IPlayerInfo localPlayerInfo = network.LocalPlayerInfo;
		string[] array = new string[genes.Length];
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = genes[i].id;
			text = text + genes[i].id + ",";
		}
		if (network.IsServer)
		{
			UnityEngine.Debug.Log("-*-*-* GENES FOR " + localPlayerInfo.name + " - " + array.Length + " = " + text);
		}
		else
		{
			UnityEngine.Debug.Log("-*-*-* RPC REQUEST GENES FOR " + localPlayerInfo.name + " - " + array.Length + " = " + text);
		}
		geneStore.Add(localPlayerInfo, array);
		netView.RPC(NetworkChannel.Game, "RPCChooseGenes", RPCTarget.Others, true, array, localPlayerInfo);
		WantRandomGame = false;
		if (genes == null)
		{
			return;
		}
		for (int j = 0; j < genes.Length; j++)
		{
			if (genes[j].randomNexusFlag != 0)
			{
				WantRandomGame = true;
			}
		}
	}

	public override void ChooseCheats(Disease.ECheatType[] cheats)
	{
		if (network.IsServer)
		{
			base.ChooseCheats(cheats);
		}
	}

	public override void StartGame()
	{
		myDisease = (MPDisease)CNetworkManager.network.LocalPlayerInfo.disease;
		theirDisease = (MPDisease)((myDisease != World.instance.GetDisease(0)) ? World.instance.GetDisease(0) : World.instance.GetDisease(1));
		if (base.IsReplayActive)
		{
			base.StartGame();
		}
		else if (IsAIGame)
		{
			base.StartGame();
		}
		else if (network.IsServer)
		{
			UnityEngine.Debug.Log("MP START GAME");
			Analytics.Event("MP HOST Disease Type", CGameManager.localPlayerInfo.disease.diseaseType.ToString());
			Analytics.Event("MP HOST Game Difficulty", CGameManager.localPlayerInfo.disease.difficulty.ToString());
			if (base.CurrentLoadedScenario != null)
			{
				Analytics.Event("MP HOST Scenario", base.CurrentLoadedScenario.scenarioInformation.id);
			}
			base.StartGame();
		}
	}

	public override void DoStartGame(int seed)
	{
		UnityEngine.Debug.Log("MpGame.DoStartGame - network.IsServer:" + network.IsServer + ", seed:" + seed);
		if (!base.IsReplayActive && network.IsServer)
		{
			foreach (IPlayerInfo playerInfo in network.PlayerInfos)
			{
				string[] array = geneStore[playerInfo];
				netView.RPC(NetworkChannel.Game, "RPCSetGenes", RPCTarget.Others, array, playerInfo);
				RPCSetGenes(array, playerInfo);
			}
			netView.RPC(NetworkChannel.Game, "RPCStartGame", RPCTarget.Others, true, seed, BonusIcon.GetCounter(), Vehicle.GetCounter());
		}
		if (!base.IsReplayActive)
		{
			replayData.SetGeneStore(geneStore);
		}
		if (pingCoroutine != null)
		{
			StopCoroutine(pingCoroutine);
		}
		pingCoroutine = StartCoroutine(SendPing());
		if (analyticsCoroutine != null)
		{
			StopCoroutine(analyticsCoroutine);
		}
		analyticsCoroutine = StartCoroutine(SendAnalytics());
		base.DoStartGame(seed);
		if (!base.IsReplayActive && network.IsServer)
		{
			foreach (MPDisease disease in world.diseases)
			{
				if (disease.preload == null)
				{
					continue;
				}
				foreach (Technology item in disease.preload)
				{
					PreloadEvolveTech(disease, item);
				}
				disease.preload = null;
			}
		}
		GeneticDominanceBar geneticDominanceBar = CHUDScreen.instance.geneticDominanceBar;
		if (CInterfaceManager.instance.localPlayerDisease == world.diseases[0])
		{
			geneticDominanceBar.SetNames(world.diseases[0].name, world.diseases[1].name);
		}
		else
		{
			geneticDominanceBar.SetNames(world.diseases[1].name, world.diseases[0].name);
		}
		if (!base.IsReplayActive)
		{
			myDisease.randomStartLocation = forcedRandomPick;
			theirDisease.randomStartLocation = forcedRandomPick;
			CGameManager.GameSpeedChanged(base.actualSpeed, hasChanged: true, base.actualSpeed, base.actualSpeed);
		}
		if (!base.IsReplayActive)
		{
			if (network.IsServer)
			{
				CGameManager.localPlayerInfo.UpdateIntStat("MP_GameInstance", 1);
			}
			if (opponentPlayer != null && !IsAIGame)
			{
				CGameManager.localPlayerInfo.RegisterMultiplayerGameStart(myDisease, opponentPlayer.playerStats.MP_Rating, gameParameters.friendMode == INetwork.FriendMode.Public);
			}
		}
		CWorldScreenMP.instance.OnGameStarted();
		CDiseaseScreen.instance.OnGameStarted();
		MultiplayerEventsPopup.instance.OnGameStarted();
	}

	public override bool ChooseCountry(string countryID, bool isTimeout = false)
	{
		UnityEngine.Debug.Log("MultiplayerGame.ChooseCountry - countryID:" + countryID + ", network.IsServer:" + network.IsServer + ", isTimeout:" + isTimeout);
		myDisease = (MPDisease)CNetworkManager.network.LocalPlayerInfo.disease;
		theirDisease = (MPDisease)((myDisease != World.instance.GetDisease(0)) ? World.instance.GetDisease(0) : World.instance.GetDisease(1));
		if (isTimeout && !HasRegisteredInterest(network.LocalPlayerInfo))
		{
			myDisease.timeoutRandomPick = true;
		}
		if (network.IsServer)
		{
			if (!HasRegisteredInterest(network.LocalPlayerInfo))
			{
				if (CanPickCountry(countryID))
				{
					if (!isFirstRound)
					{
						netView.RPC(NetworkChannel.Game, "RPCStartNexusTimer", RPCTarget.All, true);
					}
					RegisterInterest(countryID, network.LocalPlayerInfo);
					CheckNexusPickRules(network.LocalPlayerInfo);
					return true;
				}
				DisplayNetworkPopup(MultiplayerMessage.PickedBanned);
				return false;
			}
			DisplayNetworkPopup(MultiplayerMessage.AlreadyPicked);
			return false;
		}
		if (countryID != "random" && countryID != "notRandom")
		{
			RegisterInterest(countryID, network.LocalPlayerInfo);
		}
		netView.RPC(NetworkChannel.Game, "RPCRegisterCountryInterest", RPCTarget.Host, true, network.LocalPlayerInfo, countryID);
		return true;
	}

	private IEnumerator CheapHackDisconnectTimeout()
	{
		yield return new WaitForSeconds(2f);
		CNetworkManager.network.TerminateAndReinitialise();
	}

	public override void EndGame(EndGameReason reason)
	{
		if (base.IsReplayActive)
		{
			return;
		}
		MultiplayerEventsPopup.instance.ClosePopup();
		if (World.instance == null)
		{
			ConfirmEndGame(reason, validForStats: false);
			return;
		}
		UnityEngine.Debug.Log("TRYING TO ENDING GAME: " + reason);
		if (gameState == GameState.EndGame)
		{
			return;
		}
		gameState = GameState.EndGame;
		UnityEngine.Debug.Log("ACTUALLY ENDING GAME: " + reason);
		if (pingCoroutine != null)
		{
			StopCoroutine(pingCoroutine);
		}
		if (analyticsCoroutine != null)
		{
			StopCoroutine(analyticsCoroutine);
		}
		bool validForStats = true;
		if (IsAIGame)
		{
			validForStats = false;
		}
		if (CNetworkManager.network.IsServer)
		{
			netView.RPC(NetworkChannel.Game, "RPCEndGame", RPCTarget.Others, true);
		}
		IPlayerInfo localPlayerInfo = CNetworkManager.network.LocalPlayerInfo;
		CPlayerInfoSteam cPlayerInfoSteam = localPlayerInfo as CPlayerInfoSteam;
		switch (reason)
		{
		case EndGameReason.DESYNC:
		{
			world.gameWon = false;
			world.gameEnded = true;
			world.gameEndResult = EndGameResult.Disconnected;
			world.winner = null;
			isInDesyncResponse = true;
			validForStats = false;
			smallDialogue = CUIManager.instance.standardConfirmOverlay;
			smallDialogue.ShowLocalised("MP_Only_Desync_Title", "MP_Only_Desync_Text", null, "OK", null, delegate
			{
				ConfirmEndGame(reason, validForStats);
			}, null, null, isEscapeable: false);
			NdemicAnalytics.PostEvent(NdemicAnalytics.EventTypePost.Disconnect, -1, -1, -1, string.Empty);
			Disease disease = localPlayerInfo.disease;
			NdemicAnalytics.RecordTechAnalytics(CGameManager.gameType, (int)base.Difficulty, cPlayerInfoSteam.PlayerID, cPlayerInfoSteam.name, cPlayerInfoSteam.GetMultiplayerRating(), isValidForStats: false, -1, disease?.technologies, disease?.genes, disease?.diseaseType ?? Disease.EDiseaseType.BACTERIA, (disease == null) ? string.Empty : disease.nexus.id, string.Empty, string.Empty);
			Analytics.Event("MP Desync Game Time", Mathf.FloorToInt(Time.realtimeSinceStartup - timeGameSessionStarted).ToString());
			return;
		}
		case EndGameReason.OPPONENT_LEFT:
			world.gameWon = true;
			world.gameEnded = true;
			world.gameEndResult = EndGameResult.Resigned;
			world.winner = localPlayerInfo.disease;
			isInDisconnectResponse = true;
			validForStats = world.DiseaseTurn >= 5;
			NdemicAnalytics.PostEvent(NdemicAnalytics.EventTypePost.Disconnect, -1, -1, -1, string.Empty);
			NdemicAnalytics.RecordTechAnalytics(CGameManager.gameType, (int)base.Difficulty, cPlayerInfoSteam.PlayerID, cPlayerInfoSteam.name, cPlayerInfoSteam.GetMultiplayerRating(), isValidForStats: true, -1, world.winner.technologies, world.winner.genes, world.winner.diseaseType, (world.winner.nexus == null) ? string.Empty : world.winner.nexus.id, string.Empty, string.Empty);
			Analytics.Event("MP Disconnect Game Time", Mathf.FloorToInt(Time.realtimeSinceStartup - timeGameSessionStarted).ToString());
			break;
		case EndGameReason.LOST_CONNECTION:
			World.instance.gameEndResult = EndGameResult.Disconnected;
			StartCoroutine(PingOnlineness(reason));
			return;
		case EndGameReason.COMPLETE:
			NdemicAnalytics.PostEvent(NdemicAnalytics.EventTypePost.Finish, -1, -1, -1, string.Empty);
			break;
		}
		ConfirmEndGame(reason, validForStats);
	}

	private IEnumerator PingOnlineness(EndGameReason reason)
	{
		smallDialogue = CUIManager.instance.standardConfirmOverlay;
		smallDialogue.ShowLocalised("MP_Checking_Disconnect_Title", "MP_Checking_Disconnect_Text", null, null, null, null, null, null, isEscapeable: false);
		yield return new WaitForSeconds(5f);
		bool isEndGamePingCheckOnline = false;
		string checkURL = "http://s.ndemiccreations.com/plague/multiplayerConfig.txt";
		WWW www = new WWW(checkURL + "?rnd=" + UnityEngine.Random.Range(0, 9999999));
		yield return www;
		if (www.isDone && string.IsNullOrEmpty(www.error))
		{
			isEndGamePingCheckOnline = true;
		}
		UnityEngine.Debug.Log("isEndGamePingCheckOnline:" + isEndGamePingCheckOnline);
		isInDisconnectResponse = true;
		bool validForStats = world.DiseaseTurn >= 50;
		UnityEngine.Debug.Log("NETWORK: " + network.IsInternetAvailable + " opponent: " + opponentPlayer);
		CUIManager.instance.HideOverlay(smallDialogue, -1f);
		if (world.DiseaseTurn < 50)
		{
			World.instance.gameEnded = true;
			World.instance.gameWon = false;
			World.instance.winner = null;
		}
		else if (!isEndGamePingCheckOnline)
		{
			world.gameWon = true;
			world.gameEnded = true;
			world.winner = opponentPlayer.disease;
		}
		else
		{
			world.gameWon = true;
			world.gameEnded = true;
			world.winner = CGameManager.localPlayerInfo.disease;
		}
		NdemicAnalytics.PostEvent(NdemicAnalytics.EventTypePost.Disconnect, -1, -1, -1, string.Empty);
		Disease disease = CGameManager.localPlayerInfo.disease;
		CPlayerInfoSteam steamPlayer = CGameManager.localPlayerInfo as CPlayerInfoSteam;
		NdemicAnalytics.RecordTechAnalytics(CGameManager.gameType, (int)base.Difficulty, steamPlayer.PlayerID, steamPlayer.name, steamPlayer.GetMultiplayerRating(), isValidForStats: true, -1, disease?.technologies, disease?.genes, disease?.diseaseType ?? Disease.EDiseaseType.BACTERIA, (disease == null) ? string.Empty : disease.nexus.id, string.Empty, string.Empty);
		Analytics.Event("MP Disconnect Game Time", Mathf.FloorToInt(Time.realtimeSinceStartup - timeGameSessionStarted).ToString());
		ConfirmEndGame(reason, validForStats);
	}

	private void ConfirmEndGame(EndGameReason reason, bool validForStats)
	{
		endGameReason = reason;
		if (!validForStats && !IsAIGame)
		{
			(CNetworkManager.network as CNetworkSteam).LocalPlayerInfo.ProcessInvalidGame(gameParameters.friendMode == INetwork.FriendMode.Public);
		}
		bool didWin = false;
		Disease diseaseWon = null;
		EndGameResult resultType = EndGameResult.Disconnected;
		if (validForStats || IsAIGame)
		{
			didWin = world.winner == CGameManager.localPlayerInfo.disease;
			diseaseWon = world.winner;
			resultType = World.instance.gameEndResult;
		}
		CUIManager.Unlock unlocked = default(CUIManager.Unlock);
		if (validForStats)
		{
			CGameManager.AwardAchievement(EAchievement.A_MP_GeneticChallenger);
			if (world.winner == CGameManager.localPlayerInfo.disease)
			{
				CGameManager.AwardAchievement(EAchievement.A_MP_GeneticDomination);
			}
			bool flag = false;
			bool flag2 = false;
			flag = opponentPlayer.GetAchievement(EAchievement.A_MP_BetaInfection);
			flag2 = opponentPlayer.GetAchievement(EAchievement.A_MP_NdemicInfection);
			if (flag)
			{
				CGameManager.AwardAchievement(EAchievement.A_MP_BetaInfection);
			}
			if (flag2)
			{
				CGameManager.AwardAchievement(EAchievement.A_MP_NdemicInfection);
			}
			IPlayerInfo player = CGameManager.localPlayerInfo;
			player.playerStats.MP_VS_Lifetime_Infected += player.disease.accumulatedInfections;
			player.playerStats.MP_VS_Lifetime_Killed += player.disease.totalKilled;
			player.playerStats.MP_VS_Lifetime_Cured += player.disease.accumulatedCures;
			player.playerStats.MP_VS_Lifetime_DNA_Spent += player.disease.evoPointsSpent;
			player.playerStats.MP_VS_Lifetime_Bubbles_Popped += player.disease.bubblesPopped;
			FieldInfo[] fields = typeof(PlayerStats).GetFields();
			int num = 2 + player.disease.genes.Count;
			FieldInfo[] array = fields;
			foreach (FieldInfo fieldInfo in array)
			{
				if (num == 0)
				{
					break;
				}
				if (fieldInfo.Name == "MP_VS_Start_Country_" + player.disease.nexus.id)
				{
					fieldInfo.SetValue(player.playerStats, (int)fieldInfo.GetValue(player.playerStats) + 1);
					num--;
					continue;
				}
				if (fieldInfo.Name == "MP_VS_DISEASE_" + player.disease.diseaseType)
				{
					fieldInfo.SetValue(player.playerStats, (int)fieldInfo.GetValue(player.playerStats) + 1);
					num--;
					continue;
				}
				foreach (Gene gene2 in player.disease.genes)
				{
					if (fieldInfo.Name == "MP_VS_GENE_" + gene2.id)
					{
						fieldInfo.SetValue(player.playerStats, (int)fieldInfo.GetValue(player.playerStats) + 1);
						num--;
					}
				}
			}
			List<Gene> list = availableGenes.FindAll((Gene a) => !player.GetGeneUnlocked(a));
			if (list.Count > 0)
			{
				Gene gene = list[UnityEngine.Random.Range(0, list.Count)];
				player.SetGeneUnlocked(gene);
				unlocked.gene = gene;
			}
			int num2 = Mathf.FloorToInt(Time.realtimeSinceStartup - timeGameSessionStarted);
			UnityEngine.Debug.Log("*************gameParameters.friendMode:" + gameParameters.friendMode);
			if (world.winner == player.disease)
			{
				player.playerStats.MP_VS_Lifetime_Games_Won++;
				player.playerStats.MP_VS_Quickest_Win = ((player.playerStats.MP_VS_Quickest_Win <= 0) ? num2 : Mathf.Min(num2, player.playerStats.MP_VS_Quickest_Win));
				(CNetworkManager.network as CNetworkSteam).LocalPlayerInfo.ProcessMultiplayerGameResult(CGameManager.localPlayerInfo.disease, ResultType.WIN, opponentPlayer.playerStats.MP_Rating, gameParameters.friendMode == INetwork.FriendMode.Public);
				Analytics.Event("MP Win Game Time", num2.ToString());
				Analytics.Event("MP Win Game Turns", world.DiseaseTurn.ToString());
				Analytics.Event("MP Win Disease Type", world.diseases[0].diseaseType.ToString());
				Analytics.Event("MP Win Start Country", player.disease.nexus.id);
				int winner = ((!havePlayersSelectedSameCountry) ? 1 : (-2));
				CPlayerInfoSteam cPlayerInfoSteam = CGameManager.localPlayerInfo as CPlayerInfoSteam;
				NdemicAnalytics.RecordTechAnalytics(CGameManager.gameType, (int)base.Difficulty, cPlayerInfoSteam.PlayerID, cPlayerInfoSteam.name, cPlayerInfoSteam.GetMultiplayerRating(), isValidForStats: true, winner, CGameManager.localPlayerInfo.disease.technologies, CGameManager.localPlayerInfo.disease.genes, CGameManager.localPlayerInfo.disease.diseaseType, CGameManager.localPlayerInfo.disease.nexus.id, string.Empty, string.Empty);
				List<string> list2 = new List<string>();
				if (player.GetIntStat("UNLOCK_MP_VIRUS") == 0)
				{
					list2.Add("UNLOCK_MP_VIRUS");
				}
				if (player.GetIntStat("UNLOCK_MP_BIO_WEAPON") == 0)
				{
					list2.Add("UNLOCK_MP_BIO_WEAPON");
				}
				if (player.GetIntStat("UNLOCK_MP_FUNGUS") == 0)
				{
					list2.Add("UNLOCK_MP_FUNGUS");
				}
				if (player.GetIntStat("UNLOCK_MP_PARASITE") == 0)
				{
					list2.Add("UNLOCK_MP_PARASITE");
				}
				if (list2.Count > 0)
				{
					if (player.playerStats.MP_DiseaseUnlockCounter > 5)
					{
						player.playerStats.MP_DiseaseUnlockCounter = 1;
					}
					else if (player.playerStats.MP_DiseaseUnlockCounter == 5)
					{
						string text = list2[UnityEngine.Random.Range(0, list2.Count)];
						player.SetIntStat(text, 1);
						Disease.EDiseaseType[] array2 = (Disease.EDiseaseType[])Enum.GetValues(typeof(Disease.EDiseaseType));
						for (int j = 0; j < array2.Length; j++)
						{
							if (array2[j].ToString() == text.Substring("UNLOCK_MP_".Length))
							{
								unlocked.disease = array2[j];
								break;
							}
						}
					}
				}
			}
			else
			{
				if (world.winner == null)
				{
					(CNetworkManager.network as CNetworkSteam).LocalPlayerInfo.ProcessMultiplayerGameResult(player.disease, ResultType.DRAW, opponentPlayer.playerStats.MP_Rating, gameParameters.friendMode == INetwork.FriendMode.Public);
				}
				else
				{
					player.playerStats.MP_VS_Quickest_Loss = ((player.playerStats.MP_VS_Quickest_Loss <= 0) ? num2 : Mathf.Min(num2, player.playerStats.MP_VS_Quickest_Loss));
					(CNetworkManager.network as CNetworkSteam).LocalPlayerInfo.ProcessMultiplayerGameResult(player.disease, ResultType.LOSE, opponentPlayer.playerStats.MP_Rating, gameParameters.friendMode == INetwork.FriendMode.Public);
				}
				Analytics.Event("MP Lose Game Time", num2.ToString());
				Analytics.Event("MP Lose Game Turns", world.DiseaseTurn.ToString());
				Analytics.Event("MP Lose Disease Type", world.diseases[0].diseaseType.ToString());
				Analytics.Event("MP Lose Start Country", player.disease.nexus.id);
				int winner2 = (havePlayersSelectedSameCountry ? (-2) : 0);
				CPlayerInfoSteam cPlayerInfoSteam2 = player as CPlayerInfoSteam;
				NdemicAnalytics.RecordTechAnalytics(CGameManager.gameType, (int)base.Difficulty, cPlayerInfoSteam2.PlayerID, cPlayerInfoSteam2.name, cPlayerInfoSteam2.GetMultiplayerRating(), isValidForStats: true, winner2, player.disease.technologies, player.disease.genes, player.disease.diseaseType, player.disease.nexus.id, string.Empty, string.Empty);
			}
		}
		CNetworkManager.network.SaveLocalPlayerData();
		unlocked.gameType = CGameManager.gameType;
		CInterfaceManager.instance.EndGame(CGameManager.gameType, didWin, diseaseWon, resultType, unlocked);
		if (world.DiseaseTurn > 0)
		{
			StartCoroutine(ExportMultiplayerGameLogCo());
		}
	}

	private IEnumerator ExportMultiplayerGameLogCo()
	{
		yield return null;
		ExportMultiplayerGameLog();
	}

	private StringBuilder AppendDiseaseTag(StringBuilder builder, int winner, int id)
	{
		builder.Append((id != winner) ? "Loser" : "Winner").Append("(").Append(id)
			.Append(")");
		return builder;
	}

	public void ExportMultiplayerGameLog()
	{
		int num = -1;
		if (world.gameWon)
		{
			num = world.winner.id;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("------- MP Gameplay Log ------").AppendLine();
		for (int i = 0; i < world.diseases.Count; i++)
		{
			Disease disease = world.diseases[i];
			AppendDiseaseTag(stringBuilder, num, disease.id).Append(": name = ").Append(disease.name).Append(": type = ")
				.Append(disease.diseaseType)
				.AppendLine();
			if (disease.nexus != null)
			{
				AppendDiseaseTag(stringBuilder, num, disease.id).Append(": nexus = ").Append(disease.nexus.id).AppendLine();
			}
			for (int j = 0; j < disease.genes.Count; j++)
			{
				AppendDiseaseTag(stringBuilder, num, disease.id).Append(": gene = ").Append(disease.genes[j].id).AppendLine();
			}
		}
		for (int k = 0; k < replayData.replayEvents.Count; k++)
		{
			ReplayData.ReplayEvent replayEvent = replayData.replayEvents[k];
			int diseaseID = replayEvent.diseaseID;
			if (replayEvent.type == ReplayData.ReplayEventType.BONUS_ICON_PRESSED)
			{
				stringBuilder.Append("[").Append(replayEvent.turn).Append("] ");
				AppendDiseaseTag(stringBuilder, num, diseaseID).Append(": POP BUBBLE - ID: ").Append(replayEvent.id).AppendLine();
			}
			else if (replayEvent.type == ReplayData.ReplayEventType.TECH_EVOLVED)
			{
				stringBuilder.Append("[").Append(replayEvent.turn).Append("] ");
				AppendDiseaseTag(stringBuilder, num, diseaseID).Append(": tech = ").Append(replayEvent.param).AppendLine();
			}
			else if (replayEvent.type == ReplayData.ReplayEventType.TECH_DEEVOLVED)
			{
				stringBuilder.Append("[").Append(replayEvent.turn).Append("] ");
				AppendDiseaseTag(stringBuilder, num, diseaseID).Append(": devolve = ").Append(replayEvent.param).AppendLine();
			}
			else if (replayEvent.type == ReplayData.ReplayEventType.LOG_MESSAGE)
			{
				stringBuilder.Append("[").Append(replayEvent.turn).Append("] ");
				AppendDiseaseTag(stringBuilder, num, diseaseID).Append(": LOG = ").Append(replayEvent.param).AppendLine();
			}
			else if (replayEvent.type == ReplayData.ReplayEventType.EVO_POINTS)
			{
				stringBuilder.Append("[").Append(replayEvent.turn).Append("] ");
				AppendDiseaseTag(stringBuilder, num, diseaseID).Append(": evo change: ").Append(replayEvent.id).AppendLine();
			}
			else if (replayEvent.type == ReplayData.ReplayEventType.UNSCHEDULED_FLIGHT)
			{
				stringBuilder.Append("[").Append(replayEvent.turn).Append("] ");
				AppendDiseaseTag(stringBuilder, num, diseaseID).Append(": make unscheduled flight: ").Append(replayEvent.param).AppendLine();
			}
			else if (replayEvent.type == ReplayData.ReplayEventType.BENIGN_MIMIC)
			{
				stringBuilder.Append("[").Append(replayEvent.turn).Append("] ");
				AppendDiseaseTag(stringBuilder, num, diseaseID).Append(": do benign mimic: ").Append(replayEvent.param).AppendLine();
			}
			else if (replayEvent.type == ReplayData.ReplayEventType.IMMUNE_SHOCK)
			{
				stringBuilder.Append("[").Append(replayEvent.turn).Append("] ");
				AppendDiseaseTag(stringBuilder, num, diseaseID).Append(": do immune shock: ").Append(replayEvent.param).AppendLine();
			}
			else if (replayEvent.type == ReplayData.ReplayEventType.POST_TURN_LOG)
			{
				stringBuilder.Append("[").Append(replayEvent.turn).Append("] ");
				AppendDiseaseTag(stringBuilder, num, diseaseID).Append(": END TURN = ").Append(replayEvent.param).AppendLine();
			}
		}
		stringBuilder.Append(num + " won : " + (world as MPWorld).gameOverDescription);
		UnityEngine.Debug.Log(stringBuilder.ToString());
	}

	public override void ReplayGame()
	{
		network.LocalPlayerInfo = CGameManager.localPlayerInfo;
		base.ReplayGame();
		for (int i = 0; i < world.diseases.Count; i++)
		{
			Disease disease = world.diseases[i];
			if (!replayData.geneStore.ContainsKey(disease.id))
			{
				continue;
			}
			List<Gene> list = new List<Gene>();
			string[] array = replayData.geneStore[disease.id];
			foreach (string geneId in array)
			{
				UnityEngine.Debug.Log("____geneId:" + geneId);
				Gene gene2 = availableGenes.Find((Gene gene) => gene.id == geneId);
				if (gene2 != null)
				{
					list.Add(gene2);
				}
			}
			UnityEngine.Debug.Log("(" + disease.name + ") APPLY GENES - num genes:" + list.Count);
			disease.ApplyGenes(list.ToArray());
		}
	}

	public override void ChooseDisease(string diseaseName, Disease.EDiseaseType diseaseType)
	{
		if (network.IsServer)
		{
			AddDisease(diseaseName, diseaseType, CGameManager.localPlayerInfo, Disease.GetCheatFlags(cheatsUsed));
			return;
		}
		netView.RPC(NetworkChannel.Game, "RPCChooseDisease", RPCTarget.Host, true, diseaseName, diseaseType.ToString(), network.LocalPlayerInfo, Disease.GetCheatFlags(cheatsUsed));
	}

	public override Disease AddDisease(string diseaseName, Disease.EDiseaseType diseaseType, IPlayerInfo player, int cheatFlags)
	{
		Disease disease = base.AddDisease(diseaseName, diseaseType, player, cheatFlags);
		if (disease != null)
		{
			disease.showExtraPopups = false;
			if (player != null)
			{
				netView.RPC(NetworkChannel.Game, "RPCAddDisease", RPCTarget.Others, true, diseaseName, diseaseType.ToString(), player, cheatFlags);
			}
		}
		return disease;
	}

	public override GameStats RecordStats(Disease forDisease)
	{
		if (!gameHistory.GameStats.ContainsKey(forDisease.id))
		{
			gameHistory.GameStats[forDisease.id] = new List<GameStats>();
		}
		MPGameStats mPGameStats = new MPGameStats(forDisease, (forDisease != World.instance.GetDisease(0)) ? World.instance.GetDisease(0) : World.instance.GetDisease(1));
		gameHistory.GameStats[forDisease.id].Add(mPGameStats);
		return mPGameStats;
	}

	protected override void DebugDiseaseStats(GameStats stats)
	{
	}

	public override void RecoverGameState(string fromState, string replayState)
	{
		if (!string.IsNullOrEmpty(fromState))
		{
			LoadGameState(fromState, replayState);
		}
	}

	public override ISaves.SaveMetaData SaveGame(int slotID)
	{
		throw new Exception("Cannot save a multiplayer game.");
	}

	public override string GetSerializedGameState()
	{
		int timeElapsed = Mathf.FloorToInt(Time.realtimeSinceStartup - timeGameSessionStarted);
		return GameSerializer.Save(this, world, gameHistory, timeElapsed, networking: true);
	}

	public override void DroneSetSpawnPosition(Vehicle vehicle)
	{
		netView.RPC(NetworkChannel.Game, "RPCDroneSetSpawnPosition", RPCTarget.Others, vehicle.id, vehicle.sourcePosition);
	}

	public void ContinueAsSinglePlayer()
	{
		Analytics.Event("MP Winner Play On", Mathf.FloorToInt(Time.realtimeSinceStartup - timeGameSessionStarted).ToString());
		IsSPContinue = true;
		World.instance.winner = null;
		World.instance.gameWon = false;
		World.instance.gameEnded = false;
		replayData.AddEvent(ReplayData.ReplayEventType.MP_PART_ENDED, World.instance.DiseaseTurn, World.instance.eventTurn, CGameManager.localPlayerInfo.disease, string.Empty);
		SwitchToSinglePlayer(CGameManager.localPlayerInfo.disease);
		gameState = GameState.InProgress;
		DiseaseTrailParticles.instance.UpdateVisibility();
		base.actualSpeed = 1;
		CGameManager.GameSpeedChanged(1);
		CUIManager.instance.SetActiveScreen("HUDScreen", 0f, 0f);
	}

	protected override void FireReplayEvent(ReplayData.ReplayEvent replayEvent)
	{
		if (replayEvent.type == ReplayData.ReplayEventType.MP_PART_ENDED)
		{
			SwitchToSinglePlayer(World.instance.GetDisease(replayEvent.diseaseID));
		}
		else
		{
			base.FireReplayEvent(replayEvent);
		}
	}

	private void SwitchToSinglePlayer(Disease d)
	{
		CInterfaceManager.instance.MultiPlayerToSinglePlayer();
		Disease disease = null;
		for (int i = 0; i < World.instance.diseases.Count; i++)
		{
			if (World.instance.diseases[i] != d)
			{
				disease = World.instance.diseases[i];
			}
		}
		for (int j = 0; j < World.instance.countries.Count; j++)
		{
			MPCountry mPCountry = (MPCountry)World.instance.countries[j];
			mPCountry.TransferAllInfected(disease, d);
		}
		disease.globalInfectiousness = 0f;
		disease.globalSeverity = 0f;
		disease.globalLethality = 0f;
		disease.globalInfectiousnessMax = 0f;
		disease.globalSeverityMax = 0f;
		disease.globalLethalityMax = 0f;
		disease.cureFlag = true;
		UnityEngine.Debug.Log("----evoPoints:" + d.evoPoints + ", points:" + 50);
		d.evoPoints += 50;
	}

	protected override bool CanSeeDots(LocalDisease _ld)
	{
		if (CGameManager.game != null && CGameManager.game.IsReplayActive)
		{
			return true;
		}
		if (CGameManager.game != null && CGameManager.game.CurrentGameState == GameState.EndGame)
		{
			return true;
		}
		MPLocalDisease mPLocalDisease = _ld as MPLocalDisease;
		if (mPLocalDisease != null)
		{
			if (mPLocalDisease.isVisible)
			{
				return true;
			}
			if (mPLocalDisease.disease.nexusVisibility)
			{
				Disease disease = CNetworkManager.network.LocalPlayerInfo.disease;
				foreach (KeyValuePair<string, NexusObject> item in CInterfaceManager.instance.nexusMap)
				{
					if (item.Value.disease != disease)
					{
						LocalDisease localDisease = item.Value.country.GetLocalDisease(disease);
						if (localDisease.infectedPopulation > 0 || localDisease.deadPercent > 0f)
						{
							return true;
						}
					}
				}
			}
			if (mPLocalDisease.infectedPopulation > 0 || mPLocalDisease.deadPercent > 0f)
			{
				mPLocalDisease.isVisible = true;
				return true;
			}
		}
		MultiplayerGame multiplayerGame = CGameManager.game as MultiplayerGame;
		if ((bool)multiplayerGame && multiplayerGame.IsSPContinue)
		{
			return true;
		}
		MPCountry mPCountry = mPLocalDisease.country as MPCountry;
		bool result = false;
		if (mPCountry.activeGemEffects.Count > 0)
		{
			foreach (GemEffect activeGemEffect in mPCountry.activeGemEffects)
			{
				if (activeGemEffect.providesVisibility && activeGemEffect.disease == CGameManager.localPlayerInfo.disease)
				{
					result = true;
				}
			}
			return result;
		}
		return result;
	}

	public void OnEndGameReached()
	{
		base.actualSpeed = 0;
		CGameManager.GameSpeedChanged(0);
	}

	public override void SetSpeed(int gameSpeed)
	{
		UnityEngine.Debug.Log("MultiplayerGame.SetSpeed - gameSpeed:" + gameSpeed);
		if (base.IsReplayActive || IsSPContinue)
		{
			base.actualSpeed = (wantedSpeed = gameSpeed);
			CGameManager.GameSpeedChanged(0);
			return;
		}
		if (IsAIGame)
		{
			base.actualSpeed = gameSpeed;
			CGameManager.GameSpeedChanged(base.actualSpeed);
		}
		else if (resumeSpeedCountdownTick < 0)
		{
			return;
		}
		wantedSpeed = gameSpeed;
		CGameManager.localPlayerInfo.gameSpeed = gameSpeed;
		if (!IsAIGame)
		{
			if (netView != null)
			{
				netView.RPC(NetworkChannel.Game, "RPCSetSpeed", RPCTarget.Others, gameSpeed, network.LocalPlayerInfo);
			}
			CheckNetSpeed();
		}
	}

	public override void TriggerEventUpdate(int seed)
	{
		if (!base.IsReplayActive)
		{
			netView.RPC(NetworkChannel.Game, "RPCEventUpdate", RPCTarget.Others, true, seed, world.eventTurn + 1, world.DiseaseTurn);
		}
		base.TriggerEventUpdate(seed);
	}

	public override void TriggerGameUpdate(int seed)
	{
		base.TriggerGameUpdate(seed);
		List<GemEffect> updatedGems = (world as MPWorld).updatedGems;
		if (updatedGems.Count > 0 && !base.IsReplayActive)
		{
			CInterfaceManager.instance.SpawnAndUpdateGems(updatedGems);
		}
		updatedGems.Clear();
		if (!IsSPContinue)
		{
			CalculateScore();
		}
		if (network.IsServer && !base.IsReplayActive)
		{
			string text = string.Empty;
			for (int i = 0; i < world.diseases.Count; i++)
			{
				text = text + "|" + world.diseases[i].totalControlledInfected;
				text = text + "|" + world.diseases[i].evoPoints;
				text = text + "|" + world.diseases[i].infectedPointsPot;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			string text2 = DataPacket.GenerateHash(bytes, HashingAlgorithm.RIPEMD160).Substring(0, 4);
			netView.RPC(NetworkChannel.Game, "RPCGameUpdate", RPCTarget.Others, true, seed, world.DiseaseTurn, text2);
		}
		Dictionary<Disease, MPCountry> updatedNexuses = (world as MPWorld).updatedNexuses;
		if (updatedNexuses.Count > 0)
		{
			foreach (KeyValuePair<Disease, MPCountry> item in updatedNexuses)
			{
				Disease key = item.Key;
				MPCountry value = item.Value;
				CInterfaceManager.instance.SpawnAndUpdateNexus(key, value);
			}
			updatedNexuses.Clear();
		}
		Dictionary<Disease, MPCountry> activeNexuses = (world as MPWorld).activeNexuses;
		if (activeNexuses.Count > 0)
		{
			foreach (KeyValuePair<Disease, MPCountry> item2 in activeNexuses)
			{
				Disease key2 = item2.Key;
				MPCountry value2 = item2.Value;
				CInterfaceManager.instance.SpawnNexusDNABubble(key2, value2);
			}
			activeNexuses.Clear();
		}
		if (!IsAIGame || base.IsReplayActive)
		{
			return;
		}
		for (int num = bonusIcons.Count - 1; num >= 0; num--)
		{
			BonusIcon bonusIcon = bonusIcons[num];
			if (bonusIcon.disease == theirDisease && World.instance.DiseaseTurn > bonusIcon.bornTurn && world.ClickBonusIcon(bonusIcon, theirDisease))
			{
				bonusIcons.Remove(bonusIcon);
				CInterfaceManager.instance.ClickBonus(bonusIcon);
				replayData.AddEvent(ReplayData.ReplayEventType.BONUS_ICON_PRESSED, world.DiseaseTurn, world.eventTurn, theirDisease, bonusIcon.id);
			}
		}
		if (!aiController)
		{
			aiController = base.gameObject.AddComponent<MPAIController>();
		}
		aiController.AIUpdate();
	}

	protected override string GetReplayDesyncInfo(Disease d)
	{
		return GetPostTurnLog(d as MPDisease);
	}

	protected override string GetPostTurnLog(Disease d0)
	{
		MPDisease mPDisease = d0 as MPDisease;
		string text = "[ID:" + mPDisease.id + ", name:" + mPDisease.name + "]";
		text = text + ", evoPoi: " + mPDisease.mData.evoPoints;
		text = text + ", dnaPoiGai: " + mPDisease.mData.dnaPointsGained;
		text = text + ", TotInf: " + mPDisease.mData.totalInfected;
		text = text + ", TotConInf: " + mPDisease.mData.totalControlledInfected;
		text = text + ", InfPoiPot: " + mPDisease.mData.infectedPointsPot;
		text = text + ", TotDead: " + mPDisease.mData.totalDead;
		text = text + ", DeadThisTurn: " + mPDisease.mData.deadThisTurn;
		text = text + ", CurPer: " + mPDisease.mData.cureCompletePercent;
		return text + ", InfInc: " + mPDisease.mData.infectedIncome;
	}

	public void AIEvolveTech(Disease disease, Technology technology)
	{
		disease.EvolveTech(technology, free: false);
		replayData.AddEvent(ReplayData.ReplayEventType.TECH_EVOLVED, world.DiseaseTurn, world.eventTurn, disease, technology.id);
	}

	public override bool EvolveTech(Technology technology)
	{
		if (network.IsServer)
		{
			if (base.EvolveTech(technology))
			{
				CDiseaseScreen cDiseaseScreen = CUIManager.instance.GetCurrentScreen() as CDiseaseScreen;
				if (cDiseaseScreen != null)
				{
					cDiseaseScreen.EndEvolve(technology);
				}
				netView.RPC(NetworkChannel.Game, "RPCEvolveTech", RPCTarget.Others, true, technology.id, network.LocalPlayerInfo, world.DiseaseTurn, world.eventTurn);
				return true;
			}
		}
		else
		{
			requestedEvolutions[technology.id] = true;
			netView.RPC(NetworkChannel.Game, "RPCTryEvolveTech", RPCTarget.Host, true, technology.id, network.LocalPlayerInfo);
		}
		return false;
	}

	public bool PreloadEvolveTech(MPDisease disease, Technology technology)
	{
		if (network.IsServer)
		{
			if (disease == network.LocalPlayerInfo.disease)
			{
				EvolveTech(technology);
			}
			else if (IsAIGame)
			{
				RPCTryEvolveTech(technology.id, network.PlayerInfos[0]);
			}
			else
			{
				RPCTryEvolveTech(technology.id, (network.PlayerInfos[0] == network.LocalPlayerInfo) ? network.PlayerInfos[1] : network.PlayerInfos[0]);
			}
		}
		return false;
	}

	public override bool DeEvolveTech(Technology technology)
	{
		if (network.IsServer)
		{
			if (base.DeEvolveTech(technology))
			{
				CDiseaseScreen cDiseaseScreen = CUIManager.instance.GetCurrentScreen() as CDiseaseScreen;
				if (cDiseaseScreen != null)
				{
					cDiseaseScreen.EndEvolve(technology);
				}
				netView.RPC(NetworkChannel.Game, "RPCDeEvolveTech", RPCTarget.Others, true, technology.id, network.LocalPlayerInfo);
				return true;
			}
		}
		else
		{
			requestedDeEvolutions[technology.id] = true;
			netView.RPC(NetworkChannel.Game, "RPCTryDeEvolveTech", RPCTarget.Host, true, technology.id, network.LocalPlayerInfo);
		}
		return false;
	}

	public override bool ClickBonusIcon(BonusIcon bonusIcon)
	{
		if (base.IsReplayActive)
		{
			return false;
		}
		if (network.IsServer)
		{
			if (base.ClickBonusIcon(bonusIcon))
			{
				netView.RPC(NetworkChannel.Game, "RPCBonusClicked", RPCTarget.Others, true, bonusIcon.id, network.LocalPlayerInfo);
				return true;
			}
			UnityEngine.Debug.Log("CANNOT CLICK: " + bonusIcon.id);
		}
		else
		{
			netView.RPC(NetworkChannel.Game, "RPCBonusTryClick", RPCTarget.Host, true, bonusIcon.id, network.LocalPlayerInfo);
		}
		return false;
	}

	public override void StartHideBonusIcon(BonusIcon bonusIcon)
	{
		if (!base.IsReplayActive && network.IsServer)
		{
			base.StartHideBonusIcon(bonusIcon);
			netView.RPC(NetworkChannel.Game, "RPCStartBonusHidden", RPCTarget.Others, true, bonusIcon.id);
		}
	}

	public override void HideBonusIcon(BonusIcon bonusIcon)
	{
		if (!base.IsReplayActive && CNetworkManager.network.IsServer)
		{
			base.HideBonusIcon(bonusIcon);
			netView.RPC(NetworkChannel.Game, "RPCBonusHidden", RPCTarget.Others, bonusIcon.id);
		}
	}

	public override void VehicleArrived(Vehicle vehicle, Vector3? position = null)
	{
		if (!network.IsServer || base.IsReplayActive)
		{
			return;
		}
		base.VehicleArrived(vehicle, position);
		if (vehicle.infectedTotal > 0)
		{
			string empty = string.Empty;
			empty = vehicle.infectedTotal + " total ";
			if (vehicle.infected != null)
			{
				for (int i = 0; i < vehicle.infected.Length; i++)
				{
					string text = empty;
					empty = text + world.GetDisease(i).name + "=" + vehicle.infected[i] + " ";
				}
			}
		}
		bool flag = position.HasValue;
		if (flag && vehicle.type != Vehicle.EVehicleType.ZombieHorde && vehicle.type != Vehicle.EVehicleType.Drone && vehicle.subType != Vehicle.EVehicleSubType.Neurax && vehicle.subType != Vehicle.EVehicleSubType.ApeLabPlane)
		{
			flag = false;
		}
		if (flag)
		{
			netView.RPC(NetworkChannel.Game, "RPCVehicleArrived", RPCTarget.Others, vehicle.id, position.Value);
		}
		else
		{
			netView.RPC(NetworkChannel.Game, "RPCVehicleArrived", RPCTarget.Others, vehicle.id);
		}
	}

	public override DiseaseColourSet GetColourSet(Disease disease)
	{
		int num = 0;
		if (disease != CGameManager.localPlayerInfo.disease)
		{
			num = disease.id;
			if (num == 0)
			{
				num = CGameManager.localPlayerInfo.disease.id;
			}
		}
		if (disease.diseaseType == Disease.EDiseaseType.NECROA)
		{
			return zombieDiseaseColourSets[num % zombieDiseaseColourSets.Length];
		}
		if (disease.diseaseType == Disease.EDiseaseType.NEURAX)
		{
			return neuraxDiseaseColourSets[num % neuraxDiseaseColourSets.Length];
		}
		if (disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
		{
			return simianDiseaseColourSets[num % simianDiseaseColourSets.Length];
		}
		if (disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
		{
			return vampireDiseaseColourSets[num % vampireDiseaseColourSets.Length];
		}
		return diseaseColourSets[num % diseaseColourSets.Length];
	}

	public override void UpdateAchievements()
	{
		world.ClearAchievements();
	}

	public override void GameUpdate()
	{
		if (gameState == GameState.ChoosingCountry && !isFirstRound && hasTimerStarted)
		{
			nexusPickTimer -= Time.deltaTime;
			if (nexusPickTimer <= 0f && !requestedRandom)
			{
				nexusPickTimer = 0f;
				requestedRandom = true;
				ChooseCountry("random", isTimeout: true);
			}
			CCountrySelect.instance.SetMPCountdown(nexusPickTimer / 60f);
		}
		else
		{
			CCountrySelect.instance.ClearMPCountdown();
		}
		if (gameState == GameState.EndGame || gameState == GameState.None)
		{
			return;
		}
		if (network.NumberOfConnectedPlayers == 1)
		{
			NotifyOpponentLeft((theirDisease == null) ? CLocalisationManager.GetText("MP_Opponent") : theirDisease.name);
		}
		if (!base.IsReplayActive && network.NumberOfConnectedPlayers == 1 && !IsAIGame && World.instance != null && !World.instance.gameEnded && !IsSPContinue)
		{
			EndGame(EndGameReason.OPPONENT_LEFT);
		}
		if (CGameManager.game.CurrentGameState != GameState.InProgress)
		{
			return;
		}
		if (isGameOutOfSync)
		{
			EndGame(EndGameReason.DESYNC);
		}
		if (network.NetworkState != CNetworkManager.ENetworkState.InGame)
		{
			return;
		}
		if (resumeSpeedCountdownTick < 0 && Time.time - lastTimerResumeMark > 1f)
		{
			resumeSpeedCountdownTick++;
			if (resumeSpeedCountdownTick == 0)
			{
				CSoundManager.instance.PlaySFX("multiplayer_chatsend");
				base.actualSpeed = 1;
				SetSpeed(1);
			}
			else
			{
				CGameManager.GameSpeedChanged(resumeSpeedCountdownTick, hasChanged: false);
			}
			lastTimerResumeMark = Time.time;
		}
		if (network.IsServer || base.IsReplayActive)
		{
			base.GameUpdate();
		}
	}

	public override void CreateUnscheduledFlight(Country fromCountry, Country toCountry, Disease disease, Vector3 sourcePosition, Vector3 endPosition)
	{
		if (network.IsServer)
		{
			int num = ProcessUnscheduledFlight(disease, fromCountry, toCountry, sourcePosition, endPosition);
			if (num > 0)
			{
				netView.RPC(NetworkChannel.Game, "RPCCreateUnscheduledFlight", RPCTarget.Others, true, fromCountry.id, toCountry.id, sourcePosition, endPosition, num, network.LocalPlayerInfo, world.DiseaseTurn, world.eventTurn);
			}
		}
		else
		{
			netView.RPC(NetworkChannel.Game, "RPCTryCreateUnscheduledFlight", RPCTarget.Host, true, fromCountry.id, toCountry.id, sourcePosition, endPosition, network.LocalPlayerInfo);
		}
	}

	protected override int ProcessUnscheduledFlight(Disease disease, Country fromCountry, Country toCountry, Vector3 sourcePosition, Vector3 endPosition, int presetInfected = -1)
	{
		int activeAbilityCost = CGameManager.GetActiveAbilityCost(EAbilityType.unscheduled_flight, disease);
		UnityEngine.Debug.Log("[" + world.DiseaseTurn + "].ProcessUnscheduledFlight - disease.evoPoints:" + disease.evoPoints + ", cost:" + activeAbilityCost + ", fromCountry.GetLocalDisease(disease).allInfected:" + fromCountry.GetLocalDisease(disease).allInfected + ", CGameManager.UNSCHEDULED_FLIGHT_MINIMUM:" + 1000);
		if (disease.evoPoints >= activeAbilityCost && fromCountry.GetLocalDisease(disease).allInfected > 1000)
		{
			disease.SpendEvoPoints(activeAbilityCost);
			int num = ((presetInfected != -1) ? presetInfected : CUtils.IntRand(10, 30));
			MPWorld mPWorld = (MPWorld)world;
			mPWorld.CreateUnscheduledFlight(disease, new Vector3[2] { sourcePosition, endPosition }, new Country[2] { fromCountry, toCountry }, num);
			if (!base.IsReplayActive)
			{
				UnityEngine.Debug.Log("[" + world.DiseaseTurn + "].ProcessUnscheduledFlight - ADD REPLAY EVENT[" + world.DiseaseTurn + "][" + world.eventTurn + "] - " + fromCountry.id + ":" + toCountry.id + ":" + num);
				replayData.AddEvent(ReplayData.ReplayEventType.UNSCHEDULED_FLIGHT, world.DiseaseTurn, world.eventTurn, disease, fromCountry.id + ":" + toCountry.id + ":" + num);
			}
			CInterfaceManager.instance.UpdateInterface();
			return num;
		}
		UnityEngine.Debug.LogError("Client tried to create unscheduled flight but insufficient evo points or current population");
		return -1;
	}

	public override void CreateNukeLaunch(Country fromCountry, Country toCountry, Disease disease, Vector3 sourcePosition, Vector3 endPosition)
	{
		if (network.IsServer)
		{
			ProcessNukeLaunch(disease, fromCountry, toCountry, sourcePosition, endPosition);
			netView.RPC(NetworkChannel.Game, "RPCCreateNukeLaunch", RPCTarget.Others, true, fromCountry.id, toCountry.id, sourcePosition, endPosition, network.LocalPlayerInfo, world.DiseaseTurn, world.eventTurn);
		}
		else
		{
			netView.RPC(NetworkChannel.Game, "RPCTryCreateNukeLaunch", RPCTarget.Host, true, fromCountry.id, toCountry.id, sourcePosition, endPosition, network.LocalPlayerInfo);
		}
	}

	public override void ProcessNukeLaunch(Disease disease, Country fromCountry, Country toCountry, Vector3 sourcePosition, Vector3 endPosition)
	{
		MPWorld mPWorld = (MPWorld)world;
		mPWorld.CreateNukeLaunch(disease, new Vector3[2] { sourcePosition, endPosition }, new Country[2] { fromCountry, toCountry });
		if (!base.IsReplayActive)
		{
			replayData.AddEvent(ReplayData.ReplayEventType.NUKE_LAUNCH, world.DiseaseTurn, world.eventTurn, disease, fromCountry.id + ":" + toCountry.id);
		}
		CInterfaceManager.instance.UpdateInterface();
	}

	[RPC]
	public override void ImmuneShock(string countryID, Vector3 pos, IPlayerInfo playerSender)
	{
		if (IsAIGame)
		{
			ProcessImmuneShock(countryID, pos, playerSender.disease);
		}
		else if (network.IsServer)
		{
			netView.RPC(NetworkChannel.Game, "RPCImmuneShock", RPCTarget.All, true, countryID, pos, playerSender);
		}
		else
		{
			netView.RPC(NetworkChannel.Game, "ImmuneShock", RPCTarget.Host, true, countryID, pos, playerSender);
		}
	}

	protected override void ProcessImmuneShock(string countryID, Vector3 pos, Disease disease)
	{
		Country country = world.countries.Find((Country a) => a.id == countryID);
		int activeAbilityCost = CGameManager.GetActiveAbilityCost(EAbilityType.immune_shock, disease);
		if (disease.evoPoints >= activeAbilityCost)
		{
			disease.SpendEvoPoints(activeAbilityCost);
			MPLocalDisease mPLocalDisease = (MPLocalDisease)country.GetLocalDisease(disease);
			mPLocalDisease.ImmuneShock();
			(disease as MPDisease).RecordActiveAbilityUse(EAbilityType.immune_shock);
			CInterfaceManager.instance.GetCountryView(mPLocalDisease.country.id).ImmuneShockEffect(pos, disease == myDisease);
			if (!base.IsReplayActive)
			{
				replayData.AddEvent(ReplayData.ReplayEventType.IMMUNE_SHOCK, world.DiseaseTurn, world.eventTurn, disease, country.id + ":" + pos.x + ":" + pos.y + ":" + pos.z);
			}
		}
		else
		{
			UnityEngine.Debug.Log("Immune Shock Cost Failed: " + disease.name + " points: " + disease.evoPoints + " cost: " + activeAbilityCost);
		}
	}

	[RPC]
	public void RPCImmuneShock(string countryID, Vector3 pos, IPlayerInfo playerSender)
	{
		if (playerSender != null)
		{
			ProcessImmuneShock(countryID, pos, playerSender.disease);
		}
	}

	[RPC]
	public override void BenignMimic(string countryID, Vector3 pos, IPlayerInfo playerSender)
	{
		if (IsAIGame)
		{
			RPCBenignMimic(countryID, pos, playerSender);
		}
		if (network.IsServer)
		{
			netView.RPC(NetworkChannel.Game, "RPCBenignMimic", RPCTarget.All, true, countryID, pos, playerSender);
		}
		else
		{
			netView.RPC(NetworkChannel.Game, "BenignMimic", RPCTarget.Host, true, countryID, pos, playerSender);
		}
	}

	public override void ProcessBenignMimic(string countryID, Vector3 pos, Disease disease)
	{
		Country country = world.countries.Find((Country a) => a.id == countryID);
		int activeAbilityCost = CGameManager.GetActiveAbilityCost(EAbilityType.benign_mimic, disease);
		UnityEngine.Debug.Log("[" + world.DiseaseTurn + "]. ProcessBenignMimic - country:" + country.name + ", by:" + disease.name);
		MPLocalDisease mPLocalDisease = (MPLocalDisease)country.GetLocalDisease(disease);
		if (disease.evoPoints >= activeAbilityCost && mPLocalDisease.benignMimicCounter <= 0)
		{
			disease.SpendEvoPoints(activeAbilityCost);
			mPLocalDisease.BenignMimic();
			(disease as MPDisease).RecordActiveAbilityUse(EAbilityType.benign_mimic);
			CInterfaceManager.instance.GetCountryView(mPLocalDisease.country.id).BenignMimicEffect(pos, disease == myDisease);
			if (!base.IsReplayActive)
			{
				replayData.AddEvent(ReplayData.ReplayEventType.BENIGN_MIMIC, world.DiseaseTurn, world.eventTurn, disease, country.id + ":" + pos.x + ":" + pos.y + ":" + pos.z);
			}
		}
		else
		{
			UnityEngine.Debug.Log("Benign Mimic Cost Failed: " + disease.name + " points: " + disease.evoPoints + " cost: " + activeAbilityCost + " counter: " + mPLocalDisease.benignMimicCounter);
		}
	}

	[RPC]
	public void RPCBenignMimic(string countryID, Vector3 pos, IPlayerInfo playerSender)
	{
		if (playerSender != null)
		{
			ProcessBenignMimic(countryID, pos, playerSender.disease);
		}
	}

	[RPC]
	public override void CreateNukeStrike(string countryID, Vector3 pos, IPlayerInfo playerSender)
	{
		if (IsAIGame)
		{
			ProcessNukeStrike(countryID, pos, playerSender.disease);
		}
		else if (network.IsServer)
		{
			netView.RPC(NetworkChannel.Game, "RPCCreateNukeStrike", RPCTarget.All, true, countryID, pos, playerSender);
		}
		else
		{
			netView.RPC(NetworkChannel.Game, "CreateNukeStrike", RPCTarget.Host, true, countryID, pos, playerSender);
		}
	}

	public override void ProcessNukeStrike(string countryID, Vector3 pos, Disease disease)
	{
		MPCountry mPCountry = (MPCountry)world.countries.Find((Country a) => a.id == countryID);
		mPCountry.NukeStrike(disease);
		CInterfaceManager.instance.GetCountryView(mPCountry.id).NukeStrikeEffect(pos, disease == myDisease);
		if (myDisease == disease)
		{
			CGameManager.AwardAchievement(EAchievement.A_MP_Nuclear_Warfare);
		}
		if (!base.IsReplayActive)
		{
			replayData.AddEvent(ReplayData.ReplayEventType.NUKE_STRIKE, world.DiseaseTurn, world.eventTurn, disease, mPCountry.id + ":" + pos.x + ":" + pos.y + ":" + pos.z);
		}
	}

	[RPC]
	public void RPCCreateNukeStrike(string countryID, Vector3 pos, IPlayerInfo playerSender)
	{
		if (playerSender != null && playerSender.disease != null)
		{
			ProcessNukeStrike(countryID, pos, playerSender.disease);
		}
	}

	public void CreateGem(GemAbility ability, Disease d, Country c, Vector3 pos)
	{
		if (network.IsServer)
		{
			if (d.evoPoints >= ability.cost)
			{
				MPWorld mPWorld = (MPWorld)world;
				d.SpendEvoPoints(ability.cost);
				mPWorld.CreateGemEffect(ability, d, c, pos);
				netView.RPC(NetworkChannel.Game, "RPCCreateGem", RPCTarget.Others, true, GetGemAbilityID(ability), c.id, pos, network.LocalPlayerInfo, world.DiseaseTurn, world.eventTurn);
			}
		}
		else
		{
			netView.RPC(NetworkChannel.Game, "RPCTryCreateGem", RPCTarget.Host, true, GetGemAbilityID(ability), c.id, pos, network.LocalPlayerInfo);
		}
	}

	public void MoveGem(GemEffect gem, Country to)
	{
		if (network.IsServer)
		{
			MPWorld mPWorld = (MPWorld)world;
			mPWorld.MoveGemEffect(gem, to);
			netView.RPC(NetworkChannel.Game, "RPCMoveGem", RPCTarget.Others, true, gem.id, to.id, world.DiseaseTurn, world.eventTurn);
		}
		else
		{
			netView.RPC(NetworkChannel.Game, "RPCTryMoveGem", RPCTarget.Host, true, gem.id, to.id);
		}
	}

	private void ConfirmDisconnect()
	{
		if (world.eventTurn > 0)
		{
			CGameManager.game = this;
			gameEndedIncomplete = true;
			if (World.instance.diseases[0].totalInfected > World.instance.diseases[1].totalInfected)
			{
				World.instance.winner = World.instance.diseases[0];
				World.instance.gameWon = true;
			}
			else if (World.instance.diseases[1].totalInfected > World.instance.diseases[0].totalInfected)
			{
				World.instance.winner = World.instance.diseases[1];
				World.instance.gameWon = true;
			}
			else
			{
				World.instance.winner = null;
				World.instance.gameWon = false;
			}
			CInterfaceManager.instance.EndGame(CGameManager.gameType, World.instance.winner == CGameManager.localPlayerInfo.disease, World.instance.winner, World.instance.gameEndResult, default(CUIManager.Unlock));
		}
		else
		{
			CGameManager.ClearGame();
			IGameScreen screen = CUIManager.instance.GetScreen("MainMenuScreen");
			screen.HideAllSubScreens();
			CUIManager.instance.ClearHistory();
			List<IGameSubScreen> list = new List<IGameSubScreen>();
			list.Add(screen.GetSubScreen("Main_Sub_Main"));
			CUIManager.instance.SaveBreadcrumb(screen, list);
			list.Clear();
			screen.HideSubScreen("Start");
			list.Add(screen.GetSubScreen("Main_Sub_Multi"));
			CUIManager.instance.SetActiveScreen(screen, 0f, 0f, list);
			list[0].SetActive(b: true);
		}
		isInDisconnectResponse = false;
		isInDesyncResponse = false;
		isGameOutOfSync = false;
	}

	private void CheckNetSpeed()
	{
		int num = 0;
		int num2 = 0;
		foreach (IPlayerInfo playerInfo in network.PlayerInfos)
		{
			if (playerInfo == network.LocalPlayerInfo)
			{
				num = playerInfo.gameSpeed;
			}
			else
			{
				num2 = playerInfo.gameSpeed;
			}
		}
		int num3 = base.actualSpeed;
		if (num == 0 && num2 == 0)
		{
			base.actualSpeed = 0;
		}
		else if ((num > 0 || num2 > 0) && resumeSpeedCountdownTick >= 0 && num3 == 0)
		{
			base.actualSpeed = 0;
			resumeSpeedCountdownTick = -5;
			lastTimerResumeMark = Time.time;
			CGameManager.GameSpeedChanged(resumeSpeedCountdownTick, hasChanged: false);
			return;
		}
		CGameManager.GameSpeedChanged(base.actualSpeed, base.actualSpeed != num3, num, num2);
	}

	private bool CanPickCountry(string countryID)
	{
		return !dissalowedCountries.Contains(countryID);
	}

	private void RegisterInterest(string countryID, IPlayerInfo playerInfo)
	{
		currentCountryPick[playerInfo] = countryID;
	}

	private void UnregisterInterest(IPlayerInfo playerInfo)
	{
		currentCountryPick.Remove(playerInfo);
	}

	private bool HasRegisteredInterest(IPlayerInfo playerInfo)
	{
		if (currentCountryPick.ContainsKey(playerInfo))
		{
			return !string.IsNullOrEmpty(currentCountryPick[playerInfo]);
		}
		return false;
	}

	private void CheckNexusPickRules(IPlayerInfo playerInfo)
	{
		UnityEngine.Debug.Log("MultiplayerGame.CheckNexusPickRules[] - playerInfo:" + ((playerInfo == null) ? "NULL" : playerInfo.name) + ", currentCountryPick.Count:" + currentCountryPick.Count + ", mpParams.numberOfPlayers:" + gameParameters.numberOfPlayers + " PRACTICE: " + IsAIGame);
		if (IsAIGame)
		{
			if (currentCountryPick.Count <= 0)
			{
				return;
			}
			string text = currentCountryPick[playerInfo];
			if (text == "notRandom")
			{
				currentCountryPick.Clear();
				return;
			}
			List<Country> list = new List<Country>();
			Country country = null;
			for (int i = 0; i < world.countries.Count; i++)
			{
				Country country2 = world.countries[i];
				if (country2.id == currentCountryPick[playerInfo])
				{
					country = country2;
				}
				else
				{
					list.Add(country2);
				}
			}
			if (text == "random")
			{
				country = list[UnityEngine.Random.Range(0, list.Count)];
				list.Remove(country);
			}
			world.SetNexus(myDisease, country);
			world.SetNexus(theirDisease, list[UnityEngine.Random.Range(0, list.Count)]);
			StartGame();
		}
		else if (currentCountryPick.Count == ((!IsAIGame) ? gameParameters.numberOfPlayers : network.NumberOfConnectedPlayers))
		{
			bool flag = false;
			if (isFirstRound)
			{
				bool flag2 = true;
				isFirstRound = false;
				foreach (string value in currentCountryPick.Values)
				{
					if (value != "random")
					{
						flag2 = false;
					}
				}
				if (!flag2)
				{
					currentCountryPick.Clear();
					netView.RPC(NetworkChannel.Game, "RPCResetPickTimer", RPCTarget.All);
					return;
				}
				List<string> list2 = new List<string>();
				foreach (Country country3 in world.countries)
				{
					string id = country3.id;
					list2.Add(id);
				}
				foreach (IPlayerInfo playerInfo2 in network.PlayerInfos)
				{
					string text2 = list2[UnityEngine.Random.Range(0, list2.Count)];
					currentCountryPick[playerInfo2] = text2;
					list2.Remove(text2);
				}
			}
			else
			{
				List<string> list3 = new List<string>();
				bool flag3 = false;
				string param = string.Empty;
				foreach (string value2 in currentCountryPick.Values)
				{
					if (list3.Contains(value2))
					{
						param = value2;
						flag3 = true;
						break;
					}
					if (value2 != "random")
					{
						list3.Add(value2);
					}
					else
					{
						flag = true;
					}
				}
				if (flag3)
				{
					nexusPickAttempts++;
					if (network.IsServer)
					{
						UnityEngine.Debug.Log("Log duplicate");
						Analytics.Event("MP Duplicate Country Pick", param);
					}
					if (!isRepickingAllowed)
					{
						foreach (string value3 in currentCountryPick.Values)
						{
							if (!dissalowedCountries.Contains(value3))
							{
								dissalowedCountries.Add(value3);
							}
						}
					}
					currentCountryPick.Clear();
					if (nexusPickAttempts < 5)
					{
						netView.RPC(NetworkChannel.Game, "RPCDisplayNetworkPopup", RPCTarget.All, 1);
						netView.RPC(NetworkChannel.Game, "RPCResetPickTimer", RPCTarget.All);
						return;
					}
					List<string> list4 = new List<string>();
					foreach (Country country4 in world.countries)
					{
						string id2 = country4.id;
						if (isRandomingBannedCountriesAllowed || !dissalowedCountries.Contains(id2))
						{
							list4.Add(id2);
						}
					}
					foreach (IPlayerInfo playerInfo3 in network.PlayerInfos)
					{
						string text3 = list4[UnityEngine.Random.Range(0, list4.Count)];
						currentCountryPick[playerInfo3] = text3;
						list4.Remove(text3);
					}
					netView.RPC(NetworkChannel.Game, "RPCDisplayNetworkPopup", RPCTarget.All, 3);
					forcedRandomPick = true;
				}
			}
			List<string> list5 = null;
			if (flag)
			{
				list5 = new List<string>();
				foreach (Country country5 in world.countries)
				{
					string id3 = country5.id;
					if (!dissalowedCountries.Contains(id3))
					{
						list5.Add(id3);
					}
				}
				foreach (string value4 in currentCountryPick.Values)
				{
					list5.Remove(value4);
				}
				foreach (IPlayerInfo playerInfo4 in network.PlayerInfos)
				{
					if (currentCountryPick[playerInfo4] == "random")
					{
						string text4 = list5[UnityEngine.Random.Range(0, list5.Count)];
						currentCountryPick[playerInfo4] = text4;
						list5.Remove(text4);
					}
				}
			}
			foreach (IPlayerInfo playerInfo5 in network.PlayerInfos)
			{
				if (network.LocalPlayerInfo == playerInfo5)
				{
					base.ChooseCountry(currentCountryPick[playerInfo5]);
					string text5 = currentCountryPick[playerInfo5];
					netView.RPC(NetworkChannel.Game, "RPCSetCountry", RPCTarget.Others, network.LocalPlayerInfo, text5);
				}
				else
				{
					RPCChooseCountry(playerInfo5, currentCountryPick[playerInfo5]);
				}
			}
			if (world.nexusCountries.Count >= CNetworkManager.network.NumberOfConnectedPlayers)
			{
				StartGame();
			}
		}
		else if (!(currentCountryPick[playerInfo] == "notRandom") && !(currentCountryPick[playerInfo] == "random"))
		{
			if (playerInfo == network.LocalPlayerInfo)
			{
				DisplayNetworkPopup(MultiplayerMessage.WaitingForPick);
				return;
			}
			netView.RPC(NetworkChannel.Game, "RPCDisplayNetworkPopup", playerInfo, 0);
		}
	}

	public void DisplayNetworkPopup(MultiplayerMessage messageCode)
	{
		string text = CLocalisationManager.GetText("MP_Country_Selection_Title");
		string empty = string.Empty;
		switch (messageCode)
		{
		case MultiplayerMessage.WaitingForPick:
		{
			IPlayerInfo playerInfo = null;
			foreach (IPlayerInfo playerInfo2 in CNetworkManager.network.PlayerInfos)
			{
				if (playerInfo2 != CNetworkManager.network.LocalPlayerInfo)
				{
					playerInfo = playerInfo2;
				}
			}
			empty = ((!WantRandomGame) ? ((playerInfo == null) ? CLocalisationManager.GetText("MP_Auto_Selection_Warning") : CLocalisationManager.GetText("MP_Auto_Selection_Timer")) : CLocalisationManager.GetText("MP_Country_Selection_Force_Random"));
			break;
		}
		case MultiplayerMessage.PickedDuplicates:
			havePlayersSelectedSameCountry = true;
			empty = CLocalisationManager.GetText("MP_Country_Selection_Text_Same_Picked");
			break;
		case MultiplayerMessage.PickedBanned:
			empty = CLocalisationManager.GetText("MP_Country_Selection_Text_Banned");
			break;
		case MultiplayerMessage.RandomPicks:
			empty = CLocalisationManager.GetText("MP_Country_Selection_Text_Same_To_Random");
			break;
		case MultiplayerMessage.AlreadyPicked:
			empty = CLocalisationManager.GetText("MP_Country_Selection_Text_Already_Picked");
			break;
		default:
			empty = text;
			break;
		}
		CCountrySelect.instance.SetMPMessage(empty);
	}

	public void DisplayTimerMessage(bool me)
	{
		if (WantRandomGame)
		{
			CCountrySelect.instance.SetMPMessage(CLocalisationManager.GetText("MP_Country_Selection_Force_Random"));
		}
		else if (me)
		{
			CCountrySelect.instance.SetMPMessage(CLocalisationManager.GetText("MP_Auto_Selection_Warning"));
		}
		else
		{
			CCountrySelect.instance.SetMPMessage(CLocalisationManager.GetText("MP_Auto_Selection_Timer"));
		}
	}

	public string GetGemAbilityID(GemAbility gem)
	{
		foreach (KeyValuePair<string, GemAbility> gemAbility in gemAbilities)
		{
			if (gemAbility.Value.name == gem.name)
			{
				return gemAbility.Key;
			}
		}
		return null;
	}

	private void CalculateScore()
	{
		MPDisease mPDisease = world.diseases[0] as MPDisease;
		MPDisease mPDisease2 = world.diseases[1] as MPDisease;
		mPDisease.currentScore = 0;
		mPDisease2.currentScore = 0;
		if (mPDisease.totalInfected == 0L && mPDisease2.totalInfected == 0L)
		{
			world.gameEndResult = EndGameResult.Infected;
			world.winner = null;
			world.gameWon = false;
			world.gameEnded = true;
		}
		else if (mPDisease2.totalInfected == 0L)
		{
			world.gameEndResult = ((!(mPDisease2.cureCompletePercent >= 1f)) ? EndGameResult.Dead : EndGameResult.Cured);
			world.winner = mPDisease;
			world.gameWon = true;
			world.gameEnded = true;
		}
		else if (mPDisease.totalInfected == 0L)
		{
			world.gameEndResult = ((!(mPDisease.cureCompletePercent >= 1f)) ? EndGameResult.Dead : EndGameResult.Cured);
			world.winner = mPDisease2;
			world.gameWon = true;
			world.gameEnded = true;
		}
	}

	public void SendEvoPoints(MPDisease disease, int currentPoints, int points, bool isGain)
	{
		if (!base.IsReplayActive)
		{
			if (!IsAIGame && network.IsServer)
			{
				netView.RPC(NetworkChannel.Game, "RPCApplyBonusEvoPoints", RPCTarget.Others, disease.id, currentPoints, points, isGain);
			}
			replayData.AddEvent(ReplayData.ReplayEventType.EVO_POINTS, world.DiseaseTurn, world.eventTurn, disease, points);
			if (isGain)
			{
				replayData.AddEvent(ReplayData.ReplayEventType.DNA_POINTS_GAINED, world.DiseaseTurn, world.eventTurn, disease, points);
			}
		}
	}

	[RPC]
	private void RPCCreateGameSession()
	{
		CreateGame();
		networkView.RPC(NetworkChannel.Game, "RPCCreateGameSessionFinalised", RPCTarget.Host);
		FinaliseGameSession();
	}

	[RPC]
	private void RPCCreateGameSessionReady()
	{
		isClientGameSessionReady = true;
		CheckCreateGameSession();
	}

	[RPC]
	private void RPCCreateGameSessionFinalised()
	{
		FinaliseGameSession();
	}

	[RPC]
	public void RPCChooseDisease(string diseaseName, string diseaseType, IPlayerInfo playerInfo, int cheatFlags)
	{
		if (playerInfo != null && playerInfo.disease == null)
		{
			Disease.EDiseaseType diseaseType2 = (Disease.EDiseaseType)(int)Enum.Parse(typeof(Disease.EDiseaseType), diseaseType);
			AddDisease(diseaseName, diseaseType2, playerInfo, cheatFlags);
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCChooseDisease");
		}
	}

	[RPC]
	public void RPCChooseGenes(string[] geneIDs, IPlayerInfo playerInfo)
	{
		geneStore.Add(playerInfo, geneIDs);
	}

	[RPC]
	public void RPCSetGenes(string[] geneIDs, IPlayerInfo playerInfo)
	{
		UnityEngine.Debug.Log(string.Concat("RPCSetGenes[", network.IsServer, "] - playerInfo:", playerInfo, (playerInfo == null) ? string.Empty : playerInfo.name));
		if (playerInfo != null && playerInfo.disease != null)
		{
			Gene[] array = null;
			string text = string.Empty;
			if (geneIDs != null)
			{
				array = new Gene[geneIDs.Length];
				for (int i = 0; i < geneIDs.Length; i++)
				{
					string id = geneIDs[i];
					Gene gene = (array[i] = availableGenes.Find((Gene g) => g.id == id));
					string text2 = text;
					text = string.Concat(text2, geneIDs[i], "(", gene, "),");
				}
			}
			UnityEngine.Debug.Log("-*-*-* SET GENES FOR " + playerInfo.name + " - " + ((array != null) ? array.Length : 0) + " = " + text);
			playerInfo.disease.ApplyGenes(array);
		}
		else
		{
			UnityEngine.Debug.Log("RPCSetGenes[" + network.IsServer + "] Could not execute RPCSetGenes [" + ((playerInfo == null) ? "false" : "true") + "][" + ((playerInfo == null || playerInfo.disease == null) ? "false" : "true") + "]");
		}
	}

	[RPC]
	public void RPCAddDisease(string diseaseName, string diseaseType, IPlayerInfo playerInfo, int cheatFlags)
	{
		UnityEngine.Debug.Log(string.Concat("RPCAddDisease[", network.IsServer, "] - playerInfo:", playerInfo, (playerInfo == null) ? string.Empty : playerInfo.name, ", diseaseType:", diseaseType));
		if (playerInfo != null)
		{
			Disease disease = base.AddDisease(diseaseName, (Disease.EDiseaseType)(int)Enum.Parse(typeof(Disease.EDiseaseType), diseaseType), playerInfo, cheatFlags);
			disease.showExtraPopups = false;
			if (playerInfo == CGameManager.localPlayerInfo)
			{
				CUIManager.instance.SetActiveScreen("StartCountryScreen", 0f, 0f);
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCAddDisease");
		}
	}

	[RPC]
	public void RPCSetCountry(IPlayerInfo playerInfo, string countryID)
	{
		replayData.AddEvent(ReplayData.ReplayEventType.LOG_MESSAGE, world.DiseaseTurn, world.eventTurn, playerInfo.disease, string.Concat("RPCSetCountry[", network.IsServer, "] - playerInfo:", playerInfo, (playerInfo == null) ? string.Empty : playerInfo.name));
		if (playerInfo != null)
		{
			Country forCountry = world.countries.Find((Country a) => a.id == countryID);
			world.SetNexus(playerInfo.disease, forCountry);
		}
	}

	[RPC]
	public void RPCChooseCountry(IPlayerInfo playerInfo, string countryID)
	{
		if (playerInfo != null)
		{
			if (playerInfo.disease == null)
			{
				UnityEngine.Debug.LogError("Tried to choose a disease nexus for " + playerInfo.name + " but no disease for that player");
			}
			else if (playerInfo.disease.nexus == null)
			{
				Country country = world.countries.Find((Country a) => a.id == countryID);
				if (country != null)
				{
					if (!world.nexusCountries.Contains(country))
					{
						world.SetNexus(playerInfo.disease, country);
						netView.RPC(NetworkChannel.Game, "RPCSetCountry", RPCTarget.Others, playerInfo, countryID);
					}
					else
					{
						UnityEngine.Debug.LogError("Remote Player tried to choose '" + countryID + "' but already set to a nexus.");
					}
				}
				else
				{
					UnityEngine.Debug.LogError("Remote Player tried to choose '" + countryID + "' but no country found.");
				}
			}
			else
			{
				UnityEngine.Debug.Log("already chosen nexus: " + playerInfo.disease.nexus.name);
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCChooseCountry");
		}
	}

	[RPC]
	public void RPCRegisterCountryInterest(IPlayerInfo playerInfo, string countryID)
	{
		UnityEngine.Debug.Log(string.Concat("RPCRegisterCountryInterest[", network.IsServer, "] - playerInfo:", playerInfo, (playerInfo == null) ? string.Empty : playerInfo.name));
		if (playerInfo != null)
		{
			if (playerInfo.disease == null)
			{
				UnityEngine.Debug.LogError("Tried to choose a disease nexus for " + playerInfo.name + " but no disease for that player");
			}
			else if (!HasRegisteredInterest(playerInfo))
			{
				if (CanPickCountry(countryID))
				{
					if (!isFirstRound)
					{
						netView.RPC(NetworkChannel.Game, "RPCStartNexusTimer", RPCTarget.All);
					}
					RegisterInterest(countryID, playerInfo);
					CheckNexusPickRules(playerInfo);
				}
				else
				{
					netView.RPC(NetworkChannel.Game, "RPCDisplayNetworkPopup", playerInfo, 2);
					UnityEngine.Debug.LogError("Remote Player tried to choose '" + countryID + "' but its banned.");
				}
			}
			else
			{
				netView.RPC(NetworkChannel.Game, "RPCDisplayNetworkPopup", playerInfo, 4);
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCChooseCountry");
		}
	}

	[RPC]
	public void RPCStartGame(int seed, int bonusIconCounter, int vehicleCounter)
	{
		UnityEngine.Debug.Log("RPCStartGame[" + network.IsServer + "]");
		BonusIcon.ResetCounter(bonusIconCounter);
		Vehicle.ResetCounter(vehicleCounter);
		PostDiseaseSelectionLoad();
		DoStartGame(seed);
		if (!base.IsReplayActive)
		{
			Analytics.Event("MP CLIENT Disease Type", CGameManager.localPlayerInfo.disease.diseaseType.ToString());
			Analytics.Event("MP CLIENT Game Difficulty", CGameManager.localPlayerInfo.disease.difficulty.ToString());
			if (base.CurrentLoadedScenario != null)
			{
				Analytics.Event("MP CLIENT Scenario", base.CurrentLoadedScenario.scenarioInformation.id);
			}
		}
	}

	[RPC]
	public void RPCEventUpdate(int seed, int turn, int gameTurn)
	{
		if (world == null)
		{
			UnityEngine.Debug.LogError("/EVENT/ RPC Event Update but world is null");
			return;
		}
		if (gameTurn != world.DiseaseTurn)
		{
			UnityEngine.Debug.LogError("/EVENT/ Event Phase out of turn: disease turn: [" + world.DiseaseTurn + "] expected: [" + gameTurn + "]");
		}
		if (turn != world.eventTurn + 1)
		{
			UnityEngine.Debug.LogError("/EVENT/ Event Phase out of turn: last turn: [" + world.eventTurn + "] this turn: [" + turn + "]");
		}
		replayData.EventTurn(seed);
		world.eventTurn = turn - 1;
		base.TriggerEventUpdate(seed);
	}

	[RPC]
	public void RPCGameUpdate(int seed, int turn, string desyncHash)
	{
		if (isGameOutOfSync)
		{
			return;
		}
		if (world == null)
		{
			UnityEngine.Debug.LogError("/UPDATE/ RPC Game Update but world is null");
			return;
		}
		if (turn != world.DiseaseTurn + 1)
		{
			UnityEngine.Debug.LogError("/UPDATE/ Game Phase out of turn: last turn: " + world.DiseaseTurn + " this turn: " + turn);
		}
		replayData.GameTurn(seed);
		world.DiseaseTurn = turn - 1;
		TriggerGameUpdate(seed);
		string text = string.Empty;
		for (int i = 0; i < world.diseases.Count; i++)
		{
			text = text + "|" + world.diseases[i].totalControlledInfected;
			text = text + "|" + world.diseases[i].evoPoints;
			text = text + "|" + world.diseases[i].infectedPointsPot;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		if (!BitConverter.IsLittleEndian)
		{
			Array.Reverse(bytes);
		}
		string text2 = DataPacket.GenerateHash(bytes, HashingAlgorithm.RIPEMD160).Substring(0, 4);
		if (text2 != desyncHash)
		{
			isGameOutOfSync = true;
			netView.RPC(NetworkChannel.Game, "RPCRequestDesyncInfo", RPCTarget.Host, true);
			UnityEngine.Debug.LogError("/SYNC/ [" + world.DiseaseTurn + "]/[" + world.eventTurn + "] - OUT OF SYNC - details should follow");
		}
	}

	[RPC]
	public void RPCRequestDesyncInfo()
	{
		isGameOutOfSync = true;
		long[] array = new long[world.diseases.Count];
		int[] array2 = new int[world.diseases.Count];
		int[] array3 = new int[world.diseases.Count];
		float[] array4 = new float[world.diseases.Count];
		float[] array5 = new float[world.diseases.Count];
		int[] array6 = new int[world.diseases.Count];
		for (int i = 0; i < world.diseases.Count; i++)
		{
			array[i] = world.diseases[i].totalControlledInfected;
			array2[i] = world.diseases[i].evoPoints;
			array3[i] = world.diseases[i].evoBoost;
			array4[i] = world.diseases[i].infectedPointsPot;
			array5[i] = world.diseases[i].cureCompletePercent;
			array6[i] = world.diseases[i].dnaPointsGained;
		}
		netView.RPC(NetworkChannel.Game, "RPCReceiveDesyncInfo", RPCTarget.Others, true, array, array2, array3, array4, array5, array6);
	}

	[RPC]
	public void RPCReceiveDesyncInfo(long[] infected, int[] evoPoints, int[] evoBoost, float[] infectedPointsPot, float[] cureCompletePercent, int[] dnaPointsGained)
	{
		for (int i = 0; i < world.diseases.Count; i++)
		{
			if (world.diseases[i].totalControlledInfected != infected[i])
			{
				UnityEngine.Debug.LogError("/SYNC/ [" + world.DiseaseTurn + "]/[" + world.eventTurn + "] - OUT OF SYNC, INFECTED: [" + i + "/" + world.diseases[i].diseaseName + "] INFECTED: [" + world.diseases[i].totalControlledInfected + "] VS [" + infected[i] + "]");
			}
			if (world.diseases[i].evoPoints != evoPoints[i])
			{
				UnityEngine.Debug.LogError("/SYNC/ [" + world.DiseaseTurn + "]/[" + world.eventTurn + "] - OUT OF SYNC, EVO POINTS: [" + i + "/" + world.diseases[i].diseaseName + "] POINTS: [" + world.diseases[i].evoPoints + "] VS [" + evoPoints[i] + "]");
			}
			if (world.diseases[i].evoBoost != evoBoost[i])
			{
				UnityEngine.Debug.LogError("/SYNC/ [" + world.DiseaseTurn + "]/[" + world.eventTurn + "] - OUT OF SYNC, EVO BOOST: [" + i + "/" + world.diseases[i].diseaseName + "] BOOST: [" + world.diseases[i].evoBoost + "] VS [" + evoBoost[i] + "]");
			}
			if (world.diseases[i].infectedPointsPot != infectedPointsPot[i])
			{
				UnityEngine.Debug.LogError("/SYNC/ [" + world.DiseaseTurn + "]/[" + world.eventTurn + "] - OUT OF SYNC, INFECTED POP POT: [" + i + "/" + world.diseases[i].diseaseName + "] POT: [" + world.diseases[i].infectedPointsPot + "] VS [" + infectedPointsPot[i] + "]");
			}
			if (world.diseases[i].cureCompletePercent != cureCompletePercent[i])
			{
				UnityEngine.Debug.LogError("/SYNC/ [" + world.DiseaseTurn + "]/[" + world.eventTurn + "] - OUT OF SYNC, CURE COMPLETE PERC: [" + i + "/" + world.diseases[i].diseaseName + "] PERCENTAGE: [" + world.diseases[i].cureCompletePercent + "] VS [" + cureCompletePercent[i] + "]");
			}
			if (world.diseases[i].dnaPointsGained != dnaPointsGained[i])
			{
				UnityEngine.Debug.LogError("/SYNC/ [" + world.DiseaseTurn + "]/[" + world.eventTurn + "] - OUT OF SYNC, DNA POINTS GAINED: [" + i + "/" + world.diseases[i].diseaseName + "] POINTS GAINED: [" + world.diseases[i].dnaPointsGained + "] VS [" + dnaPointsGained[i] + "]");
			}
		}
	}

	[RPC]
	public void RPCEndGame()
	{
		EndGame(EndGameReason.COMPLETE);
	}

	[RPC]
	public void RPCDroneSetSpawnPosition(int vehicleID, Vector3 position)
	{
		Vehicle vehicle = vehicles.Find((Vehicle a) => a.id == vehicleID);
		if (vehicle == null || vehicle.type != Vehicle.EVehicleType.Drone)
		{
			UnityEngine.Debug.LogError("Drone spawn position set, but no drone found for id: " + vehicleID + " v: " + vehicle);
		}
		else
		{
			vehicle.currentPosition = position;
			vehicle.sourcePosition = position;
		}
	}

	[RPC]
	public void RPCVehicleArrived(int id)
	{
		Vehicle vehicle = vehicles.Find((Vehicle a) => a.id == id);
		if (vehicle == null)
		{
			return;
		}
		if (vehicle.type == Vehicle.EVehicleType.Drone)
		{
			UnityEngine.Debug.LogError("DRONES NOT CONFIGURED TO WORK ON MULTIPLAYER");
		}
		if (vehicle.infectedTotal > 0)
		{
			string empty = string.Empty;
			empty = vehicle.infectedTotal + " total ";
			if (vehicle.infected != null)
			{
				for (int i = 0; i < vehicle.infected.Length; i++)
				{
					string text = empty;
					empty = text + world.GetDisease(i).name + "=" + vehicle.infected[i] + " ";
				}
			}
		}
		world.VehicleArrived(vehicle);
		vehicles.Remove(vehicle);
		if (vehicle.infected == null)
		{
			return;
		}
		for (int j = 0; j < vehicle.infected.Length; j++)
		{
			if (vehicle.infected[j] > 0)
			{
				DiseaseTrailParticles.instance.SetDiseaseTransferRoute(j, vehicle.source, vehicle.destination, vehicle.type);
			}
		}
	}

	[RPC]
	public void RPCBonusTryClick(int id, IPlayerInfo playerInfo)
	{
		if (playerInfo != null)
		{
			BonusIcon bonusIcon = bonusIcons.Find((BonusIcon a) => a.id == id);
			if (bonusIcon != null && world.ClickBonusIcon(bonusIcon, playerInfo.disease))
			{
				if (bonusIcon.type != BonusIcon.EBonusIconType.NUKE)
				{
					bonusIcons.Remove(bonusIcon);
				}
				CInterfaceManager.instance.ForceClickBonus(bonusIcon, playerInfo.disease);
				replayData.AddEvent(ReplayData.ReplayEventType.BONUS_ICON_PRESSED, world.DiseaseTurn, world.eventTurn, playerInfo.disease, bonusIcon.id);
				netView.RPC(NetworkChannel.Game, "RPCBonusClicked", RPCTarget.Others, bonusIcon.id, playerInfo);
			}
			else
			{
				UnityEngine.Debug.Log("CANNOT CLICK BONUS: " + id + " ICON: " + bonusIcon);
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCBonusTryClick");
		}
	}

	[RPC]
	public void RPCBonusClicked(int bonusIconID, IPlayerInfo playerInfo)
	{
		if (playerInfo != null)
		{
			UnityEngine.Debug.Log("RPC BONUS CLICK: " + bonusIconID + " player: " + playerInfo.name);
			BonusIcon bonusIcon = bonusIcons.Find((BonusIcon a) => a.id == bonusIconID);
			if (bonusIcon != null)
			{
				if (bonusIcon.type != BonusIcon.EBonusIconType.NUKE)
				{
					bonusIcons.Remove(bonusIcon);
				}
				CInterfaceManager.instance.ForceClickBonus(bonusIcon, playerInfo.disease);
				if (!world.ClickBonusIcon(bonusIcon, playerInfo.disease))
				{
					UnityEngine.Debug.LogError("Somehow RPCBonusClicked called for an invalid click: " + bonusIcon);
				}
				else
				{
					replayData.AddEvent(ReplayData.ReplayEventType.BONUS_ICON_PRESSED, world.DiseaseTurn, world.eventTurn, playerInfo.disease, bonusIcon.id);
				}
			}
			else
			{
				UnityEngine.Debug.LogError("Somehow RPCBonusClicked[" + playerInfo.name + "] called for a nonexistant bonus: " + bonusIconID);
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCBonusClicked");
		}
	}

	[RPC]
	public void RPCStartBonusHidden(int bonusIconID)
	{
		BonusIcon bonusIcon = bonusIcons.Find((BonusIcon a) => a.id == bonusIconID);
		if (bonusIcon != null)
		{
			base.StartHideBonusIcon(bonusIcon);
		}
		else
		{
			UnityEngine.Debug.Log("Tried to hide nonexistant bonus: " + bonusIconID);
		}
	}

	[RPC]
	public void RPCBonusHidden(int bonusIconID)
	{
		BonusIcon bonusIcon = bonusIcons.Find((BonusIcon a) => a.id == bonusIconID);
		if (bonusIcon != null)
		{
			base.HideBonusIcon(bonusIcon);
			UnityEngine.Debug.LogWarning(world.DiseaseTurn + "/" + world.eventTurn + " hide bonus: " + bonusIconID);
			CInterfaceManager.instance.HideBonus(bonusIcon);
		}
		else
		{
			UnityEngine.Debug.Log("Tried to hide nonexistant bonus: " + bonusIconID);
		}
	}

	[RPC]
	public void RPCTryDeEvolveTech(string technologyID, IPlayerInfo playerInfo)
	{
		if (playerInfo != null)
		{
			Technology technology = playerInfo.disease.GetTechnology(technologyID);
			if (technology != null && playerInfo.disease.CanDeEvolve(technology) && playerInfo.disease.GetDeEvolveCost(technology) <= playerInfo.disease.evoPoints)
			{
				playerInfo.disease.DeEvolveTech(technology);
				UnityEngine.Debug.Log(playerInfo.name + " de-evolved " + technologyID);
				CInterfaceManager.instance.UpdateInterface();
				replayData.AddEvent(ReplayData.ReplayEventType.TECH_DEEVOLVED, world.DiseaseTurn, world.eventTurn, playerInfo.disease, technology.id);
				netView.RPC(NetworkChannel.Game, "RPCDeEvolveTech", RPCTarget.Others, true, technology.id, playerInfo);
			}
			else
			{
				UnityEngine.Debug.LogError("Client tried to de-evolve " + base.name + " but " + ((technology != null) ? "Cannot de-evolve" : "Null tech"));
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCTryDeEvolveTech");
		}
	}

	[RPC]
	public void RPCDeEvolveTech(string technologyID, IPlayerInfo playerInfo)
	{
		if (playerInfo != null)
		{
			if (playerInfo.disease == network.LocalPlayerInfo.disease)
			{
				if (!requestedDeEvolutions.ContainsKey(technologyID))
				{
					UnityEngine.Debug.LogError("Received de-evolution RPC for '" + technologyID + "' on our own disease - which we did not request - DESYNC");
					isGameOutOfSync = true;
					netView.RPC(NetworkChannel.Game, "RPCRequestDesyncInfo", RPCTarget.Host, true);
					UnityEngine.Debug.LogError("/SYNC/ [" + world.DiseaseTurn + "]/[" + world.eventTurn + "] - OUT OF SYNC - details should follow");
					return;
				}
				requestedDeEvolutions.Remove(technologyID);
			}
			Technology technology = playerInfo.disease.GetTechnology(technologyID);
			if (technology != null)
			{
				UnityEngine.Debug.Log(playerInfo.name + " de-evolved " + technologyID);
				playerInfo.disease.DeEvolveTech(technology);
				replayData.AddEvent(ReplayData.ReplayEventType.TECH_DEEVOLVED, world.DiseaseTurn, world.eventTurn, playerInfo.disease, technology.id);
				CInterfaceManager.instance.UpdateInterface();
				if (playerInfo == CGameManager.localPlayerInfo)
				{
					CDiseaseScreen cDiseaseScreen = CUIManager.instance.GetCurrentScreen() as CDiseaseScreen;
					if (cDiseaseScreen != null)
					{
						cDiseaseScreen.EndEvolve(technology);
					}
				}
			}
			else
			{
				UnityEngine.Debug.LogError("error de-evolving " + base.name + " tech not found");
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCDeEvolveTech");
		}
	}

	[RPC]
	public void RPCTryEvolveTech(string technologyID, IPlayerInfo playerInfo)
	{
		if (playerInfo != null)
		{
			Technology technology = playerInfo.disease.GetTechnology(technologyID);
			if (technology != null && playerInfo.disease.CanEvolve(technology) && !playerInfo.disease.techEvolved.Contains(technologyID) && playerInfo.disease.GetEvolveCost(technology) <= playerInfo.disease.evoPoints)
			{
				playerInfo.disease.EvolveTech(technology, free: false);
				UnityEngine.Debug.Log(playerInfo.name + " evolved " + technologyID);
				CInterfaceManager.instance.UpdateInterface();
				UnityEngine.Debug.Log("_______[2]RECORD TECH_EVOLVED - player.disease:" + playerInfo.disease.name + " evolved:" + technology.id);
				replayData.AddEvent(ReplayData.ReplayEventType.TECH_EVOLVED, world.DiseaseTurn, world.eventTurn, playerInfo.disease, technology.id);
				if (!IsAIGame)
				{
					netView.RPC(NetworkChannel.Game, "RPCEvolveTech", RPCTarget.Others, true, technology.id, playerInfo, World.instance.DiseaseTurn, World.instance.eventTurn);
				}
			}
			else
			{
				UnityEngine.Debug.LogError("Client tried to evolve " + technologyID + " but " + ((technology != null) ? ("Cannot evolve Cost:[" + playerInfo.disease.GetEvolveCost(technology) + "] Has:[" + playerInfo.disease.evoPoints + "]") : "Null tech"));
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCTryEvolveTech");
		}
	}

	[RPC]
	public void RPCEvolveTech(string technologyID, IPlayerInfo playerInfo, int diseaseTurn, int eventTurn)
	{
		if (playerInfo != null)
		{
			if (playerInfo.disease == network.LocalPlayerInfo.disease)
			{
				if (!requestedEvolutions.ContainsKey(technologyID))
				{
					UnityEngine.Debug.LogError("Received de-evolution RPC for '" + technologyID + "' on our own disease - which we did not request - DESYNC");
					isGameOutOfSync = true;
					netView.RPC(NetworkChannel.Game, "RPCRequestDesyncInfo", RPCTarget.Host, true);
					UnityEngine.Debug.LogError("/SYNC/ [" + world.DiseaseTurn + "]/[" + world.eventTurn + "] - OUT OF SYNC - details should follow");
					return;
				}
				requestedEvolutions.Remove(technologyID);
			}
			if (world.DiseaseTurn != diseaseTurn || world.eventTurn != eventTurn)
			{
				UnityEngine.Debug.LogError(playerInfo.name + " evolved tech '" + technologyID + "turn mismatch: " + diseaseTurn + "/" + eventTurn + " on host, " + world.DiseaseTurn + "/" + world.eventTurn + " on client");
			}
			Technology technology = playerInfo.disease.GetTechnology(technologyID);
			if (technology != null)
			{
				playerInfo.disease.EvolveTech(technology, free: false);
				UnityEngine.Debug.Log(playerInfo.name + " evolved " + technologyID + world.DiseaseTurn + "/" + world.eventTurn);
				UnityEngine.Debug.Log("_______[3]RECORD TECH_EVOLVED - player.disease:" + playerInfo.disease.name + " evolved:" + technology.id);
				replayData.AddEvent(ReplayData.ReplayEventType.TECH_EVOLVED, world.DiseaseTurn, world.eventTurn, playerInfo.disease, technology.id);
				CInterfaceManager.instance.UpdateInterface();
				if (playerInfo == CGameManager.localPlayerInfo)
				{
					CDiseaseScreen cDiseaseScreen = CUIManager.instance.GetCurrentScreen() as CDiseaseScreen;
					if (cDiseaseScreen != null)
					{
						cDiseaseScreen.EndEvolve(technology);
					}
				}
			}
			else
			{
				UnityEngine.Debug.LogError("error de-evolving " + base.name + " tech not found");
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCEvolveTech");
		}
	}

	[RPC]
	public void RPCTryCreateGem(string gemType, string countryID, Vector3 pos, IPlayerInfo playerInfo)
	{
		if (playerInfo != null)
		{
			GemAbility gemAbility = gemAbilities[gemType];
			Country country = world.countries.Find((Country a) => a.id == countryID);
			Disease disease = playerInfo.disease;
			if (gemAbility != null && country != null && disease != null && disease.evoPoints >= gemAbility.cost)
			{
				disease.SpendEvoPoints(gemAbility.cost);
				MPWorld mPWorld = (MPWorld)world;
				mPWorld.CreateGemEffect(gemAbility, disease, country, pos);
				UnityEngine.Debug.Log(playerInfo.name + " created gem " + gemType + " : " + world.DiseaseTurn + "/" + world.eventTurn);
				CInterfaceManager.instance.UpdateInterface();
				netView.RPC(NetworkChannel.Game, "RPCCreateGem", RPCTarget.Others, gemType, country.id, pos, playerInfo, World.instance.DiseaseTurn, World.instance.eventTurn);
			}
			else
			{
				UnityEngine.Debug.LogError("Client tried to create gem " + gemType + " but Null gem type");
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCTryCreateGem");
		}
	}

	[RPC]
	public void RPCCreateGem(string gemType, string countryID, Vector3 pos, IPlayerInfo playerInfo, int diseaseTurn, int eventTurn)
	{
		if (playerInfo != null)
		{
			if (world.DiseaseTurn != diseaseTurn || world.eventTurn != eventTurn)
			{
				UnityEngine.Debug.LogError(playerInfo.name + " create gem '" + gemType + "turn mismatch: " + diseaseTurn + "/" + eventTurn + " on host, " + world.DiseaseTurn + "/" + world.eventTurn + " on client");
			}
			GemAbility gemAbility = gemAbilities[gemType];
			Country country = world.countries.Find((Country a) => a.id == countryID);
			Disease disease = playerInfo.disease;
			if (gemAbility != null && country != null && disease != null && disease.evoPoints >= gemAbility.cost)
			{
				disease.SpendEvoPoints(gemAbility.cost);
				MPWorld mPWorld = (MPWorld)world;
				mPWorld.CreateGemEffect(gemAbility, disease, country, pos);
				UnityEngine.Debug.Log(playerInfo.name + " created gem " + gemType + " : " + world.DiseaseTurn + "/" + world.eventTurn);
				CInterfaceManager.instance.UpdateInterface();
			}
			else
			{
				UnityEngine.Debug.LogError("error creating gem " + gemType + " gem not found");
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCCreateGem");
		}
	}

	[RPC]
	public void RPCTryMoveGem(int gemID, string countryID)
	{
		MPWorld mPWorld = (MPWorld)world;
		GemEffect gemEffect = mPWorld.activeGems.Find((GemEffect g) => g.id == gemID);
		Country country = world.countries.Find((Country a) => a.id == countryID);
		if (gemEffect != null && country != null)
		{
			mPWorld.MoveGemEffect(gemEffect, country);
			UnityEngine.Debug.Log("Move gem " + gemID + " : " + world.DiseaseTurn + "/" + world.eventTurn);
			CInterfaceManager.instance.UpdateInterface();
			netView.RPC(NetworkChannel.Game, "RPCMoveGem", RPCTarget.Others, gemID, countryID, World.instance.DiseaseTurn, World.instance.eventTurn);
		}
		else
		{
			UnityEngine.Debug.LogError("Client tried to move gem " + gemID + " but could not find gem/country");
		}
	}

	[RPC]
	public void RPCMoveGem(int gemID, string countryID, int diseaseTurn, int eventTurn)
	{
		if (world.DiseaseTurn != diseaseTurn || world.eventTurn != eventTurn)
		{
			UnityEngine.Debug.LogError("Move gem '" + gemID + " turn mismatch: " + diseaseTurn + "/" + eventTurn + " on host, " + world.DiseaseTurn + "/" + world.eventTurn + " on client");
		}
		MPWorld mPWorld = (MPWorld)world;
		GemEffect gemEffect = mPWorld.activeGems.Find((GemEffect g) => g.id == gemID);
		Country country = world.countries.Find((Country a) => a.id == countryID);
		if (gemEffect != null && country != null)
		{
			mPWorld.MoveGemEffect(gemEffect, country);
			UnityEngine.Debug.Log("Move gem " + gemID + " : " + world.DiseaseTurn + "/" + world.eventTurn);
			CInterfaceManager.instance.UpdateInterface();
		}
		else
		{
			UnityEngine.Debug.LogError("error moving gem " + gemID + " gem not found");
		}
	}

	[RPC]
	public void RPCTryCreateUnscheduledFlight(string sourceID, string destinationID, Vector3 sourcePosition, Vector3 endPosition, IPlayerInfo playerInfo)
	{
		if (playerInfo != null)
		{
			Country country = world.countries.Find((Country a) => a.id == sourceID);
			Country country2 = world.countries.Find((Country a) => a.id == destinationID);
			Disease disease = playerInfo.disease;
			int num = ProcessUnscheduledFlight(disease, country, country2, sourcePosition, endPosition);
			if (num > 0)
			{
				netView.RPC(NetworkChannel.Game, "RPCCreateUnscheduledFlight", RPCTarget.Others, true, country.id, country2.id, sourcePosition, endPosition, num, playerInfo, world.DiseaseTurn, world.eventTurn);
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCTryCreateUnscheduledFlight");
		}
	}

	[RPC]
	public void RPCCreateUnscheduledFlight(string sourceID, string destinationID, Vector3 sourcePosition, Vector3 endPosition, int infected, IPlayerInfo playerInfo, int diseaseTurn, int eventTurn)
	{
		if (playerInfo != null)
		{
			if (world.DiseaseTurn != diseaseTurn || world.eventTurn != eventTurn)
			{
				UnityEngine.Debug.LogError(playerInfo.name + " create unscheduled flight - turn mismatch: " + diseaseTurn + "/" + eventTurn + " on host, " + world.DiseaseTurn + "/" + world.eventTurn + " on client");
			}
			Country fromCountry = world.countries.Find((Country a) => a.id == sourceID);
			Country toCountry = world.countries.Find((Country a) => a.id == destinationID);
			Disease disease = playerInfo.disease;
			ProcessUnscheduledFlight(disease, fromCountry, toCountry, sourcePosition, endPosition, infected);
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCCreateUnscheduledFlight");
		}
	}

	[RPC]
	public void RPCTryCreateNukeLaunch(string sourceID, string destinationID, Vector3 sourcePosition, Vector3 endPosition, IPlayerInfo playerInfo)
	{
		if (playerInfo != null)
		{
			Country country = world.countries.Find((Country a) => a.id == sourceID);
			Country country2 = world.countries.Find((Country a) => a.id == destinationID);
			Disease disease = playerInfo.disease;
			ProcessNukeLaunch(disease, country, country2, sourcePosition, endPosition);
			netView.RPC(NetworkChannel.Game, "RPCCreateNukeLaunch", RPCTarget.Others, true, country.id, country2.id, sourcePosition, endPosition, playerInfo, world.DiseaseTurn, world.eventTurn);
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCTryCreateNukeLaunch");
		}
	}

	[RPC]
	public void RPCCreateNukeLaunch(string sourceID, string destinationID, Vector3 sourcePosition, Vector3 endPosition, IPlayerInfo playerInfo, int diseaseTurn, int eventTurn)
	{
		if (playerInfo != null)
		{
			if (world.DiseaseTurn != diseaseTurn || world.eventTurn != eventTurn)
			{
				UnityEngine.Debug.LogError(playerInfo.name + " create nuke launch - turn mismatch: " + diseaseTurn + "/" + eventTurn + " on host, " + world.DiseaseTurn + "/" + world.eventTurn + " on client");
			}
			Country fromCountry = world.countries.Find((Country a) => a.id == sourceID);
			Country toCountry = world.countries.Find((Country a) => a.id == destinationID);
			Disease disease = playerInfo.disease;
			ProcessNukeLaunch(disease, fromCountry, toCountry, sourcePosition, endPosition);
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCCreateNukeLaunch");
		}
	}

	[RPC]
	private void RPCSetSpeed(int gameSpeed, IPlayerInfo playerInfo)
	{
		if (playerInfo != null)
		{
			playerInfo.gameSpeed = gameSpeed;
			CheckNetSpeed();
		}
		else
		{
			UnityEngine.Debug.LogError("Could not execute RPCSetSpeed");
		}
	}

	[RPC]
	private void RPCDisplayNetworkPopup(int messageCode)
	{
		DisplayNetworkPopup((MultiplayerMessage)messageCode);
		if (!CNetworkManager.network.IsServer && messageCode == 1)
		{
			currentCountryPick.Clear();
		}
		if (!CNetworkManager.network.IsServer && messageCode == 2)
		{
			UnregisterInterest(network.LocalPlayerInfo);
		}
		if (!CNetworkManager.network.IsServer && messageCode == 3)
		{
			forcedRandomPick = true;
		}
	}

	[RPC]
	private void RPCResetPickTimer()
	{
		nexusPickTimer = 60f;
		isFirstRound = (requestedRandom = false);
	}

	[RPC]
	private void RPCStartNexusTimer()
	{
		DisplayTimerMessage(!HasRegisteredInterest(CNetworkManager.network.LocalPlayerInfo));
		hasTimerStarted = true;
	}

	[RPC]
	private void RPCApplyBonusEvoPoints(int disease, int currentPoints, int bonusEvoPoints, bool isGain)
	{
		Disease disease2 = world.diseases.Find((Disease a) => a.id == disease);
		if (disease2.evoPoints != currentPoints)
		{
			UnityEngine.Debug.LogError("/SYNC/ [" + world.DiseaseTurn + "]/[" + world.eventTurn + "] EvoPoints mismatch. Have [" + disease2.evoPoints + "] and expected [" + currentPoints + "]");
		}
		disease2.evoPoints += bonusEvoPoints;
		replayData.AddEvent(ReplayData.ReplayEventType.EVO_POINTS, world.DiseaseTurn, world.eventTurn, disease2, bonusEvoPoints);
		if (isGain)
		{
			disease2.dnaPointsGained += bonusEvoPoints;
			replayData.AddEvent(ReplayData.ReplayEventType.DNA_POINTS_GAINED, world.DiseaseTurn, world.eventTurn, disease2, bonusEvoPoints);
		}
	}

	[RPC]
	private void RPCToggleReady(bool val, string diseaseName, int diseaseType, string[] geneIDs)
	{
		UnityEngine.Debug.Log("MultiplayerGame.RPCToggleReady");
		MultiplayerLobbyScreen multiplayerLobbyScreen = UnityEngine.Object.FindObjectOfType<MultiplayerLobbyScreen>();
		multiplayerLobbyScreen.HandleOtherToggleReady(val, diseaseName, diseaseType, geneIDs);
	}

	private IEnumerator SendAnalytics()
	{
		while (true)
		{
			if (!base.IsReplayActive && !IsAIGame)
			{
				NdemicAnalytics.PostEvent(NdemicAnalytics.EventTypePost.SendPing, -1, -1, -1, string.Empty);
			}
			yield return new WaitForSeconds(10f);
		}
	}

	[RPC]
	private void RPCReceiveChat(IPlayerInfo player, string message)
	{
		AddChatMessage(player, message);
	}

	public override void SendChat(string message)
	{
		netView.RPC(NetworkChannel.Game, "RPCReceiveChat", RPCTarget.Others, true, myPlayer, message);
	}

	private IEnumerator SendPing()
	{
		while (true)
		{
			currentPing = DateTime.Now;
			netView.RPC(NetworkChannel.Game, "RPCRequestPing", RPCTarget.Others, true);
			yield return new WaitForSeconds(5f);
		}
	}

	[RPC]
	private void RPCRequestPing()
	{
		netView.RPC(NetworkChannel.Game, "RPCReceiveHeartbeat", RPCTarget.Others, true);
	}

	[RPC]
	private void RPCReceiveHeartbeat()
	{
		if (currentPing == DateTime.MinValue)
		{
			currentPing = DateTime.Now;
			return;
		}
		lastPing = currentPing;
		currentPing = DateTime.Now;
		ping = (currentPing - lastPing).TotalMilliseconds;
		weightedPing += ping;
		pingSamples++;
		if (pingSamples >= 1)
		{
			averagePing = weightedPing / 1.0 / 2.0;
			weightedPing = 0.0;
			pingSamples = 0;
		}
	}

	public void ForceDraw()
	{
	}

	[RPC]
	private void RPCForceDraw()
	{
	}

	[RPC]
	private void RPCTryForceDraw()
	{
	}
}
