// Extracted from Monolith
public class StandardGame : IGame
{
	public override Disease GetMyDisease()
	{
		return CGameManager.localPlayerInfo.disease;
	}

	public override Disease GetTheirDisease()
	{
		return null;
	}

	public override World CreateWorld()
	{
		return new SPWorld();
	}

	public override void StartGame()
	{
		if (!base.IsReplayActive)
		{
			Analytics.Event("Disease Type", world.diseases[0].diseaseType.ToString());
			Analytics.Event("Game Difficulty", world.diseases[0].difficulty.ToString());
			if (world.diseases[0].name != RandomNameGenerator.lastRandomName)
			{
				Analytics.Event("Disease Name", world.diseases[0].name);
			}
			if (base.CurrentLoadedScenario != null)
			{
				Analytics.Event("Scenario", base.CurrentLoadedScenario.scenarioInformation.id);
			}
		}
		base.StartGame();
	}

	public override void EndGame(EndGameReason reason)
	{
		CUIManager.Unlock unlocked = default(CUIManager.Unlock);
		gameState = GameState.EndGame;
		IPlayerInfo player = CGameManager.localPlayerInfo;
		player.playerStats.SP_Lifetime_Infected += player.disease.accumulatedInfections;
		player.playerStats.SP_Lifetime_Killed += player.disease.totalKilled;
		player.playerStats.SP_Lifetime_Cured += player.disease.accumulatedCures;
		player.playerStats.SP_Lifetime_Zombies += player.disease.accumulatedZombies;
		player.playerStats.SP_Lifetime_Apes += player.disease.accumulatedIntelligentApes;
		player.playerStats.SP_Lifetime_DNA_Spent += player.disease.evoPointsSpent;
		player.playerStats.SP_Lifetime_Bubbles_Popped += player.disease.bubblesPopped;
		FieldInfo[] fields = typeof(PlayerStats).GetFields();
		int num = 3 + player.disease.genes.Count;
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (num == 0)
			{
				break;
			}
			if (fieldInfo.Name == "SP_Start_Country_" + player.disease.nexus.id)
			{
				fieldInfo.SetValue(player.playerStats, (int)fieldInfo.GetValue(player.playerStats) + 1);
				num--;
				continue;
			}
			if (fieldInfo.Name == "SP_DISEASE_" + player.disease.diseaseType)
			{
				fieldInfo.SetValue(player.playerStats, (int)fieldInfo.GetValue(player.playerStats) + 1);
				num--;
				continue;
			}
			if (base.CurrentLoadedScenario != null && base.CurrentLoadedScenario.scenarioInformation != null && fieldInfo.Name == "SP_Scenario_" + base.CurrentLoadedScenario.scenarioInformation.id)
			{
				fieldInfo.SetValue(player.playerStats, (int)fieldInfo.GetValue(player.playerStats) + 1);
				num--;
				continue;
			}
			foreach (Gene gene2 in player.disease.genes)
			{
				if (fieldInfo.Name == "SP_GENE_" + gene2.id)
				{
					fieldInfo.SetValue(player.playerStats, (int)fieldInfo.GetValue(player.playerStats) + 1);
					num--;
				}
			}
		}
		int num2 = Mathf.FloorToInt(Time.realtimeSinceStartup - timeGameSessionStarted);
		UnityEngine.Debug.Log("GAME END, GameTime: " + num2);
		if (world.gameWon)
		{
			if (!isGameSessionInterrupted)
			{
				Analytics.Event("Win Game Time", num2.ToString());
			}
			Analytics.Event("Win Game Turns", world.DiseaseTurn.ToString());
			Analytics.Event("Win Disease Type", world.diseases[0].diseaseType.ToString());
			Analytics.Event("Win Game Difficulty", world.diseases[0].difficulty.ToString());
			player.playerStats.SP_Lifetime_Games_Won++;
			player.playerStats.SP_Quickest_Win = ((player.playerStats.SP_Quickest_Win <= 0) ? num2 : Mathf.Min(num2, player.playerStats.SP_Quickest_Win));
			if (player.disease.numCheats == 0 && base.CurrentLoadedScenario == null)
			{
				CGameManager.AwardAchievement(EAchievement.A_TheEndPlague);
				if (player.disease.diseaseType == Disease.EDiseaseType.NEURAX)
				{
					if (player.disease.daysToGameWin <= 0)
					{
						CGameManager.AwardAchievement(EAchievement.A_AssumingDirectControlPC);
					}
					else
					{
						CGameManager.AwardAchievement(EAchievement.A_WormFood);
					}
				}
				else if (player.disease.diseaseType == Disease.EDiseaseType.NECROA)
				{
					if (!player.disease.zday && !player.disease.zdayDone)
					{
						CGameManager.AwardAchievement(EAchievement.A_NotAnotherZombieGame);
					}
					else
					{
						CGameManager.AwardAchievement(EAchievement.A_TheGloriousDead);
					}
				}
				else if (player.disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
				{
					if (!player.disease.IsTechEvolved("shadow_slaves"))
					{
						CGameManager.AwardAchievement(EAchievement.A_sadomasicist);
					}
				}
				else if (player.disease.diseaseType == Disease.EDiseaseType.BACTERIA && world.DiseaseTurn < 366 && string.IsNullOrEmpty(player.disease.scenario))
				{
					CGameManager.AwardAchievement(EAchievement.A_InsaneBolt);
				}
				else if (player.disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
				{
					if (player.disease.apeTotalInfected > 10f)
					{
						CGameManager.AwardAchievement(EAchievement.A_apeswillrise);
					}
					if (player.disease.nexus.id == "greenland")
					{
						CGameManager.AwardAchievement(EAchievement.A_anapeisforlife);
					}
					if (player.disease.noIdeaFlag == 1)
					{
						CGameManager.AwardAchievement(EAchievement.A_noidea);
					}
					if (player.disease.difficulty == 3)
					{
						CGameManager.AwardAchievement(EAchievement.A_simianmaster);
					}
				}
				if (player.disease.isSpeedRun && string.IsNullOrEmpty(player.disease.scenario))
				{
					if (player.disease.CheckTurn() && player.disease.CheckEvo() && world.CheckDiseaseTurn())
					{
						CGameManager.scores.AddScore(new IScores.Score(player.disease.name, player.disease.turnNumber, 0, CGameManager.gameType, CGameManager.localPlayerInfo.disease.diseaseType, string.Empty));
					}
				}
				else if (string.IsNullOrEmpty(player.disease.scenario))
				{
					if (player.disease.CheckEvo())
					{
						CGameManager.scores.AddScore(new IScores.Score(player.disease.name, player.disease.GetScore(won: true, scenario: false), 0, CGameManager.gameType, CGameManager.localPlayerInfo.disease.diseaseType, string.Empty));
						CGameManager.scores.AddScore(new IScores.Score(player.disease.name, player.disease.turnNumber, 0, GameType.SpeedRun, CGameManager.localPlayerInfo.disease.diseaseType, string.Empty));
					}
					if (player.GetDiseaseCompletion(player.disease.diseaseType) < player.disease.difficulty)
					{
						player.SetDiseaseCompletion(player.disease.diseaseType, player.disease.difficulty);
					}
					if (player.disease.difficulty >= 1 || COptionsManager.instance.mbPityMode)
					{
						Disease.EDiseaseType? diseaseNext = CGameManager.GetDiseaseNext(player.disease.diseaseType);
						CGameManager.AwardDiseaseCompletionAchievement(player.disease.diseaseType, player.disease.difficulty >= 3);
						if (diseaseNext.HasValue && !player.GetDiseaseUnlocked(diseaseNext.Value))
						{
							unlocked.gameType = CGameManager.gameType;
							unlocked.disease = diseaseNext.Value;
							player.SetDiseaseUnlocked(diseaseNext.Value);
						}
					}
					bool flag = true;
					bool flag2 = true;
					bool flag3 = true;
					Disease.EDiseaseType[] array2 = (Disease.EDiseaseType[])Enum.GetValues(typeof(Disease.EDiseaseType));
					Disease.EDiseaseType[] array3 = array2;
					foreach (Disease.EDiseaseType eDiseaseType in array3)
					{
						if (eDiseaseType == Disease.EDiseaseType.TUTORIAL)
						{
							continue;
						}
						int diseaseCompletion = player.GetDiseaseCompletion(eDiseaseType);
						if (diseaseCompletion < 3)
						{
							flag3 = false;
						}
						if (eDiseaseType != Disease.EDiseaseType.SIMIAN_FLU && eDiseaseType != Disease.EDiseaseType.TUTORIAL)
						{
							if (diseaseCompletion < 2)
							{
								flag2 = false;
							}
							if (diseaseCompletion < 1)
							{
								flag = false;
							}
						}
					}
					if (flag2)
					{
						player.SetIntStat("UNLOCK_MEGA_CHEATS", 1);
					}
					if (flag)
					{
						player.SetIntStat("UNLOCK_BRUTAL_CHEATS", 1);
						CGameManager.AwardAchievement(EAchievement.A_UnlockCheats);
					}
					if (flag3)
					{
						CGameManager.AwardAchievement(EAchievement.A_Disease_Master);
					}
					List<Gene.EGeneCategory> list = new List<Gene.EGeneCategory>(Enum.GetValues(typeof(Gene.EGeneCategory)) as Gene.EGeneCategory[]);
					if (player.disease.diseaseType == Disease.EDiseaseType.NECROA)
					{
						list.Remove(Gene.EGeneCategory.evolve);
						list.Remove(Gene.EGeneCategory.simian1);
						list.Remove(Gene.EGeneCategory.simian2);
						list.Remove(Gene.EGeneCategory.blood);
						list.Remove(Gene.EGeneCategory.flight);
						list.Remove(Gene.EGeneCategory.shadow);
					}
					else if (player.disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
					{
						list.Remove(Gene.EGeneCategory.evolve);
						list.Remove(Gene.EGeneCategory.zombie);
						list.Remove(Gene.EGeneCategory.mutation);
						list.Remove(Gene.EGeneCategory.blood);
						list.Remove(Gene.EGeneCategory.flight);
						list.Remove(Gene.EGeneCategory.shadow);
					}
					else if (player.disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
					{
						list.Remove(Gene.EGeneCategory.zombie);
						list.Remove(Gene.EGeneCategory.simian1);
						list.Remove(Gene.EGeneCategory.simian2);
						list.Remove(Gene.EGeneCategory.evolve);
						list.Remove(Gene.EGeneCategory.mutation);
						list.Remove(Gene.EGeneCategory.dna);
					}
					else
					{
						list.Remove(Gene.EGeneCategory.zombie);
						list.Remove(Gene.EGeneCategory.simian1);
						list.Remove(Gene.EGeneCategory.simian2);
						list.Remove(Gene.EGeneCategory.blood);
						list.Remove(Gene.EGeneCategory.flight);
						list.Remove(Gene.EGeneCategory.shadow);
					}
					IDictionary<Gene.EGeneCategory, List<Gene>> dictionary = new Dictionary<Gene.EGeneCategory, List<Gene>>();
					foreach (Gene.EGeneCategory cat in list)
					{
						List<Gene> list2 = availableGenes.FindAll((Gene a) => a.geneCategory == cat && !player.GetGeneUnlocked(a));
						if (list2.Count > 0)
						{
							list2.Sort((Gene a, Gene b) => a.techLevel.CompareTo(b.techLevel));
							dictionary[cat] = list2;
						}
					}
					list = new List<Gene.EGeneCategory>(dictionary.Keys);
					if (list.Count > 0)
					{
						Gene gene = dictionary[list[ModelUtils.IntRand(0, list.Count - 1)]][0];
						player.SetGeneUnlocked(gene);
						unlocked.gene = gene;
						unlocked.gameType = CGameManager.gameType;
					}
				}
			}
			else if (player.disease.numCheats == 0 && base.CurrentLoadedScenario != null && base.CurrentLoadedScenario.isOfficial)
			{
				if (player.disease.scenario == "frozen_virus" && player.disease.daysToGameWin <= 0)
				{
					CGameManager.AwardAchievement(EAchievement.A_WhoNeedsBrains);
				}
			}
			else if (player.disease.numCheats == 1)
			{
				Disease.ECheatType eCheatType = player.disease.GetCheats()[0];
				player.UpdateCheatProgress(eCheatType, player.disease.difficulty, player.disease.diseaseType);
				if (eCheatType == Disease.ECheatType.SHUFFLE)
				{
					if (player.disease.difficulty >= 3)
					{
						player.IncrementAchievementStat(EAchievement.A_MegabrutalShuffle, 1, 5);
					}
					if (player.disease.difficulty >= 1)
					{
						player.IncrementAchievementStat(EAchievement.A_NormalShuffle, 1, 5);
					}
				}
				if (eCheatType == Disease.ECheatType.LUCKY_DIP)
				{
					if (player.disease.difficulty >= 3)
					{
						player.IncrementAchievementStat(EAchievement.A_LotteryWinner, 1, 5);
					}
					if (player.disease.difficulty >= 1)
					{
						player.IncrementAchievementStat(EAchievement.A_Bingo, 1, 5);
					}
				}
				CNetworkManager.network.SaveLocalPlayerData();
			}
		}
		else
		{
			if (!isGameSessionInterrupted)
			{
				Analytics.Event("Lose Game Time", Mathf.FloorToInt(Time.realtimeSinceStartup - timeGameSessionStarted).ToString());
			}
			Analytics.Event("Lose Game Turns", world.DiseaseTurn.ToString());
			Analytics.Event("Lose Disease Type", world.diseases[0].diseaseType.ToString());
			Analytics.Event("Lose Game Difficulty", world.diseases[0].difficulty.ToString());
			player.playerStats.SP_Quickest_Loss = ((player.playerStats.SP_Quickest_Loss <= 0) ? num2 : Mathf.Min(num2, player.playerStats.SP_Quickest_Loss));
			if (player.disease.CheckEvo() && CGameManager.gameType == GameType.Classic)
			{
				CGameManager.scores.AddScore(new IScores.Score(player.disease.name, player.disease.GetScore(won: false, scenario: false), 0, CGameManager.gameType, CGameManager.localPlayerInfo.disease.diseaseType, string.Empty));
			}
		}
		if (base.CurrentLoadedScenario != null && player.disease.numCheats == 0)
		{
			int score = player.disease.GetScore(world.gameWon, scenario: true);
			if (base.CurrentLoadedScenario.isOfficial)
			{
				CGameManager.scores.AddScore(new IScores.Score(player.disease.name, score, 0, CGameManager.gameType, CGameManager.localPlayerInfo.disease.diseaseType, base.CurrentLoadedScenario.scenarioInformation.id));
			}
			if (world.gameWon)
			{
				int num3 = 0;
				int[] scenarioRatingBands = CGameManager.ScenarioRatingBands;
				for (int num4 = scenarioRatingBands.Length - 1; num4 >= 0; num4--)
				{
					if (score > scenarioRatingBands[num4])
					{
						num3 = num4 + 1;
						break;
					}
				}
				if (base.CurrentLoadedScenario.isOfficial)
				{
					player.SetScenarioRating(base.CurrentLoadedScenario.scenarioInformation, player.disease.difficulty, player.disease.diseaseType, num3);
					if (CGameManager.DefaultScenarios.Contains(base.CurrentLoadedScenario.scenarioInformation.id))
					{
						CGameManager.UnlockAllScenariosForPlayer();
					}
					if (num3 >= 3)
					{
						string id = base.CurrentLoadedScenario.scenarioInformation.id;
						bool mega = player.CompletedEveryDiseaseInScenarioWith3Biohazards(base.CurrentLoadedScenario.scenarioInformation);
						CGameManager.AwardScenarioCompletionAchievement(id, mega);
					}
					bool flag4 = true;
					foreach (ScenarioInformation officialScenario in CGameManager.OfficialScenarios)
					{
						if (player.GetScenarioRating(officialScenario, 0) < 3)
						{
							flag4 = false;
						}
					}
					if (flag4)
					{
						CGameManager.AwardAchievement(EAchievement.A_Scenario_Master);
					}
				}
			}
		}
		CGameManager.CheckUnlockedAll();
		CNetworkManager.network.SaveLocalPlayerData();
		CInterfaceManager.instance.EndGame(CGameManager.gameType, world.gameWon, world.winner, world.gameEndResult, unlocked);
	}

	public override ISaves.SaveMetaData SaveGame(int slotID)
	{
		ISaves.SaveMetaData saveMetaData = new ISaves.SaveMetaData();
		Disease disease = world.diseases[0];
		saveMetaData.difficulty = disease.difficulty;
		saveMetaData.diseaseName = disease.name;
		saveMetaData.gameTurn = disease.turnNumber;
		saveMetaData.curePercent = Mathf.CeilToInt(Mathf.Clamp01(disease.cureCompletePercent) * 100f);
		saveMetaData.deadPercent = Mathf.CeilToInt(disease.globalDeadPercent * 100f);
		saveMetaData.infectedPercent = Mathf.CeilToInt(disease.globalInfectedPercent * 100f);
		saveMetaData.saveSlot = slotID;
		saveMetaData.diseaseType = disease.diseaseType;
		saveMetaData.gameType = CGameManager.gameType;
		if (base.CurrentLoadedScenario == null)
		{
			saveMetaData.scenario = string.Empty;
			saveMetaData.publishID = 0uL;
		}
		else
		{
			saveMetaData.scenario = base.CurrentLoadedScenario.scenarioInformation.id;
			if (base.CurrentLoadedScenario.fromNdemic)
			{
				saveMetaData.scenario = "NDEMIC:" + base.CurrentLoadedScenario.filename;
			}
			if (ulong.TryParse(base.CurrentLoadedScenario.scenarioInformation.id, out var result))
			{
				saveMetaData.publishID = result;
			}
		}
		UnityEngine.Debug.Log("SAVING: " + slotID + " scenario: " + saveMetaData.scenario);
		string serializedGameState = GetSerializedGameState();
		string text = " ";
		if (replayData.hasData)
		{
			text = GameSerializer.SerializeReplay(replayData);
		}
		CGameManager.saves.SaveGame(serializedGameState, CInterfaceManager.instance.GetWorldScreenshot(), saveMetaData, text);
		serializedGameState = null;
		GC.Collect();
		return saveMetaData;
	}

	public override void SetSpeed(int gameSpeed)
	{
		wantedSpeed = gameSpeed;
		CGameManager.localPlayerInfo.gameSpeed = gameSpeed;
		bool flag = false;
		if (base.actualSpeed != gameSpeed)
		{
			flag = true;
		}
		base.actualSpeed = gameSpeed;
		if (flag)
		{
			CGameManager.GameSpeedChanged(wantedSpeed);
		}
	}

	public override bool ChooseCountry(string countryID, bool isTimeout = false)
	{
		if (base.ChooseCountry(countryID))
		{
			StartGame();
			return true;
		}
		return false;
	}

	public override void UpdateAchievements()
	{
		if (CGameManager.localPlayerInfo.disease.numCheats == 0)
		{
			bool flag = false;
			foreach (EAchievement achievement in world.achievements)
			{
				if (CGameManager.AwardAchievement(achievement))
				{
					flag = true;
				}
			}
			if (flag)
			{
				CNetworkManager.network.SaveLocalPlayerData();
			}
		}
		world.ClearAchievements();
	}

	public override void CreateUnscheduledFlight(Country fromCountry, Country toCountry, Disease disease, Vector3 sourcePosition, Vector3 endPosition)
	{
		UnityEngine.Debug.LogError("Unscheduled flight not available in single player.");
	}
}
