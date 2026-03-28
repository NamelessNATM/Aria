// Extracted from Monolith
	public enum EActionLevel
	{
		COUNTRY,
		DISEASE
	}

	public string id;

	public string actionName;

	public EActionDiseaseType type;

	public float triggerLocalPriority;

	public float triggerGlobalPriority;

	public float conditionPopulationDead;

	public float conditionLocalInfectedPercent;

	public float conditionGlobalInfectedPercent;

	public float conditionLocalInfectedAndDeadPerc;

	public float conditionDiseaseSeverity;

	public float conditionPopulationZombie;

	public float conditionPopulationDeadOrZombie;

	public string conditionActionTaken;

	public string conditionActionNotTaken;

	public string conditionTechResearched;

	public string conditionTechNotResearched;

	public int conditionIsFort;

	public int conditionHasAirport;

	public int conditionHasPort;

	public float conditionRandom;

	public int conditionZday;

	public int conditionZdayDone;

	public bool randomIncreaseFlag;

	public float changeLocalInfectiousness;

	public float changeLocalSeverity;

	public float changeLocalLethality;

	public int changeAirBorders;

	public int changeLandBorders;

	public int changeSeaBorders;

	public float changeCorpseTransmission;

	public float changePublicOrder;

	public float changeResearchAllocation;

	public int changeAllowGovAction;

	public float changeCombatStrength;

	public float changeMaxCombatStrength;

	public bool newsFlag;

	public int newsPriority;

	public string newsContent;

	public string newsCategory;

	public bool ignorePriorityCounter;

	public int triggerApePriorityLevelLocal;

	public int triggerApePriorityLevelGlobal;

	public int conditionLabStatus;

	public float conditionApeInfectedPercent;

	public float conditionApeTotalAlivePopulation;

	public float conditionApeDeadPercent;

	public float changeLocalDanger;

	public float changeGovLocalApeInfectiousness;

	public float changeGovLocalApeLethality;

	public float conditionNumZombie;

	public float conditionLocalHealthyPercent;

	public int conditionIsShadowDayDone;

	public int conditionIsLab;

	public float conditionLocalVampActivity;

	public float conditionGlobalVampActivity;

	public int conditionVcomAlert;

	public IDictionary<string, float> bonuses = new Dictionary<string, float>();

	public EActionLevel actionLevel => (changeResearchAllocation != 0f) ? EActionLevel.DISEASE : EActionLevel.COUNTRY;

	public static EActionDiseaseType GetType(Disease.EDiseaseType diseaseType)
	{
		return diseaseType switch
		{
			Disease.EDiseaseType.NEURAX => EActionDiseaseType.NEURAX, 
			Disease.EDiseaseType.NECROA => EActionDiseaseType.NECROA, 
			Disease.EDiseaseType.SIMIAN_FLU => EActionDiseaseType.SIMIAN_FLU, 
			_ => EActionDiseaseType.STANDARD, 
		};
	}

	public static string GetData(Disease.EDiseaseType diseaseType)
	{
		return CGameManager.LoadGameText(GetPath(diseaseType));
	}

	public static string GetPath(Disease.EDiseaseType diseaseType)
	{
		return diseaseType switch
		{
			Disease.EDiseaseType.NEURAX => "World/GovernmentActions/govactions_neurax", 
			Disease.EDiseaseType.NECROA => "World/GovernmentActions/govactions_zombie", 
			Disease.EDiseaseType.SIMIAN_FLU => "World/GovernmentActions/govactions_simian_flu", 
			Disease.EDiseaseType.VAMPIRE => "World/GovernmentActions/govactions_vampire", 
			Disease.EDiseaseType.TUTORIAL => "World/GovernmentActions/govactions_tutorial", 
			_ => "World/GovernmentActions/govactions_standard", 
		};
	}

	public float GetRandomBonus(Disease d)
	{
		if (bonuses.ContainsKey(d.name))
		{
			return bonuses[d.name];
		}
		return 0f;
	}

	public void IncreaseRandomBonus(Disease d, float f)
	{
		if (!bonuses.ContainsKey(d.name))
		{
			bonuses[d.name] = f;
			return;
		}
		IDictionary<string, float> dictionary;
		IDictionary<string, float> dictionary2 = (dictionary = bonuses);
		string name;
		string key = (name = d.name);
		float num = dictionary[name];
		dictionary2[key] = num + f;
	}
}
