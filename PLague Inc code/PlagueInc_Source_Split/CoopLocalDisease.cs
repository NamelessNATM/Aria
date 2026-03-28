// Extracted from Monolith
public class CoopLocalDisease : LocalDisease
{
	public bool isVisible;

	public CoopLocalDiseaseData mData;

	public double dominationCounter;

	public bool isFirstInfected;

	public bool isFirstFullInfected;

	public bool checkedFirstFullInfection;

	private int nexusBonusTick = -1;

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
			if (value < 0)
			{
				UnityEngine.Debug.LogError("Negative controlled infected!");
			}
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
			if (value < 0)
			{
				UnityEngine.Debug.LogError("Negative uncontrolled infected!");
			}
			mData.uncontrolledInfected = value;
		}
	}

	public float NonControlInfectMod { get; set; }

	public float LocalNonControlInfectAttack { get; set; }

	public float ControlInfectDefence { get; set; }

	public float NonControlLethalMod { get; set; }

	public float NonControlLethalAttack { get; set; }

	public float ControlLethalDefence { get; set; }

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
			return (float)mData.localPriority;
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
			return (float)mData.localBonusPriority;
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
			return (float)mData.localCureResearch;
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
			return (float)mData.cureResearchAllocation;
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
			return (float)mData.localPriorityCounter;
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
			return (float)mData.localInfectiousness;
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
			return (float)mData.localSeverity;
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
			return (float)mData.localLethality;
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
			return (float)mData.localCorpseTransmission;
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
			return (float)mData.localInfectedPercent;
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

	public override float infectedPopulationOverride
	{
		get
		{
			return (float)mData.infectedPopulationOverride;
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
			return (float)mData.deadPopulationOverride;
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
			return (float)mData.maxDeadChangePerTurn;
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
			return (float)mData.H2I;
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
			return (float)mData.I2D;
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
			return (float)mData.D2Z;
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
			return (float)mData.I2Z;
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
			return (float)mData.H2Z;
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
			return (float)mData.H2D;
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
			return (float)mData.Z2D;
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
			return (float)mData.D2ZOverride;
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
			return (float)mData.I2ZOverride;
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
			return (float)mData.H2ZOverride;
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
			return (float)mData.H2DOverride;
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
			return (float)mData.Z2DOverride;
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
			return (float)mData.cureRollout;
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
			return (float)mData.borderStatusValue;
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
			return (float)mData.localZombieCombatStrength;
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
			return (float)mData.localZombieCombatStrengthMax;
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
			return (float)mData.localZombieDecayMultiplier;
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
			return (float)mData.localZombieDecayOverride;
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
			return (float)mData.maxDecayChangePerTurn;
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
			return (float)mData.I2DAdditional;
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
			return (float)mData.healthyImmunePercent;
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
			return (float)mData.healthySusceptiblePercent;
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
			return (float)mData.apeTotalAlivePopulation;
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
			return (float)mData.apeH2I;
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
			return (float)mData.apeI2D;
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
			return (float)mData.apeH2D;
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
			return (float)mData.apePercCaptivity;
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
			return (float)mData.apeHealthyPercent;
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
			return (float)mData.apeInfectedPercent;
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
			return (float)mData.apeDeadPercent;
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
			return (float)mData.immuneH2D;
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
			return (float)mData.susceptibleH2D;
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
			return (float)mData.apePriorityLevelLocal;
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
			return (float)mData.apePriorityLevelLocalRaw;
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
			return (float)mData.apeActivityLevel;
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
			return (float)mData.apeSuitability;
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
			return (float)mData.localApeInfectiousness;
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
			return (float)mData.localApeLethality;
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
			return (float)mData.apePopMod;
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
			return (float)mData.apeInfectionRate;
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
			return (float)mData.humanStrength;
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
			return (float)mData.localApeStrength;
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
			return (float)mData.apeActivityImpact;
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
			return (float)mData.localDroneCounter;
		}
		set
		{
			mData.localDroneCounter = value;
		}
	}

	public double gemBonusInfectivity
	{
		get
		{
			return mData.gemBonusInfectivity;
		}
		set
		{
			mData.gemBonusInfectivity = value;
		}
	}

	public double gemBonusSeverity
	{
		get
		{
			return mData.gemBonusSeverity;
		}
		set
		{
			mData.gemBonusSeverity = value;
		}
	}

	public double gemBonusLethality
	{
		get
		{
			return mData.gemBonusLethality;
		}
		set
		{
			mData.gemBonusLethality = value;
		}
	}

	public double gemBonusInfectivityMultiplier
	{
		get
		{
			return mData.gemBonusInfectivityMultiplier;
		}
		set
		{
			mData.gemBonusInfectivityMultiplier = value;
		}
	}

	public double gemBonusSeverityMultiplier
	{
		get
		{
			return mData.gemBonusSeverityMultiplier;
		}
		set
		{
			mData.gemBonusSeverityMultiplier = value;
		}
	}

	public double gemBonusLethalityMultiplier
	{
		get
		{
			return mData.gemBonusLethalityMultiplier;
		}
		set
		{
			mData.gemBonusLethalityMultiplier = value;
		}
	}

	public double gemBonusLocalConditionMultiplierMin
	{
		get
		{
			return mData.gemBonusLocalConditionMultiplierMin;
		}
		set
		{
			mData.gemBonusLocalConditionMultiplierMin = value;
		}
	}

	public double gemBonusLocalConditionMultiplierMax
	{
		get
		{
			return mData.gemBonusLocalConditionMultiplierMax;
		}
		set
		{
			mData.gemBonusLocalConditionMultiplierMax = value;
		}
	}

	public int immuneShockCounter
	{
		get
		{
			return mData.immuneShockCounter;
		}
		set
		{
			mData.immuneShockCounter = value;
		}
	}

	public int unscheduledFlightCounter
	{
		get
		{
			return mData.unscheduledFlightCounter;
		}
		set
		{
			mData.unscheduledFlightCounter = value;
		}
	}

	public int benignMimicCounter
	{
		get
		{
			return mData.benignMimicCounter;
		}
		set
		{
			mData.benignMimicCounter = value;
		}
	}

	public int infectBoostCounter
	{
		get
		{
			return mData.infectBoostCounter;
		}
		set
		{
			mData.infectBoostCounter = value;
		}
	}

	public int lethalBoostCounter
	{
		get
		{
			return mData.lethalBoostCounter;
		}
		set
		{
			mData.lethalBoostCounter = value;
		}
	}

	public int coopLabLocalCounter
	{
		get
		{
			return mData.coopLabLocalCounter;
		}
		set
		{
			mData.coopLabLocalCounter = value;
		}
	}

	public int coopLabDaysActive
	{
		get
		{
			return mData.coopLabDaysActive;
		}
		set
		{
			mData.coopLabDaysActive = value;
		}
	}

	public float diseaseSpecificLocalInfectiousness
	{
		get
		{
			return (float)mData.diseaseSpecificLocalInfectiousness;
		}
		set
		{
			mData.diseaseSpecificLocalInfectiousness = value;
		}
	}

	public float diseaseSpecificLocalLethality
	{
		get
		{
			return (float)mData.diseaseSpecificLocalLethality;
		}
		set
		{
			mData.diseaseSpecificLocalLethality = value;
		}
	}

	private CoopDisease mpDisease => (CoopDisease)disease;

	private CoopCountry mpCountry => (CoopCountry)base.country;

	public CoopLocalDisease()
	{
		mData = new CoopLocalDiseaseData();
		mData.borderStatusValue = 1.0;
		mData.localZombieDecayMultiplier = 1.0;
		mData.apeColonyBubbleCounter = 65500;
		dominationCounter = 0.0;
		NonControlInfectMod = 1f;
		LocalNonControlInfectAttack = 0f;
		ControlInfectDefence = 0f;
		NonControlLethalMod = 1f;
		NonControlLethalAttack = 0f;
		ControlLethalDefence = 0f;
	}

	public static void TestLibrary()
	{
		CoopLocalDiseaseData coopLocalDiseaseData = new CoopLocalDiseaseData();
		CoopLocalDiseaseData coopLocalDiseaseData2 = new CoopLocalDiseaseData();
		coopLocalDiseaseData.countryNumber = (coopLocalDiseaseData2.countryNumber = 999999);
		coopLocalDiseaseData.diseaseID = (coopLocalDiseaseData2.diseaseID = 2);
		coopLocalDiseaseData.killedPopulation = (coopLocalDiseaseData2.killedPopulation = 3L);
		long num3 = (coopLocalDiseaseData.controlledInfected = (coopLocalDiseaseData2.controlledInfected = 4L));
		coopLocalDiseaseData.zombie = (coopLocalDiseaseData2.zombie = 5L);
		coopLocalDiseaseData.uncontrolledInfected = (coopLocalDiseaseData2.uncontrolledInfected = 6L);
		coopLocalDiseaseData.prevKilled = (coopLocalDiseaseData2.prevKilled = 7L);
		coopLocalDiseaseData.prevInfected = (coopLocalDiseaseData2.prevInfected = 8L);
		coopLocalDiseaseData.prevZombie = (coopLocalDiseaseData2.prevZombie = 9L);
		coopLocalDiseaseData.prevInfectedApes = (coopLocalDiseaseData2.prevInfectedApes = 10L);
		coopLocalDiseaseData.localPriority = (coopLocalDiseaseData2.localPriority = 11.01);
		coopLocalDiseaseData.localBonusPriority = (coopLocalDiseaseData2.localBonusPriority = 12.01);
		coopLocalDiseaseData.localCureResearch = (coopLocalDiseaseData2.localCureResearch = 13.01);
		coopLocalDiseaseData.cureResearchAllocation = (coopLocalDiseaseData2.cureResearchAllocation = 14.01);
		coopLocalDiseaseData.localPriorityCounter = (coopLocalDiseaseData2.localPriorityCounter = 15.01);
		coopLocalDiseaseData.localInfectiousness = (coopLocalDiseaseData2.localInfectiousness = 16.01);
		coopLocalDiseaseData.localSeverity = (coopLocalDiseaseData2.localSeverity = 17.01);
		coopLocalDiseaseData.localLethality = (coopLocalDiseaseData2.localLethality = 18.01);
		coopLocalDiseaseData.localCorpseTransmission = (coopLocalDiseaseData2.localCorpseTransmission = 19.01);
		coopLocalDiseaseData.localInfectedPercent = (coopLocalDiseaseData2.localInfectedPercent = 20.01);
		coopLocalDiseaseData.deadPercent = (coopLocalDiseaseData2.deadPercent = 21.01);
		coopLocalDiseaseData.infectedPercent = (coopLocalDiseaseData2.infectedPercent = 22.01);
		coopLocalDiseaseData.zombiePercent = (coopLocalDiseaseData2.zombiePercent = 23.01);
		coopLocalDiseaseData.infectedPopulationOverride = (coopLocalDiseaseData2.infectedPopulationOverride = 24.01);
		coopLocalDiseaseData.deadPopulationOverride = (coopLocalDiseaseData2.deadPopulationOverride = 25.01);
		coopLocalDiseaseData.maxDeadChangePerTurn = (coopLocalDiseaseData2.maxDeadChangePerTurn = 26.01);
		coopLocalDiseaseData.H2I = (coopLocalDiseaseData2.H2I = 27.01);
		coopLocalDiseaseData.I2D = (coopLocalDiseaseData2.I2D = 28.01);
		coopLocalDiseaseData.D2Z = (coopLocalDiseaseData2.D2Z = 29.01);
		coopLocalDiseaseData.I2Z = (coopLocalDiseaseData2.I2Z = 30.01);
		coopLocalDiseaseData.H2Z = (coopLocalDiseaseData2.H2Z = 31.01);
		coopLocalDiseaseData.H2D = (coopLocalDiseaseData2.H2D = 32.01);
		coopLocalDiseaseData.Z2D = (coopLocalDiseaseData2.Z2D = 33.01);
		coopLocalDiseaseData.D2ZOverride = (coopLocalDiseaseData2.D2ZOverride = 27.01);
		coopLocalDiseaseData.I2ZOverride = (coopLocalDiseaseData2.I2ZOverride = 28.01);
		coopLocalDiseaseData.H2ZOverride = (coopLocalDiseaseData2.H2ZOverride = 29.01);
		coopLocalDiseaseData.H2DOverride = (coopLocalDiseaseData2.H2DOverride = 30.01);
		coopLocalDiseaseData.Z2DOverride = (coopLocalDiseaseData2.Z2DOverride = 31.01);
		coopLocalDiseaseData.cureRollout = (coopLocalDiseaseData2.cureRollout = 32.01);
		coopLocalDiseaseData.borderStatusValue = (coopLocalDiseaseData2.borderStatusValue = 33.01);
		coopLocalDiseaseData.turnsSinceBluePlane = (coopLocalDiseaseData2.turnsSinceBluePlane = 34);
		bool flag2 = (coopLocalDiseaseData2.isSuperCureCountry = true);
		coopLocalDiseaseData.isSuperCureCountry = flag2;
		flag2 = (coopLocalDiseaseData2.isNexus = true);
		coopLocalDiseaseData.isNexus = flag2;
		coopLocalDiseaseData.originalPopulation = (coopLocalDiseaseData2.originalPopulation = 35L);
		coopLocalDiseaseData.uninfectedPopulation = (coopLocalDiseaseData2.uninfectedPopulation = 36L);
		coopLocalDiseaseData.flaskBroken = (coopLocalDiseaseData2.flaskBroken = 37);
		coopLocalDiseaseData.flaskResearched = (coopLocalDiseaseData2.flaskResearched = 38);
		coopLocalDiseaseData.flaskEmpty = (coopLocalDiseaseData2.flaskEmpty = 39);
		coopLocalDiseaseData.I2DAdditional = (coopLocalDiseaseData2.I2DAdditional = 40.1);
		coopLocalDiseaseData2.countryNumber += 1024;
		coopLocalDiseaseData2.diseaseID += 2048;
		coopLocalDiseaseData2.killedPopulation += 1024L;
		coopLocalDiseaseData2.controlledInfected += 1024L;
		coopLocalDiseaseData2.zombie += 1024L;
		coopLocalDiseaseData2.uncontrolledInfected += 1024L;
		coopLocalDiseaseData2.prevKilled += 1024L;
		coopLocalDiseaseData2.prevInfected += 1024L;
		coopLocalDiseaseData2.prevZombie += 1024L;
		coopLocalDiseaseData2.prevInfectedApes += 1024L;
		coopLocalDiseaseData2.localPriority *= 2.450000047683716;
		coopLocalDiseaseData2.localBonusPriority *= 2.450000047683716;
		coopLocalDiseaseData2.localCureResearch *= 2.450000047683716;
		coopLocalDiseaseData2.cureResearchAllocation *= 2.450000047683716;
		coopLocalDiseaseData2.localPriorityCounter *= 2.450000047683716;
		coopLocalDiseaseData2.localInfectiousness *= 2.450000047683716;
		coopLocalDiseaseData2.localSeverity *= 2.450000047683716;
		coopLocalDiseaseData2.localLethality *= 2.450000047683716;
		coopLocalDiseaseData2.localCorpseTransmission *= 2.450000047683716;
		coopLocalDiseaseData2.localInfectedPercent *= 2.450000047683716;
		coopLocalDiseaseData2.deadPercent *= 2.450000047683716;
		coopLocalDiseaseData2.infectedPercent *= 2.450000047683716;
		coopLocalDiseaseData2.zombiePercent *= 2.450000047683716;
		coopLocalDiseaseData2.infectedPopulationOverride *= 2.450000047683716;
		coopLocalDiseaseData2.deadPopulationOverride *= 2.450000047683716;
		coopLocalDiseaseData2.maxDeadChangePerTurn *= 2.450000047683716;
		coopLocalDiseaseData2.H2I *= 2.450000047683716;
		coopLocalDiseaseData2.I2D *= 2.450000047683716;
		coopLocalDiseaseData2.D2Z *= 2.450000047683716;
		coopLocalDiseaseData2.I2Z *= 2.450000047683716;
		coopLocalDiseaseData2.H2Z *= 2.450000047683716;
		coopLocalDiseaseData2.H2D *= 2.450000047683716;
		coopLocalDiseaseData2.Z2D *= 2.450000047683716;
		coopLocalDiseaseData2.D2ZOverride *= 2.450000047683716;
		coopLocalDiseaseData2.I2ZOverride *= 2.450000047683716;
		coopLocalDiseaseData2.H2ZOverride *= 2.450000047683716;
		coopLocalDiseaseData2.H2DOverride *= 2.450000047683716;
		coopLocalDiseaseData2.Z2DOverride *= 2.450000047683716;
		coopLocalDiseaseData2.cureRollout *= 2.450000047683716;
		coopLocalDiseaseData2.borderStatusValue *= 2.450000047683716;
		coopLocalDiseaseData2.turnsSinceBluePlane += 1024;
		coopLocalDiseaseData2.isSuperCureCountry = false;
		coopLocalDiseaseData2.isNexus = false;
		coopLocalDiseaseData2.originalPopulation += 1024L;
		coopLocalDiseaseData2.uninfectedPopulation += 1024L;
		coopLocalDiseaseData2.flaskBroken += 1024;
		coopLocalDiseaseData2.flaskResearched += 1024;
		coopLocalDiseaseData2.flaskEmpty += 1024;
		coopLocalDiseaseData2.I2DAdditional *= 2.450000047683716;
		coopLocalDiseaseData2.gemBonusInfectivity += 31.01;
		coopLocalDiseaseData2.gemBonusSeverity += 31.02;
		coopLocalDiseaseData2.gemBonusLethality += 31.03;
		coopLocalDiseaseData2.gemBonusInfectivityMultiplier += 31.04;
		coopLocalDiseaseData2.gemBonusSeverityMultiplier += 31.05;
		coopLocalDiseaseData2.gemBonusLethalityMultiplier += 31.06;
		coopLocalDiseaseData2.gemBonusLocalConditionMultiplierMin += 31.07;
		coopLocalDiseaseData2.gemBonusLocalConditionMultiplierMax += 31.08;
		UnityEngine.Random.seed = 1;
		CoopLocalDiseaseExternal.LocalDiseaseTest(coopLocalDiseaseData);
		if (coopLocalDiseaseData.diseaseID != coopLocalDiseaseData2.diseaseID)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.diseaseID: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.diseaseID: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.countryNumber != coopLocalDiseaseData2.countryNumber)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.countryNumber: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.countryNumber: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.killedPopulation != coopLocalDiseaseData2.killedPopulation)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.killedPopulation: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.killedPopulation: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.controlledInfected != coopLocalDiseaseData2.controlledInfected)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.controlledInfected: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.controlledInfected: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.zombie != coopLocalDiseaseData2.zombie)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.zombie: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.zombie: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.uncontrolledInfected != coopLocalDiseaseData2.uncontrolledInfected)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.uncontrolledInfected: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.uncontrolledInfected: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.prevKilled != coopLocalDiseaseData2.prevKilled)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.prevKilled: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.prevKilled: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.prevInfected != coopLocalDiseaseData2.prevInfected)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.prevInfected: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.prevInfected: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.prevZombie != coopLocalDiseaseData2.prevZombie)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.prevZombie: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.prevZombie: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.prevInfectedApes != coopLocalDiseaseData2.prevInfectedApes)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.prevInfectedApes: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.prevInfectedApes: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.localPriority != coopLocalDiseaseData2.localPriority)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localPriority: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localPriority: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.localBonusPriority != coopLocalDiseaseData2.localBonusPriority)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localBonusPriority: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localBonusPriority: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.localCureResearch != coopLocalDiseaseData2.localCureResearch)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localCureResearch: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localCureResearch: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.localCureResearch != coopLocalDiseaseData2.localCureResearch)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localCureResearch: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localCureResearch: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.cureResearchAllocation != coopLocalDiseaseData2.cureResearchAllocation)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.cureResearchAllocation: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.cureResearchAllocation: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.localPriorityCounter != coopLocalDiseaseData2.localPriorityCounter)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localPriorityCounter: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localPriorityCounter: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.localInfectiousness != coopLocalDiseaseData2.localInfectiousness)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localInfectiousness: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localInfectiousness: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.localSeverity != coopLocalDiseaseData2.localSeverity)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localSeverity: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localSeverity: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.localLethality != coopLocalDiseaseData2.localLethality)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localLethality: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localLethality: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.localCorpseTransmission != coopLocalDiseaseData2.localCorpseTransmission)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localCorpseTransmission: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localCorpseTransmission: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.localInfectedPercent != coopLocalDiseaseData2.localInfectedPercent)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localInfectedPercent: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localInfectedPercent: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.deadPercent != coopLocalDiseaseData2.deadPercent)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.deadPercent: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.deadPercent: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.infectedPercent != coopLocalDiseaseData2.infectedPercent)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.infectedPercent: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.infectedPercent: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.zombiePercent != coopLocalDiseaseData2.zombiePercent)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.zombiePercent: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.zombiePercent: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.infectedPopulationOverride != coopLocalDiseaseData2.infectedPopulationOverride)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.infectedPopulationOverride: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.infectedPopulationOverride: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.deadPopulationOverride != coopLocalDiseaseData2.deadPopulationOverride)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.deadPopulationOverride: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.deadPopulationOverride: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.maxDeadChangePerTurn != coopLocalDiseaseData2.maxDeadChangePerTurn)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.maxDeadChangePerTurn: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.maxDeadChangePerTurn: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.H2I != coopLocalDiseaseData2.H2I)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.H2I: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.H2I: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.I2D != coopLocalDiseaseData2.I2D)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.I2D: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.I2D: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.D2Z != coopLocalDiseaseData2.D2Z)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.D2Z: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.D2Z: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.I2Z != coopLocalDiseaseData2.I2Z)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.I2Z: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.I2Z: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.H2Z != coopLocalDiseaseData2.H2Z)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.H2z: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.H2z: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.H2D != coopLocalDiseaseData2.H2D)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.H2D: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.H2D: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.Z2D != coopLocalDiseaseData2.Z2D)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.Z2D: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.Z2D: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.D2ZOverride != coopLocalDiseaseData2.D2ZOverride)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.D2ZOverride: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.D2ZOverride: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.I2ZOverride != coopLocalDiseaseData2.I2ZOverride)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.I2ZOverride: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.I2ZOverride: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.H2ZOverride != coopLocalDiseaseData2.H2ZOverride)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.H2ZOverride: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.H2ZOverride: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.H2DOverride != coopLocalDiseaseData2.H2DOverride)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.H2DOverride: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.H2DOverride: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.Z2DOverride != coopLocalDiseaseData2.Z2DOverride)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.Z2DOverride: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.Z2DOverride: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.cureRollout != coopLocalDiseaseData2.cureRollout)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.cureRollout: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.cureRollout: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.borderStatusValue != coopLocalDiseaseData2.borderStatusValue)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.borderStatusValue: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.borderStatusValue: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.turnsSinceBluePlane != coopLocalDiseaseData2.turnsSinceBluePlane)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.turnsSinceBluePlane: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.turnsSinceBluePlane: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.isSuperCureCountry != coopLocalDiseaseData2.isSuperCureCountry)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.isSuperCureCountry: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.isSuperCureCountry: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.isNexus != coopLocalDiseaseData2.isNexus)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.isNexus: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.isNexus: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.originalPopulation != coopLocalDiseaseData2.originalPopulation)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.originalPopulation: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.originalPopulation: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.uninfectedPopulation != coopLocalDiseaseData2.uninfectedPopulation)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.uninfectedPopulation: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.uninfectedPopulation: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.flaskBroken != coopLocalDiseaseData2.flaskBroken)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.flaskBroken: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.flaskBroken: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.flaskResearched != coopLocalDiseaseData2.flaskResearched)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.flaskResearched: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.flaskResearched: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.flaskEmpty != coopLocalDiseaseData2.flaskEmpty)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.flaskEmpty: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.flaskEmpty: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.I2DAdditional != coopLocalDiseaseData2.I2DAdditional)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.I2DAdditional: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.I2DAdditional: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.gemBonusInfectivity != coopLocalDiseaseData2.gemBonusInfectivity)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.gemBonusInfectivity: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.gemBonusInfectivity: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.gemBonusSeverity != coopLocalDiseaseData2.gemBonusSeverity)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.gemBonusSeverity: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.gemBonusSeverity: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.gemBonusLethality != coopLocalDiseaseData2.gemBonusLethality)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.gemBonusLethality: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.gemBonusLethality: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.gemBonusInfectivityMultiplier != coopLocalDiseaseData2.gemBonusInfectivityMultiplier)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.gemBonusInfectivityMultiplier: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.gemBonusInfectivityMultiplier: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.gemBonusSeverityMultiplier != coopLocalDiseaseData2.gemBonusSeverityMultiplier)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.gemBonusSeverityMultiplier: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.gemBonusSeverityMultiplier: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.gemBonusLethalityMultiplier != coopLocalDiseaseData2.gemBonusLethalityMultiplier)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.gemBonusLethalityMultiplier: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.gemBonusLethalityMultiplier: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.gemBonusLocalConditionMultiplierMin != coopLocalDiseaseData2.gemBonusLocalConditionMultiplierMin)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.gemBonusLocalConditionMultiplierMin: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.gemBonusLocalConditionMultiplierMin: TEST SUCCEED");
		}
		if (coopLocalDiseaseData.gemBonusLocalConditionMultiplierMax != coopLocalDiseaseData2.gemBonusLocalConditionMultiplierMax)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.gemBonusLocalConditionMultiplierMax: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.gemBonusLocalConditionMultiplierMax: TEST SUCCEED");
		}
	}

	public override void GameUpdate()
	{
		CoopWorld coopWorld = (CoopWorld)World.instance;
		isSuperCureCountry = disease.superCureCountry == base.country;
		isNexus = disease.nexus == base.country;
		double num2 = (gemBonusSeverity = 0.0);
		num2 = (gemBonusInfectivity = (gemBonusLethality = num2));
		num2 = (gemBonusSeverityMultiplier = 1.0);
		num2 = (gemBonusInfectivityMultiplier = (gemBonusLethalityMultiplier = num2));
		num2 = (gemBonusLocalConditionMultiplierMin = (gemBonusLocalConditionMultiplierMax = 0.0));
		if (base.allInfected < 1)
		{
			cureResearchAllocation = 0f;
		}
		CoopCountry coopCountry = (CoopCountry)base.country;
		CoopLocalDiseaseExternal.LocalDiseaseUpdate(mData, mpCountry.mData, mpDisease.mData);
		if (base.allInfected < 1 && base.country.currentPopulation > 0)
		{
			foreach (Country neighbour in base.country.neighbours)
			{
				LocalDisease localDisease = disease.GetLocalDisease(neighbour);
				if (localDisease.allInfected >= 1 && CoopLocalDiseaseExternal.LandTransfer(mpDisease.mData, mData, mpCountry.mData, ((CoopLocalDisease)localDisease).mData, ((CoopCountry)neighbour).mData, World.instance.landRoutesMult))
				{
					mpCountry.TransferInfected(ModelUtils.IntRand(1, 10), disease);
				}
			}
		}
		if (isSuperCureCountry && !disease.cureFlag && mData.turnsSinceBluePlane++ > 20 && disease.globalAwareness > 0.5f && base.country.publicOrder > 0f && ModelUtils.FloatRand(0f, 1.3f) < ((float)disease.totalInfected + (float)disease.totalDead * 2f) / (float)coopWorld.totalPopulation * disease.globalPriority / 100f)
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
		CoopLocalDiseaseExternal.LocalDiseaseUpdateSecond(mData, mpCountry.mData, mpDisease.mData);
		CoopLocalDisease coopLocalDisease = null;
		CoopDisease coopDisease = null;
		if (base.country.localDiseases.Count > 1)
		{
			coopLocalDisease = ((base.country.localDiseases[0] != this) ? (base.country.localDiseases[0] as CoopLocalDisease) : (base.country.localDiseases[1] as CoopLocalDisease));
			coopDisease = coopLocalDisease.disease as CoopDisease;
			if (!(coopDisease.DominationFlag > 0f))
			{
			}
		}
		if (base.allInfected > 0)
		{
			if (!infectBonusShown)
			{
				infectBonusShown = true;
				disease.numInfectBubblesWithoutTouch++;
				if (base.country.diseaseNexus != null && base.country.diseaseNexus != disease)
				{
					(World.instance as CoopWorld).UpdateNexus(disease, base.country);
				}
				BonusIcon bonusIcon = new BonusIcon(disease, base.country, BonusIcon.EBonusIconType.INFECT);
				coopWorld.AddBonusIcon(bonusIcon);
				bool flag = true;
				for (int i = 0; i < base.country.localDiseases.Count; i++)
				{
					if (base.country.localDiseases[i] != this)
					{
						CoopLocalDisease coopLocalDisease2 = (CoopLocalDisease)base.country.localDiseases[i];
						if (coopLocalDisease2.isFirstInfected)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					isFirstInfected = true;
				}
			}
			if (!checkedFirstFullInfection && base.allInfected + base.country.deadPopulation >= base.country.originalPopulation)
			{
				checkedFirstFullInfection = true;
				bool flag2 = true;
				for (int j = 0; j < base.country.localDiseases.Count; j++)
				{
					if (base.country.localDiseases[j] != this)
					{
						CoopLocalDisease coopLocalDisease3 = (CoopLocalDisease)base.country.localDiseases[j];
						if (coopLocalDisease3.isFirstFullInfected)
						{
							flag2 = false;
							break;
						}
					}
				}
				if (flag2)
				{
					isFirstFullInfected = true;
				}
			}
		}
		if (immuneShockCounter > 0)
		{
			immuneShockCounter++;
			if (immuneShockCounter > mpDisease.immuneShockCounterMax)
			{
				immuneShockCounter = 0;
			}
		}
		if (unscheduledFlightCounter > 0)
		{
			unscheduledFlightCounter--;
		}
		if (benignMimicCounter > 0)
		{
			benignMimicCounter--;
			if (benignMimicCounter == 0)
			{
				BenignMimicEnd();
			}
		}
		if (infectBoostCounter > 0)
		{
			infectBoostCounter--;
			if (infectBoostCounter == 0)
			{
				InfectBoostEnd();
			}
		}
		if (lethalBoostCounter > 0)
		{
			lethalBoostCounter--;
			if (lethalBoostCounter == 0)
			{
				LethalBoostEnd();
			}
		}
	}

	public override float GetPublicOrderEffect()
	{
		return (float)CoopCountryExternal.GetPublicOrderEffect(mData);
	}

	public void ImmuneShock()
	{
		immuneShockCounter = 1;
		diseaseSpecificLocalLethality += 1f;
	}

	public void UnscheduledFlight()
	{
		unscheduledFlightCounter += mpDisease.unscheduledCounterMax;
		diseaseSpecificLocalInfectiousness += 1f;
		maxDeadChangePerTurn = 0f;
	}

	public void BenignMimic()
	{
		benignMimicCounter = mpDisease.benignCounterMax;
		((CoopCountry)base.country).BenignMimic(this);
	}

	public void BenignMimicEnd()
	{
		benignMimicCounter = 0;
		((CoopCountry)base.country).BenignMimicEnd(this);
	}

	public void InfectBoost()
	{
		infectBoostCounter = mpDisease.infectBoostCounterMax;
		((CoopCountry)base.country).infectBoostCount++;
	}

	public void InfectBoostEnd()
	{
		infectBoostCounter = 0;
		((CoopCountry)base.country).infectBoostCount--;
	}

	public void LethalBoost()
	{
		lethalBoostCounter = mpDisease.lethalBoostCounterMax;
		((CoopCountry)base.country).lethalBoostCount++;
	}

	public void LethalBoostEnd()
	{
		lethalBoostCounter = 0;
		((CoopCountry)base.country).lethalBoostCount--;
	}
}
