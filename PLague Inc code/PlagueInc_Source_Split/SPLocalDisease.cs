// Extracted from Monolith
public class SPLocalDisease : LocalDisease
{
	public SPLocalDiseaseData mData;

	public float weakestVampireHealth = 1f;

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

	public override int diseaseID
	{
		get
		{
			return mData.diseaseID;
		}
		set
		{
			mData.diseaseID = value;
		}
	}

	public override long killedPopulation
	{
		get
		{
			return mData.killedPopulation;
		}
		set
		{
			mData.killedPopulation = value;
		}
	}

	public override long _controlledInfected
	{
		get
		{
			return mData._controlledInfected;
		}
		set
		{
			mData._controlledInfected = value;
		}
	}

	public override long zombie
	{
		get
		{
			return mData.zombie;
		}
		set
		{
			mData.zombie = value;
		}
	}

	public override long uncontrolledInfected
	{
		get
		{
			return mData.uncontrolledInfected;
		}
		set
		{
			mData.uncontrolledInfected = value;
		}
	}

	public override long prevKilled
	{
		get
		{
			return mData.prevKilled;
		}
		set
		{
			mData.prevKilled = value;
		}
	}

	public override long prevInfected
	{
		get
		{
			return mData.prevInfected;
		}
		set
		{
			mData.prevInfected = value;
		}
	}

	public override long prevZombie
	{
		get
		{
			return mData.prevZombie;
		}
		set
		{
			mData.prevZombie = value;
		}
	}

	public override long prevInfectedApes
	{
		get
		{
			return mData.prevInfectedApes;
		}
		set
		{
			mData.prevInfectedApes = value;
		}
	}

	public override float localPriority
	{
		get
		{
			return mData.localPriority;
		}
		set
		{
			mData.localPriority = value;
		}
	}

	public override float localBonusPriority
	{
		get
		{
			return mData.localBonusPriority;
		}
		set
		{
			mData.localBonusPriority = value;
		}
	}

	public override float localCureResearch
	{
		get
		{
			return mData.localCureResearch;
		}
		set
		{
			mData.localCureResearch = value;
		}
	}

	public override float cureResearchAllocation
	{
		get
		{
			return mData.cureResearchAllocation;
		}
		set
		{
			mData.cureResearchAllocation = value;
		}
	}

	public override float localPriorityCounter
	{
		get
		{
			return mData.localPriorityCounter;
		}
		set
		{
			mData.localPriorityCounter = value;
		}
	}

	public override float localInfectiousness
	{
		get
		{
			return mData.localInfectiousness;
		}
		set
		{
			mData.localInfectiousness = value;
		}
	}

	public override float localSeverity
	{
		get
		{
			return mData.localSeverity;
		}
		set
		{
			mData.localSeverity = value;
		}
	}

	public override float localLethality
	{
		get
		{
			return mData.localLethality;
		}
		set
		{
			mData.localLethality = value;
		}
	}

	public override float localCorpseTransmission
	{
		get
		{
			return mData.localCorpseTransmission;
		}
		set
		{
			mData.localCorpseTransmission = value;
		}
	}

	public override float localInfectedPercent
	{
		get
		{
			return mData.localInfectedPercent;
		}
		set
		{
			mData.localInfectedPercent = value;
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

	public override float infectedPopulationOverride
	{
		get
		{
			return mData.infectedPopulationOverride;
		}
		set
		{
			mData.infectedPopulationOverride = value;
		}
	}

	public override float deadPopulationOverride
	{
		get
		{
			return mData.deadPopulationOverride;
		}
		set
		{
			mData.deadPopulationOverride = value;
		}
	}

	public override float maxDeadChangePerTurn
	{
		get
		{
			return mData.maxDeadChangePerTurn;
		}
		set
		{
			mData.maxDeadChangePerTurn = value;
		}
	}

	public override float H2I
	{
		get
		{
			return mData.H2I;
		}
		set
		{
			mData.H2I = value;
		}
	}

	public override float I2D
	{
		get
		{
			return mData.I2D;
		}
		set
		{
			mData.I2D = value;
		}
	}

	public override float D2Z
	{
		get
		{
			return mData.D2Z;
		}
		set
		{
			mData.D2Z = value;
		}
	}

	public override float I2Z
	{
		get
		{
			return mData.I2Z;
		}
		set
		{
			mData.I2Z = value;
		}
	}

	public override float H2Z
	{
		get
		{
			return mData.H2Z;
		}
		set
		{
			mData.H2Z = value;
		}
	}

	public override float H2D
	{
		get
		{
			return mData.H2D;
		}
		set
		{
			mData.H2D = value;
		}
	}

	public override float Z2D
	{
		get
		{
			return mData.Z2D;
		}
		set
		{
			mData.Z2D = value;
		}
	}

	public override float D2ZOverride
	{
		get
		{
			return mData.D2ZOverride;
		}
		set
		{
			mData.D2ZOverride = value;
		}
	}

	public override float I2ZOverride
	{
		get
		{
			return mData.I2ZOverride;
		}
		set
		{
			mData.I2ZOverride = value;
		}
	}

	public override float H2ZOverride
	{
		get
		{
			return mData.H2ZOverride;
		}
		set
		{
			mData.H2ZOverride = value;
		}
	}

	public override float H2DOverride
	{
		get
		{
			return mData.H2DOverride;
		}
		set
		{
			mData.H2DOverride = value;
		}
	}

	public override float Z2DOverride
	{
		get
		{
			return mData.Z2DOverride;
		}
		set
		{
			mData.Z2DOverride = value;
		}
	}

	public override float cureRollout
	{
		get
		{
			return mData.cureRollout;
		}
		set
		{
			mData.cureRollout = value;
		}
	}

	public override float borderStatusValue
	{
		get
		{
			return mData.borderStatusValue;
		}
		set
		{
			mData.borderStatusValue = value;
		}
	}

	public override int turnsSinceBluePlane
	{
		get
		{
			return mData.turnsSinceBluePlane;
		}
		set
		{
			mData.turnsSinceBluePlane = value;
		}
	}

	public override bool isSuperCureCountry
	{
		get
		{
			return mData.isSuperCureCountry;
		}
		set
		{
			mData.isSuperCureCountry = value;
		}
	}

	public override bool isNexus
	{
		get
		{
			return mData.isNexus;
		}
		set
		{
			mData.isNexus = value;
		}
	}

	public override int zombieInactivityCounter
	{
		get
		{
			return mData.zombieInactivityCounter;
		}
		set
		{
			mData.zombieInactivityCounter = value;
		}
	}

	public override float localZombieCombatStrength
	{
		get
		{
			return mData.localZombieCombatStrength;
		}
		set
		{
			mData.localZombieCombatStrength = value;
		}
	}

	public override float localZombieCombatStrengthMax
	{
		get
		{
			return mData.localZombieCombatStrengthMax;
		}
		set
		{
			mData.localZombieCombatStrengthMax = value;
		}
	}

	public override float localZombieDecayMultiplier
	{
		get
		{
			return mData.localZombieDecayMultiplier;
		}
		set
		{
			mData.localZombieDecayMultiplier = value;
		}
	}

	public override float localZombieDecayOverride
	{
		get
		{
			return mData.localZombieDecayOverride;
		}
		set
		{
			mData.localZombieDecayOverride = value;
		}
	}

	public override float maxDecayChangePerTurn
	{
		get
		{
			return mData.maxDecayChangePerTurn;
		}
		set
		{
			mData.maxDecayChangePerTurn = value;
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

	public override long uninfectedPopulation
	{
		get
		{
			return mData.uninfectedPopulation;
		}
		set
		{
			mData.uninfectedPopulation = value;
		}
	}

	public override int flaskBroken
	{
		get
		{
			return mData.flaskBroken;
		}
		set
		{
			mData.flaskBroken = value;
		}
	}

	public override int flaskResearched
	{
		get
		{
			return mData.flaskResearched;
		}
		set
		{
			mData.flaskResearched = value;
		}
	}

	public override int flaskEmpty
	{
		get
		{
			return mData.flaskEmpty;
		}
		set
		{
			mData.flaskEmpty = value;
		}
	}

	public override float I2DAdditional
	{
		get
		{
			return mData.I2DAdditional;
		}
		set
		{
			mData.I2DAdditional = value;
		}
	}

	public override long apeHealthyPopulation
	{
		get
		{
			return mData.apeHealthyPopulation;
		}
		set
		{
			mData.apeHealthyPopulation = value;
		}
	}

	public override long apeDeadPopulation
	{
		get
		{
			return mData.apeDeadPopulation;
		}
		set
		{
			mData.apeDeadPopulation = value;
		}
	}

	public override long apeInfectedPopulation
	{
		get
		{
			return mData.apeInfectedPopulation;
		}
		set
		{
			mData.apeInfectedPopulation = value;
		}
	}

	public override float healthyImmunePercent
	{
		get
		{
			return mData.healthyImmunePercent;
		}
		set
		{
			mData.healthyImmunePercent = value;
		}
	}

	public override float healthySusceptiblePercent
	{
		get
		{
			return mData.healthySusceptiblePercent;
		}
		set
		{
			mData.healthySusceptiblePercent = value;
		}
	}

	public override float apeTotalAlivePopulation
	{
		get
		{
			return mData.apeTotalAlivePopulation;
		}
		set
		{
			mData.apeTotalAlivePopulation = value;
		}
	}

	public override float apeH2I
	{
		get
		{
			return mData.apeH2I;
		}
		set
		{
			mData.apeH2I = value;
		}
	}

	public override float apeI2D
	{
		get
		{
			return mData.apeI2D;
		}
		set
		{
			mData.apeI2D = value;
		}
	}

	public override float apeH2D
	{
		get
		{
			return mData.apeH2D;
		}
		set
		{
			mData.apeH2D = value;
		}
	}

	public override float apePercCaptivity
	{
		get
		{
			return mData.apePercCaptivity;
		}
		set
		{
			mData.apePercCaptivity = value;
		}
	}

	public override float apeHealthyPercent
	{
		get
		{
			return mData.apeHealthyPercent;
		}
		set
		{
			mData.apeHealthyPercent = value;
		}
	}

	public override float apeInfectedPercent
	{
		get
		{
			return mData.apeInfectedPercent;
		}
		set
		{
			mData.apeInfectedPercent = value;
		}
	}

	public override float apeDeadPercent
	{
		get
		{
			return mData.apeDeadPercent;
		}
		set
		{
			mData.apeDeadPercent = value;
		}
	}

	public override float immuneH2D
	{
		get
		{
			return mData.immuneH2D;
		}
		set
		{
			mData.immuneH2D = value;
		}
	}

	public override float susceptibleH2D
	{
		get
		{
			return mData.susceptibleH2D;
		}
		set
		{
			mData.susceptibleH2D = value;
		}
	}

	public override float apePriorityLevelLocal
	{
		get
		{
			return mData.apePriorityLevelLocal;
		}
		set
		{
			mData.apePriorityLevelLocal = value;
		}
	}

	public override float apePriorityLevelLocalRaw
	{
		get
		{
			return mData.apePriorityLevelLocalRaw;
		}
		set
		{
			mData.apePriorityLevelLocalRaw = value;
		}
	}

	public override float apeActivityLevel
	{
		get
		{
			return mData.apeActivityLevel;
		}
		set
		{
			mData.apeActivityLevel = value;
		}
	}

	public override int apeStatusRampage
	{
		get
		{
			return mData.apeStatusRampage;
		}
		set
		{
			mData.apeStatusRampage = value;
		}
	}

	public override int daysSinceLocalDrone
	{
		get
		{
			return mData.daysSinceLocalDrone;
		}
		set
		{
			mData.daysSinceLocalDrone = value;
		}
	}

	public override int apeHiddenCounter
	{
		get
		{
			return mData.apeHiddenCounter;
		}
		set
		{
			mData.apeHiddenCounter = value;
		}
	}

	public override int apeRampageCounter
	{
		get
		{
			return mData.apeRampageCounter;
		}
		set
		{
			mData.apeRampageCounter = value;
		}
	}

	public override int apeFirstInfectionEffectDone
	{
		get
		{
			return mData.apeFirstInfectionEffectDone;
		}
		set
		{
			mData.apeFirstInfectionEffectDone = value;
		}
	}

	public override float apeSuitability
	{
		get
		{
			return mData.apeSuitability;
		}
		set
		{
			mData.apeSuitability = value;
		}
	}

	public override int masterLabFlag
	{
		get
		{
			return mData.masterLabFlag;
		}
		set
		{
			mData.masterLabFlag = value;
		}
	}

	public override int apeRampageMission
	{
		get
		{
			return mData.apeRampageMission;
		}
		set
		{
			mData.apeRampageMission = value;
		}
	}

	public override float localApeInfectiousness
	{
		get
		{
			return mData.localApeInfectiousness;
		}
		set
		{
			mData.localApeInfectiousness = value;
		}
	}

	public override float localApeLethality
	{
		get
		{
			return mData.localApeLethality;
		}
		set
		{
			mData.localApeLethality = value;
		}
	}

	public override float apePopMod
	{
		get
		{
			return mData.apePopMod;
		}
		set
		{
			mData.apePopMod = value;
		}
	}

	public override float apeInfectionRate
	{
		get
		{
			return mData.apeInfectionRate;
		}
		set
		{
			mData.apeInfectionRate = value;
		}
	}

	public override float humanStrength
	{
		get
		{
			return mData.humanStrength;
		}
		set
		{
			mData.humanStrength = value;
		}
	}

	public override float localApeStrength
	{
		get
		{
			return mData.localApeStrength;
		}
		set
		{
			mData.localApeStrength = value;
		}
	}

	public override float apeActivityImpact
	{
		get
		{
			return mData.apeActivityImpact;
		}
		set
		{
			mData.apeActivityImpact = value;
		}
	}

	public override int apeColonyBubbleCounter
	{
		get
		{
			return mData.apeColonyBubbleCounter;
		}
		set
		{
			mData.apeColonyBubbleCounter = value;
		}
	}

	public override int droneAttackSuccessFlag
	{
		get
		{
			return mData.droneAttackSuccessFlag;
		}
		set
		{
			mData.droneAttackSuccessFlag = value;
		}
	}

	public override float localDroneCounter
	{
		get
		{
			return mData.localDroneCounter;
		}
		set
		{
			mData.localDroneCounter = value;
		}
	}

	public override float vampireUnderAttackFlag
	{
		get
		{
			return mData.vampireUnderAttackFlag;
		}
		set
		{
			mData.vampireUnderAttackFlag = value;
		}
	}

	public override float vampirePresenceCounter
	{
		get
		{
			return mData.vampirePresenceCounter;
		}
		set
		{
			mData.vampirePresenceCounter = value;
		}
	}

	public override ECastleState castleState
	{
		get
		{
			return mData.castleState;
		}
		set
		{
			mData.castleState = value;
		}
	}

	public override float fortDestroyedCounter
	{
		get
		{
			return mData.fortDestroyedCounter;
		}
		set
		{
			mData.fortDestroyedCounter = value;
		}
	}

	public override float fortResearchDays
	{
		get
		{
			return mData.fortResearchDays;
		}
		set
		{
			mData.fortResearchDays = value;
		}
	}

	public override float fortRebuildDelay
	{
		get
		{
			return mData.fortRebuildDelay;
		}
		set
		{
			mData.fortRebuildDelay = value;
		}
	}

	public override bool vampireSpawn
	{
		get
		{
			return mData.vampireSpawn;
		}
		set
		{
			mData.vampireSpawn = value;
		}
	}

	public override float fortHealth
	{
		get
		{
			return mData.fortHealth;
		}
		set
		{
			mData.fortHealth = value;
		}
	}

	public override float fortHealthMax
	{
		get
		{
			return mData.fortHealthMax;
		}
		set
		{
			mData.fortHealthMax = value;
		}
	}

	public override int consumeFlag
	{
		get
		{
			return mData.consumeFlag;
		}
		set
		{
			mData.consumeFlag = value;
		}
	}

	public override int lastConsumeTurn
	{
		get
		{
			return mData.lastConsumeTurn;
		}
		set
		{
			mData.lastConsumeTurn = value;
		}
	}

	public override int castleBubbleCounter
	{
		get
		{
			return mData.castleBubbleCounter;
		}
		set
		{
			mData.castleBubbleCounter = value;
		}
	}

	public override float localVampireActivity
	{
		get
		{
			return mData.localVampireActivity;
		}
		set
		{
			mData.localVampireActivity = value;
		}
	}

	public override int vampireObituaryCount
	{
		get
		{
			return mData.vampireObituaryCount;
		}
		set
		{
			mData.vampireObituaryCount = value;
		}
	}

	public override int numberDeadVampires
	{
		get
		{
			return mData.numberDeadVampires;
		}
		set
		{
			mData.numberDeadVampires = value;
		}
	}

	public override int castleObituaryCount
	{
		get
		{
			return mData.castleObituaryCount;
		}
		set
		{
			mData.castleObituaryCount = value;
		}
	}

	public override int vampireBirthCount
	{
		get
		{
			return mData.vampireBirthCount;
		}
		set
		{
			mData.vampireBirthCount = value;
		}
	}

	public override int fortAttackFailedFlag
	{
		get
		{
			return mData.fortAttackFailedFlag;
		}
		set
		{
			mData.fortAttackFailedFlag = value;
		}
	}

	public override int droneTargetFlag
	{
		get
		{
			return mData.droneTargetFlag;
		}
		set
		{
			mData.droneTargetFlag = value;
		}
	}

	public override int daysTillActive
	{
		get
		{
			return mData.daysTillActive;
		}
		set
		{
			mData.daysTillActive = value;
		}
	}

	public override float vampireHealthDamage
	{
		get
		{
			return mData.vampireHealthDamage;
		}
		set
		{
			mData.vampireHealthDamage = value;
		}
	}

	public override float H2DAdditional
	{
		get
		{
			return mData.H2DAdditional;
		}
		set
		{
			mData.H2DAdditional = value;
		}
	}

	public override bool peopleAttackVampire
	{
		get
		{
			return mData.peopleAttackVampire;
		}
		set
		{
			mData.peopleAttackVampire = value;
		}
	}

	public override bool castleBubbleShowing
	{
		get
		{
			return mData.castleBubbleShowing;
		}
		set
		{
			mData.castleBubbleShowing = value;
		}
	}

	private SPDisease spDisease => (SPDisease)disease;

	private SPCountry spCountry => (SPCountry)base.country;

	public SPLocalDisease()
	{
		mData = new SPLocalDiseaseData();
		borderStatusValue = 1f;
		localZombieDecayMultiplier = 1f;
		apeColonyBubbleCounter = 65500;
	}

	public static void TestLibrary()
	{
		SPLocalDiseaseData sPLocalDiseaseData = new SPLocalDiseaseData();
		SPLocalDiseaseData sPLocalDiseaseData2 = new SPLocalDiseaseData();
		sPLocalDiseaseData2.flaskEmpty = (sPLocalDiseaseData.flaskEmpty = 4);
		sPLocalDiseaseData2.localZombieCombatStrength = (sPLocalDiseaseData.localZombieCombatStrength = 0.456f);
		sPLocalDiseaseData2.cureRollout = (sPLocalDiseaseData.cureRollout = 0.541f);
		sPLocalDiseaseData2.localCorpseTransmission = (sPLocalDiseaseData.localCorpseTransmission = 0.798f);
		sPLocalDiseaseData2.prevInfected = (sPLocalDiseaseData.prevInfected = 871256124L);
		sPLocalDiseaseData2.apeSuitability = (sPLocalDiseaseData.apeSuitability = 0.5f);
		sPLocalDiseaseData2.apePopMod = (sPLocalDiseaseData.apePopMod = 1.9f);
		sPLocalDiseaseData2.localVampireActivity = (sPLocalDiseaseData.localVampireActivity = 0.3f);
		sPLocalDiseaseData2.daysTillActive = (sPLocalDiseaseData.daysTillActive = 5);
		sPLocalDiseaseData2.flaskEmpty *= 2;
		sPLocalDiseaseData2.localZombieCombatStrength += 0.111f;
		sPLocalDiseaseData2.cureRollout -= 0.03f;
		sPLocalDiseaseData2.localCorpseTransmission *= 3f;
		sPLocalDiseaseData2.prevInfected /= 2L;
		sPLocalDiseaseData2.apeSuitability += 1.86f;
		sPLocalDiseaseData2.apePopMod += 1f;
		sPLocalDiseaseData2.localVampireActivity += 34.5f;
		sPLocalDiseaseData2.daysTillActive += 23;
		sPLocalDiseaseData2.castleBubbleShowing = true;
		UnityEngine.Random.seed = 1;
		SPLocalDiseaseExternal.LocalDiseaseTest(sPLocalDiseaseData);
		if (sPLocalDiseaseData2.flaskEmpty != sPLocalDiseaseData.flaskEmpty)
		{
			UnityEngine.Debug.LogWarning("LocalDisease TEST 1 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease TEST 1 SUCCEED");
		}
		if (sPLocalDiseaseData2.localZombieCombatStrength != sPLocalDiseaseData.localZombieCombatStrength)
		{
			UnityEngine.Debug.LogWarning("LocalDisease TEST 2 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease TEST 2 SUCCEED");
		}
		if (sPLocalDiseaseData2.cureRollout != sPLocalDiseaseData.cureRollout)
		{
			UnityEngine.Debug.LogWarning("LocalDisease TEST 3 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease TEST 3 SUCCEED");
		}
		if (sPLocalDiseaseData2.localCorpseTransmission != sPLocalDiseaseData.localCorpseTransmission)
		{
			UnityEngine.Debug.LogWarning("LocalDisease TEST 4 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease TEST 4 SUCCEED");
		}
		if (sPLocalDiseaseData2.prevInfected != sPLocalDiseaseData.prevInfected)
		{
			UnityEngine.Debug.LogWarning("LocalDisease TEST 5 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease TEST 5 SUCCEED");
		}
		if (sPLocalDiseaseData2.apeSuitability != sPLocalDiseaseData.apeSuitability)
		{
			UnityEngine.Debug.LogWarning("LocalDisease TEST 6 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease TEST 6 SUCCEED");
		}
		if (sPLocalDiseaseData2.apePopMod != sPLocalDiseaseData.apePopMod)
		{
			UnityEngine.Debug.LogWarning("LocalDisease TEST 7 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease TEST 7 SUCCEED");
		}
		if (sPLocalDiseaseData2.localVampireActivity != sPLocalDiseaseData.localVampireActivity)
		{
			UnityEngine.Debug.LogWarning("LocalDisease TEST 8 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease TEST 8 SUCCEED");
		}
		if (sPLocalDiseaseData2.daysTillActive != sPLocalDiseaseData.daysTillActive)
		{
			UnityEngine.Debug.LogWarning("LocalDisease TEST 9 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease TEST 9 SUCCEED");
		}
		if (sPLocalDiseaseData2.castleBubbleShowing != sPLocalDiseaseData.castleBubbleShowing)
		{
			UnityEngine.Debug.LogWarning("LocalDisease TEST 10 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease TEST 10 SUCCEED");
		}
	}

	public override void GameUpdate()
	{
		if (disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
		{
			GameUpdate_Vampire();
			return;
		}
		World instance = World.instance;
		isSuperCureCountry = disease.superCureCountry == base.country;
		isNexus = disease.nexus == base.country;
		SPLocalDiseaseExternal.LocalDiseaseUpdate(mData, spCountry.mData, spDisease.diseaseData);
		base.country.GameUpdate();
		if (base.allInfected < 1 && base.country.currentPopulation > 0)
		{
			foreach (Country neighbour in base.country.neighbours)
			{
				LocalDisease localDisease = disease.GetLocalDisease(neighbour);
				if (localDisease.allInfected >= 1 && SPLocalDiseaseExternal.LandTransfer(spDisease.diseaseData, mData, spCountry.mData, ((SPLocalDisease)localDisease).mData, ((SPCountry)neighbour).mData, World.instance.landRoutesMult))
				{
					base.country.TransferPopulation(ModelUtils.IntRand(1, 10), Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.INFECTED, 0.0);
				}
			}
		}
		if (isSuperCureCountry && !disease.cureFlag && turnsSinceBluePlane++ > 20 && disease.globalAwareness > 0.5f && base.country.publicOrder > 0f && ModelUtils.FloatRand(0f, 1.3f) < ((float)disease.totalInfected + (float)disease.totalDead * 2f) / (float)instance.totalPopulation * disease.globalPriority / 100f)
		{
			turnsSinceBluePlane = 0;
			Country infectedCountry = disease.GetInfectedCountry(base.country);
			if (infectedCountry != null)
			{
				Vehicle vehicle = Vehicle.Create();
				vehicle.type = Vehicle.EVehicleType.Airplane;
				vehicle.subType = Vehicle.EVehicleSubType.Cure;
				vehicle.actingDisease = disease;
				vehicle.SetRoute(base.country, infectedCountry);
				World.instance.AddVehicle(vehicle);
			}
		}
		SPLocalDiseaseExternal.LocalDiseaseUpdateSecond(mData, spCountry.mData, spDisease.diseaseData);
		long num = 0L;
		if (disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
		{
			if (base.country.hasApeColony)
			{
				apeActivityLevel += 0.0001f;
				DrawApesFromNeighbours();
				if (apeInfectedPopulation < 1)
				{
					base.country.ChangeApeColonyStateF(EApeColonyState.APE_COLONY_NONE);
				}
			}
			if (apeInfectedPopulation < 1 && apeHealthyPopulation > 0)
			{
				foreach (Country neighbour2 in base.country.neighbours)
				{
					LocalDisease localDisease2 = neighbour2.GetLocalDisease(disease);
					if (localDisease2.apeInfectedPopulation >= 1 && SPLocalDiseaseExternal.ApeTransfer(spDisease.diseaseData, mData, spCountry.mData, ((SPLocalDisease)localDisease2).mData, ((SPCountry)neighbour2).mData))
					{
						base.country.TransferPopulation(ModelUtils.IntRand(5, 15), Country.EPopulationType.APE_HEALTHY, disease, Country.EPopulationType.APE_INFECTED, 0.0);
					}
				}
			}
			int hordeMoving = ((World.instance.GetHordeFromCountry(base.country) != null) ? 1 : 0);
			SPLocalDiseaseExternal.LocalSimianUpdateSecond(mData, spCountry.mData, spDisease.diseaseData, hordeMoving);
			int num2 = ModelUtils.IntRand(0, 5);
			float num3 = ModelUtils.FloatRand(0.5f, 1.3f);
			if (hasDrone)
			{
				daysSinceLocalDrone = 0;
				disease.daysSinceGlobalDrone = 0;
			}
			if (disease.droneAttackFlag > 0 && apeTotalAlivePopulation > 0f && base.country.publicOrder > 0.15f)
			{
				float num4 = (apePriorityLevelLocal / 10f + localPriority / 25f) * ((!base.country.apeHordeMoving) ? 1f : (5f * (1f - disease.apeSurvival * 0.5f))) * ((!base.country.hasApeColony) ? 1f : (3f * (1f - disease.apeSurvival * 0.7f))) * base.country.publicOrder * base.country.importance * num3 * apePopMod;
				localDroneCounter += num4;
				if (num2 < 1 && localDroneCounter >= (float)disease.droneThreshold && (float)disease.daysSinceGlobalDrone > Mathf.Clamp(130f - (localPriority + localDroneCounter / 2f), 12f, 70f))
				{
					CreateDrone();
				}
			}
			float num5 = 0f;
			if (disease.genSysWorking > 0 && apeStatusRampage == 0 && base.country.hasApeLab)
			{
				float num6 = 0f;
				num6 = ((disease.difficulty == 0) ? ((float)ModelUtils.IntRand(0, 1)) : ((disease.difficulty <= 2) ? ((float)ModelUtils.IntRand(0, 2)) : ((float)ModelUtils.IntRand(0, 3))));
				if (masterLabFlag > 0)
				{
					base.country.ChangeApeLabStateF(EApeLabState.APE_LAB_ACTIVE);
					SPLocalDiseaseExternal.LocalDiseaseApeLabUpdate(mData, spCountry.mData, spDisease.diseaseData, 1);
				}
				else if (base.country.currentPopulation < 1)
				{
					base.country.labDayCount = 0f;
					base.country.ChangeApeLabStateF(EApeLabState.APE_LAB_DESTROYED);
					if (disease.labDestroyDnaFlag > 0)
					{
						disease.evoPoints += 2;
					}
				}
				else if (base.country.publicOrder < 0.001f)
				{
					base.country.ChangeApeLabStateF(EApeLabState.APE_LAB_INACTIVE);
					base.country.labDayCount += num6;
					num5 = 1f;
				}
				else if (apeHealthyPopulation < 1 && apeInfectedPopulation > 0 && base.country.hasApeColony)
				{
					base.country.ChangeApeLabStateF(EApeLabState.APE_LAB_INACTIVE);
					base.country.labDayCount += num6;
					num5 = 1f;
				}
				else if (apeHealthyPopulation + apeInfectedPopulation > 0 && base.country.labDayCount < 10f)
				{
					base.country.ChangeApeLabStateF(EApeLabState.APE_LAB_INACTIVE);
					base.country.labDayCount += num6;
				}
				else if (apeHealthyPopulation + apeInfectedPopulation < 1)
				{
					base.country.ChangeApeLabStateF(EApeLabState.APE_LAB_INACTIVE);
					base.country.labDayCount += num6;
					num5 = 1f;
				}
				else if (apeHealthyPopulation + apeInfectedPopulation > 0)
				{
					base.country.ChangeApeLabStateF(EApeLabState.APE_LAB_ACTIVE);
					SPLocalDiseaseExternal.LocalDiseaseApeLabUpdate(mData, spCountry.mData, spDisease.diseaseData, 0);
				}
				else
				{
					base.country.ChangeApeLabStateF(EApeLabState.APE_LAB_INACTIVE);
				}
				if (base.country.apeLabStatus == EApeLabState.APE_LAB_INACTIVE && base.country.labDayCount > 15f)
				{
					localCureResearch += disease.labBaseResearch * ModelUtils.FloatRand(0.1f, 1f) * 0.05f * Mathf.Clamp(base.country.publicOrder * 2f, 0.1f, 1f);
					if (ModelUtils.IntRand(0, (int)Mathf.Max(1f, 20f - disease.difficultyVariable / 2f - disease.globalPriority / 10f)) < 1 && num5 > 0f && apeStatusRampage < 1)
					{
						Country suitableApeLabCountry = disease.GetSuitableApeLabCountry();
						if (suitableApeLabCountry != null)
						{
							Vehicle vehicle2 = Vehicle.Create();
							vehicle2.type = Vehicle.EVehicleType.Airplane;
							vehicle2.subType = Vehicle.EVehicleSubType.ApeLabPlane;
							vehicle2.actingDisease = disease;
							vehicle2.SetRoute(base.country, suitableApeLabCountry);
							World.instance.AddVehicle(vehicle2);
							World.instance.TrackLabPlane(vehicle2);
							base.country.ChangeApeLabStateF(EApeLabState.APE_LAB_NONE);
							base.country.labDayCount = -1f;
						}
						else
						{
							localCureResearch += disease.labBaseResearch * ModelUtils.FloatRand(0.5f, 1f) * Mathf.Clamp(base.country.publicOrder * 2f, 0.1f, 1f);
						}
					}
				}
			}
			if (apeStatusRampage > 0)
			{
				SPLocalDiseaseExternal.LocalDiseaseApeRampageUpdate(mData, spCountry.mData, spDisease.diseaseData);
				if (apeRampageMission == 1 && base.country.labDayCount < 1f)
				{
					apeStatusRampage = 0;
					apeRampageMission = 0;
					disease.labCounter = 0;
					if (base.country.apeLabStatus == EApeLabState.APE_LAB_INACTIVE && disease.difficulty > 1)
					{
						disease.globalCureResearch *= 0.9f;
					}
					else if (disease.difficulty < 1)
					{
						disease.globalCureResearch *= 0.7f;
					}
					else if (disease.difficulty < 2)
					{
						disease.globalCureResearch *= 0.75f;
					}
					else
					{
						disease.globalCureResearch *= 0.86f;
					}
					base.country.ChangeApeLabStateF(EApeLabState.APE_LAB_DESTROYED);
					World.instance.AddAchievement(EAchievement.A_gosimianfaeces);
					apeActivityImpact += 0.3f + localApeStrength;
					masterLabFlag = 0;
					base.country.labDayCount = 0f;
					if (disease.labDestroyDnaFlag > 0)
					{
						disease.evoPoints += 2;
					}
				}
				else if (apeRampageMission == 2 && apeHealthyPercent <= 0f)
				{
					apeStatusRampage = 0;
					apeRampageMission = 0;
				}
				else if ((++apeRampageCounter == 10 && apeRampageMission != 1) || apeInfectedPopulation < 1 || (float)apeInfectedPopulation < apeI2D)
				{
					apeStatusRampage = 0;
					apeRampageMission = 0;
				}
			}
			if (I2DAdditional > 0f)
			{
				base.country.TransferPopulation(I2DAdditional, Country.EPopulationType.INFECTED, disease, Country.EPopulationType.DEAD, 0.0);
				I2DAdditional = 0f;
			}
			base.country.TransferPopulation(H2I + infectedPopulationOverride, Country.EPopulationType.HEALTHY_SUSCEPTIBLE, disease, Country.EPopulationType.INFECTED, 0.0);
			double num7 = I2D + deadPopulationOverride;
			if (num7 < 0.0)
			{
				num7 = 0.0;
			}
			double number = base.country.TransferPopulation(num7, Country.EPopulationType.INFECTED, disease, Country.EPopulationType.DEAD, 0.0);
			base.country.TransferPopulation(number, Country.EPopulationType.HEALTHY_SUSCEPTIBLE, disease, Country.EPopulationType.DEAD, 0.0);
			base.country.TransferPopulation(susceptibleH2D, Country.EPopulationType.HEALTHY_SUSCEPTIBLE, disease, Country.EPopulationType.DEAD, 0.0);
			base.country.TransferPopulation(immuneH2D, Country.EPopulationType.HEALTHY_IMMUNE, disease, Country.EPopulationType.DEAD, 0.0);
			int num8 = (int)((double)apeH2I - base.country.TransferPopulation(apeH2I, Country.EPopulationType.APE_HEALTHY, disease, Country.EPopulationType.APE_INFECTED, 0.0));
			num = num8;
			number = base.country.TransferPopulation(apeI2D, Country.EPopulationType.APE_INFECTED, disease, Country.EPopulationType.APE_DEAD, 0.0);
			base.country.TransferPopulation(number, Country.EPopulationType.APE_HEALTHY, disease, Country.EPopulationType.APE_DEAD, 0.0);
			base.country.TransferPopulation(apeH2D, Country.EPopulationType.APE_HEALTHY, disease, Country.EPopulationType.APE_DEAD, 0.0);
			if (base.country.apeOriginalPopulation > 0)
			{
				SPLocalDiseaseExternal.LocalDiseaseApeActivityUpdate(mData, spCountry.mData, spDisease.diseaseData, num8);
			}
			else
			{
				UnityEngine.Debug.LogError("Country original ape population is 0. Should always be non-zero.");
			}
			if (apeFirstInfectionEffectDone == 0 && apeInfectedPopulation > 0)
			{
				apeFirstInfectionEffectDone = 1;
			}
			if (base.country.hasApeColony)
			{
				if (apeColonyBubbleCounter > 500)
				{
					apeColonyBubbleCounter = Mathf.Min(apeColonyBubbleCounter, 15 + ModelUtils.IntRand(0, 7));
				}
				if (--apeColonyBubbleCounter < 2)
				{
					apeColonyBubbleCounter = 37 + ModelUtils.IntRand(0, (int)(12f + disease.difficultyVariable));
					if (base.country.hasApeColony)
					{
						SpawnApeColonyBubble();
					}
				}
			}
			else
			{
				apeColonyBubbleCounter = 1000;
			}
		}
		else
		{
			if (I2DAdditional > 0f)
			{
				base.country.TransferPopulation(I2DAdditional, Country.EPopulationType.INFECTED, disease, Country.EPopulationType.DEAD, 0.0);
				I2DAdditional = 0f;
			}
			if (disease.diseaseType == Disease.EDiseaseType.NECROA && disease.zdayDone && zombie < 1000)
			{
				foreach (Country neighbour3 in base.country.neighbours)
				{
					LocalDisease localDisease3 = disease.GetLocalDisease(neighbour3);
					if (localDisease3.zombie >= 1 && SPLocalDiseaseExternal.ZombieTransfer(spDisease.diseaseData, mData, spCountry.mData, ((SPLocalDisease)localDisease3).mData, ((SPCountry)neighbour3).mData))
					{
						double number2 = base.country.TransferPopulation(ModelUtils.IntRand(1, 10), Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.ZOMBIE, 0.0);
						base.country.TransferPopulation(number2, Country.EPopulationType.INFECTED, disease, Country.EPopulationType.ZOMBIE, 0.0);
					}
				}
			}
			double num9 = base.country.TransferPopulation(H2I + infectedPopulationOverride, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.INFECTED, 0.0);
			num = (long)((double)(H2I + infectedPopulationOverride) - num9);
			double num10 = I2D + deadPopulationOverride;
			if (num10 < 0.0)
			{
				num10 = 0.0;
			}
			if (disease.zday)
			{
				float num11 = Mathf.Min(1f, ((float)disease.zdayCounter - 2f) / (float)disease.zdayLength);
				double number3 = base.country.TransferPopulation(num10 * (double)num11, Country.EPopulationType.INFECTED, disease, Country.EPopulationType.ZOMBIE, 0.0);
				base.country.TransferPopulation(number3, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.ZOMBIE, 0.0);
				number3 = base.country.TransferPopulation(num10 * (double)(1f - num11), Country.EPopulationType.INFECTED, disease, Country.EPopulationType.DEAD, 0.0);
				base.country.TransferPopulation(number3, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.DEAD, 0.0);
			}
			else if (disease.zdayDone)
			{
				double number4 = base.country.TransferPopulation(num10, Country.EPopulationType.INFECTED, disease, Country.EPopulationType.ZOMBIE, 0.0);
				base.country.TransferPopulation(number4, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.ZOMBIE, 0.0);
			}
			else
			{
				double num12 = base.country.TransferPopulation(num10, Country.EPopulationType.INFECTED, disease, Country.EPopulationType.DEAD, 0.0);
				if (num12 > 0.0)
				{
					double num13 = num12;
					double num14 = base.country.TransferPopulation(num12, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.DEAD, 0.0);
					num += (long)(num13 - num14);
				}
			}
		}
		if (!deadBonusShown && (disease.zday || disease.zdayDone) && base.country.deadPopulation + base.country.totalZombie >= base.country.originalPopulation - 1 && (killedPopulation > 0 || zombie > 0))
		{
			deadBonusShown = true;
			instance.AddBonusIcon(new BonusIcon(disease, base.country, BonusIcon.EBonusIconType.DEATH));
		}
		if (Z2D < 0f)
		{
			Z2D = 0f;
		}
		if (Z2DOverride < 0f)
		{
			Z2DOverride = 0f;
		}
		base.country.TransferPopulation(D2Z + D2ZOverride, Country.EPopulationType.DEAD, disease, Country.EPopulationType.ZOMBIE, 0.0);
		base.country.TransferPopulation(I2Z + I2ZOverride, Country.EPopulationType.INFECTED, disease, Country.EPopulationType.ZOMBIE, 0.0);
		base.country.TransferPopulation(H2Z + H2ZOverride, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.ZOMBIE, 0.0);
		base.country.TransferPopulation(Z2D + Z2DOverride, Country.EPopulationType.ZOMBIE, disease, Country.EPopulationType.DEAD, 0.0);
		if (disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
		{
			base.country.TransferPopulation(H2D + H2DOverride, Country.EPopulationType.HEALTHY_SUSCEPTIBLE, disease, Country.EPopulationType.DEAD, 0.0);
			base.country.healthyPopulation = base.country.healthyPopulationImmune + base.country.healthyPopulationSusceptible;
		}
		else
		{
			base.country.TransferPopulation(H2D + H2DOverride, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.DEAD, 0.0);
		}
		float num17 = (infectedPopulationOverride = (deadPopulationOverride = 0f));
		num17 = (Z2DOverride = 0f);
		num17 = (H2DOverride = num17);
		num17 = (H2ZOverride = num17);
		num17 = (D2ZOverride = (I2ZOverride = num17));
		disease.infectedThisTurn += num;
		disease.deadThisTurn += killedPopulation - prevKilled;
		disease.zombiesThisTurn += zombie - prevZombie;
		disease.infectedApesThisTurn += apeInfectedPopulation - prevInfectedApes;
		prevInfected = base.allInfected;
		prevZombie = zombie;
		prevKilled = killedPopulation;
		prevInfectedApes = apeInfectedPopulation;
		if (base.allInfected + zombie > 0 && !infectBonusShown)
		{
			infectBonusShown = true;
			disease.numInfectBubblesWithoutTouch++;
			BonusIcon bonusIcon = new BonusIcon(disease, base.country, BonusIcon.EBonusIconType.INFECT);
			instance.AddBonusIcon(bonusIcon);
		}
		int num23 = Mathf.Clamp((int)((base.country.medicalBudget + 1f) / 1000f), 1, 10);
		flaskBroken = Mathf.Clamp((int)((1f - base.country.publicOrder) * (float)num23), 0, 10);
		flaskResearched = Mathf.Clamp(Mathf.CeilToInt(cureResearchAllocation * (float)num23), 0, num23 - flaskBroken);
		if ((base.country.apeLabStatus == EApeLabState.APE_LAB_ACTIVE || base.country.apeLabStatus == EApeLabState.APE_LAB_INACTIVE) && disease.genSysWorking > 0)
		{
			flaskResearched = num23 - flaskBroken;
		}
		if (base.country.apeLabStatus == EApeLabState.APE_LAB_INACTIVE && disease.genSysWorking > 0)
		{
			flaskResearched = (num23 - flaskBroken) / 2;
		}
		flaskEmpty = num23 - flaskBroken - flaskResearched;
		originalPopulation = base.country.originalPopulation;
		uninfectedPopulation = base.uninfected;
	}

	public override float GetPublicOrderEffect()
	{
		return SPCountryExternal.GetPublicOrderEffect(mData);
	}

	public void GameUpdate_Vampire()
	{
		World instance = World.instance;
		isSuperCureCountry = disease.superCureCountry == base.country;
		isNexus = disease.nexus == base.country;
		SPLocalDiseaseExternal.LocalDiseaseUpdate_Vampire(mData, spCountry.mData, spDisease.diseaseData);
		if (base.country.apeLabStatus == EApeLabState.APE_LAB_INACTIVE)
		{
			if (daysTillActive == 0)
			{
				daysTillActive = ModelUtils.IntRand(5, 30);
			}
			if (--daysTillActive == 0)
			{
				base.country.ChangeApeLabStateF(EApeLabState.APE_LAB_ACTIVE);
				UnityEngine.Debug.Log("Vampire lab went active in: " + base.country.id);
			}
		}
		if ((base.country.apeLabStatus == EApeLabState.APE_LAB_ACTIVE || base.country.apeLabStatus == EApeLabState.APE_LAB_INACTIVE) && ((base.country.healthyPopulation == 0L && disease.shadowDayDone) || (!disease.shadowDayDone && base.country.healthyPopulation + base.allInfected == 0L)))
		{
			if (base.country.apeLabStatus == EApeLabState.APE_LAB_INACTIVE)
			{
				daysTillActive = 0;
			}
			UnityEngine.Debug.Log("Vampire lab destroyed in: " + base.country.id + " was : " + base.country.apeLabStatus);
			base.country.ChangeApeLabStateF(EApeLabState.APE_LAB_DESTROYED);
			disease.globalCureResearch *= 0.95f;
		}
		if (HasCastle())
		{
			castleBubbleCounter--;
			if (zombie > 0)
			{
				castleBubbleCounter--;
			}
		}
		if (HasCastle() && castleBubbleCounter <= 1 && ModelUtils.IntRand(0, 3) < 1 && !castleBubbleShowing && disease.numCastleBubblesWithoutTouch < 5)
		{
			SpawnCastleDnaBubble();
			castleBubbleCounter = 45 + ModelUtils.IntRand(5, 25 + disease.castleNumber * disease.castleNumber);
		}
		SPLocalDiseaseExternal.LocalDiseaseUpdateSecond_Vampire(mData, spCountry.mData, spDisease.diseaseData);
		SPCountry sPCountry = base.country as SPCountry;
		sPCountry.GameUpdate_Vampire();
		SPLocalDiseaseExternal.LocalDiseaseUpdateThird_Vampire(mData, spCountry.mData, spDisease.diseaseData);
		if (base.country.fortState == EFortState.FORT_ALIVE)
		{
			int num = ModelUtils.IntRand(5, 20);
			if (zombie > 0 && vampirePresenceCounter > (float)num)
			{
				base.country.localHumanCombatStrength -= 0.003f * (float)zombie;
				List<Vampire> vampires = disease.GetVampires(base.country);
				for (int i = 0; i < vampires.Count; i++)
				{
					vampires[i].vampireHealth -= ModelUtils.IntRand(0, 4);
				}
			}
		}
		sPCountry.TransmissionUpdate_Vampire();
		if (base.allInfected < 1 && base.country.currentPopulation > 0)
		{
			foreach (Country neighbour in base.country.neighbours)
			{
				LocalDisease localDisease = disease.GetLocalDisease(neighbour);
				if (localDisease.allInfected >= 1 && SPLocalDiseaseExternal.LandTransfer_Vampire(spDisease.diseaseData, mData, spCountry.mData, ((SPLocalDisease)localDisease).mData, ((SPCountry)neighbour).mData, World.instance.landRoutesMult))
				{
					base.country.TransferPopulation(ModelUtils.IntRand(1, 10), Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.INFECTED, 0.0);
				}
			}
		}
		EApeLabState apeLabStatus = base.country.apeLabStatus;
		List<Vampire> vampires2 = disease.GetVampires(base.country);
		if (zombie > 0 && disease.cureFlag && base.allInfected < 1)
		{
			for (int j = 0; j < vampires2.Count; j++)
			{
				vampires2[j].vampireHealth -= Mathf.Min(vampires2[j].vampireHealth * 0.2f + 2f, ModelUtils.FloatRand(1f, 1f + cureRollout * 0.3f));
			}
		}
		if (zombie > 0 && base.country.healthyPopulation + base.allInfected < 1)
		{
			for (int k = 0; k < vampires2.Count; k++)
			{
				vampires2[k].vampireHealth -= ModelUtils.IntRand(1, 3);
			}
		}
		float num2 = 0f;
		float num3 = 0f;
		float h = 0f;
		if (consumeFlag > 0)
		{
			for (int l = 0; l < vampires2.Count; l++)
			{
				num2 += vampires2[l].vampireHealth;
				num3 += vampires2[l].vampireHealthMax;
			}
			if (vampires2.Count > 0)
			{
				h = num3 / (float)vampires2.Count;
			}
		}
		vampireHealthDamage = 0f;
		peopleAttackVampire = false;
		SPLocalDiseaseExternal.LocalDiseaseUpdateFourth_Vampire(mData, spCountry.mData, spDisease.diseaseData, num2, num3, h);
		if (base.country.apeLabStatus != apeLabStatus)
		{
			UnityEngine.Debug.Log(string.Concat("Vampire lab state change from local disease update in: ", base.country.id, " was: ", apeLabStatus, " is now ", base.country.apeLabStatus));
			base.country.ChangeApeLabStateF(base.country.apeLabStatus, force: true);
		}
		if (vampireHealthDamage > 0f)
		{
			for (int m = 0; m < vampires2.Count; m++)
			{
				Vampire vampire = vampires2[m];
				float num4 = Mathf.Max(0f, vampireHealthDamage) / (float)vampires2.Count * ModelUtils.FloatRand(0.5f, 1.5f);
				num4 = Mathf.Min(vampire.vampireHealth + 1f, num4 + ((!(num4 > 0f)) ? 0f : 1f));
				vampire.vampireHealth -= num4;
			}
		}
		if (peopleAttackVampire)
		{
			float num5 = disease.humanCombatStrength + base.country.localHumanCombatStrength;
			for (int n = 0; n < vampires2.Count; n++)
			{
				Vampire vampire2 = vampires2[n];
				float a = ModelUtils.IntRand(0, (int)((1f * (1f + num5) + (float)disease.vampireInfectionBoost + localVampireActivity / 70f) * ((!HasCastle()) ? 1f : 0.1f) * (0f + (disease.shadowDayDone ? base.country.healthyPercent : (base.country.healthyPercent + infectedPercent)))));
				a = Mathf.Min(a, vampire2.vampireHealth * 0.05f + 0.1f);
				vampire2.vampireHealth -= Mathf.Max(a, 0f);
			}
		}
		for (int num6 = 0; num6 < vampires2.Count; num6++)
		{
			float num7 = 0f;
			Vampire vampire3 = vampires2[num6];
			if (!disease.cureFlag || zombie <= 0 || base.allInfected >= 1)
			{
				if (HasCastle() && zombie > 0 && base.country.fortState != EFortState.FORT_ALIVE && consumeFlag < 1)
				{
					num7 += Mathf.Max((0.01f + disease.castleHealingMod) * ModelUtils.FloatRand(0.9f, 1f) * vampire3.vampireHealthMax * ((disease.vampHealingBonus <= 0) ? 1f : 1.1f), 1f + ModelUtils.FloatRand(0.6f, 1f) + disease.castleHealingMod);
				}
				else if (zombie > 0 && base.country.fortState != EFortState.FORT_ALIVE && consumeFlag > 0 && base.country.healthyPopulation + base.allInfected > 10 && disease.vampHealSacrificeMod > 0f)
				{
					num7 += disease.vampHealSacrificeMod * vampire3.vampireHealthMax * ModelUtils.FloatRand(0.7f, 1.3f);
				}
			}
			vampire3.vampireHealth = Mathf.Min(vampire3.vampireHealth + num7, vampire3.vampireHealthMax);
			if (vampire3.vampireHealth <= 0f && zombie > 0)
			{
				Z2D += Mathf.Min(1f, zombie);
			}
		}
		long num8 = 0L;
		if (I2DAdditional > 0f)
		{
			base.country.TransferPopulation(I2DAdditional, Country.EPopulationType.INFECTED, disease, Country.EPopulationType.DEAD, 0.0);
			I2DAdditional = 0f;
		}
		if (H2DAdditional > 0f)
		{
			base.country.TransferPopulation(H2DAdditional, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.DEAD, 0.0);
			H2DAdditional = 0f;
		}
		double num9 = base.country.TransferPopulation(H2I + infectedPopulationOverride, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.INFECTED, 0.0);
		num8 = (long)((double)(H2I + infectedPopulationOverride) - num9);
		double num10 = I2D + deadPopulationOverride;
		if (num10 < 0.0)
		{
			num10 = 0.0;
		}
		double num11 = base.country.TransferPopulation(num10, Country.EPopulationType.INFECTED, disease, Country.EPopulationType.DEAD, 0.0);
		if (num11 > 0.0)
		{
			double num12 = num11;
			double num13 = base.country.TransferPopulation(num11, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.DEAD, 0.0);
			num8 += (long)(num12 - num13);
		}
		if (Z2D < 0f)
		{
			Z2D = 0f;
		}
		if (Z2DOverride < 0f)
		{
			Z2DOverride = 0f;
		}
		base.country.TransferPopulation(D2Z + D2ZOverride, Country.EPopulationType.DEAD, disease, Country.EPopulationType.ZOMBIE, 0.0);
		base.country.TransferPopulation(I2Z + I2ZOverride, Country.EPopulationType.INFECTED, disease, Country.EPopulationType.ZOMBIE, 0.0);
		base.country.TransferPopulation(H2Z + H2ZOverride, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.ZOMBIE, 0.0);
		base.country.TransferPopulation(Z2D + Z2DOverride, Country.EPopulationType.ZOMBIE, disease, Country.EPopulationType.DEAD, 0.0);
		base.country.TransferPopulation(H2D + H2DOverride, Country.EPopulationType.HEALTHY, disease, Country.EPopulationType.DEAD, 0.0);
		float num16 = (infectedPopulationOverride = (deadPopulationOverride = 0f));
		num16 = (Z2DOverride = 0f);
		num16 = (H2DOverride = num16);
		num16 = (H2ZOverride = num16);
		num16 = (D2ZOverride = (I2ZOverride = num16));
		disease.infectedThisTurn += num8;
		disease.deadThisTurn += killedPopulation - prevKilled;
		disease.zombiesThisTurn += zombie - prevZombie;
		disease.infectedApesThisTurn += apeInfectedPopulation - prevInfectedApes;
		prevInfected = base.allInfected;
		prevZombie = zombie;
		prevKilled = killedPopulation;
		prevInfectedApes = apeInfectedPopulation;
		if (base.allInfected > 0 && !infectBonusShown)
		{
			infectBonusShown = true;
			disease.numInfectBubblesWithoutTouch++;
			BonusIcon bonusIcon = new BonusIcon(disease, base.country, BonusIcon.EBonusIconType.INFECT);
			instance.AddBonusIcon(bonusIcon);
		}
		int num22 = Mathf.Clamp((int)((base.country.medicalBudget + 1f) / 1000f), 1, 10);
		flaskBroken = Mathf.Clamp((int)((1f - base.country.publicOrder) * (float)num22), 0, 10);
		flaskResearched = Mathf.Clamp(Mathf.CeilToInt(cureResearchAllocation * (float)num22), 0, num22 - flaskBroken);
		if ((base.country.apeLabStatus == EApeLabState.APE_LAB_ACTIVE || base.country.apeLabStatus == EApeLabState.APE_LAB_INACTIVE) && disease.genSysWorking > 0)
		{
			flaskResearched = num22 - flaskBroken;
		}
		if (base.country.apeLabStatus == EApeLabState.APE_LAB_INACTIVE && disease.genSysWorking > 0)
		{
			flaskResearched = (num22 - flaskBroken) / 2;
		}
		flaskEmpty = num22 - flaskBroken - flaskResearched;
		originalPopulation = base.country.originalPopulation;
		uninfectedPopulation = base.uninfected;
		weakestVampireHealth = 1f;
		for (int num23 = 0; num23 < vampires2.Count; num23++)
		{
			float num24 = vampires2[num23].vampireHealth / vampires2[num23].vampireHealthMax;
			if (num24 < weakestVampireHealth)
			{
				weakestVampireHealth = num24;
			}
		}
	}

	public new bool HasCastle()
	{
		return castleState == ECastleState.CASTLE_ALIVE;
	}

	public void SpawnCastleDnaBubble()
	{
		disease.numCastleBubblesWithoutTouch++;
		World.instance.AddBonusIcon(new BonusIcon(disease, base.country, BonusIcon.EBonusIconType.CASTLE));
	}

	public override void ClickCastleBubble(BonusIcon b)
	{
		float num = ((!(infectedPercent + ((disease.vampLairDnaQuicker <= 0) ? 0f : 0.1f) > 0.9f)) ? ((float)((infectedPercent + ((disease.vampLairDnaQuicker <= 0) ? 0f : 0.1f) > 0.65f) ? 1 : ((!(infectedPercent + ((disease.vampLairDnaQuicker <= 0) ? 0f : 0.09f) > 0.4f)) ? ((!(infectedPercent + ((disease.vampLairDnaQuicker <= 0) ? 0f : 0.05f) > 0.08f)) ? (-2) : (-1)) : 0))) : 1.5f);
		int num2 = (int)Mathf.Max(1f, (float)(2 + zombie) + num + (float)ModelUtils.IntRand(0, (int)(1f + Mathf.Round((disease.castleDnaCounter <= 0) ? 0f : (disease.globalInfectedPercent * (float)disease.castleDnaCounter)))));
		disease.evoPoints += num2;
		CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.EVO_POINTS, World.instance.DiseaseTurn, World.instance.eventTurn, disease, num2);
	}
}
