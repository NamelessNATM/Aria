// Extracted from Monolith
public class SPCountry : Country
{
	public SPCountryData mData;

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
			return mData.closedBorderOpacity;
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
			return mData.publicOrder;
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
			return mData.importance;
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
			return mData.medicalBudget;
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
			return mData.basePopulationDensity;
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
			return mData.localHumanCombatStrength;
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
			return mData.localHumanCombatStrengthMax;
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
			return mData.battleVictoryCount;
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
			return mData.govLocalInfectiousness;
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
			return mData.govLocalCorpseTransmission;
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
			return mData.govLocalLethality;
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
			return mData.govLocalSeverity;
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
			return mData.govPublicOrder;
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
			return mData.deadPercent;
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
			return mData.infectedPercent;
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
			return mData.zombiePercent;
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
			return mData.healthyPercent;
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
			return mData.labDayCount;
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
			return mData.labCapacity;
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
			return mData.labDailyResearch;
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
			return mData.govLocalApeInfectiousness;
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
			return mData.govLocalApeLethality;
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
			return mData.localDanger;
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
			return false;
		}
		set
		{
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

	public SPCountry()
	{
		mData = new SPCountryData();
	}

	public static void TestLibrary()
	{
		SPCountryData sPCountryData = new SPCountryData();
		SPCountryData sPCountryData2 = new SPCountryData();
		sPCountryData2.totalZombie = (sPCountryData.totalZombie = 9912318237L);
		sPCountryData2.battleVictoryCount = (sPCountryData.battleVictoryCount = 0.5f);
		bool flag2 = (sPCountryData.urban = true);
		sPCountryData2.urban = flag2;
		sPCountryData2.publicOrder = (sPCountryData.publicOrder = 0.7f);
		flag2 = (sPCountryData.airport = false);
		sPCountryData2.airport = flag2;
		sPCountryData2.apeColonyStatus = (sPCountryData.apeColonyStatus = EApeColonyState.APE_COLONY_ALIVE);
		sPCountryData2.labDailyResearch = (sPCountryData.labDailyResearch = 124f);
		sPCountryData2.localDanger = (sPCountryData.localDanger = 20f);
		sPCountryData2.totalZombie /= 10L;
		sPCountryData2.battleVictoryCount += 0.1f;
		sPCountryData2.urban = false;
		sPCountryData2.publicOrder -= 0.06999f;
		sPCountryData2.airport = true;
		sPCountryData2.apeColonyStatus = EApeColonyState.APE_COLONY_DESTROYED;
		sPCountryData2.labDailyResearch += 19f;
		sPCountryData2.localDanger -= 2f;
		SPCountryExternal.CountryTest(sPCountryData);
		if (sPCountryData2.totalZombie != sPCountryData.totalZombie)
		{
			UnityEngine.Debug.LogWarning("COUNTRY TEST 1 FAIL: " + sPCountryData2.totalZombie + " != " + sPCountryData.totalZombie);
		}
		else
		{
			UnityEngine.Debug.Log("COUNTRY TEST 1 SUCCESS");
		}
		if (sPCountryData2.battleVictoryCount != sPCountryData.battleVictoryCount)
		{
			UnityEngine.Debug.LogWarning("COUNTRY TEST 2 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("COUNTRY TEST 2 SUCCESS");
		}
		if (sPCountryData.urban != sPCountryData2.urban)
		{
			UnityEngine.Debug.LogWarning("COUNTRY TEST 3 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("COUNTRY TEST 3 SUCCESS");
		}
		if (sPCountryData.publicOrder != sPCountryData2.publicOrder)
		{
			UnityEngine.Debug.LogWarning("COUNTRY TEST 4 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("COUNTRY TEST 4 SUCCESS");
		}
		if (sPCountryData.airport != sPCountryData2.airport)
		{
			UnityEngine.Debug.LogWarning("COUNTRY TEST 5 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("COUNTRY TEST 5 SUCCESS");
		}
		if (sPCountryData.labDailyResearch != sPCountryData2.labDailyResearch)
		{
			UnityEngine.Debug.LogWarning("COUNTRY TEST 6 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("COUNTRY TEST 6 SUCCESS");
		}
		if (sPCountryData.apeColonyStatus != sPCountryData2.apeColonyStatus)
		{
			UnityEngine.Debug.LogWarning("COUNTRY TEST 7 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("COUNTRY TEST 7 SUCCESS");
		}
		if (sPCountryData.localDanger != sPCountryData2.localDanger)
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
		healthyPopulation = originalPopulation;
		publicOrder = 1f;
		govActionsAllowed = true;
		bool flag2 = (portStatus = true);
		flag2 = (airportStatus = flag2);
		borderStatus = flag2;
	}

	public override double TransferPopulation(double number, EPopulationType PT_from, Disease acting, EPopulationType PT_to, double defenderKillAttribution = 0.0)
	{
		long num = (long)number;
		if (PT_from == EPopulationType.HEALTHY && acting.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
		{
			PT_from = EPopulationType.HEALTHY_SUSCEPTIBLE;
		}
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
			if (PT_from == EPopulationType.NONE && PT_to != EPopulationType.APE_DEAD && PT_to != EPopulationType.APE_HEALTHY && PT_to != EPopulationType.APE_INFECTED)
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
			case EPopulationType.ZOMBIE:
			{
				long num3 = num;
				if (localDisease.zombie < num3)
				{
					num3 = localDisease.zombie;
				}
				localDisease.zombie -= num3;
				num2 = num - num3;
				num = num3;
				break;
			}
			case EPopulationType.INFECTED:
				if (num > localDisease.controlledInfected)
				{
					num2 = num - localDisease.controlledInfected;
					num = localDisease.controlledInfected;
				}
				localDisease.controlledInfected -= num;
				break;
			case EPopulationType.APE_HEALTHY:
				if (num > localDisease.apeHealthyPopulation)
				{
					num2 = num - localDisease.apeHealthyPopulation;
					num = localDisease.apeHealthyPopulation;
				}
				localDisease.apeHealthyPopulation -= num;
				break;
			case EPopulationType.APE_INFECTED:
				if (num > localDisease.apeInfectedPopulation)
				{
					num2 = num - localDisease.apeInfectedPopulation;
					num = localDisease.apeInfectedPopulation;
				}
				localDisease.apeInfectedPopulation -= num;
				break;
			case EPopulationType.APE_DEAD:
				if (num > localDisease.apeDeadPopulation)
				{
					num2 = num - localDisease.apeDeadPopulation;
					num = localDisease.apeDeadPopulation;
				}
				localDisease.apeDeadPopulation -= num;
				break;
			case EPopulationType.HEALTHY_IMMUNE:
				if (num > mData.healthyPopulationImmune)
				{
					num2 = num - mData.healthyPopulationImmune;
					num = mData.healthyPopulationImmune;
				}
				mData.healthyPopulationImmune -= num;
				break;
			case EPopulationType.HEALTHY_SUSCEPTIBLE:
				if (num > mData.healthyPopulationSusceptible)
				{
					num2 = num - mData.healthyPopulationSusceptible;
					num = mData.healthyPopulationSusceptible;
				}
				mData.healthyPopulationSusceptible -= num;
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
			case EPopulationType.HEALTHY_IMMUNE:
				mData.healthyPopulationImmune += num;
				break;
			case EPopulationType.HEALTHY_SUSCEPTIBLE:
				mData.healthyPopulationSusceptible += num;
				break;
			case EPopulationType.APE_DEAD:
				localDisease.apeDeadPopulation += num;
				break;
			case EPopulationType.APE_HEALTHY:
				localDisease.apeHealthyPopulation += num;
				break;
			case EPopulationType.APE_INFECTED:
				localDisease.apeInfectedPopulation += num;
				break;
			case EPopulationType.DEAD:
			case EPopulationType.ZOMBIE:
				if (PT_to == EPopulationType.DEAD)
				{
					mData.deadPopulation += num;
					localDisease.killedPopulation += num;
				}
				else
				{
					localDisease.zombie += num;
				}
				break;
			case EPopulationType.INFECTED:
				localDisease.controlledInfected += num;
				break;
			case EPopulationType.NONE:
				if (PT_from != EPopulationType.APE_DEAD && PT_from != EPopulationType.APE_HEALTHY && PT_from != EPopulationType.APE_INFECTED)
				{
					mData.originalPopulation -= num;
				}
				break;
			default:
				UnityEngine.Debug.LogError("UNHANDLED 'to' POP TYPE: " + PT_to);
				break;
			}
		}
		return num2;
	}

	public override void GameUpdate()
	{
		Disease disease = World.instance.diseases[0];
		if (disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
		{
			GameUpdate_Vampire();
			return;
		}
		mData.deadPercent = 1f * (float)base.totalDead / (float)mData.originalPopulation;
		mData.infectedPercent = 1f * (float)mData.totalInfected / (float)mData.originalPopulation;
		mData.zombiePercent = 1f * (float)mData.totalZombie / (float)mData.originalPopulation;
		mData.healthyPercent = 1f * (float)base.totalHealthy / (float)mData.originalPopulation;
		float num = 0f;
		bool flag = false;
		LocalDisease localDisease = localDiseases[0];
		num += Mathf.Max(0f, localDisease.GetPublicOrderEffect());
		if (localDisease.disease.diseaseType == Disease.EDiseaseType.NEURAX)
		{
			flag = true;
		}
		SPCountryExternal.UpdatePublicOrder(mData, num, disease.difficultyVariable);
		if (airRoutes.Count > 0 && mData.airportStatus)
		{
			for (int i = 0; i < airRoutes.Count; i++)
			{
				TravelRoute travelRoute = airRoutes[i];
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
				float num2 = ((!(disease.scenario == "christmas_spirit")) ? (travelRoute.frequency * (float)country.currentPopulation / (float)country.originalPopulation * ((!flag) ? 1f : (1f - country.totalSeverity / 100f))) : (travelRoute.frequency * (float)country.currentPopulation / (float)country.originalPopulation));
				travelRoute.currentTime += num2;
				if (travelRoute.currentTime >= 1f)
				{
					travelRoute.currentTime -= 1f;
					LocalDisease localDisease2 = country.GetLocalDisease(disease);
					LocalDisease localDisease3 = disease.GetLocalDisease(country2);
					Vehicle vehicle = Vehicle.Create();
					vehicle.type = Vehicle.EVehicleType.Airplane;
					vehicle.subType = Vehicle.EVehicleSubType.Normal;
					vehicle.SetRoute(country, country2);
					if (SPLocalDiseaseExternal.AirTransfer(((SPDisease)disease).diseaseData, ((SPLocalDisease)localDisease2).mData, ((SPCountry)country).mData, ((SPLocalDisease)localDisease3).mData, ((SPCountry)country2).mData))
					{
						vehicle.AddInfected(disease, ModelUtils.IntRand(1, 10));
					}
					World.instance.AddVehicle(vehicle);
				}
			}
		}
		if (seaRoutes.Count > 0 && mData.portStatus)
		{
			for (int j = 0; j < seaRoutes.Count; j++)
			{
				TravelRoute travelRoute2 = seaRoutes[j];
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
				float num3 = ((!(disease.scenario == "christmas_spirit")) ? (travelRoute2.frequency * (float)country3.currentPopulation / (float)country3.originalPopulation * ((!flag) ? 1f : (1f - country3.totalSeverity / 100f))) : (travelRoute2.frequency * (float)country3.currentPopulation / (float)country3.originalPopulation));
				travelRoute2.currentTime += num3;
				if (travelRoute2.currentTime >= 1f)
				{
					travelRoute2.currentTime -= 1f;
					Vehicle vehicle2 = Vehicle.Create();
					vehicle2.type = Vehicle.EVehicleType.Boat;
					vehicle2.subType = Vehicle.EVehicleSubType.Normal;
					vehicle2.SetRoute(country3, country4);
					LocalDisease localDisease4 = country3.GetLocalDisease(disease);
					LocalDisease localDisease5 = disease.GetLocalDisease(country4);
					if (SPLocalDiseaseExternal.SeaTransfer(((SPDisease)disease).diseaseData, ((SPLocalDisease)localDisease4).mData, ((SPCountry)country3).mData, ((SPLocalDisease)localDisease5).mData, ((SPCountry)country4).mData))
					{
						vehicle2.AddInfected(disease, ModelUtils.IntRand(1, 10));
					}
					World.instance.AddVehicle(vehicle2);
				}
			}
		}
		mData.currentPopulation = totalInfected + totalZombie + base.totalHealthy;
		if (!mData.isDestroyed && mData.deadPercent + mData.zombiePercent >= 1f)
		{
			mData.isDestroyed = true;
		}
		long num4 = 0L;
		for (int k = 0; k < localDiseases.Count; k++)
		{
			num4 += localDiseases[k].controlledInfected;
		}
		mData.totalInfected = num4;
		num4 = 0L;
		for (int l = 0; l < localDiseases.Count; l++)
		{
			num4 += localDiseases[l].zombie;
		}
		mData.totalZombie = num4;
		LocalDisease localDisease6 = GetLocalDisease(World.instance.diseases[0]);
		myUninfected = localDisease6.uninfectedPopulation;
		myUninfectedPercentage = (float)((double)localDisease6.uninfectedPopulation / (double)originalPopulation);
	}

	public override void VehicleArrived(Vehicle vehicle, int presetInt = -1)
	{
		if (vehicle.subType == Vehicle.EVehicleSubType.Fort)
		{
			if (mData.healthyPopulation + totalInfected > 200 && mData.fortState != EFortState.FORT_ALIVE)
			{
				mData.fortState = EFortState.FORT_ALIVE;
				World.instance.AddFort(this);
			}
			for (int i = 0; i < World.instance.countries.Count; i++)
			{
				Country country = World.instance.countries[i];
				if (country.HasFort())
				{
					country.localHumanCombatStrengthMax += 0.01f;
				}
			}
			return;
		}
		if (vehicle.subType == Vehicle.EVehicleSubType.FortEscapees)
		{
			if (fortState == EFortState.FORT_ALIVE)
			{
				localHumanCombatStrengthMax += 0.01f;
				LocalDisease localDisease = GetLocalDisease(vehicle.actingDisease);
				localDisease.fortHealth = Mathf.Min(localDisease.fortHealth + localDisease.fortHealthMax * 0.1f, localDisease.fortHealthMax);
				float num = localDisease.fortHealth / localDisease.fortHealthMax;
				localDisease.fortHealthMax += 11f + localDisease.disease.difficultyVariable + (float)localDisease.disease.difficulty;
				localDisease.fortHealth = localDisease.fortHealthMax * num;
			}
			return;
		}
		if (vehicle.subType == Vehicle.EVehicleSubType.MiniFort)
		{
			int num2 = 0;
			num2 = ((presetInt <= -1) ? ModelUtils.IntRand(10, 40) : presetInt);
			vehicle.actingDisease.daysUntilMinifortPlaneSpawn = num2;
			mData.battleVictoryCount += 0.1f;
			if (!CGameManager.game.IsReplayActive)
			{
				CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.VEHICLE_PLANE_MINIFORT_ARRIVED, World.instance.DiseaseTurn, World.instance.eventTurn, null, vehicle.id + ":" + vehicle.actingDisease.daysUntilMinifortPlaneSpawn);
			}
			return;
		}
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
			return;
		}
		if (vehicle.subType == Vehicle.EVehicleSubType.Neurax)
		{
			UnityEngine.Debug.Log("_____________________________________________LAND NEURAX");
			World.instance.AddAchievement(EAchievement.A_TrojanHorse);
			if (vehicle.infected == null)
			{
				return;
			}
			for (int j = 0; j < vehicle.infected.Length; j++)
			{
				if (vehicle.infected[j] <= 0)
				{
					continue;
				}
				Disease disease = World.instance.diseases[j];
				if (disease.scenario == "christmas_spirit")
				{
					TransferPopulation(ModelUtils.Max(3.0, (float)disease.trojanInfected * ModelUtils.FloatRand(0.2f, 1f)), EPopulationType.HEALTHY, disease, EPopulationType.INFECTED, 0.0);
					if (poverty)
					{
						govLocalInfectiousness += 2f;
					}
					disease.evoPoints += disease.trojanDna;
				}
				else if (!CGameManager.game.IsReplayActive)
				{
					ProcessNeuraxPlaneArrival(vehicle, disease, -1.0);
				}
				govLocalInfectiousness += disease.trojanInfectiousness;
				govLocalLethality += disease.trojanLethality;
				govPublicOrder += disease.trojanPublicOrder;
			}
			return;
		}
		if (vehicle.subType == Vehicle.EVehicleSubType.ApeHorde)
		{
			apeColonyPosition = vehicle.currentPosition;
			ChangeApeColonyStateF(EApeColonyState.APE_COLONY_ALIVE);
			return;
		}
		if (vehicle.subType == Vehicle.EVehicleSubType.ApeLabPlane)
		{
			ChangeApeLabStateF(EApeLabState.APE_LAB_INACTIVE);
			return;
		}
		if (vehicle.subType == Vehicle.EVehicleSubType.VampireHordeFast || vehicle.subType == Vehicle.EVehicleSubType.VampireHordeSlow)
		{
			TransferPopulation(1.0, EPopulationType.NONE, vehicle.actingDisease, EPopulationType.ZOMBIE, 0.0);
			vehicle.actingDisease.totalZombie++;
			vehicle.actingDisease.vampireHordeStash--;
			Vampire vampire = vehicle.actingDisease.GetVampire(vehicle.vampireID);
			if (vampire == null)
			{
				UnityEngine.Debug.LogError("NULL VAMPIRE! LOOKING FOR ID: " + vehicle.vampireID + " in disease: " + vehicle.actingDisease);
				return;
			}
			vampire.currentCountry = this;
			vampire.currentPosition = vehicle.destinationPosition;
			LocalDisease localDisease2 = GetLocalDisease(vehicle.actingDisease);
			if (vehicle.actingDisease.vampAutomaticBloodRage > 0 && vehicle.actingDisease.IsTechEvolved("blood_rage"))
			{
				localDisease2.consumeFlag = 1;
			}
			localDisease2.localVampireActivity += 0.5f;
			return;
		}
		if (vehicle.type == Vehicle.EVehicleType.Drone)
		{
			UnityEngine.Debug.LogError("Should never have a VehicleArrived with a DRONE - handled by DroneAttack");
			return;
		}
		if (vehicle.zombies != null)
		{
			for (int k = 0; k < vehicle.zombies.Length; k++)
			{
				if (vehicle.zombies[k] > 0)
				{
					Disease disease2 = World.instance.diseases[k];
					LocalDisease localDisease3 = vehicle.currentCountry.GetLocalDisease(disease2);
					if (localDisease3.zombie > 1)
					{
						double num3 = vehicle.currentCountry.TransferPopulation(vehicle.zombies[k], EPopulationType.ZOMBIE, disease2, EPopulationType.NONE, 0.0);
						double number = (double)vehicle.zombies[k] - num3;
						vehicle.destination.TransferPopulation(number, EPopulationType.NONE, disease2, EPopulationType.ZOMBIE, 0.0);
					}
					else
					{
						double num4 = vehicle.currentCountry.TransferPopulation(1.0, EPopulationType.DEAD, disease2, EPopulationType.NONE, 0.0);
						double number2 = 1.0 - num4;
						vehicle.destination.TransferPopulation(number2, EPopulationType.NONE, disease2, EPopulationType.ZOMBIE, 0.0);
					}
					localDisease3.zombieInactivityCounter = 0;
				}
			}
		}
		if (vehicle.infected == null)
		{
			return;
		}
		for (int l = 0; l < vehicle.infected.Length; l++)
		{
			if (vehicle.infected[l] > 0)
			{
				Disease acting = World.instance.diseases[l];
				TransferPopulation(vehicle.infected[l], EPopulationType.HEALTHY, acting, EPopulationType.INFECTED, 0.0);
			}
		}
	}

	public void ProcessNeuraxPlaneArrival(Vehicle vehicle, Disease d, double presetTransferred = -1.0, int presetPoints = -1)
	{
		UnityEngine.Debug.Log("[" + World.instance.DiseaseTurn + "].ProcessNeuraxPlaneArrival - seed:" + UnityEngine.Random.seed);
		double num = 0.0;
		num = ((!(presetTransferred >= 0.0)) ? ModelUtils.Min(vehicle.source.infectedPercent * (float)ModelUtils.IntRand(5, 1000) + 4f, vehicle.source.totalInfected / 4) : presetTransferred);
		UnityEngine.Debug.Log("---transferred:" + num);
		TransferPopulation(num, EPopulationType.HEALTHY, d, EPopulationType.INFECTED, 0.0);
		int num2 = 0;
		num2 = ((presetPoints >= 0) ? presetPoints : ((d.difficulty < 2) ? ModelUtils.IntRand(1, 3) : ModelUtils.IntRand(1, 2)));
		d.evoPoints += num2;
		govLocalInfectiousness += 1f;
		if (!CGameManager.game.IsReplayActive)
		{
			UnityEngine.Debug.Log("_________________________RECORD NEURAX_PLANE_LANDED - param:" + id + ":" + num + ":" + num2);
			CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.NEURAX_PLANE_LANDED, World.instance.DiseaseTurn, World.instance.eventTurn, d, id + ":" + num + ":" + num2);
		}
	}

	public override float DroneAttack(Disease d, bool colonyDestroyed, float presetFloat = -1f)
	{
		LocalDisease localDisease = d.GetLocalDisease(this);
		localDisease.droneAttackSuccessFlag++;
		float num = presetFloat;
		if (colonyDestroyed)
		{
			if (num < 0f)
			{
				num = ModelUtils.FloatRand(0.8f, 1f);
			}
			World.instance.achievements.Add(EAchievement.A_attackofthedrones);
			if (d.difficulty < 2)
			{
				TransferPopulation(Mathf.Max(1f, (float)localDisease.apeInfectedPopulation * 0.4f * num), EPopulationType.APE_INFECTED, d, EPopulationType.APE_DEAD, 0.0);
			}
			else
			{
				TransferPopulation(Mathf.Max(1f, (float)localDisease.apeInfectedPopulation * 0.8f * num), EPopulationType.APE_INFECTED, d, EPopulationType.APE_DEAD, 0.0);
			}
		}
		else
		{
			if (num < 0f)
			{
				num = ModelUtils.FloatRand(0.5f, 1f);
			}
			TransferPopulation(Mathf.Max(1f, (float)localDisease.apeInfectedPopulation * 0.1f * num), EPopulationType.APE_INFECTED, d, EPopulationType.APE_DEAD, 0.0);
		}
		localDisease.daysSinceLocalDrone = 0;
		return num;
	}

	public void GameUpdate_Vampire()
	{
		Disease disease = World.instance.diseases[0];
		mData.deadPercent = 1f * (float)base.totalDead / (float)mData.originalPopulation;
		mData.infectedPercent = 1f * (float)mData.totalInfected / (float)mData.originalPopulation;
		mData.zombiePercent = 1f * (float)mData.totalZombie / (float)mData.originalPopulation;
		mData.healthyPercent = 1f * (float)base.totalHealthy / (float)mData.originalPopulation;
		float num = 0f;
		LocalDisease localDisease = localDiseases[0];
		num += Mathf.Max(0f, localDisease.GetPublicOrderEffect());
		if (disease.shadowDayDone)
		{
			num = Mathf.Max(num, localDisease.infectedPercent * 1.2f);
		}
		SPCountryExternal.UpdatePublicOrder(mData, num, disease.difficultyVariable);
	}

	public void TransmissionUpdate_Vampire()
	{
		Disease disease = World.instance.diseases[0];
		if (airRoutes.Count > 0 && mData.airportStatus)
		{
			for (int i = 0; i < airRoutes.Count; i++)
			{
				TravelRoute travelRoute = airRoutes[i];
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
				float num = travelRoute.frequency * (float)country.currentPopulation / (float)country.originalPopulation;
				travelRoute.currentTime += num;
				if (travelRoute.currentTime >= 1f)
				{
					travelRoute.currentTime -= 1f;
					LocalDisease localDisease = country.GetLocalDisease(disease);
					LocalDisease localDisease2 = disease.GetLocalDisease(country2);
					Vehicle vehicle = Vehicle.Create();
					vehicle.type = Vehicle.EVehicleType.Airplane;
					vehicle.subType = Vehicle.EVehicleSubType.Normal;
					vehicle.SetRoute(country, country2);
					if (SPLocalDiseaseExternal.AirTransfer_Vampire(((SPDisease)disease).diseaseData, ((SPLocalDisease)localDisease).mData, ((SPCountry)country).mData, ((SPLocalDisease)localDisease2).mData, ((SPCountry)country2).mData))
					{
						vehicle.AddInfected(disease, ModelUtils.IntRand(1, 10));
					}
					World.instance.AddVehicle(vehicle);
				}
			}
		}
		if (seaRoutes.Count > 0 && mData.portStatus)
		{
			for (int j = 0; j < seaRoutes.Count; j++)
			{
				TravelRoute travelRoute2 = seaRoutes[j];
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
				float num2 = travelRoute2.frequency * (float)country3.currentPopulation / (float)country3.originalPopulation;
				travelRoute2.currentTime += num2;
				if (travelRoute2.currentTime >= 1f)
				{
					travelRoute2.currentTime -= 1f;
					Vehicle vehicle2 = Vehicle.Create();
					vehicle2.type = Vehicle.EVehicleType.Boat;
					vehicle2.subType = Vehicle.EVehicleSubType.Normal;
					vehicle2.SetRoute(country3, country4);
					LocalDisease localDisease3 = country3.GetLocalDisease(disease);
					LocalDisease localDisease4 = disease.GetLocalDisease(country4);
					if (SPLocalDiseaseExternal.SeaTransfer_Vampire(((SPDisease)disease).diseaseData, ((SPLocalDisease)localDisease3).mData, ((SPCountry)country3).mData, ((SPLocalDisease)localDisease4).mData, ((SPCountry)country4).mData))
					{
						vehicle2.AddInfected(disease, ModelUtils.IntRand(1, 10));
					}
					World.instance.AddVehicle(vehicle2);
				}
			}
		}
		mData.currentPopulation = totalInfected + totalZombie + base.totalHealthy;
		if (!mData.isDestroyed && mData.deadPercent + mData.zombiePercent >= 1f)
		{
			mData.isDestroyed = true;
		}
		long num3 = 0L;
		for (int k = 0; k < localDiseases.Count; k++)
		{
			num3 += localDiseases[k].controlledInfected;
		}
		mData.totalInfected = num3;
		num3 = 0L;
		for (int l = 0; l < localDiseases.Count; l++)
		{
			num3 += localDiseases[l].zombie;
		}
		mData.totalZombie = num3;
		LocalDisease localDisease5 = GetLocalDisease(World.instance.diseases[0]);
		myUninfected = localDisease5.uninfectedPopulation;
		myUninfectedPercentage = (float)((double)localDisease5.uninfectedPopulation / (double)originalPopulation);
	}
}
