// Extracted from Monolith
public class MPWorld : World
{
	public bool allowMultipleInfections = true;

	[NonSerialized]
	public List<GemEffect> updatedGems = new List<GemEffect>();

	[NonSerialized]
	public List<GemEffect> activeGems = new List<GemEffect>();

	[NonSerialized]
	public Dictionary<Disease, MPCountry> updatedNexuses = new Dictionary<Disease, MPCountry>();

	[NonSerialized]
	public Dictionary<Disease, MPCountry> activeNexuses = new Dictionary<Disease, MPCountry>();

	[NonSerialized]
	public List<History> allHistory = new List<History>();

	public string gameOverDescription = string.Empty;

	public override Disease CreateDisease()
	{
		return new MPDisease();
	}

	public override Country CreateCountry()
	{
		return new MPCountry();
	}

	public override void Clear()
	{
		base.Clear();
		if (CGameManager.gameType == IGame.GameType.VersusMP)
		{
			MPDiseaseExternal.Cleanup();
		}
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

	public override void DoGameUpdate(int turn)
	{
		base.DiseaseTurn = turn;
		if (!MPCheckWinner())
		{
			for (int i = 0; i < diseases.Count; i++)
			{
				Disease disease = diseases[(i + base.DiseaseTurn) % diseases.Count];
				disease.turnNumber = base.DiseaseTurn;
				disease.recentEventCounter++;
				disease.GameUpdate();
			}
			Country country = null;
			for (int j = 0; j < countries.Count; j++)
			{
				country = countries[j];
				country.GameUpdate();
				CheckGovernmentActions(country);
			}
			MPAfterGameUpdate();
		}
	}

	public void MPAfterGameUpdate()
	{
	}

	public bool MPCheckWinner()
	{
		if (base.DiseaseTurn > 10)
		{
			bool flag = false;
			bool flag2 = false;
			bool zombieWin = false;
			bool zombieLoss = false;
			bool flag3 = false;
			for (int i = 0; i < diseases.Count; i++)
			{
				Disease disease = diseases[(i + base.DiseaseTurn) % diseases.Count];
				if (disease.daysToGameWin < 10)
				{
					disease.recentEventCounter = 0;
				}
				disease.daysToGameWin--;
				if (disease.diseaseType == Disease.EDiseaseType.NECROA)
				{
					if (disease.totalInfected == 0L && disease.totalHealthy == 0L)
					{
						flag2 = (zombieWin = true);
						flag = true;
						gameOverDescription = "!!GAME OVER STATE[A] - NO INFECTED AND NO HEALTHY LEFT!! Disease[" + disease.name + "] has " + disease.totalInfected + " infected and " + disease.totalHealthy + " healthy";
						UnityEngine.Debug.Log(gameOverDescription);
					}
					else if (disease.totalInfected == 0L && disease.totalZombie == 0L)
					{
						zombieLoss = true;
						flag = true;
						gameOverDescription = "!!GAME OVER STATE[B] - NO INFECTED AND NO ZOMBIES LEFT!! Disease[" + disease.name + "] has " + disease.totalInfected + " infected and " + disease.totalHealthy + " healthy";
						UnityEngine.Debug.Log(gameOverDescription);
					}
				}
				else if (disease.totalInfected < 3 && disease.totalHealthy < 3)
				{
					gameEndResult = IGame.EndGameResult.Dead;
					flag2 = true;
					flag = true;
					gameOverDescription = "!!GAME OVER STATE[C] - NO INFECTED LEFT!! Disease[" + disease.name + "] has " + disease.totalInfected + " infected and " + disease.totalHealthy + " healthy";
					UnityEngine.Debug.Log(gameOverDescription);
				}
				else if (disease.totalInfected + disease.totalDead > World.instance.totalPopulation - 5)
				{
					gameEndResult = IGame.EndGameResult.Infected;
					flag2 = true;
					flag = true;
					gameOverDescription = "!!GAME OVER STATE[D] - WORLD INFECTED!! Disease[" + disease.name + "] has " + disease.totalInfected + " infected and " + disease.totalDead + " dead";
					UnityEngine.Debug.Log(gameOverDescription);
				}
				else if (World.instance.GetTotalInfected() < 5 && disease.turnNumber > 1)
				{
					if (disease.cureFlag)
					{
						gameEndResult = IGame.EndGameResult.Cured;
					}
					else
					{
						gameEndResult = IGame.EndGameResult.Dead;
					}
					flag = true;
					gameOverDescription = "!!GAME OVER STATE[F] - NO INFECTED LEFT!!";
					UnityEngine.Debug.Log(gameOverDescription);
				}
			}
			bool flag4 = false;
			if (!flag2 && trackedHordes.Count > 0)
			{
				flag4 = true;
			}
			if (flag && !flag4)
			{
				long num = -1L;
				for (int j = 0; j < diseases.Count; j++)
				{
					Disease disease2 = diseases[j];
					if (disease2.zdayOrDone)
					{
						disease2.zombieWin = zombieWin;
						disease2.zombieLoss = zombieLoss;
					}
					long num2 = 0L;
					num2 = (flag3 ? ((!disease2.IsTechEvolved(disease2.victoryTechId)) ? disease2.totalKilled : (disease2.totalControlledInfected + disease2.totalKilled)) : ((disease2.diseaseType != Disease.EDiseaseType.NEURAX) ? (disease2.totalInfected + disease2.totalDead) : (disease2.totalControlledInfected + disease2.totalKilled)));
					if (num2 > num)
					{
						num = num2;
						winner = disease2;
					}
				}
				if (!flag2)
				{
					winner = null;
				}
				gameWon = flag2;
				if (!gameEnded)
				{
					if (diseases[0].zdayOrDone)
					{
						turnsUntilGameEnd = 5;
					}
					else
					{
						turnsUntilGameEnd = 0;
					}
				}
				else if (turnsUntilGameEnd > 0)
				{
					turnsUntilGameEnd--;
				}
				gameEnded = true;
				return true;
			}
		}
		return false;
	}

	public override void UseActiveAbility(EAbilityType abilityType, Disease disease, IList<Vector3> positions, IList<Country> targetCountries, int presetInt = -1)
	{
		UnityEngine.Debug.LogError(string.Concat("Ability ", abilityType, " not supported in MP"));
	}

	public void CreateUnscheduledFlight(Disease disease, IList<Vector3> positions, IList<Country> targetCountries, int infected)
	{
		(disease as MPDisease).RecordActiveAbilityUse(EAbilityType.unscheduled_flight);
		Vehicle vehicle = Vehicle.Create();
		vehicle.delay = 0f;
		vehicle.type = Vehicle.EVehicleType.Airplane;
		vehicle.subType = Vehicle.EVehicleSubType.Unscheduled;
		vehicle.actingDisease = disease;
		vehicle.SetRoute(targetCountries[0], targetCountries[1], positions[0], positions[1]);
		UnityEngine.Debug.Log("MPWorld.CreateUnscheduled [1]: " + infected + "  for: " + disease.name + ", from:" + targetCountries[0].name + ", to:" + targetCountries[1].name);
		vehicle.AddInfected(disease, infected);
		for (int i = 0; i < World.instance.diseases.Count; i++)
		{
			Disease disease2 = World.instance.diseases[i];
			if (disease2 != disease)
			{
				LocalDisease localDisease = targetCountries[0].GetLocalDisease(disease2);
				long uninfected = localDisease.uninfected;
				if (uninfected < infected)
				{
					long num = infected - uninfected;
					UnityEngine.Debug.Log("MPWorld.CreateUnscheduled [2]: " + infected + "  for: " + disease2.name + ", from:" + targetCountries[0].name + ", to:" + targetCountries[1].name);
					vehicle.AddInfected(disease2, (int)num);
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

	public override void StartSimulation()
	{
		for (int i = 0; i < diseases.Count; i++)
		{
			diseases[i].FindSuperCureCountry();
		}
		UnityEngine.Debug.Log("INITIALISE DISEASES");
		MPDiseaseData[] array = new MPDiseaseData[diseases.Count];
		MPCountryData[] array2 = new MPCountryData[countries.Count];
		MPLocalDiseaseData[] array3 = new MPLocalDiseaseData[diseases.Count * countries.Count];
		for (int j = 0; j < diseases.Count; j++)
		{
			MPDisease mPDisease = (MPDisease)diseases[j];
			UnityEngine.Debug.Log(string.Concat("---d: ", mPDisease.diseaseType, ", d.totalInfected:", mPDisease.totalInfected));
			array[j] = mPDisease.mData;
			for (int k = 0; k < countries.Count; k++)
			{
				MPCountry mPCountry = (MPCountry)countries[k];
				if (j == 0)
				{
					array2[k] = mPCountry.mData;
				}
				MPLocalDisease mPLocalDisease = (MPLocalDisease)mPDisease.GetLocalDisease(mPCountry);
				array3[j * countries.Count + k] = mPLocalDisease.mData;
			}
		}
		UnityEngine.Debug.Log("SETTING DISEASES: " + array.Length);
		MPDiseaseExternal.SetDiseases(array);
		UnityEngine.Debug.Log("SETTING COUNTRIES: " + array2.Length);
		MPDiseaseExternal.SetCountries(array2);
		UnityEngine.Debug.Log("SETTING LOCAL DISEASES: " + array3.Length);
		MPDiseaseExternal.SetLocalDiseases(array3);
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
			UnityEngine.Debug.Log("______forDisease:" + forDisease.totalInfected);
		}
	}

	public void UpdateNexus(Disease disease, Country country)
	{
		if (nexusCountries.Contains(country))
		{
			updatedNexuses[disease] = country as MPCountry;
		}
	}

	public void TryCreateNexusDNABubble(Disease disease, Country country)
	{
		if (nexusCountries.Contains(country))
		{
			activeNexuses[disease] = country as MPCountry;
		}
	}
}
