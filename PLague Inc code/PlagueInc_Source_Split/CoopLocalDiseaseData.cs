// Extracted from Monolith
public class CoopLocalDiseaseData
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

	public double localPriority;

	public double localBonusPriority;

	public double localCureResearch;

	public double cureResearchAllocation;

	public double localPriorityCounter;

	public double localInfectiousness;

	public double localSeverity;

	public double localLethality;

	public double localCorpseTransmission;

	public double localInfectedPercent;

	public double diseaseSpecificLocalInfectiousness;

	public double diseaseSpecificLocalLethality;

	public double deadPercent;

	public double infectedPercent;

	public double zombiePercent;

	public double infectedPopulationOverride;

	public double deadPopulationOverride;

	public double maxDeadChangePerTurn;

	public double H2I;

	public double I2D;

	public double D2Z;

	public double I2Z;

	public double H2Z;

	public double H2D;

	public double Z2D;

	public double D2ZOverride;

	public double I2ZOverride;

	public double H2ZOverride;

	public double H2DOverride;

	public double Z2DOverride;

	public double cureRollout;

	public double borderStatusValue = 1.0;

	public int turnsSinceBluePlane;

	public int _isSuperCureCountry;

	public int _isNexus;

	public int zombieInactivityCounter;

	public double localZombieCombatStrength;

	public double localZombieCombatStrengthMax;

	public double localZombieDecayMultiplier;

	public double localZombieDecayOverride;

	public double maxDecayChangePerTurn;

	public long originalPopulation;

	public long uninfectedPopulation;

	public int flaskBroken;

	public int flaskResearched;

	public int flaskEmpty;

	public double I2DAdditional;

	public long apeHealthyPopulation;

	public long apeDeadPopulation;

	public long apeInfectedPopulation;

	public double healthyImmunePercent;

	public double healthySusceptiblePercent;

	public double apeTotalAlivePopulation;

	public double apeH2I;

	public double apeI2D;

	public double apeH2D;

	public double apePercCaptivity;

	public double apeHealthyPercent;

	public double apeInfectedPercent;

	public double apeDeadPercent;

	public double immuneH2D;

	public double susceptibleH2D;

	public double apePriorityLevelLocal;

	public double apePriorityLevelLocalRaw;

	public double apeActivityLevel;

	public int apeStatusRampage;

	public int daysSinceLocalDrone;

	public int apeHiddenCounter;

	public int apeRampageCounter;

	public int apeFirstInfectionEffectDone;

	public double apeSuitability;

	public int masterLabFlag;

	public int apeRampageMission;

	public double localApeInfectiousness;

	public double localApeLethality;

	public double apePopMod;

	public double apeInfectionRate;

	public double humanStrength;

	public double localApeStrength;

	public double apeActivityImpact;

	public int apeColonyBubbleCounter;

	public int droneAttackSuccessFlag;

	public double localDroneCounter;

	public double gemBonusInfectivity;

	public double gemBonusSeverity;

	public double gemBonusLethality;

	public double gemBonusInfectivityMultiplier;

	public double gemBonusSeverityMultiplier;

	public double gemBonusLethalityMultiplier;

	public double gemBonusLocalConditionMultiplierMin;

	public double gemBonusLocalConditionMultiplierMax;

	public int immuneShockCounter;

	public int unscheduledFlightCounter;

	public int benignMimicCounter;

	public int infectBoostCounter;

	public int lethalBoostCounter;

	public int coopLabLocalCounter;

	public int coopLabDaysActive;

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
}
