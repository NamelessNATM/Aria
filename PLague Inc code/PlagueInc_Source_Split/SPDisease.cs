// Extracted from Monolith
public class SPDisease : Disease, ITutorial
{
	public SPDiseaseData diseaseData;

	private string _scenario;

	public override int id
	{
		get
		{
			return diseaseData.id;
		}
		set
		{
			diseaseData.id = value;
		}
	}

	public override int evoPoints
	{
		get
		{
			return diseaseData.evoPoints;
		}
		set
		{
			diseaseData.evoPoints = value;
		}
	}

	public override bool closedBordersSpreadEnhance
	{
		get
		{
			return diseaseData.closedBordersSpreadEnhance;
		}
		set
		{
			diseaseData.closedBordersSpreadEnhance = value;
		}
	}

	public override bool nexusBonus
	{
		get
		{
			return diseaseData.nexusBonus;
		}
		set
		{
			diseaseData.nexusBonus = value;
		}
	}

	public override float globalInfectiousness
	{
		get
		{
			return diseaseData.globalInfectiousness;
		}
		set
		{
			diseaseData.globalInfectiousness = value;
		}
	}

	public override float globalInfectiousnessMax
	{
		get
		{
			return diseaseData.globalInfectiousnessMax;
		}
		set
		{
			diseaseData.globalInfectiousnessMax = value;
		}
	}

	public override float globalSeverity
	{
		get
		{
			return diseaseData.globalSeverity;
		}
		set
		{
			diseaseData.globalSeverity = value;
		}
	}

	public override float globalSeverityMax
	{
		get
		{
			return diseaseData.globalSeverityMax;
		}
		set
		{
			diseaseData.globalSeverityMax = value;
		}
	}

	public override float globalLethality
	{
		get
		{
			return diseaseData.globalLethality;
		}
		set
		{
			diseaseData.globalLethality = value;
		}
	}

	public override float globalLethalityMax
	{
		get
		{
			return diseaseData.globalLethalityMax;
		}
		set
		{
			diseaseData.globalLethalityMax = value;
		}
	}

	public override float cureRequirements
	{
		get
		{
			return diseaseData.cureRequirements;
		}
		set
		{
			diseaseData.cureRequirements = value;
		}
	}

	public override float cureRequirementBase
	{
		get
		{
			return diseaseData.cureRequirementBase;
		}
		set
		{
			diseaseData.cureRequirementBase = value;
		}
	}

	public override float cureBaseMultiplier
	{
		get
		{
			return diseaseData.cureBaseMultiplier;
		}
		set
		{
			diseaseData.cureBaseMultiplier = value;
		}
	}

	public override float researchInefficiencyMultiplier
	{
		get
		{
			return diseaseData.researchInefficiencyMultiplier;
		}
		set
		{
			diseaseData.researchInefficiencyMultiplier = value;
		}
	}

	public override float researchInefficiency
	{
		get
		{
			return diseaseData.researchInefficiency;
		}
		set
		{
			diseaseData.researchInefficiency = value;
		}
	}

	public override float globalCureResearch
	{
		get
		{
			return diseaseData.globalCureResearch;
		}
		set
		{
			diseaseData.globalCureResearch = value;
		}
	}

	public override float globalCureResearchThisTurn
	{
		get
		{
			return diseaseData.globalCureResearchThisTurn;
		}
		set
		{
			diseaseData.globalCureResearchThisTurn = value;
		}
	}

	public override float cureCompletePercent
	{
		get
		{
			return diseaseData.cureCompletePercent;
		}
		set
		{
			diseaseData.cureCompletePercent = value;
		}
	}

	public override float globalAirRate
	{
		get
		{
			return diseaseData.globalAirRate;
		}
		set
		{
			diseaseData.globalAirRate = value;
		}
	}

	public override float globalSeaRate
	{
		get
		{
			return diseaseData.globalSeaRate;
		}
		set
		{
			diseaseData.globalSeaRate = value;
		}
	}

	public override float globalLandRate
	{
		get
		{
			return diseaseData.globalLandRate;
		}
		set
		{
			diseaseData.globalLandRate = value;
		}
	}

	public override float globalInfectedPercent
	{
		get
		{
			return diseaseData.globalInfectedPercent;
		}
		set
		{
			diseaseData.globalInfectedPercent = value;
		}
	}

	public override float globalZombiePercent
	{
		get
		{
			return diseaseData.globalZombiePercent;
		}
		set
		{
			diseaseData.globalZombiePercent = value;
		}
	}

	public override float infectedPointsPotAll
	{
		get
		{
			return diseaseData.infectedPointsPotAll;
		}
		set
		{
			diseaseData.infectedPointsPotAll = value;
		}
	}

	public override float infectedPointsPot
	{
		get
		{
			return diseaseData.infectedPointsPot;
		}
		set
		{
			diseaseData.infectedPointsPot = value;
		}
	}

	public override int dnaPointsGained
	{
		get
		{
			return diseaseData.dnaPointsGained;
		}
		set
		{
			diseaseData.dnaPointsGained = value;
		}
	}

	public override float globalSeverityPlusLethality
	{
		get
		{
			return diseaseData.globalSeverityPlusLethality;
		}
		set
		{
			diseaseData.globalSeverityPlusLethality = value;
		}
	}

	public override int natCatCounter
	{
		get
		{
			return diseaseData.natCatCounter;
		}
		set
		{
			diseaseData.natCatCounter = value;
		}
	}

	public override int turnNumber
	{
		get
		{
			return diseaseData.turnNumber;
		}
		set
		{
			diseaseData.turnNumber = value;
		}
	}

	public override float uncontrolledAttackBias
	{
		get
		{
			return diseaseData.uncontrolledAttackBias;
		}
		set
		{
			diseaseData.uncontrolledAttackBias = value;
		}
	}

	public override int evoPointsSpent
	{
		get
		{
			return diseaseData.evoPointsSpent;
		}
		set
		{
			diseaseData.evoPointsSpent = value;
		}
	}

	public override int evoPointsPrevTurn
	{
		get
		{
			return diseaseData.evoPointsPrevTurn;
		}
		set
		{
			diseaseData.evoPointsPrevTurn = value;
		}
	}

	public override int numTurnsWithoutEvoChange
	{
		get
		{
			return diseaseData.numTurnsWithoutEvoChange;
		}
		set
		{
			diseaseData.numTurnsWithoutEvoChange = value;
		}
	}

	public override int evoBoost
	{
		get
		{
			return diseaseData.evoBoost;
		}
		set
		{
			diseaseData.evoBoost = value;
		}
	}

	public override int symptomExtraCost
	{
		get
		{
			return diseaseData.symptomExtraCost;
		}
		set
		{
			diseaseData.symptomExtraCost = value;
		}
	}

	public override int abilityExtraCost
	{
		get
		{
			return diseaseData.abilityExtraCost;
		}
		set
		{
			diseaseData.abilityExtraCost = value;
		}
	}

	public override int transmissionExtraCost
	{
		get
		{
			return diseaseData.transmissionExtraCost;
		}
		set
		{
			diseaseData.transmissionExtraCost = value;
		}
	}

	public override bool symptomCostIncrease
	{
		get
		{
			return diseaseData.symptomCostIncrease;
		}
		set
		{
			diseaseData.symptomCostIncrease = value;
		}
	}

	public override bool abilityCostIncrease
	{
		get
		{
			return diseaseData.abilityCostIncrease;
		}
		set
		{
			diseaseData.abilityCostIncrease = value;
		}
	}

	public override bool transmissionCostIncrease
	{
		get
		{
			return diseaseData.transmissionCostIncrease;
		}
		set
		{
			diseaseData.transmissionCostIncrease = value;
		}
	}

	public override float geneticDrift
	{
		get
		{
			return diseaseData.geneticDrift;
		}
		set
		{
			diseaseData.geneticDrift = value;
		}
	}

	public override float geneticDriftMax
	{
		get
		{
			return diseaseData.geneticDriftMax;
		}
		set
		{
			diseaseData.geneticDriftMax = value;
		}
	}

	public override int numDNABubbles
	{
		get
		{
			return diseaseData.numDNABubbles;
		}
		set
		{
			diseaseData.numDNABubbles = value;
		}
	}

	public override int numDNABubblesWithoutTouch
	{
		get
		{
			return diseaseData.numDNABubblesWithoutTouch;
		}
		set
		{
			diseaseData.numDNABubblesWithoutTouch = value;
		}
	}

	public override int numCureBubblesWithoutTouch
	{
		get
		{
			return diseaseData.numCureBubblesWithoutTouch;
		}
		set
		{
			diseaseData.numCureBubblesWithoutTouch = value;
		}
	}

	public override int numInfectBubblesWithoutTouch
	{
		get
		{
			return diseaseData.numInfectBubblesWithoutTouch;
		}
		set
		{
			diseaseData.numInfectBubblesWithoutTouch = value;
		}
	}

	public override int orangeBubbleMult
	{
		get
		{
			return diseaseData.orangeBubbleMult;
		}
		set
		{
			diseaseData.orangeBubbleMult = value;
		}
	}

	public override int redBubbleMult
	{
		get
		{
			return diseaseData.redBubbleMult;
		}
		set
		{
			diseaseData.redBubbleMult = value;
		}
	}

	public override bool blueBubbleBonusDNA
	{
		get
		{
			return diseaseData.blueBubbleBonusDNA;
		}
		set
		{
			diseaseData.blueBubbleBonusDNA = value;
		}
	}

	public override bool bubbleAutopress
	{
		get
		{
			return diseaseData.bubbleAutopress;
		}
		set
		{
			diseaseData.bubbleAutopress = value;
		}
	}

	public override bool dnaBubbleShowing
	{
		get
		{
			return diseaseData.dnaBubbleShowing;
		}
		set
		{
			diseaseData.dnaBubbleShowing = value;
		}
	}

	public override int symptomDevolveCost
	{
		get
		{
			return diseaseData.symptomDevolveCost;
		}
		set
		{
			diseaseData.symptomDevolveCost = value;
		}
	}

	public override int symptomDevolveCostIncrease
	{
		get
		{
			return diseaseData.symptomDevolveCostIncrease;
		}
		set
		{
			diseaseData.symptomDevolveCostIncrease = value;
		}
	}

	public override int transmissionDevolveCost
	{
		get
		{
			return diseaseData.transmissionDevolveCost;
		}
		set
		{
			diseaseData.transmissionDevolveCost = value;
		}
	}

	public override int transmissionDevolveCostIncrease
	{
		get
		{
			return diseaseData.transmissionDevolveCostIncrease;
		}
		set
		{
			diseaseData.transmissionDevolveCostIncrease = value;
		}
	}

	public override int abilityDevolveCost
	{
		get
		{
			return diseaseData.abilityDevolveCost;
		}
		set
		{
			diseaseData.abilityDevolveCost = value;
		}
	}

	public override int abilityDevolveCostIncrease
	{
		get
		{
			return diseaseData.abilityDevolveCostIncrease;
		}
		set
		{
			diseaseData.abilityDevolveCostIncrease = value;
		}
	}

	public override bool cureFlag
	{
		get
		{
			return diseaseData.cureFlag;
		}
		set
		{
			diseaseData.cureFlag = value;
		}
	}

	public override bool cureFlagOverride
	{
		get
		{
			return diseaseData.cureFlagOverride;
		}
		set
		{
			diseaseData.cureFlagOverride = value;
		}
	}

	public override bool diseaseNoticed
	{
		get
		{
			return diseaseData.diseaseNoticed;
		}
		set
		{
			diseaseData.diseaseNoticed = value;
		}
	}

	public override float wealthy
	{
		get
		{
			return diseaseData.wealthy;
		}
		set
		{
			diseaseData.wealthy = value;
		}
	}

	public override float poverty
	{
		get
		{
			return diseaseData.poverty;
		}
		set
		{
			diseaseData.poverty = value;
		}
	}

	public override float urban
	{
		get
		{
			return diseaseData.urban;
		}
		set
		{
			diseaseData.urban = value;
		}
	}

	public override float rural
	{
		get
		{
			return diseaseData.rural;
		}
		set
		{
			diseaseData.rural = value;
		}
	}

	public override float hot
	{
		get
		{
			return diseaseData.hot;
		}
		set
		{
			diseaseData.hot = value;
		}
	}

	public override float cold
	{
		get
		{
			return diseaseData.cold;
		}
		set
		{
			diseaseData.cold = value;
		}
	}

	public override float humid
	{
		get
		{
			return diseaseData.humid;
		}
		set
		{
			diseaseData.humid = value;
		}
	}

	public override float arid
	{
		get
		{
			return diseaseData.arid;
		}
		set
		{
			diseaseData.arid = value;
		}
	}

	public override float landTransmission
	{
		get
		{
			return diseaseData.landTransmission;
		}
		set
		{
			diseaseData.landTransmission = value;
		}
	}

	public override float seaTransmission
	{
		get
		{
			return diseaseData.seaTransmission;
		}
		set
		{
			diseaseData.seaTransmission = value;
		}
	}

	public override float airTransmission
	{
		get
		{
			return diseaseData.airTransmission;
		}
		set
		{
			diseaseData.airTransmission = value;
		}
	}

	public override float corpseTransmission
	{
		get
		{
			return diseaseData.corpseTransmission;
		}
		set
		{
			diseaseData.corpseTransmission = value;
		}
	}

	public override float mutation
	{
		get
		{
			return diseaseData.mutation;
		}
		set
		{
			diseaseData.mutation = value;
		}
	}

	public override float mutationCounter
	{
		get
		{
			return diseaseData.mutationCounter;
		}
		set
		{
			diseaseData.mutationCounter = value;
		}
	}

	public override float mutationTrigger
	{
		get
		{
			return diseaseData.mutationTrigger;
		}
		set
		{
			diseaseData.mutationTrigger = value;
		}
	}

	public override bool transmissionRandomMutations
	{
		get
		{
			return diseaseData.transmissionRandomMutations;
		}
		set
		{
			diseaseData.transmissionRandomMutations = value;
		}
	}

	public override bool abilityRandomMutations
	{
		get
		{
			return diseaseData.abilityRandomMutations;
		}
		set
		{
			diseaseData.abilityRandomMutations = value;
		}
	}

	public override bool mutatedThisTurn
	{
		get
		{
			return diseaseData.mutatedThisTurn;
		}
		set
		{
			diseaseData.mutatedThisTurn = value;
		}
	}

	public override float nexusMinInfect
	{
		get
		{
			return diseaseData.nexusMinInfect;
		}
		set
		{
			diseaseData.nexusMinInfect = value;
		}
	}

	public override float nexusBonusGene
	{
		get
		{
			return diseaseData.nexusBonusGene;
		}
		set
		{
			diseaseData.nexusBonusGene = value;
		}
	}

	public override float globalInfectiousnessTopMultipler
	{
		get
		{
			return diseaseData.globalInfectiousnessTopMultipler;
		}
		set
		{
			diseaseData.globalInfectiousnessTopMultipler = value;
		}
	}

	public override float globalInfectiousnessBottomValue
	{
		get
		{
			return diseaseData.globalInfectiousnessBottomValue;
		}
		set
		{
			diseaseData.globalInfectiousnessBottomValue = value;
		}
	}

	public override float globalSeverityTopMultipler
	{
		get
		{
			return diseaseData.globalSeverityTopMultipler;
		}
		set
		{
			diseaseData.globalSeverityTopMultipler = value;
		}
	}

	public override float globalSeverityBottomValue
	{
		get
		{
			return diseaseData.globalSeverityBottomValue;
		}
		set
		{
			diseaseData.globalSeverityBottomValue = value;
		}
	}

	public override float globalLethalityTopMultipler
	{
		get
		{
			return diseaseData.globalLethalityTopMultipler;
		}
		set
		{
			diseaseData.globalLethalityTopMultipler = value;
		}
	}

	public override float globalLethalityBottomValue
	{
		get
		{
			return diseaseData.globalLethalityBottomValue;
		}
		set
		{
			diseaseData.globalLethalityBottomValue = value;
		}
	}

	public override float cureRequirementBaseMultipler
	{
		get
		{
			return diseaseData.cureRequirementBaseMultipler;
		}
		set
		{
			diseaseData.cureRequirementBaseMultipler = value;
		}
	}

	public override float infectedPointsPotChange
	{
		get
		{
			return diseaseData.infectedPointsPotChange;
		}
		set
		{
			diseaseData.infectedPointsPotChange = value;
		}
	}

	public override int difficulty
	{
		get
		{
			return diseaseData.difficulty;
		}
		set
		{
			diseaseData.difficulty = value;
		}
	}

	public override float difficultyVariable
	{
		get
		{
			return diseaseData.difficultyVariable;
		}
		set
		{
			diseaseData.difficultyVariable = value;
		}
	}

	public override bool zday
	{
		get
		{
			return diseaseData.zday;
		}
		set
		{
			diseaseData.zday = value;
		}
	}

	public override bool zdayDone
	{
		get
		{
			return diseaseData.zdayDone;
		}
		set
		{
			diseaseData.zdayDone = value;
		}
	}

	public override bool firstFortSelected
	{
		get
		{
			return diseaseData.firstFortSelected;
		}
		set
		{
			diseaseData.firstFortSelected = value;
		}
	}

	public override int zdayCounter
	{
		get
		{
			return diseaseData.zdayCounter;
		}
		set
		{
			diseaseData.zdayCounter = value;
		}
	}

	public override int zombieDecreaseTurnCount
	{
		get
		{
			return diseaseData.zombieDecreaseTurnCount;
		}
		set
		{
			diseaseData.zombieDecreaseTurnCount = value;
		}
	}

	public override int zdayLength
	{
		get
		{
			return diseaseData.zdayLength;
		}
		set
		{
			diseaseData.zdayLength = value;
		}
	}

	public override int daysUntilMinifortPlaneSpawn
	{
		get
		{
			return diseaseData.daysUntilMinifortPlaneSpawn;
		}
		set
		{
			diseaseData.daysUntilMinifortPlaneSpawn = value;
		}
	}

	public override int fortSelectionDay
	{
		get
		{
			return diseaseData.fortSelectionDay;
		}
		set
		{
			diseaseData.fortSelectionDay = value;
		}
	}

	public override int numAliveForts
	{
		get
		{
			return diseaseData.numAliveForts;
		}
		set
		{
			diseaseData.numAliveForts = value;
		}
	}

	public override float zdayDead
	{
		get
		{
			return diseaseData.zdayDead;
		}
		set
		{
			diseaseData.zdayDead = value;
		}
	}

	public override float zdayInfected
	{
		get
		{
			return diseaseData.zdayInfected;
		}
		set
		{
			diseaseData.zdayInfected = value;
		}
	}

	public override float zombieConversionMod
	{
		get
		{
			return diseaseData.zombieConversionMod;
		}
		set
		{
			diseaseData.zombieConversionMod = value;
		}
	}

	public override float zombieCombatStrength
	{
		get
		{
			return diseaseData.zombieCombatStrength;
		}
		set
		{
			diseaseData.zombieCombatStrength = value;
		}
	}

	public override float humanCombatStrength
	{
		get
		{
			return diseaseData.humanCombatStrength;
		}
		set
		{
			diseaseData.humanCombatStrength = value;
		}
	}

	public override float zombieDecay
	{
		get
		{
			return diseaseData.zombieDecay;
		}
		set
		{
			diseaseData.zombieDecay = value;
		}
	}

	public override float zombieInfect
	{
		get
		{
			return diseaseData.zombieInfect;
		}
		set
		{
			diseaseData.zombieInfect = value;
		}
	}

	public override float zombieDecayTechMultiplier
	{
		get
		{
			return diseaseData.zombieDecayTechMultiplier;
		}
		set
		{
			diseaseData.zombieDecayTechMultiplier = value;
		}
	}

	public override float globalZombieDecayMultiplier
	{
		get
		{
			return diseaseData.globalZombieDecayMultiplier;
		}
		set
		{
			diseaseData.globalZombieDecayMultiplier = value;
		}
	}

	public override float hiZombifiedPopulation
	{
		get
		{
			return diseaseData.hiZombifiedPopulation;
		}
		set
		{
			diseaseData.hiZombifiedPopulation = value;
		}
	}

	public override float fortDifficultyModifier
	{
		get
		{
			return diseaseData.fortDifficultyModifier;
		}
		set
		{
			diseaseData.fortDifficultyModifier = value;
		}
	}

	public override float globalDecayChance
	{
		get
		{
			return diseaseData.globalDecayChance;
		}
		set
		{
			diseaseData.globalDecayChance = value;
		}
	}

	public override float globalBattleVictoryCount
	{
		get
		{
			return diseaseData.globalBattleVictoryCount;
		}
		set
		{
			diseaseData.globalBattleVictoryCount = value;
		}
	}

	public override bool hotDecayFlag
	{
		get
		{
			return diseaseData.hotDecayFlag;
		}
		set
		{
			diseaseData.hotDecayFlag = value;
		}
	}

	public override int _ep2
	{
		get
		{
			return diseaseData._ep2;
		}
		set
		{
			diseaseData._ep2 = value;
		}
	}

	public override float hordeSpeed
	{
		get
		{
			return diseaseData.hordeSpeed;
		}
		set
		{
			diseaseData.hordeSpeed = value;
		}
	}

	public override float hordeSize
	{
		get
		{
			return diseaseData.hordeSize;
		}
		set
		{
			diseaseData.hordeSize = value;
		}
	}

	public override float reanimateSize
	{
		get
		{
			return diseaseData.reanimateSize;
		}
		set
		{
			diseaseData.reanimateSize = value;
		}
	}

	public override float hordeWaterSpeed
	{
		get
		{
			return diseaseData.hordeWaterSpeed;
		}
		set
		{
			diseaseData.hordeWaterSpeed = value;
		}
	}

	public override float reanimateZombieCombatStrengthMod
	{
		get
		{
			return diseaseData.reanimateZombieCombatStrengthMod;
		}
		set
		{
			diseaseData.reanimateZombieCombatStrengthMod = value;
		}
	}

	public override float wimpFlag
	{
		get
		{
			return diseaseData.wimpFlag;
		}
		set
		{
			diseaseData.wimpFlag = value;
		}
	}

	public override int aaCostModifier
	{
		get
		{
			return diseaseData.aaCostModifier;
		}
		set
		{
			diseaseData.aaCostModifier = value;
		}
	}

	public override bool zombieWin
	{
		get
		{
			return diseaseData.zombieWin;
		}
		set
		{
			diseaseData.zombieWin = value;
		}
	}

	public override bool zombieLoss
	{
		get
		{
			return diseaseData.zombieLoss;
		}
		set
		{
			diseaseData.zombieLoss = value;
		}
	}

	public override bool isSpeedRun
	{
		get
		{
			return diseaseData.isSpeedRun;
		}
		set
		{
			diseaseData.isSpeedRun = value;
		}
	}

	public override bool showExtraPopups
	{
		get
		{
			return diseaseData.showExtraPopups;
		}
		set
		{
			diseaseData.showExtraPopups = value;
		}
	}

	public override float wormPlaneChance
	{
		get
		{
			return diseaseData.wormPlaneChance;
		}
		set
		{
			diseaseData.wormPlaneChance = value;
		}
	}

	public override int wormBubbleLastDay
	{
		get
		{
			return diseaseData.wormBubbleLastDay;
		}
		set
		{
			diseaseData.wormBubbleLastDay = value;
		}
	}

	public override int numWormBubblesWithoutTouch
	{
		get
		{
			return diseaseData.numWormBubblesWithoutTouch;
		}
		set
		{
			diseaseData.numWormBubblesWithoutTouch = value;
		}
	}

	public override int daysToGameWin
	{
		get
		{
			return diseaseData.daysToGameWin;
		}
		set
		{
			diseaseData.daysToGameWin = value;
		}
	}

	public override int wormBubbleHiddenStatus
	{
		get
		{
			return diseaseData.wormBubbleHiddenStatus;
		}
		set
		{
			diseaseData.wormBubbleHiddenStatus = value;
		}
	}

	public override long totalInfected
	{
		get
		{
			return diseaseData.totalInfected;
		}
		set
		{
			diseaseData.totalInfected = value;
		}
	}

	public override long totalControlledInfected
	{
		get
		{
			return diseaseData.totalControlledInfected;
		}
		set
		{
			diseaseData.totalControlledInfected = value;
		}
	}

	public override long totalDead
	{
		get
		{
			return diseaseData.totalDead;
		}
		set
		{
			diseaseData.totalDead = value;
		}
	}

	public override long totalKilled
	{
		get
		{
			return diseaseData.totalKilled;
		}
		set
		{
			diseaseData.totalKilled = value;
		}
	}

	public override long totalZombie
	{
		get
		{
			return diseaseData.totalZombie;
		}
		set
		{
			diseaseData.totalZombie = value;
		}
	}

	public override long totalHealthy
	{
		get
		{
			return diseaseData.totalHealthy;
		}
		set
		{
			diseaseData.totalHealthy = value;
		}
	}

	public override long totalUninfected
	{
		get
		{
			return diseaseData.totalUninfected;
		}
		set
		{
			diseaseData.totalUninfected = value;
		}
	}

	public override long infectedThisTurn
	{
		get
		{
			return diseaseData.infectedThisTurn;
		}
		set
		{
			diseaseData.infectedThisTurn = value;
		}
	}

	public override long deadThisTurn
	{
		get
		{
			return diseaseData.deadThisTurn;
		}
		set
		{
			diseaseData.deadThisTurn = value;
		}
	}

	public override long zombiesThisTurn
	{
		get
		{
			return diseaseData.zombiesThisTurn;
		}
		set
		{
			diseaseData.zombiesThisTurn = value;
		}
	}

	public override long infectedApesThisTurn
	{
		get
		{
			return diseaseData.infectedApesThisTurn;
		}
		set
		{
			diseaseData.infectedApesThisTurn = value;
		}
	}

	public override double averageInfected
	{
		get
		{
			return diseaseData.averageInfected;
		}
		set
		{
			diseaseData.averageInfected = value;
		}
	}

	public override double averageDead
	{
		get
		{
			return diseaseData.averageDead;
		}
		set
		{
			diseaseData.averageDead = value;
		}
	}

	public override float globalPriority
	{
		get
		{
			return diseaseData.globalPriority;
		}
		set
		{
			diseaseData.globalPriority = value;
		}
	}

	public override float globalAwareness
	{
		get
		{
			return diseaseData.globalAwareness;
		}
		set
		{
			diseaseData.globalAwareness = value;
		}
	}

	public override float cureResearchAllocationAverage
	{
		get
		{
			return diseaseData.cureResearchAllocationAverage;
		}
		set
		{
			diseaseData.cureResearchAllocationAverage = value;
		}
	}

	public override float publicOrderAverage
	{
		get
		{
			return diseaseData.publicOrderAverage;
		}
		set
		{
			diseaseData.publicOrderAverage = value;
		}
	}

	public override float bonusPriority
	{
		get
		{
			return diseaseData.bonusPriority;
		}
		set
		{
			diseaseData.bonusPriority = value;
		}
	}

	public override int priorityCounter
	{
		get
		{
			return diseaseData.priorityCounter;
		}
		set
		{
			diseaseData.priorityCounter = value;
		}
	}

	public override int recentEventCounter
	{
		get
		{
			return diseaseData.recentEventCounter;
		}
		set
		{
			diseaseData.recentEventCounter = value;
		}
	}

	public override float globalDeadPercent
	{
		get
		{
			return diseaseData.globalDeadPercent;
		}
		set
		{
			diseaseData.globalDeadPercent = value;
		}
	}

	public override float globalHealthyPercent
	{
		get
		{
			return diseaseData.globalHealthyPercent;
		}
		set
		{
			diseaseData.globalHealthyPercent = value;
		}
	}

	public override float globalUninfectedPercent
	{
		get
		{
			return diseaseData.globalUninfectedPercent;
		}
		set
		{
			diseaseData.globalUninfectedPercent = value;
		}
	}

	public override float globalKilledPercent
	{
		get
		{
			return diseaseData.globalKilledPercent;
		}
		set
		{
			diseaseData.globalKilledPercent = value;
		}
	}

	public override float globalDeadPriority
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public override float researchFocusPriority
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public override float researchFocusMod
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public override int infectedCountryCount
	{
		get
		{
			return diseaseData.infectedCountryCount;
		}
		set
		{
			diseaseData.infectedCountryCount = value;
		}
	}

	public override int uninfectedCountryCount
	{
		get
		{
			return diseaseData.uninfectedCountryCount;
		}
		set
		{
			diseaseData.uninfectedCountryCount = value;
		}
	}

	public override int lethalityDelayTurns
	{
		get
		{
			return diseaseData.lethalityDelayTurns;
		}
		set
		{
			diseaseData.lethalityDelayTurns = value;
		}
	}

	public override int turnsUntilGameEnd
	{
		get
		{
			return diseaseData.turnsUntilGameEnd;
		}
		set
		{
			diseaseData.turnsUntilGameEnd = value;
		}
	}

	public override int totalFlaskBroken
	{
		get
		{
			return diseaseData.totalFlaskBroken;
		}
		set
		{
			diseaseData.totalFlaskBroken = value;
		}
	}

	public override int totalFlaskResearched
	{
		get
		{
			return diseaseData.totalFlaskResearched;
		}
		set
		{
			diseaseData.totalFlaskResearched = value;
		}
	}

	public override int totalFlaskEmpty
	{
		get
		{
			return diseaseData.totalFlaskEmpty;
		}
		set
		{
			diseaseData.totalFlaskEmpty = value;
		}
	}

	public override EDiseaseType diseaseType
	{
		get
		{
			return diseaseData.diseaseType;
		}
		set
		{
			diseaseData.diseaseType = value;
		}
	}

	public override float zombieTechMummy
	{
		get
		{
			return diseaseData.zombieTechMummy;
		}
		set
		{
			diseaseData.zombieTechMummy = value;
		}
	}

	public override int _t2
	{
		get
		{
			return diseaseData._t2;
		}
		set
		{
			diseaseData._t2 = value;
		}
	}

	public override bool isScenario
	{
		get
		{
			return diseaseData.isScenario;
		}
		set
		{
			diseaseData.isScenario = value;
		}
	}

	public override int numCheats
	{
		get
		{
			return diseaseData.numCheats;
		}
		set
		{
			diseaseData.numCheats = value;
		}
	}

	public override int cheatFlags
	{
		get
		{
			return diseaseData.cheatFlags;
		}
		set
		{
			diseaseData.cheatFlags = value;
		}
	}

	public override int countryOrigin
	{
		get
		{
			return diseaseData.countryOrigin;
		}
		set
		{
			diseaseData.countryOrigin = value;
		}
	}

	public override float populationImmunity
	{
		get
		{
			return diseaseData.populationImmunity;
		}
		set
		{
			diseaseData.populationImmunity = value;
		}
	}

	public override float apeTotalHealthy
	{
		get
		{
			return diseaseData.apeTotalHealthy;
		}
		set
		{
			diseaseData.apeTotalHealthy = value;
		}
	}

	public override float apeTotalInfected
	{
		get
		{
			return diseaseData.apeTotalInfected;
		}
		set
		{
			diseaseData.apeTotalInfected = value;
		}
	}

	public override float apeTotalDead
	{
		get
		{
			return diseaseData.apeTotalDead;
		}
		set
		{
			diseaseData.apeTotalDead = value;
		}
	}

	public override float apeTotalAliveGlobal
	{
		get
		{
			return diseaseData.apeTotalAliveGlobal;
		}
		set
		{
			diseaseData.apeTotalAliveGlobal = value;
		}
	}

	public override float apeTotalHealthyPercent
	{
		get
		{
			return diseaseData.apeTotalHealthyPercent;
		}
		set
		{
			diseaseData.apeTotalHealthyPercent = value;
		}
	}

	public override float apeTotalInfectedPercent
	{
		get
		{
			return diseaseData.apeTotalInfectedPercent;
		}
		set
		{
			diseaseData.apeTotalInfectedPercent = value;
		}
	}

	public override float apeTotalDeadPercent
	{
		get
		{
			return diseaseData.apeTotalDeadPercent;
		}
		set
		{
			diseaseData.apeTotalDeadPercent = value;
		}
	}

	public override float apeXSpeciesInfectiousness
	{
		get
		{
			return diseaseData.apeXSpeciesInfectiousness;
		}
		set
		{
			diseaseData.apeXSpeciesInfectiousness = value;
		}
	}

	public override float apeInfectiousness
	{
		get
		{
			return diseaseData.apeInfectiousness;
		}
		set
		{
			diseaseData.apeInfectiousness = value;
		}
	}

	public override float apeRescueAbility
	{
		get
		{
			return diseaseData.apeRescueAbility;
		}
		set
		{
			diseaseData.apeRescueAbility = value;
		}
	}

	public override float apeStrength
	{
		get
		{
			return diseaseData.apeStrength;
		}
		set
		{
			diseaseData.apeStrength = value;
		}
	}

	public override float apeLethality
	{
		get
		{
			return diseaseData.apeLethality;
		}
		set
		{
			diseaseData.apeLethality = value;
		}
	}

	public override float apeIntelligence
	{
		get
		{
			return diseaseData.apeIntelligence;
		}
		set
		{
			diseaseData.apeIntelligence = value;
		}
	}

	public override float apeSurvival
	{
		get
		{
			return diseaseData.apeSurvival;
		}
		set
		{
			diseaseData.apeSurvival = value;
		}
	}

	public override float apeSpeed
	{
		get
		{
			return diseaseData.apeSpeed;
		}
		set
		{
			diseaseData.apeSpeed = value;
		}
	}

	public override float changeToHumanImmunity
	{
		get
		{
			return diseaseData.changeToHumanImmunity;
		}
		set
		{
			diseaseData.changeToHumanImmunity = value;
		}
	}

	public override long apeHordeStash
	{
		get
		{
			return diseaseData.apeHordeStash;
		}
		set
		{
			diseaseData.apeHordeStash = value;
		}
	}

	public override float apeHordeSpeed
	{
		get
		{
			return diseaseData.apeHordeSpeed;
		}
		set
		{
			diseaseData.apeHordeSpeed = value;
		}
	}

	public override int daysSinceGlobalDrone
	{
		get
		{
			return diseaseData.daysSinceGlobalDrone;
		}
		set
		{
			diseaseData.daysSinceGlobalDrone = value;
		}
	}

	public override float apePriorityLevelGlobal
	{
		get
		{
			return diseaseData.apePriorityLevelGlobal;
		}
		set
		{
			diseaseData.apePriorityLevelGlobal = value;
		}
	}

	public override float migrationCountryDistanceMax
	{
		get
		{
			return diseaseData.migrationCountryDistanceMax;
		}
		set
		{
			diseaseData.migrationCountryDistanceMax = value;
		}
	}

	public override float migrationDistanceWaterMod
	{
		get
		{
			return diseaseData.migrationDistanceWaterMod;
		}
		set
		{
			diseaseData.migrationDistanceWaterMod = value;
		}
	}

	public override float migrationDistanceLandMod
	{
		get
		{
			return diseaseData.migrationDistanceLandMod;
		}
		set
		{
			diseaseData.migrationDistanceLandMod = value;
		}
	}

	public override int apeNoticed
	{
		get
		{
			return diseaseData.apeNoticed;
		}
		set
		{
			diseaseData.apeNoticed = value;
		}
	}

	public override int intelligentApeNoticed
	{
		get
		{
			return diseaseData.intelligentApeNoticed;
		}
		set
		{
			diseaseData.intelligentApeNoticed = value;
		}
	}

	public override int apeTotalLabs
	{
		get
		{
			return diseaseData.apeTotalLabs;
		}
		set
		{
			diseaseData.apeTotalLabs = value;
		}
	}

	public override int apeMaxLabs
	{
		get
		{
			return diseaseData.apeMaxLabs;
		}
		set
		{
			diseaseData.apeMaxLabs = value;
		}
	}

	public override int apeTotalColonies
	{
		get
		{
			return diseaseData.apeTotalColonies;
		}
		set
		{
			diseaseData.apeTotalColonies = value;
		}
	}

	public override int apeMaxColonies
	{
		get
		{
			return diseaseData.apeMaxColonies;
		}
		set
		{
			diseaseData.apeMaxColonies = value;
		}
	}

	public override int apeDaysSinceLastColonyBubble
	{
		get
		{
			return diseaseData.apeDaysSinceLastColonyBubble;
		}
		set
		{
			diseaseData.apeDaysSinceLastColonyBubble = value;
		}
	}

	public override int apeColonyChance
	{
		get
		{
			return diseaseData.apeColonyChance;
		}
		set
		{
			diseaseData.apeColonyChance = value;
		}
	}

	public override int apeNumCreateColonyAAUsed
	{
		get
		{
			return diseaseData.apeNumCreateColonyAAUsed;
		}
		set
		{
			diseaseData.apeNumCreateColonyAAUsed = value;
		}
	}

	public override float labBaseResearch
	{
		get
		{
			return diseaseData.labBaseResearch;
		}
		set
		{
			diseaseData.labBaseResearch = value;
		}
	}

	public override int labCounter
	{
		get
		{
			return diseaseData.labCounter;
		}
		set
		{
			diseaseData.labCounter = value;
		}
	}

	public override int labSpawnThreshold
	{
		get
		{
			return diseaseData.labSpawnThreshold;
		}
		set
		{
			diseaseData.labSpawnThreshold = value;
		}
	}

	public override float apeBonusPriorityGlobal
	{
		get
		{
			return diseaseData.apeBonusPriorityGlobal;
		}
		set
		{
			diseaseData.apeBonusPriorityGlobal = value;
		}
	}

	public override int labDayCounter
	{
		get
		{
			return diseaseData.labDayCounter;
		}
		set
		{
			diseaseData.labDayCounter = value;
		}
	}

	public override int apeTotalDestroyedLabs
	{
		get
		{
			return diseaseData.apeTotalDestroyedLabs;
		}
		set
		{
			diseaseData.apeTotalDestroyedLabs = value;
		}
	}

	public override int apeEscapeFlag
	{
		get
		{
			return diseaseData.apeEscapeFlag;
		}
		set
		{
			diseaseData.apeEscapeFlag = value;
		}
	}

	public override int genSysWorking
	{
		get
		{
			return diseaseData.genSysWorking;
		}
		set
		{
			diseaseData.genSysWorking = value;
		}
	}

	public override int simianNarrativePath
	{
		get
		{
			return diseaseData.simianNarrativePath;
		}
		set
		{
			diseaseData.simianNarrativePath = value;
		}
	}

	public override float colonyDNABoost
	{
		get
		{
			return diseaseData.colonyDNABoost;
		}
		set
		{
			diseaseData.colonyDNABoost = value;
		}
	}

	public override float colonyInfectionBoost
	{
		get
		{
			return diseaseData.colonyInfectionBoost;
		}
		set
		{
			diseaseData.colonyInfectionBoost = value;
		}
	}

	public override int droneAttackFlag
	{
		get
		{
			return diseaseData.droneAttackFlag;
		}
		set
		{
			diseaseData.droneAttackFlag = value;
		}
	}

	public override int apeHumanResponse
	{
		get
		{
			return diseaseData.apeHumanResponse;
		}
		set
		{
			diseaseData.apeHumanResponse = value;
		}
	}

	public override int apeColonyBonusPoints
	{
		get
		{
			return diseaseData.apeColonyBonusPoints;
		}
		set
		{
			diseaseData.apeColonyBonusPoints = value;
		}
	}

	public override int apeSlowDeathFlag
	{
		get
		{
			return diseaseData.apeSlowDeathFlag;
		}
		set
		{
			diseaseData.apeSlowDeathFlag = value;
		}
	}

	public override int apeInfectiousnessBonusFlag
	{
		get
		{
			return diseaseData.apeInfectiousnessBonusFlag;
		}
		set
		{
			diseaseData.apeInfectiousnessBonusFlag = value;
		}
	}

	public override int labDestroyDnaFlag
	{
		get
		{
			return diseaseData.labDestroyDnaFlag;
		}
		set
		{
			diseaseData.labDestroyDnaFlag = value;
		}
	}

	public override int reducedLabResearchFlag
	{
		get
		{
			return diseaseData.reducedLabResearchFlag;
		}
		set
		{
			diseaseData.reducedLabResearchFlag = value;
		}
	}

	public override int droneThreshold
	{
		get
		{
			return diseaseData.droneThreshold;
		}
		set
		{
			diseaseData.droneThreshold = value;
		}
	}

	public override long apeTotalPopulation
	{
		get
		{
			return diseaseData.apeTotalPopulation;
		}
		set
		{
			diseaseData.apeTotalPopulation = value;
		}
	}

	public override int noIdeaFlag
	{
		get
		{
			return diseaseData.noIdeaFlag;
		}
		set
		{
			diseaseData.noIdeaFlag = value;
		}
	}

	public override float sporeCounter
	{
		get
		{
			return diseaseData.sporeCounter;
		}
		set
		{
			diseaseData.sporeCounter = value;
		}
	}

	public override float decayPercentReduction
	{
		get
		{
			return diseaseData.decayPercentReduction;
		}
		set
		{
			diseaseData.decayPercentReduction = value;
		}
	}

	public override float geneCompressionCounter
	{
		get
		{
			return diseaseData.geneCompressionCounter;
		}
		set
		{
			diseaseData.geneCompressionCounter = value;
		}
	}

	public override float nucleicAcidFlag
	{
		get
		{
			return diseaseData.nucleicAcidFlag;
		}
		set
		{
			diseaseData.nucleicAcidFlag = value;
		}
	}

	public override float replicationOverloadFlag
	{
		get
		{
			return diseaseData.replicationOverloadFlag;
		}
		set
		{
			diseaseData.replicationOverloadFlag = value;
		}
	}

	public override float interceptorOverloadFlag
	{
		get
		{
			return diseaseData.interceptorOverloadFlag;
		}
		set
		{
			diseaseData.interceptorOverloadFlag = value;
		}
	}

	public override float apeIntelligenceFlag
	{
		get
		{
			return diseaseData.apeIntelligenceFlag;
		}
		set
		{
			diseaseData.apeIntelligenceFlag = value;
		}
	}

	public override float recomputePathsFlag
	{
		get
		{
			return diseaseData.recomputePathsFlag;
		}
		set
		{
			diseaseData.recomputePathsFlag = value;
		}
	}

	public override int transcendenceFlag
	{
		get
		{
			return diseaseData.transcendenceFlag;
		}
		set
		{
			diseaseData.transcendenceFlag = value;
		}
	}

	public override int trojanInfectiousness
	{
		get
		{
			return diseaseData.trojanInfectiousness;
		}
		set
		{
			diseaseData.trojanInfectiousness = value;
		}
	}

	public override int trojanLethality
	{
		get
		{
			return diseaseData.trojanLethality;
		}
		set
		{
			diseaseData.trojanLethality = value;
		}
	}

	public override int trojanPublicOrder
	{
		get
		{
			return diseaseData.trojanPublicOrder;
		}
		set
		{
			diseaseData.trojanPublicOrder = value;
		}
	}

	public override int trojanDna
	{
		get
		{
			return diseaseData.trojanDna;
		}
		set
		{
			diseaseData.trojanDna = value;
		}
	}

	public override int trojanInfected
	{
		get
		{
			return diseaseData.trojanInfected;
		}
		set
		{
			diseaseData.trojanInfected = value;
		}
	}

	public override int migrationCounter
	{
		get
		{
			return diseaseData.migrationCounter;
		}
		set
		{
			diseaseData.migrationCounter = value;
		}
	}

	public override bool isVampire
	{
		get
		{
			return diseaseData.isVampire;
		}
		set
		{
			diseaseData.isVampire = value;
		}
	}

	public override bool vday
	{
		get
		{
			return diseaseData.vday;
		}
		set
		{
			diseaseData.vday = value;
		}
	}

	public override bool vdayDone
	{
		get
		{
			return diseaseData.vdayDone;
		}
		set
		{
			diseaseData.vdayDone = value;
		}
	}

	public override bool shadowDay
	{
		get
		{
			return diseaseData.shadowDay;
		}
		set
		{
			diseaseData.shadowDay = value;
		}
	}

	public override int vampireBonus
	{
		get
		{
			return diseaseData.vampireBonus;
		}
		set
		{
			diseaseData.vampireBonus = value;
		}
	}

	public override bool shadowDayDone
	{
		get
		{
			return diseaseData.shadowDayDone;
		}
		set
		{
			diseaseData.shadowDayDone = value;
		}
	}

	public override int shadowDayCounter
	{
		get
		{
			return diseaseData.shadowDayCounter;
		}
		set
		{
			diseaseData.shadowDayCounter = value;
		}
	}

	public override int vdayCounter
	{
		get
		{
			return diseaseData.vdayCounter;
		}
		set
		{
			diseaseData.vdayCounter = value;
		}
	}

	public override int shadowDayLength
	{
		get
		{
			return diseaseData.shadowDayLength;
		}
		set
		{
			diseaseData.shadowDayLength = value;
		}
	}

	public override int vdayLength
	{
		get
		{
			return diseaseData.vdayLength;
		}
		set
		{
			diseaseData.vdayLength = value;
		}
	}

	public override int vampireInfectionBoost
	{
		get
		{
			return diseaseData.vampireInfectionBoost;
		}
		set
		{
			diseaseData.vampireInfectionBoost = value;
		}
	}

	public override float castleHealingMod
	{
		get
		{
			return diseaseData.castleHealingMod;
		}
		set
		{
			diseaseData.castleHealingMod = value;
		}
	}

	public override float castleColdClimateResearchMod
	{
		get
		{
			return diseaseData.castleColdClimateResearchMod;
		}
		set
		{
			diseaseData.castleColdClimateResearchMod = value;
		}
	}

	public override int vampireStealthMod
	{
		get
		{
			return diseaseData.vampireStealthMod;
		}
		set
		{
			diseaseData.vampireStealthMod = value;
		}
	}

	public override float vampireConversionMod
	{
		get
		{
			return diseaseData.vampireConversionMod;
		}
		set
		{
			diseaseData.vampireConversionMod = value;
		}
	}

	public override bool shadowPlagueActive
	{
		get
		{
			return diseaseData.shadowPlagueActive;
		}
		set
		{
			diseaseData.shadowPlagueActive = value;
		}
	}

	public override float castleWealthyResearchMod
	{
		get
		{
			return diseaseData.castleWealthyResearchMod;
		}
		set
		{
			diseaseData.castleWealthyResearchMod = value;
		}
	}

	public override float massHypnosisCost
	{
		get
		{
			return diseaseData.massHypnosisCost;
		}
		set
		{
			diseaseData.massHypnosisCost = value;
		}
	}

	public override float vampireHypnosisImpact
	{
		get
		{
			return diseaseData.vampireHypnosisImpact;
		}
		set
		{
			diseaseData.vampireHypnosisImpact = value;
		}
	}

	public override int numCastleBubblesWithoutTouch
	{
		get
		{
			return diseaseData.numCastleBubblesWithoutTouch;
		}
		set
		{
			diseaseData.numCastleBubblesWithoutTouch = value;
		}
	}

	public override int castleDnaCounter
	{
		get
		{
			return diseaseData.castleDnaCounter;
		}
		set
		{
			diseaseData.castleDnaCounter = value;
		}
	}

	public override float castleReturnSpeed
	{
		get
		{
			return diseaseData.castleReturnSpeed;
		}
		set
		{
			diseaseData.castleReturnSpeed = value;
		}
	}

	public override float castleColdResearch
	{
		get
		{
			return diseaseData.castleColdResearch;
		}
		set
		{
			diseaseData.castleColdResearch = value;
		}
	}

	public override float castleHotResearch
	{
		get
		{
			return diseaseData.castleHotResearch;
		}
		set
		{
			diseaseData.castleHotResearch = value;
		}
	}

	public override float castleWealthyResearch
	{
		get
		{
			return diseaseData.castleWealthyResearch;
		}
		set
		{
			diseaseData.castleWealthyResearch = value;
		}
	}

	public override float castleHeatClimateResearchMod
	{
		get
		{
			return diseaseData.castleHeatClimateResearchMod;
		}
		set
		{
			diseaseData.castleHeatClimateResearchMod = value;
		}
	}

	public override float vcomAlert
	{
		get
		{
			return diseaseData.vcomAlert;
		}
		set
		{
			diseaseData.vcomAlert = value;
		}
	}

	public override int pulseCastles
	{
		get
		{
			return diseaseData.pulseCastles;
		}
		set
		{
			diseaseData.pulseCastles = value;
		}
	}

	public override float vampireActivity
	{
		get
		{
			return diseaseData.vampireActivity;
		}
		set
		{
			diseaseData.vampireActivity = value;
		}
	}

	public override int vampireLabLastspawn
	{
		get
		{
			return diseaseData.vampireLabLastspawn;
		}
		set
		{
			diseaseData.vampireLabLastspawn = value;
		}
	}

	public override long vampireConversionPot
	{
		get
		{
			return diseaseData.vampireConversionPot;
		}
		set
		{
			diseaseData.vampireConversionPot = value;
		}
	}

	public override long vampireConversionPotTrigger
	{
		get
		{
			return diseaseData.vampireConversionPotTrigger;
		}
		set
		{
			diseaseData.vampireConversionPotTrigger = value;
		}
	}

	public override int purityEnabledFlag
	{
		get
		{
			return diseaseData.purityEnabledFlag;
		}
		set
		{
			diseaseData.purityEnabledFlag = value;
		}
	}

	public override int vampLabWorking
	{
		get
		{
			return diseaseData.vampLabWorking;
		}
		set
		{
			diseaseData.vampLabWorking = value;
		}
	}

	public override int vampLabsDestroyed
	{
		get
		{
			return diseaseData.vampLabsDestroyed;
		}
		set
		{
			diseaseData.vampLabsDestroyed = value;
		}
	}

	public override int vampLabsCurrent
	{
		get
		{
			return diseaseData.vampLabsCurrent;
		}
		set
		{
			diseaseData.vampLabsCurrent = value;
		}
	}

	public override float globalVampireActivityBonus
	{
		get
		{
			return diseaseData.globalVampireActivityBonus;
		}
		set
		{
			diseaseData.globalVampireActivityBonus = value;
		}
	}

	public override int vampireNarrativeStory
	{
		get
		{
			return diseaseData.vampireNarrativeStory;
		}
		set
		{
			diseaseData.vampireNarrativeStory = value;
		}
	}

	public override int vampHealthIncrease
	{
		get
		{
			return diseaseData.vampHealthIncrease;
		}
		set
		{
			diseaseData.vampHealthIncrease = value;
		}
	}

	public override int vampLabFortDnaBonus
	{
		get
		{
			return diseaseData.vampLabFortDnaBonus;
		}
		set
		{
			diseaseData.vampLabFortDnaBonus = value;
		}
	}

	public override int vampRageCostZero
	{
		get
		{
			return diseaseData.vampRageCostZero;
		}
		set
		{
			diseaseData.vampRageCostZero = value;
		}
	}

	public override int vampBloodRageCasulatiesIncreased
	{
		get
		{
			return diseaseData.vampBloodRageCasulatiesIncreased;
		}
		set
		{
			diseaseData.vampBloodRageCasulatiesIncreased = value;
		}
	}

	public override int vampBloodRageBonusDna
	{
		get
		{
			return diseaseData.vampBloodRageBonusDna;
		}
		set
		{
			diseaseData.vampBloodRageBonusDna = value;
		}
	}

	public override int vampBatRangeBonus
	{
		get
		{
			return diseaseData.vampBatRangeBonus;
		}
		set
		{
			diseaseData.vampBatRangeBonus = value;
		}
	}

	public override int vampFlightCostsZero
	{
		get
		{
			return diseaseData.vampFlightCostsZero;
		}
		set
		{
			diseaseData.vampFlightCostsZero = value;
		}
	}

	public override int vampMoreHealthFasterFlight
	{
		get
		{
			return diseaseData.vampMoreHealthFasterFlight;
		}
		set
		{
			diseaseData.vampMoreHealthFasterFlight = value;
		}
	}

	public override int vampFlyFasterLoseHealth
	{
		get
		{
			return diseaseData.vampFlyFasterLoseHealth;
		}
		set
		{
			diseaseData.vampFlyFasterLoseHealth = value;
		}
	}

	public override int vampAutomaticBloodRage
	{
		get
		{
			return diseaseData.vampAutomaticBloodRage;
		}
		set
		{
			diseaseData.vampAutomaticBloodRage = value;
		}
	}

	public override int vampHealingBonus
	{
		get
		{
			return diseaseData.vampHealingBonus;
		}
		set
		{
			diseaseData.vampHealingBonus = value;
		}
	}

	public override int vampLairDefenseBonus
	{
		get
		{
			return diseaseData.vampLairDefenseBonus;
		}
		set
		{
			diseaseData.vampLairDefenseBonus = value;
		}
	}

	public override int vampActivityLairCountryBonus
	{
		get
		{
			return diseaseData.vampActivityLairCountryBonus;
		}
		set
		{
			diseaseData.vampActivityLairCountryBonus = value;
		}
	}

	public override int vampLairDnaQuicker
	{
		get
		{
			return diseaseData.vampLairDnaQuicker;
		}
		set
		{
			diseaseData.vampLairDnaQuicker = value;
		}
	}

	public override int castleNumber
	{
		get
		{
			return diseaseData.castleNumber;
		}
		set
		{
			diseaseData.castleNumber = value;
		}
	}

	public override int fortDestroyedNumber
	{
		get
		{
			return diseaseData.fortDestroyedNumber;
		}
		set
		{
			diseaseData.fortDestroyedNumber = value;
		}
	}

	public override int numberOfFortsCreated
	{
		get
		{
			return diseaseData.numberOfFortsCreated;
		}
		set
		{
			diseaseData.numberOfFortsCreated = value;
		}
	}

	public override float fortDamageBonus
	{
		get
		{
			return diseaseData.fortDamageBonus;
		}
		set
		{
			diseaseData.fortDamageBonus = value;
		}
	}

	public override float fortCureBonus
	{
		get
		{
			return diseaseData.fortCureBonus;
		}
		set
		{
			diseaseData.fortCureBonus = value;
		}
	}

	public override float numberOfFortsToSpawn
	{
		get
		{
			return diseaseData.numberOfFortsToSpawn;
		}
		set
		{
			diseaseData.numberOfFortsToSpawn = value;
		}
	}

	public override int maxVampLabs
	{
		get
		{
			return diseaseData.maxVampLabs;
		}
		set
		{
			diseaseData.maxVampLabs = value;
		}
	}

	public override float vampHealSacrificeMod
	{
		get
		{
			return diseaseData.vampHealSacrificeMod;
		}
		set
		{
			diseaseData.vampHealSacrificeMod = value;
		}
	}

	public override int lairDroneAttackTimer
	{
		get
		{
			return diseaseData.lairDroneAttackTimer;
		}
		set
		{
			diseaseData.lairDroneAttackTimer = value;
		}
	}

	public override float lairDroneAttackDuration
	{
		get
		{
			return diseaseData.lairDroneAttackDuration;
		}
		set
		{
			diseaseData.lairDroneAttackDuration = value;
		}
	}

	public override int templarDestroyed
	{
		get
		{
			return diseaseData.templarDestroyed;
		}
		set
		{
			diseaseData.templarDestroyed = value;
		}
	}

	public override long vampireHordeStash
	{
		get
		{
			return diseaseData.vampireHordeStash;
		}
		set
		{
			diseaseData.vampireHordeStash = value;
		}
	}

	public override bool vampireWin
	{
		get
		{
			return diseaseData.vampireWin;
		}
		set
		{
			diseaseData.vampireWin = value;
		}
	}

	public override bool vampireLoss
	{
		get
		{
			return diseaseData.vampireLoss;
		}
		set
		{
			diseaseData.vampireLoss = value;
		}
	}

	public override int brexitExecute
	{
		get
		{
			return diseaseData.brexitExecute;
		}
		set
		{
			diseaseData.brexitExecute = value;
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
			diseaseData.isScenario = !string.IsNullOrEmpty(_scenario);
		}
	}

	public override Country nexus
	{
		set
		{
			base.nexus = value;
			if (value == null)
			{
				diseaseData.nexusCountryNumber = -1;
			}
			else
			{
				diseaseData.nexusCountryNumber = value.countryNumber;
			}
		}
	}

	public override Country superCureCountry
	{
		set
		{
			base.superCureCountry = value;
			if (value == null)
			{
				diseaseData.superCureCountryNumber = -1;
			}
			else
			{
				diseaseData.superCureCountryNumber = value.countryNumber;
			}
		}
	}

	public SPDisease()
	{
		diseaseData = new SPDiseaseData();
		diseaseData.cureRequirementBase = 25000000f;
		diseaseData.cureBaseMultiplier = 1f;
		diseaseData.geneticDriftMax = 1f;
		diseaseData.nexusMinInfect = 8f;
		diseaseData.nexusBonusGene = 5f;
		diseaseData.globalInfectiousnessTopMultipler = 0.1f;
		diseaseData.globalInfectiousnessBottomValue = 1f;
		diseaseData.globalSeverityTopMultipler = 0.1f;
		diseaseData.globalSeverityBottomValue = 1f;
		diseaseData.globalLethalityTopMultipler = 0.05f;
		diseaseData.globalLethalityBottomValue = 0.4f;
		diseaseData.cureRequirementBaseMultipler = 1.45f;
		diseaseData.infectedPointsPotChange = 5f;
		diseaseData.symptomCostIncrease = true;
		diseaseData.abilityCostIncrease = true;
		diseaseData.transmissionCostIncrease = true;
		diseaseData.zdayDead = 1E-07f;
		diseaseData.zombieConversionMod = 0.69f;
		diseaseData.zombieDecay = 0.003f;
		diseaseData.zombieInfect = 0.001f;
		diseaseData.zombieDecayTechMultiplier = 1f;
		diseaseData.globalZombieDecayMultiplier = 1f;
		diseaseData.hordeSpeed = 3.5f;
		diseaseData.hordeSize = 7f;
		diseaseData.reanimateSize = 0.035f;
		diseaseData.hordeWaterSpeed = 0.25f;
		diseaseData.turnsUntilGameEnd = 100;
		diseaseData.lethalityDelayTurns = -1;
		diseaseData.mutationTrigger = 60f;
		diseaseData.daysUntilMinifortPlaneSpawn = int.MaxValue;
		diseaseData.daysToGameWin = int.MaxValue;
		diseaseData.showExtraPopups = true;
		diseaseData.numCheats = 0;
		diseaseData.cheatFlags = 0;
		diseaseData.countryOrigin = 0;
		diseaseData.apeXSpeciesInfectiousness = 0f;
		diseaseData.apeInfectiousness = 0f;
		diseaseData.apeRescueAbility = 1f;
		diseaseData.apeMaxLabs = 3;
		diseaseData.apeMaxColonies = 2;
		diseaseData.apeDaysSinceLastColonyBubble = 0;
		diseaseData.apeColonyChance = 0;
		diseaseData.labBaseResearch = 25000f;
		diseaseData.migrationDistanceLandMod = 1f;
		diseaseData.migrationDistanceWaterMod = 1f;
		diseaseData.migrationCountryDistanceMax = 0f;
		diseaseData.apeHordeSpeed = 2f;
		diseaseData.apeStrength = 1f;
		diseaseData.droneThreshold = 350;
		diseaseData.noIdeaFlag = 0;
		diseaseData.sporeCounter = 0f;
		diseaseData.decayPercentReduction = 0f;
		diseaseData.geneCompressionCounter = 0f;
		diseaseData.nucleicAcidFlag = 0f;
		diseaseData.replicationOverloadFlag = 0f;
		diseaseData.interceptorOverloadFlag = 0f;
		diseaseData.apeIntelligenceFlag = 0f;
		diseaseData.recomputePathsFlag = 0f;
		diseaseData.transcendenceFlag = 0;
		accumulatedInfections = 0f;
		accumulatedCures = 0f;
		accumulatedZombies = 0f;
		accumulatedIntelligentApes = 0f;
		bubblesPopped = 0f;
		nukeRussia = false;
		nukeChina = false;
		vday = false;
		vdayDone = false;
		shadowDay = false;
		vampireBonus = 0;
		shadowDayDone = false;
		shadowDayCounter = 0;
		vdayCounter = 0;
		shadowDayLength = 0;
		vdayLength = 0;
		vampLabWorking = 0;
		vampireInfectionBoost = 0;
		castleHealingMod = 0f;
		vampireConversionPot = 0L;
		vampireConversionPotTrigger = 500000000L;
		castleColdClimateResearchMod = 0f;
		vampireStealthMod = 0;
		vampireConversionMod = 1f;
		shadowPlagueActive = false;
		castleWealthyResearchMod = 0f;
		massHypnosisCost = 500f;
		vampireHypnosisImpact = 50f;
		numCastleBubblesWithoutTouch = 0;
		castleDnaCounter = 0;
		castleReturnSpeed = 0f;
		castleColdResearch = 0f;
		castleHotResearch = 0f;
		castleWealthyResearch = 0f;
		castleHeatClimateResearchMod = 0f;
		vcomAlert = 0f;
		vampireActivity = 0f;
		castleNumber = 0;
		fortDamageBonus = 0f;
		fortCureBonus = 0f;
		fortDestroyedNumber = 0;
		vampireLabLastspawn = 34;
		purityEnabledFlag = 0;
		vampLabsDestroyed = 0;
		vampLabsCurrent = 0;
		maxVampLabs = 0;
		numberOfFortsToSpawn = 0f;
		vampHealSacrificeMod = 0f;
		globalVampireActivityBonus = 0f;
		lairDroneAttackTimer = 0;
		lairDroneAttackDuration = 8f;
		templarDestroyed = 0;
		numberOfFortsCreated = 0;
		vampireNarrativeStory = 0;
		vampHealthIncrease = 0;
		vampLabFortDnaBonus = 0;
		vampRageCostZero = 0;
		vampBloodRageCasulatiesIncreased = 0;
		vampBloodRageBonusDna = 0;
		vampBatRangeBonus = 0;
		vampFlightCostsZero = 0;
		vampMoreHealthFasterFlight = 0;
		vampFlyFasterLoseHealth = 0;
		vampAutomaticBloodRage = 0;
		vampHealingBonus = 0;
		vampLairDefenseBonus = 0;
		vampActivityLairCountryBonus = 0;
		vampLairDnaQuicker = 0;
	}

	public static void TestLibrary()
	{
		SPDiseaseData sPDiseaseData = new SPDiseaseData();
		SPDiseaseData sPDiseaseData2 = new SPDiseaseData();
		sPDiseaseData2.superCureCountryNumber = (sPDiseaseData.superCureCountryNumber = 23);
		sPDiseaseData2.totalInfected = (sPDiseaseData.totalInfected = 10L);
		sPDiseaseData2.totalFlaskEmpty = (sPDiseaseData.totalFlaskEmpty = 3);
		sPDiseaseData2.infectedCountryCount = (sPDiseaseData.infectedCountryCount = 2);
		sPDiseaseData2.zombiesThisTurn = (sPDiseaseData.zombiesThisTurn = 17L);
		sPDiseaseData2.hordeWaterSpeed = (sPDiseaseData.hordeWaterSpeed = 5.5f);
		sPDiseaseData2.nexusMinInfect = (sPDiseaseData.nexusMinInfect = 7.3f);
		bool flag2 = (sPDiseaseData.nexusBonus = false);
		sPDiseaseData2.nexusBonus = flag2;
		sPDiseaseData2.totalControlledInfected = (sPDiseaseData.totalControlledInfected = 18L);
		sPDiseaseData2.diseaseType = (sPDiseaseData.diseaseType = EDiseaseType.PRION);
		sPDiseaseData2.numCheats = (sPDiseaseData.numCheats = 3);
		sPDiseaseData2.cheatFlags = (sPDiseaseData.cheatFlags = Disease.GetCheatFlag(ECheatType.IMMUNE) | Disease.GetCheatFlag(ECheatType.LUCKY_DIP) | Disease.GetCheatFlag(ECheatType.SHUFFLE));
		sPDiseaseData2.apeBonusPriorityGlobal = (sPDiseaseData.apeBonusPriorityGlobal = 14f);
		sPDiseaseData2.populationImmunity = (sPDiseaseData.populationImmunity = 0.1f);
		sPDiseaseData2.simianNarrativePath = (sPDiseaseData.simianNarrativePath = 3);
		sPDiseaseData2.recomputePathsFlag = (sPDiseaseData.recomputePathsFlag = 0f);
		sPDiseaseData2.vampireConversionPotTrigger = (sPDiseaseData.vampireConversionPotTrigger = 2356L);
		sPDiseaseData2.vampHealSacrificeMod = (sPDiseaseData.vampHealSacrificeMod = 3.4f);
		sPDiseaseData2.templarDestroyed = (sPDiseaseData.templarDestroyed = 43);
		sPDiseaseData2.brexitExecute = (sPDiseaseData.brexitExecute = 54);
		sPDiseaseData2.totalInfected += 57000L;
		sPDiseaseData2.totalFlaskEmpty += 666;
		sPDiseaseData2.infectedCountryCount += 777;
		sPDiseaseData2.zombiesThisTurn += 93L;
		sPDiseaseData2.hordeWaterSpeed += 0.34f;
		sPDiseaseData2.nexusMinInfect += 0.123f;
		sPDiseaseData2.nexusBonus = true;
		sPDiseaseData2.totalControlledInfected += 67L;
		sPDiseaseData2.diseaseType = EDiseaseType.NECROA;
		sPDiseaseData2.fortDifficultyModifier = 0.5f;
		sPDiseaseData2.isScenario = true;
		sPDiseaseData2.cheatFlags |= Disease.GetCheatFlag(ECheatType.TURBO);
		sPDiseaseData2.apeBonusPriorityGlobal += 50f;
		sPDiseaseData2.populationImmunity += 19f;
		sPDiseaseData2.simianNarrativePath += 2;
		sPDiseaseData2.recomputePathsFlag += 1f;
		sPDiseaseData2.superCureCountryNumber++;
		sPDiseaseData2.vampireConversionPotTrigger += 43L;
		sPDiseaseData2.vampHealSacrificeMod += 43.27f;
		sPDiseaseData2.templarDestroyed += 245;
		sPDiseaseData2.brexitExecute += 7;
		SPDiseaseExternal.DiseaseTest(sPDiseaseData);
		if (sPDiseaseData.totalInfected != sPDiseaseData2.totalInfected)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 0 FAIL: " + sPDiseaseData.totalInfected + " != " + sPDiseaseData2.totalInfected);
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 0 SUCCEED");
		}
		if (sPDiseaseData.totalFlaskEmpty != sPDiseaseData2.totalFlaskEmpty)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 1 FAIL: " + sPDiseaseData.totalFlaskEmpty + " != " + sPDiseaseData2.totalFlaskEmpty);
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 1 SUCCEED");
		}
		if (sPDiseaseData.infectedCountryCount != sPDiseaseData2.infectedCountryCount)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 2 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 2 SUCCEED");
		}
		if (sPDiseaseData.zombiesThisTurn != sPDiseaseData2.zombiesThisTurn)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 3 FAIL: " + sPDiseaseData.zombiesThisTurn + " != " + sPDiseaseData2.zombiesThisTurn);
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 3 SUCCEED");
		}
		if (sPDiseaseData.hordeWaterSpeed != sPDiseaseData2.hordeWaterSpeed)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 4 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 4 SUCCEED");
		}
		if (sPDiseaseData.nexusMinInfect != sPDiseaseData2.nexusMinInfect)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 5 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 5 SUCCEED");
		}
		if (sPDiseaseData.nexusBonus != sPDiseaseData2.nexusBonus)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 6 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 6 SUCCEED");
		}
		if (sPDiseaseData.totalControlledInfected != sPDiseaseData2.totalControlledInfected)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 7 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 7 SUCCEED");
		}
		if (sPDiseaseData.diseaseType != sPDiseaseData2.diseaseType)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 8 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 8 SUCCEED");
		}
		if (sPDiseaseData.fortDifficultyModifier != sPDiseaseData2.fortDifficultyModifier)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 9 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 9 SUCCEED");
		}
		if (sPDiseaseData.isScenario != sPDiseaseData2.isScenario)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 10 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 10 SUCCEED");
		}
		if (sPDiseaseData.cheatFlags != sPDiseaseData2.cheatFlags)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 11 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 11 SUCCEED");
		}
		if (sPDiseaseData.populationImmunity != sPDiseaseData2.populationImmunity)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 12 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 12 SUCCEED");
		}
		if (sPDiseaseData.apeBonusPriorityGlobal != sPDiseaseData2.apeBonusPriorityGlobal)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 13 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 13 SUCCEED");
		}
		if (sPDiseaseData.simianNarrativePath != sPDiseaseData2.simianNarrativePath)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 14 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 14 SUCCEED");
		}
		if (sPDiseaseData.superCureCountryNumber != sPDiseaseData2.superCureCountryNumber)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 15 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 15 SUCCEED");
		}
		if (sPDiseaseData.vampireConversionPotTrigger != sPDiseaseData2.vampireConversionPotTrigger)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 16 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 16 SUCCEED");
		}
		if (sPDiseaseData.vampHealSacrificeMod != sPDiseaseData2.vampHealSacrificeMod)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 17 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 17 SUCCEED");
		}
		if (sPDiseaseData.templarDestroyed != sPDiseaseData2.templarDestroyed)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 18 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 18 SUCCEED");
		}
		if (sPDiseaseData.brexitExecute != sPDiseaseData2.brexitExecute)
		{
			UnityEngine.Debug.LogWarning("DISEASE TEST 19 FAIL");
		}
		else
		{
			UnityEngine.Debug.Log("DISEASE TEST 19 SUCCEED");
		}
	}

	public override void Initialise()
	{
		SPDiseaseExternal.DiseaseInitialise(diseaseData);
		if (scenario == "christmas_spirit")
		{
			wormPlaneChance = 0f;
		}
		if (HasCheat(ECheatType.UNLIMITED))
		{
			evoPoints = 9999;
		}
		if (HasCheat(ECheatType.IMMUNE))
		{
			diseaseData.researchInefficiencyMultiplier += 1f;
		}
		if (HasCheat(ECheatType.SHUFFLE))
		{
			DataImporter.ShuffleTech(this);
		}
		if (HasCheat(ECheatType.LUCKY_DIP))
		{
			DataImporter.ApplyLuckyDip(this);
		}
		TutorialSystem.RegisterInterface(this);
		if (CGameManager.gameType == IGame.GameType.Tutorial)
		{
			evoPoints += 15;
		}
	}

	public override void GameUpdate()
	{
		if (diseaseType == EDiseaseType.VAMPIRE)
		{
			GameUpdate_Vampire();
			return;
		}
		diseaseData.mutatedThisTurn = false;
		World instance = World.instance;
		diseaseData.apeTotalPopulation = instance.apeTotalPopulation;
		if (diseaseData.evoPointsPrevTurn == evoPoints)
		{
			diseaseData.numTurnsWithoutEvoChange++;
		}
		diseaseData.evoPointsPrevTurn = evoPoints;
		if (diseaseData.numTurnsWithoutEvoChange >= 3)
		{
			diseaseData.numTurnsWithoutEvoChange = 0;
			diseaseData.evoBoost++;
		}
		if (infectedCountries.Count > 0 && instance.DiseaseTurn > 10 && diseaseData.numTurnsWithoutEvoChange > 0 && !diseaseData.dnaBubbleShowing)
		{
			bool flag = false;
			if (diseaseData.diseaseType == EDiseaseType.PARASITE && diseaseData.dnaPointsGained < 200)
			{
				flag = (float)ModelUtils.IntRand(1, 150) < (float)(10 + diseaseData.evoBoost) + diseaseData.cureCompletePercent * 10f;
			}
			else if (diseaseType == EDiseaseType.NEURAX)
			{
				if (instance.DiseaseTurn - diseaseData.wormBubbleLastDay > 25)
				{
					flag = (float)ModelUtils.IntRand(1, 100) < (float)(10 - diseaseData.numDNABubbles + diseaseData.evoBoost) + diseaseData.cureCompletePercent * 10f;
				}
			}
			else
			{
				int num = ModelUtils.IntRand(1, 100);
				flag = (float)num < (float)(10 - diseaseData.numDNABubbles + diseaseData.evoBoost) + diseaseData.cureCompletePercent * 10f;
			}
			if (flag)
			{
				diseaseData.numDNABubbles++;
				diseaseData.numDNABubblesWithoutTouch++;
				diseaseData.dnaBubbleShowing = true;
				instance.AddBonusIcon(new BonusIcon(this, infectedCountries[UnityEngine.Random.Range(0, infectedCountries.Count)], BonusIcon.EBonusIconType.DNA));
				if (CGameManager.gameType == IGame.GameType.Tutorial && TutorialSystem.IsModuleComplete("4B"))
				{
					TutorialSystem.CheckModule(() => true, "5A");
				}
			}
		}
		if (diseaseType == EDiseaseType.NEURAX)
		{
			CheckNeuraxBubble();
		}
		SPDiseaseExternal.DiseaseUpdate(diseaseData);
		if (diseaseData.diseaseType == EDiseaseType.SIMIAN_FLU)
		{
			if (instance.DiseaseTurn < 40 && diseaseData.totalInfected < 25 && (float)ModelUtils.IntRand(0, 100) < Mathf.Min(10f, Mathf.Max(2f, diseaseData.nexusMinInfect + 2f)))
			{
				nexus.TransferPopulation(1.0, Country.EPopulationType.HEALTHY_SUSCEPTIBLE, this, Country.EPopulationType.INFECTED, 0.0);
			}
		}
		else if (instance.DiseaseTurn < 40 && diseaseData.totalInfected < 25 && (float)ModelUtils.IntRand(0, 100) < Mathf.Min(10f, Mathf.Max(2f, diseaseData.nexusMinInfect + 2f)))
		{
			nexus.TransferPopulation(1.0, Country.EPopulationType.HEALTHY, this, Country.EPopulationType.INFECTED, 0.0);
		}
		long num2 = diseaseData.totalZombie;
		SPDiseaseExternal.DiseasePrepareTotals(diseaseData);
		infectedCountries = new List<Country>();
		apeLabCountries = new List<Country>();
		apeColonyCountries = new List<Country>();
		for (int i = 0; i < World.instance.countries.Count; i++)
		{
			Country country = World.instance.countries[i];
			LocalDisease localDisease = GetLocalDisease(country);
			SPDiseaseExternal.DiseaseCountryUpdate(diseaseData, ((SPCountry)country).mData, ((SPLocalDisease)localDisease).mData);
			if (localDisease.allInfected > 0)
			{
				infectedCountries.Add(country);
			}
			if (country.hasApeLab)
			{
				apeLabCountries.Add(country);
			}
			if (country.hasApeColony)
			{
				apeColonyCountries.Add(country);
			}
		}
		diseaseData.infectedCountryCount = infectedCountries.Count;
		diseaseData.uninfectedCountryCount = World.instance.countries.Count - diseaseData.infectedCountryCount;
		diseaseData.apeTotalLabs = apeLabCountries.Count + World.instance.trackedLabPlanes.Count;
		diseaseData.apeTotalColonies = apeColonyCountries.Count;
		diseaseData.totalZombie += diseaseData.apeHordeStash;
		if (num2 >= diseaseData.totalZombie)
		{
			diseaseData.zombieDecreaseTurnCount++;
		}
		else
		{
			diseaseData.zombieDecreaseTurnCount = 0;
		}
		SPDiseaseExternal.DiseasePostCountryUpdate(diseaseData, World.instance.countries.Count, World.instance.totalPopulation);
		diseaseData.hiZombifiedPopulation = 0f;
		for (int j = 0; j < World.instance.countries.Count; j++)
		{
			Country country2 = World.instance.countries[j];
			LocalDisease localDisease2 = GetLocalDisease(country2);
			localDisease2.GameUpdate();
			World.instance.CheckGovernmentActions(country2);
			diseaseData.hiZombifiedPopulation += localDisease2.H2Z + localDisease2.I2Z + localDisease2.D2Z;
		}
		SPDiseaseExternal.DiseasePostLocalUpdate(diseaseData, World.instance.totalPopulation);
		if (diseaseType == EDiseaseType.SIMIAN_FLU)
		{
			SimianFluUpdate();
		}
		else if (diseaseType == EDiseaseType.NECROA)
		{
			NecroaUpdate();
		}
		long num3 = diseaseData.infectedThisTurn;
		if (num3 < 0)
		{
			num3 = 0L;
		}
		diseaseData.averageInfected = (diseaseData.averageInfected * (double)(diseaseData.turnNumber - 1) + (double)num3) / (double)diseaseData.turnNumber;
		num3 = diseaseData.deadThisTurn;
		if (num3 < 0)
		{
			num3 = 0L;
		}
		diseaseData.averageDead = (diseaseData.averageDead * (double)(diseaseData.turnNumber - 1) + (double)num3) / (double)diseaseData.turnNumber;
		IPlayerInfo localPlayerInfo = CNetworkManager.network.LocalPlayerInfo;
		if (this == localPlayerInfo.disease)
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
		if (nukeRussia)
		{
			CountryView countryView = CInterfaceManager.instance.GetCountryView("russia");
			countryView.NukeStrikeEffect(countryView.transform.position, this == CNetworkManager.network.LocalPlayerInfo.disease);
			nukeRussia = false;
		}
		if (nukeChina)
		{
			CountryView countryView2 = CInterfaceManager.instance.GetCountryView("china");
			countryView2.NukeStrikeEffect(countryView2.transform.position, this == CNetworkManager.network.LocalPlayerInfo.disease);
			nukeChina = false;
		}
	}

	private void CheckNeuraxBubble()
	{
		int num = World.instance.DiseaseTurn - wormBubbleLastDay;
		if (!(ModelUtils.FloatRand(0f, 11f) < wormPlaneChance * (1.1f - globalDeadPercent) * (float)(num / 25)) || !(globalDeadPercent < 0.95f) || num <= 8 || cureFlag)
		{
			return;
		}
		List<Country> list = new List<Country>();
		for (int i = 0; i < infectedCountries.Count; i++)
		{
			LocalDisease localDisease = GetLocalDisease(infectedCountries[i]);
			if (localDisease.infectedPercent > 0.0337f && localDisease.deadPercent < 0.7483f)
			{
				list.Add(infectedCountries[i]);
			}
		}
		if (list.Count > 0)
		{
			numWormBubblesWithoutTouch++;
			wormBubbleLastDay = World.instance.DiseaseTurn;
			World.instance.AddNeuraxBubble(list[ModelUtils.IntRand(0, list.Count - 1)], this);
		}
	}

	private void NecroaUpdate()
	{
		if (diseaseData.zday && diseaseData.globalZombiePercent > 0f)
		{
			diseaseData.zdayDead *= 1.25f;
			diseaseData.zdayInfected += 0.005f;
			if (++diseaseData.zdayCounter > diseaseData.zdayLength)
			{
				diseaseData.zday = false;
				diseaseData.zdayDone = true;
				diseaseData.fortSelectionDay = diseaseData.zdayCounter + ModelUtils.IntRand(10, 30);
			}
		}
		else if (diseaseData.zdayDone)
		{
			if (diseaseData.globalHealthyPercent > diseaseData.globalInfectedPercent + diseaseData.globalDeadPercent + diseaseData.globalZombiePercent && evoPoints < 25 && diseaseData.zombieDecreaseTurnCount > 25)
			{
				diseaseData.globalZombieDecayMultiplier += diseaseData.globalZombieDecayMultiplier;
			}
			else if (diseaseData.hiZombifiedPopulation < 1f && evoPoints < 11 && diseaseData.zdayCounter > 100 && diseaseData.globalInfectedPercent < 0.001f)
			{
				diseaseData.globalZombieDecayMultiplier += 0.005f + 0.1f * diseaseData.globalZombieDecayMultiplier;
			}
			else
			{
				diseaseData.globalZombieDecayMultiplier = 1f;
			}
			if (ModelUtils.IntRand(0, (int)(14f + diseaseData.globalDecayChance)) < 1)
			{
				diseaseData.zombieDecayTechMultiplier += 0.01f;
			}
			if (diseaseData.zdayCounter++ == diseaseData.fortSelectionDay)
			{
				float num = 0f;
				List<Country> list = new List<Country>();
				for (int i = 0; i < World.instance.countries.Count; i++)
				{
					Country country = World.instance.countries[i];
					if (!country.HasFort() && !country.poverty && country.healthyPercent >= num && country.healthyPercent + country.infectedPercent > 0.25f)
					{
						if (country.healthyPercent > num)
						{
							num = country.healthyPercent;
							list.Clear();
						}
						list.Add(country);
					}
				}
				Country country2 = list[ModelUtils.IntRand(0, list.Count - 1)];
				country2.fortState = EFortState.FORT_ALIVE;
				UnityEngine.Debug.LogWarning("ZCOM SELECTED: " + country2.id);
				diseaseData.firstFortSelected = true;
				World.instance.AddFort(country2);
				diseaseData.daysUntilMinifortPlaneSpawn = ModelUtils.IntRand(12, 30);
			}
		}
		diseaseData.globalBattleVictoryCount = 0f;
		diseaseData.numAliveForts = 0;
		int count = World.instance.fortCountries.Count;
		if (count <= 0)
		{
			return;
		}
		for (int j = 0; j < count; j++)
		{
			Country country3 = World.instance.fortCountries[j];
			if (country3.fortState == EFortState.FORT_ALIVE && country3.healthyPopulation + country3.totalInfected < ModelUtils.IntRand(200, 7000) && country3.totalZombie > 100)
			{
				country3.fortState = EFortState.FORT_DESTROYED;
				country3.fortWasDestroyed = true;
			}
			if (country3.fortState == EFortState.FORT_ALIVE)
			{
				diseaseData.globalBattleVictoryCount += country3.battleVictoryCount;
				diseaseData.numAliveForts++;
			}
		}
		World.instance.UpdateDestroyedForts();
		diseaseData.globalBattleVictoryCount /= (float)count * diseaseData.fortDifficultyModifier;
		if (diseaseData.globalBattleVictoryCount >= 1f)
		{
			List<Country> list2 = new List<Country>();
			for (int k = 0; k < World.instance.countries.Count; k++)
			{
				Country country4 = World.instance.countries[k];
				if (country4.fortState == EFortState.FORT_NONE && country4.healthyPercent > 0.1f)
				{
					list2.Add(country4);
					list2.Add(country4);
					if (country4.hot)
					{
						list2.Add(country4);
					}
					if (country4.wealthy)
					{
						list2.Add(country4);
						list2.Add(country4);
					}
					if (country4.healthyPercent > 0.6f)
					{
						list2.Add(country4);
						list2.Add(country4);
					}
					if (country4.totalZombie < 1)
					{
						list2.Add(country4);
						list2.Add(country4);
					}
				}
			}
			if (list2.Count > 0)
			{
				Country country5 = list2[ModelUtils.IntRand(0, list2.Count - 1)];
				float num2 = 0f;
				Country country6 = null;
				for (int l = 0; l < World.instance.fortCountries.Count; l++)
				{
					Country country7 = World.instance.fortCountries[l];
					if (country7.fortState == EFortState.FORT_ALIVE && country7.battleVictoryCount > num2)
					{
						num2 = country7.battleVictoryCount;
						country6 = country7;
					}
				}
				UnityEngine.Debug.LogWarning("ZCOM NEW FORT: " + country5.id + " FROM: " + country6);
				if (country6 == null)
				{
					UnityEngine.Debug.Log("No source fort country available.");
				}
				else
				{
					bool flag = false;
					if (country5.totalInfected > 300 && (float)(country5.healthyPopulation / country5.totalInfected) < 0.4f)
					{
						flag = ModelUtils.IntRand(0, 100) < 10;
					}
					else if (country5.healthyPopulation < 1)
					{
						flag = true;
					}
					int number = ModelUtils.IntRand(10, 250);
					Vehicle vehicle = Vehicle.Create();
					vehicle.type = Vehicle.EVehicleType.Airplane;
					vehicle.subType = Vehicle.EVehicleSubType.Fort;
					if (flag)
					{
						vehicle.AddInfected(this, number);
					}
					vehicle.SetRoute(country6, country5);
					vehicle.actingDisease = this;
					country6.fortPlaneSpawned = true;
					World.instance.AddVehicle(vehicle);
					for (int m = 0; m < World.instance.countries.Count; m++)
					{
						World.instance.countries[m].battleVictoryCount = 0f;
					}
				}
			}
		}
		if (diseaseData.daysUntilMinifortPlaneSpawn-- != 0)
		{
			return;
		}
		List<Country> list3 = new List<Country>();
		for (int n = 0; n < World.instance.fortCountries.Count; n++)
		{
			Country country8 = World.instance.fortCountries[n];
			if (country8.fortState == EFortState.FORT_ALIVE)
			{
				list3.Add(country8);
			}
		}
		if (list3.Count < 2)
		{
			UnityEngine.Debug.Log("Not enough forts to spawn a minifort plane");
			diseaseData.daysUntilMinifortPlaneSpawn = 10;
			return;
		}
		Country country9 = list3[ModelUtils.IntRand(0, list3.Count - 1)];
		list3.Remove(country9);
		Country d = list3[ModelUtils.IntRand(0, list3.Count - 1)];
		Vehicle vehicle2 = Vehicle.Create();
		vehicle2.type = Vehicle.EVehicleType.Airplane;
		vehicle2.subType = Vehicle.EVehicleSubType.MiniFort;
		vehicle2.SetRoute(country9, d);
		vehicle2.actingDisease = this;
		World.instance.AddVehicle(vehicle2);
	}

	private void SimianFluUpdate()
	{
		diseaseData.daysSinceGlobalDrone++;
		diseaseData.apeDaysSinceLastColonyBubble++;
		diseaseData.apeTotalAliveGlobal = diseaseData.apeTotalHealthy + diseaseData.apeTotalInfected;
		if (diseaseData.changeToHumanImmunity > 0f)
		{
			for (int i = 0; i < World.instance.countries.Count; i++)
			{
				Country country = World.instance.countries[i];
				country.TransferPopulation((float)country.healthyPopulationImmune * diseaseData.changeToHumanImmunity, Country.EPopulationType.HEALTHY_IMMUNE, this, Country.EPopulationType.HEALTHY_SUSCEPTIBLE, 0.0);
			}
		}
		diseaseData.changeToHumanImmunity = 0f;
		int num = diseaseData.apeTotalDestroyedLabs + diseaseData.apeTotalLabs;
		diseaseData.labDayCounter++;
		if (diseaseData.genSysWorking > 1 && diseaseData.apeTotalLabs <= diseaseData.apeMaxLabs)
		{
			diseaseData.labCounter += (int)(diseaseData.globalPriority / 5f * (1.2f - diseaseData.globalDeadPercent) * Mathf.Max(0.1f, diseaseData.publicOrderAverage * 1.5f) * (2.2f - 2f * ((float)diseaseData.apeTotalLabs / ((float)diseaseData.apeMaxLabs + 1f))));
		}
		if (diseaseData.labCounter > diseaseData.labSpawnThreshold && (float)diseaseData.labDayCounter > (float)(29 + ModelUtils.IntRand(0, 5)) - diseaseData.difficultyVariable)
		{
			Country suitableApeLabCountry = GetSuitableApeLabCountry();
			if (suitableApeLabCountry != null)
			{
				suitableApeLabCountry.ChangeApeLabStateF(EApeLabState.APE_LAB_INACTIVE);
				num++;
				diseaseData.labSpawnThreshold = (int)Mathf.Max(70f - diseaseData.difficultyVariable * 3f, 15f * ModelUtils.FloatRand(0.7f, 1.2f) * (float)num * (float)num);
				diseaseData.labCounter = 0;
				diseaseData.labDayCounter = 0;
			}
		}
	}

	public override void OnBonusIconClicked(BonusIcon bonusIcon)
	{
		switch (bonusIcon.type)
		{
		case BonusIcon.EBonusIconType.CURE:
			numCureBubblesWithoutTouch = 0;
			if (!CGameManager.game.IsReplayActive)
			{
				if (blueBubbleBonusDNA)
				{
					int num3 = ModelUtils.IntRand(2, 5);
					evoPoints += num3;
					CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.EVO_POINTS, World.instance.DiseaseTurn, World.instance.eventTurn, this, num3);
				}
				World.instance.AddAchievement(EAchievement.A_BottleSmasher);
			}
			break;
		case BonusIcon.EBonusIconType.INFECT:
			if (!CGameManager.game.IsReplayActive)
			{
				float num4 = 1f;
				float b = Mathf.Round(ModelUtils.FloatRand(0.4f, 1f) * (((!(globalSeverity > 0f)) ? 0f : Mathf.Log(globalSeverity)) * num4) + num4);
				float num5 = Mathf.Max(num4, b);
				if (redBubbleMult > 0 && ModelUtils.IntRand(0, 12) < redBubbleMult)
				{
					num5 += 1f;
				}
				else if (redBubbleMult < 0 && ModelUtils.IntRand(0, 11) < -redBubbleMult)
				{
					num5 -= 1f;
				}
				int num6 = (int)Mathf.Max(num5, 1f);
				evoPoints += num6;
				CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.EVO_POINTS, World.instance.DiseaseTurn, World.instance.eventTurn, this, num6);
			}
			numInfectBubblesWithoutTouch = 0;
			break;
		case BonusIcon.EBonusIconType.DNA:
			dnaBubbleShowing = false;
			if (!CGameManager.game.IsReplayActive)
			{
				int num2 = ModelUtils.IntRand(1, 3);
				if (diseaseType == EDiseaseType.PARASITE)
				{
					num2 *= 2;
				}
				if (orangeBubbleMult > 0 && ModelUtils.IntRand(0, 7) < orangeBubbleMult)
				{
					num2++;
				}
				else if (orangeBubbleMult < 0 && ModelUtils.IntRand(0, 7) < orangeBubbleMult * -1)
				{
					num2--;
				}
				num2 = Mathf.Max(num2, 1);
				evoPoints += num2;
				dnaPointsGained += num2;
				CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.EVO_POINTS, World.instance.DiseaseTurn, World.instance.eventTurn, this, num2);
				CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.DNA_POINTS_GAINED, World.instance.DiseaseTurn, World.instance.eventTurn, this, num2);
			}
			evoBoost = 0;
			numDNABubblesWithoutTouch = 0;
			break;
		case BonusIcon.EBonusIconType.NEURAX:
			wormBubbleHiddenStatus += 2;
			numWormBubblesWithoutTouch = 0;
			break;
		case BonusIcon.EBonusIconType.CASTLE:
			if (!CGameManager.game.IsReplayActive)
			{
				LocalDisease localDisease2 = GetLocalDisease(bonusIcon.country);
				localDisease2.ClickCastleBubble(bonusIcon);
			}
			numCastleBubblesWithoutTouch--;
			break;
		case BonusIcon.EBonusIconType.DEATH:
			if (!CGameManager.game.IsReplayActive)
			{
				int num = ModelUtils.IntRand(1, 3);
				evoPoints += num;
				dnaPointsGained += num;
				CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.EVO_POINTS, World.instance.DiseaseTurn, World.instance.eventTurn, this, num);
				CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.DNA_POINTS_GAINED, World.instance.DiseaseTurn, World.instance.eventTurn, this, num);
			}
			break;
		case BonusIcon.EBonusIconType.APE_COLONY:
		{
			LocalDisease localDisease = GetLocalDisease(bonusIcon.country);
			localDisease.ClickApeColonyBubble(bonusIcon);
			break;
		}
		default:
			UnityEngine.Debug.Log("BONUS ICON CLICKED BUT NO IDEA WHAT TO DO: " + bonusIcon.type);
			break;
		}
	}

	public override LocalDisease CreateLocalDisease(Country country)
	{
		LocalDisease localDisease = new SPLocalDisease();
		localDisease.disease = this;
		localDisease.country = country;
		localDisease.diseaseID = id;
		localDisease.countryNumber = country.countryNumber;
		country.AddLocalDisease(localDisease);
		localDiseases.Add(localDisease);
		countryData[country] = localDisease;
		if (diseaseType == EDiseaseType.SIMIAN_FLU)
		{
			country.healthyPopulationImmune = (long)((float)country.originalPopulation * diseaseData.populationImmunity * ModelUtils.FloatRand(0.75f, 1.25f));
			country.healthyPopulationSusceptible = country.originalPopulation - country.healthyPopulationImmune;
			localDisease.apeHealthyPopulation = country.apeOriginalPopulation;
		}
		return localDisease;
	}

	public override int GetScore(bool won, bool scenario)
	{
		float num = diseaseData.globalSeverity * (float)(evoPoints * 2 + diseaseData.evoPointsSpent);
		float num2 = 1f;
		if (diseaseData.difficulty == 2)
		{
			num2 = 8f;
		}
		else if (diseaseData.difficulty == 1)
		{
			num2 = 4f;
		}
		else if (diseaseData.difficulty == 3)
		{
			num2 = 12f;
		}
		float num3 = 0f;
		if (diseaseData.cureRequirements > 0f)
		{
			num3 = diseaseData.globalCureResearch / diseaseData.cureRequirements;
		}
		float num4 = Mathf.Clamp(num3 * 100f, 0f, 100f);
		float num5 = 1f;
		switch (diseaseType)
		{
		case EDiseaseType.NECROA:
			num4 /= 5f;
			num5 = 1.4f;
			if (diseaseData.difficulty >= 2)
			{
				num2 = 10f;
			}
			break;
		case EDiseaseType.VIRUS:
		case EDiseaseType.FUNGUS:
		case EDiseaseType.PARASITE:
		case EDiseaseType.PRION:
		case EDiseaseType.NANO_VIRUS:
		case EDiseaseType.BIO_WEAPON:
			num5 = 0.9f;
			break;
		case EDiseaseType.NEURAX:
			num5 = 1.1f;
			break;
		}
		int num6 = Mathf.FloorToInt(Mathf.Log(diseaseData.turnNumber));
		int num7 = Mathf.FloorToInt(Mathf.Max(0f, num * num2 * num5 / (Mathf.Max(num4, 1f) / 2f * (float)num6)) + diseaseData.globalDeadPercent * 100f);
		if (diseaseType == EDiseaseType.SIMIAN_FLU)
		{
			num7 = (int)((float)num7 * (1.1f + 1f * diseaseData.apeTotalInfected / (float)diseaseData.apeTotalPopulation - 1f * diseaseData.apeTotalDead / (float)diseaseData.apeTotalPopulation / 2f));
		}
		num7 = (won ? (num7 * 10) : Mathf.FloorToInt(Mathf.Max(0f, Mathf.Log(num7) * 10f)));
		if (scenario)
		{
			num7 = (won ? Mathf.FloorToInt(Mathf.Max(0f, 10000000f / ((float)diseaseData.turnNumber / 2f) * ((1f - num3) / 3f + 1f) * World.instance.scenarioScoreMultiplier)) : 0);
		}
		return num7;
	}

	public override int GetEvolveCost(Technology technology)
	{
		int num = 0;
		if (technology.gridType == Technology.ETechType.transmission)
		{
			num = transmissionExtraCost;
		}
		else if (technology.gridType == Technology.ETechType.symptom)
		{
			num = symptomExtraCost;
		}
		else if (technology.gridType == Technology.ETechType.ability)
		{
			num = abilityExtraCost;
		}
		int cost = -technology.cost + num;
		return SPDiseaseExternal.GetGeneticDriftCost(diseaseData, cost);
	}

	public override int GetDeEvolveCost(Technology technology)
	{
		int num = 0;
		if (technology.gridType == Technology.ETechType.transmission)
		{
			num = transmissionDevolveCost;
		}
		else if (technology.gridType == Technology.ETechType.symptom)
		{
			num = symptomDevolveCost;
		}
		else if (technology.gridType == Technology.ETechType.ability)
		{
			num = abilityDevolveCost;
		}
		if (technology.devolveCostMultipler > 0f)
		{
			if (num < 0)
			{
				num = -num;
			}
			num = Mathf.FloorToInt((float)num * technology.devolveCostMultipler);
		}
		int evolveCost = GetEvolveCost(technology);
		if (num < -evolveCost)
		{
			num = -evolveCost;
		}
		return num;
	}

	public override bool CheckEvo()
	{
		bool flag = SPDiseaseExternal.CheckEvo(diseaseData);
		UnityEngine.Debug.Log("INFO: Check Evo: " + flag);
		return flag;
	}

	public override bool CheckTurn()
	{
		bool flag = SPDiseaseExternal.CheckTurn(diseaseData);
		UnityEngine.Debug.Log("INFO: Check Turn: " + flag);
		return flag;
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
	}

	public void OnTutorialSkip(AurochDigital.Tutorial.Module skippedModule)
	{
	}

	public void OnTutorialModeExit(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialSuspend(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialResume(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void GameUpdate_Vampire()
	{
		World instance = World.instance;
		diseaseData.mutatedThisTurn = false;
		if (droneAttackFlag > 0 && lairDroneAttackTimer-- <= 0 && recentEventCounter >= 5 && totalZombie >= 0)
		{
			LocalDisease localDisease = null;
			int num = 1;
			for (int i = 0; i < instance.countries.Count; i++)
			{
				LocalDisease localDisease2 = GetLocalDisease(instance.countries[i]);
				if (localDisease2.HasCastle)
				{
					if (ModelUtils.FloatRand(0f, 1f) < 1f / (float)num || localDisease == null)
					{
						localDisease = localDisease2;
					}
					num++;
				}
			}
			if (localDisease != null)
			{
				Country country = null;
				float num2 = -1f;
				for (int j = 0; j < instance.countries.Count; j++)
				{
					if (instance.countries[j].fortState == EFortState.FORT_ALIVE)
					{
						float num3 = Vector3.Distance(instance.countries[j].fortPosition.Value, localDisease.castlePosition.Value);
						if (country == null || num3 < num2)
						{
							country = instance.countries[j];
							num2 = num3;
						}
					}
				}
				if (country != null)
				{
					num2 *= 0.07042254f;
					float num4 = Mathf.Clamp(100f - num2 / 2.5f, 0f, 15f);
					float num5 = (float)(20 - difficulty) + num4 + (float)ModelUtils.IntRand(0, 3);
					if (vampLairDefenseBonus > 0)
					{
						num5 *= 1.25f;
					}
					Vehicle vehicle = Vehicle.Create();
					vehicle.type = Vehicle.EVehicleType.TargetingDrone;
					vehicle.subType = Vehicle.EVehicleSubType.TargetingDrone_Linear;
					vehicle.actingDisease = this;
					vehicle.SetTargetingPath(country, localDisease.country, country.fortPosition.Value, localDisease.castlePosition.Value, 30f, num5);
					country.localHCombatStrength -= 0.1f;
					World.instance.AddVehicle(vehicle);
				}
			}
			lairDroneAttackTimer = (int)(Mathf.Max(15f, 190f - (vampireActivity + difficultyVariable)) + (float)ModelUtils.IntRand(0, 20) + (float)(fortDestroyedNumber * 3) * fortDifficultyModifier);
		}
		if (diseaseData.evoPointsPrevTurn == evoPoints)
		{
			diseaseData.numTurnsWithoutEvoChange++;
		}
		diseaseData.evoPointsPrevTurn = evoPoints;
		if (diseaseData.numTurnsWithoutEvoChange >= 3)
		{
			diseaseData.numTurnsWithoutEvoChange = 0;
			diseaseData.evoBoost++;
		}
		if (infectedCountries.Count > 0 && instance.DiseaseTurn > 10 && diseaseData.numTurnsWithoutEvoChange > 0 && !diseaseData.dnaBubbleShowing && vday)
		{
			bool flag = false;
			int num6 = ModelUtils.IntRand(1, 100);
			if ((float)num6 < (float)(10 - diseaseData.numDNABubbles + diseaseData.evoBoost) + diseaseData.cureCompletePercent * 10f)
			{
				diseaseData.numDNABubbles++;
				diseaseData.numDNABubblesWithoutTouch++;
				diseaseData.dnaBubbleShowing = true;
				instance.AddBonusIcon(new BonusIcon(this, infectedCountries[ModelUtils.IntRand(0, infectedCountries.Count - 1)], BonusIcon.EBonusIconType.DNA));
				if (CGameManager.gameType == IGame.GameType.Tutorial && TutorialSystem.IsModuleComplete("4B"))
				{
					TutorialSystem.CheckModule(() => true, "5A");
				}
			}
		}
		SPDiseaseExternal.DiseaseUpdate_Vampire(diseaseData);
		float num7 = vampLabsCurrent + vampLabsDestroyed;
		if (recentEventCounter > 6 && num7 < (float)maxVampLabs && vampLabWorking > 0 && --vampireLabLastspawn <= 0 + ModelUtils.IntRand(0, 5 + Mathf.FloorToInt(globalPriority / 4f)))
		{
			Country suitableVampireResearchLabCountry = GetSuitableVampireResearchLabCountry();
			if (suitableVampireResearchLabCountry != null)
			{
				UnityEngine.Debug.Log("Vampire lab spawned in: " + suitableVampireResearchLabCountry.id);
				suitableVampireResearchLabCountry.ChangeApeLabStateF(EApeLabState.APE_LAB_INACTIVE);
			}
			vampireLabLastspawn = (int)((float)(20 + vampLabsDestroyed) + (num7 - (float)maxVampLabs) * 2f + (float)ModelUtils.IntRand(0, 35 + vampLabsCurrent + vampLabsCurrent));
		}
		long num8 = diseaseData.totalZombie;
		SPDiseaseExternal.DiseasePrepareTotals_Vampire(diseaseData);
		infectedCountries = new List<Country>();
		apeLabCountries = new List<Country>();
		for (int k = 0; k < World.instance.countries.Count; k++)
		{
			Country country2 = World.instance.countries[k];
			LocalDisease localDisease3 = GetLocalDisease(country2);
			SPDiseaseExternal.DiseaseCountryUpdate_Vampire(diseaseData, ((SPCountry)country2).mData, ((SPLocalDisease)localDisease3).mData);
			if (localDisease3.allInfected > 0)
			{
				infectedCountries.Add(country2);
			}
			if (country2.hasApeLab)
			{
				apeLabCountries.Add(country2);
			}
		}
		diseaseData.infectedCountryCount = infectedCountries.Count;
		diseaseData.uninfectedCountryCount = World.instance.countries.Count - diseaseData.infectedCountryCount;
		diseaseData.apeTotalLabs = apeLabCountries.Count + World.instance.trackedLabPlanes.Count;
		diseaseData.apeTotalColonies = apeColonyCountries.Count;
		if (num8 >= diseaseData.totalZombie)
		{
			diseaseData.zombieDecreaseTurnCount++;
		}
		else
		{
			diseaseData.zombieDecreaseTurnCount = 0;
		}
		SPDiseaseExternal.DiseasePostCountryUpdate_Vampire(diseaseData, World.instance.countries.Count, World.instance.totalPopulation);
		diseaseData.hiZombifiedPopulation = 0f;
		for (int l = 0; l < World.instance.countries.Count; l++)
		{
			Country country3 = World.instance.countries[l];
			LocalDisease localDisease4 = GetLocalDisease(country3);
			localDisease4.GameUpdate();
			World.instance.CheckGovernmentActions(country3);
			diseaseData.hiZombifiedPopulation += localDisease4.H2Z + localDisease4.I2Z + localDisease4.D2Z;
		}
		SPDiseaseExternal.DiseasePostLocalUpdate_Vampire(diseaseData, World.instance.totalPopulation);
		if (vday)
		{
			if (++vdayCounter > vdayLength && vdayDone)
			{
				vday = false;
				vcomAlert = 1f;
				fortSelectionDay = vdayCounter + ModelUtils.IntRand(30, 50) - difficulty * 3;
			}
		}
		else if (vcomAlert > 0f && vdayCounter++ >= fortSelectionDay && numberOfFortsToSpawn > 0f && recentEventCounter > 6)
		{
			int num9 = (int)numberOfFortsToSpawn;
			UnityEngine.Debug.LogWarning("VCOM SPAWNING FORTS! " + num9);
			List<Country> list = new List<Country>();
			List<float> list2 = new List<float>();
			float num10 = 0f;
			for (int m = 0; m < World.instance.countries.Count; m++)
			{
				Country country4 = World.instance.countries[m];
				if (country4.fortState == EFortState.FORT_NONE && ((!shadowDayDone) ? (country4.healthyPercent + country4.infectedPercent) : country4.healthyPercent) > 0.001f)
				{
					LocalDisease localDisease5 = GetLocalDisease(country4);
					int num11 = (int)(country4.apeLabStatus + 1);
					int num12 = 5;
					float num13 = Mathf.Pow(num12, 2f) - Mathf.Pow(num11, 2f);
					num13 *= Mathf.Max(country4.healthyPercent * 1f, 0.02f);
					num13 *= 1f - localDisease5.deadPercent;
					if (localDisease5.zombiePopulation > 0)
					{
						num13 *= 0.01f;
					}
					if (country4.healthyPercent < 0.01f)
					{
						num13 *= 0.04f;
					}
					if (country4.poverty)
					{
						num13 *= 0.5f;
					}
					if (localDisease5.HasCastle)
					{
						num13 *= 0.1f;
					}
					num13 *= 0.42526346f;
					list.Add(country4);
					list2.Add(num13);
					num10 += num13;
				}
			}
			bool flag2 = false;
			UnityEngine.Debug.LogWarning("VCOM SPAWNING FORTS! " + num9 + " suitable: " + list.Count);
			while (num9-- > 0 && list.Count > 0)
			{
				float num14 = ModelUtils.FloatRand(0f, num10);
				int num15 = -1;
				while (num14 > 0f && num15 < list2.Count - 1)
				{
					num15++;
					num14 -= list2[num15];
				}
				if (num15 < 0)
				{
					num15 = 0;
				}
				Country country5 = list[num15];
				list.RemoveAt(num15);
				num10 -= list2[num15];
				list2.RemoveAt(num15);
				if (country5.apeLabStatus == EApeLabState.APE_LAB_ACTIVE || country5.apeLabStatus == EApeLabState.APE_LAB_INACTIVE)
				{
					country5.ChangeApeLabState = EApeLabState.APE_LAB_NONE;
				}
				country5.fortState = EFortState.FORT_ALIVE;
				LocalDisease localDisease6 = GetLocalDisease(country5);
				localDisease6.fortHealthMax = 100f;
				if (difficulty < 1)
				{
					localDisease6.fortHealthMax *= 0.75f;
				}
				else if (difficulty < 2)
				{
					localDisease6.fortHealthMax *= 0.9f;
				}
				localDisease6.fortHealth = localDisease6.fortHealthMax;
				numberOfFortsCreated++;
				World.instance.AddFort(country5);
				UnityEngine.Debug.Log("Fort country selected: " + country5.name);
				foreach (Country neighbour in country5.neighbours)
				{
					int num16 = list.IndexOf(neighbour);
					if (num16 >= 0)
					{
						List<float> list3;
						List<float> list4 = (list3 = list2);
						int index;
						int index2 = (index = num16);
						float num17 = list3[index];
						list4[index2] = num17 * 0.5f;
					}
				}
				flag2 = true;
			}
			if (flag2)
			{
			}
			daysUntilMinifortPlaneSpawn = ModelUtils.IntRand(12, 30);
			numberOfFortsToSpawn = 0f;
		}
		if (shadowDay && ++shadowDayCounter > shadowDayLength)
		{
			shadowDay = false;
			shadowDayDone = true;
		}
		fortDamageBonus += 0.008f + (float)difficulty * 0.007f;
		if (infectedCountries.Count > 42 - difficulty && vcomAlert < 1f)
		{
			globalVampireActivityBonus += 0.1f;
		}
		if (infectedCountries.Count > 48 - difficulty && vcomAlert < 1f)
		{
			globalVampireActivityBonus += 0.4f;
		}
		globalBattleVictoryCount = 0f;
		if (World.instance.fortCountries.Count > 0)
		{
			numAliveForts = 0;
			for (int n = 0; n < World.instance.fortCountries.Count; n++)
			{
				Country country6 = World.instance.fortCountries[n];
				bool flag3 = false;
				LocalDisease localDisease7 = GetLocalDisease(country6);
				if (country6.fortState == EFortState.FORT_ALIVE && localDisease7.fortHealth <= 0f)
				{
					country6.fortState = EFortState.FORT_DESTROYED;
					country6.fortWasDestroyed = true;
					localDisease7.consumeFlag = 0;
					localDisease7.fortHealth = 0f;
					fortDamageBonus += 1.5f + (float)difficulty + (float)((difficulty > 1) ? fortDestroyedNumber : 0);
					if (difficulty > 2)
					{
						fortDamageBonus += totalZombie - 1;
					}
					fortDestroyedNumber++;
					localDisease7.localVampireActivity += 50f;
					int num18 = ModelUtils.IntRand(3, 6) + 3 - difficulty;
					if (difficulty < 1)
					{
						num18 += 4;
					}
					if (vampLabFortDnaBonus > 0)
					{
						num18 += ModelUtils.IntRand(1, 2);
					}
					evoPoints += num18;
					if (difficulty < 1)
					{
						globalCureResearch *= 0.7f;
					}
					else if (difficulty < 2)
					{
						globalCureResearch *= 0.75f;
					}
					else if (difficulty < 3)
					{
						globalCureResearch *= 0.83f;
					}
					else
					{
						globalCureResearch *= 0.84f;
					}
					flag3 = true;
					SpawnFortEscapePlanes(country6, ModelUtils.IntRand(3, Mathf.Max(5, 9 - fortDestroyedNumber)));
				}
				else if (country6.fortState == EFortState.FORT_ALIVE && (((shadowDay || shadowDayDone) && ((country6.healthyPercent < 0.0001f && ModelUtils.IntRand(0, 20) < 1) || country6.healthyPopulation <= 0)) || (country6.healthyPercent + localDisease7.infectedPercent < 0.0001f && ModelUtils.IntRand(0, 20) < 1) || country6.healthyPopulation + localDisease7.infectedPopulation <= 0))
				{
					country6.fortState = EFortState.FORT_DESTROYED;
					country6.fortWasDestroyed = true;
					localDisease7.fortHealth = 0f;
					localDisease7.consumeFlag = 0;
					fortDamageBonus += 1f + difficultyVariable * 0.5f;
					fortDestroyedNumber++;
					globalCureResearch *= 0.88f;
					int num19 = ModelUtils.IntRand(2, 4) + 3 - difficulty;
					if (difficulty < 1)
					{
						num19 += 4;
					}
					if (vampLabFortDnaBonus > 0)
					{
						num19 += ModelUtils.IntRand(1, 2);
					}
					evoPoints += num19;
					SpawnFortEscapePlanes(country6, ModelUtils.IntRand(2, 3));
					flag3 = true;
				}
				if (flag3 && isVampire)
				{
					List<Vampire> list5 = GetVampires(country6);
					for (int num20 = 0; num20 < list5.Count; num20++)
					{
						Vampire vampire = list5[num20];
						if (vampire.vampireHealth / vampire.vampireHealthMax < 0.05f)
						{
							World.instance.AddAchievement(EAchievement.A_luckofthedevil);
						}
					}
					for (int num21 = 0; num21 < World.instance.countries.Count; num21++)
					{
						Country country7 = World.instance.countries[num21];
						if (country7.fortState == EFortState.FORT_ALIVE)
						{
							LocalDisease localDisease8 = GetLocalDisease(country7);
							float num22 = localDisease8.fortHealth / localDisease8.fortHealthMax;
							localDisease8.fortHealthMax += 10f + difficultyVariable + (float)(totalZombie * 2);
							localDisease8.fortHealth = localDisease8.fortHealthMax * num22;
							if (numberOfFortsCreated - fortDestroyedNumber <= 1)
							{
								localDisease8.fortHealthMax += 10f + difficultyVariable * 2f + (float)(3 * totalZombie);
								localDisease8.fortHealth = localDisease8.fortHealthMax * num22;
								fortDamageBonus += 1f + difficultyVariable;
							}
						}
					}
				}
				if (country6.fortState == EFortState.FORT_ALIVE)
				{
					globalBattleVictoryCount += country6.battleVictoryCount;
					numAliveForts++;
				}
			}
			globalBattleVictoryCount /= (float)World.instance.fortCountries.Count * fortDifficultyModifier;
		}
		World.instance.UpdateDestroyedForts();
		if (World.instance.fortCountries.Count > 0 && globalBattleVictoryCount >= 2f)
		{
			List<Country> list6 = new List<Country>();
			for (int num23 = 0; num23 < World.instance.countries.Count; num23++)
			{
				Country country8 = World.instance.countries[num23];
				LocalDisease localDisease9 = GetLocalDisease(country8);
				if (country8.fortState == EFortState.FORT_NONE && country8.healthyPercent > 0.5f && localDisease9.zombiePopulation < 1)
				{
					list6.Add(country8);
					list6.Add(country8);
					if (country8.hot)
					{
						list6.Add(country8);
					}
					if (country8.wealthy)
					{
						list6.Add(country8);
						list6.Add(country8);
					}
					if (country8.healthyPercent > 0.6f)
					{
						list6.Add(country8);
						list6.Add(country8);
					}
					if (country8.infectedPercent < 0.2f)
					{
						list6.Add(country8);
						list6.Add(country8);
					}
				}
			}
			if (list6.Count > 0)
			{
				Country country9 = list6[ModelUtils.IntRand(0, list6.Count - 1)];
				float num24 = 0f;
				Country country10 = null;
				for (int num25 = 0; num25 < World.instance.fortCountries.Count; num25++)
				{
					Country country11 = World.instance.fortCountries[num25];
					if (!country11.fortWasDestroyed && country11.battleVictoryCount > num24)
					{
						num24 = country11.battleVictoryCount;
						country10 = country11;
					}
				}
				if (country10 == null)
				{
					UnityEngine.Debug.Log("Would spawn a fort plane but no source fort countries available.");
				}
				else
				{
					bool flag4 = false;
					LocalDisease localDisease10 = GetLocalDisease(country9);
					if (localDisease10.infectedPopulation > 300 && (float)(country9.healthyPopulation / localDisease10.infectedPopulation) < 0.4f)
					{
						flag4 = ModelUtils.IntRand(0, 100) < 10;
					}
					else if (country9.healthyPopulation < 1)
					{
						flag4 = true;
					}
					int number = ModelUtils.IntRand(10, 250);
					Vehicle vehicle2 = Vehicle.Create();
					vehicle2.type = Vehicle.EVehicleType.Airplane;
					vehicle2.subType = Vehicle.EVehicleSubType.Fort;
					if (flag4)
					{
						vehicle2.AddInfected(this, number);
					}
					vehicle2.SetRoute(country10, country9);
					vehicle2.actingDisease = this;
					country10.fortPlaneSpawned = true;
					World.instance.AddVehicle(vehicle2);
					for (int num26 = 0; num26 < World.instance.countries.Count; num26++)
					{
						World.instance.countries[num26].battleVictoryCount = 0f;
					}
				}
			}
		}
		if (World.instance.fortCountries.Count > 1 && daysUntilMinifortPlaneSpawn-- == 0)
		{
			List<Country> list7 = new List<Country>();
			for (int num27 = 0; num27 < World.instance.fortCountries.Count; num27++)
			{
				Country country12 = World.instance.fortCountries[num27];
				if (!country12.fortWasDestroyed)
				{
					list7.Add(country12);
				}
			}
			if (list7.Count < 2)
			{
				UnityEngine.Debug.Log("Would spawn a fort mini plane but no source or target fort countries available.");
				daysUntilMinifortPlaneSpawn = 10;
			}
			else
			{
				Country country13 = list7[ModelUtils.IntRand(0, list7.Count - 1)];
				list7.Remove(country13);
				Country d = list7[ModelUtils.IntRand(0, list7.Count - 1)];
				Vehicle vehicle3 = Vehicle.Create();
				vehicle3.type = Vehicle.EVehicleType.Airplane;
				vehicle3.subType = Vehicle.EVehicleSubType.MiniFort;
				vehicle3.SetRoute(country13, d);
				vehicle3.actingDisease = this;
				World.instance.AddVehicle(vehicle3);
			}
		}
		long num28 = diseaseData.infectedThisTurn;
		if (num28 < 0)
		{
			num28 = 0L;
		}
		diseaseData.averageInfected = (diseaseData.averageInfected * (double)(diseaseData.turnNumber - 1) + (double)num28) / (double)diseaseData.turnNumber;
		num28 = diseaseData.deadThisTurn;
		if (num28 < 0)
		{
			num28 = 0L;
		}
		diseaseData.averageDead = (diseaseData.averageDead * (double)(diseaseData.turnNumber - 1) + (double)num28) / (double)diseaseData.turnNumber;
		IPlayerInfo localPlayerInfo = CNetworkManager.network.LocalPlayerInfo;
		if (this == localPlayerInfo.disease)
		{
			if (infectedThisTurn >= 0)
			{
				accumulatedInfections += infectedThisTurn;
			}
			else if (cureFlag)
			{
				accumulatedCures += -infectedThisTurn;
			}
			if (zombiesThisTurn > 0)
			{
				accumulatedZombies += zombiesThisTurn;
			}
		}
		if (nukeRussia)
		{
			CountryView countryView = CInterfaceManager.instance.GetCountryView("russia");
			countryView.NukeStrikeEffect(countryView.transform.position, this == CNetworkManager.network.LocalPlayerInfo.disease);
			nukeRussia = false;
		}
		if (nukeChina)
		{
			CountryView countryView2 = CInterfaceManager.instance.GetCountryView("china");
			countryView2.NukeStrikeEffect(countryView2.transform.position, this == CNetworkManager.network.LocalPlayerInfo.disease);
			nukeChina = false;
		}
		for (int num29 = 0; num29 < vampires.Count; num29++)
		{
			Vampire vampire2 = vampires[num29];
			if (vampire2.vampireHealth <= 0f)
			{
				KillVampire(vampire2);
				vampires.Remove(vampire2);
				num29--;
			}
		}
	}

	private void KillVampire(Vampire v)
	{
		if (v.currentCountry != null)
		{
			World.instance.destroyedVampires.Add(v);
			LocalDisease localDisease = v.currentCountry.GetLocalDisease(this);
			localDisease.vampireObituaryCount++;
			localDisease.numberDeadVampires++;
		}
	}

	private void SpawnFortEscapePlanes(Country source, int numPlanes)
	{
		List<Country> list = new List<Country>();
		List<Country> list2 = new List<Country>();
		for (int i = 0; i < World.instance.fortCountries.Count; i++)
		{
			Country country = World.instance.fortCountries[i];
			if (country.fortState == EFortState.FORT_ALIVE && country != source)
			{
				list2.Add(country);
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		float num = 0f;
		for (int j = 0; j < numPlanes; j++)
		{
			Country country2 = list2[ModelUtils.IntRand(0, list2.Count - 1)];
			Vehicle vehicle = Vehicle.Create();
			vehicle.type = Vehicle.EVehicleType.Airplane;
			vehicle.subType = Vehicle.EVehicleSubType.FortEscapees;
			vehicle.SetRoute(source, country2);
			vehicle.actingDisease = this;
			World.instance.AddVehicle(vehicle);
			if (list.Count > 0 && country2 == list[list.Count - 1])
			{
				num += 1f;
			}
			vehicle.delay = num;
			list.Add(country2);
			num += 0.5f;
		}
	}

	[GameEventFunction]
	public override void CreateInitialVampire(Country c)
	{
		Vampire vampire = Vampire.Create();
		vampire.currentCountry = c;
		vampire.currentPosition = c.initialSpawnPosition;
		vampire.vampireHealth = 100f;
		if (vampHealthIncrease > 0)
		{
			vampire.vampireHealthMax *= 1.1f;
		}
		vampire.vampireHealthMax = vampire.vampireHealth;
		vampires.Add(vampire);
		if (HasCheat(ECheatType.DOUBLE_STRAIN) && secondNexus != null)
		{
			if (secondNexus.healthyPopulation >= 1)
			{
				secondNexus.TransferPopulation(1.0, Country.EPopulationType.HEALTHY, this, Country.EPopulationType.ZOMBIE, 0.0);
			}
			else
			{
				LocalDisease localDisease = GetLocalDisease(secondNexus);
				if (localDisease.infectedPopulation >= 1)
				{
					secondNexus.TransferPopulation(1.0, Country.EPopulationType.INFECTED, this, Country.EPopulationType.ZOMBIE, 0.0);
				}
			}
			Vampire vampire2 = Vampire.Create();
			vampire2.currentCountry = secondNexus;
			vampire2.currentPosition = secondNexus.initialSpawnPosition;
			vampire2.vampireHealth = vampire.vampireHealth;
			vampire2.vampireHealthMax = vampire.vampireHealthMax;
			vampires.Add(vampire2);
		}
		CSoundManager.instance.PlaySFX("vampire_created");
	}

	[GameEventFunction]
	public override void SetVampireNexus(Country c)
	{
		if (nexus != null)
		{
			nexus.diseaseNexus = null;
		}
		nexus = c;
		c.diseaseNexus = this;
		if (c.hot)
		{
			hot += 0.08f;
			return;
		}
		if (c.cold)
		{
			cold += 0.08f;
			return;
		}
		hot += 0.03f;
		cold += 0.03f;
	}

	[GameEventFunction]
	public override void CreatePurityVampire(Country c)
	{
		UnityEngine.Debug.LogWarning("CREATING VAMPIRE!");
		purityEnabledFlag = 0;
		bonusPriority += 3f;
		vampireConversionPot -= (long)((float)vampireConversionPotTrigger * ((!shadowDayDone) ? 1f : 0.8f));
		if (vampireConversionPot < 0)
		{
			vampireConversionPot = 0L;
		}
		vampireConversionPotTrigger = (long)((float)vampireConversionPotTrigger * 1.2f * ModelUtils.FloatRand(0.8f, 1.1f));
		DeEvolveTech(GetTechnology("purity_of_the_chosen"), free: true);
		Vampire vampire = Vampire.Create();
		vampire.currentCountry = c;
		vampire.currentPosition = null;
		vampire.vampireHealth = ((difficulty >= 2) ? 40 : 60);
		vampire.vampireHealthMax = 100f;
		if (vampHealthIncrease > 0)
		{
			vampire.vampireHealthMax *= 1.1f;
		}
		vampires.Add(vampire);
		c.GetLocalDisease(this).vampireBirthCount++;
		c.TransferPopulation(1.0, Country.EPopulationType.INFECTED, this, Country.EPopulationType.ZOMBIE, 0.0);
		CSoundManager.instance.PlaySFX("vampire_created");
	}

	[GameEventFunction]
	public override void ChooseVampireNarrativePath()
	{
		List<string> list = new List<string>();
		list.Add("turkey");
		list.Add("central_european_states");
		list.Add("united_kingdom");
		List<string> list2 = list;
		List<Country> list3 = new List<Country>();
		for (int i = 0; i < list2.Count; i++)
		{
			Country country = World.instance.GetCountry(list2[i]);
			if (country.deadPopulation < 1)
			{
				list3.Add(country);
			}
		}
		if (list3.Count > 0)
		{
			Country country2 = list3[UnityEngine.Random.Range(0, list3.Count)];
			vampireNarrativeStory = 1 + list2.IndexOf(country2.id);
			country2.govLocalSeverity -= 3f;
		}
	}

	[GameEventFunction]
	public override void CreateDraculaVampire(Country c)
	{
		LocalDisease localDisease = GetLocalDisease(c);
		Vampire vampire = Vampire.Create();
		vampire.currentCountry = c;
		vampire.currentPosition = null;
		vampire.vampireHealth = 10f;
		vampire.vampireHealthMax = 100f;
		if (vampHealthIncrease > 0)
		{
			vampire.vampireHealthMax *= 1.1f;
		}
		vampires.Add(vampire);
		if (localDisease.infectedPopulation > 0)
		{
			c.TransferPopulation(1.0, Country.EPopulationType.INFECTED, this, Country.EPopulationType.ZOMBIE, 0.0);
		}
		else
		{
			c.TransferPopulation(1.0, Country.EPopulationType.HEALTHY, this, Country.EPopulationType.ZOMBIE, 0.0);
		}
		CSoundManager.instance.PlaySFX("vampire_created");
	}

	[GameEventFunction]
	public override void TemplarNuke(Country c)
	{
		LocalDisease localDisease = GetLocalDisease(c);
		if (c.healthyPopulation > 1000)
		{
			c.TransferPopulation((float)c.healthyPopulation * ModelUtils.FloatRand(0.001f, 0.05f), Country.EPopulationType.HEALTHY, this, Country.EPopulationType.DEAD, 0.0);
		}
		if (localDisease.infectedPopulation > 1000)
		{
			c.TransferPopulation((float)c.healthyPopulation * ModelUtils.FloatRand(0.001f, 0.05f), Country.EPopulationType.INFECTED, this, Country.EPopulationType.DEAD, 0.0);
		}
		if (localDisease.zombie > 0)
		{
			List<Vampire> list = GetVampires(c);
			for (int i = 0; i < list.Count; i++)
			{
				list[i].vampireHealth = ModelUtils.FloatRand(0.2f, 0.7f) * list[i].vampireHealth;
			}
		}
	}

	public override bool CanMutate(string tech)
	{
		if (diseaseType == EDiseaseType.VAMPIRE && (tech == "purity_of_the_chosen" || tech == "shadow_slaves"))
		{
			return false;
		}
		return true;
	}
}
