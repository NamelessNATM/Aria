// Extracted from Monolith
public class CoopDisease : Disease
{
	public CoopDiseaseData mData;

	public int coopLabsDestroyed;

	public int nexusYouSmashDnaModifier;

	public int nexusOpponentSmashDnaModifier;

	public int nexusBubbleDnaModifier;

	public float nexusBonusTimeModifier;

	public int currentScore;

	public int spentPoints;

	public double totalAccumilatedPoints;

	public int spontaneousInfectionFlag;

	public float DominationFlag;

	public float NexusSmashedFlag;

	public int unscheduledCounterMax = 14;

	public int immuneShockCounterMax = 14;

	public int benignCounterMax = 30;

	public int infectBoostCounterMax = 30;

	public int lethalBoostCounterMax = 30;

	public bool timeoutRandomPick;

	public bool randomStartLocation;

	private string _scenario;

	public string diseaseTypeGui;

	private int regularIncomeTarget;

	private int lastDiseaseTurn;

	private float deadIncomeAcc;

	private bool infectionStarted;

	private bool deathMessageShown;

	private float parasiteCorpseIncomeTurnDNAAcc;

	public string playerName
	{
		get
		{
			CooperativeGame cooperativeGame = (CooperativeGame)CGameManager.game;
			return (this == cooperativeGame.myPlayer.disease) ? cooperativeGame.myPlayer.name : ((cooperativeGame.opponentPlayer == null) ? cooperativeGame.GetTheirDisease().name : cooperativeGame.opponentPlayer.name);
		}
	}

	public override int id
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

	public override int evoPoints
	{
		get
		{
			return mData.evoPoints;
		}
		set
		{
			CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.LOG_MESSAGE, World.instance.DiseaseTurn, World.instance.eventTurn, this, "MPDisease[" + name + "].data - SET EVO:" + value);
			mData.evoPoints = value;
		}
	}

	public override bool closedBordersSpreadEnhance
	{
		get
		{
			return mData.closedBordersSpreadEnhance;
		}
		set
		{
			mData.closedBordersSpreadEnhance = value;
		}
	}

	public override bool nexusBonus
	{
		get
		{
			return mData.nexusBonus;
		}
		set
		{
			mData.nexusBonus = value;
		}
	}

	public override float globalInfectiousness
	{
		get
		{
			return (float)mData.globalInfectiousness;
		}
		set
		{
			mData.globalInfectiousness = value;
		}
	}

	public override float globalInfectiousnessMax
	{
		get
		{
			return (float)mData.globalInfectiousnessMax;
		}
		set
		{
			mData.globalInfectiousnessMax = value;
		}
	}

	public override float globalSeverity
	{
		get
		{
			return (float)mData.globalSeverity;
		}
		set
		{
			mData.globalSeverity = value;
		}
	}

	public override float globalSeverityMax
	{
		get
		{
			return (float)mData.globalSeverityMax;
		}
		set
		{
			mData.globalSeverityMax = value;
		}
	}

	public override float globalLethality
	{
		get
		{
			return (float)mData.globalLethality;
		}
		set
		{
			mData.globalLethality = value;
		}
	}

	public override float globalLethalityMax
	{
		get
		{
			return (float)mData.globalLethalityMax;
		}
		set
		{
			mData.globalLethalityMax = value;
		}
	}

	public override float cureRequirements
	{
		get
		{
			return (float)mData.cureRequirements;
		}
		set
		{
			mData.cureRequirements = value;
		}
	}

	public override float cureRequirementBase
	{
		get
		{
			return (float)mData.cureRequirementBase;
		}
		set
		{
			mData.cureRequirementBase = value;
		}
	}

	public override float cureBaseMultiplier
	{
		get
		{
			return (float)mData.cureBaseMultiplier;
		}
		set
		{
			mData.cureBaseMultiplier = value;
		}
	}

	public override float researchInefficiencyMultiplier
	{
		get
		{
			return (float)mData.researchInefficiencyMultiplier;
		}
		set
		{
			mData.researchInefficiencyMultiplier = value;
		}
	}

	public override float researchInefficiency
	{
		get
		{
			return (float)mData.researchInefficiency;
		}
		set
		{
			mData.researchInefficiency = value;
		}
	}

	public override float globalCureResearch
	{
		get
		{
			return (float)mData.globalCureResearch;
		}
		set
		{
			mData.globalCureResearch = value;
		}
	}

	public override float globalCureResearchThisTurn
	{
		get
		{
			return (float)mData.globalCureResearchThisTurn;
		}
		set
		{
			mData.globalCureResearchThisTurn = value;
		}
	}

	public override float cureCompletePercent
	{
		get
		{
			return (float)mData.cureCompletePercent;
		}
		set
		{
			mData.cureCompletePercent = value;
		}
	}

	public override float globalAirRate
	{
		get
		{
			return (float)mData.globalAirRate;
		}
		set
		{
			mData.globalAirRate = value;
		}
	}

	public override float globalSeaRate
	{
		get
		{
			return (float)mData.globalSeaRate;
		}
		set
		{
			mData.globalSeaRate = value;
		}
	}

	public override float globalLandRate
	{
		get
		{
			return (float)mData.globalLandRate;
		}
		set
		{
			mData.globalLandRate = value;
		}
	}

	public override float globalInfectedPercent
	{
		get
		{
			return (float)mData.globalInfectedPercent;
		}
		set
		{
			mData.globalInfectedPercent = value;
		}
	}

	public override float globalZombiePercent
	{
		get
		{
			return (float)mData.globalZombiePercent;
		}
		set
		{
			mData.globalZombiePercent = value;
		}
	}

	public override float infectedPointsPotAll
	{
		get
		{
			return (float)mData.infectedPointsPotAll;
		}
		set
		{
			mData.infectedPointsPotAll = value;
		}
	}

	public override float infectedPointsPot
	{
		get
		{
			return (float)mData.infectedPointsPot;
		}
		set
		{
			mData.infectedPointsPot = value;
		}
	}

	public override int dnaPointsGained
	{
		get
		{
			return mData.dnaPointsGained;
		}
		set
		{
			mData.dnaPointsGained = value;
		}
	}

	public override float globalSeverityPlusLethality
	{
		get
		{
			return (float)mData.globalSeverityPlusLethality;
		}
		set
		{
			mData.globalSeverityPlusLethality = value;
		}
	}

	public override int natCatCounter
	{
		get
		{
			return mData.natCatCounter;
		}
		set
		{
			mData.natCatCounter = value;
		}
	}

	public override int turnNumber
	{
		get
		{
			return mData.turnNumber;
		}
		set
		{
			mData.turnNumber = value;
		}
	}

	public override float uncontrolledAttackBias
	{
		get
		{
			return (float)mData.uncontrolledAttackBias;
		}
		set
		{
			mData.uncontrolledAttackBias = value;
		}
	}

	public override int evoPointsSpent
	{
		get
		{
			return mData.evoPointsSpent;
		}
		set
		{
			mData.evoPointsSpent = value;
		}
	}

	public override int evoPointsPrevTurn
	{
		get
		{
			return mData.evoPointsPrevTurn;
		}
		set
		{
			mData.evoPointsPrevTurn = value;
		}
	}

	public override int numTurnsWithoutEvoChange
	{
		get
		{
			return mData.numTurnsWithoutEvoChange;
		}
		set
		{
			mData.numTurnsWithoutEvoChange = value;
		}
	}

	public override int evoBoost
	{
		get
		{
			return mData.evoBoost;
		}
		set
		{
			mData.evoBoost = value;
		}
	}

	public override int symptomExtraCost
	{
		get
		{
			return mData.symptomExtraCost;
		}
		set
		{
			mData.symptomExtraCost = value;
		}
	}

	public override int abilityExtraCost
	{
		get
		{
			return mData.abilityExtraCost;
		}
		set
		{
			mData.abilityExtraCost = value;
		}
	}

	public override int transmissionExtraCost
	{
		get
		{
			return mData.transmissionExtraCost;
		}
		set
		{
			mData.transmissionExtraCost = value;
		}
	}

	public override bool symptomCostIncrease
	{
		get
		{
			return mData.symptomCostIncrease;
		}
		set
		{
			mData.symptomCostIncrease = value;
		}
	}

	public override bool abilityCostIncrease
	{
		get
		{
			return mData.abilityCostIncrease;
		}
		set
		{
			mData.abilityCostIncrease = value;
		}
	}

	public override bool transmissionCostIncrease
	{
		get
		{
			return mData.transmissionCostIncrease;
		}
		set
		{
			mData.transmissionCostIncrease = value;
		}
	}

	public override float geneticDrift
	{
		get
		{
			return (float)mData.geneticDrift;
		}
		set
		{
			mData.geneticDrift = value;
		}
	}

	public override float geneticDriftMax
	{
		get
		{
			return (float)mData.geneticDriftMax;
		}
		set
		{
			mData.geneticDriftMax = value;
		}
	}

	public override int numDNABubbles
	{
		get
		{
			return mData.numDNABubbles;
		}
		set
		{
			mData.numDNABubbles = value;
		}
	}

	public override int numDNABubblesWithoutTouch
	{
		get
		{
			return mData.numDNABubblesWithoutTouch;
		}
		set
		{
			mData.numDNABubblesWithoutTouch = value;
		}
	}

	public override int numCureBubblesWithoutTouch
	{
		get
		{
			return mData.numCureBubblesWithoutTouch;
		}
		set
		{
			mData.numCureBubblesWithoutTouch = value;
		}
	}

	public override int numInfectBubblesWithoutTouch
	{
		get
		{
			return mData.numInfectBubblesWithoutTouch;
		}
		set
		{
			mData.numInfectBubblesWithoutTouch = value;
		}
	}

	public override int orangeBubbleMult
	{
		get
		{
			return mData.orangeBubbleMult;
		}
		set
		{
			mData.orangeBubbleMult = value;
		}
	}

	public override int redBubbleMult
	{
		get
		{
			return mData.redBubbleMult;
		}
		set
		{
			mData.redBubbleMult = value;
		}
	}

	public override bool blueBubbleBonusDNA
	{
		get
		{
			return mData.blueBubbleBonusDNA;
		}
		set
		{
			mData.blueBubbleBonusDNA = value;
		}
	}

	public override bool bubbleAutopress
	{
		get
		{
			return mData.bubbleAutopress;
		}
		set
		{
			mData.bubbleAutopress = value;
		}
	}

	public override bool dnaBubbleShowing
	{
		get
		{
			return mData.dnaBubbleShowing;
		}
		set
		{
			mData.dnaBubbleShowing = value;
		}
	}

	public override int symptomDevolveCost
	{
		get
		{
			return mData.symptomDevolveCost;
		}
		set
		{
			mData.symptomDevolveCost = value;
		}
	}

	public override int symptomDevolveCostIncrease
	{
		get
		{
			return mData.symptomDevolveCostIncrease;
		}
		set
		{
			mData.symptomDevolveCostIncrease = value;
		}
	}

	public override int transmissionDevolveCost
	{
		get
		{
			return mData.transmissionDevolveCost;
		}
		set
		{
			mData.transmissionDevolveCost = value;
		}
	}

	public override int transmissionDevolveCostIncrease
	{
		get
		{
			return mData.transmissionDevolveCostIncrease;
		}
		set
		{
			mData.transmissionDevolveCostIncrease = value;
		}
	}

	public override int abilityDevolveCost
	{
		get
		{
			return mData.abilityDevolveCost;
		}
		set
		{
			mData.abilityDevolveCost = value;
		}
	}

	public override int abilityDevolveCostIncrease
	{
		get
		{
			return mData.abilityDevolveCostIncrease;
		}
		set
		{
			mData.abilityDevolveCostIncrease = value;
		}
	}

	public override bool cureFlag
	{
		get
		{
			return mData.cureFlag;
		}
		set
		{
			mData.cureFlag = value;
		}
	}

	public override bool cureFlagOverride
	{
		get
		{
			return mData.cureFlagOverride;
		}
		set
		{
			mData.cureFlagOverride = value;
		}
	}

	public override bool diseaseNoticed
	{
		get
		{
			return mData.diseaseNoticed;
		}
		set
		{
			mData.diseaseNoticed = value;
		}
	}

	public override float wealthy
	{
		get
		{
			return (float)mData.wealthy;
		}
		set
		{
			mData.wealthy = value;
		}
	}

	public override float poverty
	{
		get
		{
			return (float)mData.poverty;
		}
		set
		{
			mData.poverty = value;
		}
	}

	public override float urban
	{
		get
		{
			return (float)mData.urban;
		}
		set
		{
			mData.urban = value;
		}
	}

	public override float rural
	{
		get
		{
			return (float)mData.rural;
		}
		set
		{
			mData.rural = value;
		}
	}

	public override float hot
	{
		get
		{
			return (float)mData.hot;
		}
		set
		{
			mData.hot = value;
		}
	}

	public override float cold
	{
		get
		{
			return (float)mData.cold;
		}
		set
		{
			mData.cold = value;
		}
	}

	public override float humid
	{
		get
		{
			return (float)mData.humid;
		}
		set
		{
			mData.humid = value;
		}
	}

	public override float arid
	{
		get
		{
			return (float)mData.arid;
		}
		set
		{
			mData.arid = value;
		}
	}

	public override float landTransmission
	{
		get
		{
			return (float)mData.landTransmission;
		}
		set
		{
			mData.landTransmission = value;
		}
	}

	public override float seaTransmission
	{
		get
		{
			return (float)mData.seaTransmission;
		}
		set
		{
			mData.seaTransmission = value;
		}
	}

	public override float airTransmission
	{
		get
		{
			return (float)mData.airTransmission;
		}
		set
		{
			mData.airTransmission = value;
		}
	}

	public override float corpseTransmission
	{
		get
		{
			return (float)mData.corpseTransmission;
		}
		set
		{
			mData.corpseTransmission = value;
		}
	}

	public override float mutation
	{
		get
		{
			return (float)mData.mutation;
		}
		set
		{
			mData.mutation = value;
		}
	}

	public override float mutationCounter
	{
		get
		{
			return (float)mData.mutationCounter;
		}
		set
		{
			mData.mutationCounter = value;
		}
	}

	public override float mutationTrigger
	{
		get
		{
			return (float)mData.mutationTrigger;
		}
		set
		{
			mData.mutationTrigger = value;
		}
	}

	public override bool transmissionRandomMutations
	{
		get
		{
			return mData.transmissionRandomMutations;
		}
		set
		{
			mData.transmissionRandomMutations = value;
		}
	}

	public override bool abilityRandomMutations
	{
		get
		{
			return mData.abilityRandomMutations;
		}
		set
		{
			mData.abilityRandomMutations = value;
		}
	}

	public override bool mutatedThisTurn
	{
		get
		{
			return mData.mutatedThisTurn;
		}
		set
		{
			mData.mutatedThisTurn = value;
		}
	}

	public override float nexusMinInfect
	{
		get
		{
			return (float)mData.nexusMinInfect;
		}
		set
		{
			mData.nexusMinInfect = value;
		}
	}

	public override float nexusBonusGene
	{
		get
		{
			return (float)mData.nexusBonusGene;
		}
		set
		{
			mData.nexusBonusGene = value;
		}
	}

	public override float globalInfectiousnessTopMultipler
	{
		get
		{
			return (float)mData.globalInfectiousnessTopMultipler;
		}
		set
		{
			mData.globalInfectiousnessTopMultipler = value;
		}
	}

	public override float globalInfectiousnessBottomValue
	{
		get
		{
			return (float)mData.globalInfectiousnessBottomValue;
		}
		set
		{
			mData.globalInfectiousnessBottomValue = value;
		}
	}

	public override float globalSeverityTopMultipler
	{
		get
		{
			return (float)mData.globalSeverityTopMultipler;
		}
		set
		{
			mData.globalSeverityTopMultipler = value;
		}
	}

	public override float globalSeverityBottomValue
	{
		get
		{
			return (float)mData.globalSeverityBottomValue;
		}
		set
		{
			mData.globalSeverityBottomValue = value;
		}
	}

	public override float globalLethalityTopMultipler
	{
		get
		{
			return (float)mData.globalLethalityTopMultipler;
		}
		set
		{
			mData.globalLethalityTopMultipler = value;
		}
	}

	public override float globalLethalityBottomValue
	{
		get
		{
			return (float)mData.globalLethalityBottomValue;
		}
		set
		{
			mData.globalLethalityBottomValue = value;
		}
	}

	public override float cureRequirementBaseMultipler
	{
		get
		{
			return (float)mData.cureRequirementBaseMultipler;
		}
		set
		{
			mData.cureRequirementBaseMultipler = value;
		}
	}

	public override float infectedPointsPotChange
	{
		get
		{
			return (float)mData.infectedPointsPotChange;
		}
		set
		{
			mData.infectedPointsPotChange = value;
		}
	}

	public override int difficulty
	{
		get
		{
			return mData.difficulty;
		}
		set
		{
			mData.difficulty = value;
		}
	}

	public override float difficultyVariable
	{
		get
		{
			return (float)mData.difficultyVariable;
		}
		set
		{
			mData.difficultyVariable = value;
		}
	}

	public override bool zday
	{
		get
		{
			return mData.zday;
		}
		set
		{
			mData.zday = value;
		}
	}

	public override bool zdayDone
	{
		get
		{
			return mData.zdayDone;
		}
		set
		{
			mData.zdayDone = value;
		}
	}

	public override bool firstFortSelected
	{
		get
		{
			return mData.firstFortSelected;
		}
		set
		{
			mData.firstFortSelected = value;
		}
	}

	public override int zdayCounter
	{
		get
		{
			return mData.zdayCounter;
		}
		set
		{
			mData.zdayCounter = value;
		}
	}

	public override int zombieDecreaseTurnCount
	{
		get
		{
			return mData.zombieDecreaseTurnCount;
		}
		set
		{
			mData.zombieDecreaseTurnCount = value;
		}
	}

	public override int zdayLength
	{
		get
		{
			return mData.zdayLength;
		}
		set
		{
			mData.zdayLength = value;
		}
	}

	public override int daysUntilMinifortPlaneSpawn
	{
		get
		{
			return mData.daysUntilMinifortPlaneSpawn;
		}
		set
		{
			mData.daysUntilMinifortPlaneSpawn = value;
		}
	}

	public override int fortSelectionDay
	{
		get
		{
			return mData.fortSelectionDay;
		}
		set
		{
			mData.fortSelectionDay = value;
		}
	}

	public override int numAliveForts
	{
		get
		{
			return mData.numAliveForts;
		}
		set
		{
			mData.numAliveForts = value;
		}
	}

	public override float zdayDead
	{
		get
		{
			return (float)mData.zdayDead;
		}
		set
		{
			mData.zdayDead = value;
		}
	}

	public override float zdayInfected
	{
		get
		{
			return (float)mData.zdayInfected;
		}
		set
		{
			mData.zdayInfected = value;
		}
	}

	public override float zombieConversionMod
	{
		get
		{
			return (float)mData.zombieConversionMod;
		}
		set
		{
			mData.zombieConversionMod = value;
		}
	}

	public override float zombieCombatStrength
	{
		get
		{
			return (float)mData.zombieCombatStrength;
		}
		set
		{
			mData.zombieCombatStrength = value;
		}
	}

	public override float humanCombatStrength
	{
		get
		{
			return (float)mData.humanCombatStrength;
		}
		set
		{
			mData.humanCombatStrength = value;
		}
	}

	public override float zombieDecay
	{
		get
		{
			return (float)mData.zombieDecay;
		}
		set
		{
			mData.zombieDecay = value;
		}
	}

	public override float zombieInfect
	{
		get
		{
			return (float)mData.zombieInfect;
		}
		set
		{
			mData.zombieInfect = value;
		}
	}

	public override float zombieDecayTechMultiplier
	{
		get
		{
			return (float)mData.zombieDecayTechMultiplier;
		}
		set
		{
			mData.zombieDecayTechMultiplier = value;
		}
	}

	public override float globalZombieDecayMultiplier
	{
		get
		{
			return (float)mData.globalZombieDecayMultiplier;
		}
		set
		{
			mData.globalZombieDecayMultiplier = value;
		}
	}

	public override float hiZombifiedPopulation
	{
		get
		{
			return (float)mData.hiZombifiedPopulation;
		}
		set
		{
			mData.hiZombifiedPopulation = value;
		}
	}

	public override float fortDifficultyModifier
	{
		get
		{
			return (float)mData.fortDifficultyModifier;
		}
		set
		{
			mData.fortDifficultyModifier = value;
		}
	}

	public override float globalDecayChance
	{
		get
		{
			return (float)mData.globalDecayChance;
		}
		set
		{
			mData.globalDecayChance = value;
		}
	}

	public override float globalBattleVictoryCount
	{
		get
		{
			return (float)mData.globalBattleVictoryCount;
		}
		set
		{
			mData.globalBattleVictoryCount = value;
		}
	}

	public override bool hotDecayFlag
	{
		get
		{
			return mData.hotDecayFlag;
		}
		set
		{
			mData.hotDecayFlag = value;
		}
	}

	public override int _ep2
	{
		get
		{
			return mData._ep2;
		}
		set
		{
			mData._ep2 = value;
		}
	}

	public override float hordeSpeed
	{
		get
		{
			return (float)mData.hordeSpeed;
		}
		set
		{
			mData.hordeSpeed = value;
		}
	}

	public override float hordeSize
	{
		get
		{
			return (float)mData.hordeSize;
		}
		set
		{
			mData.hordeSize = value;
		}
	}

	public override float reanimateSize
	{
		get
		{
			return (float)mData.reanimateSize;
		}
		set
		{
			mData.reanimateSize = value;
		}
	}

	public override float hordeWaterSpeed
	{
		get
		{
			return (float)mData.hordeWaterSpeed;
		}
		set
		{
			mData.hordeWaterSpeed = value;
		}
	}

	public override float reanimateZombieCombatStrengthMod
	{
		get
		{
			return (float)mData.reanimateZombieCombatStrengthMod;
		}
		set
		{
			mData.reanimateZombieCombatStrengthMod = value;
		}
	}

	public override float wimpFlag
	{
		get
		{
			return (float)mData.wimpFlag;
		}
		set
		{
			mData.wimpFlag = value;
		}
	}

	public override int aaCostModifier
	{
		get
		{
			return mData.aaCostModifier;
		}
		set
		{
			mData.aaCostModifier = value;
		}
	}

	public override bool zombieWin
	{
		get
		{
			return mData.zombieWin;
		}
		set
		{
			mData.zombieWin = value;
		}
	}

	public override bool zombieLoss
	{
		get
		{
			return mData.zombieLoss;
		}
		set
		{
			mData.zombieLoss = value;
		}
	}

	public override bool isSpeedRun
	{
		get
		{
			return mData.isSpeedRun;
		}
		set
		{
			mData.isSpeedRun = value;
		}
	}

	public override bool showExtraPopups
	{
		get
		{
			return mData.showExtraPopups;
		}
		set
		{
			mData.showExtraPopups = value;
		}
	}

	public override float wormPlaneChance
	{
		get
		{
			return (float)mData.wormPlaneChance;
		}
		set
		{
			mData.wormPlaneChance = value;
		}
	}

	public override int wormBubbleLastDay
	{
		get
		{
			return mData.wormBubbleLastDay;
		}
		set
		{
			mData.wormBubbleLastDay = value;
		}
	}

	public override int numWormBubblesWithoutTouch
	{
		get
		{
			return mData.numWormBubblesWithoutTouch;
		}
		set
		{
			mData.numWormBubblesWithoutTouch = value;
		}
	}

	public override int daysToGameWin
	{
		get
		{
			return mData.daysToGameWin;
		}
		set
		{
			mData.daysToGameWin = value;
		}
	}

	public override int wormBubbleHiddenStatus
	{
		get
		{
			return mData.wormBubbleHiddenStatus;
		}
		set
		{
			mData.wormBubbleHiddenStatus = value;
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

	public override long totalControlledInfected
	{
		get
		{
			return mData.totalControlledInfected;
		}
		set
		{
			mData.totalControlledInfected = value;
		}
	}

	public override long totalDead
	{
		get
		{
			return mData.totalDead;
		}
		set
		{
			mData.totalDead = value;
		}
	}

	public override long totalKilled
	{
		get
		{
			return mData.totalKilled;
		}
		set
		{
			mData.totalKilled = value;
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

	public override long totalHealthy
	{
		get
		{
			return mData.totalHealthy;
		}
		set
		{
			mData.totalHealthy = value;
		}
	}

	public override long totalUninfected
	{
		get
		{
			return mData.totalUninfected;
		}
		set
		{
			mData.totalUninfected = value;
		}
	}

	public override long infectedThisTurn
	{
		get
		{
			return mData.infectedThisTurn;
		}
		set
		{
			mData.infectedThisTurn = value;
		}
	}

	public override long deadThisTurn
	{
		get
		{
			return mData.deadThisTurn;
		}
		set
		{
			mData.deadThisTurn = value;
		}
	}

	public override long zombiesThisTurn
	{
		get
		{
			return mData.zombiesThisTurn;
		}
		set
		{
			mData.zombiesThisTurn = value;
		}
	}

	public override long infectedApesThisTurn
	{
		get
		{
			return mData.infectedApesThisTurn;
		}
		set
		{
			mData.infectedApesThisTurn = value;
		}
	}

	public override double averageInfected
	{
		get
		{
			return mData.averageInfected;
		}
		set
		{
			mData.averageInfected = value;
		}
	}

	public override double averageDead
	{
		get
		{
			return mData.averageDead;
		}
		set
		{
			mData.averageDead = value;
		}
	}

	public override float globalPriority
	{
		get
		{
			return (float)mData.globalPriority;
		}
		set
		{
			mData.globalPriority = value;
		}
	}

	public override float globalAwareness
	{
		get
		{
			return (float)mData.globalAwareness;
		}
		set
		{
			mData.globalAwareness = value;
		}
	}

	public override float cureResearchAllocationAverage
	{
		get
		{
			return (float)mData.cureResearchAllocationAverage;
		}
		set
		{
			mData.cureResearchAllocationAverage = value;
		}
	}

	public override float publicOrderAverage
	{
		get
		{
			return (float)mData.publicOrderAverage;
		}
		set
		{
			mData.publicOrderAverage = value;
		}
	}

	public override float bonusPriority
	{
		get
		{
			return (float)mData.bonusPriority;
		}
		set
		{
			mData.bonusPriority = value;
		}
	}

	public override int priorityCounter
	{
		get
		{
			return mData.priorityCounter;
		}
		set
		{
			mData.priorityCounter = value;
		}
	}

	public override int recentEventCounter
	{
		get
		{
			return mData.recentEventCounter;
		}
		set
		{
			mData.recentEventCounter = value;
		}
	}

	public override float globalDeadPercent
	{
		get
		{
			return (float)mData.globalDeadPercent;
		}
		set
		{
			mData.globalDeadPercent = value;
		}
	}

	public override float globalHealthyPercent
	{
		get
		{
			return (float)mData.globalHealthyPercent;
		}
		set
		{
			mData.globalHealthyPercent = value;
		}
	}

	public override float globalUninfectedPercent
	{
		get
		{
			return (float)mData.globalUninfectedPercent;
		}
		set
		{
			mData.globalUninfectedPercent = value;
		}
	}

	public override float globalKilledPercent
	{
		get
		{
			return (float)mData.globalKilledPercent;
		}
		set
		{
			mData.globalKilledPercent = value;
		}
	}

	public override float globalDeadPriority
	{
		get
		{
			return (float)mData.globalDeadPriority;
		}
		set
		{
			mData.globalDeadPriority = value;
		}
	}

	public override float researchFocusPriority
	{
		get
		{
			return (float)mData.researchFocusPriority;
		}
		set
		{
			mData.researchFocusPriority = value;
		}
	}

	public override float researchFocusMod
	{
		get
		{
			return (float)mData.researchFocusMod;
		}
		set
		{
			mData.researchFocusMod = value;
		}
	}

	public override int infectedCountryCount
	{
		get
		{
			return mData.infectedCountryCount;
		}
		set
		{
			mData.infectedCountryCount = value;
		}
	}

	public override int uninfectedCountryCount
	{
		get
		{
			return mData.uninfectedCountryCount;
		}
		set
		{
			mData.uninfectedCountryCount = value;
		}
	}

	public override int lethalityDelayTurns
	{
		get
		{
			return mData.lethalityDelayTurns;
		}
		set
		{
			mData.lethalityDelayTurns = value;
		}
	}

	public override int turnsUntilGameEnd
	{
		get
		{
			return mData.turnsUntilGameEnd;
		}
		set
		{
			mData.turnsUntilGameEnd = value;
		}
	}

	public override int totalFlaskBroken
	{
		get
		{
			return mData.totalFlaskBroken;
		}
		set
		{
			mData.totalFlaskBroken = value;
		}
	}

	public override int totalFlaskResearched
	{
		get
		{
			return mData.totalFlaskResearched;
		}
		set
		{
			mData.totalFlaskResearched = value;
		}
	}

	public override int totalFlaskEmpty
	{
		get
		{
			return mData.totalFlaskEmpty;
		}
		set
		{
			mData.totalFlaskEmpty = value;
		}
	}

	public override EDiseaseType diseaseType
	{
		get
		{
			return mData.diseaseType;
		}
		set
		{
			mData.diseaseType = value;
		}
	}

	public override float zombieTechMummy
	{
		get
		{
			return (float)mData.zombieTechMummy;
		}
		set
		{
			mData.zombieTechMummy = value;
		}
	}

	public override int _t2
	{
		get
		{
			return mData._t2;
		}
		set
		{
			mData._t2 = value;
		}
	}

	public override bool isScenario
	{
		get
		{
			return mData.isScenario;
		}
		set
		{
			mData.isScenario = value;
		}
	}

	public override int numCheats
	{
		get
		{
			return mData.numCheats;
		}
		set
		{
			mData.numCheats = value;
		}
	}

	public override int cheatFlags
	{
		get
		{
			return mData.cheatFlags;
		}
		set
		{
			mData.cheatFlags = value;
		}
	}

	public override int countryOrigin
	{
		get
		{
			return mData.countryOrigin;
		}
		set
		{
			mData.countryOrigin = value;
		}
	}

	public override float populationImmunity
	{
		get
		{
			return (float)mData.populationImmunity;
		}
		set
		{
			mData.populationImmunity = value;
		}
	}

	public override float apeTotalHealthy
	{
		get
		{
			return (float)mData.apeTotalHealthy;
		}
		set
		{
			mData.apeTotalHealthy = value;
		}
	}

	public override float apeTotalInfected
	{
		get
		{
			return (float)mData.apeTotalInfected;
		}
		set
		{
			mData.apeTotalInfected = value;
		}
	}

	public override float apeTotalDead
	{
		get
		{
			return (float)mData.apeTotalDead;
		}
		set
		{
			mData.apeTotalDead = value;
		}
	}

	public override float apeTotalAliveGlobal
	{
		get
		{
			return (float)mData.apeTotalAliveGlobal;
		}
		set
		{
			mData.apeTotalAliveGlobal = value;
		}
	}

	public override float apeTotalHealthyPercent
	{
		get
		{
			return (float)mData.apeTotalHealthyPercent;
		}
		set
		{
			mData.apeTotalHealthyPercent = value;
		}
	}

	public override float apeTotalInfectedPercent
	{
		get
		{
			return (float)mData.apeTotalInfectedPercent;
		}
		set
		{
			mData.apeTotalInfectedPercent = value;
		}
	}

	public override float apeTotalDeadPercent
	{
		get
		{
			return (float)mData.apeTotalDeadPercent;
		}
		set
		{
			mData.apeTotalDeadPercent = value;
		}
	}

	public override float apeXSpeciesInfectiousness
	{
		get
		{
			return (float)mData.apeXSpeciesInfectiousness;
		}
		set
		{
			mData.apeXSpeciesInfectiousness = value;
		}
	}

	public override float apeInfectiousness
	{
		get
		{
			return (float)mData.apeInfectiousness;
		}
		set
		{
			mData.apeInfectiousness = value;
		}
	}

	public override float apeRescueAbility
	{
		get
		{
			return (float)mData.apeRescueAbility;
		}
		set
		{
			mData.apeRescueAbility = value;
		}
	}

	public override float apeStrength
	{
		get
		{
			return (float)mData.apeStrength;
		}
		set
		{
			mData.apeStrength = value;
		}
	}

	public override float apeLethality
	{
		get
		{
			return (float)mData.apeLethality;
		}
		set
		{
			mData.apeLethality = value;
		}
	}

	public override float apeIntelligence
	{
		get
		{
			return (float)mData.apeIntelligence;
		}
		set
		{
			mData.apeIntelligence = value;
		}
	}

	public override float apeSurvival
	{
		get
		{
			return (float)mData.apeSurvival;
		}
		set
		{
			mData.apeSurvival = value;
		}
	}

	public override float apeSpeed
	{
		get
		{
			return (float)mData.apeSpeed;
		}
		set
		{
			mData.apeSpeed = value;
		}
	}

	public override float changeToHumanImmunity
	{
		get
		{
			return (float)mData.changeToHumanImmunity;
		}
		set
		{
			mData.changeToHumanImmunity = value;
		}
	}

	public override long apeHordeStash
	{
		get
		{
			return mData.apeHordeStash;
		}
		set
		{
			mData.apeHordeStash = value;
		}
	}

	public override float apeHordeSpeed
	{
		get
		{
			return (float)mData.apeHordeSpeed;
		}
		set
		{
			mData.apeHordeSpeed = value;
		}
	}

	public override int daysSinceGlobalDrone
	{
		get
		{
			return mData.daysSinceGlobalDrone;
		}
		set
		{
			mData.daysSinceGlobalDrone = value;
		}
	}

	public override float apePriorityLevelGlobal
	{
		get
		{
			return (float)mData.apePriorityLevelGlobal;
		}
		set
		{
			mData.apePriorityLevelGlobal = value;
		}
	}

	public override float migrationCountryDistanceMax
	{
		get
		{
			return (float)mData.migrationCountryDistanceMax;
		}
		set
		{
			mData.migrationCountryDistanceMax = value;
		}
	}

	public override float migrationDistanceWaterMod
	{
		get
		{
			return (float)mData.migrationDistanceWaterMod;
		}
		set
		{
			mData.migrationDistanceWaterMod = value;
		}
	}

	public override float migrationDistanceLandMod
	{
		get
		{
			return (float)mData.migrationDistanceLandMod;
		}
		set
		{
			mData.migrationDistanceLandMod = value;
		}
	}

	public override int apeNoticed
	{
		get
		{
			return mData.apeNoticed;
		}
		set
		{
			mData.apeNoticed = value;
		}
	}

	public override int intelligentApeNoticed
	{
		get
		{
			return mData.intelligentApeNoticed;
		}
		set
		{
			mData.intelligentApeNoticed = value;
		}
	}

	public override int apeTotalLabs
	{
		get
		{
			return mData.apeTotalLabs;
		}
		set
		{
			mData.apeTotalLabs = value;
		}
	}

	public override int apeMaxLabs
	{
		get
		{
			return mData.apeMaxLabs;
		}
		set
		{
			mData.apeMaxLabs = value;
		}
	}

	public override int apeTotalColonies
	{
		get
		{
			return mData.apeTotalColonies;
		}
		set
		{
			mData.apeTotalColonies = value;
		}
	}

	public override int apeMaxColonies
	{
		get
		{
			return mData.apeMaxColonies;
		}
		set
		{
			mData.apeMaxColonies = value;
		}
	}

	public override int apeDaysSinceLastColonyBubble
	{
		get
		{
			return mData.apeDaysSinceLastColonyBubble;
		}
		set
		{
			mData.apeDaysSinceLastColonyBubble = value;
		}
	}

	public override int apeColonyChance
	{
		get
		{
			return mData.apeColonyChance;
		}
		set
		{
			mData.apeColonyChance = value;
		}
	}

	public override int apeNumCreateColonyAAUsed
	{
		get
		{
			return mData.apeNumCreateColonyAAUsed;
		}
		set
		{
			mData.apeNumCreateColonyAAUsed = value;
		}
	}

	public override float labBaseResearch
	{
		get
		{
			return (float)mData.labBaseResearch;
		}
		set
		{
			mData.labBaseResearch = value;
		}
	}

	public override int labCounter
	{
		get
		{
			return mData.labCounter;
		}
		set
		{
			mData.labCounter = value;
		}
	}

	public override int labSpawnThreshold
	{
		get
		{
			return mData.labSpawnThreshold;
		}
		set
		{
			mData.labSpawnThreshold = value;
		}
	}

	public override float apeBonusPriorityGlobal
	{
		get
		{
			return (float)mData.apeBonusPriorityGlobal;
		}
		set
		{
			mData.apeBonusPriorityGlobal = value;
		}
	}

	public override int labDayCounter
	{
		get
		{
			return mData.labDayCounter;
		}
		set
		{
			mData.labDayCounter = value;
		}
	}

	public override int apeTotalDestroyedLabs
	{
		get
		{
			return mData.apeTotalDestroyedLabs;
		}
		set
		{
			mData.apeTotalDestroyedLabs = value;
		}
	}

	public override int apeEscapeFlag
	{
		get
		{
			return mData.apeEscapeFlag;
		}
		set
		{
			mData.apeEscapeFlag = value;
		}
	}

	public override int genSysWorking
	{
		get
		{
			return mData.genSysWorking;
		}
		set
		{
			mData.genSysWorking = value;
		}
	}

	public override int simianNarrativePath
	{
		get
		{
			return mData.simianNarrativePath;
		}
		set
		{
			mData.simianNarrativePath = value;
		}
	}

	public override float colonyDNABoost
	{
		get
		{
			return (float)mData.colonyDNABoost;
		}
		set
		{
			mData.colonyDNABoost = value;
		}
	}

	public override float colonyInfectionBoost
	{
		get
		{
			return (float)mData.colonyInfectionBoost;
		}
		set
		{
			mData.colonyInfectionBoost = value;
		}
	}

	public override int droneAttackFlag
	{
		get
		{
			return mData.droneAttackFlag;
		}
		set
		{
			mData.droneAttackFlag = value;
		}
	}

	public override int apeHumanResponse
	{
		get
		{
			return mData.apeHumanResponse;
		}
		set
		{
			mData.apeHumanResponse = value;
		}
	}

	public override int apeColonyBonusPoints
	{
		get
		{
			return mData.apeColonyBonusPoints;
		}
		set
		{
			mData.apeColonyBonusPoints = value;
		}
	}

	public override int apeSlowDeathFlag
	{
		get
		{
			return mData.apeSlowDeathFlag;
		}
		set
		{
			mData.apeSlowDeathFlag = value;
		}
	}

	public override int apeInfectiousnessBonusFlag
	{
		get
		{
			return mData.apeInfectiousnessBonusFlag;
		}
		set
		{
			mData.apeInfectiousnessBonusFlag = value;
		}
	}

	public override int labDestroyDnaFlag
	{
		get
		{
			return mData.labDestroyDnaFlag;
		}
		set
		{
			mData.labDestroyDnaFlag = value;
		}
	}

	public override int reducedLabResearchFlag
	{
		get
		{
			return mData.reducedLabResearchFlag;
		}
		set
		{
			mData.reducedLabResearchFlag = value;
		}
	}

	public override int droneThreshold
	{
		get
		{
			return mData.droneThreshold;
		}
		set
		{
			mData.droneThreshold = value;
		}
	}

	public override long apeTotalPopulation
	{
		get
		{
			return mData.apeTotalPopulation;
		}
		set
		{
			mData.apeTotalPopulation = value;
		}
	}

	public override int noIdeaFlag
	{
		get
		{
			return mData.noIdeaFlag;
		}
		set
		{
			mData.noIdeaFlag = value;
		}
	}

	public override float sporeCounter
	{
		get
		{
			return (float)mData.sporeCounter;
		}
		set
		{
			mData.sporeCounter = value;
		}
	}

	public override float decayPercentReduction
	{
		get
		{
			return (float)mData.decayPercentReduction;
		}
		set
		{
			mData.decayPercentReduction = value;
		}
	}

	public override float geneCompressionCounter
	{
		get
		{
			return (float)mData.geneCompressionCounter;
		}
		set
		{
			mData.geneCompressionCounter = value;
		}
	}

	public override float nucleicAcidFlag
	{
		get
		{
			return (float)mData.nucleicAcidFlag;
		}
		set
		{
			mData.nucleicAcidFlag = value;
		}
	}

	public override float replicationOverloadFlag
	{
		get
		{
			return (float)mData.replicationOverloadFlag;
		}
		set
		{
			mData.replicationOverloadFlag = value;
		}
	}

	public override float interceptorOverloadFlag
	{
		get
		{
			return (float)mData.interceptorOverloadFlag;
		}
		set
		{
			mData.interceptorOverloadFlag = value;
		}
	}

	public override float apeIntelligenceFlag
	{
		get
		{
			return (float)mData.apeIntelligenceFlag;
		}
		set
		{
			mData.apeIntelligenceFlag = value;
		}
	}

	public override float recomputePathsFlag
	{
		get
		{
			return (float)mData.recomputePathsFlag;
		}
		set
		{
			mData.recomputePathsFlag = value;
		}
	}

	public override int transcendenceFlag
	{
		get
		{
			return mData.transcendenceFlag;
		}
		set
		{
			mData.transcendenceFlag = value;
		}
	}

	public override int trojanInfectiousness
	{
		get
		{
			return mData.trojanInfectiousness;
		}
		set
		{
			mData.trojanInfectiousness = value;
		}
	}

	public override int trojanLethality
	{
		get
		{
			return mData.trojanLethality;
		}
		set
		{
			mData.trojanLethality = value;
		}
	}

	public override int trojanPublicOrder
	{
		get
		{
			return mData.trojanPublicOrder;
		}
		set
		{
			mData.trojanPublicOrder = value;
		}
	}

	public override int trojanDna
	{
		get
		{
			return mData.trojanDna;
		}
		set
		{
			mData.trojanDna = value;
		}
	}

	public override int trojanInfected
	{
		get
		{
			return mData.trojanInfected;
		}
		set
		{
			mData.trojanInfected = value;
		}
	}

	public override int migrationCounter
	{
		get
		{
			return mData.migrationCounter;
		}
		set
		{
			mData.migrationCounter = value;
		}
	}

	public bool isDefeated
	{
		get
		{
			return mData.isDefeated;
		}
		set
		{
			mData.isDefeated = value;
		}
	}

	public EDefeatType defeatType
	{
		get
		{
			return (EDefeatType)mData.defeatType;
		}
		set
		{
			mData.defeatType = (int)value;
		}
	}

	public bool isPartnerDefeated
	{
		get
		{
			return mData.isPartnerDefeated;
		}
		set
		{
			mData.isPartnerDefeated = value;
		}
	}

	public int coopLabCounter
	{
		get
		{
			return mData.coopLabCounter;
		}
		set
		{
			mData.coopLabCounter = value;
		}
	}

	public float incomeRemainder
	{
		get
		{
			return (float)mData.incomeRemainder;
		}
		set
		{
			mData.incomeRemainder = value;
		}
	}

	public float infectedIncome
	{
		get
		{
			return (float)mData.infectedIncome;
		}
		set
		{
			mData.infectedIncome = value;
		}
	}

	public float infectedIncomeTurnDNA
	{
		get
		{
			return (float)mData.infectedIncomeTurnDNA;
		}
		set
		{
			mData.infectedIncomeTurnDNA = value;
		}
	}

	public float corpseIncome
	{
		get
		{
			return (float)mData.corpseIncome;
		}
		set
		{
			mData.corpseIncome = value;
		}
	}

	public float corpseIncomeTurnDNA
	{
		get
		{
			return (float)mData.corpseIncomeTurnDNA;
		}
		set
		{
			mData.corpseIncomeTurnDNA = value;
		}
	}

	public float corpseIncomeMultiplier
	{
		get
		{
			return (float)mData.corpseIncomeMultiplier;
		}
		set
		{
			mData.corpseIncomeMultiplier = value;
		}
	}

	public override string scenario
	{
		get
		{
			return _scenario;
		}
		set
		{
			_scenario = value;
			mData.isScenario = !string.IsNullOrEmpty(_scenario);
		}
	}

	public override Country nexus
	{
		set
		{
			_nexusCountry = value;
			if (value == null)
			{
				mData.nexusCountryNumber = -1;
			}
			else
			{
				mData.nexusCountryNumber = value.countryNumber;
			}
		}
	}

	public override Country superCureCountry
	{
		set
		{
			_superCureCountry = value;
			if (value == null)
			{
				mData.superCureCountryNumber = -1;
			}
			else
			{
				mData.superCureCountryNumber = value.countryNumber;
			}
		}
	}

	public float relativeInfection { get; set; }

	public float controlInfection { get; set; }

	public float relativeLethality { get; set; }

	public float controlLethality { get; set; }

	public float NonControlInfectMod { get; set; }

	public float NonControlInfectAttack { get; set; }

	public float ControlInfectDefence { get; set; }

	public float NonControlLethalMod { get; set; }

	public float NonControlLethalAttack { get; set; }

	public float ControlLethalDefence { get; set; }

	public CoopDisease()
	{
		mData = new CoopDiseaseData();
		mData.cureRequirementBase = 25000000.0;
		mData.cureBaseMultiplier = 1.0;
		mData.geneticDriftMax = 1.0;
		mData.nexusMinInfect = 8.0;
		mData.nexusBonusGene = 5.0;
		mData.globalInfectiousnessTopMultipler = 0.10000000149011612;
		mData.globalInfectiousnessBottomValue = 1.0;
		mData.globalSeverityTopMultipler = 0.10000000149011612;
		mData.globalSeverityBottomValue = 1.0;
		mData.globalLethalityTopMultipler = 0.05000000074505806;
		mData.globalLethalityBottomValue = 0.4000000059604645;
		mData.cureRequirementBaseMultipler = 1.4500000476837158;
		mData.infectedPointsPotChange = 5.0;
		mData.symptomCostIncrease = true;
		mData.abilityCostIncrease = true;
		mData.transmissionCostIncrease = true;
		mData.zdayDead = 1.0000000116860974E-07;
		mData.zombieConversionMod = 0.6899999976158142;
		mData.zombieDecay = 0.003000000026077032;
		mData.zombieInfect = 0.0010000000474974513;
		mData.zombieDecayTechMultiplier = 1.0;
		mData.globalZombieDecayMultiplier = 1.0;
		mData.hordeSpeed = 3.5;
		mData.hordeSize = 7.0;
		mData.reanimateSize = 0.03500000014901161;
		mData.hordeWaterSpeed = 0.25;
		mData.turnsUntilGameEnd = 100;
		mData.lethalityDelayTurns = -1;
		mData.mutationTrigger = 60.0;
		mData.daysUntilMinifortPlaneSpawn = int.MaxValue;
		mData.daysToGameWin = int.MaxValue;
		mData.showExtraPopups = true;
		mData.numCheats = 0;
		mData.cheatFlags = 0;
		mData.countryOrigin = 0;
		mData.apeXSpeciesInfectiousness = 0.0;
		mData.apeInfectiousness = 0.0;
		mData.apeRescueAbility = 1.0;
		mData.apeMaxLabs = 3;
		mData.apeMaxColonies = 2;
		mData.apeDaysSinceLastColonyBubble = 0;
		mData.apeColonyChance = 0;
		mData.labBaseResearch = 25000.0;
		mData.migrationDistanceLandMod = 1.0;
		mData.migrationDistanceWaterMod = 1.0;
		mData.migrationCountryDistanceMax = 0.0;
		mData.apeHordeSpeed = 2.0;
		mData.apeStrength = 1.0;
		mData.droneThreshold = 350;
		mData.noIdeaFlag = 0;
		mData.sporeCounter = 0.0;
		mData.decayPercentReduction = 0.0;
		mData.geneCompressionCounter = 0.0;
		mData.nucleicAcidFlag = 0.0;
		mData.replicationOverloadFlag = 0.0;
		mData.interceptorOverloadFlag = 0.0;
		mData.apeIntelligenceFlag = 0.0;
		mData.recomputePathsFlag = 0.0;
		mData.transcendenceFlag = 0;
		NonControlInfectMod = 1f;
		NonControlInfectAttack = 0f;
		ControlInfectDefence = 0f;
		NonControlLethalMod = 1f;
		NonControlLethalAttack = 0f;
		ControlLethalDefence = 0f;
		nexusBubbleDnaModifier = 0;
		nexusYouSmashDnaModifier = 0;
		nexusOpponentSmashDnaModifier = 0;
		tARandomMutations = false;
		evolveCostMultiplier = 1f;
		corpseIncomeMultiplier = 0f;
		NexusSmashedFlag = 0f;
		lastDiseaseTurn = 0;
		deadIncomeAcc = 0f;
		infectionStarted = false;
		isDefeated = false;
		isPartnerDefeated = false;
		deathMessageShown = false;
		coopLabCounter = 0;
		coopLabsDestroyed = 0;
		accumulatedInfections = 0f;
		accumulatedCures = 0f;
		accumulatedZombies = 0f;
		accumulatedIntelligentApes = 0f;
		bubblesPopped = 0f;
		nuclearCountryChosen = false;
		nukeArmed = false;
		nukeTimer = 0;
		fungusSporeTick = -1;
		turnsSinceFungusSporeReleased = 999;
		parasiteCorpseIncomeTurnDNA = 0f;
		parasiteSeverityIncBuffer = 0;
		parasiteTotalSeverityFromOther = 0;
		preload = new List<Technology>();
	}

	public static void TestLibrary()
	{
		CoopDiseaseData coopDiseaseData = new CoopDiseaseData();
		CoopDiseaseData coopDiseaseData2 = new CoopDiseaseData();
		CoopDiseaseData[] array = new CoopDiseaseData[4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new CoopDiseaseData();
			array[i].globalInfectedPercent = 0.5f + (float)i;
			UnityEngine.Debug.Log("BEFORE " + i + ": " + array[i].globalInfectedPercent);
		}
		CoopDiseaseExternal.SetDiseases(array);
		coopDiseaseData2.globalInfectedPercent = (coopDiseaseData.globalInfectedPercent = 4.0);
		coopDiseaseData2.totalInfected = (coopDiseaseData.totalInfected = 10L);
		coopDiseaseData2.totalFlaskEmpty = (coopDiseaseData.totalFlaskEmpty = 3);
		coopDiseaseData2.infectedCountryCount = (coopDiseaseData.infectedCountryCount = 2);
		coopDiseaseData2.zombiesThisTurn = (coopDiseaseData.zombiesThisTurn = 17L);
		coopDiseaseData2.hordeWaterSpeed = (coopDiseaseData.hordeWaterSpeed = 5.5);
		coopDiseaseData2.nexusMinInfect = (coopDiseaseData.nexusMinInfect = 7.300000190734863);
		bool flag2 = (coopDiseaseData.nexusBonus = false);
		coopDiseaseData2.nexusBonus = flag2;
		coopDiseaseData2.totalControlledInfected = (coopDiseaseData.totalControlledInfected = 18L);
		coopDiseaseData2.diseaseType = (coopDiseaseData.diseaseType = EDiseaseType.PRION);
		coopDiseaseData2.numCheats = (coopDiseaseData.numCheats = 3);
		coopDiseaseData2.cheatFlags = (coopDiseaseData.cheatFlags = Disease.GetCheatFlag(ECheatType.IMMUNE) | Disease.GetCheatFlag(ECheatType.LUCKY_DIP) | Disease.GetCheatFlag(ECheatType.SHUFFLE));
		coopDiseaseData2.apeBonusPriorityGlobal = (coopDiseaseData.apeBonusPriorityGlobal = 14.0);
		coopDiseaseData2.populationImmunity = (coopDiseaseData.populationImmunity = 0.10000000149011612);
		coopDiseaseData2.simianNarrativePath = (coopDiseaseData.simianNarrativePath = 3);
		coopDiseaseData2.recomputePathsFlag = (coopDiseaseData.recomputePathsFlag = 0.0);
		coopDiseaseData2.superCureCountryNumber = (coopDiseaseData.superCureCountryNumber = 23);
		coopDiseaseData2.totalInfected += 57000L;
		coopDiseaseData2.totalFlaskEmpty += 666;
		coopDiseaseData2.infectedCountryCount += 777;
		coopDiseaseData2.zombiesThisTurn += 93L;
		coopDiseaseData2.hordeWaterSpeed += 0.3400000035762787;
		coopDiseaseData2.nexusMinInfect += 0.12300000339746475;
		coopDiseaseData2.nexusBonus = true;
		coopDiseaseData2.totalControlledInfected += 67L;
		coopDiseaseData2.diseaseType = EDiseaseType.NECROA;
		coopDiseaseData2.fortDifficultyModifier = 0.5;
		coopDiseaseData2.isScenario = true;
		coopDiseaseData2.cheatFlags |= Disease.GetCheatFlag(ECheatType.TURBO);
		coopDiseaseData2.apeBonusPriorityGlobal += 50.0;
		coopDiseaseData2.populationImmunity += 19.0;
		coopDiseaseData2.simianNarrativePath += 2;
		coopDiseaseData2.recomputePathsFlag += 1.0;
		coopDiseaseData2.superCureCountryNumber++;
		CoopDiseaseExternal.DiseaseTest(coopDiseaseData);
		if (coopDiseaseData.totalInfected != coopDiseaseData2.totalInfected)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 0 FAIL: " + coopDiseaseData.totalInfected + " != " + coopDiseaseData2.totalInfected);
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 0 SUCCEED");
		}
		if (coopDiseaseData.totalFlaskEmpty != coopDiseaseData2.totalFlaskEmpty)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 1 FAIL: " + coopDiseaseData.totalFlaskEmpty + " != " + coopDiseaseData2.totalFlaskEmpty);
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 1 SUCCEED");
		}
		if (coopDiseaseData.infectedCountryCount != coopDiseaseData2.infectedCountryCount)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 2 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 2 SUCCEED");
		}
		if (coopDiseaseData.zombiesThisTurn != coopDiseaseData2.zombiesThisTurn)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 3 FAIL: " + coopDiseaseData.zombiesThisTurn + " != " + coopDiseaseData2.zombiesThisTurn);
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 3 SUCCEED");
		}
		if (coopDiseaseData.hordeWaterSpeed != coopDiseaseData2.hordeWaterSpeed)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 4 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 4 SUCCEED");
		}
		if (coopDiseaseData.nexusMinInfect != coopDiseaseData2.nexusMinInfect)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 5 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 5 SUCCEED");
		}
		if (coopDiseaseData.nexusBonus != coopDiseaseData2.nexusBonus)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 6 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 6 SUCCEED");
		}
		if (coopDiseaseData.totalControlledInfected != coopDiseaseData2.totalControlledInfected)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 7 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 7 SUCCEED");
		}
		if (coopDiseaseData.diseaseType != coopDiseaseData2.diseaseType)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 8 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 8 SUCCEED");
		}
		if (coopDiseaseData.fortDifficultyModifier != coopDiseaseData2.fortDifficultyModifier)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 9 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 9 SUCCEED");
		}
		if (coopDiseaseData.isScenario != coopDiseaseData2.isScenario)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 10 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 10 SUCCEED");
		}
		if (coopDiseaseData.cheatFlags != coopDiseaseData2.cheatFlags)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 11 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 11 SUCCEED");
		}
		if (coopDiseaseData.populationImmunity != coopDiseaseData2.populationImmunity)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 12 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 12 SUCCEED");
		}
		if (coopDiseaseData.apeBonusPriorityGlobal != coopDiseaseData2.apeBonusPriorityGlobal)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 13 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 13 SUCCEED");
		}
		if (coopDiseaseData.simianNarrativePath != coopDiseaseData2.simianNarrativePath)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 14 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 14 SUCCEED");
		}
		if (coopDiseaseData.superCureCountryNumber != coopDiseaseData2.superCureCountryNumber)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 15 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 15 SUCCEED");
		}
		for (int j = 0; j < array.Length; j++)
		{
			UnityEngine.Debug.Log("AFTER " + j + ": " + array[j].globalInfectedPercent);
		}
	}

	public override void Initialise()
	{
		CoopDiseaseExternal.DiseaseInitialise(mData);
		if (difficulty == 2)
		{
			transmissionDevolveCostIncrease = 5;
			symptomDevolveCostIncrease = 5;
			abilityDevolveCostIncrease = 5;
		}
		else
		{
			transmissionDevolveCostIncrease = 2;
			symptomDevolveCostIncrease = 2;
			abilityDevolveCostIncrease = 2;
		}
		if (cheatFlags != 0)
		{
			UnityEngine.Debug.LogError("Attempted to create MP disease with cheat flags: " + cheatFlags + " - not supported");
		}
	}

	public override void GameUpdate()
	{
		mData.mutatedThisTurn = false;
		World instance = World.instance;
		mData.apeTotalPopulation = instance.apeTotalPopulation;
		if (mData.evoPointsPrevTurn == evoPoints)
		{
			mData.numTurnsWithoutEvoChange++;
		}
		mData.evoPointsPrevTurn = evoPoints;
		if (instance.DiseaseTurn % 3 == 0)
		{
			mData.evoBoost++;
		}
		if (!infectionStarted && totalInfected > 0)
		{
			infectionStarted = true;
		}
		if (infectionStarted && totalInfected < 1)
		{
			BeDefeated((cureFlag && totalHealthy >= 1) ? EDefeatType.CURED : EDefeatType.DEAD);
		}
		if (!deathMessageShown && !CGameManager.game.IsReplayActive && World.instance.diseases.Where((Disease d) => isDefeated).Count() > 0)
		{
			if (this == CGameManager.game.GetMyDisease() && isDefeated)
			{
				DisplayPlayerDeathMessage(this);
			}
			deathMessageShown = true;
		}
		if (isDefeated && instance.DiseaseTurn > lastDiseaseTurn)
		{
			deadIncomeAcc += ModelUtils.FloatRand(0f, 1f + globalKilledPercent);
			if (deadIncomeAcc >= 1f)
			{
				mData.evoPoints += (int)deadIncomeAcc;
				deadIncomeAcc -= (int)deadIncomeAcc;
			}
		}
		lastDiseaseTurn = instance.DiseaseTurn;
		if (totalInfected > 0 && instance.DiseaseTurn >= regularIncomeTarget)
		{
			regularIncomeTarget += ModelUtils.IntRand(7, 14);
			if (instance.DiseaseTurn > 0)
			{
				mData.evoPoints++;
			}
		}
		while (parasiteSeverityIncBuffer > 0)
		{
			int num = ModelUtils.IntRand(0, 2);
			globalSeverityMax += num;
			parasiteTotalSeverityFromOther += num;
			parasiteSeverityIncBuffer--;
		}
		if (infectedCountries.Count > 0 && instance.DiseaseTurn > 10 && mData.numTurnsWithoutEvoChange > 0 && !mData.dnaBubbleShowing)
		{
			bool flag = false;
			if (diseaseType == EDiseaseType.NEURAX)
			{
				if (instance.DiseaseTurn - mData.wormBubbleLastDay > 25)
				{
					flag = (double)ModelUtils.IntRand(1, 100) < (double)(10 - mData.numDNABubbles + mData.evoBoost) + mData.cureCompletePercent * 10.0;
				}
			}
			else
			{
				int num2 = ModelUtils.IntRand(1, 100);
				flag = (double)num2 < (double)(10 - mData.numDNABubbles + mData.evoBoost) + mData.cureCompletePercent * 10.0;
			}
			if (flag)
			{
				mData.numDNABubbles++;
				mData.numDNABubblesWithoutTouch++;
				mData.dnaBubbleShowing = true;
				instance.AddBonusIcon(new BonusIcon(this, infectedCountries[UnityEngine.Random.Range(0, infectedCountries.Count)], BonusIcon.EBonusIconType.DNA));
			}
		}
		if (diseaseType == EDiseaseType.BIO_WEAPON && ModelUtils.IntRand(0, 11) < 1)
		{
			globalLethalityMax += 0.65f;
			NonControlInfectAttack += 0.11f;
			NonControlLethalAttack += 0.065f;
		}
		bool flag2 = cureFlag;
		CoopDiseaseExternal.DiseaseUpdate(mData, World.instance.totalPopulation);
		CoopDisease coopDisease = (CoopDisease)((World.instance.GetDisease(0) != this) ? World.instance.GetDisease(0) : World.instance.GetDisease(1));
		if (!isDefeated)
		{
			if (diseaseNoticed && (coopDisease.isDefeated || !coopDisease.diseaseNoticed))
			{
				researchFocusMod = 1f;
			}
			else
			{
				researchFocusPriority = globalPriority + globalDeadPriority - (coopDisease.globalPriority + coopDisease.globalDeadPriority);
				if (!diseaseNoticed)
				{
					researchFocusPriority = Mathf.Min(researchFocusPriority, 0f);
				}
				if (researchFocusPriority > 50f)
				{
					researchFocusMod = 0.95f;
				}
				else if (researchFocusPriority > 20f)
				{
					researchFocusMod = 0.45f;
				}
				else if (researchFocusPriority > 10f)
				{
					researchFocusMod = 0.2f;
				}
				else if (researchFocusPriority > -10f)
				{
					researchFocusMod = 0f;
				}
				else if (researchFocusPriority > -20f)
				{
					researchFocusMod = -0.2f;
				}
				else if (researchFocusPriority > -50f)
				{
					researchFocusMod = -0.45f;
				}
				else
				{
					researchFocusMod = -0.95f;
				}
			}
		}
		else
		{
			researchFocusPriority = 0f;
			researchFocusMod = 0f;
		}
		infectedCountries = new List<Country>();
		for (int i = 0; i < World.instance.countries.Count; i++)
		{
			Country country = World.instance.countries[i];
			LocalDisease localDisease = GetLocalDisease(country);
			localDisease.GameUpdate();
			if (localDisease.allInfected > 0)
			{
				infectedCountries.Add(country);
			}
		}
		mData.infectedCountryCount = infectedCountries.Count;
		mData.uninfectedCountryCount = World.instance.countries.Count - mData.infectedCountryCount;
		long num3 = 0L;
		long num4 = 0L;
		for (int j = 0; j < World.instance.countries.Count; j++)
		{
			Country country2 = World.instance.countries[j];
			for (int k = 0; k < country2.localDiseases.Count; k++)
			{
				num3 += country2.localDiseases[k].controlledInfected;
			}
			num4 += country2.deadPopulation;
		}
		if (diseaseType == EDiseaseType.FUNGUS)
		{
			turnsSinceFungusSporeReleased = Mathf.Min(turnsSinceFungusSporeReleased + 1, 999);
			if (fungusSporeTick < 0)
			{
				fungusSporeTick = ModelUtils.IntRand(15, 35);
			}
			if (fungusSporeTick == 0)
			{
				List<Country> list = new List<Country>();
				for (int l = 0; l < instance.countries.Count; l++)
				{
					if (instance.countries[l].GetLocalDisease(this).allInfected <= 0)
					{
						list.Add(instance.countries[l]);
					}
				}
				if (list.Count > 0)
				{
					CoopCountry coopCountry = (CoopCountry)list[ModelUtils.IntRand(0, list.Count - 1)];
					coopCountry.TransferInfected(ModelUtils.IntRand(50, 2000), this);
					CountryView countryView = CInterfaceManager.instance.GetCountryView(coopCountry.id);
					countryView.AddSpreadWave(countryView.GetRandomPositionInsideCountry(), id);
					fungusSporeTick = ModelUtils.IntRand(15, 35);
					turnsSinceFungusSporeReleased = 0;
				}
				else
				{
					fungusSporeTick = 9999;
				}
			}
			else if (globalInfectedPercent > 5E-05f)
			{
				fungusSporeTick--;
			}
		}
		CoopDiseaseExternal.DiseasePostLocalUpdate(mData, World.instance.totalPopulation, num3, num4);
		if (!flag2 && cureFlag)
		{
			if (this == World.instance.GetDisease(0))
			{
				World.instance.diseases[1].evoPoints += 10;
			}
			else
			{
				World.instance.diseases[0].evoPoints += 10;
			}
		}
		if (isDefeated)
		{
			researchInefficiencyMultiplier = 0f;
		}
		long num5 = mData.infectedThisTurn;
		if (num5 < 0)
		{
			num5 = 0L;
		}
		mData.averageInfected = (mData.averageInfected * (double)(mData.turnNumber - 1) + (double)num5) / (double)mData.turnNumber;
		num5 = mData.deadThisTurn;
		if (num5 < 0)
		{
			num5 = 0L;
		}
		mData.averageDead = (mData.averageDead * (double)(mData.turnNumber - 1) + (double)num5) / (double)mData.turnNumber;
		if (totalInfected > 0)
		{
			relativeInfection = NonControlInfectAttack - coopDisease.ControlInfectDefence;
			controlInfection = Mathf.Clamp(NonControlInfectMod + (((!(relativeInfection > 0f)) ? 1f : 2f) * NonControlInfectAttack - coopDisease.ControlInfectDefence), 0.01f, 10f);
			relativeLethality = NonControlLethalAttack - coopDisease.ControlLethalDefence;
			controlLethality = Mathf.Clamp(NonControlLethalMod + (((!(relativeLethality > 0f)) ? 1f : 2f) * NonControlLethalAttack - coopDisease.ControlLethalDefence), 0.01f, 10f);
		}
		else
		{
			relativeInfection = 0f;
			controlInfection = 0f;
			relativeLethality = 0f;
			controlLethality = 0f;
		}
		if (this == CNetworkManager.network.LocalPlayerInfo.disease)
		{
			if (infectedThisTurn >= 0)
			{
				accumulatedInfections += infectedThisTurn;
			}
			else if (cureFlag)
			{
				accumulatedCures += -infectedThisTurn;
			}
			if (zombiesThisTurn > 0 && diseaseType == EDiseaseType.NECROA)
			{
				accumulatedZombies += zombiesThisTurn;
			}
			if (infectedApesThisTurn > 0 && diseaseType == EDiseaseType.SIMIAN_FLU)
			{
				accumulatedIntelligentApes += infectedApesThisTurn;
			}
		}
		if (nukeTimer < 0)
		{
			nukeTimer = lethalBoostCounterMax + CUtils.IntRand(5, 10);
		}
		else if (nukeTimer > 0)
		{
			nukeTimer--;
			if (nukeTimer == 0 && nukeArmed)
			{
				for (int m = 0; m < infectedCountries.Count; m++)
				{
					if (infectedCountries[m].isNuclear)
					{
						nuclearCountry = infectedCountries[m];
						break;
					}
				}
				BonusIcon bonusIcon = new BonusIcon(this, nuclearCountry, BonusIcon.EBonusIconType.NUKE);
				bonusIcon.disableAutoHide = true;
				World.instance.AddBonusIcon(bonusIcon);
			}
		}
		if (diseaseType == EDiseaseType.PARASITE)
		{
			parasiteCorpseIncomeTurnDNA = coopDisease.globalKilledPercent * 2f * 0.4f;
			parasiteCorpseIncomeTurnDNAAcc += parasiteCorpseIncomeTurnDNA;
			if (parasiteCorpseIncomeTurnDNAAcc > 1f)
			{
				evoPoints += (int)parasiteCorpseIncomeTurnDNAAcc;
				parasiteCorpseIncomeTurnDNAAcc -= (int)parasiteCorpseIncomeTurnDNAAcc;
			}
		}
	}

	private void DisplayPlayerDeathMessage(Disease died)
	{
		string iconName = "popup_disease";
		string titleText = string.Empty;
		string messageText = string.Empty;
		Disease disease = CNetworkManager.network.LocalPlayerInfo.disease;
		Disease disease2 = ((disease != World.instance.diseases[0]) ? World.instance.diseases[0] : World.instance.diseases[1]);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("plague1", disease.name);
		dictionary.Add("plague2", disease2.name);
		Dictionary<string, string> variables = dictionary;
		if (defeatType == EDefeatType.CURED)
		{
			if (died == disease)
			{
				titleText = CLocalisationManager.GetLocalisedText("MP_Coop_Your_Disease_Dead_Cured_Title", variables);
				messageText = CLocalisationManager.GetLocalisedText("MP_Coop_Your_Disease_Dead_Cured_Text", variables);
			}
			else
			{
				titleText = CLocalisationManager.GetLocalisedText("MP_Coop_Other_Disease_Dead_Cured_Title", variables);
				messageText = CLocalisationManager.GetLocalisedText("MP_Coop_Other_Disease_Dead_Cured_Text", variables);
			}
		}
		else if (defeatType == EDefeatType.DEAD)
		{
			if (died == disease)
			{
				titleText = CLocalisationManager.GetLocalisedText("MP_Coop_Your_Disease_Dead_Eradicated_Title", variables);
				messageText = CLocalisationManager.GetLocalisedText("MP_Coop_Your_Disease_Dead_Eradicated_Text", variables);
			}
			else
			{
				titleText = CLocalisationManager.GetLocalisedText("MP_Coop_Other_Disease_Dead_Eradicated_Title", variables);
				messageText = CLocalisationManager.GetLocalisedText("MP_Coop_Other_Disease_Dead_Eradicated_Text", variables);
			}
		}
		CPopupOverlay popupOverlay = CUIManager.instance.popupOverlay;
		popupOverlay.SetMessage(titleText, messageText, iconName);
		popupOverlay.SetActive(isActive: true);
		popupOverlay.SetScreenContext(new List<string> { name, "HUDScreenMP" });
		popupOverlay.OnScreenChange(CUIManager.instance.GetCurrentScreen());
		popupOverlay.onClose = delegate
		{
		};
	}

	public override void OnBonusIconClicked(BonusIcon b)
	{
		CooperativeGame cooperativeGame = CGameManager.game as CooperativeGame;
		if (!cooperativeGame.IsReplayActive)
		{
			cooperativeGame.ReplayData.AddEvent(ReplayData.ReplayEventType.LOG_MESSAGE, World.instance.DiseaseTurn, World.instance.eventTurn, null, string.Concat(World.instance.DiseaseTurn, "/", World.instance.eventTurn, ": MpDisease[", name, "].OnBonusIconClicked[", b.type, ", id:", b.id, "] - pre evo:", evoPoints));
		}
		switch (b.type)
		{
		case BonusIcon.EBonusIconType.CURE:
			numCureBubblesWithoutTouch = 0;
			if (!cooperativeGame.IsReplayActive && (cooperativeGame.IsAIGame || CNetworkManager.network.IsServer))
			{
				if (blueBubbleBonusDNA)
				{
					int num6 = ModelUtils.IntRand(2, 5);
					UnityEngine.Debug.Log(string.Concat(World.instance.DiseaseTurn, "/", World.instance.eventTurn, ": MpDisease[", name, "].OnBonusIconClicked[", b.type, ", id:", b.id, "] - bonus evo: ", num6));
					cooperativeGame.SendEvoPoints(this, evoPoints, num6, isGain: true);
					evoPoints += num6;
				}
				World.instance.AddAchievement(EAchievement.A_BottleSmasher);
			}
			break;
		case BonusIcon.EBonusIconType.INFECT:
			if (!cooperativeGame.IsReplayActive && (cooperativeGame.IsAIGame || CNetworkManager.network.IsServer))
			{
				float num2 = 1f;
				float b2 = Mathf.Round(ModelUtils.FloatRand(0.4f, 1f) * (((!(globalSeverity > 0f)) ? 0f : Mathf.Log(globalSeverity)) * num2) + num2);
				float num3 = Mathf.Max(num2, b2);
				if (redBubbleMult > 0 && ModelUtils.IntRand(0, 12) < redBubbleMult)
				{
					num3 += 1f;
				}
				else if (redBubbleMult < 0 && ModelUtils.IntRand(0, 11) < -redBubbleMult)
				{
					num3 -= 1f;
				}
				int num4 = (int)Mathf.Max(num3, 1f);
				cooperativeGame.SendEvoPoints(this, evoPoints, num4, isGain: false);
				evoPoints += num4;
			}
			numInfectBubblesWithoutTouch = 0;
			break;
		case BonusIcon.EBonusIconType.DNA:
			dnaBubbleShowing = false;
			if (!cooperativeGame.IsReplayActive && (cooperativeGame.IsAIGame || CNetworkManager.network.IsServer))
			{
				int num = ModelUtils.IntRand(1, 3);
				if (orangeBubbleMult > 0 && ModelUtils.IntRand(0, 7) < orangeBubbleMult)
				{
					num++;
				}
				else if (orangeBubbleMult < 0 && ModelUtils.IntRand(0, 7) < orangeBubbleMult * -1)
				{
					num--;
				}
				num = Mathf.Max(num, 1);
				cooperativeGame.SendEvoPoints(this, evoPoints, num, isGain: true);
				CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.LOG_MESSAGE, World.instance.DiseaseTurn, World.instance.eventTurn, null, "----evoPoints:" + evoPoints + ", points:" + num);
				evoPoints += num;
				dnaPointsGained += num;
			}
			evoBoost = 0;
			numDNABubblesWithoutTouch = 0;
			break;
		case BonusIcon.EBonusIconType.NEXUS_DNA:
			if (!cooperativeGame.IsReplayActive && (cooperativeGame.IsAIGame || CNetworkManager.network.IsServer))
			{
				int num5 = 1 + nexusBubbleDnaModifier;
				CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.LOG_MESSAGE, World.instance.DiseaseTurn, World.instance.eventTurn, null, "----evoPoints:" + evoPoints + ", points:" + num5);
				cooperativeGame.SendEvoPoints(this, evoPoints, num5, isGain: false);
				evoPoints += num5;
			}
			evoBoost = 0;
			numDNABubblesWithoutTouch = 0;
			break;
		case BonusIcon.EBonusIconType.DOUBLE_INFECTED_DNA:
			if (!cooperativeGame.IsReplayActive && (cooperativeGame.IsAIGame || CNetworkManager.network.IsServer))
			{
				int num7 = ModelUtils.IntRand(2, 3);
				cooperativeGame.SendEvoPoints(this, evoPoints, num7, isGain: true);
				CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.LOG_MESSAGE, World.instance.DiseaseTurn, World.instance.eventTurn, null, "----evoPoints:" + evoPoints + ", points:" + num7);
				evoPoints += num7;
				dnaPointsGained += num7;
			}
			evoBoost = 0;
			numDNABubblesWithoutTouch = 0;
			break;
		case BonusIcon.EBonusIconType.NUKE:
			if (!cooperativeGame.IsReplayActive && b.disease == CNetworkManager.network.LocalPlayerInfo.disease)
			{
				CountryView countryView = null;
				countryView = countryView ?? CInterfaceManager.instance.GetCountryView(nuclearCountry.id);
				CInterfaceManager.instance.splineStartPosition = b.spawnPosition;
				CInterfaceManager.instance.mpTargetBubbleStart = countryView;
				CHUDScreen.instance.HudInterfaceMode = EHudMode.NukeStrike;
			}
			break;
		default:
			UnityEngine.Debug.Log("CoopDisease[" + name + "] - BONUS ICON CLICKED BUT NO IDEA WHAT TO DO: " + b.type);
			break;
		}
	}

	public override LocalDisease CreateLocalDisease(Country c)
	{
		LocalDisease localDisease = new CoopLocalDisease();
		localDisease.disease = this;
		localDisease.country = c;
		localDisease.countryNumber = c.countryNumber;
		localDisease.diseaseID = id;
		c.AddLocalDisease(localDisease);
		localDiseases.Add(localDisease);
		countryData[c] = localDisease;
		return localDisease;
	}

	public override int GetScore(bool won, bool scenario)
	{
		double num = mData.globalSeverity * (double)(evoPoints * 2 + mData.evoPointsSpent);
		double num2 = 1.0;
		if (mData.difficulty == 2)
		{
			num2 = 8.0;
		}
		else if (mData.difficulty == 1)
		{
			num2 = 4.0;
		}
		else if (mData.difficulty == 3)
		{
			num2 = 12.0;
		}
		double num3 = 0.0;
		if (mData.cureRequirements > 0.0)
		{
			num3 = mData.globalCureResearch / mData.cureRequirements;
		}
		double a = ModelUtils.Clamp(num3 * 100.0, 0.0, 100.0);
		int num4 = ModelUtils.FloorToInt(ModelUtils.Log(mData.turnNumber));
		int num5 = ModelUtils.FloorToInt(ModelUtils.Max(0.0, num * num2 / (ModelUtils.Max(a, 1.0) / 2.0 * (double)num4)) + mData.globalDeadPercent * 100.0);
		num5 = (won ? (num5 * 10) : ModelUtils.FloorToInt(ModelUtils.Max(0.0, ModelUtils.Log(num5) * 10.0)));
		if (scenario)
		{
			num5 = (won ? ModelUtils.FloorToInt(ModelUtils.Max(0.0, (double)(10000000f / ((float)mData.turnNumber / 2f)) * ((1.0 - num3) / 3.0 + 1.0) * (double)World.instance.scenarioScoreMultiplier)) : 0);
		}
		return num5;
	}

	public override int GetEvolveCost(Technology tech)
	{
		int num = 0;
		if (tech.gridType == Technology.ETechType.transmission)
		{
			num = transmissionExtraCost;
		}
		else if (tech.gridType == Technology.ETechType.symptom)
		{
			num = symptomExtraCost;
		}
		else if (tech.gridType == Technology.ETechType.ability)
		{
			num = abilityExtraCost;
		}
		if (CGameManager.game != null)
		{
			Disease otherDisease = (CGameManager.game as CooperativeGame).GetOtherDisease(this);
			if (otherDisease != null && otherDisease.IsTechEvolved(tech))
			{
				num += Mathf.CeilToInt((float)(-tech.cost) * ((difficulty != 2) ? 0.6f : 1.1f)) + 3;
			}
		}
		int cost = -tech.cost + num;
		return (mData != null) ? CoopDiseaseExternal.GetGeneticDriftCost(mData, cost) : 0;
	}

	public override int GetDeEvolveCost(Technology tech)
	{
		int num = 0;
		if (tech.gridType == Technology.ETechType.transmission)
		{
			num = transmissionDevolveCost;
		}
		else if (tech.gridType == Technology.ETechType.symptom)
		{
			num = symptomDevolveCost;
		}
		else if (tech.gridType == Technology.ETechType.ability)
		{
			num = abilityDevolveCost;
		}
		if (tech.devolveCostMultipler > 0f)
		{
			if (num < 0)
			{
				num = -num;
			}
			num = Mathf.FloorToInt((float)num * tech.devolveCostMultipler);
		}
		int evolveCost = GetEvolveCost(tech);
		if (num < -evolveCost)
		{
			num = -evolveCost;
		}
		return num;
	}

	public override bool CheckEvo()
	{
		bool flag = CoopDiseaseExternal.CheckEvo(mData);
		UnityEngine.Debug.Log("INFO: Check Evo: " + flag);
		return flag;
	}

	public override bool CheckTurn()
	{
		bool flag = CoopDiseaseExternal.CheckTurn(mData);
		UnityEngine.Debug.Log("INFO: Check Turn: " + flag);
		return flag;
	}

	public override void SetNexus(Country c)
	{
		UnityEngine.Debug.Log(name + " set nexus: " + c);
		nexus = c;
		c.diseaseNexus = this;
		if (c.hot)
		{
			hot += 0.5f;
			cold -= 0.5f;
		}
		else if (c.cold)
		{
			hot -= 0.3f;
			cold += 0.5f;
		}
		else
		{
			globalInfectiousnessMax += 2f;
		}
		if (c.urban)
		{
			urban += 0.8f;
			rural -= 0.5f;
		}
		if (c.rural)
		{
			urban -= 0.8f;
			rural += 0.8f;
		}
		if (c.wealthy)
		{
			wealthy += 0.2f;
			poverty -= 0.1f;
		}
		if (c.poverty)
		{
			poverty += 0.25f;
			wealthy -= 0.08f;
		}
		if (c.humid)
		{
			humid += 0.1f;
			arid -= 0.1f;
		}
		if (c.arid)
		{
			arid += 0.1f;
			humid -= 0.08f;
		}
		UnityEngine.Debug.Log("---evoPoints:" + evoPoints + ", points:" + c.startCountryEvoBonus);
		evoPoints += c.startCountryEvoBonus;
	}

	public override void ApplyGene(Gene gene)
	{
		nexusYouSmashDnaModifier += gene.nexusYouSmashDnaModifier;
		nexusOpponentSmashDnaModifier += gene.nexusOpponentSmashDnaModifier;
		nexusBubbleDnaModifier += gene.nexusBubbleDnaModifier;
		nexusBonusTimeModifier += gene.nexusBonusTimeModifier;
		if (gene.tARandomMutations)
		{
			tARandomMutations = true;
		}
		evolveCostMultiplier *= gene.evolveCostMultiplier;
		NonControlLethalAttack += gene.bonusNonControlLethalAttack;
		NonControlInfectAttack += gene.bonusNonControlInfectAttack;
		base.ApplyGene(gene);
	}

	public override void EvolveTech(Technology tech, bool free)
	{
		if (CoopDiseaseExternal.GetPointer(mData) == IntPtr.Zero)
		{
			preload.Add(tech);
		}
		else
		{
			ApplyEvolveTech(tech, free);
		}
	}

	public override void ApplyEvolveTech(Technology tech, bool free)
	{
		base.ApplyEvolveTech(tech, free);
		CoopDisease coopDisease = ((World.instance.diseases[0] != this) ? World.instance.diseases[0] : World.instance.diseases[1]) as CoopDisease;
		NonControlInfectAttack += tech.changeToNonControlInfectAttack;
		NonControlLethalAttack += tech.changeToNonControlLethalAttack;
		ControlInfectDefence += tech.changeToControlInfectDefence;
		ControlLethalDefence += tech.changeToControlLethalDefence;
		corpseIncomeMultiplier += tech.changeToCorpseIncomeMultiplier;
		coopDisease.globalInfectiousnessMax += tech.changeToOtherInfectiousness;
		coopDisease.globalSeverityMax += tech.changeToOtherSeverity;
		coopDisease.globalLethalityMax += tech.changeToOtherLethality;
		coopDisease.cureBaseMultiplier += tech.changeToOtherCureBaseMultiplier;
		coopDisease.researchInefficiencyMultiplier += tech.changeToOtherResearchInefficiencyMultiplier;
		if (coopDisease.diseaseType == EDiseaseType.PARASITE)
		{
			coopDisease.parasiteSeverityIncBuffer++;
		}
		if (tech.changeToAllowSpontaneousInfectionFlag > 0f)
		{
			spontaneousInfectionFlag = 1;
		}
		if (tech.changeToAllowSpontaneousInfectionFlag < 0f)
		{
			spontaneousInfectionFlag = 0;
		}
		coopDisease.DominationFlag += tech.changeToDominationFlag;
		coopDisease.NexusSmashedFlag += tech.changeToNexusSmashedFlag;
		((CoopWorld)World.instance).allHistory.Add(new TechHistory(tech.id, evolved: true, turnNumber, ((CoopWorld)World.instance).allHistory.Count, this));
	}

	public override void DeEvolveTech(Technology tech, bool free = false)
	{
		ApplyDeEvolveTech(tech, free);
	}

	public override void ApplyDeEvolveTech(Technology tech, bool free = false)
	{
		base.ApplyDeEvolveTech(tech, free);
		CoopDisease coopDisease = ((World.instance.diseases[0] != this) ? World.instance.diseases[0] : World.instance.diseases[1]) as CoopDisease;
		NonControlInfectAttack -= tech.changeToNonControlInfectAttack;
		NonControlLethalAttack -= tech.changeToNonControlLethalAttack;
		ControlInfectDefence -= tech.changeToControlInfectDefence;
		ControlLethalDefence -= tech.changeToControlLethalDefence;
		corpseIncomeMultiplier -= tech.changeToCorpseIncomeMultiplier;
		coopDisease.globalInfectiousnessMax -= tech.changeToOtherInfectiousness;
		coopDisease.globalSeverityMax -= tech.changeToOtherSeverity;
		coopDisease.globalLethalityMax -= tech.changeToOtherLethality;
		coopDisease.cureBaseMultiplier -= tech.changeToOtherCureBaseMultiplier;
		coopDisease.researchInefficiencyMultiplier -= tech.changeToOtherResearchInefficiencyMultiplier;
		if (!free && !coopDisease.diseaseNoticed)
		{
			if (difficulty == 2)
			{
				coopDisease.mutationTrigger *= ((coopDisease.diseaseType != EDiseaseType.VIRUS) ? 0.45f : 0.75f);
			}
			else
			{
				coopDisease.mutationTrigger *= ((coopDisease.diseaseType != EDiseaseType.VIRUS) ? 0.52f : 0.82f);
			}
			if (coopDisease.mutationCounter > coopDisease.mutationTrigger * 0.92f)
			{
				coopDisease.mutationCounter = coopDisease.mutationTrigger * 0.92f;
			}
			else if (coopDisease.mutationCounter < coopDisease.mutationTrigger * 0.35f)
			{
				coopDisease.mutationCounter = coopDisease.mutationTrigger * 0.35f;
			}
		}
		if (tech.changeToAllowSpontaneousInfectionFlag > 0f)
		{
			spontaneousInfectionFlag = 0;
		}
		if (tech.changeToAllowSpontaneousInfectionFlag < 0f)
		{
			spontaneousInfectionFlag = 1;
		}
		coopDisease.DominationFlag -= tech.changeToDominationFlag;
		((CoopWorld)World.instance).allHistory.Add(new TechHistory(tech.id, evolved: false, turnNumber, ((CoopWorld)World.instance).allHistory.Count, this));
	}

	public override void RecordActiveAbilityUse(EAbilityType type)
	{
		((CoopWorld)World.instance).allHistory.Add(new AbilityHistory(type, turnNumber, ((CoopWorld)World.instance).allHistory.Count, this));
		base.RecordActiveAbilityUse(type);
	}

	public override int GetActiveAbilityUse(EAbilityType type)
	{
		if (!aaUseCount.ContainsKey(type))
		{
			aaUseCount[type] = 0;
		}
		return aaUseCount[type] * ((CGameManager.game.Difficulty != 2) ? 1 : 2);
	}

	public void BeDefeated(EDefeatType type)
	{
		if (!isDefeated)
		{
			isDefeated = true;
			defeatType = type;
			corpseIncomeTurnDNA = 1f;
		}
	}

	public void SetPartnerDefeated(EDefeatType type)
	{
		if (!isPartnerDefeated)
		{
			isPartnerDefeated = true;
		}
	}
}
