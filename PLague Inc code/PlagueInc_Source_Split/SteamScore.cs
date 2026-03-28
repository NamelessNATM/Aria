// Extracted from Monolith
	private class SteamScore : Score
	{
		public CSteamID steamID;

		public override string GetName()
		{
			return SteamFriends.GetFriendPersonaName(steamID);
		}

		public override Score GetBestScore(Score a)
		{
			if (a.game != game)
			{
				return this;
			}
			if (game == IGame.GameType.SpeedRun)
			{
				return (a.score >= score) ? this : a;
			}
			return (a.score <= score) ? this : a;
		}
	}

	private IDictionary<string, SteamLeaderboard_t> leaderboards = new Dictionary<string, SteamLeaderboard_t>();

	private IDictionary<ulong, string> leaderboardNames = new Dictionary<ulong, string>();

	private IDictionary<string, List<Score>> globalScores = new Dictionary<string, List<Score>>();

	private IDictionary<string, List<Score>> friendScores = new Dictionary<string, List<Score>>();

	private IDictionary<string, List<Score>> userScores = new Dictionary<string, List<Score>>();

	private ELeaderboardDataRequest processingType;

	private string loadingLeaderboard;

	private string processingLeaderboard;

	protected CallResult<LeaderboardFindResult_t> m_leaderboardFindResult;

	protected CallResult<LeaderboardScoreUploaded_t> m_leaderboardScoreUploaded;

	protected CallResult<LeaderboardScoresDownloaded_t> m_leaderboardScoresDownloaded;

	private Dictionary<string, Score> localScores;

	private int numCallbacks;

	public override void Initialise()
	{
		if (SteamManager.Initialized)
		{
			m_leaderboardFindResult = CallResult<LeaderboardFindResult_t>.Create(LeaderboardFound);
			m_leaderboardScoreUploaded = CallResult<LeaderboardScoreUploaded_t>.Create(LeaderboardScoreUploaded);
			m_leaderboardScoresDownloaded = CallResult<LeaderboardScoresDownloaded_t>.Create(LeaderboardScoresDownloaded);
			EraseOldFiles();
		}
	}

	private void SaveLeaderboardCallback(Action<List<Score>> callback, List<Score> scores)
	{
		for (int i = 0; i < scores.Count; i++)
		{
			string leaderboardName = scores[i].GetLeaderboardName();
			if (localScores.ContainsKey(leaderboardName))
			{
				localScores[leaderboardName] = localScores[leaderboardName].GetBestScore(scores[i]);
			}
			else
			{
				localScores[leaderboardName] = scores[i];
			}
		}
		numCallbacks--;
		if (numCallbacks <= 0)
		{
			numCallbacks = 0;
			SaveMyScores();
		}
		callback(scores);
	}

	public override void LoadPersonalData(IGame.GameType type, Disease.EDiseaseType[] diseases, Action<List<Score>> callback)
	{
		if (localScores == null)
		{
			LoadPersonalLocal();
		}
		List<Score> list = new List<Score>();
		string text = type.ToString().ToLower() + "_";
		for (int i = 0; i < diseases.Length; i++)
		{
			string text2 = text + diseases[i].ToString().ToUpper();
			if (localScores.ContainsKey(text2))
			{
				list.Add(localScores[text2]);
				continue;
			}
			numCallbacks++;
			LoadPersonalLeaderboard(text2, callback);
		}
		callback(list);
	}

	private void LoadPersonalLocal()
	{
		localScores = new Dictionary<string, Score>();
		List<Score> list = new List<Score>();
		string text = ((!CSavesSteam.ExistsCloudData("scores.dat")) ? null : CSavesSteam.LoadCloudData("scores.dat"));
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split('\n');
		string[] array2 = array;
		foreach (string str in array2)
		{
			try
			{
				string[] array3 = CUtils.Base64Decode(str).Split(':');
				Score score = new Score();
				score.game = (IGame.GameType)(int)Enum.Parse(typeof(IGame.GameType), array3[0]);
				score.disease = (Disease.EDiseaseType)(int)Enum.Parse(typeof(Disease.EDiseaseType), array3[1]);
				score.score = int.Parse(array3[2]);
				score.name = string.Empty;
				list.Add(score);
				localScores.Add(score.GetLeaderboardName(), score);
			}
			catch
			{
			}
		}
	}

	private void LoadPersonalLeaderboard(string lname, Action<List<Score>> callback)
	{
		StartCoroutine(LoadLeaderboard(lname, ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobalAroundUser, 0, 0, callback, saveLeaderboard: true));
	}

	public override void LoadLeaderboardData(string lname, ERank rankType, Action<List<Score>> callback)
	{
		int start = -10;
		int num = 100;
		ELeaderboardDataRequest type;
		switch (rankType)
		{
		case ERank.Friends:
			type = ELeaderboardDataRequest.k_ELeaderboardDataRequestFriends;
			start = -1000;
			num = 1000;
			break;
		case ERank.User:
			type = ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobalAroundUser;
			break;
		default:
			type = ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobal;
			break;
		}
		StartCoroutine(LoadLeaderboard(lname, type, start, num, callback));
	}

	private IEnumerator LoadLeaderboard(string name, ELeaderboardDataRequest type, int start, int num, Action<List<Score>> callback, bool saveLeaderboard = false)
	{
		if (!leaderboards.ContainsKey(name))
		{
			while (!string.IsNullOrEmpty(loadingLeaderboard))
			{
				yield return null;
			}
			if (!SteamManager.Initialized)
			{
				yield break;
			}
			loadingLeaderboard = name;
			m_leaderboardFindResult.Set(SteamUserStats.FindLeaderboard(name));
			while (loadingLeaderboard == name)
			{
				yield return null;
			}
		}
		List<Score> scores = null;
		if (leaderboards.ContainsKey(name))
		{
			while (!string.IsNullOrEmpty(processingLeaderboard))
			{
				yield return null;
			}
			processingLeaderboard = name;
			processingType = type;
			m_leaderboardScoresDownloaded.Set(SteamUserStats.DownloadLeaderboardEntries(leaderboards[name], type, start, num));
			while (processingLeaderboard == name && processingType == type)
			{
				yield return null;
			}
			if (type == ELeaderboardDataRequest.k_ELeaderboardDataRequestFriends && friendScores.ContainsKey(name))
			{
				scores = friendScores[name];
			}
			else if (type == ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobal && globalScores.ContainsKey(name))
			{
				scores = globalScores[name];
			}
			else if (type == ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobalAroundUser && userScores.ContainsKey(name))
			{
				scores = userScores[name];
			}
		}
		if (saveLeaderboard && scores != null)
		{
			SaveLeaderboardCallback(callback, scores);
		}
		if (scores == null)
		{
			UnityEngine.Debug.Log("Found no data in: " + name);
		}
		callback(scores);
	}

	private void LeaderboardFound(LeaderboardFindResult_t result, bool ioFailure)
	{
		if (!string.IsNullOrEmpty(loadingLeaderboard))
		{
			if (!ioFailure)
			{
				leaderboards[loadingLeaderboard] = result.m_hSteamLeaderboard;
				leaderboardNames[result.m_hSteamLeaderboard.m_SteamLeaderboard] = loadingLeaderboard;
			}
			loadingLeaderboard = null;
		}
	}

	private void LeaderboardScoresDownloaded(LeaderboardScoresDownloaded_t value, bool ioFailure)
	{
		if (string.IsNullOrEmpty(processingLeaderboard))
		{
			return;
		}
		if (!ioFailure)
		{
			int leaderboardEntryCount = SteamUserStats.GetLeaderboardEntryCount(value.m_hSteamLeaderboard);
			CSteamID steamID = SteamUser.GetSteamID();
			List<Score> list = new List<Score>();
			for (int i = 0; i < value.m_cEntryCount; i++)
			{
				int[] pDetails = new int[3];
				if (!SteamUserStats.GetDownloadedLeaderboardEntry(value.m_hSteamLeaderboardEntries, i, out var pLeaderboardEntry, pDetails, 3))
				{
					continue;
				}
				SteamScore steamScore = new SteamScore();
				steamScore.steamID = pLeaderboardEntry.m_steamIDUser;
				steamScore.score = pLeaderboardEntry.m_nScore;
				steamScore.rank = pLeaderboardEntry.m_nGlobalRank;
				steamScore.percentageRank = 1 + Mathf.FloorToInt(99f * (float)pLeaderboardEntry.m_nGlobalRank / (float)leaderboardEntryCount);
				steamScore.isUser = pLeaderboardEntry.m_steamIDUser == steamID;
				string text = string.Empty;
				if (leaderboardNames.ContainsKey(value.m_hSteamLeaderboard.m_SteamLeaderboard))
				{
					text = leaderboardNames[value.m_hSteamLeaderboard.m_SteamLeaderboard];
				}
				string[] array = text.Split('_');
				if (array.Length == 2)
				{
					try
					{
						steamScore.game = IGame.ParseGameType(array[0]);
						steamScore.disease = (Disease.EDiseaseType)(int)Enum.Parse(typeof(Disease.EDiseaseType), array[1].ToUpper());
					}
					catch (Exception ex)
					{
						UnityEngine.Debug.Log("Score failure: " + processingLeaderboard + " ex: " + ex);
					}
				}
				list.Add(steamScore);
			}
			if (processingType == ELeaderboardDataRequest.k_ELeaderboardDataRequestFriends)
			{
				friendScores[processingLeaderboard] = list;
			}
			else if (processingType == ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobal)
			{
				globalScores[processingLeaderboard] = list;
			}
			else if (processingType == ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobalAroundUser)
			{
				userScores[processingLeaderboard] = list;
			}
		}
		processingLeaderboard = null;
	}

	public override void AddScore(Score score)
	{
		StartCoroutine(UploadScore(score.GetLeaderboardName(), score.score, score.game == IGame.GameType.SpeedRun));
		AddLocalScore(score);
	}

	private IEnumerator UploadScore(string leaderboardName, int score, bool speedrun)
	{
		if (string.IsNullOrEmpty(leaderboardName))
		{
			UnityEngine.Debug.LogWarning("Score Error - Invalid Leaderboard Name");
			yield break;
		}
		if (score > 50000000)
		{
			UnityEngine.Debug.LogWarning("Score Error - Value out of bounds");
			yield break;
		}
		if (!leaderboards.ContainsKey(leaderboardName))
		{
			while (!string.IsNullOrEmpty(loadingLeaderboard))
			{
				yield return null;
			}
			loadingLeaderboard = leaderboardName;
			m_leaderboardFindResult.Set(SteamUserStats.FindOrCreateLeaderboard(leaderboardName, speedrun ? ELeaderboardSortMethod.k_ELeaderboardSortMethodAscending : ELeaderboardSortMethod.k_ELeaderboardSortMethodDescending, ELeaderboardDisplayType.k_ELeaderboardDisplayTypeNumeric));
			while (loadingLeaderboard == leaderboardName)
			{
				yield return null;
			}
		}
		if (leaderboards.ContainsKey(leaderboardName))
		{
			DateTime today = DateTime.Now;
			int[] details = new int[3] { today.Day, today.Month, today.Year };
			UnityEngine.Debug.Log($"INFO: Leaderboard entry for {leaderboards[leaderboardName].m_SteamLeaderboard} of {leaderboardName}.");
			m_leaderboardScoreUploaded.Set(SteamUserStats.UploadLeaderboardScore(leaderboards[leaderboardName], ELeaderboardUploadScoreMethod.k_ELeaderboardUploadScoreMethodKeepBest, score, details, details.Length));
		}
	}

	private void LeaderboardScoreUploaded(LeaderboardScoreUploaded_t result, bool ioFailure)
	{
		UnityEngine.Debug.Log($"INFO: Uploaded Score:\nScore: {result.m_nScore}\nNew Rank: {result.m_nGlobalRankNew}\nLeaderboard: {result.m_hSteamLeaderboard}\nChanged: {result.m_bScoreChanged}\nSuccess? {result.m_bSuccess}");
	}

	public override void AddLocalScore(Score score)
	{
		string leaderboardName = score.GetLeaderboardName();
		if (string.IsNullOrEmpty(leaderboardName))
		{
			UnityEngine.Debug.LogWarning("Score Error - Invalid Leaderboard Name (Local)");
			return;
		}
		if (localScores == null)
		{
			LoadPersonalLocal();
		}
		if (localScores.ContainsKey(leaderboardName))
		{
			localScores[leaderboardName] = score.GetBestScore(localScores[leaderboardName]);
		}
		else
		{
			localScores[leaderboardName] = score;
		}
		SaveMyScores();
	}

	private void SaveMyScores()
	{
		string text = string.Empty;
		foreach (Score value in localScores.Values)
		{
			text = text + CUtils.Base64Encode(value.GetLeaderboardName() + ":" + value.score) + "\n";
		}
		CSavesSteam.SaveCloudData("scores.dat", text);
	}

	private List<Score> RemoveExtraScores(List<Score> scores)
	{
		bool flag = false;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		string empty = string.Empty;
		for (int i = 0; i < scores.Count; i++)
		{
			empty = scores[i].game.ToString() + "_" + scores[i].disease;
			if (dictionary.ContainsKey(empty))
			{
				flag = true;
				if (scores[i].game == IGame.GameType.SpeedRun)
				{
					if (scores[i].score < dictionary[empty])
					{
						dictionary[empty] = scores[i].score;
					}
				}
				else if (scores[i].score > dictionary[empty])
				{
					dictionary[empty] = scores[i].score;
				}
			}
			else
			{
				dictionary.Add(empty, scores[i].score);
			}
		}
		if (!flag)
		{
			return scores;
		}
		List<Score> list = new List<Score>();
		foreach (string key in dictionary.Keys)
		{
			Score score = new Score();
			string[] array = key.Split('_');
			score.game = (IGame.GameType)(int)Enum.Parse(typeof(IGame.GameType), array[0]);
			score.disease = (Disease.EDiseaseType)(int)Enum.Parse(typeof(Disease.EDiseaseType), array[1]);
			score.score = dictionary[key];
			list.Add(score);
		}
		return list;
	}

	public void EraseOldFiles()
	{
		Disease.EDiseaseType[] array = Enum.GetValues(typeof(Disease.EDiseaseType)) as Disease.EDiseaseType[];
		for (int i = 0; i < array.Length; i++)
		{
			string filename = "speedrun_" + array[i].ToString() + ".dat";
			if (CSavesSteam.ExistsCloudData(filename))
			{
				CSavesSteam.DeleteCloudData(filename);
			}
		}
	}
}
