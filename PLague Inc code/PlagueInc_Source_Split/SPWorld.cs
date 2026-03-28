// Extracted from Monolith
public class SPWorld : World, ITutorial
{
	private int turnsToTrigger3B;

	private int turnsToTrigger5A;

	private int turnsToTrigger7A;

	private int turnsToTrigger8A;

	private int turnsToTrigger9A;

	private int turnsToTrigger10A;

	private int turnsToTrigger11A;

	private int turnsToTrigger19A;

	private int turnsToTrigger22A;

	private int turnsToTrigger25A;

	private int turnsToTrigger27A;

	public override Disease CreateDisease()
	{
		return new SPDisease();
	}

	public override Country CreateCountry()
	{
		return new SPCountry();
	}

	public override void AddBonusIcon(BonusIcon bonusIcon)
	{
		if (CGameManager.gameType != IGame.GameType.Tutorial || GetTotalInfected() >= 2)
		{
			base.AddBonusIcon(bonusIcon);
		}
	}

	public override void DoGameUpdate(int turn)
	{
		base.DiseaseTurn = turn;
		Disease disease = diseases[0];
		if (CGameManager.gameType == IGame.GameType.Tutorial && TutorialSystem.Instance.TutorialState == 1)
		{
			if (GetTotalInfected() >= 2 && !TutorialSystem.IsModuleActive("3B") && !TutorialSystem.IsModuleComplete("3B"))
			{
				SPDisease diseaseData2 = (SPDisease)GetDisease(0);
				diseaseData2.numInfectBubblesWithoutTouch++;
				Country country = countries.Find((Country c) => diseaseData2.GetLocalDisease(c).allInfected > 0);
				BonusIcon bonusIcon = new BonusIcon(diseaseData2, country, BonusIcon.EBonusIconType.INFECT);
				bonusIcon.delay = 0f;
				AddBonusIcon(bonusIcon);
				CGameManager.SetPaused(state: true, forced: true);
				TutorialSystem.CheckModule(() => true, "3B");
			}
			if (turnsToTrigger5A != -1 && turnsToTrigger5A == base.DiseaseTurn)
			{
				SPDisease diseaseData = (SPDisease)GetDisease(0);
				diseaseData.numDNABubbles++;
				diseaseData.numDNABubblesWithoutTouch++;
				diseaseData.dnaBubbleShowing = true;
				Country country2 = countries.Find((Country c) => diseaseData.GetLocalDisease(c).allInfected > 0);
				AddBonusIcon(new BonusIcon(diseaseData, country2, BonusIcon.EBonusIconType.DNA));
				TutorialSystem.CheckModule(() => true, "5A");
				turnsToTrigger5A = -1;
			}
			if (turnsToTrigger7A != -1 && turnsToTrigger7A == base.DiseaseTurn)
			{
				TutorialSystem.CheckModule(() => true, "7A", updateSection: true);
				turnsToTrigger7A = -1;
			}
			else if (turnsToTrigger8A != -1 && turnsToTrigger8A == base.DiseaseTurn)
			{
				CGameManager.SetPaused(state: true, forced: true);
				TutorialSystem.CheckModule(() => true, "8A");
				turnsToTrigger8A = -1;
			}
			else if (turnsToTrigger9A != -1 && turnsToTrigger9A == base.DiseaseTurn)
			{
				CGameManager.SetPaused(state: true, forced: true);
				TutorialSystem.CheckModule(() => true, "9A");
				turnsToTrigger9A = -1;
			}
			else if (turnsToTrigger11A != -1 && turnsToTrigger11A == base.DiseaseTurn && !TutorialSystem.IsModuleActive(string.Empty) && TutorialSystem.IsModuleSectionComplete("Controlling Time/Pausing") && !TutorialSystem.IsModuleSectionComplete("Evolving a Tech"))
			{
				TutorialSystem.CheckModule(() => true, "11A", updateSection: true);
				turnsToTrigger11A = -1;
			}
			else if (turnsToTrigger19A != -1 && turnsToTrigger19A == base.DiseaseTurn && !TutorialSystem.IsModuleActive(string.Empty))
			{
				if (GetTotalInfected() >= 500000)
				{
					TutorialSystem.CheckModule(() => true, "19A", updateSection: true);
					turnsToTrigger19A = -1;
				}
				else
				{
					turnsToTrigger19A = base.DiseaseTurn + 10;
				}
			}
			else if (turnsToTrigger22A != -1 && turnsToTrigger22A == base.DiseaseTurn && !TutorialSystem.IsModuleActive(string.Empty) && !TutorialSystem.IsModuleSectionComplete("ZoomIn/Out"))
			{
				if (Camera_Zoom.instance != null && Camera_Zoom.instance.ZoomFactor <= 0.5f)
				{
					TutorialSystem.MarkModuleComplete("22A");
					TutorialSystem.CheckModule(() => true, "23A", updateSection: true);
				}
				else if (Camera_Zoom.instance != null && Camera_Zoom.instance.ZoomFactor > 0.5f)
				{
					TutorialSystem.CheckModule(() => true, "22A", updateSection: true);
				}
				turnsToTrigger22A = -1;
			}
			else if (turnsToTrigger25A != -1 && turnsToTrigger25A == base.DiseaseTurn && !TutorialSystem.IsModuleActive(string.Empty) && !TutorialSystem.IsModuleSectionComplete("News Screen"))
			{
				CGameManager.SetPaused(state: true, forced: true);
				TutorialSystem.CheckModule(() => true, "25A", updateSection: true);
				turnsToTrigger25A = -1;
			}
			else if (turnsToTrigger27A != -1 && turnsToTrigger27A == base.DiseaseTurn && !TutorialSystem.IsModuleComplete("27A"))
			{
				TutorialSystem.SetLocalisedDictionary("29A", new Dictionary<string, string> { 
				{
					"disease",
					diseases[0].name
				} });
				CGameManager.SetPaused(state: true, forced: true);
				TutorialSystem.CheckModule(() => true, "27A", updateSection: true);
				turnsToTrigger27A = -1;
			}
		}
		if (base.DiseaseTurn > 10)
		{
			bool flag = true;
			bool flag2 = false;
			bool zombieWin = false;
			bool zombieLoss = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			if (!string.IsNullOrEmpty(disease.victoryTechId) && disease.IsTechEvolved(disease.victoryTechId) && disease.daysToGameWin > 10 && disease.totalInfected >= 1 && disease.totalHealthy < 1 && !disease.cureFlag && disease.recentEventCounter > 5)
			{
				flag3 = true;
				disease.daysToGameWin = 3;
				ShowGameEndMessage(disease);
			}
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
				}
				else if (disease.totalInfected == 0L && disease.totalZombie == 0L)
				{
					zombieLoss = true;
				}
				else
				{
					flag = false;
				}
			}
			else if (disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
			{
				flag4 = disease.totalHealthy < 1 && (disease.totalInfected < 1 || disease.shadowDayDone);
				flag5 = disease.totalInfected == 0L && disease.totalZombie == 0L && disease.vampireHordeStash == 0;
				if (disease.daysToGameWin <= 0)
				{
					flag2 = true;
					flag = true;
				}
				else
				{
					flag = flag4 || flag5;
					flag2 = flag4;
				}
			}
			else if (disease.totalInfected < 3 && disease.totalHealthy < 3)
			{
				flag2 = true;
			}
			else if (disease.daysToGameWin <= 0)
			{
				flag2 = true;
			}
			else if (disease.totalInfected > 0)
			{
				flag = false;
			}
			bool flag6 = false;
			if (!flag2 && trackedHordes.Count > 0)
			{
				flag6 = true;
			}
			if (flag && !flag6)
			{
				long num = -1L;
				if (disease.zdayOrDone)
				{
					disease.zombieWin = zombieWin;
					disease.zombieLoss = zombieLoss;
				}
				if (disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
				{
					disease.vampireWin = flag4;
					disease.vampireLoss = flag5;
				}
				long num2 = 0L;
				num2 = (flag3 ? ((!disease.IsTechEvolved(disease.victoryTechId)) ? disease.totalKilled : (disease.totalControlledInfected + disease.totalKilled)) : ((disease.diseaseType != Disease.EDiseaseType.NEURAX) ? (disease.totalKilled + disease.totalZombie) : (disease.totalControlledInfected + disease.totalKilled)));
				if (num2 > num)
				{
					num = num2;
					winner = disease;
				}
				if (!flag2)
				{
					winner = null;
				}
				gameWon = flag2;
				if (!gameEnded)
				{
					if (disease.zdayOrDone)
					{
						turnsUntilGameEnd = 5;
					}
					else if (disease.isVampire)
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
				return;
			}
		}
		disease.turnNumber = base.DiseaseTurn;
		disease.recentEventCounter++;
		disease.GameUpdate();
	}

	public override void UseActiveAbility(EAbilityType abilityType, Disease disease, IList<Vector3> positions, IList<Country> targetCountries, int presetInt = -1)
	{
		switch (abilityType)
		{
		case EAbilityType.zombie_horde:
		{
			int activeAbilityCost = CGameManager.GetActiveAbilityCost(abilityType, disease);
			disease.SpendEvoPoints(activeAbilityCost);
			Vehicle vehicle4 = Vehicle.Create();
			vehicle4.type = Vehicle.EVehicleType.ZombieHorde;
			vehicle4.subType = Vehicle.EVehicleSubType.Normal;
			vehicle4.SetRoute(targetCountries[0], targetCountries[1], positions[0], positions[1]);
			LocalDisease localDisease5 = targetCountries[0].GetLocalDisease(disease);
			int num4 = 0;
			if (presetInt >= 0)
			{
				num4 = presetInt;
			}
			else
			{
				float num5 = disease.hordeSize * ModelUtils.FloatRand(0.5f, 2f);
				if (num5 > (float)localDisease5.zombie * 0.75f)
				{
					num5 = Mathf.Max(1f, (float)localDisease5.zombie * 0.45f);
				}
				num4 = Mathf.FloorToInt(num5);
			}
			if (!CGameManager.game.IsReplayActive)
			{
				CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.ZOMBIE_HORDE, World.instance.DiseaseTurn, World.instance.eventTurn, disease, targetCountries[0].id + ":" + targetCountries[1].id + ":" + num4);
			}
			vehicle4.AddZombies(disease, num4);
			AddVehicle(vehicle4);
			TrackHorde(vehicle4);
			break;
		}
		case EAbilityType.neurax:
		{
			Vehicle vehicle2 = Vehicle.Create();
			vehicle2.type = Vehicle.EVehicleType.Airplane;
			vehicle2.subType = Vehicle.EVehicleSubType.Neurax;
			vehicle2.SetRoute(targetCountries[0], targetCountries[1], positions[0], positions[1]);
			LocalDisease localDisease3 = targetCountries[0].GetLocalDisease(disease);
			int num = 0;
			num = ((presetInt < 0) ? Mathf.FloorToInt(Mathf.Min(localDisease3.infectedPercent * (float)ModelUtils.IntRand(5, 1000) + 4f, localDisease3.infectedPopulation / 4)) : presetInt);
			vehicle2.AddInfected(disease, num);
			if (!CGameManager.game.IsReplayActive)
			{
				CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.NEURAX_PLANE, World.instance.DiseaseTurn, World.instance.eventTurn, disease, targetCountries[0].id + ":" + targetCountries[1].id + ":" + num);
			}
			AddVehicle(vehicle2);
			break;
		}
		case EAbilityType.move:
		{
			Vehicle vehicle3 = Vehicle.Create();
			vehicle3.type = Vehicle.EVehicleType.ZombieHorde;
			Country country3 = targetCountries[0];
			Country d = targetCountries[1];
			AddAchievement(EAchievement.A_thetraveller);
			if (country3.hasApeColony)
			{
				country3.ChangeApeColonyStateF(EApeColonyState.APE_COLONY_NONE);
				vehicle3.subType = Vehicle.EVehicleSubType.ApeHorde;
			}
			else
			{
				vehicle3.subType = Vehicle.EVehicleSubType.ApeHordeNoColony;
			}
			vehicle3.SetRoute(country3, d, positions[0], positions[1]);
			country3.apeHordeMoving = true;
			LocalDisease localDisease4 = country3.GetLocalDisease(disease);
			localDisease4.apeStatusRampage = 0;
			localDisease4.apeRampageCounter = 0;
			long apeInfectedPopulation = localDisease4.apeInfectedPopulation;
			long num2 = apeInfectedPopulation + localDisease4.apeHealthyPopulation + localDisease4.apeDeadPopulation;
			if (num2 < 1)
			{
				num2 = 1L;
			}
			long num3 = apeInfectedPopulation / num2;
			long apeDeadPopulation = localDisease4.apeDeadPopulation;
			vehicle3.AddApes(disease, apeInfectedPopulation, apeDeadPopulation, num3);
			AddVehicle(vehicle3);
			TrackHorde(vehicle3);
			break;
		}
		case EAbilityType.create_colony:
			targetCountries[0].GetLocalDisease(disease).CreateApeColony(positions[0]);
			break;
		case EAbilityType.rampage:
			targetCountries[0].GetLocalDisease(disease).UseApeRampage();
			break;
		case EAbilityType.bloodrage:
			AddAchievement(EAchievement.A_heartofdarkness);
			targetCountries[0].GetLocalDisease(disease).UseBloodRage();
			break;
		case EAbilityType.vampiretravel:
		{
			Country country = targetCountries[0];
			Country country2 = targetCountries[1];
			Vampire closestVampire = disease.GetClosestVampire(country, positions[0]);
			if (closestVampire == null)
			{
				break;
			}
			Vehicle vehicle = Vehicle.Create();
			vehicle.type = Vehicle.EVehicleType.ZombieHorde;
			AddAchievement(EAchievement.A_batmobile);
			LocalDisease localDisease = country2.GetLocalDisease(disease);
			bool flag = disease.castleReturnSpeed > 0f && localDisease.castleState == ECastleState.CASTLE_ALIVE;
			vehicle.SetRoute(country, country2, positions[0], positions[1]);
			LocalDisease localDisease2 = country.GetLocalDisease(disease);
			vehicle.subType = ((!flag) ? Vehicle.EVehicleSubType.VampireHordeSlow : Vehicle.EVehicleSubType.VampireHordeFast);
			vehicle.actingDisease = disease;
			if (disease.vampFlyFasterLoseHealth > 0)
			{
				closestVampire.vampireHealth -= 5f;
				if (closestVampire.vampireHealth < 5f)
				{
					closestVampire.vampireHealth = 5f;
				}
			}
			vehicle.AddVampire(closestVampire);
			closestVampire.currentCountry = null;
			country.TransferPopulation(1.0, Country.EPopulationType.ZOMBIE, disease, Country.EPopulationType.NONE, 0.0);
			disease.vampireHordeStash++;
			localDisease2.localVampireActivity += 0.1f;
			AddVehicle(vehicle);
			TrackHorde(vehicle);
			break;
		}
		case EAbilityType.castle:
			targetCountries[0].GetLocalDisease(disease).CreateCastle(positions[0]);
			break;
		case EAbilityType.help:
		case EAbilityType.bubble:
		case EAbilityType.unscheduled_flight:
		case EAbilityType.immune_shock:
		case EAbilityType.benign_mimic:
		case EAbilityType.infect_boost:
		case EAbilityType.lethal_boost:
		case EAbilityType.nuke:
			break;
		}
	}

	public override void StartSimulation()
	{
		Disease disease = diseases[0];
		if (disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
		{
			Country nexus = disease.nexus;
			disease.GetLocalDisease(nexus).apeHealthyPopulation = nexus.apeOriginalPopulation;
			if (nexus.poverty && disease.difficulty > 0)
			{
				disease.wealthy -= 0.1f;
			}
			if (nexus.id == "usa")
			{
				if (disease.difficulty < 2)
				{
					disease.wealthy += 0.15f;
				}
				else if (disease.difficulty < 3)
				{
					disease.wealthy += 0.05f;
				}
			}
			if (nexus.id == "central_africa" && disease.difficulty > 1)
			{
				disease.cold -= 0.1f;
			}
			for (int i = 0; i < countries.Count; i++)
			{
				countries[i].InitialiseSimian(disease);
			}
		}
		else
		{
			disease.FindSuperCureCountry();
		}
		disease.isVampire = disease.diseaseType == Disease.EDiseaseType.VAMPIRE;
		disease.shadowDayLength = 5 + ModelUtils.IntRand(1, 10);
		disease.vdayLength = 15 + ModelUtils.IntRand(1, 10);
		disease.fortDamageBonus = -5f + (float)disease.difficulty * 0.5f;
		disease.maxVampLabs = 10 + disease.difficulty + ModelUtils.IntRand(0, 2);
		TutorialSystem.RegisterInterface(this);
		turnsToTrigger3B = -1;
		turnsToTrigger5A = -1;
		turnsToTrigger7A = -1;
		turnsToTrigger8A = -1;
		turnsToTrigger9A = -1;
		turnsToTrigger10A = -1;
		turnsToTrigger11A = -1;
		turnsToTrigger19A = -1;
		turnsToTrigger22A = -1;
		turnsToTrigger25A = -1;
		turnsToTrigger27A = -1;
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
		string name = withModule.Name;
		if (name != null)
		{
			if (<>f__switch$map7 == null)
			{
				<>f__switch$map7 = new Dictionary<string, int>(0);
			}
			if (!<>f__switch$map7.TryGetValue(name, out var _))
			{
			}
		}
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
		switch (completedModule.Name)
		{
		case "2A":
			CGameManager.SetPaused(state: true, forced: true);
			TutorialSystem.CheckModule(() => true, "3A");
			break;
		case "3A":
			turnsToTrigger3B = base.DiseaseTurn + 4;
			break;
		case "4B":
			turnsToTrigger5A = base.DiseaseTurn + 7;
			break;
		case "6A":
			turnsToTrigger7A = base.DiseaseTurn + 10;
			break;
		case "7B":
			turnsToTrigger8A = base.DiseaseTurn + 2;
			break;
		case "8A":
			turnsToTrigger9A = base.DiseaseTurn + 2;
			break;
		case "9A":
			turnsToTrigger10A = base.DiseaseTurn + 3;
			break;
		}
		if (TutorialSystem.IsModuleSectionComplete("Introduction") && TutorialSystem.IsModuleSectionComplete("Getting DNA"))
		{
			turnsToTrigger11A = base.DiseaseTurn + 9;
			turnsToTrigger19A = base.DiseaseTurn + 10;
			turnsToTrigger22A = base.DiseaseTurn + 15;
			turnsToTrigger25A = base.DiseaseTurn + 15;
		}
		if (TutorialSystem.IsModuleSectionComplete("Introduction") && TutorialSystem.IsModuleSectionComplete("Getting DNA") && TutorialSystem.IsModuleSectionComplete("Evolving a Tech") && TutorialSystem.IsModuleSectionComplete("Controlling Time/Pausing") && TutorialSystem.IsModuleSectionComplete("Infecting New Country") && TutorialSystem.IsModuleSectionComplete("Country Info") && TutorialSystem.IsModuleSectionComplete("ZoomIn/Out") && TutorialSystem.IsModuleSectionComplete("News Screen") && TutorialSystem.IsModuleSectionComplete("World/Cure") && !TutorialSystem.IsModuleSectionComplete("Free Play"))
		{
			turnsToTrigger27A = base.DiseaseTurn + 3;
		}
	}

	public void OnTutorialSkip(AurochDigital.Tutorial.Module skippedModule)
	{
	}

	public void OnTutorialModeExit(AurochDigital.Tutorial.Module currentModule)
	{
		turnsToTrigger3B = -1;
		turnsToTrigger5A = -1;
		turnsToTrigger7A = -1;
		turnsToTrigger8A = -1;
		turnsToTrigger9A = -1;
		turnsToTrigger10A = -1;
		turnsToTrigger11A = -1;
		turnsToTrigger19A = -1;
		turnsToTrigger22A = -1;
		turnsToTrigger25A = -1;
		turnsToTrigger27A = -1;
	}

	public void OnTutorialSuspend(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialResume(AurochDigital.Tutorial.Module currentModule)
	{
	}
}
[Serializable]
