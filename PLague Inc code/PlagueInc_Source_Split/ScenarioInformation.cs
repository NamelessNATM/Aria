// Extracted from Monolith
public class ScenarioInformation
{
	public string filePath;

	public string fileName;

	public string scenIdentifier;

	public string id;

	public string scenTitle;

	public string scenDescription;

	public string scenIcon;

	[CompareIgnore]
	public string scenCreatedDate;

	[CompareIgnore]
	public string scenEditedDate;

	[CompareIgnore]
	public long scenStartDate = -1L;

	public string scenAuthorName;

	public Texture2D customScenIcon;

	public string scenVersion;

	public string scenLinkTitle;

	public string scenLink;

	public string scenPlagueType;

	public string scenDifficulty;

	public string scenName;

	public string scenCheats = "1";

	public string scenGenes = "0";

	public string scenNexus = string.Empty;

	public long scenNexusPopInfected;

	public long scenNexusPopDead;

	public long scenNexusPopZombie;

	public bool scenAutoLoad;

	public bool scenFree;

	public string scenInitPopup1Title;

	public string scenInitPopup1Text;

	public string scenInitPopup2Title;

	public string scenInitPopup2Text;

	public bool scenEventRestriction;

	public float scenScoreMultiplier;

	public string scenGameWinTech;

	public string scenEndMessageImage;

	public string scenEndMessageTitle;

	public string scenEndMessageText;

	public string scenEndGameTagline;

	public bool isMine;

	public string scenMainLanguage;

	public string scenDefaultLanguage;

	public string scenDefaultEvents;

	public string scenEndGameScreenTitlePc;

	public string scenPublicEmail;

	public string scenPrivateEmail;

	public HashSet<Disease.EDiseaseType> GetDiseaseTypes()
	{
		string[] array = scenPlagueType.Split(',');
		HashSet<Disease.EDiseaseType> hashSet = new HashSet<Disease.EDiseaseType>();
		string[] array2 = array;
		foreach (string value in array2)
		{
			if (!string.IsNullOrEmpty(value))
			{
				hashSet.Add((Disease.EDiseaseType)(int)Enum.Parse(typeof(Disease.EDiseaseType), value));
			}
		}
		return hashSet;
	}

	public static ScenarioInformation Instantiate(ScenarioInformation scenarioInfo)
	{
		if (scenarioInfo == null)
		{
			return null;
		}
		ScenarioInformation scenarioInformation = new ScenarioInformation();
		FieldInfo[] fields = typeof(ScenarioInformation).GetFields(BindingFlags.Instance | BindingFlags.Public);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			fieldInfo.SetValue(scenarioInformation, fieldInfo.GetValue(scenarioInfo));
		}
		return scenarioInformation;
	}

	public static bool Equals(ScenarioInformation infoA, ScenarioInformation infoB)
	{
		if (infoA == null || infoB == null)
		{
			return false;
		}
		FieldInfo[] fields = typeof(ScenarioInformation).GetFields(BindingFlags.Instance | BindingFlags.Public);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (!Attribute.IsDefined(fieldInfo, typeof(CompareIgnoreAttribute)))
			{
				object value = fieldInfo.GetValue(infoA);
				object value2 = fieldInfo.GetValue(infoB);
				bool flag = value == value2 || (value != null && value.Equals(value2));
				UnityEngine.Debug.Log(string.Concat("--- ", fieldInfo.Name, " infoA: ", value, " infoB: ", value2, " compare: ", flag));
				if (!flag)
				{
					return false;
				}
			}
		}
		return true;
	}
}
public abstract class LocalDisease
{
	public float customLocalVariable1;

	public float customLocalVariable2;

	public float customLocalVariable3;

	public float customLocalVariable4;

	public float customLocalVariable5;

	public float customLocalVariable6;

	[NonSerialized]
	public Disease disease;

	private Country _country;

	public bool applyDotLimiter = true;

	public bool infectBonusShown;

	public bool deadBonusShown;

	public bool hasApeColonyBubble;

	public bool hasDrone;

	public Vector3? castlePosition;

	[NonSerialized]
	public HashSet<string> actionsTaken = new HashSet<string>();

	private PathFindingDijkstra pathFinder;

	public abstract int diseaseID { get; set; }

	public abstract int countryNumber { get; set; }

	public abstract long killedPopulation { get; set; }

	public abstract long _controlledInfected { get; set; }

	public long zombiePopulation
	{
		get
		{
			return zombie;
		}
		set
		{
			zombie = value;
		}
	}

	public abstract long zombie { get; set; }

	public abstract long uncontrolledInfected { get; set; }

	public abstract long prevKilled { get; set; }

	public abstract long prevInfected { get; set; }

	public abstract long prevZombie { get; set; }

	public abstract long prevInfectedApes { get; set; }

	public abstract float localPriority { get; set; }

	public abstract float localBonusPriority { get; set; }

	public abstract float localCureResearch { get; set; }

	public abstract float cureResearchAllocation { get; set; }

	public abstract float localPriorityCounter { get; set; }

	public abstract float localInfectiousness { get; set; }

	public abstract float localSeverity { get; set; }

	public abstract float localLethality { get; set; }

	public abstract float localCorpseTransmission { get; set; }

	public abstract float localInfectedPercent { get; set; }

	public abstract float deadPercent { get; set; }

	public abstract float infectedPercent { get; set; }

	public abstract float zombiePercent { get; set; }

	public abstract float infectedPopulationOverride { get; set; }

	public abstract float deadPopulationOverride { get; set; }

	public abstract float maxDeadChangePerTurn { get; set; }

	public abstract float H2I { get; set; }

	public abstract float I2D { get; set; }

	public abstract float D2Z { get; set; }

	public abstract float I2Z { get; set; }

	public abstract float H2Z { get; set; }

	public abstract float H2D { get; set; }

	public abstract float Z2D { get; set; }

	public abstract float D2ZOverride { get; set; }

	public abstract float I2ZOverride { get; set; }

	public abstract float H2ZOverride { get; set; }

	public abstract float H2DOverride { get; set; }

	public abstract float Z2DOverride { get; set; }

	public abstract float cureRollout { get; set; }

	public abstract float borderStatusValue { get; set; }

	public abstract int turnsSinceBluePlane { get; set; }

	public bool isSuperCure
	{
		get
		{
			return isSuperCureCountry;
		}
		set
		{
			isSuperCureCountry = value;
		}
	}

	public abstract bool isSuperCureCountry { get; set; }

	public abstract bool isNexus { get; set; }

	public abstract int zombieInactivityCounter { get; set; }

	public float localZCombatStrength
	{
		get
		{
			return localZombieCombatStrength;
		}
		set
		{
			localZombieCombatStrength = value;
		}
	}

	public abstract float localZombieCombatStrength { get; set; }

	public float localZCombatStrengthMax
	{
		get
		{
			return localZombieCombatStrengthMax;
		}
		set
		{
			localZombieCombatStrengthMax = value;
		}
	}

	public abstract float localZombieCombatStrengthMax { get; set; }

	public float localZDecayMultiplier
	{
		get
		{
			return localZombieDecayMultiplier;
		}
		set
		{
			localZombieDecayMultiplier = value;
		}
	}

	public abstract float localZombieDecayMultiplier { get; set; }

	public float localZDecayOverride
	{
		get
		{
			return localZombieDecayOverride;
		}
		set
		{
			localZombieDecayOverride = value;
		}
	}

	public abstract float localZombieDecayOverride { get; set; }

	public abstract float maxDecayChangePerTurn { get; set; }

	public abstract long originalPopulation { get; set; }

	public abstract long uninfectedPopulation { get; set; }

	public abstract int flaskBroken { get; set; }

	public abstract int flaskResearched { get; set; }

	public abstract int flaskEmpty { get; set; }

	public abstract float I2DAdditional { get; set; }

	public abstract long apeHealthyPopulation { get; set; }

	public abstract long apeDeadPopulation { get; set; }

	public abstract long apeInfectedPopulation { get; set; }

	public abstract float healthyImmunePercent { get; set; }

	public abstract float healthySusceptiblePercent { get; set; }

	public abstract float apeTotalAlivePopulation { get; set; }

	public abstract float apeH2I { get; set; }

	public abstract float apeI2D { get; set; }

	public abstract float apeH2D { get; set; }

	public abstract float apePercCaptivity { get; set; }

	public abstract float apeHealthyPercent { get; set; }

	public abstract float apeInfectedPercent { get; set; }

	public abstract float apeDeadPercent { get; set; }

	public abstract float immuneH2D { get; set; }

	public abstract float susceptibleH2D { get; set; }

	public abstract float apePriorityLevelLocal { get; set; }

	public abstract float apePriorityLevelLocalRaw { get; set; }

	public abstract float apeActivityLevel { get; set; }

	public abstract int apeStatusRampage { get; set; }

	public abstract int daysSinceLocalDrone { get; set; }

	public abstract int apeHiddenCounter { get; set; }

	public abstract int apeRampageCounter { get; set; }

	public abstract int apeFirstInfectionEffectDone { get; set; }

	public abstract float apeSuitability { get; set; }

	public abstract int masterLabFlag { get; set; }

	public abstract int apeRampageMission { get; set; }

	public abstract float localApeInfectiousness { get; set; }

	public abstract float localApeLethality { get; set; }

	public abstract float apePopMod { get; set; }

	public abstract float apeInfectionRate { get; set; }

	public abstract float humanStrength { get; set; }

	public abstract float localApeStrength { get; set; }

	public abstract float apeActivityImpact { get; set; }

	public abstract int apeColonyBubbleCounter { get; set; }

	public abstract int droneAttackSuccessFlag { get; set; }

	public abstract float localDroneCounter { get; set; }

	public virtual float vampireUnderAttackFlag { get; set; }

	public virtual float vampirePresenceCounter { get; set; }

	public virtual ECastleState castleState { get; set; }

	public virtual float fortDestroyedCounter { get; set; }

	public virtual float fortResearchDays { get; set; }

	public virtual float fortRebuildDelay { get; set; }

	public virtual bool vampireSpawn { get; set; }

	public virtual float fortHealth { get; set; }

	public virtual float fortHealthMax { get; set; }

	public virtual int consumeFlag { get; set; }

	public virtual int lastConsumeTurn { get; set; }

	public virtual int castleBubbleCounter { get; set; }

	public virtual float localVampireActivity { get; set; }

	public virtual int vampireObituaryCount { get; set; }

	public virtual int numberDeadVampires { get; set; }

	public virtual int castleObituaryCount { get; set; }

	public virtual int vampireBirthCount { get; set; }

	public virtual int fortAttackFailedFlag { get; set; }

	public virtual int droneTargetFlag { get; set; }

	public virtual int daysTillActive { get; set; }

	public virtual float vampireHealthDamage { get; set; }

	public virtual float H2DAdditional { get; set; }

	public virtual bool peopleAttackVampire { get; set; }

	public virtual bool castleBubbleShowing { get; set; }

	public Country country
	{
		get
		{
			return _country;
		}
		set
		{
			_country = value;
			if (_country != null)
			{
				countryNumber = _country.countryNumber;
				originalPopulation = _country.originalPopulation;
				uninfectedPopulation = country.originalPopulation - (allInfected + country.totalZombie + country.totalDead);
			}
			else
			{
				countryNumber = -1;
			}
		}
	}

	public virtual float healthyPercent => country.healthyPercent;

	public virtual long healthyPopulation => country.healthyPopulation;

	public ECastleState ChangeCastleState
	{
		set
		{
			ChangeCastleStateF(value, force: true);
		}
	}

	public long infectedPopulation => allInfected;

	public long allInfected => controlledInfected + uncontrolledInfected;

	public long controlledInfected
	{
		get
		{
			return _controlledInfected;
		}
		set
		{
			if (_controlledInfected >= 0 && value < 0)
			{
				_controlledInfected = 0L;
			}
			else
			{
				_controlledInfected = value;
			}
		}
	}

	public long uninfected => country.originalPopulation - (allInfected + country.totalZombie + country.totalDead);

	public bool HasCastle => castleState == ECastleState.CASTLE_ALIVE;

	public bool TeleportToSafety
	{
		set
		{
			disease.migrationCounter++;
			Country country = World.instance.GetCountry("greenland");
			RandomPicker<Country> randomPicker = new RandomPicker<Country>();
			if (country != null && country.totalInfected + country.deadPopulation < 1)
			{
				randomPicker.Add(country, 1f);
			}
			country = World.instance.GetCountry("new_zealand");
			if (country != null && country.totalInfected + country.deadPopulation < 1)
			{
				randomPicker.Add(country, 0.7f);
			}
			country = World.instance.GetCountry("madagascar");
			if (country != null && country.totalInfected + country.deadPopulation < 1)
			{
				randomPicker.Add(country, 0.5f);
			}
			country = World.instance.GetCountry("caribbean");
			if (country != null && country.totalInfected + country.deadPopulation < 1)
			{
				randomPicker.Add(country, 0.5f);
			}
			country = randomPicker.Pick();
			if (country == null)
			{
				disease.migrationCounter = -1;
				return;
			}
			long num = (long)((float)this.country.originalPopulation * 0.99f);
			if (disease.difficulty > 1)
			{
				this.country.basePopulationDensity = 0.25f;
			}
			else
			{
				this.country.basePopulationDensity = 0.5f;
			}
			this.country.govLocalInfectiousness -= 8 + 2 * disease.difficulty;
			this.country.govPublicOrder -= 0.3f;
			country.basePopulationDensity = 1.5f;
			this.country.TransferPopulation(num, country, Country.EPopulationType.HEALTHY, disease);
			ParameterisedString title = new ParameterisedString("Mass teleportation from %s", "country.0.name");
			ParameterisedString parameterisedString = null;
			parameterisedString = ((disease.migrationCounter == 1) ? new ParameterisedString("Large numbers of people in %s are worried about %s, and have managed to successfully teleport to %s! %s is almost empty, which will slow disease spread", "country.0.name", "disease.0.name", "country.1.name", "country.0.name") : ((disease.migrationCounter == 2) ? new ParameterisedString("Large numbers of people from %s have decided to teleport to %s to make sure they escape %s. The few that remain in %s are unlikely to come into contact with each other, significantly decreasing infectivity", "country.0.name", "country.1.name", "disease.0.name", "country.0.name") : ((disease.migrationCounter == 3) ? new ParameterisedString("Millions of people in %s have charged through the portal and teleported to %s. Those that didn't make it in time decide to move to remote locations within %s", "country.0.name", "country.1.name", "country.0.name") : ((disease.migrationCounter != 4) ? new ParameterisedString("Millions of people have gone through the portal in %s and teleported to %s. Will it still be safe in %s with so many people there?", "country.0.name", "country.1.name", "country.1.name") : new ParameterisedString("Millions of people in %s have teleported to %s. It must be getting quite crowded in %s now...", "country.0.name", "country.1.name", "country.1.name")))));
			ParameterisedString n = new ParameterisedString("Mass teleportation from %s to %s", "country.0.name", "country.1.name");
			World.instance.popupMessages.Add(new PopupMessage("scenario_teleportation", title, CGameManager.GetDisplayDate(), parameterisedString, new Disease[1] { disease }, new Country[2] { this.country, country }));
			World.instance.AddNewsItem(new IGame.NewsItem(n, new Disease[1] { disease }, new Country[2] { this.country, country }, 3));
		}
	}

	public abstract void GameUpdate();

	public abstract float GetPublicOrderEffect();

	public void ChangeCastleStateF(ECastleState state, bool force = false)
	{
		if (castleState != state || force)
		{
			castleState = state;
			World.instance.UpdateCastle(this);
			if (state == ECastleState.CASTLE_DESTROYED)
			{
				castleObituaryCount++;
				disease.castleNumber--;
			}
		}
	}

	public void CreateDrone()
	{
		Vehicle vehicle = Vehicle.Create();
		vehicle.type = Vehicle.EVehicleType.Drone;
		vehicle.subType = Vehicle.EVehicleSubType.Normal;
		vehicle.actingDisease = disease;
		vehicle.SetRoute(country, country);
		vehicle.droneAttackTimer = (float)(15 + ModelUtils.IntRand(5, 10)) * (1f + disease.apeSurvival * 3f);
		if (country.hasApeColony && ModelUtils.FloatRand(0.05f, 1.2f) > disease.apeSurvival * apeInfectedPercent)
		{
			vehicle.sourcePosition = country.apeColonyPosition;
			vehicle.currentPosition = vehicle.sourcePosition;
			disease.daysSinceGlobalDrone = 0;
			vehicle.circleRadius = 20f;
		}
		else if (country.apeHordeMoving)
		{
			Vehicle hordeFromCountry = World.instance.GetHordeFromCountry(country);
			if (hordeFromCountry != null && hordeFromCountry.sourcePosition.HasValue)
			{
				vehicle.sourcePosition = hordeFromCountry.sourcePosition.Value;
				vehicle.currentPosition = vehicle.sourcePosition;
			}
			disease.daysSinceGlobalDrone = 0;
			vehicle.circleRadius = 23f;
		}
		else
		{
			disease.daysSinceGlobalDrone = (int)Mathf.Min(30f, (float)disease.daysSinceGlobalDrone * 0.4f);
			vehicle.circleRadius = 24f;
		}
		World.instance.AddVehicle(vehicle);
		daysSinceLocalDrone = 0;
		localDroneCounter = 0f;
		droneAttackSuccessFlag = 1;
		foreach (Country country in World.instance.countries)
		{
			country.GetLocalDisease(disease).localDroneCounter *= 0.5f;
		}
		hasDrone = true;
	}

	public long GetReanimateValue()
	{
		return (long)((float)country.deadPopulation * disease.reanimateSize);
	}

	public long Reanimate()
	{
		long num = (long)((float)country.deadPopulation * disease.reanimateSize);
		country.TransferPopulation(num, Country.EPopulationType.DEAD, disease, Country.EPopulationType.ZOMBIE, 0.0);
		localZombieDecayMultiplier = 1f;
		localZombieCombatStrength += disease.reanimateZombieCombatStrengthMod;
		zombieInactivityCounter = 0;
		if (num > (long)((double)country.healthyPopulation * 5E-05))
		{
			country.battleVictoryCount /= 1.5f;
			country.localHumanCombatStrength = Mathf.Max(0f, country.localHumanCombatStrength / 1.3f);
		}
		else
		{
			country.battleVictoryCount /= 1.1f;
			country.localHumanCombatStrength = Mathf.Max(0f, country.localHumanCombatStrength / 1.1f);
		}
		return num;
	}

	public void UseApeRampage()
	{
		apeRampageCounter = 0;
		apeStatusRampage = 1;
		if (country.hasApeLab)
		{
			apeRampageMission = 1;
		}
		else if (apeHealthyPopulation > 0)
		{
			apeRampageMission = 2;
		}
		else if (country.currentPopulation > 0)
		{
			apeRampageMission = 3;
		}
	}

	public void SpawnApeColonyBubble()
	{
		if (!hasApeColonyBubble)
		{
			World.instance.AddBonusIcon(new BonusIcon(disease, country, BonusIcon.EBonusIconType.APE_COLONY));
			hasApeColonyBubble = true;
		}
	}

	public virtual void ClickCastleBubble(BonusIcon b)
	{
	}

	public void ClickApeColonyBubble(BonusIcon b)
	{
		float num = 0f;
		num = Mathf.Clamp((float)apeInfectedPopulation / 50000f, 0.001f, 0.99f);
		float num2 = num * num * num * num * num * num * num * num;
		float num3 = (1f - num) * (1f - num);
		if (num3 != 0f)
		{
			float num4 = Mathf.Log10(num2 / num3);
			num4 *= 0.6f;
			num4 += 10f;
			num4 = Mathf.Round(num4);
			num4 = Mathf.Clamp(num4, 1f, 10f);
			if (disease.difficulty < 1)
			{
				num4 += 1f;
			}
			int num5 = (int)num4 + disease.apeColonyBonusPoints;
			disease.evoPoints += num5;
		}
		hasApeColonyBubble = false;
	}

	public void CreateApeColony(Vector3 pos)
	{
		disease.apeNumCreateColonyAAUsed++;
		country.apeColonyPosition = pos;
		country.ChangeApeColonyStateF(EApeColonyState.APE_COLONY_ALIVE);
		StartApeColony();
	}

	public void CreateCastle(Vector3 pos)
	{
		ChangeCastleStateF(ECastleState.CASTLE_ALIVE);
		castlePosition = pos;
		disease.castleNumber++;
		localVampireActivity += 0.2f;
		float num = 0f;
		if (country.wealthy)
		{
			num += 1f;
		}
		if (country.cold)
		{
			num += 1f;
		}
		if (country.hot)
		{
			num += 1f;
		}
		if (country.wealthy)
		{
			disease.castleWealthyResearch += 0.25f / num;
		}
		if (country.cold)
		{
			disease.castleColdResearch += 0.32f / num;
		}
		if (country.hot)
		{
			disease.castleHotResearch += 0.32f / num;
		}
		if (num < 1f)
		{
			disease.globalInfectiousnessMax += 1f;
		}
		if (disease.difficulty < 1)
		{
			disease.castleWealthyResearch += 0.07f;
			disease.castleColdResearch += 0.07f;
			disease.castleHotResearch += 0.07f;
		}
	}

	public void UseBloodRage()
	{
		if (consumeFlag > 0)
		{
			consumeFlag = 0;
			return;
		}
		consumeFlag = 1;
		lastConsumeTurn = disease.turnNumber;
	}

	public void StartApeColony()
	{
	}

	public bool IsActionTaken(GovernmentAction action)
	{
		return actionsTaken.Contains(action.id);
	}

	public bool IsActionTaken(string actionID)
	{
		return actionsTaken.Contains(actionID);
	}

	public void SetActionTaken(GovernmentAction action)
	{
		actionsTaken.Add(action.id);
	}

	public void DrawApesFromNeighbours()
	{
		List<Country> countries = World.instance.countries;
		if (disease.migrationCountryDistanceMax <= 0f)
		{
			return;
		}
		if (pathFinder == null || pathFinder.status != disease.pathFinderStatus)
		{
			if (pathFinder == null)
			{
				pathFinder = new PathFindingDijkstra(countries.Count);
			}
			pathFinder.status = disease.pathFinderStatus;
			pathFinder.Clear();
			foreach (Country item in countries)
			{
				foreach (Country neighbour in item.neighbours)
				{
					pathFinder.ConnectNodes(item.countryNumber, neighbour.countryNumber, 1f * disease.migrationDistanceLandMod);
				}
				foreach (TravelRoute apeMigrationRoute in item.apeMigrationRoutes)
				{
					pathFinder.ConnectNodes(item.countryNumber, apeMigrationRoute.destination.countryNumber, 10f * apeMigrationRoute.frequency * disease.migrationDistanceWaterMod);
				}
			}
			pathFinder.ComputeFromAllToTarget(this.country.countryNumber, disease.migrationCountryDistanceMax);
		}
		foreach (Country item2 in countries)
		{
			if (item2 == this.country || item2.hasApeColony || item2.apeHordeMoving)
			{
				continue;
			}
			LocalDisease localDisease = item2.GetLocalDisease(disease);
			if (localDisease.apeInfectedPopulation <= 0 || localDisease.apeInfectedPercent + localDisease.apeDeadPercent < 0.99f || localDisease.apeStatusRampage == 1)
			{
				continue;
			}
			List<PathFindingDijkstra.NodeDistance> shortestPathFrom = pathFinder.GetShortestPathFrom(item2.countryNumber);
			if (shortestPathFrom == null || shortestPathFrom.Count == 0)
			{
				continue;
			}
			Country country = null;
			float num = 1f;
			foreach (PathFindingDijkstra.NodeDistance item3 in shortestPathFrom)
			{
				Country country2 = countries[item3.node];
				if (country != null)
				{
					if (country.hasApeColony)
					{
						break;
					}
					float num2 = 0.1f / num;
					LocalDisease localDisease2 = country.GetLocalDisease(disease);
					double num3 = (float)localDisease2.apeInfectedPopulation * num2 * ModelUtils.FloatRand(0.9f, 1.1f);
					if (num2 > 0f)
					{
						num3 += (double)ModelUtils.IntRand(0, 3);
					}
					num3 -= country.TransferPopulation(num3, country2, Country.EPopulationType.APE_INFECTED, disease);
				}
				country = country2;
				num = item3.distance;
			}
		}
	}
}
