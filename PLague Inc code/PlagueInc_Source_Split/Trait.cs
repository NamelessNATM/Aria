// Extracted from Monolith
	public enum Trait
	{
		Arid,
		Humid,
		Cold,
		Hot,
		Rich,
		Poor,
		Urban,
		Rural,
		None
	}

	public string name;

	public string countryDescription;

	public string countryDescriptionExtended;

	public string airportPos;

	public string fortPos;

	public Vector3? apeColonyPosition;

	public Vector2 specialBuildingLocation;

	public Vector3? fortPosition;

	public Vector3? initialSpawnPosition;

	public List<GovernmentActionEvent> governmentActionEvents = new List<GovernmentActionEvent>();

	[NonSerialized]
	public Disease diseaseNexus;

	[NonSerialized]
	public Disease diseaseSuperCure;

	[NonSerialized]
	public List<TravelRoute> airRoutes = new List<TravelRoute>();

	[NonSerialized]
	public List<TravelRoute> seaRoutes = new List<TravelRoute>();

	[NonSerialized]
	public List<TravelRoute> apeMigrationRoutes = new List<TravelRoute>();

	[NonSerialized]
	public HashSet<Country> neighbours = new HashSet<Country>();

	[NonSerialized]
	public IDictionary<Country, float> neighbourDistance = new Dictionary<Country, float>();

	[NonSerialized]
	public List<LocalDisease> localDiseases = new List<LocalDisease>();

	internal IDictionary<int, PopulationPipe> pipes = new Dictionary<int, PopulationPipe>();

	[NonSerialized]
	public HashSet<string> actionsTaken = new HashSet<string>();

	public abstract int countryNumber { get; set; }

	public abstract float closedBorderOpacity { get; set; }

	public bool hasAirports
	{
		get
		{
			return airport;
		}
		set
		{
			airport = value;
		}
	}

	public abstract bool airport { get; set; }

	public abstract int startCountryEvoBonus { get; set; }

	public abstract long currentPopulation { get; set; }

	public abstract long originalPopulation { get; set; }

	public abstract long healthyPopulation { get; set; }

	public abstract long deadPopulation { get; set; }

	public abstract float publicOrder { get; set; }

	public abstract float importance { get; set; }

	public abstract float medicalBudget { get; set; }

	public abstract float basePopulationDensity { get; set; }

	public abstract bool isDestroyed { get; set; }

	public abstract bool wealthy { get; set; }

	public abstract bool poverty { get; set; }

	public abstract bool urban { get; set; }

	public abstract bool rural { get; set; }

	public abstract bool hot { get; set; }

	public abstract bool cold { get; set; }

	public abstract bool humid { get; set; }

	public abstract bool arid { get; set; }

	public float localHCombatStrength
	{
		get
		{
			return localHumanCombatStrength;
		}
		set
		{
			localHumanCombatStrength = value;
		}
	}

	public abstract float localHumanCombatStrength { get; set; }

	public float localHCombatStrengthMax
	{
		get
		{
			return localHumanCombatStrengthMax;
		}
		set
		{
			localHumanCombatStrengthMax = value;
		}
	}

	public abstract float localHumanCombatStrengthMax { get; set; }

	public abstract float battleVictoryCount { get; set; }

	public abstract bool fortWasDestroyed { get; set; }

	public abstract bool fortPlaneSpawned { get; set; }

	public abstract EFortState fortState { get; set; }

	public abstract float govLocalInfectiousness { get; set; }

	public abstract float govLocalCorpseTransmission { get; set; }

	public abstract float govLocalLethality { get; set; }

	public abstract float govLocalSeverity { get; set; }

	public abstract float govPublicOrder { get; set; }

	public abstract bool borderStatus { get; set; }

	public abstract bool airportStatus { get; set; }

	public abstract bool portStatus { get; set; }

	public abstract bool govActionsAllowed { get; set; }

	public abstract float deadPercent { get; set; }

	public abstract float infectedPercent { get; set; }

	public abstract float zombiePercent { get; set; }

	public abstract float healthyPercent { get; set; }

	public abstract bool hasPorts { get; set; }

	public abstract long totalZombie { get; set; }

	public abstract long totalInfected { get; set; }

	public abstract long healthyPopulationSusceptible { get; set; }

	public abstract long healthyPopulationImmune { get; set; }

	public abstract long apeOriginalPopulation { get; set; }

	public abstract EApeLabState apeLabStatus { get; set; }

	public abstract EApeColonyState apeColonyStatus { get; set; }

	public abstract int apeNumDestroyedLabs { get; set; }

	public abstract int apeNumDestroyedColonies { get; set; }

	public abstract bool apeHordeMoving { get; set; }

	public abstract float labDayCount { get; set; }

	public abstract float labCapacity { get; set; }

	public abstract float labDailyResearch { get; set; }

	public abstract float govLocalApeInfectiousness { get; set; }

	public abstract float govLocalApeLethality { get; set; }

	public abstract float localDanger { get; set; }

	public abstract int infectBoostCount { get; set; }

	public abstract int lethalBoostCount { get; set; }

	public abstract bool doubleInfected { get; set; }

	public abstract ECoopLabState coopLabStatus { get; set; }

	public abstract int coopLabDiseaseId { get; set; }

	public abstract string id { get; set; }

	public abstract bool isNuclear { get; set; }

	public virtual float myUninfected { get; set; }

	public virtual float myUninfectedPercentage { get; set; }

	public virtual float theirUninfected { get; set; }

	public virtual float theirUninfectedPercentage { get; set; }

	public virtual bool nuked { get; set; }

	public virtual string nukedBy { get; set; }

	public float zombieOrDeadPercent => zombiePercent + deadPercent;

	public long totalHealthy => healthyPopulation;

	public bool hasAirport => airport;

	public bool hasApeLab => apeLabStatus == EApeLabState.APE_LAB_ACTIVE || apeLabStatus == EApeLabState.APE_LAB_INACTIVE;

	public bool hasApeColony => apeColonyStatus == EApeColonyState.APE_COLONY_ALIVE;

	public long totalDead => deadPopulation;

	private long totalCurrentInfected
	{
		get
		{
			long num = 0L;
			for (int i = 0; i < localDiseases.Count; i++)
			{
				num += localDiseases[i].controlledInfected;
			}
			return num;
		}
	}

	private long totalCurrentZombie
	{
		get
		{
			long num = 0L;
			for (int i = 0; i < localDiseases.Count; i++)
			{
				num += localDiseases[i].zombie;
			}
			return num;
		}
	}

	public float totalSeverity
	{
		get
		{
			float num = 0f;
			for (int i = 0; i < localDiseases.Count; i++)
			{
				num += localDiseases[i].localSeverity;
			}
			return num;
		}
	}

	public EApeLabState ChangeApeLabState
	{
		set
		{
			ChangeApeLabStateF(value, force: true);
		}
	}

	public EApeColonyState ChangeApeColonyState
	{
		set
		{
			ChangeApeColonyStateF(value);
		}
	}

	public EFortState ChangeFortState
	{
		set
		{
			ChangeFortStateF(value);
		}
	}

	public Trait[] Traits
	{
		get
		{
			Trait[] array = new Trait[4];
			if (hot)
			{
				array[0] = Trait.Hot;
			}
			else if (cold)
			{
				array[0] = Trait.Cold;
			}
			else
			{
				array[0] = Trait.None;
			}
			if (arid)
			{
				array[1] = Trait.Arid;
			}
			else if (humid)
			{
				array[1] = Trait.Humid;
			}
			else
			{
				array[1] = Trait.None;
			}
			if (urban)
			{
				array[2] = Trait.Urban;
			}
			else if (rural)
			{
				array[2] = Trait.Rural;
			}
			else
			{
				array[2] = Trait.None;
			}
			if (wealthy)
			{
				array[3] = Trait.Rich;
			}
			else if (poverty)
			{
				array[3] = Trait.Poor;
			}
			else
			{
				array[3] = Trait.None;
			}
			return array;
		}
	}

	public abstract double TransferPopulation(double number, EPopulationType PT_from, Disease acting, EPopulationType PT_to, double defenderKillAttribution = 0.0);

	public abstract void GameUpdate();

	public abstract void VehicleArrived(Vehicle vehicle, int presetInt = -1);

	public abstract float DroneAttack(Disease d, bool colonyDestroyed, float presetFloat = -1f);

	public void AddNeighbour(Country c, float distance)
	{
		neighbours.Add(c);
		neighbourDistance[c] = distance;
	}

	public float GetDistance(Country c)
	{
		return neighbourDistance[c];
	}

	public void SetDistance(Country c, float dist)
	{
		neighbourDistance[c] = dist;
	}

	public virtual void Initialise()
	{
		localDiseases.Clear();
	}

	public void InitialiseSimian(Disease disease)
	{
	}

	public LocalDisease GetLocalDisease(Disease d)
	{
		for (int i = 0; i < localDiseases.Count; i++)
		{
			if (localDiseases[i].disease == d)
			{
				return localDiseases[i];
			}
		}
		return d?.CreateLocalDisease(this);
	}

	public void AddLocalDisease(LocalDisease ld)
	{
		localDiseases.Add(ld);
	}

	protected PopulationPipe GetCountryTransferPipe(Disease acting, Country destination, EPopulationType popType)
	{
		int key = (acting?.id ?? 0) + destination.countryNumber * 16 + countryNumber * 256 + (int)popType * 4096;
		if (World.instance.countryTransferPipes.ContainsKey(key))
		{
			PopulationPipe populationPipe = World.instance.countryTransferPipes[key];
			populationPipe.reverse = false;
			return populationPipe;
		}
		int key2 = (acting?.id ?? 0) + destination.countryNumber * 16 + countryNumber * 256;
		if (World.instance.countryTransferPipes.ContainsKey(key2))
		{
			PopulationPipe populationPipe2 = World.instance.countryTransferPipes[key2];
			populationPipe2.reverse = true;
			return populationPipe2;
		}
		PopulationPipe populationPipe3 = new PopulationPipe();
		World.instance.countryTransferPipes[key] = populationPipe3;
		return populationPipe3;
	}

	protected PopulationPipe GetPipe(Disease acting, EPopulationType PT_from, EPopulationType PT_to)
	{
		int key = (acting?.id ?? 0) + (int)PT_from * 16 + (int)PT_to * 256;
		if (pipes.ContainsKey(key))
		{
			PopulationPipe populationPipe = pipes[key];
			populationPipe.reverse = false;
			return populationPipe;
		}
		int key2 = (acting?.id ?? 0) + (int)PT_from * 256 + (int)PT_to * 16;
		if (pipes.ContainsKey(key2))
		{
			PopulationPipe populationPipe2 = pipes[key2];
			populationPipe2.reverse = true;
			return populationPipe2;
		}
		PopulationPipe populationPipe3 = new PopulationPipe();
		pipes[key] = populationPipe3;
		return populationPipe3;
	}

	public double TransferPopulation(double number, Country destinationCountry, EPopulationType popType, Disease acting)
	{
		PopulationPipe countryTransferPipe = GetCountryTransferPipe(acting, destinationCountry, popType);
		countryTransferPipe.Add(number);
		long num = (long)countryTransferPipe.val;
		double num2 = TransferPopulation(num, popType, acting, EPopulationType.NONE, 0.0);
		destinationCountry.TransferPopulation((double)num - num2, EPopulationType.NONE, acting, popType, 0.0);
		return num2;
	}

	public void SpawnCureIcon(Disease d)
	{
		World.instance.AddBonusIcon(new BonusIcon(d, this, BonusIcon.EBonusIconType.CURE));
		d.numCureBubblesWithoutTouch++;
	}

	public void SpawnNeuraxPlane(Country other, Disease controller)
	{
		Vehicle vehicle = Vehicle.Create();
		vehicle.type = Vehicle.EVehicleType.Airplane;
		vehicle.subType = Vehicle.EVehicleSubType.Neurax;
		LocalDisease localDisease = controller.GetLocalDisease(this);
		vehicle.AddInfected(controller, (int)Mathf.Min(localDisease.infectedPercent * (float)ModelUtils.IntRand(5, 1000) + 4f, (float)localDisease.allInfected / 4f));
		vehicle.SetRoute(this, other);
		World.instance.AddVehicle(vehicle);
	}

	public void ChangeApeLabStateF(EApeLabState state, bool force = false)
	{
		UnityEngine.Debug.Log(name + " change ape lab state to: " + state);
		if (apeLabStatus == state && !force)
		{
			return;
		}
		apeLabStatus = state;
		if (state == EApeLabState.APE_LAB_INACTIVE && World.instance.diseases[0].diseaseType == Disease.EDiseaseType.VAMPIRE)
		{
			World.instance.diseases[0].vampLabsCurrent++;
		}
		if (state == EApeLabState.APE_LAB_NONE && World.instance.diseases[0].diseaseType == Disease.EDiseaseType.VAMPIRE)
		{
			World.instance.diseases[0].vampLabsCurrent = Mathf.Max(World.instance.diseases[0].vampLabsCurrent - 1, 0);
		}
		World.instance.UpdateApeLab(this);
		if (state == EApeLabState.APE_LAB_DESTROYED)
		{
			apeNumDestroyedLabs++;
			if (World.instance.diseases[0].diseaseType == Disease.EDiseaseType.VAMPIRE)
			{
				World.instance.diseases[0].vampLabsDestroyed++;
			}
		}
	}

	public void ChangeApeColonyStateF(EApeColonyState state)
	{
		if (apeColonyStatus != state)
		{
			apeColonyStatus = state;
			World.instance.UpdateApeColony(this);
			if (state == EApeColonyState.APE_COLONY_DESTROYED)
			{
				apeNumDestroyedColonies++;
			}
		}
	}

	public void ChangeFortStateF(EFortState state)
	{
		if (fortState != state)
		{
			fortState = state;
			if (state == EFortState.FORT_ALIVE)
			{
				World.instance.AddFort(this);
			}
			if (state == EFortState.FORT_DESTROYED)
			{
				fortWasDestroyed = true;
			}
		}
	}

	public bool HasFort()
	{
		return fortState == EFortState.FORT_ALIVE;
	}

	public bool HasApeRampage()
	{
		for (int i = 0; i < localDiseases.Count; i++)
		{
			if (localDiseases[i].apeStatusRampage > 0)
			{
				return true;
			}
		}
		return false;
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
		if (string.IsNullOrEmpty(action.id))
		{
			UnityEngine.Debug.LogError(string.Concat("Action: ", action, " ", action.actionName, " has a blank ID"));
		}
		actionsTaken.Add(action.id);
		governmentActionEvents.Add(new GovernmentActionEvent(action.id, World.instance.DiseaseTurn));
	}

	public bool hasTrait(Trait trait)
	{
		if (trait == Trait.None)
		{
			return true;
		}
		Trait[] traits = Traits;
		foreach (Trait trait2 in traits)
		{
			if (trait == trait2)
			{
				return true;
			}
		}
		return false;
	}
}
public abstract class Disease
{
