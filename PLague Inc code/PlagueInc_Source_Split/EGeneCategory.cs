// Extracted from Monolith
	public enum EGeneCategory
	{
		NONE,
		environmental,
		mutation,
		dna,
		travel,
		evolve,
		zombie,
		simian1,
		simian2,
		blood,
		flight,
		shadow
	}

	public const string ID_EMPTY = "_empty";

	public const string ID_INDEV = "_indev";

	public const int MAX_GENE_LEVEL = 5;

	public string id;

	public string geneName;

	public EGeneCategory geneCategory;

	public int techLevel;

	public string geneDescription;

	public string geneGraphic;

	public float bonusArid;

	public float bonusHumid;

	public float bonusRural;

	public float bonusUrban;

	public float bonusLandTransfer;

	public float bonusAirTransfer;

	public float bonusSeaTransfer;

	public bool closedBordersSpreadEnhance;

	public bool blueBubbleBonusDna;

	public int bonusDna;

	public int orangeBubbleMult;

	public int redBubbleMult;

	public bool bubbleAutopress;

	public bool enableTechs;

	public bool nexusBonus;

	public float mutationChance;

	public bool tRandomMutations;

	public bool aRandomMutations;

	public bool sRandomMutations;

	public int devolveDnaAdd;

	public bool sCostIncrease;

	public bool aCostIncrease;

	public bool tCostIncrease;

	public bool devolveStopIncrease;

	public float changeToCureBaseMultiplier;

	public float zdayDeadModifier;

	public int globalDecayChanceModifier;

	public bool hotDecayFlagModifier;

	public float zombieConversionModifier;

	public int aaCostModifier;

	public int apeSlowDeathFlag;

	public int apeInfectiousnessBonusFlag;

	public int apeColonyBonusPoints;

	public float apeSurvival;

	public int labDestroyDnaFlag;

	public int reducedLabResearchFlag;

	public float bonusHot;

	public float bonusCold;

	public float bonusWealthy;

	public float bonusPoverty;

	public int nexusYouSmashDnaModifier;

	public int nexusOpponentSmashDnaModifier;

	public int nexusBubbleDnaModifier;

	public float nexusBonusTimeModifier;

	public bool tARandomMutations;

	public float evolveCostMultiplier;

	public bool nexusVisibility;

	public float bonusNonControlInfectAttack;

	public float bonusNonControlLethalAttack;

	public int randomNexusFlag;

	public int vampHealthIncrease;

	public int vampLabFortDnaBonus;

	public int vampRageCostZero;

	public int vampBloodRageCasulatiesIncreased;

	public int vampBloodRageBonusDna;

	public int vampBatRangeBonus;

	public int vampFlightCostsZero;

	public int vampMoreHealthFasterFlight;

	public int vampFlyFasterLoseHealth;

	public int vampAutomaticBloodRage;

	public int vampHealingBonus;

	public int vampLairDefenseBonus;

	public int vampActivityLairCountryBonus;

	public int vampLairDnaQuicker;
}
