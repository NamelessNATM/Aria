// Extracted from Monolith
	public enum EVehicleSubType
	{
		Normal,
		Cure,
		Neurax,
		Fort,
		MiniFort,
		ApeHorde,
		ApeLabPlane,
		ApeHordeNoColony,
		Unscheduled,
		Nuke,
		TargetingDrone_Linear,
		FortEscapees,
		VampireHordeFast,
		VampireHordeSlow,
		TargetingDrone_Circular
	}

	public const float BASE_SPEED_MULTIPLIER = 0.07042254f;

	private static int idCounter = 0;

	public int id;

	public EVehicleType type;

	public Disease actingDisease;

	public EVehicleSubType subType;

	public int[] infected;

	public int[] zombies;

	public long[] apes;

	public float[] apesEnteringDead;

	public float[] apesHordeRatio;

	public long[] apesStashed;

	public int infectedTotal;

	public int zombieTotal;

	public long apeTotal;

	public Vector3? currentPosition;

	public Vector3? sourcePosition;

	public Vector3? destinationPosition;

	public float delay;

	public int vampireID;

	private Country _currentCountry;

	public Country source;

	public Country destination;

	public Country lastHordeCountry;

	public float travelStart;

	public float circleRadius;

	public float droneAttackTimer;

	public float travelProgress;

	public static List<Vehicle> recycle = new List<Vehicle>();

	public Country currentCountry
	{
		get
		{
			return _currentCountry;
		}
		set
		{
			if (subType == EVehicleSubType.ApeHorde || subType == EVehicleSubType.ApeHordeNoColony)
			{
				if (_currentCountry != null)
				{
					_currentCountry.apeHordeMoving = false;
				}
				if (value != null)
				{
					value.apeHordeMoving = true;
				}
			}
			_currentCountry = value;
		}
	}

	public float hordeSpeed
	{
		get
		{
			float num = 0f;
			int num2 = 0;
			if (subType == EVehicleSubType.VampireHordeSlow)
			{
				Disease disease = actingDisease;
				Vampire vampire = disease.GetVampire(vampireID);
				num = actingDisease.hordeSpeed;
				if (disease.vampMoreHealthFasterFlight > 0)
				{
					float t = vampire.vampireHealth / vampire.vampireHealthMax;
					float a = num * 0.4f;
					float b = num * 1.4f;
					num = Mathf.Lerp(a, b, t);
				}
				if (disease.vampFlyFasterLoseHealth > 0)
				{
					num *= 1.5f;
				}
				return num * ComputeVampireSpeed(travelProgress);
			}
			if (subType == EVehicleSubType.VampireHordeFast)
			{
				return 10000f;
			}
			if (subType == EVehicleSubType.ApeHorde || subType == EVehicleSubType.ApeHordeNoColony)
			{
				if (apes != null)
				{
					for (int i = 0; i < apes.Length; i++)
					{
						if (apes[i] > 0)
						{
							num += World.instance.GetDisease(i).apeHordeSpeed;
							num2++;
						}
					}
				}
			}
			else if (zombies != null)
			{
				for (int j = 0; j < zombies.Length; j++)
				{
					if (zombies[j] > 0)
					{
						num2++;
						num += World.instance.GetDisease(j).hordeSpeed;
					}
				}
			}
			if (num2 > 0)
			{
				return num / (float)num2;
			}
			return 0f;
		}
	}

	public float hordeWaterSpeed
	{
		get
		{
			float num = 0f;
			int num2 = 0;
			if (subType == EVehicleSubType.VampireHordeSlow || subType == EVehicleSubType.VampireHordeFast)
			{
				return 1f;
			}
			if (subType == EVehicleSubType.ApeHorde || subType == EVehicleSubType.ApeHordeNoColony)
			{
				if (apes != null)
				{
					for (int i = 0; i < apes.Length; i++)
					{
						if (apes[i] > 0)
						{
							num2++;
							num += World.instance.GetDisease(i).hordeWaterSpeed;
						}
					}
				}
			}
			else if (zombies != null)
			{
				for (int j = 0; j < zombies.Length; j++)
				{
					if (zombies[j] > 0)
					{
						num2++;
						num += World.instance.GetDisease(j).hordeWaterSpeed;
					}
				}
			}
			if (num2 > 0)
			{
				return num / (float)num2;
			}
			return 0f;
		}
	}

	private Vehicle()
	{
		id = ++idCounter;
	}

	private float ComputeVampireSpeed(float travelled)
	{
		if (travelled <= 0f)
		{
			return 1f;
		}
		if (travelled >= 1f)
		{
			return 0.5f;
		}
		float t = Mathf.Clamp(travelled / 1f, 0f, 1f);
		return Mathf.Lerp(1f, 0.5f, t);
	}

	public static void ResetCounter(int to = 0)
	{
		idCounter = to;
	}

	public static int GetCounter()
	{
		return idCounter;
	}

	public bool CheckColonyInRange(Country c)
	{
		if (c.hasApeColony && c.apeColonyPosition.HasValue && currentPosition.HasValue)
		{
			float num = circleRadius * 0.07042254f / 2f;
			if ((c.apeColonyPosition.Value - currentPosition.Value).sqrMagnitude < num * num)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckHordeInRange(Country c, out Vehicle horde)
	{
		horde = World.instance.GetHordeFromCountry(c);
		if (horde != null && horde.currentPosition.HasValue && currentPosition.HasValue)
		{
			float num = circleRadius * 0.07042254f;
			if ((horde.currentPosition.Value - sourcePosition.Value).sqrMagnitude < num * num)
			{
				return true;
			}
		}
		return false;
	}

	public void AddInfected(Disease d, int number)
	{
		if (infected == null || infected.Length < World.instance.diseases.Count)
		{
			infected = new int[World.instance.diseases.Count];
		}
		infected[d.id] = number;
		infectedTotal += number;
	}

	public void AddZombies(Disease d, int number)
	{
		if (zombies == null || zombies.Length < World.instance.diseases.Count)
		{
			zombies = new int[World.instance.diseases.Count];
		}
		zombies[d.id] = number;
		zombieTotal += number;
	}

	public void AddVampire(Vampire v)
	{
		vampireID = v.id;
	}

	public void AddApes(Disease d, long number, float dead, float ratio)
	{
		if (apes == null || apes.Length < World.instance.diseases.Count)
		{
			apes = new long[World.instance.diseases.Count];
		}
		if (apesEnteringDead == null || apesEnteringDead.Length < World.instance.diseases.Count)
		{
			apesEnteringDead = new float[World.instance.diseases.Count];
		}
		if (apesHordeRatio == null || apesHordeRatio.Length < World.instance.diseases.Count)
		{
			apesHordeRatio = new float[World.instance.diseases.Count];
		}
		if (apesStashed == null || apesStashed.Length < World.instance.diseases.Count)
		{
			apesStashed = new long[World.instance.diseases.Count];
		}
		apes[d.id] = number;
		apesEnteringDead[d.id] = dead;
		apesHordeRatio[d.id] = ratio;
		apesStashed[d.id] = 0L;
		apeTotal += number;
	}

	public static Vehicle Create()
	{
		Vehicle vehicle = null;
		if (recycle.Count > 0)
		{
			vehicle = recycle[0];
			recycle.RemoveAt(0);
			vehicle.actingDisease = null;
			vehicle.currentPosition = null;
			vehicle.sourcePosition = null;
			vehicle.destinationPosition = null;
			vehicle.source = null;
			vehicle.currentCountry = null;
			vehicle.destination = null;
			vehicle.lastHordeCountry = null;
			vehicle.infected = null;
			vehicle.zombies = null;
			vehicle.apes = null;
			vehicle.apesHordeRatio = null;
			vehicle.apesEnteringDead = null;
			vehicle.apesStashed = null;
			vehicle.infectedTotal = 0;
			vehicle.zombieTotal = 0;
			vehicle.apeTotal = 0L;
			vehicle.vampireID = 0;
			vehicle.type = EVehicleType.Airplane;
			vehicle.subType = EVehicleSubType.Normal;
			vehicle.travelStart = 0f;
			vehicle.droneAttackTimer = 0f;
			vehicle.id = ++idCounter;
		}
		else
		{
			vehicle = new Vehicle();
		}
		vehicle.delay = ModelUtils.FloatRand(0f, 3.5f);
		return vehicle;
	}

	public void Destroy()
	{
		if (subType == EVehicleSubType.ApeHorde || subType == EVehicleSubType.ApeHordeNoColony)
		{
			currentCountry = null;
		}
		recycle.Add(this);
	}

	public void SetRoute(Country s, Country d)
	{
		currentCountry = s;
		source = s;
		destination = d;
	}

	public void SetRoute(Country s, Country d, Vector3 sourcePos, Vector3 endPos)
	{
		currentCountry = s;
		source = s;
		destination = d;
		currentPosition = sourcePos;
		sourcePosition = sourcePos;
		destinationPosition = endPos;
	}

	public void SetTargetingPath(Country s, Country d, Vector3 sourcePos, Vector3 endPos, float radius, float attackDuration)
	{
		currentCountry = s;
		source = s;
		destination = d;
		currentPosition = sourcePos;
		sourcePosition = sourcePos;
		destinationPosition = endPos;
		circleRadius = radius;
		droneAttackTimer = attackDuration;
	}
}
public abstract class World
{
	public static World instance;

	[NonSerialized]
	public List<Country> countries = new List<Country>();

	[NonSerialized]
	public List<Disease> diseases = new List<Disease>();

	[NonSerialized]
	public List<IGame.NewsItem> news = new List<IGame.NewsItem>();

	[NonSerialized]
	public List<PopupMessage> popupMessages = new List<PopupMessage>();

	[NonSerialized]
	public List<Country> createdForts = new List<Country>();

	[NonSerialized]
	public List<Country> destroyedForts = new List<Country>();

	[NonSerialized]
	public List<Country> fortCountries = new List<Country>();

	[NonSerialized]
	public List<Country> updatedLabs = new List<Country>();

	[NonSerialized]
	public List<Country> updatedCoopLabs = new List<Country>();

	[NonSerialized]
	public List<Country> updatedColonies = new List<Country>();

	[NonSerialized]
	public List<LocalDisease> updatedCastles = new List<LocalDisease>();

	[NonSerialized]
	public List<Vampire> destroyedVampires = new List<Vampire>();

	[NonSerialized]
	public GameEventManager eventManager;

	[NonSerialized]
	public GovernmentActionManager governmentActionManager;

	[NonSerialized]
	public Disease winner;

	private List<Vehicle> vehicles = new List<Vehicle>();

	public List<BonusIcon> bonusIcons = new List<BonusIcon>();

	public List<DynamicNewsItem> dynamicNews = new List<DynamicNewsItem>();

	public List<string> dynamicNewsSeen = new List<string>();

	public List<EAchievement> achievements = new List<EAchievement>();

	public HashSet<Country> nexusCountries = new HashSet<Country>();

	public bool scenarioEventRestriction;

	public float scenarioScoreMultiplier = 1f;

	public bool isScenario;

	public bool isSpeedRun;

	public long totalPopulation = 1L;

	public long apeTotalPopulation = 1L;

	public long startDate;

	public int landRoutesMult = 11;

	internal IDictionary<string, IDictionary<int, int>> firedEvents = new Dictionary<string, IDictionary<int, int>>();

	internal List<Vehicle> trackedHordes = new List<Vehicle>();

	internal List<Vehicle> trackedLabPlanes = new List<Vehicle>();

	internal bool testWinGame;

	public bool gameWon;

	public bool gameEnded;

	public IGame.EndGameResult gameEndResult;

	public int turnsUntilGameEnd;

	public int eventTurn;

	private int diseaseTurn;

	private int _dt2;

	internal IDictionary<int, Country.PopulationPipe> countryTransferPipes = new Dictionary<int, Country.PopulationPipe>();

	public int DiseaseTurn
	{
		get
		{
			return diseaseTurn;
		}
		set
		{
			int num = value - diseaseTurn;
			diseaseTurn += num;
			_dt2 += num;
		}
	}

	public abstract void StartSimulation();

	public abstract void DoGameUpdate(int turn);

	public abstract void UseActiveAbility(EAbilityType abilityType, Disease disease, IList<Vector3> positions, IList<Country> targetCountries, int presetInt = -1);

	public abstract Disease CreateDisease();

	public abstract Country CreateCountry();

	public static World Initialise(World world, Scenario scenario, string countryText, string routeText, string countryOrderText)
	{
		if (scenario != null && !string.IsNullOrEmpty(scenario.countryData))
		{
			countryText = scenario.countryData;
		}
		if (scenario != null && !string.IsNullOrEmpty(scenario.routeData))
		{
			routeText = scenario.routeData;
		}
		instance = world;
		DataImporter.ImportWorld(world, countryText, routeText, countryOrderText);
		world.isSpeedRun = false;
		world.scenarioEventRestriction = false;
		world.scenarioScoreMultiplier = 1f;
		world.isScenario = false;
		world.trackedHordes.Clear();
		world.eventManager = new GameEventManager();
		UnityEngine.Debug.Log("EVENT MANAGER CREATED");
		world.governmentActionManager = new GovernmentActionManager();
		world.totalPopulation = 0L;
		world.apeTotalPopulation = 0L;
		foreach (Country country in world.countries)
		{
			country.Initialise();
			world.totalPopulation += country.originalPopulation;
			world.apeTotalPopulation += country.apeOriginalPopulation;
		}
		if (world.totalPopulation < 1)
		{
			world.totalPopulation = 1L;
		}
		Vehicle.ResetCounter();
		BonusIcon.ResetCounter();
		world.testWinGame = false;
		if ((bool)MiniMapController.instance)
		{
			MiniMapController.instance.Initialise();
		}
		return world;
	}

	public virtual void Clear()
	{
		countries.Clear();
		eventTurn = 0;
		DiseaseTurn = 0;
		totalPopulation = 1L;
		testWinGame = false;
		winner = null;
		gameWon = false;
		gameEnded = false;
		turnsUntilGameEnd = 0;
		dynamicNewsSeen.Clear();
		diseases.Clear();
		news.Clear();
		popupMessages.Clear();
		vehicles.Clear();
		bonusIcons.Clear();
		createdForts.Clear();
		destroyedForts.Clear();
		fortCountries.Clear();
		firedEvents.Clear();
		nexusCountries.Clear();
		trackedHordes.Clear();
		updatedLabs.Clear();
		updatedCastles.Clear();
		updatedCoopLabs.Clear();
		countryTransferPipes.Clear();
	}

	public void LoadDynamicNews(string newsData)
	{
		dynamicNews = DataImporter.ImportDynamicNews(newsData);
	}

	public void LoadEvents(string eventData = null, GameEvent.EEventDiseaseType eventType = GameEvent.EEventDiseaseType.STANDARD, bool allowAchievements = false, string categories = null)
	{
		eventManager.LoadEvents(eventData, eventType, allowAchievements, categories);
	}

	public void LoadEvents(byte[] eventData, GameEvent.EEventDiseaseType eventType, bool allowAchievements, string categories = null)
	{
		eventManager.LoadEvents(eventData, eventType, allowAchievements, categories);
	}

	public void LoadGovernmentActions(string actionData, GovernmentAction.EActionDiseaseType actionType)
	{
		governmentActionManager.LoadActions(actionData, actionType);
	}

	public virtual void SetNexus(Disease forDisease, Country forCountry)
	{
		forDisease.SetNexus(forCountry);
		nexusCountries.Add(forCountry);
		LocalDisease localDisease = forDisease.GetLocalDisease(forCountry);
		if (localDisease.allInfected < 1)
		{
			UnityEngine.Debug.Log("INITIAL TRANSFER OF POP: " + forDisease.name + " in " + forCountry.name);
			if (forDisease.diseaseType == Disease.EDiseaseType.VAMPIRE)
			{
				forDisease.nexus.TransferPopulation(1.0, Country.EPopulationType.HEALTHY, forDisease, Country.EPopulationType.DEAD, 0.0);
			}
			else
			{
				forDisease.nexus.TransferPopulation(1.0, Country.EPopulationType.HEALTHY, forDisease, Country.EPopulationType.INFECTED, 0.0);
			}
		}
		if (forDisease.HasCheat(Disease.ECheatType.TURBO))
		{
			forDisease.nexus.TransferPopulation(forDisease.nexus.totalHealthy, Country.EPopulationType.HEALTHY, forDisease, Country.EPopulationType.INFECTED, 0.0);
		}
	}

	public void SetSecondNexus(Disease forDisease, Country forCountry)
	{
		forDisease.secondNexus = forCountry;
		LocalDisease localDisease = forDisease.GetLocalDisease(forCountry);
		if (localDisease.allInfected < 1)
		{
			UnityEngine.Debug.Log("INITIAL TRANSFER OF POP: " + forDisease.name + " in " + forCountry.name);
			forDisease.secondNexus.TransferPopulation(1.0, Country.EPopulationType.HEALTHY, forDisease, Country.EPopulationType.INFECTED, 0.0);
		}
		if (forDisease.HasCheat(Disease.ECheatType.TURBO))
		{
			forDisease.secondNexus.TransferPopulation(forDisease.secondNexus.totalHealthy, Country.EPopulationType.HEALTHY, forDisease, Country.EPopulationType.INFECTED, 0.0);
		}
	}

	public virtual void CheckAndUpdateNexus(Disease forDisease, Country forCountry)
	{
	}

	public Disease GetDisease(int id)
	{
		if (id < 0 || id >= diseases.Count)
		{
			UnityEngine.Debug.Log("Invalid disease access");
			return null;
		}
		return diseases[id];
	}

	public void EventUpdate()
	{
		DoEventUpdate(eventTurn + 1);
	}

	public void DoEventUpdate(int turn)
	{
		eventTurn = turn;
		for (int i = 0; i < diseases.Count; i++)
		{
			eventManager.Evaluate(this, diseases[(i + eventTurn) % diseases.Count]);
		}
	}

	public void GameUpdate()
	{
		DoGameUpdate(++DiseaseTurn);
	}

	public void CheckGovernmentActions(Country forCountry)
	{
		governmentActionManager.CheckGovernmentActions(forCountry);
	}

	internal void SetDiseaseTurn(int toTurn)
	{
		diseaseTurn = toTurn;
	}

	internal bool CheckDiseaseTurn()
	{
		return diseaseTurn == _dt2;
	}

	public void AddDisease(Disease disease)
	{
		disease.id = diseases.Count;
		disease.isSpeedRun = isSpeedRun;
		disease.Initialise();
		diseases.Add(disease);
	}

	public void AddCountry(Country country)
	{
		country.Initialise();
		country.countryNumber = countries.Count;
		countries.Add(country);
	}

	public Country GetCountry(string id)
	{
		return countries.Find((Country a) => a.id == id);
	}

	public Country GetCountry(int number)
	{
		return countries[number];
	}

	public void ShowGameEndMessage(Disease disease)
	{
		AddNewsItem(new IGame.NewsItem(disease.endMessageTitle, disease, null, 3));
		popupMessages.Add(new PopupMessage(disease.endMessageImage, disease.endMessageTitle, CGameManager.GetDisplayDate(), disease.endMessageText, disease));
	}

	public void AddNewsItem(IGame.NewsItem newsItem)
	{
		newsItem.turn = DiseaseTurn;
		news.Add(newsItem);
	}

	public List<IGame.NewsItem> GetNewsItems()
	{
		return news;
	}

	public void ClearNewsItems()
	{
		news.Clear();
	}

	public void AddVehicle(Vehicle vehicle)
	{
		vehicles.Add(vehicle);
	}

	public List<Vehicle> GetVehicles()
	{
		return vehicles;
	}

	public void ClearVehicles()
	{
		vehicles.Clear();
	}

	public Vehicle GetHordeFromCountry(Country country)
	{
		for (int i = 0; i < instance.trackedHordes.Count; i++)
		{
			Vehicle vehicle = instance.trackedHordes[i];
			if (vehicle.currentCountry == country)
			{
				return vehicle;
			}
		}
		return null;
	}

	public Vehicle GetHordeToCountry(Country country)
	{
		for (int i = 0; i < instance.trackedHordes.Count; i++)
		{
			Vehicle vehicle = instance.trackedHordes[i];
			if (vehicle.destination == country)
			{
				return vehicle;
			}
		}
		return null;
	}

	public void TrackHorde(Vehicle vehicle)
	{
		if (vehicle.type == Vehicle.EVehicleType.ZombieHorde)
		{
			trackedHordes.Add(vehicle);
		}
		else
		{
			UnityEngine.Debug.LogWarning("Unable to track vehicle : " + vehicle.type);
		}
	}

	public void TrackLabPlane(Vehicle vehicle)
	{
		if (vehicle.type == Vehicle.EVehicleType.Airplane && vehicle.subType == Vehicle.EVehicleSubType.ApeLabPlane)
		{
			trackedLabPlanes.Add(vehicle);
		}
		else
		{
			UnityEngine.Debug.LogWarning("Unable to track plane vehicle : " + vehicle.type);
		}
	}

	public void VehicleArrived(Vehicle vehicle, int presetInt = -1)
	{
		if (!CGameManager.game.IsReplayActive && vehicle.subType != Vehicle.EVehicleSubType.MiniFort)
		{
			CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.VEHICLE_ARRIVED, DiseaseTurn, eventTurn, null, vehicle.id);
		}
		vehicle.destination.VehicleArrived(vehicle, presetInt);
		vehicle.Destroy();
		trackedHordes.Remove(vehicle);
		trackedLabPlanes.Remove(vehicle);
	}

	public void DroneStartCircling(Vehicle v)
	{
		if (!CGameManager.game.IsReplayActive)
		{
			CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.DRONE_CIRCLE, instance.DiseaseTurn, instance.eventTurn, v.actingDisease, v.id);
		}
		v.subType = Vehicle.EVehicleSubType.TargetingDrone_Circular;
	}

	public void DroneDestroyed(Vehicle v)
	{
		if (!CGameManager.game.IsReplayActive)
		{
			CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.DRONE_DESTROYED, instance.DiseaseTurn, instance.eventTurn, v.actingDisease, v.id);
		}
		UnityEngine.Debug.Log("DRONE DESTROYED IN: " + v.destination.id);
		LocalDisease localDisease = v.actingDisease.GetLocalDisease(v.destination);
		localDisease.consumeFlag = 0;
		localDisease.localVampireActivity += 15f;
	}

	public void VehicleDisappeared(Vehicle vehicle)
	{
		vehicle.Destroy();
		trackedHordes.Remove(vehicle);
	}

	public virtual void AddBonusIcon(BonusIcon bonusIcon)
	{
		bonusIcon.bornTurn = DiseaseTurn;
		bonusIcons.Add(bonusIcon);
	}

	public List<BonusIcon> GetBonusIcons()
	{
		return bonusIcons;
	}

	public void ClearBonusIcons()
	{
		bonusIcons.Clear();
	}

	public bool ClickBonusIcon(BonusIcon bonusIcon, Disease clicker)
	{
		if (clicker != bonusIcon.disease)
		{
			if (CGameManager.IsCoopMPGame)
			{
				bonusIcon.disease.OnBonusIconClicked(bonusIcon);
				return true;
			}
			if (clicker.CanSteal(bonusIcon))
			{
				UnityEngine.Debug.Log("Bonus icon: " + bonusIcon.id + " stolen by: " + clicker.id);
				clicker.StealBonusIcon(bonusIcon);
				return true;
			}
			UnityEngine.Debug.Log("Bonus icon: " + bonusIcon.id + " clicked by: " + clicker.id + " - owner: " + ((bonusIcon.disease != null) ? bonusIcon.disease.id.ToString() : "null") + " clicker: " + ((clicker != null) ? clicker.id.ToString() : "null") + " but unable to steal");
			return false;
		}
		clicker.OnBonusIconClicked(bonusIcon);
		return true;
	}

	public void HideBonusIcon(BonusIcon bonusIcon)
	{
		bonusIcon.disease.OnBonusIconHidden(bonusIcon);
	}

	public void AddNeuraxBubble(Country inCountry, Disease disease)
	{
		AddBonusIcon(new BonusIcon(disease, inCountry, BonusIcon.EBonusIconType.NEURAX));
	}

	public void AddAchievement(EAchievement achievement)
	{
		if (CGameManager.game == null || CGameManager.gameType != IGame.GameType.Tutorial || TutorialSystem.IsModuleSectionComplete("Free Play"))
		{
			achievements.Add(achievement);
		}
	}

	public void ClearAchievements()
	{
		achievements.Clear();
	}

	public void UpdateApeLab(Country country)
	{
		updatedLabs.Add(country);
	}

	public void UpdateCoopLab(Country country)
	{
		updatedCoopLabs.Add(country);
	}

	public void UpdateCastle(LocalDisease ld)
	{
		updatedCastles.Add(ld);
	}

	public void ClearApeLabs()
	{
		updatedLabs.Clear();
	}

	public void ClearCoopLabs()
	{
		updatedCoopLabs.Clear();
	}

	public void ClearCastles()
	{
		updatedCastles.Clear();
	}

	public List<Country> GetUpdatedLabs()
	{
		return updatedLabs;
	}

	public List<Country> GetUpdatedCoopLabs()
	{
		return updatedCoopLabs;
	}

	public List<LocalDisease> GetUpdatedCastles()
	{
		return updatedCastles;
	}

	public void UpdateApeColony(Country country)
	{
		updatedColonies.Add(country);
	}

	public void ClearApeColonies()
	{
		updatedColonies.Clear();
	}

	public List<Country> GetUpdatedColonies()
	{
		return updatedColonies;
	}

	public void AddFort(Country country)
	{
		fortCountries.Add(country);
		createdForts.Add(country);
	}

	public void UpdateDestroyedForts()
	{
		List<Country> list = new List<Country>();
		for (int i = 0; i < fortCountries.Count; i++)
		{
			if (fortCountries[i].fortState == EFortState.FORT_DESTROYED)
			{
				list.Add(fortCountries[i]);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			fortCountries.Remove(list[j]);
			destroyedForts.Add(list[j]);
		}
	}

	public Country[] GetCreatedForts()
	{
		return createdForts.ToArray();
	}

	public Country[] GetDestroyedForts()
	{
		return destroyedForts.ToArray();
	}

	public void ClearForts()
	{
		createdForts.Clear();
		destroyedForts.Clear();
	}

	public long GetTotalDead()
	{
		long num = 0L;
		for (int i = 0; i < diseases.Count; i++)
		{
			num += diseases[i].GetCurrentTotalKilled();
		}
		return num;
	}

	public long GetTotalInfected()
	{
		long num = 0L;
		for (int i = 0; i < diseases.Count; i++)
		{
			num += diseases[i].GetCurrentTotalControlledInfected();
		}
		return num;
	}

	public long GetTotalHealthy()
	{
		long num = 0L;
		for (int i = 0; i < countries.Count; i++)
		{
			num += countries[i].totalHealthy;
		}
		return num;
	}

	public void HordeKilled(Vehicle horde)
	{
		if (horde.currentCountry == null && horde.lastHordeCountry != null)
		{
			for (int i = 0; i < horde.apes.Length; i++)
			{
				long num = horde.apes[i];
				if (num > 0)
				{
					Disease disease = GetDisease(i);
					if (num > disease.apeHordeStash)
					{
						num = disease.apeHordeStash;
					}
					horde.lastHordeCountry.TransferPopulation(num, Country.EPopulationType.NONE, disease, Country.EPopulationType.APE_DEAD, 0.0);
					disease.apeHordeStash -= num;
				}
			}
		}
		VehicleDisappeared(horde);
	}

	public void ResetDroneData(Vehicle droneVehicle)
	{
		Disease actingDisease = droneVehicle.actingDisease;
		actingDisease.daysSinceGlobalDrone = 0;
		actingDisease.droneThreshold = (int)((float)actingDisease.droneThreshold * 1.04f);
	}

	public void ChangeApeHordeCountry(Vehicle apeHorde, Country from, Country to)
	{
		if (from == apeHorde.currentCountry && from != null)
		{
			from.apeHordeMoving = false;
		}
		if (apeHorde.apes == null)
		{
			UnityEngine.Debug.LogError("HORDE CHANGING COUNTRY WITH NO APES! ID " + apeHorde.id);
			return;
		}
		for (int i = 0; i < apeHorde.apes.Length; i++)
		{
			long num = apeHorde.apes[i];
			if (num > 0)
			{
				float num2 = apeHorde.apesEnteringDead[i];
				float num3 = apeHorde.apesHordeRatio[i];
				long num4 = apeHorde.apesStashed[i];
				Disease disease = GetDisease(i);
				if (from != null && to == null)
				{
					LocalDisease localDisease = from.GetLocalDisease(disease);
					num = (long)((float)num - Mathf.Max(0f, (float)localDisease.apeDeadPopulation - num2) * num3);
					num4 = num;
					num4 = (long)((double)num4 - from.TransferPopulation(num4, Country.EPopulationType.APE_INFECTED, disease, Country.EPopulationType.NONE, 0.0));
					disease.apeHordeStash += num4;
				}
				else if (from == null && to != null)
				{
					to.TransferPopulation(num4, Country.EPopulationType.NONE, disease, Country.EPopulationType.APE_INFECTED, 0.0);
					LocalDisease localDisease2 = to.GetLocalDisease(disease);
					num2 = localDisease2.apeDeadPopulation;
					disease.apeHordeStash -= num4;
					num4 = 0L;
				}
				else if (from != null && to != null)
				{
					LocalDisease localDisease3 = from.GetLocalDisease(disease);
					num = (long)((float)num - Mathf.Max(0f, (float)localDisease3.apeDeadPopulation - num2) * num3);
					long num5 = num;
					num5 = (long)((double)num5 - from.TransferPopulation(num5, Country.EPopulationType.APE_INFECTED, disease, Country.EPopulationType.NONE, 0.0));
					to.TransferPopulation(num5, Country.EPopulationType.NONE, disease, Country.EPopulationType.APE_INFECTED, 0.0);
					LocalDisease localDisease4 = to.GetLocalDisease(disease);
					num2 = localDisease4.apeDeadPopulation;
				}
				apeHorde.apesHordeRatio[i] = num3;
				apeHorde.apesEnteringDead[i] = num2;
				apeHorde.apes[i] = num;
				apeHorde.apesStashed[i] = num4;
			}
		}
	}

	public void EvolveRandomTech(Disease disease, string[] randomTech, Country country)
	{
		Technology technology = disease.EvolveRandomTech(randomTech);
		if (technology == null)
		{
			return;
		}
		disease.mutatedThisTurn = true;
		StringParameter stringParameter = new StringParameter("disease.name");
		string name = technology.name;
		StringParameter stringParameter2 = new StringParameter(null, name);
		string text = $"%s has mutated and developed the %s {technology.gridType} without using DNA points";
		ParameterisedString message = new ParameterisedString(text, stringParameter, stringParameter2);
		ParameterisedString title = new ParameterisedString($"%s {technology.gridType} mutated", stringParameter2);
		if (!CGameManager.IsMultiplayerGame)
		{
			string icon = "popup_disease";
			if (disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
			{
				icon = "vamp_shadow_plague";
			}
			popupMessages.Add(new PopupMessage(icon, title, CGameManager.GetDisplayDate(), message, disease, country));
		}
		else if (disease == CNetworkManager.network.LocalPlayerInfo.disease)
		{
			popupMessages.Add(new PopupMessage("Mp_popup_disease", title, CGameManager.GetDisplayDate(), message, disease, country));
		}
	}

	public void DeEvolveRandomTech(Disease disease)
	{
		Technology technology = disease.DeEvolveRandomTech(null);
		if (technology != null)
		{
			disease.mutatedThisTurn = true;
			StringParameter stringParameter = new StringParameter("disease.name");
			string name = technology.name;
			StringParameter stringParameter2 = new StringParameter(null, name);
			string text = "MP_Mutation_Devolve_" + technology.gridType.ToString() + "_Title";
			string text2 = "MP_Mutation_Devolve_" + technology.gridType.ToString() + "_Text";
			ParameterisedString title = new ParameterisedString(text, stringParameter2);
			ParameterisedString message = new ParameterisedString(text2, stringParameter, stringParameter2);
			if (disease == CNetworkManager.network.LocalPlayerInfo.disease)
			{
				popupMessages.Add(new PopupMessage("Mp_popup_disease", title, CGameManager.GetDisplayDate(), message, disease, null, PopupMessage.PopupType.Warning));
			}
		}
	}
}
