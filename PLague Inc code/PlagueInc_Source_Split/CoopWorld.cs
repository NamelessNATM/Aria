// Extracted from Monolith
public class CoopWorld : World
{
	[NonSerialized]
	public new List<Country> updatedCoopLabs = new List<Country>();

	public int coopLabCounter;

	public int minCountForLab = 45;

	[HideInInspector]
	public CoopDisease labPriorityDisease;

	public bool allowMultipleInfections = true;

	[NonSerialized]
	public Dictionary<Disease, CoopCountry> updatedNexuses = new Dictionary<Disease, CoopCountry>();

	[NonSerialized]
	public Dictionary<Disease, CoopCountry> activeNexuses = new Dictionary<Disease, CoopCountry>();

	[NonSerialized]
	public List<History> allHistory = new List<History>();

	public string gameOverDescription = string.Empty;

	[NonSerialized]
	public List<GemEffect> updatedGems = new List<GemEffect>();

	[NonSerialized]
	public List<GemEffect> activeGems = new List<GemEffect>();

	public override Disease CreateDisease()
	{
		UnityEngine.Debug.Log("CREATING COOP DISEASE");
		return new CoopDisease();
	}

	public override Country CreateCountry()
	{
		return new CoopCountry();
	}

	public override void Clear()
	{
		base.Clear();
		CoopDiseaseExternal.Cleanup();
	}

	public override void DoGameUpdate(int turn)
	{
		base.DiseaseTurn = turn;
		if (CoopCheckWinner())
		{
			return;
		}
		int num = 0;
		labPriorityDisease = null;
		for (int i = 0; i < diseases.Count; i++)
		{
			CoopDisease coopDisease = diseases[(i + base.DiseaseTurn) % diseases.Count] as CoopDisease;
			CoopDisease coopDisease2 = ((coopDisease != diseases[0]) ? diseases[0] : diseases[1]) as CoopDisease;
			coopDisease.turnNumber = base.DiseaseTurn;
			coopDisease.recentEventCounter++;
			if (coopDisease.diseaseNoticed)
			{
				num++;
			}
			if ((labPriorityDisease == null || coopDisease.globalPriority > labPriorityDisease.globalPriority) && !coopDisease.isDefeated && coopDisease.diseaseNoticed)
			{
				labPriorityDisease = coopDisease;
			}
			else if (labPriorityDisease != null && coopDisease != labPriorityDisease && coopDisease.globalPriority == labPriorityDisease.globalPriority)
			{
				if (coopDisease.globalLethality + coopDisease.globalSeverity == labPriorityDisease.globalLethality + labPriorityDisease.globalLethality)
				{
					labPriorityDisease = (CoopDisease)diseases[ModelUtils.IntRand(0, 1)];
				}
				else
				{
					labPriorityDisease = (CoopDisease)diseases.OrderByDescending((Disease dis) => dis.globalLethality + dis.globalSeverity).First();
				}
				CoopDisease coopDisease3 = ((labPriorityDisease != (CoopDisease)diseases[0]) ? ((CoopDisease)diseases[0]) : ((CoopDisease)diseases[1]));
				if (labPriorityDisease.isDefeated || !labPriorityDisease.diseaseNoticed)
				{
					if (!coopDisease3.isDefeated && coopDisease3.diseaseNoticed)
					{
						labPriorityDisease = coopDisease3;
					}
					else
					{
						labPriorityDisease = null;
					}
				}
			}
			coopDisease.GameUpdate();
		}
		if (num > 0)
		{
			coopLabCounter++;
		}
		Country country = null;
		for (int j = 0; j < countries.Count; j++)
		{
			country = countries[j];
			country.GameUpdate();
			CheckGovernmentActions(country);
			CheckCountryCoopLab(country as CoopCountry);
		}
		int num2 = ((CGameManager.game.Difficulty != 0) ? ModelUtils.IntRand(0, 20) : ModelUtils.IntRand(0, 30));
		if (labPriorityDisease != null && coopLabCounter > minCountForLab + num2)
		{
			SpawnCoopLab(labPriorityDisease);
			coopLabCounter = 0;
		}
		CoopAfterGameUpdate();
	}

	public void CoopAfterGameUpdate()
	{
	}

	private void SpawnCoopLab(CoopDisease d)
	{
		if (d.isDefeated)
		{
			return;
		}
		UnityEngine.Debug.Log("SpawnCoopLab - d:" + d.name);
		List<CoopCountry> list = new List<CoopCountry>();
		for (int i = 0; i < countries.Count; i++)
		{
			CoopCountry coopCountry = countries[i] as CoopCountry;
			if (coopCountry.coopLabStatus == ECoopLabState.COOP_LAB_NONE && coopCountry.deadPercent < 0.95f && coopCountry.publicOrder > 0.1f)
			{
				list.Add(coopCountry);
				if (coopCountry.wealthy)
				{
					list.Add(coopCountry);
				}
				if (coopCountry.publicOrder > 0.8f)
				{
					list.Add(coopCountry);
				}
			}
		}
		if (list.Count > 0)
		{
			int index = ModelUtils.IntRand(0, list.Count - 1);
			list[index].SpawnCoopLab(d);
		}
	}

	private void CheckCountryCoopLab(CoopCountry c)
	{
		if (c.coopLabStatus != ECoopLabState.COOP_LAB_ACTIVE)
		{
			return;
		}
		if ((double)c.deadPercent > 0.999 || c.publicOrder <= 0f)
		{
			c.RemoveCoopLab(destroy: true);
			return;
		}
		CoopDisease coopDisease = (CoopDisease)GetDisease(c.coopLabDiseaseId);
		if (coopDisease.isDefeated)
		{
			c.RemoveCoopLab();
			c.SpawnCureIcon((coopDisease != diseases[0]) ? diseases[0] : diseases[1]);
		}
	}

	public bool CoopCheckWinner()
	{
		if (base.DiseaseTurn > 10)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			int num = 0;
			int num2 = 0;
			if (World.instance.GetTotalInfected() < 1 && World.instance.GetTotalHealthy() < 1)
			{
				gameEndResult = IGame.EndGameResult.Dead;
				flag = true;
				flag2 = true;
				gameOverDescription = "!!GAME OVER STATE[F] - NO INFECTED LEFT!!";
				winner = CGameManager.game.GetMyDisease();
				UnityEngine.Debug.Log(gameOverDescription);
			}
			else
			{
				for (int i = 0; i < diseases.Count; i++)
				{
					CoopDisease coopDisease = diseases[(i + base.DiseaseTurn) % diseases.Count] as CoopDisease;
					CoopDisease coopDisease2 = ((coopDisease != diseases[0]) ? diseases[0] : diseases[1]) as CoopDisease;
					if (coopDisease.daysToGameWin < 10)
					{
						coopDisease.recentEventCounter = 0;
					}
					coopDisease.daysToGameWin--;
					if (coopDisease.cureFlag && coopDisease.totalInfected < 1 && coopDisease.totalHealthy >= 1)
					{
						coopDisease.BeDefeated(Disease.EDefeatType.CURED);
						coopDisease2.SetPartnerDefeated(Disease.EDefeatType.CURED);
						num2++;
					}
					else if (coopDisease.totalInfected < 1)
					{
						coopDisease.BeDefeated(Disease.EDefeatType.DEAD);
						coopDisease2.SetPartnerDefeated(Disease.EDefeatType.DEAD);
						num++;
					}
				}
			}
			if (!flag2 && num2 == diseases.Count)
			{
				gameEndResult = IGame.EndGameResult.Cured;
				flag = true;
				gameOverDescription = "!!GAME OVER STATE[D] - NO INFECTED LEFT!!";
				UnityEngine.Debug.Log(gameOverDescription);
			}
			else if (!flag2 && num == diseases.Count)
			{
				gameEndResult = IGame.EndGameResult.Dead;
				flag = true;
				gameOverDescription = "!!GAME OVER STATE[C] - NO INFECTED LEFT!!";
				UnityEngine.Debug.Log(gameOverDescription);
			}
			else if (!flag2 && num + num2 == diseases.Count)
			{
				gameEndResult = IGame.EndGameResult.Dead;
				flag = true;
				gameOverDescription = "!!GAME OVER STATE[E] - NO INFECTED LEFT!!";
				UnityEngine.Debug.Log(gameOverDescription);
			}
			if (flag)
			{
				long num3 = -1L;
				gameWon = flag2;
				gameEnded = true;
				return true;
			}
		}
		return false;
	}

	public override void UseActiveAbility(EAbilityType abilityType, Disease disease, IList<Vector3> positions, IList<Country> targetCountries, int presetInt = -1)
	{
		UnityEngine.Debug.LogError(string.Concat("Ability ", abilityType, " not supported in Coop"));
	}

	public override void StartSimulation()
	{
		for (int i = 0; i < diseases.Count; i++)
		{
			diseases[i].FindSuperCureCountry();
		}
		UnityEngine.Debug.Log("INITIALISE DISEASES COOP!");
		CoopDiseaseData[] array = new CoopDiseaseData[diseases.Count];
		CoopCountryData[] array2 = new CoopCountryData[countries.Count];
		CoopLocalDiseaseData[] array3 = new CoopLocalDiseaseData[diseases.Count * countries.Count];
		for (int j = 0; j < diseases.Count; j++)
		{
			CoopDisease coopDisease = (CoopDisease)diseases[j];
			UnityEngine.Debug.Log("---d: " + coopDisease.diseaseType);
			array[j] = coopDisease.mData;
			for (int k = 0; k < countries.Count; k++)
			{
				CoopCountry coopCountry = (CoopCountry)countries[k];
				if (j == 0)
				{
					array2[k] = coopCountry.mData;
				}
				CoopLocalDisease coopLocalDisease = (CoopLocalDisease)coopDisease.GetLocalDisease(coopCountry);
				array3[j * countries.Count + k] = coopLocalDisease.mData;
			}
		}
		UnityEngine.Debug.Log("SETTING DISEASES: " + array.Length);
		CoopDiseaseExternal.SetDiseases(array);
		UnityEngine.Debug.Log("SETTING COUNTRIES: " + array2.Length);
		CoopDiseaseExternal.SetCountries(array2);
		UnityEngine.Debug.Log("SETTING LOCAL DISEASES: " + array3.Length);
		CoopDiseaseExternal.SetLocalDiseases(array3);
	}

	public void CreateGemEffect(GemAbility ability, Disease d, Country c, Vector3? pos = null)
	{
		GemEffect gemEffect = new GemEffect(d, c, ability);
		gemEffect.position = pos;
		updatedGems.Add(gemEffect);
		activeGems.Add(gemEffect);
	}

	public void MoveGemEffect(GemEffect gem, Country to)
	{
		gem.SetCountry(to, 1);
	}

	public void RemoveGemEffect(GemEffect gem)
	{
		updatedGems.Add(gem);
		activeGems.Remove(gem);
	}

	public void CreateUnscheduledFlight(Disease disease, IList<Vector3> positions, IList<Country> targetCountries, int infected)
	{
		(disease as CoopDisease).RecordActiveAbilityUse(EAbilityType.unscheduled_flight);
		Vehicle vehicle = Vehicle.Create();
		vehicle.delay = 0f;
		vehicle.type = Vehicle.EVehicleType.Airplane;
		vehicle.subType = Vehicle.EVehicleSubType.Unscheduled;
		vehicle.SetRoute(targetCountries[0], targetCountries[1], positions[0], positions[1]);
		if (CGameManager.IsCoopMPGame)
		{
			Country country = targetCountries[0];
			LocalDisease localDisease = country.GetLocalDisease(disease);
			LocalDisease localDisease2 = null;
			for (int i = 0; i < World.instance.diseases.Count; i++)
			{
				Disease disease2 = World.instance.diseases[i];
				if (disease2 != disease)
				{
					localDisease2 = country.GetLocalDisease(disease2);
				}
			}
			vehicle.actingDisease = ((localDisease.allInfected < localDisease2.allInfected) ? localDisease2.disease : localDisease.disease);
			if ((double)localDisease.allInfected / (double)country.currentPopulation > 0.10000000149011612 && (double)localDisease2.allInfected / (double)country.currentPopulation > 0.10000000149011612)
			{
				double num = (double)localDisease.allInfected / (double)(localDisease.allInfected + localDisease2.allInfected);
				double num2 = (double)localDisease2.allInfected / (double)(localDisease.allInfected + localDisease2.allInfected);
				int number = Mathf.RoundToInt((float)num * (float)infected);
				int number2 = Mathf.RoundToInt((float)num2 * (float)infected);
				UnityEngine.Debug.Log("Unscheduled: " + number.ToString() + "  for: " + localDisease.disease.id);
				vehicle.AddInfected(localDisease.disease, number);
				UnityEngine.Debug.Log("Unscheduled: " + number2.ToString() + "  for: " + localDisease2.disease.id);
				vehicle.AddInfected(localDisease2.disease, number2);
			}
			else if (localDisease.allInfected >= localDisease2.allInfected)
			{
				UnityEngine.Debug.Log("Unscheduled: " + infected.ToString() + "  for: " + localDisease.disease.id);
				vehicle.AddInfected(localDisease.disease, infected);
			}
			else
			{
				UnityEngine.Debug.Log("Unscheduled: " + infected.ToString() + "  for: " + localDisease2.disease.id);
				vehicle.AddInfected(localDisease2.disease, infected);
			}
		}
		else
		{
			vehicle.actingDisease = disease;
			UnityEngine.Debug.Log("Unscheduled: " + infected.ToString() + "  for: " + disease.id);
			vehicle.AddInfected(disease, infected);
			for (int j = 0; j < World.instance.diseases.Count; j++)
			{
				Disease disease3 = World.instance.diseases[j];
				if (disease3 != disease)
				{
					LocalDisease localDisease3 = targetCountries[0].GetLocalDisease(disease3);
					long uninfected = localDisease3.uninfected;
					if (uninfected < infected)
					{
						long num3 = infected - uninfected;
						UnityEngine.Debug.Log("Unscheduled: " + num3.ToString() + "  for: " + disease3.id);
						vehicle.AddInfected(disease3, (int)num3);
					}
				}
			}
		}
		AddVehicle(vehicle);
	}

	public void CreateNukeLaunch(Disease disease, IList<Vector3> positions, IList<Country> targetCountries)
	{
		Vehicle vehicle = Vehicle.Create();
		vehicle.delay = 0f;
		vehicle.type = Vehicle.EVehicleType.Missile;
		vehicle.subType = Vehicle.EVehicleSubType.Nuke;
		vehicle.actingDisease = disease;
		vehicle.SetRoute(targetCountries[0], targetCountries[1], positions[0], positions[1]);
		vehicle.actingDisease = disease;
		AddVehicle(vehicle);
	}

	public override void SetNexus(Disease forDisease, Country forCountry)
	{
		forDisease.SetNexus(forCountry);
		nexusCountries.Add(forCountry);
		UpdateNexus(forDisease, forCountry);
		LocalDisease localDisease = forDisease.GetLocalDisease(forCountry);
		if (localDisease.allInfected < 1)
		{
			CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.LOG_MESSAGE, 0, 0, forDisease, "INITIAL TRANSFER OF POP: " + forDisease.name + " in " + forCountry.name);
			forDisease.nexus.TransferPopulation(100.0, Country.EPopulationType.HEALTHY, forDisease, Country.EPopulationType.INFECTED, 0.0);
		}
	}

	public void UpdateNexus(Disease disease, Country country)
	{
		if (nexusCountries.Contains(country))
		{
			updatedNexuses[disease] = country as CoopCountry;
		}
	}

	public void TryCreateNexusDNABubble(Disease disease, Country country)
	{
		if (nexusCountries.Contains(country))
		{
			activeNexuses[disease] = country as CoopCountry;
		}
	}
}
