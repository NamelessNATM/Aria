// Extracted from Monolith
	public class GameHistory
	{
		public Dictionary<int, List<GameStats>> GameStats { get; private set; }

		public List<NewsItem> NewsStories { get; private set; }

		public GameHistory()
		{
			GameStats = new Dictionary<int, List<GameStats>>();
			NewsStories = new List<NewsItem>();
		}

		public void Clear()
		{
			GameStats.Clear();
			NewsStories.Clear();
		}
	}

	internal World world;

	protected Scenario currentLoadedScenario;

	protected Dictionary<EAbilityType, ActiveAbility> abilities;

	protected GameSetupParameters setupParameters;

	protected List<Gene> availableGenes = new List<Gene>();

	protected GameHistory gameHistory;

	protected GameState gameState;

	protected EndGameReason endGameReason;

	protected ReplayData replayData;

	protected List<EndTurnData> endTurnDatas = new List<EndTurnData>();

	protected int _actualSpeed = 1;

	protected int wantedSpeed = 1;

	protected float secondsPerTurn = 1f;

	protected float secondsPerEvent = 0.7f;

	protected TaskHandler taskHandler;

	protected List<Vehicle> vehicles = new List<Vehicle>();

	protected List<BonusIcon> bonusIcons = new List<BonusIcon>();

	protected Disease.ECheatType[] cheatsUsed;

	protected int replayTurnCounter;

	protected float timeGameSessionStarted;

	protected bool isGameSessionInterrupted;

	protected float timer;

	protected float eventTimer;

	internal DiseaseColourSet[] diseaseColourSets;

	internal DiseaseColourSet[] zombieDiseaseColourSets;

	internal DiseaseColourSet[] neuraxDiseaseColourSets;

	internal DiseaseColourSet[] simianDiseaseColourSets;

	internal DiseaseColourSet[] vampireDiseaseColourSets;

	internal int initialGameSeed;

	internal int firstTurnSinceLoad;

	public Action<ChatEntry> onChatAdded;

	public List<ChatEntry> chatHistory = new List<ChatEntry>();

	private bool hasNotifiedOpponentLeft;

	protected int currentThreshold;

	protected List<float> threshold = new List<float> { 0.01f, 0.2f, 0.4f, 0.6f, 0.8f, 0.85f, 0.9f, 0.95f, 1f };

	protected GameParameters gameParameters;

	protected int previousRecordedGameTime;

	protected ulong lastTotalDead;

	protected ulong lastSum;

	protected int actualSpeed
	{
		get
		{
			return _actualSpeed;
		}
		set
		{
			if (value > 3 && !IsReplayActive)
			{
				EndGame(EndGameReason.DESYNC);
			}
			else
			{
				_actualSpeed = value;
			}
		}
	}

	public bool isChatMuted { get; private set; }

	public World WorldInstance => world;

	public List<Vehicle> ActiveVehicles => vehicles;

	public uint Difficulty { get; set; }

	public List<Gene> AvailableGenes => availableGenes;

	public virtual int NumberOfPlayers => 1;

	public bool IsReplayActive { get; set; }

	public Dictionary<EAbilityType, ActiveAbility> Abilities => abilities;

	public Scenario CurrentLoadedScenario
	{
		get
		{
			return currentLoadedScenario;
		}
		set
		{
			currentLoadedScenario = value;
		}
	}

	public GameSetupParameters SetupParameters => setupParameters;

	public bool IsPaused => actualSpeed == 0;

	public GameState CurrentGameState => gameState;

	public int WantedSpeed => wantedSpeed;

	public int ActualSpeed => actualSpeed;

	public float DeltaGameTime => Time.deltaTime * (float)actualSpeed;

	public bool HasReplayData => replayData != null && replayData.hasData;

	public ReplayData ReplayData => replayData;

	public virtual INetworkView networkView => null;

	public event Action OnWorldUpdate = delegate
	{
	};

	public static GameType ParseGameType(string str)
	{
		GameType[] array = (GameType[])Enum.GetValues(typeof(GameType));
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].ToString().ToUpperInvariant() == str.ToUpperInvariant())
			{
				return array[i];
			}
		}
		UnityEngine.Debug.LogWarning("Unable to parse game type '" + str + "' as IGame.GameType");
		return GameType.Invalid;
	}

	public abstract ISaves.SaveMetaData SaveGame(int slotID);

	public abstract void EndGame(EndGameReason reason);

	public abstract void UpdateAchievements();

	public abstract void SetSpeed(int speed);

	private IEnumerator FinishedInitializing()
	{
		yield return new WaitForEndOfFrame();
		CGameManager.canPlaySFX = true;
	}

	public virtual void Initialise()
	{
		StartCoroutine(FinishedInitializing());
		setupParameters = new GameSetupParameters();
		int num2 = (wantedSpeed = (actualSpeed = 1));
		gameHistory = new GameHistory();
		taskHandler = TaskHandler.Instance;
		IsReplayActive = false;
		timer = 0f;
		eventTimer = 0f;
		replayData = new ReplayData();
	}

	public virtual void RecoverGameState(string fromState, string replayState)
	{
		if (!string.IsNullOrEmpty(fromState))
		{
			LoadGameState(fromState, replayState);
			CGameManager.localPlayerInfo.disease = world.diseases[0];
		}
	}

	public virtual void LoadGameState(string withState, string replayState)
	{
		replayData = new ReplayData();
		gameHistory = new GameHistory();
		endTurnDatas.Clear();
		List<Vehicle> list = new List<Vehicle>();
		previousRecordedGameTime = 0;
		if (!string.IsNullOrEmpty(replayState))
		{
			GameSerializer.UnserializeReplay(replayData, replayState);
			GameSerializer.LoadGame(withState, world, null, gameHistory, availableGenes, ref list, out previousRecordedGameTime, out initialGameSeed);
		}
		else
		{
			GameSerializer.LoadGame(withState, world, replayData, gameHistory, availableGenes, ref list, out previousRecordedGameTime, out initialGameSeed);
		}
		firstTurnSinceLoad = world.DiseaseTurn;
		for (int i = 0; i < replayData.diseases.Count; i++)
		{
			replayData.diseases[i].shuffleMap = world.diseases[i].shuffleMap;
			replayData.diseases[i].shuffleStartMap = world.diseases[i].shuffleStartMap;
		}
		foreach (Disease disease in world.diseases)
		{
			string diseaseFile = DataImporter.GetDiseaseFile(disease.diseaseType);
			if (CurrentLoadedScenario == null)
			{
				CGameManager.ImportDiseaseTech(disease, CGameManager.LoadGameText("Disease/" + diseaseFile), loading: true, null);
			}
			else
			{
				disease.victoryTechId = CurrentLoadedScenario.scenarioInformation.scenGameWinTech;
				if (disease.victoryTechId == "0")
				{
					disease.victoryTechId = null;
				}
				if (disease.victoryTechId != null)
				{
					disease.endMessageImage = CurrentLoadedScenario.scenarioInformation.scenEndMessageImage;
					ParameterisedString endMessageText = new ParameterisedString(CurrentLoadedScenario.scenarioInformation.scenEndMessageText, "disease.name");
					ParameterisedString endMessageTitle = new ParameterisedString(CurrentLoadedScenario.scenarioInformation.scenEndMessageTitle, "disease.name");
					disease.endMessageText = endMessageText;
					disease.endMessageTitle = endMessageTitle;
				}
				UnityEngine.Debug.Log("Load Game: " + disease.victoryTechId);
				bool flag = !CurrentLoadedScenario.isOfficial;
				UnityEngine.Debug.Log("CUSTOM :" + flag);
				if (CurrentLoadedScenario.FileExists((!flag) ? diseaseFile : "disease"))
				{
					UnityEngine.Debug.Log("Scenario has file for: " + ((!flag) ? diseaseFile : "disease"));
					CGameManager.ImportDiseaseTech(disease, CurrentLoadedScenario.ReadText((!flag) ? diseaseFile : "disease"), loading: true, CurrentLoadedScenario);
				}
				else if (!string.IsNullOrEmpty(CurrentLoadedScenario.diseaseData))
				{
					CGameManager.ImportDiseaseTech(disease, CurrentLoadedScenario.diseaseData, loading: true, CurrentLoadedScenario);
				}
				else
				{
					UnityEngine.Debug.Log("Scenario missing file for: " + ((!flag) ? diseaseFile : "disease"));
					CGameManager.ImportDiseaseTech(disease, CGameManager.LoadGameText("Disease/" + diseaseFile), loading: true, CurrentLoadedScenario);
				}
			}
			if (disease.HasCheat(Disease.ECheatType.SHUFFLE))
			{
				DataImporter.ApplyShuffle(disease);
			}
		}
		UnityEngine.Debug.Log("LOADED VEHICLES: " + list.Count);
		if (list.Count > 0)
		{
			foreach (Vehicle item in list)
			{
				UnityEngine.Debug.Log(string.Concat("LOOADED: ", item.id, " type: ", item.type, " sub: ", item.subType));
				CInterfaceManager.instance.SpawnVehicle(item);
				vehicles.Add(item);
				if (item.type == Vehicle.EVehicleType.ZombieHorde)
				{
					world.TrackHorde(item);
				}
				if (item.type == Vehicle.EVehicleType.Drone)
				{
					item.currentCountry.GetLocalDisease(item.actingDisease).hasDrone = true;
				}
			}
		}
		PostDiseaseSelectionLoad();
	}

	public virtual string GetSerializedGameState()
	{
		int timeElapsed = Mathf.FloorToInt(Time.realtimeSinceStartup - timeGameSessionStarted);
		return GameSerializer.Save(this, world, gameHistory, timeElapsed, networking: false);
	}

	public virtual DiseaseColourSet GetColourSet(Disease disease)
	{
		if (disease.diseaseType == Disease.EDiseaseType.NECROA)
		{
			return zombieDiseaseColourSets[disease.id % zombieDiseaseColourSets.Length];
		}
		if (disease.diseaseType == Disease.EDiseaseType.NEURAX)
		{
			return neuraxDiseaseColourSets[disease.id % neuraxDiseaseColourSets.Length];
		}
		if (disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
		{
			return simianDiseaseColourSets[disease.id % simianDiseaseColourSets.Length];
		}
		if (disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
		{
			return vampireDiseaseColourSets[disease.id % vampireDiseaseColourSets.Length];
		}
		return diseaseColourSets[disease.id % diseaseColourSets.Length];
	}

	public virtual DiseaseColourSet GetColourSet(int diseaseID)
	{
		Disease disease = world.GetDisease(diseaseID);
		return GetColourSet(disease);
	}

	public virtual World CreateWorld()
	{
		return null;
	}

	public virtual void CreateGame(Scenario withScenario = null, Disease.EDiseaseType overrideDiseaseType = Disease.EDiseaseType.BACTERIA)
	{
		bonusIcons.Clear();
		vehicles.Clear();
		if (!IsReplayActive)
		{
			int num2 = (initialGameSeed = (UnityEngine.Random.seed = Mathf.FloorToInt(UnityEngine.Random.value * 2.1474836E+09f)));
		}
		else
		{
			UnityEngine.Random.seed = initialGameSeed;
		}
		switch (CGameManager.gameType)
		{
		case GameType.Tutorial:
			withScenario = null;
			setupParameters = new GameSetupParameters();
			setupParameters.defaultDiseaseType = overrideDiseaseType;
			setupParameters.lockDiseaseType = true;
			setupParameters.lockAllGenes = true;
			setupParameters.lockDifficulty = true;
			setupParameters.lockAllCheats = true;
			setupParameters.difficulty = "casual";
			break;
		case GameType.SpeedRun:
			withScenario = null;
			setupParameters.defaultDiseaseType = overrideDiseaseType;
			setupParameters.lockDiseaseType = true;
			setupParameters.lockDifficulty = true;
			setupParameters.lockAllCheats = false;
			setupParameters.difficulty = "normal";
			break;
		}
		CurrentLoadedScenario = withScenario;
		if (world != null)
		{
			world.Clear();
		}
		world = CreateWorld();
		world = World.Initialise(world, CurrentLoadedScenario, CGameManager.LoadGameText("World/countries"), CGameManager.LoadGameText("World/routes"), CGameManager.LoadGameText("World/countryorder"));
		setupParameters.startDate = DateTime.Now.Ticks;
		string text = null;
		if (withScenario != null)
		{
			ScenarioInformation scenarioInformation = withScenario.scenarioInformation;
			string scenPlagueType = scenarioInformation.scenPlagueType;
			if (!string.IsNullOrEmpty(scenPlagueType) && scenPlagueType != "0" && scenPlagueType != "!special")
			{
				string[] array = scenPlagueType.Split(',');
				for (int j = 0; j < array.Length; j++)
				{
					if (setupParameters.allowedDiseaseTypes == null)
					{
						setupParameters.allowedDiseaseTypes = new HashSet<Disease.EDiseaseType>();
					}
					setupParameters.allowedDiseaseTypes.Add(CGameManager.GetDiseaseType(array[j]));
				}
				setupParameters.lockDiseaseType = setupParameters.allowedDiseaseTypes != null && setupParameters.allowedDiseaseTypes.Count == 1;
				setupParameters.defaultDiseaseType = CGameManager.GetDiseaseType(array[0]);
			}
			if (scenPlagueType == "!special")
			{
				setupParameters.allowedDiseaseTypes = new HashSet<Disease.EDiseaseType>();
				setupParameters.allowedDiseaseTypes.Add(Disease.EDiseaseType.BACTERIA);
				setupParameters.allowedDiseaseTypes.Add(Disease.EDiseaseType.VIRUS);
				setupParameters.allowedDiseaseTypes.Add(Disease.EDiseaseType.FUNGUS);
				setupParameters.allowedDiseaseTypes.Add(Disease.EDiseaseType.PARASITE);
				setupParameters.allowedDiseaseTypes.Add(Disease.EDiseaseType.PRION);
				setupParameters.allowedDiseaseTypes.Add(Disease.EDiseaseType.NANO_VIRUS);
				setupParameters.allowedDiseaseTypes.Add(Disease.EDiseaseType.BIO_WEAPON);
			}
			string text2 = scenarioInformation.scenNexus;
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				if (text2.ToUpper() == "RANDOM")
				{
					text2 = world.countries[UnityEngine.Random.Range(0, world.countries.Count)].id;
				}
				setupParameters.startCountryID = text2;
				setupParameters.fixedStartCountry = true;
			}
			if (!string.IsNullOrEmpty(scenarioInformation.scenName) && scenarioInformation.scenName != "0")
			{
				setupParameters.defaultName = scenarioInformation.scenName;
			}
			if (!string.IsNullOrEmpty(scenarioInformation.scenDifficulty) && scenarioInformation.scenDifficulty != "0")
			{
				setupParameters.lockDifficulty = true;
				setupParameters.difficulty = scenarioInformation.scenDifficulty;
			}
			if (scenarioInformation.scenStartDate > 0)
			{
				setupParameters.startDate = new DateTime(scenarioInformation.scenStartDate).Ticks;
			}
			text = withScenario.aaData;
			setupParameters.lockAllGenes = scenarioInformation.scenGenes == "-1";
			setupParameters.lockAllCheats = scenarioInformation.scenCheats == "0";
		}
		if (setupParameters.lockDifficulty)
		{
			Difficulty = (uint)Mathf.Max(CGameManager.Difficulties.IndexOf(setupParameters.difficulty), 0);
		}
		world.isSpeedRun = CGameManager.gameType == GameType.SpeedRun;
		if (withScenario != null)
		{
			world.isScenario = true;
			world.scenarioEventRestriction = withScenario.scenarioInformation.scenEventRestriction;
			world.scenarioScoreMultiplier = withScenario.scenarioInformation.scenScoreMultiplier + 1f;
		}
		world.startDate = setupParameters.startDate;
		availableGenes = DataImporter.ImportGenes(CGameManager.LoadGameText("Genes/genes"));
		if (string.IsNullOrEmpty(text))
		{
			text = CGameManager.LoadGameText("Game/aa");
		}
		abilities = DataImporter.ImportAbilities(text, withScenario);
		if (!string.IsNullOrEmpty(CGameManager.dynamicNewsText))
		{
			world.LoadDynamicNews(CGameManager.dynamicNewsText);
		}
		string text3 = CGameManager.LoadGameText("World/borders");
		string[] array2 = text3.Split('\n');
		Country country = null;
		string[] array3 = array2;
		string line;
		for (int k = 0; k < array3.Length; k++)
		{
			line = array3[k];
			if (string.IsNullOrEmpty(line))
			{
				continue;
			}
			if (country == null || !line.StartsWith(country.name + ":"))
			{
				country = world.countries.Find((Country a) => a.id == line.Substring(0, line.IndexOf(':')));
			}
			Country country2 = world.countries.Find((Country a) => a.id == line.Substring(line.IndexOf(':') + 1));
			float distance = Vector3.Distance(CInterfaceManager.instance.GetCountryView(country.id).transform.position, CInterfaceManager.instance.GetCountryView(country2.id).transform.position);
			country.AddNeighbour(country2, distance);
			country2.AddNeighbour(country, distance);
		}
		for (int l = 0; l < world.countries.Count; l++)
		{
			country = world.countries[l];
			foreach (TravelRoute apeMigrationRoute in country.apeMigrationRoutes)
			{
				float num3 = 0f;
				Country country3 = apeMigrationRoute.source;
				if (apeMigrationRoute.source == country)
				{
					country3 = apeMigrationRoute.destination;
				}
				num3 = Vector3.Distance(CInterfaceManager.instance.GetCountryView(country.id).transform.position, CInterfaceManager.instance.GetCountryView(country3.id).transform.position);
				country.SetDistance(country3, num3);
			}
		}
		if (IsReplayActive)
		{
			world.startDate = replayData.startDate;
			Gene[] array4 = new Gene[replayData.genes.Length];
			int i;
			for (i = 0; i < replayData.genes.Length; i++)
			{
				array4[i] = availableGenes.Find((Gene a) => a.id == replayData.genes[i]);
			}
			for (int m = 0; m < replayData.diseases.Count; m++)
			{
				ReplayData.DiseaseParameters diseaseParameters = replayData.diseases[m];
				string diseaseFile = DataImporter.GetDiseaseFile(diseaseParameters.type);
				Disease disease;
				if (withScenario == null)
				{
					disease = CGameManager.ImportDisease(CGameManager.LoadGameText("Disease/" + diseaseFile), loading: false, withScenario);
				}
				else
				{
					disease = ((withScenario.isOfficial && withScenario.FileExists(diseaseFile)) ? CGameManager.ImportDisease(withScenario.ReadText(diseaseFile), loading: false, withScenario) : (string.IsNullOrEmpty(withScenario.diseaseData) ? CGameManager.ImportDisease(CGameManager.LoadGameText("Disease/" + diseaseFile), loading: false, withScenario) : CGameManager.ImportDisease(withScenario.diseaseData, loading: false, withScenario)));
					if (withScenario.isOfficial)
					{
						disease.scenario = withScenario.scenarioInformation.id;
					}
					else
					{
						disease.scenario = "custom";
					}
				}
				disease.SetCheatFlags(replayData.cheatFlags);
				disease.diseaseType = diseaseParameters.type;
				disease.name = diseaseParameters.name;
				disease.difficulty = diseaseParameters.difficulty;
				disease.isSpeedRun = CGameManager.gameType == GameType.SpeedRun;
				disease.showExtraPopups = replayData.showExtraPopups;
				world.AddDisease(disease);
				if (diseaseParameters.shuffleMap != null)
				{
					disease.shuffleMap = diseaseParameters.shuffleMap;
					disease.shuffleStartMap = diseaseParameters.shuffleStartMap;
					DataImporter.ApplyShuffle(disease);
				}
				Country country4 = world.GetCountry(diseaseParameters.nexus);
				world.SetNexus(disease, country4);
				if (diseaseParameters.initialSpawnPosition.magnitude > 0.001f)
				{
					country4.initialSpawnPosition = diseaseParameters.initialSpawnPosition;
				}
				else
				{
					country4.initialSpawnPosition = null;
				}
				if (CurrentLoadedScenario != null)
				{
					if (CurrentLoadedScenario.scenarioInformation.scenNexusPopInfected > 0)
					{
						disease.nexus.TransferPopulation(CurrentLoadedScenario.scenarioInformation.scenNexusPopInfected, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.INFECTED, 0.0);
					}
					if (CurrentLoadedScenario.scenarioInformation.scenNexusPopDead > 0)
					{
						disease.nexus.TransferPopulation(CurrentLoadedScenario.scenarioInformation.scenNexusPopDead, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.DEAD, 0.0);
					}
					if (disease.diseaseType == Disease.EDiseaseType.NECROA && CurrentLoadedScenario.scenarioInformation.scenNexusPopZombie > 0)
					{
						disease.nexus.TransferPopulation(CurrentLoadedScenario.scenarioInformation.scenNexusPopZombie, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.ZOMBIE, 0.0);
					}
				}
				disease.ApplyGenes(array4);
			}
		}
		else
		{
			gameState = GameState.Choosing;
			replayData = new ReplayData();
			replayData.startDate = world.startDate;
			replayData.showExtraPopups = COptionsManager.instance.mbExtraPopups;
		}
	}

	public virtual void ChooseGenes(Gene[] genes)
	{
		foreach (Disease disease in world.diseases)
		{
			disease.ApplyGenes(genes);
		}
		replayData.SetGenes(genes);
	}

	public virtual void ChooseCheats(Disease.ECheatType[] cheatTypes)
	{
		cheatsUsed = cheatTypes;
		int cheatFlags = Disease.GetCheatFlags(cheatTypes);
		replayData.SetCheatFlags(cheatFlags);
	}

	public virtual void ChooseDisease(string diseaseName, Disease.EDiseaseType diseaseType)
	{
		AddDisease(diseaseName, diseaseType, CGameManager.localPlayerInfo, Disease.GetCheatFlags(cheatsUsed));
	}

	public virtual Disease AddDisease(string diseaseName, Disease.EDiseaseType diseaseType, IPlayerInfo player, int cheatFlags)
	{
		if (gameState != GameState.Choosing && gameState != GameState.ChoosingCountry)
		{
			UnityEngine.Debug.LogError("NOT IN CHOOSING STATE WHEN ADDING DISEASE! in " + gameState);
		}
		bool flag = CurrentLoadedScenario != null && !CurrentLoadedScenario.isOfficial;
		string diseaseFile = DataImporter.GetDiseaseFile(diseaseType);
		Disease disease;
		if (CurrentLoadedScenario == null)
		{
			disease = CGameManager.ImportDisease(CGameManager.LoadGameText("Disease/" + diseaseFile), loading: false, CurrentLoadedScenario);
		}
		else
		{
			UnityEngine.Debug.Log(diseaseFile);
			if (!flag && CurrentLoadedScenario.FileExists(diseaseFile))
			{
				UnityEngine.Debug.Log("Scenario has file for " + diseaseFile);
				disease = CGameManager.ImportDisease(CurrentLoadedScenario.ReadText(diseaseFile), loading: false, CurrentLoadedScenario);
			}
			else if (!string.IsNullOrEmpty(CurrentLoadedScenario.diseaseData))
			{
				disease = CGameManager.ImportDisease(CurrentLoadedScenario.diseaseData, loading: false, CurrentLoadedScenario);
			}
			else
			{
				UnityEngine.Debug.Log("Scenario using defaults for " + diseaseFile);
				disease = CGameManager.ImportDisease(CGameManager.LoadGameText("Disease/" + diseaseFile), loading: false, CurrentLoadedScenario);
			}
			if (CurrentLoadedScenario.isOfficial)
			{
				disease.scenario = CurrentLoadedScenario.scenarioInformation.id;
			}
			else
			{
				disease.scenario = "custom";
			}
			disease.victoryTechId = CurrentLoadedScenario.scenarioInformation.scenGameWinTech;
			if (disease.victoryTechId == "0")
			{
				disease.victoryTechId = null;
			}
			if (disease.victoryTechId != null)
			{
				disease.endMessageImage = CurrentLoadedScenario.scenarioInformation.scenEndMessageImage;
				ParameterisedString endMessageText = new ParameterisedString(CurrentLoadedScenario.scenarioInformation.scenEndMessageText, "disease.name");
				ParameterisedString endMessageTitle = new ParameterisedString(CurrentLoadedScenario.scenarioInformation.scenEndMessageTitle, "disease.name");
				disease.endMessageText = endMessageText;
				disease.endMessageTitle = endMessageTitle;
			}
			UnityEngine.Debug.Log("VICTORY TECH IS: " + disease.victoryTechId);
		}
		disease.SetCheatFlags(cheatFlags);
		disease.diseaseType = diseaseType;
		disease.difficulty = (int)Difficulty;
		disease.name = diseaseName;
		disease.showExtraPopups = COptionsManager.instance.mbExtraPopups;
		world.AddDisease(disease);
		UnityEngine.Debug.Log(string.Concat("ADDING DISEASE[", disease.diseaseType, "]: ", disease, " FOR PLAYER: ", (player == null) ? "NULL-BOT" : player.name));
		if (player != null)
		{
			player.disease = disease;
		}
		CLocalisationManager.ClearCustomLocalisation();
		LoadScenarioStrings();
		if (player == CNetworkManager.network.LocalPlayerInfo)
		{
			gameState = GameState.ChoosingCountry;
		}
		return disease;
	}

	public virtual void LoadScenarioStrings()
	{
		if (CurrentLoadedScenario == null)
		{
			return;
		}
		UnityEngine.Debug.Log("Loading Scenario");
		if (CGameManager.gameType == GameType.Official)
		{
			CLocalisationManager.AddCustomLanguages(CurrentLoadedScenario.localisationText, "English");
			CLocalisationManager.SetCustomLanguage(CLocalisationManager.ActiveLanguage);
		}
		else
		{
			if (CGameManager.gameType != GameType.Custom)
			{
				return;
			}
			ScenarioInformation scenarioInformation = CurrentLoadedScenario.scenarioInformation;
			if (!string.IsNullOrEmpty(scenarioInformation.scenMainLanguage))
			{
				CLocalisationManager.AddCustomLanguages(CurrentLoadedScenario.localisationText, scenarioInformation.scenDefaultLanguage);
				CLocalisationManager.SetCustomLanguage(CLocalisationManager.ActiveLanguage);
				return;
			}
			if (scenarioInformation != null)
			{
				CLocalisationManager.AddCustomString(scenarioInformation.scenTitle, force: true);
				CLocalisationManager.AddCustomString(scenarioInformation.scenDescription, force: true);
				CLocalisationManager.AddCustomString(scenarioInformation.scenInitPopup1Title, force: true);
				CLocalisationManager.AddCustomString(scenarioInformation.scenInitPopup1Text, force: true);
				CLocalisationManager.AddCustomString(scenarioInformation.scenInitPopup2Title, force: true);
				CLocalisationManager.AddCustomString(scenarioInformation.scenInitPopup2Text, force: true);
				CLocalisationManager.AddCustomString(scenarioInformation.scenEndGameTagline, force: true);
				CLocalisationManager.AddCustomString(scenarioInformation.scenEndMessageText, force: true);
				CLocalisationManager.AddCustomString(scenarioInformation.scenEndMessageTitle, force: true);
				CLocalisationManager.AddCustomString(scenarioInformation.scenName, force: true);
			}
			if (!string.IsNullOrEmpty(CurrentLoadedScenario.diseaseData))
			{
				foreach (Technology technology in World.instance.GetDisease(0).technologies)
				{
					CLocalisationManager.AddCustomString(technology.name);
					CLocalisationManager.AddCustomString(technology.description);
				}
			}
			if (string.IsNullOrEmpty(CurrentLoadedScenario.countryData))
			{
				return;
			}
			foreach (Country country in world.countries)
			{
				CLocalisationManager.AddCustomString(country.name);
				CLocalisationManager.AddCustomString(country.countryDescription);
				CLocalisationManager.AddCustomString(country.countryDescriptionExtended);
			}
		}
	}

	public virtual void SetPlayerDisease(IPlayerInfo player, int diseaseID)
	{
		Disease disease = world.diseases.Find((Disease a) => a.id == diseaseID);
		if (disease != null)
		{
			player.disease = disease;
		}
	}

	public virtual void StartGame()
	{
		UnityEngine.Debug.Log(string.Concat("IGame.StartGame() - type:", CGameManager.gameType, ", IsReplayActive:", IsReplayActive));
		if (IsReplayActive)
		{
			PostDiseaseSelectionLoad();
			UnityEngine.Debug.Log($"INFO: Replaying {replayData.maxGameTurn} turns with seed {replayData.initialSeed}.");
			DoStartGame(replayData.initialSeed);
		}
		else
		{
			PostDiseaseSelectionLoad();
			DoStartGame(initialGameSeed);
		}
	}

	public virtual void CreateMPGameSession(string diseaseName, Disease.EDiseaseType diseaseType, Gene[] genes, int difficulty)
	{
		UnityEngine.Debug.LogError("Cannot create MP game session - not a multiplayer game: " + this);
	}

	public virtual bool ConnectGameSession()
	{
		UnityEngine.Debug.LogError("Cannot connect game session - not a multiplayer game: " + this);
		return false;
	}

	public virtual void ReplayGame()
	{
		if (replayData.hasData)
		{
			UnityEngine.Random.seed = replayData.initialSeed;
			IsReplayActive = true;
			CreateGame(CurrentLoadedScenario);
			timer = 0f;
			eventTimer = 0f;
			replayTurnCounter = 0;
			replayData.Rewind();
			SetSpeed(1);
			CGameManager.localPlayerInfo.disease = world.diseases[CGameManager.localPlayerInfo.disease.id];
			CInterfaceManager.instance.Cleanup();
			CInterfaceManager.instance.InitialiseCountryViews();
			StartGame();
		}
	}

	public virtual void PostDiseaseSelectionLoad()
	{
		bool allowAchievements = CurrentLoadedScenario == null || CurrentLoadedScenario.isOfficial;
		if (CurrentLoadedScenario != null && !string.IsNullOrEmpty(CurrentLoadedScenario.eventData))
		{
			world.LoadEvents(CurrentLoadedScenario.eventData, GameEvent.EEventDiseaseType.CUSTOM, allowAchievements);
			foreach (GameEvent @event in world.eventManager.events)
			{
				EventOutcome[] eventOutcomes = @event.eventOutcomes;
				foreach (EventOutcome eventOutcome in eventOutcomes)
				{
					if (eventOutcome.popupTitle != null)
					{
						AddToLocalisationStrings(eventOutcome.popupTitle.text);
					}
					if (eventOutcome.popupMessage != null)
					{
						AddToLocalisationStrings(eventOutcome.popupMessage.text);
					}
					if (eventOutcome.newsMessages != null)
					{
						for (int j = 0; j < eventOutcome.newsMessages.Count; j++)
						{
							AddToLocalisationStrings(eventOutcome.newsMessages[j].text);
						}
					}
				}
			}
			string text = CurrentLoadedScenario.scenarioInformation.scenDefaultEvents;
			if (text.Length > 1 && text[text.Length - 1] != ',')
			{
				text += ",";
			}
			text += "essential_text,essential_no_text";
			UnityEngine.Debug.Log(text);
			Disease.EDiseaseType diseaseType = world.diseases[0].diseaseType;
			world.LoadEvents(CGameManager.GetDiseaseEventData(diseaseType), CGameManager.GetDiseaseEventType(diseaseType), allowAchievements, text);
		}
		else
		{
			for (int k = 0; k < world.diseases.Count; k++)
			{
				UnityEngine.Debug.Log("DIS[" + world.diseases[k].name + "] ---totalInf:" + world.diseases[k].totalInfected);
				Disease.EDiseaseType diseaseType2 = world.diseases[k].diseaseType;
				if (CurrentLoadedScenario == null || string.IsNullOrEmpty(CurrentLoadedScenario.eventData))
				{
					world.LoadEvents(CGameManager.GetDiseaseEventData(diseaseType2), CGameManager.GetDiseaseEventType(diseaseType2), allowAchievements);
				}
			}
		}
		if (CurrentLoadedScenario != null)
		{
			for (int l = 0; l < world.diseases.Count; l++)
			{
				Disease.EDiseaseType diseaseType3 = world.diseases[l].diseaseType;
				string actionData = CurrentLoadedScenario.GetActionData(diseaseType3);
				if (string.IsNullOrEmpty(actionData))
				{
					actionData = GovernmentAction.GetData(diseaseType3);
					world.LoadGovernmentActions(actionData, GovernmentAction.GetType(diseaseType3));
					foreach (GovernmentAction action in World.instance.governmentActionManager.actions)
					{
						AddToLocalisationStrings(action.actionName);
						AddToLocalisationStrings(action.newsContent);
					}
				}
				else
				{
					world.LoadGovernmentActions(actionData, GovernmentAction.GetType(diseaseType3));
				}
			}
		}
		else
		{
			for (int m = 0; m < world.diseases.Count; m++)
			{
				Disease.EDiseaseType diseaseType4 = world.diseases[m].diseaseType;
				world.LoadGovernmentActions(GovernmentAction.GetData(diseaseType4), GovernmentAction.GetType(diseaseType4));
			}
		}
	}

	private void AddToLocalisationStrings(string localisableString)
	{
		if (!string.IsNullOrEmpty(localisableString))
		{
			CLocalisationManager.AddCustomString(localisableString, force: true);
		}
	}

	public virtual void ResumeGame()
	{
		isGameSessionInterrupted = true;
		actualSpeed = (wantedSpeed = 1);
		gameState = GameState.InProgress;
		timeGameSessionStarted = Time.realtimeSinceStartup - (float)previousRecordedGameTime;
		CInterfaceManager.instance.Initialise();
		CInterfaceManager.instance.InitialiseCountryViews();
		CInterfaceManager.instance.SetupGameHUD();
		CHUDScreen.instance.AddArchiveNews(gameHistory.NewsStories);
		foreach (Country nexusCountry in world.nexusCountries)
		{
			CountryView countryView = CInterfaceManager.instance.GetCountryView(nexusCountry.id);
			InfectionParticleSystem infectionSystem = countryView.GetInfectionSystem();
			LocalDisease localDisease = nexusCountry.diseaseNexus.GetLocalDisease(nexusCountry);
			infectionSystem.UpdateSystem(localDisease, 20);
		}
		DiseaseTrailParticles.instance.UpdateVisibility();
	}

	public virtual bool ChooseCountry(string countryID, bool isTimeout = false)
	{
		Disease disease = CGameManager.localPlayerInfo.disease;
		if (disease.nexus == null)
		{
			Country country = world.countries.Find((Country a) => a.id == countryID);
			if (country != null && !world.nexusCountries.Contains(country))
			{
				world.SetNexus(disease, country);
				if (CurrentLoadedScenario != null)
				{
					if (CurrentLoadedScenario.scenarioInformation.scenNexusPopInfected > 0)
					{
						disease.nexus.TransferPopulation(CurrentLoadedScenario.scenarioInformation.scenNexusPopInfected, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.INFECTED, 0.0);
					}
					if (CurrentLoadedScenario.scenarioInformation.scenNexusPopDead > 0)
					{
						disease.nexus.TransferPopulation(CurrentLoadedScenario.scenarioInformation.scenNexusPopDead, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.DEAD, 0.0);
					}
					if (disease.diseaseType == Disease.EDiseaseType.NECROA && CurrentLoadedScenario.scenarioInformation.scenNexusPopZombie > 0)
					{
						disease.nexus.TransferPopulation(CurrentLoadedScenario.scenarioInformation.scenNexusPopZombie, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.ZOMBIE, 0.0);
					}
				}
				if (disease.HasCheat(Disease.ECheatType.DOUBLE_STRAIN) && disease.secondNexus == null)
				{
					return false;
				}
				return true;
			}
			UnityEngine.Debug.Log("Failed to choose: " + countryID + " " + ((country == null) ? "Country not found" : "Already chosen"));
		}
		else if (disease.HasCheat(Disease.ECheatType.DOUBLE_STRAIN) && disease.secondNexus == null)
		{
			Country country2 = world.countries.Find((Country a) => a.id == countryID);
			if (country2 != null && !world.nexusCountries.Contains(country2))
			{
				world.SetSecondNexus(disease, country2);
				if (CurrentLoadedScenario != null)
				{
					if (CurrentLoadedScenario.scenarioInformation.scenNexusPopInfected > 0)
					{
						disease.secondNexus.TransferPopulation(CurrentLoadedScenario.scenarioInformation.scenNexusPopInfected, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.INFECTED, 0.0);
					}
					if (CurrentLoadedScenario.scenarioInformation.scenNexusPopDead > 0)
					{
						disease.secondNexus.TransferPopulation(CurrentLoadedScenario.scenarioInformation.scenNexusPopDead, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.DEAD, 0.0);
					}
					if (disease.diseaseType == Disease.EDiseaseType.NECROA && CurrentLoadedScenario.scenarioInformation.scenNexusPopZombie > 0)
					{
						disease.secondNexus.TransferPopulation(CurrentLoadedScenario.scenarioInformation.scenNexusPopZombie, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.ZOMBIE, 0.0);
					}
				}
				return true;
			}
		}
		return false;
	}

	public virtual void DoStartGame(int randomSeed)
	{
		isGameSessionInterrupted = false;
		timeGameSessionStarted = Time.realtimeSinceStartup;
		if (!IsReplayActive)
		{
			endTurnDatas.Clear();
			replayData.initialSeed = randomSeed;
			replayData.initialBonusIcon = BonusIcon.GetCounter();
		}
		actualSpeed = (wantedSpeed = 1);
		UnityEngine.Random.seed = randomSeed;
		eventTimer = (timer = 0f);
		world.StartSimulation();
		gameState = GameState.InProgress;
		if (!IsReplayActive)
		{
			for (int i = 0; i < world.diseases.Count; i++)
			{
				replayData.AddDisease(world.diseases[i]);
			}
		}
		else
		{
			BonusIcon.ResetCounter(replayData.initialBonusIcon);
			Vehicle.ResetCounter();
			Vampire.ResetCounter();
		}
		CInterfaceManager.instance.SetupGameHUD(IsReplayActive);
		DiseaseTrailParticles.instance.UpdateVisibility();
	}

	public virtual void UpdateExtraPopups(bool IsEnabled)
	{
		if (world == null || IsReplayActive)
		{
			return;
		}
		foreach (Disease disease in world.diseases)
		{
			disease.showExtraPopups = IsEnabled;
		}
		ReplayData.ReplayEventType type = ((!IsEnabled) ? ReplayData.ReplayEventType.EXTRA_POPUPS_DISABLED : ReplayData.ReplayEventType.EXTRA_POPUPS_ENABLED);
		replayData.AddEvent(type, world.DiseaseTurn, world.eventTurn, null, null);
	}

	public virtual bool DeEvolveTech(Technology technology)
	{
		if (IsReplayActive)
		{
			return false;
		}
		IPlayerInfo localPlayerInfo = CGameManager.localPlayerInfo;
		if (localPlayerInfo.disease.CanDeEvolve(technology) && localPlayerInfo.disease.GetDeEvolveCost(technology) <= localPlayerInfo.disease.evoPoints)
		{
			localPlayerInfo.disease.DeEvolveTech(technology);
			replayData.AddEvent(ReplayData.ReplayEventType.TECH_DEEVOLVED, world.DiseaseTurn, world.eventTurn, localPlayerInfo.disease, technology.id);
			CInterfaceManager.instance.UpdateInterface();
			return true;
		}
		return false;
	}

	public virtual bool EvolveTech(Technology technology)
	{
		if (IsReplayActive)
		{
			return false;
		}
		IPlayerInfo localPlayerInfo = CGameManager.localPlayerInfo;
		if (localPlayerInfo.disease.CanEvolve(technology) && localPlayerInfo.disease.GetEvolveCost(technology) <= localPlayerInfo.disease.evoPoints)
		{
			localPlayerInfo.disease.EvolveTech(technology, free: false);
			CInterfaceManager.instance.UpdateInterface();
			UnityEngine.Debug.Log("_______[0]RECORD TECH_EVOLVED - player.disease:" + localPlayerInfo.disease.name + " evolved:" + technology.id);
			replayData.AddEvent(ReplayData.ReplayEventType.TECH_EVOLVED, world.DiseaseTurn, world.eventTurn, localPlayerInfo.disease, technology.id);
			return true;
		}
		return false;
	}

	public virtual void UseApeRampage(CountryView countryView, Disease disease)
	{
		Country country = countryView.GetCountry();
		int activeAbilityCost = CGameManager.GetActiveAbilityCost(EAbilityType.rampage, disease);
		if (disease.evoPoints >= activeAbilityCost)
		{
			if (!IsReplayActive)
			{
				replayData.AddEvent(ReplayData.ReplayEventType.APE_RAMPAGE, world.DiseaseTurn, world.eventTurn, disease, country.id);
			}
			countryView.ApeRampageEffect(disease.GetLocalDisease(country).apeInfectedPopulation);
			world.UseActiveAbility(EAbilityType.rampage, disease, null, new Country[1] { country });
			ClearExistingHorde(country);
		}
	}

	public virtual void ClearExistingHorde(Country country)
	{
		Vehicle hordeFromCountry = world.GetHordeFromCountry(country);
		if (hordeFromCountry != null)
		{
			VehicleArrived(hordeFromCountry, hordeFromCountry.currentPosition);
			CInterfaceManager.instance.RemoveVehicle(hordeFromCountry);
			vehicles.Remove(hordeFromCountry);
		}
	}

	public virtual void CreateApeColony(Country country, Disease disease, Vector3 position)
	{
		int activeAbilityCost = CGameManager.GetActiveAbilityCost(EAbilityType.create_colony, disease);
		if (disease.evoPoints >= activeAbilityCost)
		{
			if (!IsReplayActive)
			{
				replayData.AddEvent(ReplayData.ReplayEventType.APE_CREATE_COLONY, world.DiseaseTurn, world.eventTurn, disease, country.id + ":" + CUtils.SerializeVector3(position));
			}
			disease.SpendEvoPoints(activeAbilityCost);
			float num = disease.GetAACostMultiplier(EAbilityType.create_colony);
			num = ((disease.difficulty <= 2) ? (num * 1.6f) : (num * 1.8f));
			disease.SetAACostMultiplier(EAbilityType.create_colony, num);
			world.UseActiveAbility(EAbilityType.create_colony, disease, new Vector3[1] { position }, new Country[1] { country });
			ClearExistingHorde(country);
			CInterfaceManager.instance.UpdateApeColonies(world.GetUpdatedColonies());
			world.ClearApeColonies();
		}
	}

	public virtual void ResetApeColony(Country country, Disease disease)
	{
		country.GetLocalDisease(disease).StartApeColony();
	}

	public virtual long Reanimate(Country country, Disease disease)
	{
		int activeAbilityCost = CGameManager.GetActiveAbilityCost(EAbilityType.reanimate, disease);
		if (disease.evoPoints >= activeAbilityCost)
		{
			if (!IsReplayActive)
			{
				replayData.AddEvent(ReplayData.ReplayEventType.REANIMATE, world.DiseaseTurn, world.eventTurn, disease, country.id);
			}
			disease.SpendEvoPoints(activeAbilityCost);
			World.instance.AddAchievement(EAchievement.A_IllBeBack);
			return country.GetLocalDisease(disease).Reanimate();
		}
		return 0L;
	}

	public virtual void ImmuneShock(string countryID, Vector3 pos, IPlayerInfo playerSender)
	{
		UnityEngine.Debug.LogError("Immune Shock not enabled");
	}

	protected virtual void ProcessImmuneShock(string countryID, Vector3 pos, Disease disease)
	{
		UnityEngine.Debug.LogError("Immune Shock not enabled");
	}

	public virtual void BenignMimic(string countryID, Vector3 pos, IPlayerInfo playerSender)
	{
		UnityEngine.Debug.LogError("Benign Mimic not enabled");
	}

	public virtual void ProcessBenignMimic(string countryID, Vector3 pos, Disease disease)
	{
		UnityEngine.Debug.LogError("Benign Mimic not enabled");
	}

	public virtual void InfectBoost(string countryID, Vector3 pos, IPlayerInfo playerSender)
	{
		UnityEngine.Debug.LogError("Infect Boost not enabled");
	}

	public virtual void ProcessInfectBoost(string countryID, Vector3 pos, Disease disease)
	{
		UnityEngine.Debug.LogError("Infect Boost not enabled");
	}

	public virtual void LethalBoost(string countryID, Vector3 pos, IPlayerInfo playerSender)
	{
		UnityEngine.Debug.LogError("Lethal Boost not enabled");
	}

	public virtual void ProcessLethalBoost(string countryID, Vector3 pos, Disease disease)
	{
		UnityEngine.Debug.LogError("Lethal Boost not enabled");
	}

	public virtual void CreateNeuraxVehicle(Country fromCountry, Country toCountry, Disease disease, Vector3 sourcePosition, Vector3 endPosition, int presetInfected = -1)
	{
		world.UseActiveAbility(EAbilityType.neurax, disease, new Vector3[2] { sourcePosition, endPosition }, new Country[2] { fromCountry, toCountry }, presetInfected);
	}

	public virtual void CreateZombieVehicle(Country fromCountry, Country toCountry, Disease disease, Vector3 sourcePosition, Vector3 endPosition, int presetHordeAmount = -1)
	{
		world.UseActiveAbility(EAbilityType.zombie_horde, disease, new Vector3[2] { sourcePosition, endPosition }, new Country[2] { fromCountry, toCountry }, presetHordeAmount);
	}

	public virtual void CreateUnscheduledFlight(Country fromCountry, Country toCountry, Disease disease, Vector3 sourcePosition, Vector3 endPosition)
	{
		UnityEngine.Debug.LogError("Unscheduled flight not enabled");
	}

	protected virtual int ProcessUnscheduledFlight(Disease disease, Country fromCountry, Country toCountry, Vector3 sourcePosition, Vector3 endPosition, int presetInfected = -1)
	{
		UnityEngine.Debug.LogError("Unscheduled flight not enabled");
		return -1;
	}

	public virtual void CreateNukeLaunch(Country fromCountry, Country toCountry, Disease disease, Vector3 sourcePosition, Vector3 endPosition)
	{
		UnityEngine.Debug.LogError("Nuke launch not enabled");
	}

	public virtual void ProcessNukeLaunch(Disease disease, Country fromCountry, Country toCountry, Vector3 sourcePosition, Vector3 endPosition)
	{
		UnityEngine.Debug.LogError("Nuke launch not enabled");
	}

	public virtual void CreateNukeStrike(string countryID, Vector3 pos, IPlayerInfo playerSender)
	{
		UnityEngine.Debug.LogError("Nuke Strike not enabled");
	}

	public virtual void ProcessNukeStrike(string countryID, Vector3 pos, Disease disease)
	{
		UnityEngine.Debug.LogError("Nuke Strike not enabled");
	}

	public virtual void DroneSetSpawnPosition(Vehicle vehicle)
	{
		if (!IsReplayActive)
		{
			replayData.AddEvent(ReplayData.ReplayEventType.VEHICLE_SOURCE_POSITION, world.DiseaseTurn, world.eventTurn, null, vehicle.id + ":" + CUtils.SerializeVector3(vehicle.sourcePosition.Value));
		}
	}

	public virtual void HordeCountryChange(HordeObject horde, Country country)
	{
		if (!IsReplayActive && (horde.mpVehicle.subType == Vehicle.EVehicleSubType.ApeHorde || horde.mpVehicle.subType == Vehicle.EVehicleSubType.ApeHordeNoColony))
		{
			if (!IsReplayActive)
			{
				replayData.AddEvent(ReplayData.ReplayEventType.APE_HORDE_CHANGE_COUNTRY, world.DiseaseTurn, world.eventTurn, null, horde.mpVehicle.id + ":" + ((horde.mpVehicle.currentCountry == null) ? string.Empty : horde.mpVehicle.currentCountry.id) + ":" + ((country == null) ? string.Empty : country.id));
			}
			world.ChangeApeHordeCountry(horde.mpVehicle, horde.mpVehicle.currentCountry, country);
			if (IsReplayActive)
			{
				horde.mpVehicle.currentCountry = country;
			}
		}
	}

	public virtual void CreateApeVehicle(Country from, Country to, Disease disease, Vector3 startPos, Vector3 endPos)
	{
		int activeAbilityCost = CGameManager.GetActiveAbilityCost(EAbilityType.move, disease);
		if (disease.evoPoints >= activeAbilityCost)
		{
			disease.SpendEvoPoints(activeAbilityCost);
			if (!IsReplayActive)
			{
				replayData.AddEvent(ReplayData.ReplayEventType.APE_HORDE_CREATED, world.DiseaseTurn, world.eventTurn, disease, from.id + ":" + to.id + ":" + CUtils.SerializeVector3(startPos) + ":" + CUtils.SerializeVector3(endPos));
			}
			ClearExistingHorde(from);
			world.UseActiveAbility(EAbilityType.move, disease, new Vector3[2] { startPos, endPos }, new Country[2] { from, to });
			if (from.hasApeColony)
			{
				CSoundManager.instance.PlaySFX("ape_colony_destroyed");
			}
		}
	}

	public virtual void UseBloodRage(CountryView countryView, Disease disease)
	{
		Country country = countryView.GetCountry();
		int activeAbilityCost = CGameManager.GetActiveAbilityCost(EAbilityType.bloodrage, disease);
		if (disease.evoPoints >= activeAbilityCost)
		{
			if (!IsReplayActive)
			{
				replayData.AddEvent(ReplayData.ReplayEventType.BLOOD_RAGE, world.DiseaseTurn, world.eventTurn, disease, country.id);
			}
			LocalDisease localDisease = countryView.GetCountry().GetLocalDisease(disease);
			if (localDisease.consumeFlag < 1)
			{
				countryView.BloodRageEffect();
			}
			world.UseActiveAbility(EAbilityType.bloodrage, disease, null, new Country[1] { country });
		}
	}

	public virtual void CreateVampireVehicle(Country from, Country to, Disease disease, Vector3 startPos, Vector3 endPos)
	{
		int activeAbilityCost = CGameManager.GetActiveAbilityCost(EAbilityType.vampiretravel, disease);
		if (disease.evoPoints >= activeAbilityCost)
		{
			disease.SpendEvoPoints(activeAbilityCost);
			if (!IsReplayActive)
			{
				replayData.AddEvent(ReplayData.ReplayEventType.VAMPIRE_VEHICLE_CREATED, world.DiseaseTurn, world.eventTurn, disease, from.id + ":" + to.id + ":" + CUtils.SerializeVector3(startPos) + ":" + CUtils.SerializeVector3(endPos));
			}
			world.UseActiveAbility(EAbilityType.vampiretravel, disease, new Vector3[2] { startPos, endPos }, new Country[2] { from, to });
		}
	}

	public virtual void CreateCastle(Country country, Disease disease, Vector3 position)
	{
		int activeAbilityCost = CGameManager.GetActiveAbilityCost(EAbilityType.castle, disease);
		if (disease.evoPoints >= activeAbilityCost)
		{
			if (!IsReplayActive)
			{
				replayData.AddEvent(ReplayData.ReplayEventType.CREATE_CASTLE, world.DiseaseTurn, world.eventTurn, disease, country.id + ":" + CUtils.SerializeVector3(position));
			}
			disease.SpendEvoPoints(activeAbilityCost);
			float num = disease.GetAACostMultiplier(EAbilityType.castle);
			num *= 2f;
			disease.SetAACostMultiplier(EAbilityType.castle, num);
			world.UseActiveAbility(EAbilityType.castle, disease, new Vector3[1] { position }, new Country[1] { country });
			CInterfaceManager.instance.UpdateCastles(world.GetUpdatedCastles());
			world.ClearCastles();
		}
	}

	public virtual void GameUpdate()
	{
		if (world == null || IsPaused)
		{
			return;
		}
		if (IsReplayActive)
		{
			ReplayUpdate();
		}
		else
		{
			if (gameState != GameState.InProgress)
			{
				return;
			}
			for (int i = 0; i < actualSpeed; i++)
			{
				timer += Time.deltaTime;
				eventTimer += Time.deltaTime;
				bool flag = true;
				ModelUtils.ClearCounter();
				while (flag)
				{
					if (eventTimer > secondsPerEvent)
					{
						eventTimer -= secondsPerEvent;
						int seed = Mathf.FloorToInt(UnityEngine.Random.value * 2.1474836E+09f);
						replayData.EventTurn(seed);
						TriggerEventUpdate(seed);
					}
					if (timer > secondsPerTurn)
					{
						timer -= secondsPerTurn;
						int seed2 = Mathf.FloorToInt(UnityEngine.Random.value * 2.1474836E+09f);
						replayData.GameTurn(seed2);
						TriggerGameUpdate(seed2);
					}
					flag = eventTimer > secondsPerEvent || timer > secondsPerTurn;
					if (world.gameEnded && world.turnsUntilGameEnd <= 0)
					{
						flag = false;
						i = actualSpeed;
						EndGame(EndGameReason.COMPLETE);
						ModelUtils.PrintCounter("ENDGAME");
					}
				}
			}
		}
	}

	public void ForceSpawnVehicles()
	{
		List<Vehicle> list = new List<Vehicle>(world.GetVehicles());
		world.ClearVehicles();
		if (list.Count > 0)
		{
			vehicles.AddRange(list);
			CInterfaceManager.instance.ForceSpawnVehicles(list);
		}
	}

	public virtual void TriggerGameUpdate(int seed)
	{
		UnityEngine.Random.seed = seed;
		ModelUtils.WithinGameTurn = true;
		world.GameUpdate();
		ModelUtils.WithinGameTurn = false;
		List<Vehicle> list = new List<Vehicle>(world.GetVehicles());
		world.ClearVehicles();
		if (list.Count > 0)
		{
			vehicles.AddRange(list);
			CInterfaceManager.instance.SpawnVehicles(list);
		}
		List<BonusIcon> list2 = new List<BonusIcon>(world.GetBonusIcons());
		world.ClearBonusIcons();
		if (list2.Count > 0)
		{
			bonusIcons.AddRange(list2);
			if (!IsReplayActive)
			{
				CInterfaceManager.instance.SpawnBonuses(list2);
			}
			for (int i = 0; i < list2.Count; i++)
			{
				if (!IsReplayActive && list2[i].type == BonusIcon.EBonusIconType.INFECT)
				{
					replayData.AddEvent(ReplayData.ReplayEventType.LOG_MESSAGE, world.DiseaseTurn, world.eventTurn, list2[i].disease, "INFECT: " + list2[i].country.id);
				}
			}
		}
		if (!IsReplayActive)
		{
			CInterfaceManager.instance.QueuePopups(world.popupMessages);
		}
		world.popupMessages.Clear();
		List<NewsItem> newsItems = world.GetNewsItems();
		gameHistory.NewsStories.AddRange(newsItems);
		if (!IsReplayActive)
		{
			CInterfaceManager.instance.AddNews(newsItems);
		}
		world.ClearNewsItems();
		CInterfaceManager.instance.SpawnForts(world.GetCreatedForts());
		CInterfaceManager.instance.DestroyForts(world.GetDestroyedForts());
		CInterfaceManager.instance.UpdateApeLabs(world.GetUpdatedLabs());
		CInterfaceManager.instance.UpdateApeColonies(world.GetUpdatedColonies());
		CInterfaceManager.instance.UpdateCoopLabs(world.GetUpdatedCoopLabs());
		CInterfaceManager.instance.UpdateCastles(world.GetUpdatedCastles());
		CInterfaceManager.instance.UpdateVampires();
		CheckCureAnimation();
		world.ClearApeLabs();
		world.ClearApeColonies();
		world.ClearForts();
		world.ClearCoopLabs();
		world.ClearCastles();
		if (!IsReplayActive)
		{
			UpdateAchievements();
			if (world.DiseaseTurn % 5 == 0 || world.DiseaseTurn == 1)
			{
				for (int j = 0; j < world.diseases.Count; j++)
				{
					RecordStats(world.diseases[j]);
				}
			}
		}
		this.OnWorldUpdate();
		ModelUtils.PrintCounter("POST GAME UPDATE");
		if (!IsReplayActive)
		{
			RecordEndTurnData();
		}
	}

	public virtual void TriggerEventUpdate(int seed)
	{
		ModelUtils.WithinEventTurn = true;
		UnityEngine.Random.seed = seed;
		world.EventUpdate();
		ModelUtils.WithinEventTurn = false;
		if (!IsReplayActive)
		{
			UpdateAchievements();
		}
		if (!IsReplayActive)
		{
			CInterfaceManager.instance.QueuePopups(world.popupMessages);
		}
		world.popupMessages.Clear();
		CInterfaceManager.instance.UpdateApeLabs(world.GetUpdatedLabs());
		CInterfaceManager.instance.UpdateApeColonies(world.GetUpdatedColonies());
		CInterfaceManager.instance.UpdateCoopLabs(world.GetUpdatedCoopLabs());
		CInterfaceManager.instance.UpdateCastles(world.GetUpdatedCastles());
		CInterfaceManager.instance.UpdateVampires();
		world.ClearApeLabs();
		world.ClearApeColonies();
		world.ClearCoopLabs();
		world.ClearCastles();
		CInterfaceManager.instance.PostEventUpdate();
		ModelUtils.PrintCounter("POST EVENT UPDATE");
		if (!IsReplayActive)
		{
			RecordEndTurnData();
		}
	}

	private void ReplayUpdate()
	{
		if (gameState != GameState.InProgress)
		{
			return;
		}
		List<ReplayData.ReplayEvent> list = null;
		for (int i = 0; i < actualSpeed; i++)
		{
			timer += Time.deltaTime;
			eventTimer += Time.deltaTime;
			bool flag = true;
			ModelUtils.ClearCounter();
			while (flag)
			{
				bool flag2 = false;
				if (replayData.turnOrder != null && replayData.turnOrder.Count > 0 && replayTurnCounter >= replayData.turnOrder.Count)
				{
					UnityEngine.Debug.Log("OUT OF TURNS");
					gameState = GameState.EndGame;
					UnityEngine.Debug.Log("End of replay");
					flag = false;
					return;
				}
				int num = -1;
				if (replayData.turnOrder != null && replayData.turnOrder.Count > 0)
				{
					num = replayData.turnOrder[replayTurnCounter];
				}
				if (eventTimer > secondsPerEvent && num < 0)
				{
					eventTimer -= secondsPerEvent;
					if (world.eventTurn < replayData.maxEventTurn)
					{
						int eventSeed = replayData.GetEventSeed(world.eventTurn + 1);
						TriggerEventUpdate(eventSeed);
						CheckEndTurnData();
						flag2 = true;
					}
					replayTurnCounter++;
				}
				if (flag2)
				{
					flag2 = false;
					list = replayData.GetEvents(world.DiseaseTurn, world.eventTurn);
					if (list != null)
					{
						for (int j = 0; j < list.Count; j++)
						{
							ReplayData.ReplayEvent replayEvent = list[j];
							FireReplayEvent(replayEvent);
						}
					}
					ModelUtils.ClearCounter();
				}
				num = 1;
				if (replayData.turnOrder != null && replayData.turnOrder.Count > 0)
				{
					num = replayData.turnOrder[replayTurnCounter];
				}
				if (timer > secondsPerTurn && num > 0)
				{
					timer -= secondsPerTurn;
					if (world.DiseaseTurn <= replayData.maxGameTurn)
					{
						int gameSeed = replayData.GetGameSeed(world.DiseaseTurn + 1);
						TriggerGameUpdate(gameSeed);
						CheckEndTurnData();
						flag2 = true;
					}
					replayTurnCounter++;
				}
				if (flag2)
				{
					flag2 = false;
					list = replayData.GetEvents(world.DiseaseTurn, world.eventTurn);
					if (list != null)
					{
						for (int k = 0; k < list.Count; k++)
						{
							ReplayData.ReplayEvent replayEvent2 = list[k];
							FireReplayEvent(replayEvent2);
						}
					}
					ModelUtils.ClearCounter();
					CheckEndTurnData();
				}
				if (replayData.turnOrder != null && replayData.turnOrder.Count > 0 && replayTurnCounter >= replayData.turnOrder.Count)
				{
					UnityEngine.Debug.Log("OUT OF TURNS");
					return;
				}
				num = 0;
				if (replayData.turnOrder != null && replayData.turnOrder.Count > 0)
				{
					num = replayData.turnOrder[replayTurnCounter];
				}
				flag = (num <= 0 && eventTimer > secondsPerEvent) || (num >= 0 && timer > secondsPerTurn);
				if (world.gameEnded && world.turnsUntilGameEnd > 0)
				{
					gameState = GameState.EndGame;
					UnityEngine.Debug.Log("End of replay");
					flag = false;
					return;
				}
				if (world.DiseaseTurn > replayData.maxGameTurn)
				{
					gameState = GameState.EndGame;
					UnityEngine.Debug.Log("End of replay");
					flag = false;
					return;
				}
			}
		}
	}

	private void CheckEndTurnData()
	{
	}

	protected void RecordEndTurnData()
	{
	}

	protected virtual string GetPostTurnLog(Disease d)
	{
		string text = "[ID:" + d.id + ", name:" + d.name + "]";
		text = text + ", evoPoi: " + d.evoPoints;
		text = text + ", dnaPoiGai: " + d.dnaPointsGained;
		text = text + ", TotInf: " + d.totalInfected;
		text = text + ", TotConInf: " + d.totalControlledInfected;
		text = text + ", InfPoiPot: " + d.infectedPointsPot;
		text = text + ", TotDead: " + d.totalDead;
		text = text + ", DeadThisTurn: " + d.deadThisTurn;
		return text + ", CurPer: " + d.cureCompletePercent;
	}

	protected virtual string GetReplayDesyncInfo(Disease d)
	{
		return string.Empty;
	}

	protected virtual void FireReplayEvent(ReplayData.ReplayEvent replayEvent)
	{
		Disease disease = world.diseases.Find((Disease a) => a.id == replayEvent.diseaseID);
		switch (replayEvent.type)
		{
		case ReplayData.ReplayEventType.BONUS_ICON_PRESSED:
		case ReplayData.ReplayEventType.BONUS_ICON_FADED:
		{
			BonusIcon bonusIcon = bonusIcons.Find((BonusIcon a) => a.id == replayEvent.id);
			if (bonusIcon != null)
			{
				if (replayEvent.type == ReplayData.ReplayEventType.BONUS_ICON_PRESSED)
				{
					world.ClickBonusIcon(bonusIcon, disease);
					CInterfaceManager.instance.PopBonus(bonusIcon, disease);
				}
				else
				{
					world.HideBonusIcon(bonusIcon);
					CInterfaceManager.instance.HideBonus(bonusIcon);
				}
				bonusIcons.Remove(bonusIcon);
			}
			else
			{
				UnityEngine.Debug.LogError(world.DiseaseTurn + "/" + world.eventTurn + " - Unknown bonus icon: " + replayEvent.id + " - " + replayEvent.type);
			}
			break;
		}
		case ReplayData.ReplayEventType.VEHICLE_ARRIVED:
		{
			Vehicle vehicle6 = vehicles.Find((Vehicle a) => a.id == replayEvent.id);
			if (vehicle6 != null)
			{
				world.VehicleArrived(vehicle6);
				vehicles.Remove(vehicle6);
				AddVehicleSpreadWave(vehicle6);
				break;
			}
			UnityEngine.Debug.LogError(world.DiseaseTurn + "/" + world.eventTurn + " - Unknown vehicle: " + replayEvent.id + " turn: " + world.DiseaseTurn);
			break;
		}
		case ReplayData.ReplayEventType.VEHICLE_PLANE_MINIFORT_ARRIVED:
		{
			string[] array23 = replayEvent.param.Split(':');
			int id2 = int.Parse(array23[0]);
			int presetInt = int.Parse(array23[1]);
			Vehicle vehicle8 = vehicles.Find((Vehicle a) => a.id == id2);
			if (vehicle8 != null)
			{
				world.VehicleArrived(vehicle8, presetInt);
				vehicles.Remove(vehicle8);
				AddVehicleSpreadWave(vehicle8);
				break;
			}
			UnityEngine.Debug.LogError(world.DiseaseTurn + "/" + world.eventTurn + " - Unknown vehicle: " + replayEvent.id + " turn: " + world.DiseaseTurn);
			break;
		}
		case ReplayData.ReplayEventType.VEHICLE_PLANE_FORTESCAPEES_ARRIVED:
		{
			string[] array24 = replayEvent.param.Split(':');
			int id = int.Parse(array24[0]);
			int presetInt2 = int.Parse(array24[1]);
			Vehicle vehicle10 = vehicles.Find((Vehicle a) => a.id == id);
			if (vehicle10 != null)
			{
				world.VehicleArrived(vehicle10, presetInt2);
				vehicles.Remove(vehicle10);
				AddVehicleSpreadWave(vehicle10);
				break;
			}
			UnityEngine.Debug.LogError(world.DiseaseTurn + "/" + world.eventTurn + " - Unknown vehicle: " + replayEvent.id + " turn: " + world.DiseaseTurn);
			break;
		}
		case ReplayData.ReplayEventType.VEHICLE_DISAPPEAR:
		{
			Vehicle vehicle9 = vehicles.Find((Vehicle a) => a.id == replayEvent.id);
			if (vehicle9 != null)
			{
				CInterfaceManager.instance.RemoveVehicle(vehicle9);
				vehicles.Remove(vehicle9);
				break;
			}
			UnityEngine.Debug.LogError(world.DiseaseTurn + "/" + world.eventTurn + " - Unknown vehicle to disappear: " + replayEvent.id);
			break;
		}
		case ReplayData.ReplayEventType.VEHICLE_SOURCE_POSITION:
		{
			string[] array21 = replayEvent.param.Split(':');
			int id4 = int.Parse(array21[0]);
			Vehicle vehicle5 = vehicles.Find((Vehicle a) => a.id == id4);
			if (vehicle5 != null)
			{
				vehicle5.sourcePosition = CUtils.UnserializeVector3(array21[1]);
				vehicle5.currentPosition = vehicle5.sourcePosition;
				break;
			}
			UnityEngine.Debug.LogError(world.DiseaseTurn + "/" + world.eventTurn + " - Unknown vehicle to change source position on: " + id4);
			break;
		}
		case ReplayData.ReplayEventType.DRONE_ATTACK:
		{
			string[] array9 = replayEvent.param.Split(':');
			int id5 = int.Parse(array9[0]);
			Vehicle vehicle2 = vehicles.Find((Vehicle a) => a.id == id5);
			if (vehicle2 != null)
			{
				if (vehicle2.type == Vehicle.EVehicleType.TargetingDrone)
				{
					LocalDisease localDisease = vehicle2.actingDisease.GetLocalDisease(vehicle2.destination);
					if (localDisease.castleState == ECastleState.CASTLE_ALIVE)
					{
						localDisease.ChangeCastleStateF(ECastleState.CASTLE_DESTROYED);
						string[] array10 = array9[1].Split('|');
						float[] array11 = new float[array10.Length];
						for (int k = 0; k < array11.Length; k++)
						{
							array11[k] = float.Parse(array10[k]);
						}
						List<Vampire> vampires = vehicle2.actingDisease.GetVampires(vehicle2.destination);
						for (int l = 0; l < vampires.Count && l < array11.Length; l++)
						{
							array11[l] = ModelUtils.FloatRand(0.7f, 0.8f);
							vampires[l].vampireHealth *= array11[l];
							if (vampires[l].vampireHealth < 5f)
							{
								vampires[l].vampireHealth = 5f;
							}
						}
						CInterfaceManager.instance.DroneAttackEffect(success: true, vehicle2);
					}
				}
				else
				{
					vehicle2.currentCountry.GetLocalDisease(vehicle2.actingDisease).hasDrone = false;
					string[] array12 = array9[1].Split(',');
					string[] array13 = array9[2].Split(',');
					string[] array14 = array9[3].Split(',');
					List<Country> list = new List<Country>();
					List<float> list2 = new List<float>();
					List<Vehicle> list3 = new List<Vehicle>();
					List<Country> list4 = new List<Country>();
					for (int m = 0; m < array12.Length; m++)
					{
						if (!string.IsNullOrEmpty(array12[m]))
						{
							string[] array15 = array12[m].Split('|');
							list.Add(world.GetCountry(array15[0]));
							list2.Add(float.Parse(array15[1]));
						}
					}
					for (int n = 0; n < array13.Length; n++)
					{
						if (!string.IsNullOrEmpty(array13[n]))
						{
							int vid = int.Parse(array13[n]);
							Vehicle vehicle3 = vehicles.Find((Vehicle a) => a.id == vid);
							if (vehicle3 != null)
							{
								list3.Add(vehicle3);
								continue;
							}
							UnityEngine.Debug.LogError(world.DiseaseTurn + "/" + world.eventTurn + " - Unknown horde to for drone to destroy: " + id5);
						}
					}
					for (int num = 0; num < array14.Length; num++)
					{
						if (!string.IsNullOrEmpty(array14[num]))
						{
							list4.Add(world.GetCountry(array14[num]));
						}
					}
					for (int num2 = 0; num2 < list.Count; num2++)
					{
						Country country11 = list[num2];
						country11.DroneAttack(vehicle2.actingDisease, list4.Contains(country11), list2[num2]);
					}
					for (int num3 = 0; num3 < list3.Count; num3++)
					{
						Vehicle vehicle4 = list3[num3];
						world.HordeKilled(vehicle4);
						CInterfaceManager.instance.RemoveVehicle(vehicle4);
						vehicles.Remove(vehicle4);
					}
					for (int num4 = 0; num4 < list4.Count; num4++)
					{
						Country country12 = list4[num4];
						country12.ChangeApeColonyStateF(EApeColonyState.APE_COLONY_DESTROYED);
					}
					bool flag = list.Count > 0;
					if (flag)
					{
						world.ResetDroneData(vehicle2);
						CInterfaceManager.instance.DroneAttackEffect(flag, vehicle2);
					}
				}
				vehicles.Remove(vehicle2);
			}
			else
			{
				UnityEngine.Debug.LogError(world.DiseaseTurn + "/" + world.eventTurn + " - Unknown drone: " + id5 + " turn: " + world.DiseaseTurn);
			}
			break;
		}
		case ReplayData.ReplayEventType.APE_CREATE_COLONY:
		{
			string[] array8 = replayEvent.param.Split(':');
			Country country10 = world.GetCountry(array8[0]);
			Vector3 position = CUtils.UnserializeVector3(array8[1]);
			CreateApeColony(country10, disease, position);
			break;
		}
		case ReplayData.ReplayEventType.APE_HORDE_CREATED:
		{
			string[] array25 = replayEvent.param.Split(':');
			Country country26 = world.GetCountry(array25[0]);
			Country country27 = world.GetCountry(array25[1]);
			Vector3 startPos2 = CUtils.UnserializeVector3(array25[2]);
			Vector3 endPos2 = CUtils.UnserializeVector3(array25[3]);
			Disease disease9 = world.diseases.Find((Disease a) => a.id == replayEvent.diseaseID);
			CreateApeVehicle(country26, country27, disease9, startPos2, endPos2);
			break;
		}
		case ReplayData.ReplayEventType.APE_HORDE_CHANGE_COUNTRY:
		{
			string[] array22 = replayEvent.param.Split(':');
			int id3 = int.Parse(array22[0]);
			Vehicle vehicle7 = vehicles.Find((Vehicle a) => a.id == id3);
			if (vehicle7 != null)
			{
				Country country24 = world.GetCountry(array22[1]);
				Country country25 = world.GetCountry(array22[2]);
				world.ChangeApeHordeCountry(vehicle7, country24, country25);
				if (IsReplayActive)
				{
					vehicle7.currentCountry = country25;
				}
			}
			else
			{
				UnityEngine.Debug.LogError(world.DiseaseTurn + "/" + world.eventTurn + " - Unknown ape horde: " + id3 + " turn: " + world.DiseaseTurn);
			}
			break;
		}
		case ReplayData.ReplayEventType.TECH_EVOLVED:
		case ReplayData.ReplayEventType.TECH_DEEVOLVED:
		{
			Technology technology = disease.GetTechnology(replayEvent.param);
			if (replayEvent.type == ReplayData.ReplayEventType.TECH_EVOLVED)
			{
				disease.EvolveTech(technology, free: false);
			}
			else if (replayEvent.type == ReplayData.ReplayEventType.TECH_DEEVOLVED)
			{
				disease.DeEvolveTech(technology);
			}
			break;
		}
		case ReplayData.ReplayEventType.REANIMATE:
		{
			Disease disease8 = world.diseases.Find((Disease a) => a.id == replayEvent.diseaseID);
			Country country23 = world.GetCountry(replayEvent.param);
			Reanimate(country23, disease8);
			break;
		}
		case ReplayData.ReplayEventType.APE_RAMPAGE:
		{
			Disease disease7 = world.diseases.Find((Disease a) => a.id == replayEvent.diseaseID);
			Country country22 = world.GetCountry(replayEvent.param);
			UseApeRampage(CInterfaceManager.instance.GetCountryView(country22.id), disease7);
			break;
		}
		case ReplayData.ReplayEventType.BLOOD_RAGE:
		{
			Disease disease6 = world.diseases.Find((Disease a) => a.id == replayEvent.diseaseID);
			Country country21 = world.GetCountry(replayEvent.param);
			UseBloodRage(CInterfaceManager.instance.GetCountryView(country21.id), disease6);
			break;
		}
		case ReplayData.ReplayEventType.CREATE_CASTLE:
		{
			string[] array20 = replayEvent.param.Split(':');
			Country country20 = world.GetCountry(array20[0]);
			Vector3 position2 = CUtils.UnserializeVector3(array20[1]);
			CreateCastle(country20, disease, position2);
			break;
		}
		case ReplayData.ReplayEventType.VAMPIRE_VEHICLE_CREATED:
		{
			string[] array19 = replayEvent.param.Split(':');
			Country country18 = world.GetCountry(array19[0]);
			Country country19 = world.GetCountry(array19[1]);
			Vector3 startPos = CUtils.UnserializeVector3(array19[2]);
			Vector3 endPos = CUtils.UnserializeVector3(array19[3]);
			Disease disease5 = world.diseases.Find((Disease a) => a.id == replayEvent.diseaseID);
			CreateVampireVehicle(country18, country19, disease5, startPos, endPos);
			ForceSpawnVehicles();
			break;
		}
		case ReplayData.ReplayEventType.NEURAX_PLANE:
		{
			Disease disease4 = world.diseases.Find((Disease a) => a.id == replayEvent.diseaseID);
			string[] array18 = replayEvent.param.Split(':');
			Country country16 = world.GetCountry(array18[0]);
			Country country17 = world.GetCountry(array18[1]);
			int result5 = -1;
			int.TryParse(array18[2], out result5);
			CInterfaceManager.instance.TargetBubbleSuccess(CInterfaceManager.instance.GetCountryView(country17.id), Vector3.zero);
			CreateNeuraxVehicle(country16, country17, disease4, CInterfaceManager.instance.GetCountryView(country16.id).transform.position, CInterfaceManager.instance.GetCountryView(country17.id).transform.position, result5);
			break;
		}
		case ReplayData.ReplayEventType.NEURAX_PLANE_LANDED:
		{
			Disease disease3 = world.diseases.Find((Disease a) => a.id == replayEvent.diseaseID);
			string[] array17 = replayEvent.param.Split(':');
			Country country15 = world.GetCountry(array17[0]);
			double result3 = 0.0;
			double.TryParse(array17[1], out result3);
			int result4 = 0;
			int.TryParse(array17[2], out result4);
			(country15 as SPCountry).ProcessNeuraxPlaneArrival(null, disease, result3, result4);
			break;
		}
		case ReplayData.ReplayEventType.ZOMBIE_HORDE:
		{
			Disease disease2 = world.diseases.Find((Disease a) => a.id == replayEvent.diseaseID);
			string[] array16 = replayEvent.param.Split(':');
			Country country13 = world.GetCountry(array16[0]);
			Country country14 = world.GetCountry(array16[1]);
			int result2 = -1;
			int.TryParse(array16[2], out result2);
			CreateZombieVehicle(country13, country14, disease2, CInterfaceManager.instance.GetCountryView(country13.id).transform.position, CInterfaceManager.instance.GetCountryView(country14.id).transform.position, result2);
			break;
		}
		case ReplayData.ReplayEventType.EXTRA_POPUPS_DISABLED:
		{
			for (int j = 0; j < world.diseases.Count; j++)
			{
				world.diseases[j].showExtraPopups = false;
			}
			break;
		}
		case ReplayData.ReplayEventType.EXTRA_POPUPS_ENABLED:
		{
			for (int i = 0; i < world.diseases.Count; i++)
			{
				world.diseases[i].showExtraPopups = true;
			}
			break;
		}
		case ReplayData.ReplayEventType.DRONE_CIRCLE:
		{
			Vehicle v = vehicles.Find((Vehicle a) => a.id == replayEvent.id);
			World.instance.DroneStartCircling(v);
			break;
		}
		case ReplayData.ReplayEventType.DRONE_DESTROYED:
		{
			Vehicle vehicle = vehicles.Find((Vehicle a) => a.id == replayEvent.id);
			World.instance.DroneDestroyed(vehicle);
			CInterfaceManager.instance.DestroyDrone(vehicle);
			break;
		}
		case ReplayData.ReplayEventType.UNSCHEDULED_FLIGHT:
		{
			UnityEngine.Debug.Log("[" + world.DiseaseTurn + "].ReplayEvent t:" + replayEvent.type);
			string[] array7 = replayEvent.param.Split(':');
			Country country8 = world.GetCountry(array7[0]);
			Country country9 = world.GetCountry(array7[1]);
			int result = 0;
			int.TryParse(array7[2], out result);
			ProcessUnscheduledFlight(disease, country8, country9, CInterfaceManager.instance.GetCountryView(country8.id).transform.position, CInterfaceManager.instance.GetCountryView(country9.id).transform.position, result);
			break;
		}
		case ReplayData.ReplayEventType.NUKE_LAUNCH:
		{
			string[] array6 = replayEvent.param.Split(':');
			Country country6 = world.GetCountry(array6[0]);
			Country country7 = world.GetCountry(array6[1]);
			ProcessNukeLaunch(disease, country6, country7, CInterfaceManager.instance.GetCountryView(country6.id).transform.position, CInterfaceManager.instance.GetCountryView(country7.id).transform.position);
			break;
		}
		case ReplayData.ReplayEventType.IMMUNE_SHOCK:
		{
			string[] array5 = replayEvent.param.Split(':');
			Country country5 = world.GetCountry(array5[0]);
			ProcessImmuneShock(pos: new Vector3(float.Parse(array5[1]), float.Parse(array5[2]), float.Parse(array5[3])), countryID: country5.id, disease: disease);
			break;
		}
		case ReplayData.ReplayEventType.BENIGN_MIMIC:
		{
			string[] array4 = replayEvent.param.Split(':');
			Country country4 = world.GetCountry(array4[0]);
			ProcessBenignMimic(pos: new Vector3(float.Parse(array4[1]), float.Parse(array4[2]), float.Parse(array4[3])), countryID: country4.id, disease: disease);
			break;
		}
		case ReplayData.ReplayEventType.INFECT_BOOST:
		{
			string[] array3 = replayEvent.param.Split(':');
			Country country3 = world.GetCountry(array3[0]);
			ProcessInfectBoost(pos: new Vector3(float.Parse(array3[1]), float.Parse(array3[2]), float.Parse(array3[3])), countryID: country3.id, disease: disease);
			break;
		}
		case ReplayData.ReplayEventType.LETHAL_BOOST:
		{
			string[] array2 = replayEvent.param.Split(':');
			Country country2 = world.GetCountry(array2[0]);
			ProcessLethalBoost(pos: new Vector3(float.Parse(array2[1]), float.Parse(array2[2]), float.Parse(array2[3])), countryID: country2.id, disease: disease);
			break;
		}
		case ReplayData.ReplayEventType.NUKE_STRIKE:
		{
			string[] array = replayEvent.param.Split(':');
			Country country = world.GetCountry(array[0]);
			Vector3 vector = new Vector3(float.Parse(array[1]), float.Parse(array[2]), float.Parse(array[3]));
			ProcessNukeStrike(country.id, CInterfaceManager.instance.GetCountryView(country.id).transform.position, disease);
			break;
		}
		case ReplayData.ReplayEventType.EVO_POINTS:
			disease.evoPoints += replayEvent.id;
			break;
		case ReplayData.ReplayEventType.DNA_POINTS_GAINED:
			disease.dnaPointsGained += replayEvent.id;
			break;
		case ReplayData.ReplayEventType.POST_TURN_LOG:
			break;
		case ReplayData.ReplayEventType.LOG_MESSAGE:
			break;
		default:
			UnityEngine.Debug.LogError("Unknown event type: " + replayEvent.type);
			break;
		}
	}

	public virtual GameStats RecordStats(Disease forDisease)
	{
		if (!gameHistory.GameStats.ContainsKey(forDisease.id))
		{
			gameHistory.GameStats[forDisease.id] = new List<GameStats>();
		}
		GameStats gameStats = new GameStats(forDisease);
		gameHistory.GameStats[forDisease.id].Add(gameStats);
		return gameStats;
	}

	protected virtual void DebugDiseaseStats(GameStats stats)
	{
	}

	public virtual List<GameStats> GetHistory(Disease forDisease)
	{
		if (gameHistory.GameStats.ContainsKey(forDisease.id))
		{
			return gameHistory.GameStats[forDisease.id];
		}
		return new List<GameStats>();
	}

	public void DroneDestroyed(Vehicle destroyedVehicle)
	{
		World.instance.DroneDestroyed(destroyedVehicle);
		vehicles.Remove(destroyedVehicle);
	}

	public virtual void VehicleDisappeared(Vehicle disappearedVehicle)
	{
		if (!IsReplayActive)
		{
			replayData.AddEvent(ReplayData.ReplayEventType.VEHICLE_DISAPPEAR, world.DiseaseTurn, world.eventTurn, null, disappearedVehicle.id.ToString());
		}
		world.VehicleDisappeared(disappearedVehicle);
	}

	public virtual void VehicleArrived(Vehicle vehicle, Vector3? position = null)
	{
		if (IsReplayActive)
		{
			return;
		}
		if (vehicle.type == Vehicle.EVehicleType.TargetingDrone)
		{
			UnityEngine.Debug.Log("[" + World.instance.DiseaseTurn + "]VEHICLE DRONE!!!");
			LocalDisease localDisease = vehicle.actingDisease.GetLocalDisease(vehicle.destination);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(vehicle.id).Append(":");
			stringBuilder.Append(vehicle.destination.id);
			stringBuilder.Append(":");
			if (localDisease.castleState == ECastleState.CASTLE_ALIVE)
			{
				localDisease.ChangeCastleStateF(ECastleState.CASTLE_DESTROYED);
				List<Vampire> vampires = vehicle.actingDisease.GetVampires(vehicle.destination);
				float[] array = new float[vampires.Count];
				for (int i = 0; i < vampires.Count; i++)
				{
					array[i] = ModelUtils.FloatRand(0.7f, 0.8f);
					vampires[i].vampireHealth *= array[i];
					if (vampires[i].vampireHealth < 5f)
					{
						vampires[i].vampireHealth = 5f;
					}
					if (i > 0)
					{
						stringBuilder.Append("|");
					}
					stringBuilder.Append(array[i]);
				}
				CInterfaceManager.instance.DroneAttackEffect(success: true, vehicle);
				CSoundManager.instance.PlaySFX("lair_destroyed");
			}
			vehicles.Remove(vehicle);
			replayData.AddEvent(ReplayData.ReplayEventType.DRONE_ATTACK, world.DiseaseTurn, world.eventTurn, vehicle.actingDisease, stringBuilder.ToString());
		}
		else if (vehicle.type == Vehicle.EVehicleType.Drone)
		{
			UnityEngine.Debug.Log("[" + World.instance.DiseaseTurn + "]VEHICLE DRONE!!!");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(vehicle.id).Append(":");
			HashSet<Country> hashSet = new HashSet<Country>();
			HashSet<Vehicle> hashSet2 = new HashSet<Vehicle>();
			List<Country> list = new List<Country>();
			LocalDisease localDisease2 = vehicle.currentCountry.GetLocalDisease(vehicle.actingDisease);
			localDisease2.hasDrone = false;
			if (localDisease2.apeTotalAlivePopulation > 0f && vehicle.CheckHordeInRange(vehicle.currentCountry, out var horde))
			{
				hashSet2.Add(horde);
				hashSet.Add(vehicle.currentCountry);
			}
			else if (localDisease2.apeTotalAlivePopulation > 0f && vehicle.CheckColonyInRange(vehicle.currentCountry))
			{
				list.Add(vehicle.currentCountry);
				hashSet.Add(vehicle.currentCountry);
			}
			foreach (Country country in world.countries)
			{
				if (country != vehicle.source)
				{
					LocalDisease localDisease3 = country.GetLocalDisease(vehicle.actingDisease);
					if (localDisease3.apeTotalAlivePopulation > 0f && vehicle.CheckHordeInRange(country, out horde))
					{
						hashSet2.Add(horde);
						hashSet.Add(country);
					}
					else if (localDisease3.apeTotalAlivePopulation > 0f && vehicle.CheckColonyInRange(country))
					{
						list.Add(country);
						hashSet.Add(country);
					}
				}
			}
			foreach (Country item in hashSet)
			{
				float value = item.DroneAttack(vehicle.actingDisease, list.Contains(item), -1f);
				stringBuilder2.Append(item.id).Append("|").Append(value)
					.Append(",");
			}
			stringBuilder2.Append(":");
			foreach (Vehicle item2 in hashSet2)
			{
				world.HordeKilled(item2);
				stringBuilder2.Append(item2.id).Append(",");
				CInterfaceManager.instance.RemoveVehicle(item2);
				vehicles.Remove(item2);
			}
			stringBuilder2.Append(":");
			foreach (Country item3 in list)
			{
				stringBuilder2.Append(item3.id).Append(",");
				item3.ChangeApeColonyStateF(EApeColonyState.APE_COLONY_DESTROYED);
				CSoundManager.instance.PlaySFX("ape_colony_destroy");
			}
			bool flag = hashSet.Count > 0;
			if (flag)
			{
				world.ResetDroneData(vehicle);
				CInterfaceManager.instance.DroneAttackEffect(flag, vehicle);
				CSoundManager.instance.PlaySFX("drone_attack");
			}
			else
			{
				CGameManager.AwardAchievement(EAchievement.A_evacuape);
			}
			vehicles.Remove(vehicle);
			replayData.AddEvent(ReplayData.ReplayEventType.DRONE_ATTACK, world.DiseaseTurn, world.eventTurn, vehicle.actingDisease, stringBuilder2.ToString());
		}
		else
		{
			Disease disease = CNetworkManager.network.LocalPlayerInfo.disease;
			long zombie = vehicle.destination.GetLocalDisease(disease).zombie;
			world.VehicleArrived(vehicle);
			if (vehicle.type == Vehicle.EVehicleType.ZombieHorde && vehicle.subType == Vehicle.EVehicleSubType.Normal)
			{
				zombie = vehicle.destination.GetLocalDisease(disease).zombie - zombie;
				if (zombie > 0)
				{
					if (!position.HasValue)
					{
						CountryView countryView = CInterfaceManager.instance.GetCountryView(vehicle.destination.id);
						position = countryView.transform.position;
					}
					CInterfaceManager.instance.SetNecroaDisplay(zombie, position.Value);
				}
			}
			vehicles.Remove(vehicle);
			AddVehicleSpreadWave(vehicle, position);
			if (vehicle.infected != null)
			{
				for (int j = 0; j < vehicle.infected.Length; j++)
				{
					if (vehicle.infected[j] > 0)
					{
						DiseaseTrailParticles.instance.SetDiseaseTransferRoute(j, vehicle.source, vehicle.destination, vehicle.type);
					}
				}
			}
		}
		if (vehicle != null && vehicle.actingDisease != null && vehicle.actingDisease.diseaseType == Disease.EDiseaseType.VAMPIRE && (vehicle.subType == Vehicle.EVehicleSubType.MiniFort || vehicle.subType == Vehicle.EVehicleSubType.FortEscapees))
		{
			CSoundManager.instance.PlaySFX("vampire_fort_create");
		}
	}

	public virtual void AddVehicleSpreadWave(Vehicle vehicle, Vector3? position = null)
	{
		CountryView countryView = CInterfaceManager.instance.GetCountryView(vehicle.destination.id);
		bool flag = false;
		if (vehicle.infected != null)
		{
			for (int i = 0; i < vehicle.infected.Length; i++)
			{
				if (vehicle.infected[i] > 0)
				{
					flag = true;
					if (vehicle.type == Vehicle.EVehicleType.Airplane && (bool)countryView.mpAirport)
					{
						countryView.AddSpreadWave(countryView.mpAirport.transform.position, world.diseases[i].id);
					}
					else if (vehicle.type == Vehicle.EVehicleType.Boat && countryView.mpSeaport != null)
					{
						countryView.AddSpreadWave(countryView.mpSeaport[0].transform.position, world.diseases[i].id);
					}
					else
					{
						countryView.AddSpreadWave(countryView.GetRandomPositionInsideCountry(), world.diseases[i].id);
					}
				}
			}
		}
		if (flag || vehicle.zombies == null)
		{
			return;
		}
		for (int j = 0; j < vehicle.zombies.Length; j++)
		{
			if (vehicle.zombies[j] > 0)
			{
				if (position.HasValue)
				{
					countryView.AddSpreadWave(position.Value, world.diseases[j].id);
				}
				else
				{
					countryView.AddSpreadWave(countryView.GetRandomPositionInsideCountry(), world.diseases[j].id);
				}
			}
		}
	}

	public virtual bool ClickBonusIcon(BonusIcon bonusIcon)
	{
		if (IsReplayActive)
		{
			return false;
		}
		if (world.ClickBonusIcon(bonusIcon, CGameManager.localPlayerInfo.disease))
		{
			if (bonusIcon.type != BonusIcon.EBonusIconType.NUKE)
			{
				bonusIcons.Remove(bonusIcon);
			}
			CInterfaceManager.instance.ClickBonus(bonusIcon);
			replayData.AddEvent(ReplayData.ReplayEventType.BONUS_ICON_PRESSED, world.DiseaseTurn, world.eventTurn, CGameManager.localPlayerInfo.disease, bonusIcon.id);
			return true;
		}
		return false;
	}

	public virtual void StartHideBonusIcon(BonusIcon bonusIcon)
	{
		if (!IsReplayActive)
		{
			CInterfaceManager.instance.StartHideBonus(bonusIcon);
		}
	}

	public virtual void HideBonusIcon(BonusIcon bonusIcon)
	{
		if (!IsReplayActive)
		{
			bonusIcons.Remove(bonusIcon);
			world.HideBonusIcon(bonusIcon);
			replayData.AddEvent(ReplayData.ReplayEventType.BONUS_ICON_FADED, world.DiseaseTurn, world.eventTurn, null, bonusIcon.id);
		}
	}

	public bool CanSeeDots(Country c)
	{
		if (c != null)
		{
			return CanSeeDots(c.GetLocalDisease(CGameManager.localPlayerInfo.disease));
		}
		return true;
	}

	public bool CanSeeDots(Disease d, Country c)
	{
		return CanSeeDots(c.GetLocalDisease(d));
	}

	protected virtual bool CanSeeDots(LocalDisease ld)
	{
		return true;
	}

	public virtual Disease GetMyDisease()
	{
		if (World.instance != null && World.instance.diseases.Count > 0)
		{
			return World.instance.diseases[0];
		}
		return null;
	}

	public virtual Disease GetTheirDisease()
	{
		return null;
	}

	public virtual Disease GetOtherDisease(Disease d)
	{
		return null;
	}

	protected void CheckCureAnimation()
	{
		Disease myDisease = GetMyDisease();
		CHUDScreen cHUDScreen = CUIManager.instance.GetScreen("HUDScreen") as CHUDScreen;
		if (currentThreshold < threshold.Count && myDisease.cureCompletePercent >= threshold[currentThreshold])
		{
			if (myDisease.cureCompletePercent > 1f)
			{
				cHUDScreen.CureCompleteAnimation();
			}
			else
			{
				cHUDScreen.CureThresholdAnimation(myDisease.cureCompletePercent);
			}
			currentThreshold++;
		}
		else if (currentThreshold > 0 && myDisease.cureCompletePercent < threshold[currentThreshold - 1])
		{
			if (currentThreshold == threshold.Count)
			{
				cHUDScreen.StopCureAnimations();
			}
			currentThreshold--;
		}
	}

	public virtual void SendChat(string message)
	{
	}

	public void AddChatMessage(IPlayerInfo player, string message)
	{
		if (!isChatMuted || player == null)
		{
			ChatEntry chatEntry = new ChatEntry();
			chatEntry.id = chatHistory.Count;
			chatEntry.player = player;
			chatEntry.message = message;
			chatEntry.createdAt = Time.time;
			ChatEntry chatEntry2 = chatEntry;
			chatHistory.Add(chatEntry2);
			if (onChatAdded != null)
			{
				onChatAdded(chatEntry2);
			}
		}
	}

	public void ClearChat()
	{
		chatHistory.Clear();
	}

	public void SetChatMute(bool isMuted)
	{
		isChatMuted = isMuted;
	}

	protected void NotifyOpponentLeft(string name)
	{
		if (!hasNotifiedOpponentLeft)
		{
			hasNotifiedOpponentLeft = true;
			string text = CLocalisationManager.GetText("MP_Chat_Player_Has_Left").Replace("%name", name);
			AddChatMessage(null, name + " has left");
		}
	}

	public void SetGameParameters(GameParameters mpParams)
	{
		gameParameters = mpParams;
	}
}
