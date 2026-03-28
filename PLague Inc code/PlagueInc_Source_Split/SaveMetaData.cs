// Extracted from Monolith
	public class SaveMetaData
	{
		public bool valid;

		public int saveSlot;

		public int gameTurn;

		public int difficulty;

		public int infectedPercent;

		public int deadPercent;

		public int curePercent;

		public string diseaseName;

		public string scenario;

		public DateTime date;

		public Disease.EDiseaseType diseaseType;

		public IGame.GameType gameType;

		public int saveVersion;

		[OptionalField]
		public ulong publishID;

		[OptionalField]
		public string scenScenarioDate;

		public SaveMetaData(string str)
		{
			string[] array = str.Split(':');
			if (array.Length > 10)
			{
				saveSlot = int.Parse(array[0]);
				gameTurn = int.Parse(array[1]);
				difficulty = int.Parse(array[2]);
				infectedPercent = int.Parse(array[3]);
				deadPercent = int.Parse(array[4]);
				curePercent = int.Parse(array[5]);
				diseaseName = CUtils.Base64Decode(array[6]);
				scenario = CUtils.Base64Decode(array[7]);
				date = DateTime.Parse(CUtils.Base64Decode(array[8]));
				try
				{
					diseaseType = (Disease.EDiseaseType)(int)Enum.Parse(typeof(Disease.EDiseaseType), array[9]);
					gameType = (IGame.GameType)(int)Enum.Parse(typeof(IGame.GameType), array[10], ignoreCase: true);
				}
				catch (ArgumentException ex)
				{
					UnityEngine.Debug.LogWarning("Trying to parse unknown enum : " + ex.Message);
				}
			}
			if (array.Length > 11)
			{
				saveVersion = int.Parse(array[11]);
			}
			else
			{
				saveVersion = 1;
			}
			if (array.Length > 12 && ulong.TryParse(CUtils.Base64Decode(array[12]), out var result))
			{
				publishID = result;
			}
			if (array.Length > 13)
			{
				scenScenarioDate = CUtils.Base64Decode(array[13]);
			}
			if (saveVersion == 3)
			{
				valid = true;
			}
		}

		public SaveMetaData()
		{
			saveVersion = 3;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(saveSlot);
			stringBuilder.Append(":");
			stringBuilder.Append(gameTurn);
			stringBuilder.Append(":");
			stringBuilder.Append(difficulty);
			stringBuilder.Append(":");
			stringBuilder.Append(infectedPercent);
			stringBuilder.Append(":");
			stringBuilder.Append(deadPercent);
			stringBuilder.Append(":");
			stringBuilder.Append(curePercent);
			stringBuilder.Append(":");
			stringBuilder.Append(CUtils.Base64Encode(diseaseName));
			stringBuilder.Append(":");
			stringBuilder.Append(CUtils.Base64Encode(scenario));
			stringBuilder.Append(":");
			stringBuilder.Append(CUtils.Base64Encode(date.ToString()));
			stringBuilder.Append(":");
			stringBuilder.Append(diseaseType);
			stringBuilder.Append(":");
			stringBuilder.Append(gameType);
			stringBuilder.Append(":");
			stringBuilder.Append(saveVersion);
			stringBuilder.Append(":");
			stringBuilder.Append(CUtils.Base64Encode(publishID.ToString()));
			if (string.IsNullOrEmpty(scenScenarioDate))
			{
				stringBuilder.Append(":");
				stringBuilder.Append(CUtils.Base64Encode(scenScenarioDate));
			}
			return stringBuilder.ToString();
		}
	}

	public const int CURRENT_SAVE_VERSION = 3;

	public virtual void DeleteGame(int slotID)
	{
	}

	public virtual void SaveGame(string str, Texture2D tex, SaveMetaData data, string replayData)
	{
	}

	public virtual SaveMetaData GetMetaData(int slotID)
	{
		return null;
	}

	public virtual List<SaveMetaData> GetSavedGames()
	{
		return new List<SaveMetaData>();
	}

	public virtual string LoadGame(int slotID)
	{
		return string.Empty;
	}

	public virtual string LoadReplayData(int slotID)
	{
		return null;
	}

	public virtual void LoadInfectionTextures(int slotID)
	{
	}

	public virtual SaveMetaData GetLastSave()
	{
		return null;
	}

	public virtual Texture2D GetTexture(int slotID)
	{
		return null;
	}
}
