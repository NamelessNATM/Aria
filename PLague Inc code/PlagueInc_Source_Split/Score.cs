// Extracted from Monolith
	public class Score
	{
		public string name;

		public string leaderboard;

		public IGame.GameType game;

		public Disease.EDiseaseType disease;

		public string scenario;

		public int score;

		public int rank;

		public int percentageRank;

		public bool isUser;

		public Score()
		{
		}

		public Score(string nom, int s, int r, IGame.GameType g, Disease.EDiseaseType d, string scen)
		{
			name = nom;
			score = s;
			rank = r;
			game = g;
			disease = d;
			scenario = scen;
			leaderboard = GetLeaderboardName();
		}

		public virtual string GetName()
		{
			return name;
		}

		public virtual IGame.GameType GetGameMode()
		{
			return game;
		}

		public virtual Disease.EDiseaseType GetDiseaseType()
		{
			return disease;
		}

		public virtual int GetScore()
		{
			return score;
		}

		public virtual int GetRank()
		{
			return rank;
		}

		public virtual int GetPercentageRank()
		{
			return percentageRank;
		}

		public virtual string GetLeaderboardName()
		{
			if (string.IsNullOrEmpty(leaderboard))
			{
				leaderboard = CGameManager.GetLeaderboardName(game, disease, scenario);
			}
			return leaderboard;
		}

		public virtual Score GetBestScore(Score a)
		{
			return (a.score <= score) ? this : a;
		}
	}

	public virtual void Initialise()
	{
	}

	public virtual void LoadPersonalData(IGame.GameType type, Disease.EDiseaseType[] diseases, Action<List<Score>> callback)
	{
	}

	public virtual void LoadLeaderboardData(string name, ERank rankType, Action<List<Score>> callback)
	{
	}

	public virtual void LoadLocalScores(Action<List<Score>> callback)
	{
	}

	public virtual void AddScore(Score score)
	{
	}

	public virtual void AddLocalScore(Score score)
	{
	}
}
[Serializable]
