// Extracted from Monolith
	public enum EDefeatType
	{
		DEAD,
		CURED
	}

	private const int TOP_CURE_COUNTRY_COUNT = 3;

	public int pathFinderStatus;

	public string name;

	public string victoryTechId;

	public ParameterisedString endMessageTitle;

	public string endMessageImage;

	public ParameterisedString endMessageText;

	public string preemptiveTech;

	public string preemptiveName;

	public float evolveCostMultiplier = 1f;

	public bool tARandomMutations;

	public int randomNexusFlag = 1;

	public float customGlobalVariable1;

	public float customGlobalVariable2;

	public float customGlobalVariable3;

	public float customGlobalVariable4;

	public float customGlobalVariable5;

	public float customGlobalVariable6;

	public List<Technology> preload;

	public IDictionary<string, int> shuffleMap;

	public IDictionary<string, int> shuffleStartMap;

	public IDictionary<EAbilityType, float> aaCostMultipliers;

	public Dictionary<EAbilityType, int> aaUseCount = new Dictionary<EAbilityType, int>();

	[NonSerialized]
	public List<Gene> genes = new List<Gene>();

	[NonSerialized]
	public IDictionary<Country, LocalDisease> countryData = new Dictionary<Country, LocalDisease>();

	[NonSerialized]
	public List<LocalDisease> localDiseases = new List<LocalDisease>();

	[NonSerialized]
	public List<Technology> technologies = new List<Technology>();

	private Country[] topCureContributors = new Country[3];

	private int lastTopCureTurn = -1;

	[NonSerialized]
	protected Country _nexusCountry;

	[NonSerialized]
	protected Country _secondNexusCountry;

	[NonSerialized]
	protected Country _superCureCountry;

	public List<Country> infectedCountries = new List<Country>();

	protected List<Country> apeLabCountries = new List<Country>();

	protected List<Country> apeColonyCountries = new List<Country>();

	public List<Vampire> vampires = new List<Vampire>();

	internal HashSet<string> activeAbilities = new HashSet<string>();

	internal List<History> history = new List<History>();

	internal HashSet<string> techEvolved = new HashSet<string>();

	private int totalCalculatedTurn = -1;

	private long _totalZombieCurrent;

	private long _totalInfectedCurrent;

	private long _totalKilledCurrent;

	private long _totalControlledInfectedCurrent;

	private long _totalUncontrolledInfectedCurrent;

	private long _totalInfectedApeCurrent;

	private long _totalDeadApeCurrent;

	public string diseaseName
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public abstract int id { get; set; }

	public abstract int evoPoints { get; set; }

	public abstract bool closedBordersSpreadEnhance { get; set; }

	public abstract bool nexusBonus { get; set; }

	public abstract float globalInfectiousness { get; set; }

	public abstract float globalInfectiousnessMax { get; set; }

	public abstract float globalSeverity { get; set; }

	public abstract float globalSeverityMax { get; set; }

	public abstract float globalLethality { get; set; }

	public abstract float globalLethalityMax { get; set; }

	public abstract float cureRequirements { get; set; }

	public abstract float cureRequirementBase { get; set; }

	public abstract float cureBaseMultiplier { get; set; }

	public abstract float researchInefficiencyMultiplier { get; set; }

	public abstract float researchInefficiency { get; set; }

	public abstract float globalCureResearch { get; set; }

	public abstract float globalCureResearchThisTurn { get; set; }

	public float cureCompletePerc
	{
		get
		{
			return cureCompletePercent;
		}
		set
		{
			cureCompletePercent = value;
		}
	}

	public abstract float cureCompletePercent { get; set; }

	public abstract float globalAirRate { get; set; }

	public abstract float globalSeaRate { get; set; }

	public abstract float globalLandRate { get; set; }

	public float globalInfectedPerc
	{
		get
		{
			return globalInfectedPercent;
		}
		set
		{
			globalInfectedPercent = value;
		}
	}

	public abstract float globalInfectedPercent { get; set; }

	public float globalZombiePerc
	{
		get
		{
			return globalZombiePercent;
		}
		set
		{
			globalZombiePercent = value;
		}
	}

	public abstract float globalZombiePercent { get; set; }

	public abstract float infectedPointsPotAll { get; set; }

	public abstract float infectedPointsPot { get; set; }

	public abstract int dnaPointsGained { get; set; }

	public abstract float globalSeverityPlusLethality { get; set; }

	public abstract int natCatCounter { get; set; }

	public abstract int turnNumber { get; set; }

	public abstract float uncontrolledAttackBias { get; set; }

	public abstract int evoPointsSpent { get; set; }

	public abstract int evoPointsPrevTurn { get; set; }

	public abstract int numTurnsWithoutEvoChange { get; set; }

	public abstract int evoBoost { get; set; }

	public abstract int symptomExtraCost { get; set; }

	public abstract int abilityExtraCost { get; set; }

	public abstract int transmissionExtraCost { get; set; }

	public abstract bool symptomCostIncrease { get; set; }

	public abstract bool abilityCostIncrease { get; set; }

	public abstract bool transmissionCostIncrease { get; set; }

	public abstract float geneticDrift { get; set; }

	public abstract float geneticDriftMax { get; set; }

	public abstract int numDNABubbles { get; set; }

	public abstract int numDNABubblesWithoutTouch { get; set; }

	public abstract int numCureBubblesWithoutTouch { get; set; }

	public abstract int numInfectBubblesWithoutTouch { get; set; }

	public abstract int orangeBubbleMult { get; set; }

	public abstract int redBubbleMult { get; set; }

	public bool blueBubbleBonusDna
	{
		get
		{
			return blueBubbleBonusDNA;
		}
		set
		{
			blueBubbleBonusDNA = value;
		}
	}

	public abstract bool blueBubbleBonusDNA { get; set; }

	public abstract bool bubbleAutopress { get; set; }

	public abstract bool dnaBubbleShowing { get; set; }

	public abstract int symptomDevolveCost { get; set; }

	public abstract int symptomDevolveCostIncrease { get; set; }

	public abstract int transmissionDevolveCost { get; set; }

	public abstract int transmissionDevolveCostIncrease { get; set; }

	public abstract int abilityDevolveCost { get; set; }

	public abstract int abilityDevolveCostIncrease { get; set; }

	public abstract bool cureFlag { get; set; }

	public abstract bool cureFlagOverride { get; set; }

	public abstract bool diseaseNoticed { get; set; }

	public abstract float wealthy { get; set; }

	public abstract float poverty { get; set; }

	public abstract float urban { get; set; }

	public abstract float rural { get; set; }

	public abstract float hot { get; set; }

	public abstract float cold { get; set; }

	public abstract float humid { get; set; }

	public abstract float arid { get; set; }

	public abstract float landTransmission { get; set; }

	public abstract float seaTransmission { get; set; }

	public abstract float airTransmission { get; set; }

	public abstract float corpseTransmission { get; set; }

	public abstract float mutation { get; set; }

	public abstract float mutationCounter { get; set; }

	public abstract float mutationTrigger { get; set; }

	public abstract bool transmissionRandomMutations { get; set; }

	public abstract bool abilityRandomMutations { get; set; }

	public abstract bool mutatedThisTurn { get; set; }

	public abstract float nexusMinInfect { get; set; }

	public abstract float nexusBonusGene { get; set; }

	public abstract float globalInfectiousnessTopMultipler { get; set; }

	public abstract float globalInfectiousnessBottomValue { get; set; }

	public abstract float globalSeverityTopMultipler { get; set; }

	public abstract float globalSeverityBottomValue { get; set; }

	public abstract float globalLethalityTopMultipler { get; set; }

	public abstract float globalLethalityBottomValue { get; set; }

	public abstract float cureRequirementBaseMultipler { get; set; }

	public abstract float infectedPointsPotChange { get; set; }

	public abstract int difficulty { get; set; }

	public abstract float difficultyVariable { get; set; }

	public abstract bool zday { get; set; }

	public abstract bool zdayDone { get; set; }

	public abstract bool firstFortSelected { get; set; }

	public abstract int zdayCounter { get; set; }

	public abstract int zombieDecreaseTurnCount { get; set; }

	public abstract int zdayLength { get; set; }

	public abstract int daysUntilMinifortPlaneSpawn { get; set; }

	public abstract int fortSelectionDay { get; set; }

	public abstract int numAliveForts { get; set; }

	public abstract float zdayDead { get; set; }

	public abstract float zdayInfected { get; set; }

	public abstract float zombieConversionMod { get; set; }

	public float zCombatStrength
	{
		get
		{
			return zombieCombatStrength;
		}
		set
		{
			zombieCombatStrength = value;
		}
	}

	public abstract float zombieCombatStrength { get; set; }

	public float hCombatStrength
	{
		get
		{
			return humanCombatStrength;
		}
		set
		{
			humanCombatStrength = value;
		}
	}

	public abstract float humanCombatStrength { get; set; }

	public abstract float zombieDecay { get; set; }

	public abstract float zombieInfect { get; set; }

	public abstract float zombieDecayTechMultiplier { get; set; }

	public abstract float globalZombieDecayMultiplier { get; set; }

	public abstract float hiZombifiedPopulation { get; set; }

	public abstract float fortDifficultyModifier { get; set; }

	public abstract float globalDecayChance { get; set; }

	public abstract float globalBattleVictoryCount { get; set; }

	public abstract bool hotDecayFlag { get; set; }

	public abstract int _ep2 { get; set; }

	public abstract float hordeSpeed { get; set; }

	public abstract float hordeSize { get; set; }

	public abstract float reanimateSize { get; set; }

	public abstract float hordeWaterSpeed { get; set; }

	public abstract float reanimateZombieCombatStrengthMod { get; set; }

	public abstract float wimpFlag { get; set; }

	public abstract int aaCostModifier { get; set; }

	public abstract bool zombieWin { get; set; }

	public abstract bool zombieLoss { get; set; }

	public abstract bool isSpeedRun { get; set; }

	public bool showPopups
	{
		get
		{
			return showExtraPopups;
		}
		set
		{
			showExtraPopups = value;
		}
	}

	public abstract bool showExtraPopups { get; set; }

	public abstract float wormPlaneChance { get; set; }

	public abstract int wormBubbleLastDay { get; set; }

	public abstract int numWormBubblesWithoutTouch { get; set; }

	public abstract int daysToGameWin { get; set; }

	public abstract int wormBubbleHiddenStatus { get; set; }

	public abstract long totalInfected { get; set; }

	public abstract long totalControlledInfected { get; set; }

	public abstract long totalDead { get; set; }

	public abstract long totalKilled { get; set; }

	public abstract long totalZombie { get; set; }

	public abstract long totalHealthy { get; set; }

	public abstract long totalUninfected { get; set; }

	public abstract long infectedThisTurn { get; set; }

	public abstract long deadThisTurn { get; set; }

	public abstract long zombiesThisTurn { get; set; }

	public abstract long infectedApesThisTurn { get; set; }

	public abstract double averageInfected { get; set; }

	public abstract double averageDead { get; set; }

	public abstract float globalPriority { get; set; }

	public abstract float globalAwareness { get; set; }

	public abstract float cureResearchAllocationAverage { get; set; }

	public float publicOrderAvg
	{
		get
		{
			return publicOrderAverage;
		}
		set
		{
			publicOrderAverage = value;
		}
	}

	public abstract float publicOrderAverage { get; set; }

	public abstract float bonusPriority { get; set; }

	public abstract int priorityCounter { get; set; }

	public abstract int recentEventCounter { get; set; }

	public float globalDeadPerc
	{
		get
		{
			return globalDeadPercent;
		}
		set
		{
			globalDeadPercent = value;
		}
	}

	public abstract float globalDeadPercent { get; set; }

	public float globalHealthyPerc
	{
		get
		{
			return globalHealthyPercent;
		}
		set
		{
			globalHealthyPercent = value;
		}
	}

	public abstract float globalHealthyPercent { get; set; }

	public float globalUninfectedPerc
	{
		get
		{
			return globalUninfectedPercent;
		}
		set
		{
			globalUninfectedPercent = value;
		}
	}

	public abstract float globalUninfectedPercent { get; set; }

	public float globalKilledPerc
	{
		get
		{
			return globalKilledPercent;
		}
		set
		{
			globalKilledPercent = value;
		}
	}

	public abstract float globalKilledPercent { get; set; }

	public abstract float globalDeadPriority { get; set; }

	public abstract float researchFocusPriority { get; set; }

	public abstract float researchFocusMod { get; set; }

	public abstract int infectedCountryCount { get; set; }

	public abstract int uninfectedCountryCount { get; set; }

	public abstract int lethalityDelayTurns { get; set; }

	public abstract int turnsUntilGameEnd { get; set; }

	public abstract int totalFlaskBroken { get; set; }

	public abstract int totalFlaskResearched { get; set; }

	public abstract int totalFlaskEmpty { get; set; }

	public bool zdayOrDone => zday || zdayDone;

	public abstract EDiseaseType diseaseType { get; set; }

	public float techMummy
	{
		get
		{
			return zombieTechMummy;
		}
		set
		{
			zombieTechMummy = value;
		}
	}

	public abstract float zombieTechMummy { get; set; }

	public abstract int _t2 { get; set; }

	public abstract bool isScenario { get; set; }

	public abstract int numCheats { get; set; }

	public abstract int cheatFlags { get; set; }

	public abstract int countryOrigin { get; set; }

	public abstract float populationImmunity { get; set; }

	public abstract float apeTotalHealthy { get; set; }

	public abstract float apeTotalInfected { get; set; }

	public abstract float apeTotalDead { get; set; }

	public abstract float apeTotalAliveGlobal { get; set; }

	public float apeTotalHealthyPerc
	{
		get
		{
			return apeTotalHealthyPercent;
		}
		set
		{
			apeTotalHealthyPercent = value;
		}
	}

	public abstract float apeTotalHealthyPercent { get; set; }

	public float apeTotalInfectedPerc
	{
		get
		{
			return apeTotalInfectedPercent;
		}
		set
		{
			apeTotalInfectedPercent = value;
		}
	}

	public abstract float apeTotalInfectedPercent { get; set; }

	public float apeTotalDeadPerc
	{
		get
		{
			return apeTotalDeadPercent;
		}
		set
		{
			apeTotalDeadPercent = value;
		}
	}

	public abstract float apeTotalDeadPercent { get; set; }

	public abstract float apeXSpeciesInfectiousness { get; set; }

	public abstract float apeInfectiousness { get; set; }

	public abstract float apeRescueAbility { get; set; }

	public abstract float apeStrength { get; set; }

	public abstract float apeLethality { get; set; }

	public abstract float apeIntelligence { get; set; }

	public abstract float apeSurvival { get; set; }

	public abstract float apeSpeed { get; set; }

	public abstract float changeToHumanImmunity { get; set; }

	public abstract long apeHordeStash { get; set; }

	public abstract float apeHordeSpeed { get; set; }

	public abstract int daysSinceGlobalDrone { get; set; }

	public abstract float apePriorityLevelGlobal { get; set; }

	public abstract float migrationCountryDistanceMax { get; set; }

	public abstract float migrationDistanceWaterMod { get; set; }

	public abstract float migrationDistanceLandMod { get; set; }

	public abstract int apeNoticed { get; set; }

	public abstract int intelligentApeNoticed { get; set; }

	public abstract int apeTotalLabs { get; set; }

	public abstract int apeMaxLabs { get; set; }

	public abstract int apeTotalColonies { get; set; }

	public abstract int apeMaxColonies { get; set; }

	public abstract int apeDaysSinceLastColonyBubble { get; set; }

	public abstract int apeColonyChance { get; set; }

	public abstract int apeNumCreateColonyAAUsed { get; set; }

	public abstract float labBaseResearch { get; set; }

	public abstract int labCounter { get; set; }

	public abstract int labSpawnThreshold { get; set; }

	public abstract float apeBonusPriorityGlobal { get; set; }

	public abstract int labDayCounter { get; set; }

	public abstract int apeTotalDestroyedLabs { get; set; }

	public abstract int apeEscapeFlag { get; set; }

	public abstract int genSysWorking { get; set; }

	public abstract int simianNarrativePath { get; set; }

	public abstract float colonyDNABoost { get; set; }

	public abstract float colonyInfectionBoost { get; set; }

	public abstract int droneAttackFlag { get; set; }

	public abstract int apeHumanResponse { get; set; }

	public abstract int apeColonyBonusPoints { get; set; }

	public abstract int apeSlowDeathFlag { get; set; }

	public abstract int apeInfectiousnessBonusFlag { get; set; }

	public abstract int labDestroyDnaFlag { get; set; }

	public abstract int reducedLabResearchFlag { get; set; }

	public abstract int droneThreshold { get; set; }

	public abstract long apeTotalPopulation { get; set; }

	public abstract int noIdeaFlag { get; set; }

	public abstract float sporeCounter { get; set; }

	public float decayPercReduction
	{
		get
		{
			return decayPercentReduction;
		}
		set
		{
			decayPercentReduction = value;
		}
	}

	public abstract float decayPercentReduction { get; set; }

	public abstract float geneCompressionCounter { get; set; }

	public abstract float nucleicAcidFlag { get; set; }

	public abstract float replicationOverloadFlag { get; set; }

	public abstract float interceptorOverloadFlag { get; set; }

	public abstract float apeIntelligenceFlag { get; set; }

	public abstract float recomputePathsFlag { get; set; }

	public abstract int transcendenceFlag { get; set; }

	public virtual bool nexusVisibility { get; set; }

	public abstract int trojanInfectiousness { get; set; }

	public abstract int trojanLethality { get; set; }

	public abstract int trojanPublicOrder { get; set; }

	public abstract int trojanDna { get; set; }

	public abstract int trojanInfected { get; set; }

	public abstract int migrationCounter { get; set; }

	public virtual bool nuclearCountryChosen { get; set; }

	public virtual bool nukeArmed { get; set; }

	public virtual int nukeTimer { get; set; }

	public virtual Country nuclearCountry { get; set; }

	public virtual float accumulatedInfections { get; set; }

	public virtual float accumulatedCures { get; set; }

	public virtual float accumulatedIntelligentApes { get; set; }

	public virtual float accumulatedZombies { get; set; }

	public virtual float bubblesPopped { get; set; }

	public virtual bool nukeRussia { get; set; }

	public virtual bool nukeChina { get; set; }

	public virtual int fungusSporeTick { get; set; }

	public virtual int turnsSinceFungusSporeReleased { get; set; }

	public virtual float parasiteCorpseIncomeTurnDNA { get; set; }

	public virtual int parasiteSeverityIncBuffer { get; set; }

	public virtual int parasiteTotalSeverityFromOther { get; set; }

	public virtual bool isVampire { get; set; }

	public virtual bool vday { get; set; }

	public virtual bool vdayDone { get; set; }

	public virtual bool shadowDay { get; set; }

	public virtual int vampireBonus { get; set; }

	public virtual bool shadowDayDone { get; set; }

	public virtual int shadowDayCounter { get; set; }

	public virtual int vdayCounter { get; set; }

	public virtual int shadowDayLength { get; set; }

	public virtual int vdayLength { get; set; }

	public virtual int vampireInfectionBoost { get; set; }

	public virtual float castleHealingMod { get; set; }

	public virtual float castleColdClimateResearchMod { get; set; }

	public virtual int vampireStealthMod { get; set; }

	public virtual float vampireConversionMod { get; set; }

	public virtual bool shadowPlagueActive { get; set; }

	public virtual float castleWealthyResearchMod { get; set; }

	public virtual float massHypnosisCost { get; set; }

	public virtual float vampireHypnosisImpact { get; set; }

	public virtual int numCastleBubblesWithoutTouch { get; set; }

	public virtual int castleDnaCounter { get; set; }

	public virtual float castleReturnSpeed { get; set; }

	public virtual float castleColdResearch { get; set; }

	public virtual float castleHotResearch { get; set; }

	public virtual float castleWealthyResearch { get; set; }

	public virtual float castleHeatClimateResearchMod { get; set; }

	public virtual float vcomAlert { get; set; }

	public virtual int pulseCastles { get; set; }

	public virtual float vampireActivity { get; set; }

	public virtual int vampireLabLastspawn { get; set; }

	public virtual long vampireConversionPot { get; set; }

	public virtual long vampireConversionPotTrigger { get; set; }

	public virtual int purityEnabledFlag { get; set; }

	public virtual int vampLabWorking { get; set; }

	public virtual int vampLabsDestroyed { get; set; }

	public virtual int vampLabsCurrent { get; set; }

	public virtual float globalVampireActivityBonus { get; set; }

	public virtual int vampireNarrativeStory { get; set; }

	public virtual int vampHealthIncrease { get; set; }

	public virtual int vampLabFortDnaBonus { get; set; }

	public virtual int vampRageCostZero { get; set; }

	public virtual int vampBloodRageCasulatiesIncreased { get; set; }

	public virtual int vampBloodRageBonusDna { get; set; }

	public virtual int vampBatRangeBonus { get; set; }

	public virtual int vampFlightCostsZero { get; set; }

	public virtual int vampMoreHealthFasterFlight { get; set; }

	public virtual int vampFlyFasterLoseHealth { get; set; }

	public virtual int vampAutomaticBloodRage { get; set; }

	public virtual int vampHealingBonus { get; set; }

	public virtual int vampLairDefenseBonus { get; set; }

	public virtual int vampActivityLairCountryBonus { get; set; }

	public virtual int vampLairDnaQuicker { get; set; }

	public virtual int castleNumber { get; set; }

	public virtual int fortDestroyedNumber { get; set; }

	public virtual int numberOfFortsCreated { get; set; }

	public virtual float fortDamageBonus { get; set; }

	public virtual float fortCureBonus { get; set; }

	public virtual float numberOfFortsToSpawn { get; set; }

	public virtual int maxVampLabs { get; set; }

	public virtual float vampHealSacrificeMod { get; set; }

	public virtual int lairDroneAttackTimer { get; set; }

	public virtual float lairDroneAttackDuration { get; set; }

	public virtual int templarDestroyed { get; set; }

	public virtual long vampireHordeStash { get; set; }

	public virtual bool vampireWin { get; set; }

	public virtual bool vampireLoss { get; set; }

	public virtual int brexitExecute { get; set; }

	public abstract string scenario { get; set; }

	public int CureDaysRemaining
	{
		get
		{
			float num = globalCureResearchThisTurn - globalCureResearchThisTurn * researchInefficiencyMultiplier;
			if (num > 0f)
			{
				return Mathf.Clamp(Mathf.FloorToInt((cureRequirements - globalCureResearch) / num), 0, 100000);
			}
			return -1;
		}
	}

	public virtual Country nexus
	{
		get
		{
			return _nexusCountry;
		}
		set
		{
			_nexusCountry = value;
		}
	}

	public virtual Country secondNexus
	{
		get
		{
			return _secondNexusCountry;
		}
		set
		{
			_secondNexusCountry = value;
		}
	}

	public virtual Country superCureCountry
	{
		get
		{
			return _superCureCountry;
		}
		set
		{
			_superCureCountry = value;
		}
	}

	public Technology.ETechType evolveTech
	{
		set
		{
			EvolveRandomTech(value);
		}
	}

	public bool canDevolveAnyTech
	{
		get
		{
			foreach (string item in techEvolved)
			{
				Technology technology = GetTechnology(item);
				if (CanDeEvolve(technology))
				{
					return true;
				}
			}
			return false;
		}
	}

	[GameEventFunction]
	public void RecalculatePaths()
	{
		pathFinderStatus++;
	}

	[GameEventFunction]
	public virtual void CreateInitialVampire(Country c)
	{
		UnityEngine.Debug.LogError("CreateInitialVampire not supported.");
	}

	[GameEventFunction]
	public virtual void SetVampireNexus(Country c)
	{
		UnityEngine.Debug.LogError("SetVampireNexus not supported.");
	}

	[GameEventFunction]
	public virtual void CreatePurityVampire(Country c)
	{
		UnityEngine.Debug.LogError("CreatePurityVampire not supported.");
	}

	[GameEventFunction]
	public virtual void ChooseVampireNarrativePath()
	{
		UnityEngine.Debug.LogError("ChooseVampireNarrativePath not supported.");
	}

	[GameEventFunction]
	public virtual void CreateDraculaVampire(Country c)
	{
		UnityEngine.Debug.LogError("CreateDraculaVampire not supported.");
	}

	[GameEventFunction]
	public virtual void TemplarNuke(Country c)
	{
		UnityEngine.Debug.LogError("TemplarNuke not supported.");
	}

	public abstract bool CheckEvo();

	public abstract bool CheckTurn();

	public abstract void Initialise();

	public abstract void GameUpdate();

	public abstract int GetScore(bool won, bool scenario);

	public abstract LocalDisease CreateLocalDisease(Country country);

	public abstract int GetEvolveCost(Technology technology);

	public abstract int GetDeEvolveCost(Technology technology);

	public abstract void OnBonusIconClicked(BonusIcon bonusIcon);

	public virtual float GetActiveAbilityCost(ActiveAbility ability, EAbilityType abilityType)
	{
		if (vampRageCostZero > 0 && abilityType == EAbilityType.bloodrage)
		{
			return 0f;
		}
		if (vampFlightCostsZero > 0 && abilityType == EAbilityType.vampiretravel)
		{
			return 0f;
		}
		float num = (float)ability.aaCost * GetAACostMultiplier(abilityType) + (float)GetActiveAbilityUse(abilityType) - (float)aaCostModifier;
		if (CGameManager.IsMultiplayerGame && diseaseType == EDiseaseType.FUNGUS && abilityType == EAbilityType.unscheduled_flight)
		{
			num *= 2f;
		}
		return Mathf.Max(num, 1f);
	}

	public float GetAACostMultiplier(EAbilityType abilityType)
	{
		if (aaCostMultipliers == null)
		{
			return 1f;
		}
		if (aaCostMultipliers.ContainsKey(abilityType))
		{
			return aaCostMultipliers[abilityType];
		}
		return 1f;
	}

	public virtual void RecordActiveAbilityUse(EAbilityType type)
	{
		history.Add(new AbilityHistory(type, turnNumber, history.Count, this));
		if (!aaUseCount.ContainsKey(type))
		{
			aaUseCount[type] = 1;
			return;
		}
		Dictionary<EAbilityType, int> dictionary;
		Dictionary<EAbilityType, int> dictionary2 = (dictionary = aaUseCount);
		EAbilityType key;
		EAbilityType key2 = (key = type);
		int num = dictionary[key];
		dictionary2[key2] = num + 1;
	}

	public virtual int GetActiveAbilityUse(EAbilityType type)
	{
		if (!aaUseCount.ContainsKey(type))
		{
			aaUseCount[type] = 0;
		}
		return aaUseCount[type];
	}

	public void SetAACostMultiplier(EAbilityType abilityType, float multiplier)
	{
		if (aaCostMultipliers == null)
		{
			aaCostMultipliers = new Dictionary<EAbilityType, float>();
		}
		aaCostMultipliers[abilityType] = multiplier;
	}

	public static int GetCheatFlag(ECheatType cheatType)
	{
		return 1 << (int)(cheatType - 1);
	}

	public static int GetCheatFlags(ECheatType[] cheatTypes)
	{
		int num = 0;
		if (cheatTypes != null)
		{
			for (int i = 0; i < cheatTypes.Length; i++)
			{
				if (cheatTypes[i] != 0)
				{
					num |= GetCheatFlag(cheatTypes[i]);
				}
			}
		}
		return num;
	}

	public void AddCheat(ECheatType cheatType)
	{
		if (cheatType != 0)
		{
			int cheatFlag = GetCheatFlag(cheatType);
			if ((cheatFlags & cheatFlag) == 0)
			{
				numCheats++;
				cheatFlags |= cheatFlag;
			}
		}
	}

	public void SetCheats(ECheatType[] cheatTypes)
	{
		ClearCheats();
		for (int i = 0; i < cheatTypes.Length; i++)
		{
			AddCheat(cheatTypes[i]);
		}
	}

	public void SetCheatFlags(int flags)
	{
		cheatFlags = flags;
		numCheats = 0;
		for (int i = 0; i < 31; i++)
		{
			if ((flags & (1 << i)) != 0)
			{
				numCheats++;
			}
		}
	}

	public ECheatType[] GetCheats()
	{
		List<ECheatType> list = new List<ECheatType>();
		ECheatType[] array = (ECheatType[])Enum.GetValues(typeof(ECheatType));
		for (int i = 0; i < array.Length; i++)
		{
			if (HasCheat(array[i]))
			{
				list.Add(array[i]);
			}
		}
		return list.ToArray();
	}

	public void ClearCheats()
	{
		cheatFlags = 0;
		numCheats = 0;
	}

	public bool HasCheat(ECheatType cheatType)
	{
		return (cheatFlags & GetCheatFlag(cheatType)) > 0;
	}

	public Country[] GetTopCureContributors()
	{
		if (turnNumber != lastTopCureTurn)
		{
			localDiseases.Sort((LocalDisease a, LocalDisease b) => b.localCureResearch.CompareTo(a.localCureResearch));
			for (int i = 0; i < 3 && i < localDiseases.Count; i++)
			{
				if (localDiseases[i].localCureResearch > 0f)
				{
					topCureContributors[i] = localDiseases[i].country;
				}
				else
				{
					topCureContributors[i] = null;
				}
			}
			lastTopCureTurn = turnNumber;
		}
		return topCureContributors;
	}

	public List<Country> GetCureContributors()
	{
		List<Country> list = new List<Country>();
		localDiseases.Sort((LocalDisease a, LocalDisease b) => b.localCureResearch.CompareTo(a.localCureResearch));
		for (int i = 0; i < localDiseases.Count && localDiseases[i].localCureResearch > 0f; i++)
		{
			list.Add(localDiseases[i].country);
		}
		return list;
	}

	public bool IsAbilityActive(string name)
	{
		return activeAbilities.Contains(name);
	}

	public void SetAbilityActive(string name)
	{
		activeAbilities.Add(name);
	}

	public bool IsTechEvolved(string id)
	{
		if (id == null)
		{
			return false;
		}
		return techEvolved.Contains(id.ToLowerInvariant());
	}

	public bool IsTechEvolved(Technology tech)
	{
		return IsTechEvolved(tech.id.ToLowerInvariant());
	}

	public Technology GetTechnology(string id)
	{
		return technologies.Find((Technology a) => a.id == id);
	}

	public bool CanDeEvolve(Technology tech)
	{
		return !tech.cantDevolve && tech.devolveCostMultipler > -1f;
	}

	public bool CanEvolve(Technology tech)
	{
		if (tech.notTechAND.Count > 0)
		{
			bool flag = true;
			for (int i = 0; i < tech.notTechAND.Count; i++)
			{
				if (!string.IsNullOrEmpty(tech.notTechAND[i]) && !IsTechEvolved(tech.notTechAND[i]))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return false;
			}
		}
		for (int j = 0; j < tech.notTechOR.Count; j++)
		{
			if (!string.IsNullOrEmpty(tech.notTechOR[j]) && IsTechEvolved(tech.notTechOR[j]))
			{
				return false;
			}
		}
		for (int k = 0; k < tech.requiredTechAND.Count; k++)
		{
			if (!string.IsNullOrEmpty(tech.requiredTechAND[k]) && !IsTechEvolved(tech.requiredTechAND[k]))
			{
				return false;
			}
		}
		if (tech.requiredTechOR.Count > 0)
		{
			bool result = false;
			for (int l = 0; l < tech.requiredTechOR.Count; l++)
			{
				if (!string.IsNullOrEmpty(tech.requiredTechOR[l]) && IsTechEvolved(tech.requiredTechOR[l]))
				{
					result = true;
					break;
				}
			}
			return result;
		}
		return true;
	}

	public virtual bool CanMutate(string tech)
	{
		return true;
	}

	public Technology EvolveRandomTech(Technology.ETechType type)
	{
		List<Technology> list = new List<Technology>();
		for (int i = 0; i < technologies.Count; i++)
		{
			Technology technology = technologies[i];
			if (!IsTechEvolved(technology) && CanEvolve(technology) && (type == Technology.ETechType.all || type == technology.gridType) && CanMutate(technology.id))
			{
				list.Add(technology);
			}
		}
		if (list.Count > 0)
		{
			int index = ModelUtils.IntRand(0, list.Count - 1);
			Technology technology2 = list[index];
			EvolveTech(technology2, free: true);
			return technology2;
		}
		return null;
	}

	public Technology EvolveRandomTech(string[] list)
	{
		Technology.ETechType eTechType = Technology.ETechType.transmission;
		if (tARandomMutations)
		{
			float num = ModelUtils.FloatRand(0f, 1f);
			eTechType = ((num > 0.5f) ? Technology.ETechType.symptom : ((num > 0.25f) ? Technology.ETechType.ability : Technology.ETechType.transmission));
		}
		List<Technology> list2 = new List<Technology>();
		HashSet<string> hashSet = null;
		if (list != null && list.Length > 0)
		{
			hashSet = new HashSet<string>(list);
		}
		for (int i = 0; i < technologies.Count; i++)
		{
			Technology technology = technologies[i];
			if (IsTechEvolved(technology) || !CanEvolve(technology) || (hashSet != null && !hashSet.Contains(technology.id)) || !CanMutate(technology.id))
			{
				continue;
			}
			if (tARandomMutations)
			{
				if (technology.gridType == eTechType)
				{
					list2.Add(technology);
				}
			}
			else if ((technology.gridType != 0 || transmissionRandomMutations) && (technology.gridType != Technology.ETechType.ability || abilityRandomMutations))
			{
				list2.Add(technology);
			}
		}
		if (list2.Count > 0)
		{
			int index = ModelUtils.IntRand(0, list2.Count - 1);
			Technology technology2 = list2[index];
			EvolveTech(technology2, free: true);
			return technology2;
		}
		return null;
	}

	public Technology DeEvolveRandomTech(string[] list)
	{
		List<Technology> list2 = new List<Technology>();
		HashSet<string> hashSet = null;
		if (list != null && list.Length > 0)
		{
			hashSet = new HashSet<string>(list);
		}
		for (int i = 0; i < technologies.Count; i++)
		{
			Technology technology = technologies[i];
			if (IsTechEvolved(technology) && CanDeEvolve(technology) && (hashSet == null || hashSet.Contains(technology.id)))
			{
				list2.Add(technology);
			}
		}
		if (list2.Count > 0)
		{
			int index = ModelUtils.IntRand(0, list2.Count - 1);
			Technology technology2 = list2[index];
			DeEvolveTech(technology2, free: true);
			return technology2;
		}
		return null;
	}

	public Technology SelectRandomTech(string[] list)
	{
		if (list.Length == 0)
		{
			return null;
		}
		return GetTechnology(list[ModelUtils.IntRand(0, list.Length - 1)]);
	}

	public virtual void EvolveTech(Technology tech, bool free)
	{
		ApplyEvolveTech(tech, free);
	}

	public virtual void ApplyEvolveTech(Technology tech, bool free)
	{
		int evolveCost = GetEvolveCost(tech);
		UnityEngine.Debug.Log("[" + World.instance.DiseaseTurn + "]Disease.EvolveTech[" + tech.id + "] - free:" + free + ", cost:" + evolveCost);
		SpendEvoPoints(evolveCost, free);
		if (!free)
		{
			if (tech.gridType == Technology.ETechType.transmission && transmissionCostIncrease)
			{
				transmissionExtraCost += Mathf.RoundToInt(evolveCostMultiplier);
			}
			else if (tech.gridType == Technology.ETechType.symptom && symptomCostIncrease)
			{
				symptomExtraCost += Mathf.RoundToInt(evolveCostMultiplier);
			}
			else if (tech.gridType == Technology.ETechType.ability && abilityCostIncrease)
			{
				abilityExtraCost += Mathf.RoundToInt(evolveCostMultiplier);
			}
		}
		globalInfectiousnessMax += tech.changeToInfectiousness;
		globalSeverityMax += tech.changeToSeverity;
		globalLethalityMax += tech.changeToLethality;
		airTransmission += tech.changeToAirTransmission;
		landTransmission += tech.changeToLandTransmission;
		seaTransmission += tech.changeToSeaTransmission;
		corpseTransmission += tech.changeToCorpseTransmission;
		wealthy += tech.changeToWealthy;
		poverty += tech.changeToPoverty;
		urban += tech.changeToUrban;
		rural += tech.changeToRural;
		cold += tech.changeToCold;
		hot += tech.changeToHot;
		arid += tech.changeToArid;
		humid += tech.changeToHumid;
		cureBaseMultiplier += tech.changeToCureBaseMultiplier;
		if (!CGameManager.IsCoopMPGame || totalInfected > 0)
		{
			researchInefficiencyMultiplier += tech.changeToResearchInefficiencyMultiplier;
		}
		mutation += tech.changeToMutation;
		apeXSpeciesInfectiousness += tech.changeToApeXSpeciesInfectiousness;
		apeInfectiousness += tech.changeToApeInfectiousness;
		apeLethality += tech.changeToApeLethality;
		apeRescueAbility += tech.changeToApeRescueAbility;
		apeStrength += tech.changeToApeStrength;
		apeIntelligence += tech.changeToApeIntelligence;
		apeSpeed += tech.changeToApeSpeed;
		apeSurvival += tech.changeToApeSurvival;
		changeToHumanImmunity += tech.changeToHumanImmunity;
		sporeCounter += tech.changeToSporeCounter;
		zombieCombatStrength += tech.changeToZCombatStrength;
		zombieConversionMod += tech.changeToZombieConversionMod;
		reanimateZombieCombatStrengthMod += tech.changeToLocalZCombatStrengthMod;
		hordeSpeed *= 1f + tech.hordeSpeedMultiplier;
		hordeWaterSpeed += tech.changeToHordeWaterSpeed;
		reanimateSize *= 1f + tech.reanimateSizeMultiplier;
		if (tech.changeToZday > 0.0001f)
		{
			zday = true;
		}
		hordeSize += tech.changeToHordeSize;
		decayPercentReduction += tech.changeToDecayPercReduction;
		geneCompressionCounter += tech.changeToGeneCompressionCounter;
		nucleicAcidFlag += tech.changeToNucleicAcidFlag;
		replicationOverloadFlag += tech.changeToReplicationOverloadFlag;
		interceptorOverloadFlag += tech.changeToInterceptorOverloadFlag;
		zombieTechMummy += tech.changeToTechMummy;
		wormPlaneChance += tech.changeToWormPlaneChance;
		migrationCountryDistanceMax += tech.changeToMigrationCountryDistanceMax;
		migrationDistanceLandMod *= 1f + tech.changeToMigrationDistanceLandMod;
		apeHordeSpeed *= 1f + tech.changeToApeHordeSpeed;
		migrationDistanceWaterMod += tech.changeToMigrationDistanceWaterMod;
		colonyInfectionBoost += tech.changeToColonyInfectionBoost;
		apeColonyBonusPoints += (int)tech.changeToApeColonyBonusPoints;
		apeIntelligenceFlag += tech.changeToApeIntelligenceFlag;
		if (tech.changeToRecomputePathsFlag != 0f)
		{
			RecalculatePaths();
		}
		recomputePathsFlag += tech.changeToRecomputePathsFlag;
		transcendenceFlag += (int)tech.changeToTranscendenceFlag;
		trojanDna += (int)tech.changeToTrojanDna;
		trojanInfected += (int)tech.changeToTrojanInfected;
		trojanInfectiousness += (int)tech.changeToTrojanInfectiousness;
		trojanLethality += (int)tech.changeToTrojanLethality;
		trojanPublicOrder += (int)tech.changeToTrojanPublicOrder;
		if (tech.changeToVday > 0.0001f)
		{
			vday = true;
		}
		else if (tech.changeToVday < -0.0001f)
		{
			vday = false;
		}
		if (tech.changeToShadowDay > 0.0001f)
		{
			shadowDay = true;
		}
		else if (tech.changeToShadowDay < -0.0001f)
		{
			shadowDay = false;
		}
		vampireBonus = (int)((float)vampireBonus + tech.changeToVampireBonus);
		vampHealSacrificeMod += tech.changeToVampHealSacrificeMod;
		vampireInfectionBoost = (int)((float)vampireInfectionBoost + tech.changeToVampireInfectionBoost);
		castleHealingMod += tech.changeToCastleHealingMod;
		castleColdClimateResearchMod += tech.changeToCastleColdClimateResearchMod;
		vampireStealthMod = (int)((float)vampireStealthMod + tech.changeToVampireStealthMod);
		vampireConversionMod += tech.changeToVampireConversionMod;
		if (tech.changeToShadowPlagueActive > 0.0001f)
		{
			shadowPlagueActive = true;
		}
		else if (tech.changeToShadowPlagueActive < -0.0001f)
		{
			shadowPlagueActive = false;
		}
		castleWealthyResearchMod += tech.changeToCastleWealthyResearchMod;
		castleDnaCounter = (int)((float)castleDnaCounter + tech.changeToCastleDnaCounter);
		castleReturnSpeed += tech.changeToCastleReturnSpeed;
		castleHeatClimateResearchMod += tech.changeToCastleHeatClimateResearchMod;
		if (!string.IsNullOrEmpty(tech.unlockAa))
		{
			SetAbilityActive(tech.unlockAa);
		}
		techEvolved.Add(tech.id.ToLowerInvariant());
		history.Add(new TechHistory(tech.id, evolved: true, turnNumber, history.Count, this));
	}

	public virtual void DeEvolveTech(Technology tech, bool free = false)
	{
		ApplyDeEvolveTech(tech, free);
	}

	public virtual void ApplyDeEvolveTech(Technology tech, bool free = false)
	{
		int deEvolveCost = GetDeEvolveCost(tech);
		if (!free)
		{
			SpendEvoPoints(deEvolveCost);
			if (tech.gridType == Technology.ETechType.transmission)
			{
				transmissionDevolveCost += transmissionDevolveCostIncrease;
			}
			else if (tech.gridType == Technology.ETechType.symptom)
			{
				symptomDevolveCost += symptomDevolveCostIncrease;
			}
			else if (tech.gridType == Technology.ETechType.ability)
			{
				abilityDevolveCost += abilityDevolveCostIncrease;
			}
		}
		globalInfectiousnessMax -= tech.changeToInfectiousness;
		globalSeverityMax -= tech.changeToSeverity;
		globalLethalityMax -= tech.changeToLethality;
		airTransmission -= tech.changeToAirTransmission;
		landTransmission -= tech.changeToLandTransmission;
		seaTransmission -= tech.changeToSeaTransmission;
		corpseTransmission -= tech.changeToCorpseTransmission;
		wealthy -= tech.changeToWealthy;
		poverty -= tech.changeToPoverty;
		urban -= tech.changeToUrban;
		rural -= tech.changeToRural;
		cold -= tech.changeToCold;
		hot -= tech.changeToHot;
		arid -= tech.changeToArid;
		humid -= tech.changeToHumid;
		cureBaseMultiplier -= tech.changeToCureBaseMultiplier;
		if (!CGameManager.IsCoopMPGame || totalInfected > 0)
		{
			researchInefficiencyMultiplier -= tech.changeToResearchInefficiencyMultiplier;
		}
		mutation -= tech.changeToMutation;
		apeXSpeciesInfectiousness -= tech.changeToApeXSpeciesInfectiousness;
		apeInfectiousness -= tech.changeToApeInfectiousness;
		apeLethality -= tech.changeToApeLethality;
		apeRescueAbility -= tech.changeToApeRescueAbility;
		apeStrength -= tech.changeToApeStrength;
		apeIntelligence -= tech.changeToApeIntelligence;
		apeSpeed -= tech.changeToApeSpeed;
		apeSurvival -= tech.changeToApeSurvival;
		changeToHumanImmunity -= tech.changeToHumanImmunity;
		sporeCounter -= tech.changeToSporeCounter;
		zombieCombatStrength -= tech.changeToZCombatStrength;
		zombieConversionMod -= tech.changeToZombieConversionMod;
		reanimateZombieCombatStrengthMod -= tech.changeToLocalZCombatStrengthMod;
		hordeSpeed /= 1f + tech.hordeSpeedMultiplier;
		hordeWaterSpeed -= tech.changeToHordeWaterSpeed;
		reanimateSize /= 1f + tech.reanimateSizeMultiplier;
		if (tech.changeToZday > 0.0001f)
		{
			zday = false;
		}
		hordeSize -= tech.changeToHordeSize;
		decayPercentReduction -= tech.changeToDecayPercReduction;
		geneCompressionCounter -= tech.changeToGeneCompressionCounter;
		nucleicAcidFlag -= tech.changeToNucleicAcidFlag;
		replicationOverloadFlag -= tech.changeToReplicationOverloadFlag;
		interceptorOverloadFlag -= tech.changeToInterceptorOverloadFlag;
		zombieTechMummy -= tech.changeToTechMummy;
		wormPlaneChance -= tech.changeToWormPlaneChance;
		migrationCountryDistanceMax -= tech.changeToMigrationCountryDistanceMax;
		migrationDistanceLandMod /= 1f + tech.changeToMigrationDistanceLandMod;
		apeHordeSpeed /= 1f + tech.changeToApeHordeSpeed;
		migrationDistanceWaterMod -= tech.changeToMigrationDistanceWaterMod;
		colonyInfectionBoost -= tech.changeToColonyInfectionBoost;
		apeColonyBonusPoints -= (int)tech.changeToApeColonyBonusPoints;
		apeIntelligenceFlag -= tech.changeToApeIntelligenceFlag;
		recomputePathsFlag -= tech.changeToRecomputePathsFlag;
		if (tech.changeToRecomputePathsFlag != 0f)
		{
			RecalculatePaths();
		}
		transcendenceFlag -= (int)tech.changeToTranscendenceFlag;
		trojanDna -= (int)tech.changeToTrojanDna;
		trojanInfected -= (int)tech.changeToTrojanInfected;
		trojanInfectiousness -= (int)tech.changeToTrojanInfectiousness;
		trojanLethality -= (int)tech.changeToTrojanLethality;
		trojanPublicOrder -= (int)tech.changeToTrojanPublicOrder;
		if (tech.changeToVday > 0.0001f)
		{
			vday = false;
		}
		else if (tech.changeToVday < -0.0001f)
		{
			vday = true;
		}
		if (tech.changeToShadowDay > 0.0001f)
		{
			shadowDay = false;
		}
		else if (tech.changeToShadowDay < -0.0001f)
		{
			shadowDay = true;
		}
		vampireBonus = (int)((float)vampireBonus - tech.changeToVampireBonus);
		vampHealSacrificeMod -= tech.changeToVampHealSacrificeMod;
		vampireInfectionBoost = (int)((float)vampireInfectionBoost - tech.changeToVampireInfectionBoost);
		castleHealingMod -= tech.changeToCastleHealingMod;
		castleColdClimateResearchMod -= tech.changeToCastleColdClimateResearchMod;
		vampireStealthMod = (int)((float)vampireStealthMod - tech.changeToVampireStealthMod);
		vampireConversionMod -= tech.changeToVampireConversionMod;
		if (tech.changeToShadowPlagueActive > 0.0001f)
		{
			shadowPlagueActive = false;
		}
		else if (tech.changeToShadowPlagueActive < -0.0001f)
		{
			shadowPlagueActive = true;
		}
		castleWealthyResearchMod -= tech.changeToCastleWealthyResearchMod;
		castleDnaCounter = (int)((float)castleDnaCounter - tech.changeToCastleDnaCounter);
		castleReturnSpeed -= tech.changeToCastleReturnSpeed;
		castleHeatClimateResearchMod -= tech.changeToCastleHeatClimateResearchMod;
		if (!string.IsNullOrEmpty(tech.unlockAa))
		{
			SetAbilityActive(tech.unlockAa);
		}
		techEvolved.Remove(tech.id);
		history.Add(new TechHistory(tech.id, evolved: false, turnNumber, history.Count, this));
	}

	public void SpendEvoPoints(int cost, bool isFree = false)
	{
		if (!isFree)
		{
			evoPoints -= cost;
		}
		evoPointsSpent += cost;
	}

	public LocalDisease GetLocalDisease(Country c)
	{
		if (c == null)
		{
			return null;
		}
		if (countryData.ContainsKey(c))
		{
			return countryData[c];
		}
		return CreateLocalDisease(c);
	}

	public Country GetInfectedCountry(Country exclude)
	{
		if (infectedCountries.Count > 1)
		{
			int num = ModelUtils.IntRand(0, infectedCountries.Count - 1);
			for (int i = 0; i < infectedCountries.Count; i++)
			{
				if (infectedCountries[i] == exclude)
				{
					num++;
				}
				else if (i == num)
				{
					return infectedCountries[i];
				}
			}
		}
		return null;
	}

	public void FindSuperCureCountry()
	{
		List<Country> list = new List<Country>();
		for (int i = 0; i < World.instance.countries.Count; i++)
		{
			Country country = World.instance.countries[i];
			if (country.airport && country.diseaseNexus == null && country.diseaseSuperCure == null)
			{
				list.Add(country);
			}
		}
		if (list.Count < 1)
		{
			SetSuperCureCountry(World.instance.countries[UnityEngine.Random.Range(0, World.instance.countries.Count)]);
		}
		else
		{
			SetSuperCureCountry(list[UnityEngine.Random.Range(0, list.Count)]);
		}
	}

	public void SetSuperCureCountry(Country country)
	{
		superCureCountry = country;
		superCureCountry.diseaseSuperCure = this;
	}

	public virtual void SetNexus(Country country)
	{
		nexus = country;
		country.diseaseNexus = this;
		if (diseaseType != EDiseaseType.VAMPIRE)
		{
			if (country.hot)
			{
				hot += 0.5f;
				cold -= 0.5f;
			}
			else if (country.cold)
			{
				hot -= 0.3f;
				cold += 0.5f;
			}
			else
			{
				globalInfectiousnessMax += 2f;
			}
		}
		evoPoints += country.startCountryEvoBonus;
	}

	public void ApplyGenes(Gene[] genes)
	{
		foreach (Gene gene in genes)
		{
			ApplyGene(gene);
		}
	}

	public virtual void ApplyGene(Gene gene)
	{
		arid += gene.bonusArid;
		humid += gene.bonusHumid;
		rural += gene.bonusRural;
		urban += gene.bonusUrban;
		landTransmission += gene.bonusLandTransfer;
		airTransmission += gene.bonusAirTransfer;
		seaTransmission += gene.bonusSeaTransfer;
		evoPoints += gene.bonusDna;
		orangeBubbleMult += gene.orangeBubbleMult;
		redBubbleMult += gene.redBubbleMult;
		if (gene.bubbleAutopress)
		{
			bubbleAutopress = true;
		}
		mutation += gene.mutationChance;
		symptomDevolveCost -= gene.devolveDnaAdd;
		abilityDevolveCost -= gene.devolveDnaAdd;
		transmissionDevolveCost -= gene.devolveDnaAdd;
		if (gene.closedBordersSpreadEnhance)
		{
			closedBordersSpreadEnhance = true;
		}
		if (gene.nexusBonus)
		{
			nexusBonus = true;
		}
		if (gene.blueBubbleBonusDna)
		{
			blueBubbleBonusDNA = gene.blueBubbleBonusDna;
		}
		if (gene.sCostIncrease)
		{
			symptomCostIncrease = false;
		}
		if (gene.tCostIncrease)
		{
			transmissionCostIncrease = false;
		}
		if (gene.aCostIncrease)
		{
			abilityCostIncrease = false;
		}
		if (gene.tRandomMutations)
		{
			transmissionRandomMutations = true;
		}
		if (gene.aRandomMutations)
		{
			abilityRandomMutations = true;
		}
		cureBaseMultiplier += gene.changeToCureBaseMultiplier;
		zdayDead += gene.zdayDeadModifier;
		globalDecayChance += gene.globalDecayChanceModifier;
		if (gene.hotDecayFlagModifier)
		{
			hotDecayFlag = true;
		}
		zombieConversionMod += gene.zombieConversionModifier;
		aaCostModifier += gene.aaCostModifier;
		if (gene.devolveStopIncrease)
		{
			int num2 = (symptomDevolveCostIncrease = 0);
			num2 = (abilityDevolveCostIncrease = (transmissionDevolveCostIncrease = num2));
		}
		apeSlowDeathFlag += gene.apeSlowDeathFlag;
		apeInfectiousnessBonusFlag += gene.apeInfectiousnessBonusFlag;
		apeColonyBonusPoints += gene.apeColonyBonusPoints;
		apeSurvival += gene.apeSurvival;
		labDestroyDnaFlag += gene.labDestroyDnaFlag;
		reducedLabResearchFlag += gene.reducedLabResearchFlag;
		hot += gene.bonusHot;
		cold += gene.bonusCold;
		wealthy += gene.bonusWealthy;
		poverty += gene.bonusPoverty;
		randomNexusFlag += gene.randomNexusFlag;
		vampHealthIncrease += gene.vampHealthIncrease;
		vampLabFortDnaBonus += gene.vampLabFortDnaBonus;
		vampRageCostZero += gene.vampRageCostZero;
		vampBloodRageCasulatiesIncreased += gene.vampBloodRageCasulatiesIncreased;
		vampBloodRageBonusDna += gene.vampBloodRageBonusDna;
		vampBatRangeBonus += gene.vampBatRangeBonus;
		vampFlightCostsZero += gene.vampFlightCostsZero;
		vampMoreHealthFasterFlight += gene.vampMoreHealthFasterFlight;
		vampFlyFasterLoseHealth += gene.vampFlyFasterLoseHealth;
		vampAutomaticBloodRage += gene.vampAutomaticBloodRage;
		vampHealingBonus += gene.vampHealingBonus;
		vampLairDefenseBonus += gene.vampLairDefenseBonus;
		vampActivityLairCountryBonus += gene.vampActivityLairCountryBonus;
		vampLairDnaQuicker += gene.vampLairDnaQuicker;
		genes.Add(gene);
	}

	public Country GetSuitableApeLabCountry()
	{
		List<Country> list = new List<Country>();
		List<float> list2 = new List<float>();
		float num = 0f;
		bool flag = false;
		List<Vehicle> list3 = new List<Vehicle>(World.instance.GetVehicles());
		Country country;
		foreach (Country country2 in World.instance.countries)
		{
			country = country2;
			LocalDisease localDisease = GetLocalDisease(country);
			if (country.hasApeLab || country.apeNumDestroyedLabs > 0)
			{
				flag = true;
			}
			if (localDisease.apeTotalAlivePopulation > 0f && !country.hasApeLab && list3.Find((Vehicle a) => a.destination == country && a.subType == Vehicle.EVehicleSubType.ApeLabPlane) == null)
			{
				float num2 = 1f;
				if (localDisease.apeTotalAlivePopulation > 150f)
				{
					num2 *= Mathf.Lerp(1f, 4f, Mathf.Clamp((localDisease.apeTotalAlivePopulation - 100f) / 10000f, 0f, 1f));
				}
				num2 *= Mathf.Lerp(1f, 4f, Mathf.Clamp(localDisease.apeInfectedPercent, 0f, 1f));
				if (country.wealthy)
				{
					num2 *= 2f;
				}
				if (country.poverty)
				{
					num2 *= 0.5f;
				}
				if (country.apeNumDestroyedLabs < 1)
				{
					num2 *= 4f;
				}
				if (difficulty < 2 && localDisease.apeInfectedPercent > 0.01f)
				{
					num2 *= 5f;
				}
				if (difficulty < 1 && country.apeNumDestroyedLabs > 0)
				{
					num2 = 0f;
				}
				list.Add(country);
				list2.Add(num2);
				num += num2;
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		if (!flag && nexus != null && !nexus.hasApeLab && nexus.apeNumDestroyedLabs == 0)
		{
			return nexus;
		}
		float num3 = ModelUtils.FloatRand(0f, num);
		int num4 = -1;
		while (num3 > 0f)
		{
			num4++;
			num3 -= list2[num4];
		}
		if (num4 < 0)
		{
			num4 = 0;
		}
		return list[num4];
	}

	public Country GetSuitableApeColonyCountry()
	{
		if (nexus != null && !nexus.hasApeColony && !nexus.apeHordeMoving && nexus.apeNumDestroyedColonies == 0)
		{
			LocalDisease localDisease = GetLocalDisease(nexus);
			if (localDisease.apeInfectedPopulation > 6)
			{
				return nexus;
			}
		}
		List<Country> list = new List<Country>();
		List<float> list2 = new List<float>();
		float num = 0f;
		foreach (Country country in World.instance.countries)
		{
			LocalDisease localDisease2 = GetLocalDisease(country);
			if (localDisease2.apeInfectedPopulation <= 10 || country.hasApeColony)
			{
				continue;
			}
			Vehicle hordeFromCountry = World.instance.GetHordeFromCountry(country);
			if (hordeFromCountry != null && (hordeFromCountry.subType == Vehicle.EVehicleSubType.ApeHorde || hordeFromCountry.subType == Vehicle.EVehicleSubType.ApeHordeNoColony))
			{
				continue;
			}
			hordeFromCountry = World.instance.GetHordeToCountry(country);
			if (hordeFromCountry == null || hordeFromCountry.subType != Vehicle.EVehicleSubType.ApeHorde)
			{
				float num2 = 1f;
				if (localDisease2.apeTotalAlivePopulation > 100f)
				{
					num2 *= Mathf.Lerp(2f, 4f, Mathf.Clamp((localDisease2.apeTotalAlivePopulation - 100f) / 10000f, 0f, 1f));
				}
				if (country.urban)
				{
					num2 *= 0.75f;
				}
				list.Add(country);
				list2.Add(num2);
				num += num2;
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		float num3 = ModelUtils.FloatRand(0f, num);
		int num4 = -1;
		while (num3 > 0f)
		{
			num4++;
			num3 -= list2[num4];
		}
		if (num4 < 0)
		{
			num4 = 0;
		}
		return list[num4];
	}

	public Country GetSuitableVampireResearchLabCountry()
	{
		List<Country> list = new List<Country>();
		List<float> list2 = new List<float>();
		float num = 0f;
		bool flag = false;
		List<Vehicle> list3 = new List<Vehicle>(World.instance.GetVehicles());
		foreach (Country country in World.instance.countries)
		{
			LocalDisease localDisease = GetLocalDisease(country);
			if (!country.hasApeLab && country.apeLabStatus != EApeLabState.APE_LAB_DESTROYED && country.fortState == EFortState.FORT_NONE && ((!shadowDayDone) ? (country.healthyPercent + localDisease.infectedPercent) : country.healthyPercent) > 1E-05f)
			{
				float num2 = 1f;
				num2 *= Mathf.Max(country.healthyPercent * 2f, 0.01f);
				num2 *= 1f - country.deadPercent;
				if (shadowDay || shadowDayDone)
				{
					num2 *= 1f - country.infectedPercent + country.deadPercent;
				}
				if (country.diseaseNexus != null)
				{
					num2 *= 0.3f;
				}
				if (country.wealthy)
				{
					num2 *= 2f;
				}
				if (country.poverty)
				{
					num2 *= 0.5f;
				}
				if (localDisease.HasCastle)
				{
					num2 *= 0.7f;
				}
				if (country.apeNumDestroyedLabs < 1)
				{
					num2 *= 4f;
				}
				if (difficulty < 1 && country.infectedPercent > 0.01f)
				{
					num2 *= 2f;
				}
				if (difficulty > 1 && localDisease.HasCastle)
				{
					num2 *= 0.1f;
				}
				if (difficulty > 1 && country.infectedPercent > 0f)
				{
					num2 *= 0.5f;
				}
				if (difficulty < 1 && country.apeNumDestroyedLabs > 0)
				{
					num2 = 0f;
				}
				if (localDisease.zombiePopulation > 0)
				{
					num2 *= 0.5f;
				}
				list.Add(country);
				list2.Add(num2);
				num += num2;
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		float num3 = ModelUtils.FloatRand(0f, num);
		int num4 = -1;
		while (num3 > 0f)
		{
			num4++;
			num3 -= list2[num4];
		}
		if (num4 < 0)
		{
			num4 = 0;
		}
		return list[num4];
	}

	public void OnBonusIconHidden(BonusIcon bonusIcon)
	{
		if (bonusIcon.type == BonusIcon.EBonusIconType.CURE)
		{
			GetLocalDisease(bonusIcon.country).cureResearchAllocation += 0.5f;
		}
		else if (bonusIcon.type == BonusIcon.EBonusIconType.DNA)
		{
			dnaBubbleShowing = false;
		}
		else if (bonusIcon.type == BonusIcon.EBonusIconType.NEURAX)
		{
			wormBubbleHiddenStatus++;
		}
		if (bonusIcon.type == BonusIcon.EBonusIconType.APE_COLONY)
		{
			LocalDisease localDisease = GetLocalDisease(bonusIcon.country);
			localDisease.hasApeColonyBubble = false;
		}
		if (bonusIcon.type == BonusIcon.EBonusIconType.CASTLE)
		{
			numCastleBubblesWithoutTouch--;
		}
	}

	public bool CanSteal(BonusIcon bonusIcon)
	{
		return false;
	}

	public void StealBonusIcon(BonusIcon bonusIcon)
	{
		if (bonusIcon.type == BonusIcon.EBonusIconType.CURE)
		{
			bonusIcon.disease.GetLocalDisease(bonusIcon.country).cureResearchAllocation += 0.3f;
		}
		else if (bonusIcon.type == BonusIcon.EBonusIconType.DNA)
		{
			bonusIcon.disease.dnaBubbleShowing = false;
			bool flag = dnaBubbleShowing;
			OnBonusIconClicked(bonusIcon);
			dnaBubbleShowing = flag;
		}
	}

	private void CalculateTotals()
	{
		if (totalCalculatedTurn == turnNumber)
		{
			return;
		}
		totalCalculatedTurn = turnNumber;
		_totalZombieCurrent = (_totalInfectedCurrent = (_totalKilledCurrent = (_totalControlledInfectedCurrent = (_totalUncontrolledInfectedCurrent = (_totalInfectedApeCurrent = (_totalDeadApeCurrent = 0L))))));
		for (int i = 0; i < localDiseases.Count; i++)
		{
			_totalZombieCurrent += localDiseases[i].zombie;
			_totalInfectedCurrent += localDiseases[i].allInfected;
			_totalKilledCurrent += localDiseases[i].killedPopulation;
			_totalControlledInfectedCurrent += localDiseases[i].controlledInfected;
			_totalUncontrolledInfectedCurrent += localDiseases[i].uncontrolledInfected;
			if (diseaseType == EDiseaseType.SIMIAN_FLU)
			{
				_totalDeadApeCurrent += localDiseases[i].apeDeadPopulation;
				_totalInfectedApeCurrent += localDiseases[i].apeInfectedPopulation;
			}
		}
		_totalZombieCurrent += vampireHordeStash;
		_totalInfectedApeCurrent += apeHordeStash;
	}

	public long GetCurrentTotalZombie()
	{
		CalculateTotals();
		return _totalZombieCurrent;
	}

	public long GetCurrentTotalInfected()
	{
		CalculateTotals();
		return _totalInfectedCurrent;
	}

	public long GetCurrentTotalControlledInfected()
	{
		CalculateTotals();
		return _totalControlledInfectedCurrent;
	}

	public long GetCurrentTotalUncontrolledInfected()
	{
		CalculateTotals();
		return _totalUncontrolledInfectedCurrent;
	}

	public long GetCurrentTotalKilled()
	{
		CalculateTotals();
		return _totalKilledCurrent;
	}

	public long GetCurrentTotalDeadApes()
	{
		CalculateTotals();
		return _totalDeadApeCurrent;
	}

	public long GetCurrentTotalInfectedApes()
	{
		CalculateTotals();
		return _totalInfectedApeCurrent;
	}

	public List<Vampire> GetVampires(Country c)
	{
		List<Vampire> list = new List<Vampire>();
		for (int i = 0; i < vampires.Count; i++)
		{
			if (vampires[i].currentCountry == c)
			{
				list.Add(vampires[i]);
			}
		}
		return list;
	}

	public Vampire GetVampire(int id)
	{
		return vampires.Find((Vampire a) => a.id == id);
	}

	public Vampire GetClosestVampire(Country c, Vector3 hit)
	{
		List<Vampire> list = GetVampires(c);
		Vampire result = null;
		if (list.Count > 0)
		{
			float num = -1f;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].currentPosition.HasValue)
				{
					float num2 = Vector3.Distance(list[i].currentPosition.Value, hit);
					if (num < 0f || num2 < num)
					{
						num = num2;
						result = list[i];
					}
				}
			}
		}
		return result;
	}

	public float GetMaxVampireFlightDistance()
	{
		return Mathf.Max(4.0563383f, hordeWaterSpeed * 0.07042254f * 0.6f);
	}
}
