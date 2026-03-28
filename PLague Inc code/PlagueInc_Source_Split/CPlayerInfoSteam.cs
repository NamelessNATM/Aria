// Extracted from Monolith
public class CPlayerInfoSteam : IPlayerInfo
{
	public CSteamID steamID;

	public string countryCode;

	public bool p2pConnected;

	[NonSerialized]
	private Dictionary<string, int> scenarioCompletionMap;

	[NonSerialized]
	private Dictionary<string, int> cheatCompletionMap;

	public int initialMultiplayerGameRanking { get; private set; }

	public override string PlayerID
	{
		get
		{
			if (steamID != CSteamID.Nil)
			{
				return ((ulong)steamID).ToString();
			}
			return string.Empty;
		}
	}

	public override void IncrementAchievementStat(EAchievement achievement, int amount, int target)
	{
		if (SteamManager.Initialized)
		{
			string pchName = string.Concat(achievement, "_COUNTER");
			int pData = 0;
			SteamUserStats.GetStat(pchName, out pData);
			SteamUserStats.SetStat(pchName, pData + amount);
			SteamUserStats.IndicateAchievementProgress(achievement.ToString(), (uint)(pData + amount), (uint)target);
		}
	}

	public override int GetIntStat(string statName)
	{
		if (SteamUserStats.GetStat(statName, out int pData))
		{
			return pData;
		}
		return -1;
	}

	public override void SetIntStat(string statName, int value)
	{
		SteamUserStats.SetStat(statName, value);
	}

	public override int UpdateIntStat(string statName, int change)
	{
		int pData = 0;
		SteamUserStats.GetStat(statName, out pData);
		pData += change;
		SteamUserStats.SetStat(statName, pData);
		return pData;
	}

	public override float GetFloatStat(string statName)
	{
		if (SteamUserStats.GetStat(statName, out float pData))
		{
			return pData;
		}
		return -1f;
	}

	public override void SetFloatStat(string statName, float value)
	{
		SteamUserStats.SetStat(statName, value);
	}

	public override float UpdateFloatStat(string statName, float change)
	{
		float pData = 0f;
		SteamUserStats.GetStat(statName, out pData);
		pData += change;
		SteamUserStats.SetStat(statName, pData);
		return pData;
	}

	public override void RequestGlobalStats()
	{
		SteamUserStats.RequestGlobalStats(0);
	}

	public override float GetGlobalFloatStat(string statName)
	{
		if (SteamUserStats.GetGlobalStat(statName, out double pData))
		{
			return (float)pData;
		}
		return 0f;
	}

	public override int GetGlobalIntStat(string statName)
	{
		if (SteamUserStats.GetGlobalStat(statName, out long pData))
		{
			return (int)pData;
		}
		return 0;
	}

	public override bool GetAchievement(EAchievement achievement)
	{
		bool pbAchieved = false;
		if (SteamManager.Initialized)
		{
			SteamUserStats.GetUserAchievement(steamID, achievement.ToString(), out pbAchieved);
		}
		return pbAchieved;
	}

	public override void SetAchievement(EAchievement achievement)
	{
		if (SteamManager.Initialized)
		{
			SteamUserStats.SetAchievement(achievement.ToString());
		}
	}

	public override int GetDiseaseCompletion(Disease.EDiseaseType diseaseType)
	{
		return GetDiseaseCompletionStatic(diseaseType);
	}

	public static int GetDiseaseCompletionStatic(Disease.EDiseaseType diseaseType)
	{
		if (SteamManager.Initialized)
		{
			int pData = 0;
			SteamUserStats.GetStat("COMPLETION_" + diseaseType, out pData);
			return pData - 1;
		}
		return -1;
	}

	public override void SetDiseaseCompletion(Disease.EDiseaseType diseaseType, int value)
	{
		if (SteamManager.Initialized)
		{
			SteamUserStats.SetStat("COMPLETION_" + diseaseType, value + 1);
		}
	}

	public override bool GetDiseaseUnlocked(Disease.EDiseaseType diseaseType)
	{
		if (diseaseType == Disease.EDiseaseType.BACTERIA)
		{
			return true;
		}
		return GetDiseaseUnlockedStatic(diseaseType);
	}

	public override bool GetMP_VS_DiseaseUnlocked(Disease.EDiseaseType diseaseType)
	{
		if (diseaseType == Disease.EDiseaseType.BACTERIA)
		{
			return true;
		}
		return GetMP_VS_DiseaseUnlockedStatic(diseaseType);
	}

	public override bool GetMP_Coop_DiseaseUnlocked(Disease.EDiseaseType diseaseType)
	{
		if (diseaseType == Disease.EDiseaseType.BACTERIA)
		{
			return true;
		}
		return GetMP_Coop_DiseaseUnlockedStatic(diseaseType);
	}

	public static bool GetDiseaseUnlockedStatic(Disease.EDiseaseType diseaseType)
	{
		if (SteamManager.Initialized)
		{
			SteamUserStats.GetStat("UNLOCK_" + diseaseType, out int pData);
			return pData != 0;
		}
		return false;
	}

	public static bool GetMP_VS_DiseaseUnlockedStatic(Disease.EDiseaseType diseaseType)
	{
		if (SteamManager.Initialized)
		{
			SteamUserStats.GetStat("UNLOCK_MP_" + diseaseType, out int pData);
			return pData != 0;
		}
		return false;
	}

	public static bool GetMP_Coop_DiseaseUnlockedStatic(Disease.EDiseaseType diseaseType)
	{
		if (SteamManager.Initialized)
		{
			SteamUserStats.GetStat("UNLOCK_MP_Coop_" + diseaseType, out int pData);
			return pData != 0;
		}
		return false;
	}

	public override bool GetCheatUnlocked(Disease.ECheatType cheatType)
	{
		IPlayerInfo localPlayerInfo = CNetworkManager.network.LocalPlayerInfo;
		switch (cheatType)
		{
		case Disease.ECheatType.SHUFFLE:
		case Disease.ECheatType.LUCKY_DIP:
		case Disease.ECheatType.DOUBLE_STRAIN:
			return localPlayerInfo.GetIntStat("UNLOCK_MEGA_CHEATS") == 1;
		default:
			return localPlayerInfo.GetIntStat("UNLOCK_BRUTAL_CHEATS") == 1;
		}
	}

	public override void SetDiseaseUnlocked(Disease.EDiseaseType diseaseType)
	{
		if (SteamManager.Initialized)
		{
			SteamUserStats.SetStat("UNLOCK_" + diseaseType, 1);
		}
	}

	public override bool GetScenarioUnlocked(string scenarioName)
	{
		return GetScenarioUnlockedStatic(scenarioName);
	}

	public static bool GetScenarioUnlockedStatic(string scenarioName)
	{
		if (SteamManager.Initialized)
		{
			int pData = 0;
			SteamUserStats.GetStat("UNLOCK_" + scenarioName, out pData);
			return pData != 0;
		}
		return false;
	}

	public override void SetScenarioUnlocked(string scenarioName)
	{
		if (SteamManager.Initialized)
		{
			SteamUserStats.SetStat("UNLOCK_" + scenarioName, 1);
		}
	}

	public static void ClearAllSteamStats()
	{
		Disease.EDiseaseType[] array = (Disease.EDiseaseType[])Enum.GetValues(typeof(Disease.EDiseaseType));
		for (int i = 0; i < array.Length; i++)
		{
			SteamUserStats.SetStat("COMPLETION_" + array[i], 0);
			SteamUserStats.SetStat("UNLOCK_MP_" + array[i].ToString().ToUpper(), 0);
			SteamUserStats.SetStat("UNLOCK_" + array[i].ToString().ToUpper(), 0);
		}
		List<Gene> list = DataImporter.ImportGenes(EncodedResources.Load("Data/Genes/genes").text);
		for (int j = 0; j < list.Count; j++)
		{
			Gene gene = list[j];
			SteamUserStats.SetStat("GENE_" + gene.id, 0);
		}
		foreach (ScenarioInformation officialScenario in CGameManager.OfficialScenarios)
		{
			SteamUserStats.SetStat("UNLOCK_" + officialScenario.id, 0);
		}
		SteamUserStats.SetStat("UNLOCK_MEGA_CHEATS", 0);
		SteamUserStats.SetStat("UNLOCK_BRUTAL_CHEATS", 0);
		CSavesSteam.DeleteCloudData("completion.dat");
	}

	public static void ClearAchievements()
	{
		EAchievement[] array = (EAchievement[])Enum.GetValues(typeof(EAchievement));
		for (int i = 0; i < array.Length; i++)
		{
			SteamUserStats.ClearAchievement(array[i].ToString());
		}
	}

	public override void SetGeneUnlocked(Gene gene)
	{
		if (SteamManager.Initialized)
		{
			SteamUserStats.SetStat("GENE_" + gene.id, 1);
		}
	}

	public override void SetMP_Coop_GeneUnlocked(Gene gene)
	{
		if (SteamManager.Initialized)
		{
			SteamUserStats.SetStat("GENE_Coop_" + gene.id, 1);
		}
	}

	public override bool GetGeneUnlocked(Gene gene)
	{
		if (SteamManager.Initialized)
		{
			int pData = 0;
			SteamUserStats.GetStat("GENE_" + gene.id, out pData);
			return pData != 0;
		}
		return false;
	}

	public override bool GetMP_Coop_GeneUnlocked(Gene gene)
	{
		if (SteamManager.Initialized)
		{
			int pData = 0;
			SteamUserStats.GetStat("GENE_Coop_" + gene.id, out pData);
			return pData != 0;
		}
		return false;
	}

	public override string GetPlayerLanguage()
	{
		UnityEngine.Debug.Log(SteamApps.GetCurrentGameLanguage());
		return CLocalisationManager.SteamLanguageConversion(SteamApps.GetCurrentGameLanguage());
	}

	public override void UpdateCheatProgress(Disease.ECheatType cheatType, int difficulty, Disease.EDiseaseType diseaseType)
	{
		if (cheatCompletionMap == null)
		{
			LoadMyCheatCompletion();
		}
		bool flag = false;
		string key = string.Concat("CheatCompletion_", cheatType, "_", difficulty);
		int num = 0;
		if (cheatCompletionMap.ContainsKey(key))
		{
			num = cheatCompletionMap[key];
		}
		flag = true;
		num++;
		cheatCompletionMap[key] = num;
		int cheatCompletion = GetCheatCompletion(cheatType);
		if (difficulty > cheatCompletion)
		{
			flag = true;
			cheatCompletionMap["CheatRating_" + cheatType] = difficulty;
		}
		cheatCompletion = GetCheatCompletion(cheatType, diseaseType);
		if (difficulty > cheatCompletion)
		{
			flag = true;
			cheatCompletionMap[string.Concat("CheatRating_", cheatType, "_", diseaseType)] = difficulty;
		}
		if (flag)
		{
			SaveMyCheatCompletion();
		}
	}

	public override int GetCheatCompletionCount(Disease.ECheatType cheatType, int difficulty)
	{
		if (cheatCompletionMap == null)
		{
			LoadMyCheatCompletion();
		}
		string key = string.Concat("CheatCompletion_", cheatType, "_", difficulty);
		return cheatCompletionMap.ContainsKey(key) ? cheatCompletionMap[key] : 0;
	}

	public override int GetCheatCompletion(Disease.ECheatType cheatType)
	{
		if (cheatCompletionMap == null)
		{
			LoadMyCheatCompletion();
		}
		string key = "CheatRating_" + cheatType;
		return (!cheatCompletionMap.ContainsKey(key)) ? (-1) : cheatCompletionMap[key];
	}

	public override int GetCheatCompletion(Disease.ECheatType cheatType, Disease.EDiseaseType diseaseType)
	{
		if (cheatCompletionMap == null)
		{
			LoadMyCheatCompletion();
		}
		string key = string.Concat("CheatRating_", cheatType, "_", diseaseType);
		return (!cheatCompletionMap.ContainsKey(key)) ? (-1) : cheatCompletionMap[key];
	}

	public override void SetScenarioRating(ScenarioInformation scenarioInformation, int difficulty, Disease.EDiseaseType diseaseType, int rating)
	{
		if (scenarioCompletionMap == null)
		{
			LoadMyScenarioCompletion();
		}
		bool flag = false;
		int scenarioRating = GetScenarioRating(scenarioInformation, difficulty);
		if (rating > scenarioRating)
		{
			flag = true;
			scenarioCompletionMap["ScenarioRating_" + scenarioInformation.scenTitle + "_" + difficulty] = rating;
		}
		int scenarioDiseaseRating = GetScenarioDiseaseRating(scenarioInformation, difficulty, diseaseType);
		if (rating > scenarioDiseaseRating)
		{
			flag = true;
			scenarioCompletionMap["ScenarioDiseaseRating_" + scenarioInformation.scenTitle + "_" + difficulty + "_" + diseaseType] = rating;
		}
		int scenarioDiseaseCompletion = GetScenarioDiseaseCompletion(scenarioInformation, diseaseType);
		if (difficulty > scenarioDiseaseCompletion)
		{
			flag = true;
			scenarioCompletionMap["ScenarioDiseaseCompletion_" + scenarioInformation.scenTitle + "_" + diseaseType] = difficulty;
		}
		if (flag)
		{
			SaveMyScenarioCompletion();
		}
	}

	public override int GetScenarioRating(ScenarioInformation scenarioInformation, int difficulty)
	{
		if (scenarioCompletionMap == null)
		{
			LoadMyScenarioCompletion();
		}
		string key = "ScenarioRating_" + scenarioInformation.scenTitle + "_" + difficulty;
		if (scenarioCompletionMap.ContainsKey(key))
		{
			return scenarioCompletionMap[key];
		}
		return 0;
	}

	public override bool GetScenarioComplete(string scenTitle)
	{
		if (scenarioCompletionMap == null)
		{
			LoadMyScenarioCompletion();
		}
		for (int i = 0; i < 4; i++)
		{
			string key = "ScenarioRating_" + scenTitle + "_" + i;
			if (scenarioCompletionMap.ContainsKey(key))
			{
				return scenarioCompletionMap[key] > 0;
			}
		}
		return false;
	}

	public override int GetScenarioDiseaseRating(ScenarioInformation scenarioInformation, int difficulty, Disease.EDiseaseType diseaseType)
	{
		if (scenarioCompletionMap == null)
		{
			LoadMyScenarioCompletion();
		}
		string key = "ScenarioDiseaseRating_" + scenarioInformation.scenTitle + "_" + difficulty + "_" + diseaseType;
		if (scenarioCompletionMap.ContainsKey(key))
		{
			return scenarioCompletionMap[key];
		}
		return 0;
	}

	public override int GetScenarioDiseaseCompletion(ScenarioInformation scenarioInformation, Disease.EDiseaseType diseaseType)
	{
		if (scenarioCompletionMap == null)
		{
			LoadMyScenarioCompletion();
		}
		string key = "ScenarioDiseaseCompletion_" + scenarioInformation.scenTitle + "_" + diseaseType;
		if (scenarioCompletionMap.ContainsKey(key))
		{
			return scenarioCompletionMap[key];
		}
		return -1;
	}

	public override void SaveMyScenarioCompletion()
	{
		if (scenarioCompletionMap == null)
		{
			LoadMyScenarioCompletion();
		}
		string text = string.Empty;
		foreach (KeyValuePair<string, int> item in scenarioCompletionMap)
		{
			text = text + CUtils.Base64Encode(item.Key + ":" + item.Value) + "\n";
		}
		CSavesSteam.SaveCloudData("completion.dat", text);
	}

	public override void LoadMyScenarioCompletion()
	{
		scenarioCompletionMap = new Dictionary<string, int>();
		string text = null;
		if (CSavesSteam.ExistsCloudData("completion.dat"))
		{
			text = CSavesSteam.LoadCloudData("completion.dat");
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split('\n');
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (!string.IsNullOrEmpty(text2))
			{
				try
				{
					string[] array3 = CUtils.Base64Decode(text2).Split(':');
					scenarioCompletionMap.Add(array3[0], int.Parse(array3[1]));
				}
				catch
				{
					UnityEngine.Debug.Log("Completion Line Load Error");
				}
			}
		}
	}

	public override void SaveMyCheatCompletion()
	{
		if (cheatCompletionMap == null)
		{
			LoadMyCheatCompletion();
		}
		string text = string.Empty;
		foreach (KeyValuePair<string, int> item in cheatCompletionMap)
		{
			text = text + CUtils.Base64Encode(item.Key + ":" + item.Value) + "\n";
		}
		CSavesSteam.SaveCloudData("cheatCompletion.dat", text);
	}

	public override void LoadMyCheatCompletion()
	{
		cheatCompletionMap = new Dictionary<string, int>();
		string text = null;
		if (CSavesSteam.ExistsCloudData("cheatCompletion.dat"))
		{
			text = CSavesSteam.LoadCloudData("cheatCompletion.dat");
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split('\n');
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (!string.IsNullOrEmpty(text2))
			{
				try
				{
					string[] array3 = CUtils.Base64Decode(text2).Split(':');
					cheatCompletionMap.Add(array3[0], int.Parse(array3[1]));
				}
				catch
				{
					UnityEngine.Debug.Log("Completion Line Load Error");
				}
			}
		}
	}

	public void PopulateMultiplayerStats()
	{
		SteamUserStats.RequestUserStats(steamID);
	}

	public override int GetMultiplayerRating()
	{
		return playerStats.MP_Rating;
	}

	public override int GetHighestMultiplayerRating(IGame.GameType gameType, int difficulty)
	{
		return gameType switch
		{
			IGame.GameType.VersusMP => playerStats.MP_HighestRating, 
			IGame.GameType.CoopMP => playerStats.MP_Coop_BestScore_v4_1, 
			_ => -1, 
		};
	}

	public override string GetHighestMultiplayerBadge(IGame.GameType gameType, int difficulty)
	{
		int highestMultiplayerRating = GetHighestMultiplayerRating(gameType, difficulty);
		int[] array = new int[5];
		switch (gameType)
		{
		case IGame.GameType.VersusMP:
		{
			array = new int[5] { 1700, 1400, 1100, 1030, 1000 };
			string text2 = "MP_Badge_Rank_0";
			for (int j = 0; j < array.Length; j++)
			{
				if (highestMultiplayerRating > array[j])
				{
					return text2 + (6 - j);
				}
			}
			return text2 + "1";
		}
		case IGame.GameType.CoopMP:
		{
			array = new int[5] { 350, 430, 600, 700, 1000 };
			string text = "MP_Badge_Rank_0";
			for (int i = 0; i < array.Length; i++)
			{
				UnityEngine.Debug.Log("highestRating:" + highestMultiplayerRating + ", ratingBounds[i]:" + array[i]);
				if (highestMultiplayerRating <= array[i])
				{
					return text + (6 - i);
				}
			}
			return text + "1";
		}
		default:
			return "MP_Badge_Rank_01";
		}
	}

	protected override void UpdateMultiplayerRating(int newRating)
	{
		playerStats.MP_Rating = newRating;
		if (newRating > playerStats.MP_HighestRating)
		{
			playerStats.MP_HighestRating = newRating;
		}
	}

	public override void RegisterCooperativeGameStart(CoopDisease myDisease, int opponentRating)
	{
		playerStats.MP_Coop_GamesPlayed++;
		switch (myDisease.diseaseType)
		{
		case Disease.EDiseaseType.BACTERIA:
			playerStats.MP_Coop_Disease_BACTERIA++;
			break;
		case Disease.EDiseaseType.VIRUS:
			playerStats.MP_Coop_Disease_VIRUS++;
			break;
		case Disease.EDiseaseType.BIO_WEAPON:
			playerStats.MP_Coop_Disease_BIO_WEAPON++;
			break;
		case Disease.EDiseaseType.FUNGUS:
			playerStats.MP_Coop_Disease_FUNGUS++;
			break;
		case Disease.EDiseaseType.PARASITE:
			playerStats.MP_Coop_Disease_PARASITE++;
			break;
		}
		if (myDisease.genes == null)
		{
			return;
		}
		foreach (Gene gene in myDisease.genes)
		{
			int pData = 0;
			SteamUserStats.GetStat("GENE_Coop_" + gene.id, out pData);
			pData++;
			SteamUserStats.SetStat("GENE_Coop_" + gene.id, pData);
		}
	}

	public override void RegisterMultiplayerGameStart(MPDisease myDisease, int opponentRating, bool isRatingGame)
	{
		UnityEngine.Debug.Log("RegisterMultiplayerGameStart - isRatingGame:" + isRatingGame);
		if (isRatingGame)
		{
			playerStats.MP_GamesPlayed++;
		}
		switch (myDisease.diseaseType)
		{
		case Disease.EDiseaseType.BACTERIA:
			playerStats.MP_Disease_BACTERIA++;
			break;
		case Disease.EDiseaseType.VIRUS:
			playerStats.MP_Disease_VIRUS++;
			break;
		case Disease.EDiseaseType.BIO_WEAPON:
			playerStats.MP_Disease_BIO_WEAPON++;
			break;
		case Disease.EDiseaseType.FUNGUS:
			playerStats.MP_Disease_FUNGUS++;
			break;
		case Disease.EDiseaseType.PARASITE:
			playerStats.MP_Disease_PARASITE++;
			break;
		}
		if (myDisease.genes != null)
		{
			foreach (Gene gene in myDisease.genes)
			{
				int pData = 0;
				SteamUserStats.GetStat("GENE_" + gene.id, out pData);
				pData++;
				SteamUserStats.SetStat("GENE_" + gene.id, pData);
			}
		}
		initialMultiplayerGameRanking = 0;
		if (isRatingGame)
		{
			int p1Rating = (initialMultiplayerGameRanking = GetMultiplayerRating());
			CalculateResult(isWin: false, ref p1Rating, opponentRating);
			UpdateMultiplayerRating(p1Rating);
		}
		CNetworkManager.network.SaveLocalPlayerData();
	}

	public override void ProcessInvalidGame(bool isRatingGame)
	{
		UnityEngine.Debug.Log("ProcessInvalidGame");
		if (isRatingGame && initialMultiplayerGameRanking > 0)
		{
			playerStats.MP_GamesPlayed--;
			UpdateMultiplayerRating(initialMultiplayerGameRanking);
			initialMultiplayerGameRanking = 0;
			CNetworkManager.network.SaveLocalPlayerData();
		}
	}

	public override void ProcessMultiplayerGameResult(Disease disease, MultiplayerGame.ResultType resultType, int opponentRating, bool isRatingGame)
	{
		UnityEngine.Debug.Log(string.Concat("ProcessMultiplayerGameResult - resultType:", resultType, ", isRatingGame:", isRatingGame, ", opponentRating:", opponentRating));
		if (resultType == MultiplayerGame.ResultType.WIN)
		{
			playerStats.MP_DiseaseUnlockCounter++;
			switch (disease.diseaseType)
			{
			case Disease.EDiseaseType.BACTERIA:
				playerStats.MP_Wins_Disease_BACTERIA++;
				break;
			case Disease.EDiseaseType.VIRUS:
				playerStats.MP_Wins_Disease_VIRUS++;
				break;
			case Disease.EDiseaseType.BIO_WEAPON:
				playerStats.MP_Wins_Disease_BIO_WEAPON++;
				break;
			case Disease.EDiseaseType.FUNGUS:
				playerStats.MP_Wins_Disease_FUNGUS++;
				break;
			case Disease.EDiseaseType.PARASITE:
				playerStats.MP_Wins_Disease_PARASITE++;
				break;
			}
		}
		if (isRatingGame)
		{
			playerStats.MP_GamesCompleted++;
			int p1Rating = initialMultiplayerGameRanking;
			switch (resultType)
			{
			case MultiplayerGame.ResultType.WIN:
				playerStats.MP_GamesWon++;
				CalculateResult(isWin: true, ref p1Rating, opponentRating);
				UpdateMultiplayerRating(p1Rating);
				break;
			case MultiplayerGame.ResultType.LOSE:
				CalculateResult(isWin: false, ref p1Rating, opponentRating);
				UpdateMultiplayerRating(p1Rating);
				break;
			case MultiplayerGame.ResultType.DRAW:
				playerStats.MP_GamesDrawn++;
				UpdateMultiplayerRating(initialMultiplayerGameRanking);
				break;
			}
			initialMultiplayerGameRanking = 0;
			CNetworkManager.network.SaveLocalPlayerData();
		}
	}

	public static void CalculateResult(bool isWin, ref int p1Rating, int p2Rating)
	{
		float num = 32f;
		if ((float)p1Rating > 2000f)
		{
			num = 24f;
		}
		else if ((float)p1Rating > 2400f)
		{
			num = 16f;
		}
		float num2 = Mathf.Pow(10f, (float)p1Rating / 400f);
		float num3 = Mathf.Pow(10f, (float)p2Rating / 400f);
		float num4 = num2 / (num2 + num3);
		float num5 = ((!isWin) ? 0f : 1f);
		int num6 = Mathf.FloorToInt(num * (num5 - num4));
		if (isWin)
		{
			num6 = Mathf.Max(1, num6);
		}
		int num7 = p1Rating + num6;
		if (isWin)
		{
			num7 = Mathf.Max(1, num7);
		}
		p1Rating = num7;
	}
}
