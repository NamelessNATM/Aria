// Extracted from Monolith
public class MPLocalDisease : LocalDisease
{
	public bool isVisible;

	public int benignMimicCount;

	public double dominationCounter;

	public bool isFirstInfected;

	public bool isFirstFullInfected;

	public bool checkedFirstFullInfection;

	public int bmLethalReductionsApplied;

	public MPLocalDiseaseData mData;

	private int nexusBonusTick = -1;

	private List<GemEffect> toDestroy = new List<GemEffect>();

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

	private MPDisease mpDisease => (MPDisease)disease;

	private MPCountry mpCountry => (MPCountry)base.country;

	public MPLocalDisease()
	{
		mData = new MPLocalDiseaseData();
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
		MPLocalDiseaseData mPLocalDiseaseData = new MPLocalDiseaseData();
		MPLocalDiseaseData mPLocalDiseaseData2 = new MPLocalDiseaseData();
		mPLocalDiseaseData.countryNumber = (mPLocalDiseaseData2.countryNumber = 999999);
		mPLocalDiseaseData.diseaseID = (mPLocalDiseaseData2.diseaseID = 2);
		mPLocalDiseaseData.killedPopulation = (mPLocalDiseaseData2.killedPopulation = 3L);
		long num3 = (mPLocalDiseaseData.controlledInfected = (mPLocalDiseaseData2.controlledInfected = 4L));
		mPLocalDiseaseData.zombie = (mPLocalDiseaseData2.zombie = 5L);
		mPLocalDiseaseData.uncontrolledInfected = (mPLocalDiseaseData2.uncontrolledInfected = 6L);
		mPLocalDiseaseData.prevKilled = (mPLocalDiseaseData2.prevKilled = 7L);
		mPLocalDiseaseData.prevInfected = (mPLocalDiseaseData2.prevInfected = 8L);
		mPLocalDiseaseData.prevZombie = (mPLocalDiseaseData2.prevZombie = 9L);
		mPLocalDiseaseData.prevInfectedApes = (mPLocalDiseaseData2.prevInfectedApes = 10L);
		mPLocalDiseaseData.localPriority = (mPLocalDiseaseData2.localPriority = 11.01);
		mPLocalDiseaseData.localBonusPriority = (mPLocalDiseaseData2.localBonusPriority = 12.01);
		mPLocalDiseaseData.localCureResearch = (mPLocalDiseaseData2.localCureResearch = 13.01);
		mPLocalDiseaseData.cureResearchAllocation = (mPLocalDiseaseData2.cureResearchAllocation = 14.01);
		mPLocalDiseaseData.localPriorityCounter = (mPLocalDiseaseData2.localPriorityCounter = 15.01);
		mPLocalDiseaseData.localInfectiousness = (mPLocalDiseaseData2.localInfectiousness = 16.01);
		mPLocalDiseaseData.localSeverity = (mPLocalDiseaseData2.localSeverity = 17.01);
		mPLocalDiseaseData.localLethality = (mPLocalDiseaseData2.localLethality = 18.01);
		mPLocalDiseaseData.localCorpseTransmission = (mPLocalDiseaseData2.localCorpseTransmission = 19.01);
		mPLocalDiseaseData.localInfectedPercent = (mPLocalDiseaseData2.localInfectedPercent = 20.01);
		mPLocalDiseaseData.deadPercent = (mPLocalDiseaseData2.deadPercent = 21.01);
		mPLocalDiseaseData.infectedPercent = (mPLocalDiseaseData2.infectedPercent = 22.01);
		mPLocalDiseaseData.zombiePercent = (mPLocalDiseaseData2.zombiePercent = 23.01);
		mPLocalDiseaseData.infectedPopulationOverride = (mPLocalDiseaseData2.infectedPopulationOverride = 24.01);
		mPLocalDiseaseData.deadPopulationOverride = (mPLocalDiseaseData2.deadPopulationOverride = 25.01);
		mPLocalDiseaseData.maxDeadChangePerTurn = (mPLocalDiseaseData2.maxDeadChangePerTurn = 26.01);
		mPLocalDiseaseData.H2I = (mPLocalDiseaseData2.H2I = 27.01);
		mPLocalDiseaseData.I2D = (mPLocalDiseaseData2.I2D = 28.01);
		mPLocalDiseaseData.D2Z = (mPLocalDiseaseData2.D2Z = 29.01);
		mPLocalDiseaseData.I2Z = (mPLocalDiseaseData2.I2Z = 30.01);
		mPLocalDiseaseData.H2Z = (mPLocalDiseaseData2.H2Z = 31.01);
		mPLocalDiseaseData.H2D = (mPLocalDiseaseData2.H2D = 32.01);
		mPLocalDiseaseData.Z2D = (mPLocalDiseaseData2.Z2D = 33.01);
		mPLocalDiseaseData.D2ZOverride = (mPLocalDiseaseData2.D2ZOverride = 27.01);
		mPLocalDiseaseData.I2ZOverride = (mPLocalDiseaseData2.I2ZOverride = 28.01);
		mPLocalDiseaseData.H2ZOverride = (mPLocalDiseaseData2.H2ZOverride = 29.01);
		mPLocalDiseaseData.H2DOverride = (mPLocalDiseaseData2.H2DOverride = 30.01);
		mPLocalDiseaseData.Z2DOverride = (mPLocalDiseaseData2.Z2DOverride = 31.01);
		mPLocalDiseaseData.cureRollout = (mPLocalDiseaseData2.cureRollout = 32.01);
		mPLocalDiseaseData.borderStatusValue = (mPLocalDiseaseData2.borderStatusValue = 33.01);
		mPLocalDiseaseData.turnsSinceBluePlane = (mPLocalDiseaseData2.turnsSinceBluePlane = 34);
		bool flag2 = (mPLocalDiseaseData2.isSuperCureCountry = true);
		mPLocalDiseaseData.isSuperCureCountry = flag2;
		flag2 = (mPLocalDiseaseData2.isNexus = true);
		mPLocalDiseaseData.isNexus = flag2;
		mPLocalDiseaseData.originalPopulation = (mPLocalDiseaseData2.originalPopulation = 35L);
		mPLocalDiseaseData.uninfectedPopulation = (mPLocalDiseaseData2.uninfectedPopulation = 36L);
		mPLocalDiseaseData.flaskBroken = (mPLocalDiseaseData2.flaskBroken = 37);
		mPLocalDiseaseData.flaskResearched = (mPLocalDiseaseData2.flaskResearched = 38);
		mPLocalDiseaseData.flaskEmpty = (mPLocalDiseaseData2.flaskEmpty = 39);
		mPLocalDiseaseData.I2DAdditional = (mPLocalDiseaseData2.I2DAdditional = 40.1);
		mPLocalDiseaseData2.countryNumber += 1024;
		mPLocalDiseaseData2.diseaseID += 2048;
		mPLocalDiseaseData2.killedPopulation += 1024L;
		mPLocalDiseaseData2.controlledInfected += 1024L;
		mPLocalDiseaseData2.zombie += 1024L;
		mPLocalDiseaseData2.uncontrolledInfected += 1024L;
		mPLocalDiseaseData2.prevKilled += 1024L;
		mPLocalDiseaseData2.prevInfected += 1024L;
		mPLocalDiseaseData2.prevZombie += 1024L;
		mPLocalDiseaseData2.prevInfectedApes += 1024L;
		mPLocalDiseaseData2.localPriority *= 2.450000047683716;
		mPLocalDiseaseData2.localBonusPriority *= 2.450000047683716;
		mPLocalDiseaseData2.localCureResearch *= 2.450000047683716;
		mPLocalDiseaseData2.cureResearchAllocation *= 2.450000047683716;
		mPLocalDiseaseData2.localPriorityCounter *= 2.450000047683716;
		mPLocalDiseaseData2.localInfectiousness *= 2.450000047683716;
		mPLocalDiseaseData2.localSeverity *= 2.450000047683716;
		mPLocalDiseaseData2.localLethality *= 2.450000047683716;
		mPLocalDiseaseData2.localCorpseTransmission *= 2.450000047683716;
		mPLocalDiseaseData2.localInfectedPercent *= 2.450000047683716;
		mPLocalDiseaseData2.deadPercent *= 2.450000047683716;
		mPLocalDiseaseData2.infectedPercent *= 2.450000047683716;
		mPLocalDiseaseData2.zombiePercent *= 2.450000047683716;
		mPLocalDiseaseData2.infectedPopulationOverride *= 2.450000047683716;
		mPLocalDiseaseData2.deadPopulationOverride *= 2.450000047683716;
		mPLocalDiseaseData2.maxDeadChangePerTurn *= 2.450000047683716;
		mPLocalDiseaseData2.H2I *= 2.450000047683716;
		mPLocalDiseaseData2.I2D *= 2.450000047683716;
		mPLocalDiseaseData2.D2Z *= 2.450000047683716;
		mPLocalDiseaseData2.I2Z *= 2.450000047683716;
		mPLocalDiseaseData2.H2Z *= 2.450000047683716;
		mPLocalDiseaseData2.H2D *= 2.450000047683716;
		mPLocalDiseaseData2.Z2D *= 2.450000047683716;
		mPLocalDiseaseData2.D2ZOverride *= 2.450000047683716;
		mPLocalDiseaseData2.I2ZOverride *= 2.450000047683716;
		mPLocalDiseaseData2.H2ZOverride *= 2.450000047683716;
		mPLocalDiseaseData2.H2DOverride *= 2.450000047683716;
		mPLocalDiseaseData2.Z2DOverride *= 2.450000047683716;
		mPLocalDiseaseData2.cureRollout *= 2.450000047683716;
		mPLocalDiseaseData2.borderStatusValue *= 2.450000047683716;
		mPLocalDiseaseData2.turnsSinceBluePlane += 1024;
		mPLocalDiseaseData2.isSuperCureCountry = false;
		mPLocalDiseaseData2.isNexus = false;
		mPLocalDiseaseData2.originalPopulation += 1024L;
		mPLocalDiseaseData2.uninfectedPopulation += 1024L;
		mPLocalDiseaseData2.flaskBroken += 1024;
		mPLocalDiseaseData2.flaskResearched += 1024;
		mPLocalDiseaseData2.flaskEmpty += 1024;
		mPLocalDiseaseData2.I2DAdditional *= 2.450000047683716;
		mPLocalDiseaseData2.gemBonusInfectivity += 31.01;
		mPLocalDiseaseData2.gemBonusSeverity += 31.02;
		mPLocalDiseaseData2.gemBonusLethality += 31.03;
		mPLocalDiseaseData2.gemBonusInfectivityMultiplier += 31.04;
		mPLocalDiseaseData2.gemBonusSeverityMultiplier += 31.05;
		mPLocalDiseaseData2.gemBonusLethalityMultiplier += 31.06;
		mPLocalDiseaseData2.gemBonusLocalConditionMultiplierMin += 31.07;
		mPLocalDiseaseData2.gemBonusLocalConditionMultiplierMax += 31.08;
		UnityEngine.Random.seed = 1;
		MPLocalDiseaseExternal.LocalDiseaseTest(mPLocalDiseaseData);
		if (mPLocalDiseaseData.diseaseID != mPLocalDiseaseData2.diseaseID)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.diseaseID: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.diseaseID: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.countryNumber != mPLocalDiseaseData2.countryNumber)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.countryNumber: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.countryNumber: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.killedPopulation != mPLocalDiseaseData2.killedPopulation)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.killedPopulation: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.killedPopulation: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.controlledInfected != mPLocalDiseaseData2.controlledInfected)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.controlledInfected: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.controlledInfected: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.zombie != mPLocalDiseaseData2.zombie)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.zombie: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.zombie: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.uncontrolledInfected != mPLocalDiseaseData2.uncontrolledInfected)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.uncontrolledInfected: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.uncontrolledInfected: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.prevKilled != mPLocalDiseaseData2.prevKilled)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.prevKilled: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.prevKilled: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.prevInfected != mPLocalDiseaseData2.prevInfected)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.prevInfected: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.prevInfected: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.prevZombie != mPLocalDiseaseData2.prevZombie)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.prevZombie: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.prevZombie: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.prevInfectedApes != mPLocalDiseaseData2.prevInfectedApes)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.prevInfectedApes: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.prevInfectedApes: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.localPriority != mPLocalDiseaseData2.localPriority)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localPriority: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localPriority: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.localBonusPriority != mPLocalDiseaseData2.localBonusPriority)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localBonusPriority: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localBonusPriority: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.localCureResearch != mPLocalDiseaseData2.localCureResearch)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localCureResearch: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localCureResearch: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.localCureResearch != mPLocalDiseaseData2.localCureResearch)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localCureResearch: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localCureResearch: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.cureResearchAllocation != mPLocalDiseaseData2.cureResearchAllocation)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.cureResearchAllocation: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.cureResearchAllocation: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.localPriorityCounter != mPLocalDiseaseData2.localPriorityCounter)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localPriorityCounter: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localPriorityCounter: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.localInfectiousness != mPLocalDiseaseData2.localInfectiousness)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localInfectiousness: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localInfectiousness: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.localSeverity != mPLocalDiseaseData2.localSeverity)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localSeverity: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localSeverity: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.localLethality != mPLocalDiseaseData2.localLethality)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localLethality: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localLethality: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.localCorpseTransmission != mPLocalDiseaseData2.localCorpseTransmission)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localCorpseTransmission: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localCorpseTransmission: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.localInfectedPercent != mPLocalDiseaseData2.localInfectedPercent)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.localInfectedPercent: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.localInfectedPercent: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.deadPercent != mPLocalDiseaseData2.deadPercent)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.deadPercent: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.deadPercent: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.infectedPercent != mPLocalDiseaseData2.infectedPercent)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.infectedPercent: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.infectedPercent: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.zombiePercent != mPLocalDiseaseData2.zombiePercent)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.zombiePercent: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.zombiePercent: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.infectedPopulationOverride != mPLocalDiseaseData2.infectedPopulationOverride)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.infectedPopulationOverride: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.infectedPopulationOverride: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.deadPopulationOverride != mPLocalDiseaseData2.deadPopulationOverride)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.deadPopulationOverride: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.deadPopulationOverride: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.maxDeadChangePerTurn != mPLocalDiseaseData2.maxDeadChangePerTurn)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.maxDeadChangePerTurn: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.maxDeadChangePerTurn: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.H2I != mPLocalDiseaseData2.H2I)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.H2I: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.H2I: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.I2D != mPLocalDiseaseData2.I2D)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.I2D: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.I2D: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.D2Z != mPLocalDiseaseData2.D2Z)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.D2Z: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.D2Z: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.I2Z != mPLocalDiseaseData2.I2Z)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.I2Z: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.I2Z: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.H2Z != mPLocalDiseaseData2.H2Z)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.H2z: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.H2z: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.H2D != mPLocalDiseaseData2.H2D)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.H2D: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.H2D: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.Z2D != mPLocalDiseaseData2.Z2D)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.Z2D: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.Z2D: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.D2ZOverride != mPLocalDiseaseData2.D2ZOverride)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.D2ZOverride: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.D2ZOverride: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.I2ZOverride != mPLocalDiseaseData2.I2ZOverride)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.I2ZOverride: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.I2ZOverride: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.H2ZOverride != mPLocalDiseaseData2.H2ZOverride)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.H2ZOverride: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.H2ZOverride: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.H2DOverride != mPLocalDiseaseData2.H2DOverride)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.H2DOverride: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.H2DOverride: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.Z2DOverride != mPLocalDiseaseData2.Z2DOverride)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.Z2DOverride: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.Z2DOverride: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.cureRollout != mPLocalDiseaseData2.cureRollout)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.cureRollout: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.cureRollout: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.borderStatusValue != mPLocalDiseaseData2.borderStatusValue)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.borderStatusValue: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.borderStatusValue: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.turnsSinceBluePlane != mPLocalDiseaseData2.turnsSinceBluePlane)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.turnsSinceBluePlane: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.turnsSinceBluePlane: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.isSuperCureCountry != mPLocalDiseaseData2.isSuperCureCountry)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.isSuperCureCountry: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.isSuperCureCountry: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.isNexus != mPLocalDiseaseData2.isNexus)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.isNexus: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.isNexus: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.originalPopulation != mPLocalDiseaseData2.originalPopulation)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.originalPopulation: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.originalPopulation: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.uninfectedPopulation != mPLocalDiseaseData2.uninfectedPopulation)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.uninfectedPopulation: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.uninfectedPopulation: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.flaskBroken != mPLocalDiseaseData2.flaskBroken)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.flaskBroken: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.flaskBroken: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.flaskResearched != mPLocalDiseaseData2.flaskResearched)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.flaskResearched: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.flaskResearched: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.flaskEmpty != mPLocalDiseaseData2.flaskEmpty)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.flaskEmpty: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.flaskEmpty: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.I2DAdditional != mPLocalDiseaseData2.I2DAdditional)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.I2DAdditional: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.I2DAdditional: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.gemBonusInfectivity != mPLocalDiseaseData2.gemBonusInfectivity)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.gemBonusInfectivity: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.gemBonusInfectivity: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.gemBonusSeverity != mPLocalDiseaseData2.gemBonusSeverity)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.gemBonusSeverity: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.gemBonusSeverity: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.gemBonusLethality != mPLocalDiseaseData2.gemBonusLethality)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.gemBonusLethality: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.gemBonusLethality: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.gemBonusInfectivityMultiplier != mPLocalDiseaseData2.gemBonusInfectivityMultiplier)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.gemBonusInfectivityMultiplier: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.gemBonusInfectivityMultiplier: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.gemBonusSeverityMultiplier != mPLocalDiseaseData2.gemBonusSeverityMultiplier)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.gemBonusSeverityMultiplier: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.gemBonusSeverityMultiplier: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.gemBonusLethalityMultiplier != mPLocalDiseaseData2.gemBonusLethalityMultiplier)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.gemBonusLethalityMultiplier: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.gemBonusLethalityMultiplier: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.gemBonusLocalConditionMultiplierMin != mPLocalDiseaseData2.gemBonusLocalConditionMultiplierMin)
		{
			UnityEngine.Debug.LogWarning("LocalDisease.gemBonusLocalConditionMultiplierMin: TEST FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("LocalDisease.gemBonusLocalConditionMultiplierMin: TEST SUCCEED");
		}
		if (mPLocalDiseaseData.gemBonusLocalConditionMultiplierMax != mPLocalDiseaseData2.gemBonusLocalConditionMultiplierMax)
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
		MPWorld mPWorld = (MPWorld)World.instance;
		isSuperCureCountry = disease.superCureCountry == base.country;
		isNexus = disease.nexus == base.country;
		double num2 = (gemBonusSeverity = 0.0);
		num2 = (gemBonusInfectivity = (gemBonusLethality = num2));
		num2 = (gemBonusSeverityMultiplier = 1.0);
		num2 = (gemBonusInfectivityMultiplier = (gemBonusLethalityMultiplier = num2));
		num2 = (gemBonusLocalConditionMultiplierMin = (gemBonusLocalConditionMultiplierMax = 0.0));
		MPCountry mPCountry = (MPCountry)base.country;
		toDestroy.Clear();
		for (int i = 0; i < mPCountry.activeGemEffects.Count; i++)
		{
			GemEffect gemEffect = mPCountry.activeGemEffects[i];
			if (!gemEffect.smashGems)
			{
				continue;
			}
			for (int j = 0; j < mPCountry.activeGemEffects.Count; j++)
			{
				GemEffect item = mPCountry.activeGemEffects[j];
				if (i != j && !toDestroy.Contains(item))
				{
					toDestroy.Add(item);
				}
			}
		}
		for (int k = 0; k < mPCountry.activeGemEffects.Count; k++)
		{
			GemEffect gemEffect2 = mPCountry.activeGemEffects[k];
			if (gemEffect2.pauseTime > 0 || toDestroy.Contains(gemEffect2))
			{
				continue;
			}
			if (gemEffect2.infectivityModifer > 0f)
			{
				if (gemEffect2.isInfectityAMultiplyer)
				{
					gemBonusInfectivityMultiplier *= gemEffect2.infectivityModifer;
				}
				else
				{
					gemBonusInfectivity *= gemEffect2.infectivityModifer;
				}
			}
			if (gemEffect2.lethalityModifer > 0f)
			{
				if (gemEffect2.isLethalityAMultiplyer)
				{
					gemBonusLethalityMultiplier *= gemEffect2.lethalityModifer;
				}
				else
				{
					gemBonusLethality *= gemEffect2.lethalityModifer;
				}
			}
			if (gemEffect2.severityModifer > 0f)
			{
				if (gemEffect2.isSeverityAMultiplyer)
				{
					gemBonusLocalConditionMultiplierMax *= gemEffect2.severityModifer;
				}
				else
				{
					gemBonusSeverity *= gemEffect2.severityModifer;
				}
			}
			gemBonusLocalConditionMultiplierMin = gemEffect2.localConditionMultiplierMin;
			gemBonusLocalConditionMultiplierMax = gemEffect2.localConditionMultiplierMax;
		}
		foreach (GemEffect item2 in toDestroy)
		{
			item2.Destroy();
		}
		MPLocalDiseaseExternal.LocalDiseaseUpdate(mData, mpCountry.mData, mpDisease.mData);
		if (base.allInfected < 1 && base.country.currentPopulation > 0)
		{
			foreach (Country neighbour in base.country.neighbours)
			{
				LocalDisease localDisease = disease.GetLocalDisease(neighbour);
				if (localDisease.allInfected >= 1 && MPLocalDiseaseExternal.LandTransfer(mpDisease.mData, mData, mpCountry.mData, ((MPLocalDisease)localDisease).mData, ((MPCountry)neighbour).mData, World.instance.landRoutesMult))
				{
					mpCountry.TransferInfected(ModelUtils.IntRand(1, 10), disease);
				}
			}
		}
		if (isSuperCureCountry && !disease.cureFlag && mData.turnsSinceBluePlane++ > 20 && disease.globalAwareness > 0.5f && base.country.publicOrder > 0f && ModelUtils.FloatRand(0f, 1.3f) < ((float)disease.totalInfected + (float)disease.totalDead * 2f) / (float)mPWorld.totalPopulation * disease.globalPriority / 100f)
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
		MPLocalDiseaseExternal.LocalDiseaseUpdateSecond(mData, mpCountry.mData, mpDisease.mData);
		MPLocalDisease mPLocalDisease = null;
		MPDisease mPDisease = null;
		if (base.country.localDiseases.Count > 1)
		{
			mPLocalDisease = ((base.country.localDiseases[0] != this) ? (base.country.localDiseases[0] as MPLocalDisease) : (base.country.localDiseases[1] as MPLocalDisease));
			mPDisease = mPLocalDisease.disease as MPDisease;
			if (!(mPDisease.DominationFlag > 0f))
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
					(World.instance as MPWorld).UpdateNexus(disease, base.country);
				}
				BonusIcon bonusIcon = new BonusIcon(disease, base.country, BonusIcon.EBonusIconType.INFECT);
				mPWorld.AddBonusIcon(bonusIcon);
				bool flag = true;
				for (int l = 0; l < base.country.localDiseases.Count; l++)
				{
					if (base.country.localDiseases[l] != this)
					{
						MPLocalDisease mPLocalDisease2 = (MPLocalDisease)base.country.localDiseases[l];
						if (mPLocalDisease2.isFirstInfected)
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
				for (int m = 0; m < base.country.localDiseases.Count; m++)
				{
					if (base.country.localDiseases[m] != this)
					{
						MPLocalDisease mPLocalDisease3 = (MPLocalDisease)base.country.localDiseases[m];
						if (mPLocalDisease3.isFirstFullInfected)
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
			if (immuneShockCounter > mpDisease.immuneShockCounterMax || uncontrolledInfected + base.controlledInfected <= 0)
			{
				immuneShockCounter = 0;
				foreach (TimedObject aaObject in CInterfaceManager.instance.aaObjects)
				{
					if (aaObject.abiltyType == EAbilityType.immune_shock && aaObject.countryView != null && aaObject.countryView == CInterfaceManager.instance.GetCountryView(base.country.id))
					{
						aaObject.timer = 1E-05f;
						break;
					}
				}
			}
		}
		if (unscheduledFlightCounter > 0)
		{
			unscheduledFlightCounter--;
		}
		if (benignMimicCounter > 0)
		{
			benignMimicCounter--;
			if (benignMimicCounter == 0 || uncontrolledInfected + base.controlledInfected <= 0)
			{
				BenignMimicEnd();
			}
		}
	}

	public override float GetPublicOrderEffect()
	{
		return (float)MPCountryExternal.GetPublicOrderEffect(mData);
	}

	public void ImmuneShock()
	{
		immuneShockCounter = 1;
		diseaseSpecificLocalLethality += 2f;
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
		((MPCountry)base.country).BenignMimic(this);
		benignMimicCount++;
	}

	public void BenignMimicEnd()
	{
		benignMimicCounter = 0;
		((MPCountry)base.country).BenignMimicEnd(this);
		foreach (TimedObject aaObject in CInterfaceManager.instance.aaObjects)
		{
			if (aaObject.abiltyType == EAbilityType.benign_mimic && aaObject.countryView != null && aaObject.countryView == CInterfaceManager.instance.GetCountryView(base.country.id))
			{
				aaObject.timer = 1E-05f;
				break;
			}
		}
	}
}
