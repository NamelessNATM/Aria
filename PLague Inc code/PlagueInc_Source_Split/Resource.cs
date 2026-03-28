// Extracted from Monolith
	public class Resource
	{
		public string name;

		public TextAsset asset;

		public string path;
	}

	public Resource[] resources;

	public static EncodedResources instance;

	private void Awake()
	{
		instance = this;
	}

	public static TextAsset Load(string name, Type type = null)
	{
		if (type == typeof(TextAsset) || type == null)
		{
			return instance.LoadTextAsset(name);
		}
		UnityEngine.Debug.LogError(string.Concat("Trying to load something that isn't text from encoded resources: ", type, " name: ", name));
		return null;
	}

	private TextAsset LoadTextAsset(string name)
	{
		for (int i = 0; i < resources.Length; i++)
		{
			if (resources[i].path == name || resources[i].path == name + ".txt")
			{
				return resources[i].asset;
			}
		}
		return null;
	}

	public string[] GetDirectories(string folder)
	{
		if (!folder.EndsWith("/"))
		{
			folder += "/";
		}
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 0; i < resources.Length; i++)
		{
			if (resources[i].path.StartsWith(folder))
			{
				string text = resources[i].path.Substring(folder.Length);
				int length = text.IndexOf("/");
				text = text.Substring(0, length);
				hashSet.Add(text);
			}
		}
		return new List<string>(hashSet).ToArray();
	}
}
[Serializable]
public abstract class IPlayerInfo
{
	public string name;

	public bool isInGame;

	public bool isOnline;

	public string playerStatus;

	public Color diseaseColor;

	[NonSerialized]
	public Disease disease;

	public int gameSpeed = 1;

	public PlayerStats playerStats = new PlayerStats();

	[NonSerialized]
	public Texture2D avatar;

	[NonSerialized]
	public Texture2D largeAvatar;

	[NonSerialized]
	public bool statsLoaded;

	public abstract string PlayerID { get; }

	public abstract void IncrementAchievementStat(EAchievement achievement, int amount, int target);

	public abstract bool GetAchievement(EAchievement achievement);

	public abstract void SetAchievement(EAchievement achievement);

	public abstract int GetDiseaseCompletion(Disease.EDiseaseType diseaseType);

	public abstract void SetDiseaseCompletion(Disease.EDiseaseType diseaseType, int value);

	public abstract bool GetDiseaseUnlocked(Disease.EDiseaseType diseaseType);

	public abstract bool GetMP_VS_DiseaseUnlocked(Disease.EDiseaseType diseaseType);

	public abstract bool GetMP_Coop_DiseaseUnlocked(Disease.EDiseaseType diseaseType);

	public abstract void SetDiseaseUnlocked(Disease.EDiseaseType diseaseType);

	public abstract bool GetScenarioUnlocked(string scenarioName);

	public abstract void SetScenarioUnlocked(string scenarioName);

	public abstract void SetGeneUnlocked(Gene gene);

	public abstract void SetMP_Coop_GeneUnlocked(Gene gene);

	public abstract bool GetGeneUnlocked(Gene gene);

	public abstract bool GetMP_Coop_GeneUnlocked(Gene gene);

	public abstract int GetIntStat(string statName);

	public abstract void SetIntStat(string statName, int value);

	public abstract float GetFloatStat(string statName);

	public abstract void SetFloatStat(string statName, float value);

	public abstract void RequestGlobalStats();

	public abstract int GetGlobalIntStat(string statName);

	public abstract float GetGlobalFloatStat(string statName);

	public abstract int UpdateIntStat(string statName, int change);

	public abstract float UpdateFloatStat(string statName, float change);

	public abstract bool GetCheatUnlocked(Disease.ECheatType cheatType);

	public abstract void UpdateCheatProgress(Disease.ECheatType cheatType, int difficulty, Disease.EDiseaseType diseaseType);

	public abstract int GetCheatCompletionCount(Disease.ECheatType cheatType, int difficulty);

	public abstract int GetCheatCompletion(Disease.ECheatType cheatType);

	public abstract int GetCheatCompletion(Disease.ECheatType cheatType, Disease.EDiseaseType diseaseType);

	public abstract int GetScenarioRating(ScenarioInformation scenarioInformation, int difficulty);

	public abstract void SetScenarioRating(ScenarioInformation scenarioInformation, int difficulty, Disease.EDiseaseType diseaseType, int rating);

	public abstract bool GetScenarioComplete(string scenTitle);

	public abstract int GetScenarioDiseaseRating(ScenarioInformation scenarioInformation, int difficulty, Disease.EDiseaseType diseaseType);

	public abstract int GetScenarioDiseaseCompletion(ScenarioInformation scenarioInformation, Disease.EDiseaseType diseaseType);

	public abstract void SaveMyScenarioCompletion();

	public abstract void LoadMyScenarioCompletion();

	public abstract void SaveMyCheatCompletion();

	public abstract void LoadMyCheatCompletion();

	public abstract string GetPlayerLanguage();

	public abstract void RegisterMultiplayerGameStart(MPDisease myDisease, int opponentRating, bool isRatingGame);

	public abstract void RegisterCooperativeGameStart(CoopDisease myDisease, int opponentRating);

	public abstract int GetMultiplayerRating();

	public abstract int GetHighestMultiplayerRating(IGame.GameType gameType, int difficulty);

	public abstract string GetHighestMultiplayerBadge(IGame.GameType gameType, int difficulty);

	protected abstract void UpdateMultiplayerRating(int newRating);

	public abstract void ProcessInvalidGame(bool isRatingGame);

	public abstract void ProcessMultiplayerGameResult(Disease disease, MultiplayerGame.ResultType resultType, int opponentRating, bool isRatingGame);

	public List<Disease.EDiseaseType> GetUnlockedDiseases()
	{
		Disease.EDiseaseType[] array = Enum.GetValues(typeof(Disease.EDiseaseType)) as Disease.EDiseaseType[];
		List<Disease.EDiseaseType> list = new List<Disease.EDiseaseType>();
		Disease.EDiseaseType[] array2 = array;
		foreach (Disease.EDiseaseType eDiseaseType in array2)
		{
			if (eDiseaseType != Disease.EDiseaseType.TUTORIAL && HasUnlockedDisease(eDiseaseType))
			{
				list.Add(eDiseaseType);
			}
		}
		return list;
	}

	public bool HasUnlockedDisease(Disease.EDiseaseType diseaseType)
	{
		switch (diseaseType)
		{
		case Disease.EDiseaseType.BACTERIA:
		case Disease.EDiseaseType.TUTORIAL:
			return true;
		case Disease.EDiseaseType.SIMIAN_FLU:
			SetDiseaseUnlocked(Disease.EDiseaseType.SIMIAN_FLU);
			return true;
		case Disease.EDiseaseType.VAMPIRE:
			SetDiseaseUnlocked(Disease.EDiseaseType.VAMPIRE);
			return true;
		default:
			return GetDiseaseUnlocked(diseaseType);
		}
	}

	public bool CompletedEveryDiseaseInScenarioWith3Biohazards(ScenarioInformation scenarioInformation)
	{
		bool result = true;
		Disease.EDiseaseType[] array = (Disease.EDiseaseType[])Enum.GetValues(typeof(Disease.EDiseaseType));
		for (int i = 0; i < array.Length; i++)
		{
			Disease.EDiseaseType eDiseaseType = array[i];
			if (eDiseaseType == Disease.EDiseaseType.TUTORIAL)
			{
				continue;
			}
			bool flag = false;
			for (int j = 1; j < 4; j++)
			{
				if (GetScenarioDiseaseRating(scenarioInformation, j, array[i]) >= 3)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public virtual int[] GetScenarioStars(ScenarioInformation scenarioInformation, Disease.EDiseaseType? diseaseType = null)
	{
		int num = 3;
		int[] array = new int[num];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = -1;
		}
		int[] array2 = new int[4];
		for (int j = 0; j < array2.Length; j++)
		{
			if (diseaseType.HasValue)
			{
				array2[j] = GetScenarioDiseaseRating(scenarioInformation, j, diseaseType.Value);
			}
			else
			{
				array2[j] = GetScenarioRating(scenarioInformation, j);
			}
		}
		for (int k = 0; k < array2.Length; k++)
		{
			int num2 = array2[k];
			for (int l = 0; l < num2; l++)
			{
				array[l] = k;
			}
		}
		return array;
	}

	public bool HasUnlockedScenario(string scenarioName)
	{
		return CGameManager.DefaultScenarios.Contains(scenarioName) || GetScenarioUnlocked(scenarioName);
	}
}
