// Extracted from Monolith
	public struct ActionTaken
	{
		public GovernmentAction action;

		public Disease disease;
	}

	public List<GovernmentAction> actions = new List<GovernmentAction>();

	private HashSet<GovernmentAction.EActionDiseaseType> actionTypesLoaded = new HashSet<GovernmentAction.EActionDiseaseType>();

	private Dictionary<Disease.EDiseaseType, GovernmentAction.EActionDiseaseType> diseaseActionLookup = new Dictionary<Disease.EDiseaseType, GovernmentAction.EActionDiseaseType>
	{
		{
			Disease.EDiseaseType.NECROA,
			GovernmentAction.EActionDiseaseType.NECROA
		},
		{
			Disease.EDiseaseType.NEURAX,
			GovernmentAction.EActionDiseaseType.NEURAX
		},
		{
			Disease.EDiseaseType.SIMIAN_FLU,
			GovernmentAction.EActionDiseaseType.SIMIAN_FLU
		}
	};

	public void LoadActions(string actionData, GovernmentAction.EActionDiseaseType actionType)
	{
		if (!actionTypesLoaded.Contains(actionType))
		{
			actionTypesLoaded.Add(actionType);
			if (!string.IsNullOrEmpty(actionData))
			{
				actions.AddRange(DataImporter.ImportGovernmentActions(actionData, actionType));
			}
		}
	}

	public void CheckGovernmentActions(Country c)
	{
		List<ActionTaken> list = new List<ActionTaken>();
		for (int i = 0; i < World.instance.diseases.Count; i++)
		{
			Disease disease = World.instance.diseases[i];
			LocalDisease localDisease = disease.GetLocalDisease(c);
			for (int j = 0; j < actions.Count; j++)
			{
				if (ActionPossible(c, disease, localDisease, actions[j]))
				{
					ActionTaken item = default(ActionTaken);
					item.action = actions[j];
					item.disease = disease;
					list.Add(item);
				}
			}
		}
		if (list.Count > 0)
		{
			ActionTaken item = list[UnityEngine.Random.Range(0, list.Count - 1)];
			PerformGovernmentAction(c, item.disease, item.action);
		}
	}

	public bool ActionPossible(Country c, Disease d, LocalDisease ld, GovernmentAction a)
	{
		if (!c.govActionsAllowed)
		{
			return false;
		}
		if (!a.ignorePriorityCounter && d.priorityCounter < 1)
		{
			return false;
		}
		if (d.diseaseType == Disease.EDiseaseType.NECROA)
		{
			if (a.type != GovernmentAction.EActionDiseaseType.NECROA && a.type != 0)
			{
				return false;
			}
		}
		else if (d.diseaseType == Disease.EDiseaseType.NEURAX)
		{
			if (a.type != GovernmentAction.EActionDiseaseType.NEURAX && a.type != 0)
			{
				return false;
			}
		}
		else if (d.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
		{
			if (a.type != GovernmentAction.EActionDiseaseType.SIMIAN_FLU && a.type != 0)
			{
				return false;
			}
		}
		else if (a.type != GovernmentAction.EActionDiseaseType.STANDARD && a.type != 0)
		{
			return false;
		}
		if (a.actionLevel == GovernmentAction.EActionLevel.COUNTRY && c.IsActionTaken(a))
		{
			return false;
		}
		if (a.actionLevel == GovernmentAction.EActionLevel.DISEASE && ld.IsActionTaken(a))
		{
			return false;
		}
		if (a.conditionHasAirport > 0 && !c.hasAirport)
		{
			return false;
		}
		if (a.conditionHasPort > 0 && !c.hasPorts)
		{
			return false;
		}
		if (a.conditionHasAirport < 0 && c.hasAirport)
		{
			return false;
		}
		if (a.conditionHasPort < 0 && c.hasPorts)
		{
			return false;
		}
		if (a.triggerGlobalPriority > 0f || a.triggerLocalPriority > 0f)
		{
			bool flag = false;
			if (a.triggerGlobalPriority > 0f)
			{
				float num = ((!c.wealthy) ? d.globalPriority : (d.globalPriority + d.globalDeadPriority)) * c.importance;
				if (num > a.triggerGlobalPriority)
				{
					flag = true;
				}
			}
			if (a.triggerLocalPriority > 0f && ld.localPriority > a.triggerLocalPriority)
			{
				flag = true;
			}
			if (!flag)
			{
				return false;
			}
		}
		if (a.conditionPopulationDead > 0f && c.deadPercent < a.conditionPopulationDead)
		{
			return false;
		}
		if (a.conditionGlobalInfectedPercent > 0f && d.globalInfectedPercent < a.conditionGlobalInfectedPercent)
		{
			return false;
		}
		if (a.conditionLocalInfectedPercent > 0f && c.infectedPercent < a.conditionLocalInfectedPercent)
		{
			return false;
		}
		if (a.conditionLocalInfectedAndDeadPerc > 0f && c.infectedPercent + c.deadPercent < a.conditionLocalInfectedAndDeadPerc)
		{
			return false;
		}
		if (a.conditionDiseaseSeverity > 0f && ld.localSeverity < a.conditionDiseaseSeverity)
		{
			return false;
		}
		if (a.conditionPopulationZombie > 0f && c.zombiePercent < a.conditionPopulationZombie)
		{
			return false;
		}
		if (a.conditionPopulationDeadOrZombie > 0f && c.zombieOrDeadPercent < a.conditionPopulationDeadOrZombie)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(a.conditionTechResearched) && a.conditionTechResearched != "0" && !d.IsTechEvolved(a.conditionTechResearched))
		{
			return false;
		}
		if (!string.IsNullOrEmpty(a.conditionTechNotResearched) && a.conditionTechNotResearched != "0" && d.IsTechEvolved(a.conditionTechNotResearched))
		{
			return false;
		}
		if ((a.conditionZday > 0 && !d.zday) || (a.conditionZday < 0 && d.zday))
		{
			return false;
		}
		if ((a.conditionZdayDone > 0 && !d.zdayDone) || (a.conditionZdayDone < 0 && d.zdayDone))
		{
			return false;
		}
		if (a.conditionIsFort > 0 && !c.HasFort())
		{
			return false;
		}
		if (a.conditionIsFort < 0 && c.HasFort())
		{
			return false;
		}
		if (d.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
		{
			if ((a.triggerApePriorityLevelGlobal <= 0 || d.apePriorityLevelGlobal * c.importance <= (float)a.triggerApePriorityLevelGlobal) && (a.triggerApePriorityLevelLocal <= 0 || ld.apePriorityLevelLocal <= (float)a.triggerApePriorityLevelLocal) && (a.triggerApePriorityLevelLocal > 0 || a.triggerApePriorityLevelGlobal > 0))
			{
				return false;
			}
			if ((a.conditionLabStatus == 1 && !c.hasApeLab) || (a.conditionLabStatus == -1 && c.hasApeLab))
			{
				return false;
			}
			if (ld.apeInfectedPercent < a.conditionApeInfectedPercent)
			{
				return false;
			}
			if (ld.apeTotalAlivePopulation < a.conditionApeTotalAlivePopulation)
			{
				return false;
			}
			if (d.apeTotalDeadPercent < a.conditionApeDeadPercent)
			{
				return false;
			}
		}
		if (d.diseaseType == Disease.EDiseaseType.VAMPIRE)
		{
			if ((float)ld.zombie < a.conditionNumZombie)
			{
				return false;
			}
			if ((a.conditionIsShadowDayDone > 0 && !d.shadowDayDone) || (a.conditionIsShadowDayDone < 0 && d.shadowDayDone))
			{
				return false;
			}
			if (c.healthyPercent < a.conditionLocalHealthyPercent)
			{
				return false;
			}
			if ((a.conditionIsLab == 1 && !c.hasApeLab) || (a.conditionIsLab == -1 && c.hasApeLab))
			{
				return false;
			}
			if ((float)a.conditionVcomAlert > d.vcomAlert || (a.conditionVcomAlert == -1 && d.vcomAlert > 1f))
			{
				return false;
			}
			if ((a.conditionGlobalVampActivity <= 0f || d.vampireActivity * c.importance <= a.conditionGlobalVampActivity) && (a.conditionLocalVampActivity <= 0f || ld.localVampireActivity <= a.conditionLocalVampActivity) && (a.conditionLocalVampActivity > 0f || a.conditionGlobalVampActivity > 0f))
			{
				return false;
			}
		}
		if (!string.IsNullOrEmpty(a.conditionActionTaken) && a.conditionActionTaken != "0" && !c.IsActionTaken(a.conditionActionTaken) && !ld.IsActionTaken(a.conditionActionTaken))
		{
			return false;
		}
		if (!string.IsNullOrEmpty(a.conditionActionNotTaken) && a.conditionActionNotTaken != "0" && (c.IsActionTaken(a.conditionActionNotTaken) || ld.IsActionTaken(a.conditionActionNotTaken)))
		{
			return false;
		}
		if (ModelUtils.FloatRand(0f, 1f) > a.conditionRandom + a.GetRandomBonus(d))
		{
			if (a.randomIncreaseFlag)
			{
				a.IncreaseRandomBonus(d, 0.01f);
			}
			return false;
		}
		return true;
	}

	public GovernmentAction.EActionDiseaseType GetActionType(Disease d)
	{
		if (diseaseActionLookup.ContainsKey(d.diseaseType))
		{
			return diseaseActionLookup[d.diseaseType];
		}
		return GovernmentAction.EActionDiseaseType.STANDARD;
	}

	public GovernmentAction FindAction(string name, Disease disease)
	{
		GovernmentAction.EActionDiseaseType actionType = GetActionType(disease);
		for (int i = 0; i < actions.Count; i++)
		{
			GovernmentAction governmentAction = actions[i];
			if (governmentAction.id == name && (governmentAction.type == actionType || governmentAction.type == GovernmentAction.EActionDiseaseType.ALL))
			{
				return governmentAction;
			}
		}
		return null;
	}

	public void PerformGovernmentAction(Country c, Disease d, GovernmentAction a)
	{
		if (!c.IsActionTaken(a))
		{
			c.govLocalInfectiousness += a.changeLocalInfectiousness;
			c.govLocalSeverity += a.changeLocalSeverity;
			c.govLocalLethality += a.changeLocalLethality;
			if (c.govLocalCorpseTransmission >= 0f)
			{
				c.govLocalCorpseTransmission += a.changeCorpseTransmission;
			}
			c.govPublicOrder += a.changePublicOrder;
			c.localHumanCombatStrength += a.changeCombatStrength;
			c.localHumanCombatStrengthMax += a.changeMaxCombatStrength;
			if (d.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
			{
				c.localDanger += a.changeLocalDanger;
				c.govLocalApeInfectiousness += a.changeGovLocalApeInfectiousness;
				c.govLocalApeLethality += a.changeGovLocalApeLethality;
			}
			if (a.changeLandBorders != 0)
			{
				c.borderStatus = a.changeLandBorders > 0;
			}
			if (a.changeAirBorders != 0)
			{
				c.airportStatus = a.changeAirBorders > 0;
			}
			if (a.changeSeaBorders != 0)
			{
				c.portStatus = a.changeSeaBorders > 0;
			}
			if (a.changeAllowGovAction != 0)
			{
				c.govActionsAllowed = a.changeAllowGovAction > 0;
			}
		}
		if (a.newsFlag)
		{
			ParameterisedString n = new ParameterisedString(a.newsContent, "country.name");
			World.instance.AddNewsItem(new IGame.NewsItem(n, d, c, a.newsPriority));
		}
		if (a.actionLevel == GovernmentAction.EActionLevel.DISEASE)
		{
			LocalDisease localDisease = d.GetLocalDisease(c);
			localDisease.cureResearchAllocation += a.changeResearchAllocation;
			localDisease.SetActionTaken(a);
		}
		else if (a.changeResearchAllocation > 0f)
		{
			UnityEngine.Debug.LogWarning("Government action set to 'country' scope tried to affect research allocation.");
		}
		c.SetActionTaken(a);
	}
}
