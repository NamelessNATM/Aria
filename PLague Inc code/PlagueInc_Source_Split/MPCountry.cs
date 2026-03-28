// Extracted from Monolith
public class MPCountry : Country
{
	public List<GemEffect> activeGemEffects = new List<GemEffect>();

	public MPCountryData mData;

	private int ticksToNexusDnaSpawnTime;

	private Vehicle landedVehicle;

	public override int countryNumber
	{
		get
		{
			return mData.countryNumber;
		}
		set
		{
			mData.countryNumber = value;
		}
	}

	public override float closedBorderOpacity
	{
		get
		{
			return (float)mData.closedBorderOpacity;
		}
		set
		{
			mData.closedBorderOpacity = value;
		}
	}

	public override bool airport
	{
		get
		{
			return mData.airport;
		}
		set
		{
			mData.airport = value;
		}
	}

	public override int startCountryEvoBonus
	{
		get
		{
			return mData.startCountryEvoBonus;
		}
		set
		{
			mData.startCountryEvoBonus = value;
		}
	}

	public override long currentPopulation
	{
		get
		{
			return mData.currentPopulation;
		}
		set
		{
			mData.currentPopulation = value;
		}
	}

	public override long originalPopulation
	{
		get
		{
			return mData.originalPopulation;
		}
		set
		{
			mData.originalPopulation = value;
		}
	}

	public override long healthyPopulation
	{
		get
		{
			return mData.healthyPopulation;
		}
		set
		{
			mData.healthyPopulation = value;
		}
	}

	public override long deadPopulation
	{
		get
		{
			return mData.deadPopulation;
		}
		set
		{
			mData.deadPopulation = value;
		}
	}

	public override float publicOrder
	{
		get
		{
			return (float)mData.publicOrder;
		}
		set
		{
			mData.publicOrder = value;
		}
	}

	public override float importance
	{
		get
		{
			return (float)mData.importance;
		}
		set
		{
			mData.importance = value;
		}
	}

	public override float medicalBudget
	{
		get
		{
			return (float)mData.medicalBudget;
		}
		set
		{
			mData.medicalBudget = value;
		}
	}

	public override float basePopulationDensity
	{
		get
		{
			return (float)mData.basePopulationDensity;
		}
		set
		{
			mData.basePopulationDensity = value;
		}
	}

	public override bool isDestroyed
	{
		get
		{
			return mData.isDestroyed;
		}
		set
		{
			mData.isDestroyed = value;
		}
	}

	public override bool wealthy
	{
		get
		{
			return mData.wealthy;
		}
		set
		{
			mData.wealthy = value;
		}
	}

	public override bool poverty
	{
		get
		{
			return mData.poverty;
		}
		set
		{
			mData.poverty = value;
		}
	}

	public override bool urban
	{
		get
		{
			return mData.urban;
		}
		set
		{
			mData.urban = value;
		}
	}

	public override bool rural
	{
		get
		{
			return mData.rural;
		}
		set
		{
			mData.rural = value;
		}
	}

	public override bool hot
	{
		get
		{
			return mData.hot;
		}
		set
		{
			mData.hot = value;
		}
	}

	public override bool cold
	{
		get
		{
			return mData.cold;
		}
		set
		{
			mData.cold = value;
		}
	}

	public override bool humid
	{
		get
		{
			return mData.humid;
		}
		set
		{
			mData.humid = value;
		}
	}

	public override bool arid
	{
		get
		{
			return mData.arid;
		}
		set
		{
			mData.arid = value;
		}
	}

	public override float localHumanCombatStrength
	{
		get
		{
			return (float)mData.localHumanCombatStrength;
		}
		set
		{
			mData.localHumanCombatStrength = value;
		}
	}

	public override float localHumanCombatStrengthMax
	{
		get
		{
			return (float)mData.localHumanCombatStrengthMax;
		}
		set
		{
			mData.localHumanCombatStrengthMax = value;
		}
	}

	public override float battleVictoryCount
	{
		get
		{
			return (float)mData.battleVictoryCount;
		}
		set
		{
			mData.battleVictoryCount = value;
		}
	}

	public override bool fortWasDestroyed
	{
		get
		{
			return mData.fortWasDestroyed;
		}
		set
		{
			mData.fortWasDestroyed = value;
		}
	}

	public override bool fortPlaneSpawned
	{
		get
		{
			return mData.fortPlaneSpawned;
		}
		set
		{
			mData.fortPlaneSpawned = value;
		}
	}

	public override EFortState fortState
	{
		get
		{
			return mData.fortState;
		}
		set
		{
			mData.fortState = value;
		}
	}

	public override float govLocalInfectiousness
	{
		get
		{
			return (float)mData.govLocalInfectiousness;
		}
		set
		{
			mData.govLocalInfectiousness = value;
		}
	}

	public override float govLocalCorpseTransmission
	{
		get
		{
			return (float)mData.govLocalCorpseTransmission;
		}
		set
		{
			mData.govLocalCorpseTransmission = value;
		}
	}

	public override float govLocalLethality
	{
		get
		{
			return (float)mData.govLocalLethality;
		}
		set
		{
			mData.govLocalLethality = value;
		}
	}

	public override float govLocalSeverity
	{
		get
		{
			return (float)mData.govLocalSeverity;
		}
		set
		{
			mData.govLocalSeverity = value;
		}
	}

	public override float govPublicOrder
	{
		get
		{
			return (float)mData.govPublicOrder;
		}
		set
		{
			mData.govPublicOrder = value;
		}
	}

	public override bool borderStatus
	{
		get
		{
			return mData.borderStatus;
		}
		set
		{
			mData.borderStatus = value;
		}
	}

	public override bool airportStatus
	{
		get
		{
			return mData.airportStatus;
		}
		set
		{
			mData.airportStatus = value;
		}
	}

	public override bool portStatus
	{
		get
		{
			return mData.portStatus;
		}
		set
		{
			mData.portStatus = value;
		}
	}

	public override bool govActionsAllowed
	{
		get
		{
			return mData.govActionsAllowed;
		}
		set
		{
			mData.govActionsAllowed = value;
		}
	}

	public override float deadPercent
	{
		get
		{
			return (float)mData.deadPercent;
		}
		set
		{
			mData.deadPercent = value;
		}
	}

	public override float infectedPercent
	{
		get
		{
			return (float)mData.infectedPercent;
		}
		set
		{
			mData.infectedPercent = value;
		}
	}

	public override float zombiePercent
	{
		get
		{
			return (float)mData.zombiePercent;
		}
		set
		{
			mData.zombiePercent = value;
		}
	}

	public override float healthyPercent
	{
		get
		{
			return (float)mData.healthyPercent;
		}
		set
		{
			mData.healthyPercent = value;
		}
	}

	public override bool hasPorts
	{
		get
		{
			return mData.hasPorts;
		}
		set
		{
			mData.hasPorts = value;
		}
	}

	public override long totalZombie
	{
		get
		{
			return mData.totalZombie;
		}
		set
		{
			mData.totalZombie = value;
		}
	}

	public override long totalInfected
	{
		get
		{
			return mData.totalInfected;
		}
		set
		{
			mData.totalInfected = value;
		}
	}

	public override long healthyPopulationSusceptible
	{
		get
		{
			return mData.healthyPopulationSusceptible;
		}
		set
		{
			mData.healthyPopulationSusceptible = value;
		}
	}

	public override long healthyPopulationImmune
	{
		get
		{
			return mData.healthyPopulationImmune;
		}
		set
		{
			mData.healthyPopulationImmune = value;
		}
	}

	public override long apeOriginalPopulation
	{
		get
		{
			return mData.apeOriginalPopulation;
		}
		set
		{
			mData.apeOriginalPopulation = value;
		}
	}

	public override EApeLabState apeLabStatus
	{
		get
		{
			return mData.apeLabStatus;
		}
		set
		{
			mData.apeLabStatus = value;
		}
	}

	public override EApeColonyState apeColonyStatus
	{
		get
		{
			return mData.apeColonyStatus;
		}
		set
		{
			mData.apeColonyStatus = value;
		}
	}

	public override int apeNumDestroyedLabs
	{
		get
		{
			return mData.apeNumDestroyedLabs;
		}
		set
		{
			mData.apeNumDestroyedLabs = value;
		}
	}

	public override int apeNumDestroyedColonies
	{
		get
		{
			return mData.apeNumDestroyedColonies;
		}
		set
		{
			mData.apeNumDestroyedColonies = value;
		}
	}

	public override bool apeHordeMoving
	{
		get
		{
			return mData.apeHordeMoving;
		}
		set
		{
			mData.apeHordeMoving = value;
		}
	}

	public override float labDayCount
	{
		get
		{
			return (float)mData.labDayCount;
		}
		set
		{
			mData.labDayCount = value;
		}
	}

	public override float labCapacity
	{
		get
		{
			return (float)mData.labCapacity;
		}
		set
		{
			mData.labCapacity = value;
		}
	}

	public override float labDailyResearch
	{
		get
		{
			return (float)mData.labDailyResearch;
		}
		set
		{
			mData.labDailyResearch = value;
		}
	}

	public override float govLocalApeInfectiousness
	{
		get
		{
			return (float)mData.govLocalApeInfectiousness;
		}
		set
		{
			mData.govLocalApeInfectiousness = value;
		}
	}

	public override float govLocalApeLethality
	{
		get
		{
			return (float)mData.govLocalApeLethality;
		}
		set
		{
			mData.govLocalApeLethality = value;
		}
	}

	public override float localDanger
	{
		get
		{
			return (float)mData.localDanger;
		}
		set
		{
			mData.localDanger = value;
		}
	}

	public override int infectBoostCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public override int lethalBoostCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public override bool doubleInfected
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override ECoopLabState coopLabStatus
	{
		get
		{
			return ECoopLabState.COOP_LAB_NONE;
		}
		set
		{
		}
	}

	public override int coopLabDiseaseId
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public override bool isNuclear
	{
		get
		{
			return mData.isNuclear;
		}
		set
		{
			mData.isNuclear = value;
		}
	}

	public override string id
	{
		get
		{
			return mData.id;
		}
		set
		{
			mData.id = value;
		}
	}

	public bool isAnyNexus
	{
		get
		{
			return diseaseNexus != null;
		}
		set
		{
		}
	}

	public MPCountry()
	{
		mData = new MPCountryData();
	}

	public void AddGem(GemEffect effect)
	{
		activeGemEffects.Add(effect);
	}

	public void RemoveGem(GemEffect effect)
	{
		activeGemEffects.Remove(effect);
	}

	public static void TestLibrary()
	{
		MPCountryData mPCountryData = new MPCountryData();
		MPCountryData mPCountryData2 = new MPCountryData();
		mPCountryData2.id = (mPCountryData.id = "wibble");
		mPCountryData2.totalZombie = (mPCountryData.totalZombie = 9912318237L);
		mPCountryData2.battleVictoryCount = (mPCountryData.battleVictoryCount = 0.5);
		bool flag2 = (mPCountryData.urban = true);
		mPCountryData2.urban = flag2;
		mPCountryData2.publicOrder = (mPCountryData.publicOrder = 0.699999988079071);
		flag2 = (mPCountryData.airport = false);
		mPCountryData2.airport = flag2;
		mPCountryData2.apeColonyStatus = (mPCountryData.apeColonyStatus = EApeColonyState.APE_COLONY_ALIVE);
		mPCountryData2.labDailyResearch = (mPCountryData.labDailyResearch = 124.0);
		mPCountryData2.localDanger = (mPCountryData.localDanger = 20.0);
		mPCountryData2.totalZombie /= 10L;
		mPCountryData2.battleVictoryCount += 0.10000000149011612;
		mPCountryData2.urban = false;
		mPCountryData2.publicOrder -= 0.06999000161886215;
		mPCountryData2.airport = true;
		mPCountryData2.apeColonyStatus = EApeColonyState.APE_COLONY_DESTROYED;
		mPCountryData2.labDailyResearch += 19.0;
		mPCountryData2.localDanger -= 2.0;
		MPCountryExternal.CountryTest(mPCountryData);
		if (mPCountryData2.totalZombie != mPCountryData.totalZombie)
		{
			UnityEngine.Debug.LogWarning("COUNTRY TEST 1 FAIL: " + mPCountryData2.totalZombie + " != " + mPCountryData.totalZombie);
		}
		else
		{
			UnityEngine.Debug.Log("COUNTRY TEST 1 SUCCESS");
		}
		if (mPCountryData2.battleVictoryCount != mPCountryData.battleVictoryCount)
		{
			UnityEngine.Debug.LogWarning("COUNTRY TEST 2 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("COUNTRY TEST 2 SUCCESS");
		}
		if (mPCountryData.urban != mPCountryData2.urban)
		{
			UnityEngine.Debug.LogWarning("COUNTRY TEST 3 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("COUNTRY TEST 3 SUCCESS");
		}
		if (mPCountryData.publicOrder != mPCountryData2.publicOrder)
		{
			UnityEngine.Debug.LogWarning("COUNTRY TEST 4 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("COUNTRY TEST 4 SUCCESS");
		}
		if (mPCountryData.airport != mPCountryData2.airport)
		{
			UnityEngine.Debug.LogWarning("COUNTRY TEST 5 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("COUNTRY TEST 5 SUCCESS");
		}
		if (mPCountryData.labDailyResearch != mPCountryData2.labDailyResearch)
		{
			UnityEngine.Debug.LogWarning("COUNTRY TEST 6 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("COUNTRY TEST 6 SUCCESS");
		}
		if (mPCountryData.apeColonyStatus != mPCountryData2.apeColonyStatus)
		{
			UnityEngine.Debug.LogWarning("COUNTRY TEST 7 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("COUNTRY TEST 7 SUCCESS");
		}
		if (mPCountryData.localDanger != mPCountryData2.localDanger)
		{
			UnityEngine.Debug.LogWarning("COUNTRY TEST 8 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("COUNTRY TEST 8 SUCCESS");
		}
	}

	public override void Initialise()
	{
		base.Initialise();
		localDiseases.Clear();
		mData.healthyPopulation = mData.originalPopulation;
		mData.publicOrder = 1.0;
		mData.govActionsAllowed = true;
		MPCountryData mPCountryData = mData;
		bool flag = true;
		mData.portStatus = flag;
		flag = flag;
		mData.airportStatus = flag;
		mPCountryData.borderStatus = flag;
	}

	public void TransferAllInfected(Disease acting, Disease target)
	{
		LocalDisease localDisease = GetLocalDisease(acting);
		LocalDisease localDisease2 = GetLocalDisease(target);
		localDisease2.controlledInfected += localDisease.controlledInfected;
		localDisease2.uncontrolledInfected = 0L;
		localDisease.controlledInfected = 0L;
		localDisease.uncontrolledInfected = 0L;
	}

	public override double TransferPopulation(double number, EPopulationType PT_from, Disease acting, EPopulationType PT_to, double defenderKillAttribution = 0.0)
	{
		if (((MPWorld)World.instance).allowMultipleInfections)
		{
			return TransferPopulationMultipleInfection(number, PT_from, acting, PT_to, defenderKillAttribution);
		}
		return TransferPopulationSingleInfection(number, PT_from, acting, PT_to);
	}

	public double TransferPopulationSingleInfection(double number, EPopulationType PT_from, Disease acting, EPopulationType PT_to)
	{
		long num = (long)number;
		if (number < 0.0)
		{
			EPopulationType ePopulationType = PT_from;
			PT_from = PT_to;
			PT_to = ePopulationType;
			number = 0.0 - number;
		}
		LocalDisease localDisease = null;
		if (acting != null)
		{
			localDisease = acting.GetLocalDisease(this);
		}
		if (PT_to == EPopulationType.INFECTED && localDisease.allInfected == 0L && number > 0.0)
		{
			UnityEngine.Debug.Log(acting.name + " just transferred: " + number + " in " + id);
		}
		PopulationPipe pipe = GetPipe(acting, PT_from, PT_to);
		pipe.Add(number);
		num = (long)pipe.val;
		if (num > 0)
		{
			pipe.Add(-num);
		}
		else
		{
			num = 0L;
		}
		long num2 = 0L;
		if (num != 0L)
		{
			if (PT_from == EPopulationType.NONE)
			{
				mData.originalPopulation += num;
			}
			switch (PT_from)
			{
			case EPopulationType.HEALTHY:
				if (num > mData.healthyPopulation)
				{
					num2 = num - mData.healthyPopulation;
					num = mData.healthyPopulation;
				}
				mData.healthyPopulation -= num;
				break;
			case EPopulationType.DEAD:
				if (num > mData.deadPopulation)
				{
					num2 = num - mData.deadPopulation;
					num = mData.deadPopulation;
				}
				mData.deadPopulation -= num;
				if (num > localDisease.killedPopulation)
				{
					localDisease.killedPopulation = 0L;
				}
				else
				{
					localDisease.killedPopulation -= num;
				}
				break;
			case EPopulationType.INFECTED:
				if (num > localDisease.controlledInfected)
				{
					num2 = num - localDisease.controlledInfected;
					num = localDisease.controlledInfected;
				}
				localDisease.controlledInfected -= num;
				break;
			default:
				UnityEngine.Debug.LogError("UNHANDLED 'from' POP TYPE: " + PT_from);
				break;
			case EPopulationType.NONE:
				break;
			}
			switch (PT_to)
			{
			case EPopulationType.HEALTHY:
				mData.healthyPopulation += num;
				break;
			case EPopulationType.DEAD:
				mData.deadPopulation += num;
				localDisease.killedPopulation += num;
				break;
			case EPopulationType.INFECTED:
				localDisease.controlledInfected += num;
				break;
			case EPopulationType.NONE:
				mData.originalPopulation -= num;
				break;
			default:
				UnityEngine.Debug.LogError("UNHANDLED 'to' POP TYPE: " + PT_to);
				break;
			}
		}
		return num2;
	}

	public double TransferPopulationMultipleInfection(double number, EPopulationType PT_from, Disease acting, EPopulationType PT_to, double defenderKillAttribution = 0.0)
	{
		if (number < 0.0)
		{
			EPopulationType ePopulationType = PT_from;
			PT_from = PT_to;
			PT_to = ePopulationType;
			number = 0.0 - number;
		}
		MPDisease mPDisease = acting as MPDisease;
		MPLocalDisease mPLocalDisease = (MPLocalDisease)GetLocalDisease(mPDisease);
		MPDisease mPDisease2 = World.instance.diseases.Find((Disease a) => a != acting) as MPDisease;
		MPLocalDisease mPLocalDisease2 = (MPLocalDisease)GetLocalDisease(mPDisease2);
		PopulationPipe pipe = GetPipe(acting, PT_from, PT_to);
		pipe.Add(number);
		long num = (long)pipe.val;
		if (num > 0)
		{
			pipe.Add(-num);
		}
		else
		{
			num = 0L;
		}
		if (num == 0L)
		{
			return 0.0;
		}
		long num2 = 0L;
		long num3 = 0L;
		long num4 = 0L;
		long num5 = 0L;
		long num6 = 0L;
		if (PT_from == EPopulationType.NONE)
		{
			originalPopulation += num;
		}
		switch (PT_from)
		{
		case EPopulationType.HEALTHY:
			if (PT_to == EPopulationType.INFECTED && mPLocalDisease.immuneShockCounter > 0)
			{
				float num10 = ((mPLocalDisease2.controlledInfected + mPLocalDisease2.uncontrolledInfected <= 0) ? 1.7f : 4f);
				num = ModelUtils.RoundToLong((float)num * num10);
			}
			if (num > mPLocalDisease.uninfectedPopulation)
			{
				num = mPLocalDisease.uninfectedPopulation;
			}
			if (PT_to == EPopulationType.INFECTED)
			{
				double num11 = 0.0;
				if (mPLocalDisease.uninfectedPopulation > 0)
				{
					num11 = Mathf.Clamp01((float)healthyPopulation / (1f * (float)mPLocalDisease.uninfectedPopulation));
				}
				num6 = ModelUtils.RoundToLong((double)num * num11);
				if (num6 > num)
				{
					num6 = num;
				}
				if (num6 > healthyPopulation)
				{
					num2 = num6 - healthyPopulation;
					num6 = healthyPopulation;
				}
				num3 = num - num6;
				if (num3 > 0)
				{
					long num12 = mPLocalDisease2.controlledInfected - mPLocalDisease.uncontrolledInfected;
					if (num12 < 0)
					{
						num12 = 0L;
					}
					if (num3 > num12)
					{
						num2 = num3 - num12;
						num3 = num12;
					}
					float num13 = mPDisease.NonControlInfectAttack + mPLocalDisease.LocalNonControlInfectAttack;
					float num14 = num13 - mPDisease2.ControlInfectDefence;
					num3 = ModelUtils.RoundToLong((double)num3 * (double)Mathf.Clamp(mPDisease.NonControlInfectMod + ((!(num14 > 0f)) ? 1f : 2f) * num14, 0.01f, 10f));
					if (num3 < 0)
					{
						UnityEngine.Debug.LogError(name + " negative uncontrolled change: " + num3 + " after attack");
						num3 = 0L;
					}
					if (num3 > num12)
					{
						num3 = num12;
					}
				}
				if (healthyPopulation - num6 < 0)
				{
					UnityEngine.Debug.LogError(name + " NEGATIVE UNINFECTED?");
				}
				healthyPopulation -= num6;
			}
			else
			{
				num6 = num;
				if (num6 > healthyPopulation)
				{
					num2 = num6 - healthyPopulation;
					num6 = healthyPopulation;
				}
				if (healthyPopulation - num6 < 0)
				{
					UnityEngine.Debug.LogError(name + " NEGATIVE UNINFECTED?");
					healthyPopulation = 0L;
				}
				else
				{
					healthyPopulation -= num6;
				}
			}
			break;
		case EPopulationType.INFECTED:
		{
			if (num > mPLocalDisease.uncontrolledInfected + mPLocalDisease.controlledInfected)
			{
				num = mPLocalDisease.uncontrolledInfected + mPLocalDisease.controlledInfected;
			}
			double num9 = 0.0;
			if (mPLocalDisease.uncontrolledInfected + mPLocalDisease.controlledInfected > 0)
			{
				num9 = Mathf.Clamp01((float)mPLocalDisease.uncontrolledInfected / (1f * (float)(mPLocalDisease.uncontrolledInfected + mPLocalDisease.controlledInfected)));
			}
			num3 = ModelUtils.RoundToLong((double)num * num9);
			num4 = num - num3;
			num2 = 0L;
			if (num3 > mPLocalDisease.uncontrolledInfected)
			{
				num2 = num3 - mPLocalDisease.uncontrolledInfected;
				num3 = mPLocalDisease.uncontrolledInfected;
			}
			if (num4 > mPLocalDisease.controlledInfected)
			{
				num4 = mPLocalDisease.controlledInfected;
			}
			if (num4 + num5 > mPLocalDisease.controlledInfected)
			{
				num5 = mPLocalDisease.controlledInfected - num4;
			}
			num = 0L;
			break;
		}
		case EPopulationType.INFECTED_SHARED:
		{
			if (num > mPLocalDisease.uncontrolledInfected + mPLocalDisease.controlledInfected)
			{
				num = mPLocalDisease.uncontrolledInfected + mPLocalDisease.controlledInfected;
			}
			long num7 = mPLocalDisease.uncontrolledInfected + mPLocalDisease2.uncontrolledInfected;
			if (num > num7)
			{
				num = num7;
			}
			long uncontrolledInfected = mPLocalDisease2.uncontrolledInfected;
			double num8 = 1.0;
			if (num7 > 0)
			{
				num8 = (float)mPLocalDisease.uncontrolledInfected / (1f * (float)num7);
			}
			num3 = ModelUtils.RoundToLong((double)num * num8);
			if (num3 > mPLocalDisease.uncontrolledInfected)
			{
				num3 = mPLocalDisease.uncontrolledInfected;
			}
			num4 = num - num3;
			if (num4 > uncontrolledInfected)
			{
				num2 = num4 - uncontrolledInfected;
				num4 = uncontrolledInfected;
			}
			num3 += num2;
			num2 = 0L;
			if (num3 > mPLocalDisease.uncontrolledInfected)
			{
				num2 = num3 - mPLocalDisease.uncontrolledInfected;
				num3 = mPLocalDisease.uncontrolledInfected;
			}
			num = 0L;
			break;
		}
		case EPopulationType.DEAD:
			if (num > deadPopulation)
			{
				num2 = num - deadPopulation;
				num = deadPopulation;
			}
			deadPopulation -= num;
			if (num > mPLocalDisease.killedPopulation)
			{
				num = mPLocalDisease.killedPopulation;
			}
			mPLocalDisease.killedPopulation -= num;
			num6 = num;
			break;
		default:
			UnityEngine.Debug.LogError("UNHANDLED 'from' POP TYPE: " + PT_from);
			break;
		case EPopulationType.NONE:
			break;
		}
		long num15 = num6 + num4 + num3;
		switch (PT_to)
		{
		case EPopulationType.HEALTHY:
		{
			if (PT_from != EPopulationType.INFECTED && PT_from != EPopulationType.INFECTED_SHARED)
			{
				break;
			}
			long num16 = num4;
			if (num4 > 0 && mPLocalDisease.controlledInfected > 0)
			{
				for (int i = 0; i < localDiseases.Count; i++)
				{
					LocalDisease localDisease = localDiseases[i];
					if (localDisease != mPLocalDisease)
					{
						long num17 = num16;
						if (num17 > localDisease.uncontrolledInfected)
						{
							num17 = localDisease.uncontrolledInfected;
						}
						localDisease.controlledInfected += num17;
						localDisease.uncontrolledInfected -= num17;
						num16 -= num17;
					}
				}
			}
			mPLocalDisease.controlledInfected -= num4;
			mPLocalDisease.uncontrolledInfected -= num3;
			if (num4 == 0L || num3 == 0L)
			{
			}
			if (num16 > 0)
			{
				healthyPopulation += num16;
			}
			break;
		}
		case EPopulationType.DEAD:
		{
			if ((PT_from == EPopulationType.INFECTED || PT_from == EPopulationType.INFECTED_SHARED) && num15 > 0)
			{
				if (World.instance.diseases.Count > 2)
				{
					UnityEngine.Debug.LogError("ERROR! Control/Uncontrolled infection population transfer not supported for >2 players. Refactor!");
				}
				long controlledInfected = mPLocalDisease.controlledInfected;
				mPLocalDisease.controlledInfected -= num4;
				mPLocalDisease.uncontrolledInfected -= num3;
				long num18 = 0L;
				long num19 = 0L;
				if (localDiseases.Count > 1)
				{
					if (num5 > mPLocalDisease2.uncontrolledInfected)
					{
						num5 = mPLocalDisease2.uncontrolledInfected;
					}
					mPLocalDisease2.uncontrolledInfected -= num5;
					num18 = num3;
					if (num18 > mPLocalDisease2.controlledInfected)
					{
						num18 = mPLocalDisease2.controlledInfected;
					}
					mPLocalDisease2.controlledInfected -= num18;
					num19 = num4;
					if (mPLocalDisease2.uncontrolledInfected < controlledInfected && PT_from != EPopulationType.INFECTED_SHARED)
					{
						num19 = (long)((double)(num19 * mPLocalDisease2.uncontrolledInfected) * 1.0 / (double)controlledInfected);
					}
					if (num19 > mPLocalDisease2.uncontrolledInfected)
					{
						UnityEngine.Debug.LogError("Wanted to remove " + num19 + " uncontrolled from " + mPLocalDisease2.diseaseID + " but only " + mPLocalDisease2.uncontrolledInfected + " left");
						num19 = mPLocalDisease2.uncontrolledInfected;
					}
					mPLocalDisease2.uncontrolledInfected -= num19;
					long num20 = (long)(defenderKillAttribution * (double)num15);
					if (defenderKillAttribution > 0.0)
					{
						mPLocalDisease2.killedPopulation += num20;
					}
					if (mPLocalDisease2.uncontrolledInfected > mPLocalDisease.controlledInfected)
					{
						UnityEngine.Debug.LogError(string.Concat(name, " defender has more uncontrolled than attacker has controlled: ", mPLocalDisease2.uncontrolledInfected, " UC ", mPLocalDisease.controlledInfected, " transferring :", PT_from, " to ", PT_to, " num: ", number, " attacker: ", mPLocalDisease.disease.name));
					}
				}
			}
			if (num15 < 0)
			{
				UnityEngine.Debug.LogError(string.Concat("NEGATIVE ALL CHANGED FOR DEAD? ", num15, " controlled: ", num4, " shared: ", num5, " uncontrolled: ", num3, " FROM: ", PT_from, " to ", PT_to, " number: ", number));
			}
			deadPopulation += num15;
			long num21 = (long)(defenderKillAttribution * (double)num15);
			mPLocalDisease.killedPopulation += num15 - num21;
			break;
		}
		case EPopulationType.INFECTED:
			if (num3 < 0)
			{
				UnityEngine.Debug.LogError(string.Concat(name, " uncontrolled change < 0 attacker: ", mPLocalDisease.disease.name, " fROM: ", PT_from, " to ", PT_to, " number:", number));
			}
			mPLocalDisease.controlledInfected += num6;
			mPLocalDisease.uncontrolledInfected += num3;
			break;
		case EPopulationType.NONE:
			originalPopulation -= num15;
			break;
		default:
			UnityEngine.Debug.LogError("UNHANDLED 'to' POP TYPE: " + PT_to);
			break;
		}
		return num2;
	}

	public double TransferInfected(double number, Disease acting)
	{
		long num = (long)number;
		MPDisease d = acting as MPDisease;
		MPLocalDisease mPLocalDisease = (MPLocalDisease)GetLocalDisease(d);
		PopulationPipe pipe = GetPipe(acting, EPopulationType.HEALTHY, EPopulationType.INFECTED);
		pipe.Add(number);
		num = (long)pipe.val;
		if (num > 0)
		{
			pipe.Add(-num);
		}
		else
		{
			num = 0L;
		}
		long num2 = 0L;
		if (num > mPLocalDisease.uninfectedPopulation)
		{
			num2 = num - mPLocalDisease.uninfectedPopulation;
			num = mPLocalDisease.uninfectedPopulation;
		}
		double num3 = 0.0;
		if (mPLocalDisease.uninfectedPopulation > 0)
		{
			num3 = Mathf.Clamp01((float)healthyPopulation / (1f * (float)mPLocalDisease.uninfectedPopulation));
		}
		long num4 = ModelUtils.RoundToLong(num3 * (double)num);
		if (num4 > num)
		{
			num4 = num;
		}
		long num5 = num - num4;
		if (healthyPopulation - num4 < 0)
		{
			UnityEngine.Debug.Log("Blah");
			healthyPopulation = 0L;
		}
		else
		{
			healthyPopulation -= num4;
		}
		MPDisease d2 = World.instance.diseases.Find((Disease a) => a != acting) as MPDisease;
		MPLocalDisease mPLocalDisease2 = (MPLocalDisease)GetLocalDisease(d2);
		if (mPLocalDisease2 != null)
		{
			if (num5 + mPLocalDisease.uncontrolledInfected > mPLocalDisease2.controlledInfected)
			{
				num5 = mPLocalDisease2.controlledInfected - mPLocalDisease.uncontrolledInfected;
			}
		}
		else
		{
			num5 = 0L;
		}
		mPLocalDisease.controlledInfected += num4;
		mPLocalDisease.uncontrolledInfected += num5;
		return num2;
	}

	public void CountryLethalAttack(double killed, Disease acting)
	{
		MPDisease mPDisease = acting as MPDisease;
		MPLocalDisease mPLocalDisease = (MPLocalDisease)GetLocalDisease(mPDisease);
		MPDisease mPDisease2 = (MPDisease)((World.instance.GetDisease(0) != acting) ? World.instance.GetDisease(0) : World.instance.GetDisease(1));
		long num = mPLocalDisease.uncontrolledInfected + ((MPLocalDisease)GetLocalDisease(mPDisease2)).uncontrolledInfected;
		double num2 = 0.0;
		if (totalInfected > 0)
		{
			num2 = 1f * (float)num / (float)totalInfected;
		}
		long num3 = (long)(killed * num2);
		float num4 = mPDisease.NonControlLethalAttack - mPDisease2.ControlLethalDefence;
		long num5 = ModelUtils.RoundToLong((double)num3 * (double)Mathf.Clamp(mPDisease.NonControlLethalMod + ((!(num4 > 0f)) ? 1f : 2f) * num4, 0.01f, 10f));
		if (num5 > 0)
		{
			TransferPopulationMultipleInfection(num5, EPopulationType.INFECTED_SHARED, acting, EPopulationType.DEAD, 0.0);
		}
	}

	public void CountryImmuneShock(Disease acting)
	{
		MPLocalDisease mPLocalDisease = (MPLocalDisease)GetLocalDisease(acting);
		float num = 10f * Mathf.Pow(mPLocalDisease.immuneShockCounter, 3f) * 0.25f * Mathf.Max(1f, Mathf.Pow(acting.globalLethalityMax, 2f)) * ModelUtils.FloatRand(0.9f, 1.1f);
		if (num > 0f)
		{
			float num2 = ModelUtils.FloatRand(0.45f, 0.55f);
			TransferPopulationMultipleInfection(num, EPopulationType.INFECTED_SHARED, acting, EPopulationType.DEAD, num2);
		}
	}

	public void CountryBenignMimic(Disease acting)
	{
		MPLocalDisease mPLocalDisease = (MPLocalDisease)GetLocalDisease(acting);
		if (mPLocalDisease.benignMimicCounter > 0)
		{
			mPLocalDisease.localCureResearch = 0f;
		}
		else
		{
			if (!(deadPercent < 1f))
			{
				return;
			}
			for (int i = 0; i < localDiseases.Count; i++)
			{
				MPLocalDisease mPLocalDisease2 = (MPLocalDisease)localDiseases[i];
				if (mPLocalDisease != mPLocalDisease2 && mPLocalDisease2.benignMimicCounter > 0)
				{
					float a = (float)(mPLocalDisease2.controlledInfected - mPLocalDisease.uncontrolledInfected) / (float)originalPopulation;
					MPDisease mPDisease = mPLocalDisease2.disease as MPDisease;
					float num = Mathf.Lerp(0.4f, 1f, (mPDisease.benignCounterMax - mPLocalDisease2.benignMimicCounter) / mPDisease.benignCounterMax);
					float num2 = Mathf.Max(acting.globalPriority, mPDisease.globalPriority);
					num *= Mathf.Clamp(num2 / 50f, 0.1f, 2f);
					float num3 = medicalBudget * num * ModelUtils.FloatRand(9f, 10f) * Mathf.Max(a, 0.7f) * (Mathf.Pow(mPLocalDisease2.benignMimicCount, 1.7f) + 1f) * Mathf.Max(govPublicOrder, 0.3f);
					float num4 = mPLocalDisease.disease.cureRequirements * 0.04f;
					if (num3 > num4)
					{
						num3 = num4;
					}
					mPLocalDisease.localCureResearch += num3;
					break;
				}
			}
		}
	}

	public void BenignMimic(MPLocalDisease actingLD)
	{
		for (int i = 0; i < localDiseases.Count; i++)
		{
			localDiseases[i].cureResearchAllocation += 0.1f;
			if (localDiseases[i] != actingLD)
			{
				((MPLocalDisease)localDiseases[i]).LocalNonControlInfectAttack += 4f;
				if (localDiseases[i].infectedPercent < 0.25f)
				{
					((MPLocalDisease)localDiseases[i]).NonControlLethalAttack -= 0.8f;
					((MPLocalDisease)localDiseases[i]).bmLethalReductionsApplied++;
				}
			}
		}
	}

	public void BenignMimicEnd(MPLocalDisease actingLD)
	{
		for (int i = 0; i < localDiseases.Count; i++)
		{
			if (localDiseases[i] != actingLD)
			{
				((MPLocalDisease)localDiseases[i]).LocalNonControlInfectAttack -= 4f;
				if (((MPLocalDisease)localDiseases[i]).bmLethalReductionsApplied > 0)
				{
					((MPLocalDisease)localDiseases[i]).NonControlLethalAttack += 0.8f;
					((MPLocalDisease)localDiseases[i]).bmLethalReductionsApplied--;
				}
			}
		}
	}

	public override void GameUpdate()
	{
		if (diseaseNexus != null)
		{
			ticksToNexusDnaSpawnTime--;
			if (ticksToNexusDnaSpawnTime <= 0)
			{
				if (ticksToNexusDnaSpawnTime == 0)
				{
					(World.instance as MPWorld).TryCreateNexusDNABubble(diseaseNexus, this);
				}
				ticksToNexusDnaSpawnTime = ModelUtils.IntRand(20, 40);
			}
		}
		deadPercent = 1f * (float)base.totalDead / (float)originalPopulation;
		infectedPercent = 1f * (float)totalInfected / (float)originalPopulation;
		zombiePercent = 1f * (float)totalZombie / (float)originalPopulation;
		healthyPercent = 1f * (float)base.totalHealthy / (float)originalPopulation;
		double num = 0.0;
		bool flag = false;
		for (int i = 0; i < localDiseases.Count; i++)
		{
			LocalDisease localDisease = localDiseases[i];
			num += ModelUtils.Max(0.0, localDisease.GetPublicOrderEffect());
			if (localDisease.disease.diseaseType == Disease.EDiseaseType.NEURAX)
			{
				flag = true;
			}
		}
		MPCountryExternal.UpdatePublicOrder(mData, num, World.instance.diseases[0].difficultyVariable);
		if (airRoutes.Count > 0 && airportStatus)
		{
			for (int j = 0; j < airRoutes.Count; j++)
			{
				TravelRoute travelRoute = airRoutes[j];
				if (!travelRoute.initialised)
				{
					travelRoute.currentTime = ModelUtils.FloatRand(-1f, 1f);
					travelRoute.forward = ModelUtils.IntRand(0, 10) > 5;
					travelRoute.initialised = true;
				}
				if (ModelUtils.IntRand(0, 100) < 80)
				{
					travelRoute.forward = !travelRoute.forward;
				}
				Country country = ((!travelRoute.forward) ? travelRoute.destination : travelRoute.source);
				Country country2 = ((!travelRoute.forward) ? travelRoute.source : travelRoute.destination);
				if (country == null || country2 == null || !country.airportStatus || !country2.airportStatus)
				{
					continue;
				}
				float num2 = travelRoute.frequency * (float)country.currentPopulation / (float)country.originalPopulation * ((!flag) ? 1f : (1f - country.totalSeverity / 100f));
				travelRoute.currentTime += num2;
				if (!(travelRoute.currentTime >= 1f))
				{
					continue;
				}
				travelRoute.currentTime -= 1f;
				List<Disease> list = new List<Disease>();
				for (int k = 0; k < World.instance.diseases.Count; k++)
				{
					MPDisease mPDisease = (MPDisease)World.instance.diseases[k];
					MPLocalDisease mPLocalDisease = (MPLocalDisease)country.GetLocalDisease(mPDisease);
					MPLocalDisease mPLocalDisease2 = (MPLocalDisease)mPDisease.GetLocalDisease(country2);
					if (MPLocalDiseaseExternal.AirTransfer(mPDisease.mData, mPLocalDisease.mData, ((MPCountry)country).mData, mPLocalDisease2.mData, ((MPCountry)country2).mData))
					{
						list.Add(mPLocalDisease.disease);
					}
				}
				Vehicle vehicle = Vehicle.Create();
				vehicle.type = Vehicle.EVehicleType.Airplane;
				vehicle.subType = Vehicle.EVehicleSubType.Normal;
				vehicle.SetRoute(country, country2);
				if (list != null)
				{
					foreach (Disease item in list)
					{
						vehicle.AddInfected(item, ModelUtils.IntRand(1, 10));
					}
				}
				World.instance.AddVehicle(vehicle);
			}
		}
		if (seaRoutes.Count > 0 && portStatus)
		{
			for (int l = 0; l < seaRoutes.Count; l++)
			{
				TravelRoute travelRoute2 = seaRoutes[l];
				if (!travelRoute2.initialised)
				{
					travelRoute2.currentTime = ModelUtils.FloatRand(-1f, 1f);
					travelRoute2.forward = ModelUtils.IntRand(0, 10) > 5;
					travelRoute2.initialised = true;
				}
				if (ModelUtils.IntRand(0, 100) < 80)
				{
					travelRoute2.forward = !travelRoute2.forward;
				}
				Country country3 = ((!travelRoute2.forward) ? travelRoute2.destination : travelRoute2.source);
				Country country4 = ((!travelRoute2.forward) ? travelRoute2.source : travelRoute2.destination);
				if (!country3.portStatus || !country4.portStatus)
				{
					continue;
				}
				float num3 = travelRoute2.frequency * (float)country3.currentPopulation / (float)country3.originalPopulation * ((!flag) ? 1f : (1f - country3.totalSeverity / 100f));
				travelRoute2.currentTime += num3;
				if (!(travelRoute2.currentTime >= 1f))
				{
					continue;
				}
				travelRoute2.currentTime -= 1f;
				List<Disease> list2 = new List<Disease>();
				for (int m = 0; m < World.instance.diseases.Count; m++)
				{
					MPDisease mPDisease2 = (MPDisease)World.instance.diseases[m];
					MPLocalDisease mPLocalDisease3 = (MPLocalDisease)country3.GetLocalDisease(mPDisease2);
					MPLocalDisease mPLocalDisease4 = (MPLocalDisease)mPDisease2.GetLocalDisease(country4);
					if (MPLocalDiseaseExternal.SeaTransfer(mPDisease2.mData, mPLocalDisease3.mData, ((MPCountry)country3).mData, mPLocalDisease4.mData, ((MPCountry)country4).mData))
					{
						list2.Add(mPLocalDisease3.disease);
					}
				}
				Vehicle vehicle2 = Vehicle.Create();
				vehicle2.type = Vehicle.EVehicleType.Boat;
				vehicle2.subType = Vehicle.EVehicleSubType.Normal;
				vehicle2.SetRoute(country3, country4);
				if (list2 != null)
				{
					foreach (Disease item2 in list2)
					{
						vehicle2.AddInfected(item2, ModelUtils.IntRand(1, 10));
					}
				}
				World.instance.AddVehicle(vehicle2);
			}
		}
		currentPopulation = totalInfected + totalZombie + base.totalHealthy;
		if (!isDestroyed && deadPercent + zombiePercent >= 1f)
		{
			isDestroyed = true;
		}
		long num4 = 0L;
		for (int n = 0; n < localDiseases.Count; n++)
		{
			num4 += localDiseases[n].controlledInfected;
		}
		totalInfected = num4;
		num4 = 0L;
		for (int num5 = 0; num5 < localDiseases.Count; num5++)
		{
			num4 += localDiseases[num5].zombie;
		}
		totalZombie = num4;
		Disease disease = CNetworkManager.network.LocalPlayerInfo.disease;
		Disease d = ((World.instance.diseases[0] != disease) ? World.instance.diseases[0] : World.instance.diseases[1]);
		LocalDisease localDisease2 = GetLocalDisease(disease);
		LocalDisease localDisease3 = GetLocalDisease(d);
		myUninfected = localDisease2.uninfectedPopulation;
		myUninfectedPercentage = (float)((double)localDisease2.uninfectedPopulation / (double)originalPopulation);
		theirUninfected = localDisease3.uninfectedPopulation;
		theirUninfectedPercentage = (float)((double)localDisease3.uninfectedPopulation / (double)originalPopulation);
	}

	public override void VehicleArrived(Vehicle vehicle, int presetInt = -1)
	{
		if (vehicle.subType == Vehicle.EVehicleSubType.Cure)
		{
			if (vehicle.actingDisease.superCureCountry != this)
			{
				Vehicle vehicle2 = Vehicle.Create();
				vehicle2.type = Vehicle.EVehicleType.Airplane;
				vehicle2.subType = Vehicle.EVehicleSubType.Cure;
				vehicle2.actingDisease = vehicle.actingDisease;
				vehicle2.SetRoute(this, vehicle2.actingDisease.superCureCountry);
				World.instance.AddVehicle(vehicle2);
			}
			SpawnCureIcon(vehicle.actingDisease);
		}
		else
		{
			if (vehicle.infected == null)
			{
				return;
			}
			MPLocalDisease mPLocalDisease = (MPLocalDisease)GetLocalDisease(vehicle.actingDisease);
			for (int i = 0; i < vehicle.infected.Length; i++)
			{
				if (vehicle.infected[i] > 0)
				{
					Disease disease = World.instance.diseases[i];
					int num = vehicle.infected[i];
					if (vehicle.actingDisease == disease && mPLocalDisease != null && mPLocalDisease.unscheduledFlightCounter > 0)
					{
						num += Mathf.Max(1, (int)((float)mPLocalDisease.unscheduledFlightCounter * 10f));
					}
					if (vehicle.subType == Vehicle.EVehicleSubType.Unscheduled)
					{
						UnityEngine.Debug.Log(World.instance.diseases[i].name + " Unscheduled Infected: " + num);
					}
					TransferInfected(num, disease);
				}
			}
			if (vehicle.subType == Vehicle.EVehicleSubType.Unscheduled)
			{
				mPLocalDisease.UnscheduledFlight();
			}
		}
	}

	public override float DroneAttack(Disease d, bool colonyDestroyed, float presetFloat = -1f)
	{
		return presetFloat;
	}

	public void NukeStrike(Disease sender)
	{
		TransferPopulation(totalInfected, EPopulationType.INFECTED, sender, EPopulationType.DEAD, 0.0);
		TransferPopulation(totalInfected, EPopulationType.INFECTED_SHARED, sender, EPopulationType.DEAD, 0.0);
		TransferPopulation(totalInfected, EPopulationType.INFECTED, World.instance.diseases.Find((Disease a) => a != sender), EPopulationType.DEAD, 1.0);
		TransferPopulation(healthyPopulation, EPopulationType.HEALTHY, sender, EPopulationType.DEAD, 0.0);
		nukedBy = sender.nuclearCountry.name;
		nuked = true;
	}
}
