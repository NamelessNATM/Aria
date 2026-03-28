// Extracted from Monolith
	public enum ETechType
	{
		transmission,
		ability,
		symptom,
		all
	}

	public string id;

	public string name;

	public ETechType gridType;

	public int gridPosition;

	public string baseGraphic;

	public string graphicOverlay;

	public string techOverlay;

	public string description;

	public Texture2D customGraphic;

	public Texture2D customOverlay;

	public string techRequirementOr;

	public List<string> requiredTechOR;

	public string techRequirementAnd;

	public List<string> requiredTechAND;

	public string notRequirementOr;

	public List<string> notTechOR;

	public string notRequirementAnd;

	public List<string> notTechAND;

	public int startPoint;

	public int cost;

	public float changeToInfectiousness;

	public float changeToSeverity;

	public float changeToLethality;

	public float changeToLandTransmission;

	public float changeToSeaTransmission;

	public float changeToAirTransmission;

	public float changeToWealthy;

	public float changeToPoverty;

	public float changeToUrban;

	public float changeToRural;

	public float changeToHot;

	public float changeToCold;

	public float changeToHumid;

	public float changeToArid;

	public float changeToCorpseTransmission;

	public float changeToCureBaseMultiplier;

	public float changeToResearchInefficiencyMultiplier;

	public float changeToMutation;

	public float changeToNonControlInfectAttack;

	public float changeToNonControlLethalAttack;

	public float changeToControlInfectDefence;

	public float changeToControlLethalDefence;

	public float changeToCorpseIncomeMultiplier;

	public float changeToOtherInfectiousness;

	public float changeToOtherSeverity;

	public float changeToOtherLethality;

	public float changeToOtherCureBaseMultiplier;

	public float changeToOtherResearchInefficiencyMultiplier;

	public float changeToDominationFlag;

	public float changeToAllowSpontaneousInfectionFlag;

	public float changeToGeneticMimic;

	public float changeToNexusSmashedFlag;

	public string unlockGem;

	public bool cantDevolve;

	public int preload;

	public float devolveCostMultipler;

	public float shadingHead;

	public float shadingChest;

	public float shadingLegs;

	public float shadingArms;

	public float shadingAbs;

	public float shadingSkin;

	public float shadingStomach;

	public float shadingLungs;

	public float shadingHeart;

	public float shadingKidneys;

	public float shadingBrains;

	public float shadingLiver;

	public float shadingIntestines;

	public float shadingTumours;

	public EHexType techHexType;

	public float changeToApeXSpeciesInfectiousness;

	public float changeToApeInfectiousness;

	public float changeToApeLethality;

	public float changeToApeRescueAbility;

	public float changeToApeStrength;

	public float changeToApeIntelligence;

	public float changeToApeSpeed;

	public float changeToApeSurvival;

	public float changeToHumanImmunity;

	public float changeToSporeCounter;

	public float changeToNucleicAcidFlag;

	public float changeToReplicationOverloadFlag;

	public float changeToInterceptorOverloadFlag;

	public float changeToGeneCompressionCounter;

	public float changeToWormPlaneChance;

	public float changeToTranscendenceFlag;

	public float changeToZCombatStrength;

	public float changeToZombieConversionMod;

	public float changeToLocalZCombatStrengthMod;

	public float reanimateSizeMultiplier;

	public float changeToZday;

	public float changeToHordeSize;

	public float changeToDecayPercReduction;

	public float changeToTechMummy;

	public float hordeSpeedMultiplier;

	public float changeToMigrationCountryDistanceMax;

	public float changeToMigrationDistanceLandMod;

	public float changeToApeHordeSpeed;

	public float changeToMigrationDistanceWaterMod;

	public float changeToColonyInfectionBoost;

	public float changeToApeColonyBonusPoints;

	public float changeToApeIntelligenceFlag;

	public float changeToRecomputePathsFlag;

	public string unlockAa;

	public float changeToHordeWaterSpeed;

	public float changeToTrojanInfectiousness;

	public float changeToTrojanLethality;

	public float changeToTrojanPublicOrder;

	public float changeToTrojanDna;

	public float changeToTrojanInfected;

	public float changeToVday;

	public float changeToShadowDay;

	public float changeToVampireBonus;

	public float changeToVampHealSacrificeMod;

	public float changeToVampireInfectionBoost;

	public float changeToCastleHealingMod;

	public float changeToCastleColdClimateResearchMod;

	public float changeToVampireStealthMod;

	public float changeToVampireConversionMod;

	public float changeToShadowPlagueActive;

	public float changeToCastleWealthyResearchMod;

	public float changeToCastleDnaCounter;

	public float changeToCastleReturnSpeed;

	public float changeToCastleHeatClimateResearchMod;

	public string techRequirementNotAnd;

	public string eventRequirementAnd;

	public bool isPreEvolved
	{
		get
		{
			return preload == 1;
		}
		set
		{
			preload = (value ? 1 : 0);
		}
	}

	public string GetNumber()
	{
		if (!string.IsNullOrEmpty(techOverlay))
		{
			return techOverlay;
		}
		if (!string.IsNullOrEmpty(graphicOverlay) && graphicOverlay.Contains("tech_"))
		{
			return graphicOverlay;
		}
		for (int i = 1; i <= 5; i++)
		{
			string text = i.ToString();
			if (id.EndsWith("_" + text))
			{
				return "tech_" + text;
			}
		}
		return null;
	}

	public string GetOverlay()
	{
		if (string.IsNullOrEmpty(graphicOverlay) || graphicOverlay.Contains("tech_"))
		{
			return null;
		}
		return graphicOverlay;
	}

	public Technology Clone()
	{
		Technology technology = new Technology();
		FieldInfo[] fields = typeof(Technology).GetFields();
		for (int i = 0; i < fields.Length; i++)
		{
			fields[i].SetValue(technology, fields[i].GetValue(this));
		}
		return technology;
	}
}
