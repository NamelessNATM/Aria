// Extracted from Monolith
public class CoopCountryData
{
	public int countryNumber = -1;

	public double closedBorderOpacity;

	public int _airport;

	public int startCountryEvoBonus;

	public long currentPopulation;

	public long originalPopulation;

	public long healthyPopulation;

	public long deadPopulation;

	public double publicOrder;

	public double importance;

	public double medicalBudget;

	public double basePopulationDensity;

	public int _isDestroyed;

	public int _wealthy;

	public int _poverty;

	public int _urban;

	public int _rural;

	public int _hot;

	public int _cold;

	public int _humid;

	public int _arid;

	public double localHumanCombatStrength;

	public double localHumanCombatStrengthMax;

	public double battleVictoryCount;

	public int _fortWasDestroyed;

	public int _fortPlaneSpawned;

	public EFortState fortState;

	public double govLocalInfectiousness;

	public double govLocalCorpseTransmission;

	public double govLocalLethality;

	public double govLocalSeverity;

	public double govPublicOrder;

	public int _borderStatus;

	public int _airportStatus;

	public int _portStatus;

	public int _govActionsAllowed;

	public double deadPercent;

	public double infectedPercent;

	public double zombiePercent;

	public double healthyPercent;

	public int _hasPorts;

	public long totalZombie;

	public long totalInfected;

	public long healthyPopulationSusceptible;

	public long healthyPopulationImmune;

	public long apeOriginalPopulation;

	public EApeLabState apeLabStatus;

	public EApeColonyState apeColonyStatus;

	public int apeNumDestroyedLabs;

	public int apeNumDestroyedColonies;

	public int _apeHordeMoving;

	public double labDayCount;

	public double labCapacity;

	public double labDailyResearch;

	public double govLocalApeInfectiousness;

	public double govLocalApeLethality;

	public double localDanger;

	public int infectBoostCount;

	public int lethalBoostCount;

	public bool doubleInfected;

	public ECoopLabState coopLabStatus;

	public int coopLabDiseaseId;

	public bool isNuclear;

	[MarshalAs(UnmanagedType.LPWStr)]
	public string id;

	public bool airport
	{
		get
		{
			return _airport != 0;
		}
		set
		{
			_airport = (value ? 1 : 0);
		}
	}

	public bool isDestroyed
	{
		get
		{
			return _isDestroyed != 0;
		}
		set
		{
			_isDestroyed = (value ? 1 : 0);
		}
	}

	public bool wealthy
	{
		get
		{
			return _wealthy != 0;
		}
		set
		{
			_wealthy = (value ? 1 : 0);
		}
	}

	public bool poverty
	{
		get
		{
			return _poverty != 0;
		}
		set
		{
			_poverty = (value ? 1 : 0);
		}
	}

	public bool urban
	{
		get
		{
			return _urban != 0;
		}
		set
		{
			_urban = (value ? 1 : 0);
		}
	}

	public bool rural
	{
		get
		{
			return _rural != 0;
		}
		set
		{
			_rural = (value ? 1 : 0);
		}
	}

	public bool hot
	{
		get
		{
			return _hot != 0;
		}
		set
		{
			_hot = (value ? 1 : 0);
		}
	}

	public bool cold
	{
		get
		{
			return _cold != 0;
		}
		set
		{
			_cold = (value ? 1 : 0);
		}
	}

	public bool humid
	{
		get
		{
			return _humid != 0;
		}
		set
		{
			_humid = (value ? 1 : 0);
		}
	}

	public bool arid
	{
		get
		{
			return _arid != 0;
		}
		set
		{
			_arid = (value ? 1 : 0);
		}
	}

	public bool fortWasDestroyed
	{
		get
		{
			return _fortWasDestroyed != 0;
		}
		set
		{
			_fortWasDestroyed = (value ? 1 : 0);
		}
	}

	public bool fortPlaneSpawned
	{
		get
		{
			return _fortPlaneSpawned != 0;
		}
		set
		{
			_fortPlaneSpawned = (value ? 1 : 0);
		}
	}

	public bool borderStatus
	{
		get
		{
			return _borderStatus != 0;
		}
		set
		{
			_borderStatus = (value ? 1 : 0);
		}
	}

	public bool airportStatus
	{
		get
		{
			return _airportStatus != 0;
		}
		set
		{
			_airportStatus = (value ? 1 : 0);
		}
	}

	public bool portStatus
	{
		get
		{
			return _portStatus != 0;
		}
		set
		{
			_portStatus = (value ? 1 : 0);
		}
	}

	public bool govActionsAllowed
	{
		get
		{
			return _govActionsAllowed != 0;
		}
		set
		{
			_govActionsAllowed = (value ? 1 : 0);
		}
	}

	public double zombieOrDeadPercent => zombiePercent + deadPercent;

	public bool hasPorts
	{
		get
		{
			return _hasPorts != 0;
		}
		set
		{
			_hasPorts = (value ? 1 : 0);
		}
	}

	public bool hasAirport => airport;

	public long totalHealthy => healthyPopulation;

	public bool hasApeLab => apeLabStatus == EApeLabState.APE_LAB_ACTIVE || apeLabStatus == EApeLabState.APE_LAB_INACTIVE;

	public bool hasApeColony => apeColonyStatus == EApeColonyState.APE_COLONY_ALIVE;

	public bool apeHordeMoving
	{
		get
		{
			return _apeHordeMoving != 0;
		}
		set
		{
			_apeHordeMoving = (value ? 1 : 0);
		}
	}
}
