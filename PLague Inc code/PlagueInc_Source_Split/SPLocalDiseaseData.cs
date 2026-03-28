// Extracted from Monolith
public class SPLocalDiseaseData
{
	public int countryNumber;

	public int diseaseID;

	public long killedPopulation;

	public long _controlledInfected;

	public long zombie;

	public long uncontrolledInfected;

	public long prevKilled;

	public long prevInfected;

	public long prevZombie;

	public long prevInfectedApes;

	public float localPriority;

	public float localBonusPriority;

	public float localCureResearch;

	public float cureResearchAllocation;

	public float localPriorityCounter;

	public float localInfectiousness;

	public float localSeverity;

	public float localLethality;

	public float localCorpseTransmission;

	public float localInfectedPercent;

	public float deadPercent;

	public float infectedPercent;

	public float zombiePercent;

	public float infectedPopulationOverride;

	public float deadPopulationOverride;

	public float maxDeadChangePerTurn;

	public float H2I;

	public float I2D;

	public float D2Z;

	public float I2Z;

	public float H2Z;

	public float H2D;

	public float Z2D;

	public float D2ZOverride;

	public float I2ZOverride;

	public float H2ZOverride;

	public float H2DOverride;

	public float Z2DOverride;

	public float cureRollout;

	public float borderStatusValue = 1f;

	public int turnsSinceBluePlane;

	public int _isSuperCureCountry;

	public int _isNexus;

	public int zombieInactivityCounter;

	public float localZombieCombatStrength;

	public float localZombieCombatStrengthMax;

	public float localZombieDecayMultiplier;

	public float localZombieDecayOverride;

	public float maxDecayChangePerTurn;

	public long originalPopulation;

	public long uninfectedPopulation;

	public int flaskBroken;

	public int flaskResearched;

	public int flaskEmpty;

	public float I2DAdditional;

	public long apeHealthyPopulation;

	public long apeDeadPopulation;

	public long apeInfectedPopulation;

	public float healthyImmunePercent;

	public float healthySusceptiblePercent;

	public float apeTotalAlivePopulation;

	public float apeH2I;

	public float apeI2D;

	public float apeH2D;

	public float apePercCaptivity;

	public float apeHealthyPercent;

	public float apeInfectedPercent;

	public float apeDeadPercent;

	public float immuneH2D;

	public float susceptibleH2D;

	public float apePriorityLevelLocal;

	public float apePriorityLevelLocalRaw;

	public float apeActivityLevel;

	public int apeStatusRampage;

	public int daysSinceLocalDrone;

	public int apeHiddenCounter;

	public int apeRampageCounter;

	public int apeFirstInfectionEffectDone;

	public float apeSuitability;

	public int masterLabFlag;

	public int apeRampageMission;

	public float localApeInfectiousness;

	public float localApeLethality;

	public float apePopMod;

	public float apeInfectionRate;

	public float humanStrength;

	public float localApeStrength;

	public float apeActivityImpact;

	public int apeColonyBubbleCounter;

	public int droneAttackSuccessFlag;

	public float localDroneCounter;

	public float vampireUnderAttackFlag;

	public float vampirePresenceCounter;

	public ECastleState castleState;

	public float fortDestroyedCounter;

	public float fortResearchDays;

	public float fortRebuildDelay;

	public int _vampireSpawn;

	public float fortHealth;

	public float fortHealthMax;

	public int consumeFlag;

	public int lastConsumeTurn;

	public int castleBubbleCounter;

	public float localVampireActivity;

	public int vampireObituaryCount;

	public int numberDeadVampires;

	public int castleObituaryCount;

	public int vampireBirthCount;

	public int fortAttackFailedFlag;

	public int droneTargetFlag;

	public int daysTillActive;

	public float vampireHealthDamage;

	public float H2DAdditional;

	public int _peopleAttackVampire;

	public int _castleBubbleShowing;

	public bool isSuperCureCountry
	{
		get
		{
			return _isSuperCureCountry != 0;
		}
		set
		{
			_isSuperCureCountry = (value ? 1 : 0);
		}
	}

	public bool isNexus
	{
		get
		{
			return _isNexus != 0;
		}
		set
		{
			_isNexus = (value ? 1 : 0);
		}
	}

	public long infectedPopulation => allInfected;

	public long allInfected => controlledInfected + uncontrolledInfected;

	public long uninfected => uninfectedPopulation;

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

	public bool vampireSpawn
	{
		get
		{
			return _vampireSpawn != 0;
		}
		set
		{
			_vampireSpawn = (value ? 1 : 0);
		}
	}

	public bool peopleAttackVampire
	{
		get
		{
			return _peopleAttackVampire != 0;
		}
		set
		{
			_peopleAttackVampire = (value ? 1 : 0);
		}
	}

	public bool castleBubbleShowing
	{
		get
		{
			return _castleBubbleShowing != 0;
		}
		set
		{
			_castleBubbleShowing = (value ? 1 : 0);
		}
	}
}
