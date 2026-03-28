// Extracted from Monolith
public class CSavesSteam : ISaves
{
	private static IDictionary<int, Texture2D> storedTextures = new Dictionary<int, Texture2D>();

	private List<SaveMetaData> saveCache;

	public override void DeleteGame(int slotID)
	{
		List<SaveMetaData> savedGames = GetSavedGames();
		savedGames.RemoveAll((SaveMetaData a) => a.saveSlot == slotID);
		DeleteCloudData("save_" + slotID + ".dat");
		DeleteCloudData("save_" + slotID + ".png");
		DeleteSaveTextures(slotID);
		if (savedGames.Count > 0)
		{
			SaveMetaDataFile(savedGames);
		}
		else
		{
			DeleteCloudData("meta.dat");
		}
	}

	private void DeleteSaveTextures(int slotID)
	{
		for (int i = 0; i < 5; i++)
		{
			foreach (string key in CInterfaceManager.instance.countryMap.Keys)
			{
				DeleteCloudData("save_" + slotID + "_textures/" + key + "_" + i + ".png", quiet: true);
			}
			DeleteCloudData("save_" + slotID + "_textures/_trails_" + i + ".png", quiet: true);
		}
		for (int j = 0; j < 5; j++)
		{
			foreach (string key2 in CInterfaceManager.instance.countryMap.Keys)
			{
				DeleteLocalData("save_" + slotID + "_textures/" + key2 + "_" + j + ".png", quiet: true);
			}
			DeleteLocalData("save_" + slotID + "_textures/_trails_" + j + ".png", quiet: true);
		}
		foreach (string key3 in CInterfaceManager.instance.countryMap.Keys)
		{
			DeleteLocalData("save_" + slotID + "_textures/" + key3 + ".dat", quiet: true);
		}
	}

	public override void SaveGame(string str, Texture2D tex, SaveMetaData data, string replayData)
	{
		saveCache = null;
		List<SaveMetaData> savedGames = GetSavedGames();
		if (data.saveSlot == 0)
		{
			int num = 1;
			foreach (SaveMetaData item in savedGames)
			{
				if (item.saveSlot >= num)
				{
					num = item.saveSlot + 1;
				}
			}
			data.saveSlot = num;
		}
		else
		{
			SaveMetaData saveMetaData = savedGames.Find((SaveMetaData a) => a.saveSlot == data.saveSlot);
			if (saveMetaData != null)
			{
				savedGames.Remove(saveMetaData);
			}
		}
		data.date = DateTime.Now;
		savedGames.Add(data);
		SaveMetaDataFile(savedGames);
		SaveCloudData("save_" + data.saveSlot + ".dat", str);
		DeleteSaveTextures(data.saveSlot);
		SaveInfectionTextures(data.saveSlot);
		SaveLocalData("replay_" + data.saveSlot + ".dat", replayData);
		SaveCloudData("save_" + data.saveSlot + ".png", tex.EncodeToPNG());
		saveCache = null;
	}

	private void SaveInfectionTextures(int slot)
	{
		Directory.CreateDirectory(Path.Combine(GetLocalDataPath(), "save_" + slot + "_textures"));
		for (int i = 0; i < World.instance.countries.Count; i++)
		{
			CountryView countryView = CInterfaceManager.instance.GetCountryView(World.instance.countries[i].id);
			SaveLocalData("save_" + slot + "_textures/" + countryView.countryID + ".dat", countryView.Serialize(forNetworking: false));
			InfectionParticleSystem infectionSystem = countryView.GetInfectionSystem(create: false);
			if (infectionSystem != null)
			{
				byte[][] array = infectionSystem.SerializeInfectionTexture();
				for (int j = 0; j < array.Length; j++)
				{
					SaveLocalData("save_" + slot + "_textures/" + countryView.countryID + "_" + j + ".png", array[j]);
				}
			}
		}
		byte[][] array2 = DiseaseTrailParticles.instance.SerializeInfectionTexture();
		for (int k = 0; k < array2.Length; k++)
		{
			SaveLocalData("save_" + slot + "_textures/_trails_" + k + ".png", array2[k]);
		}
	}

	public override List<SaveMetaData> GetSavedGames()
	{
		if (saveCache == null)
		{
			saveCache = new List<SaveMetaData>();
			string text = LoadCloudData("meta.dat");
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split('\n');
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					if (!string.IsNullOrEmpty(text2))
					{
						try
						{
							SaveMetaData item = new SaveMetaData(text2);
							saveCache.Add(item);
						}
						catch (Exception ex)
						{
							UnityEngine.Debug.LogError("Error loading save game meta data: '" + text2 + "'\n" + ex);
						}
					}
				}
			}
			saveCache.Sort((SaveMetaData x, SaveMetaData y) => x.date.CompareTo(y.date));
		}
		return saveCache;
	}

	private void SaveMetaDataFile(List<SaveMetaData> metaData)
	{
		string text = string.Empty;
		metaData.Sort((SaveMetaData x, SaveMetaData y) => x.saveSlot.CompareTo(y.saveSlot));
		foreach (SaveMetaData metaDatum in metaData)
		{
			text = text + metaDatum.ToString() + "\n";
		}
		SaveCloudData("meta.dat", text);
	}

	public override string LoadGame(int slotID)
	{
		return LoadCloudData("save_" + slotID + ".dat");
	}

	public override string LoadReplayData(int slotID)
	{
		return LoadLocalData("replay_" + slotID + ".dat", quiet: true);
	}

	public override void LoadInfectionTextures(int slotID)
	{
		for (int i = 0; i < World.instance.countries.Count; i++)
		{
			CountryView countryView = CInterfaceManager.instance.GetCountryView(World.instance.countries[i].id);
			string text = LoadLocalData("save_" + slotID + "_textures/" + countryView.countryID + ".dat", quiet: true);
			if (!string.IsNullOrEmpty(text))
			{
				countryView.Unserialize(text);
			}
			bool flag = false;
			byte[][] array = new byte[World.instance.diseases.Count][];
			for (int j = 0; j < World.instance.diseases.Count; j++)
			{
				byte[] array2 = LoadLocalBinaryData("save_" + slotID + "_textures/" + countryView.countryID + "_" + j + ".png", quiet: true);
				if (array2 == null)
				{
					array2 = LoadCloudBinaryData("save_" + slotID + "_textures/" + countryView.countryID + "_" + j + ".png", quiet: true);
					if (array2 == null)
					{
					}
				}
				if (array2 != null)
				{
					array[j] = array2;
					flag = true;
				}
			}
			if (flag)
			{
				InfectionParticleSystem infectionSystem = countryView.GetInfectionSystem();
				infectionSystem.UnserializeInfectionTexture(array);
			}
		}
		byte[][] array3 = new byte[World.instance.diseases.Count][];
		for (int k = 0; k < World.instance.diseases.Count; k++)
		{
			byte[] array4 = LoadLocalBinaryData("save_" + slotID + "_textures/_trails_" + k + ".png", quiet: true);
			if (array4 == null)
			{
				array4 = LoadCloudBinaryData("save_" + slotID + "_textures/_trails_" + k + ".png", quiet: true);
				if (array4 == null)
				{
				}
			}
			if (array4 != null)
			{
				array3[k] = array4;
			}
		}
		DiseaseTrailParticles.instance.UnserializeInfectionTexture(array3);
	}

	public override SaveMetaData GetLastSave()
	{
		List<SaveMetaData> savedGames = GetSavedGames();
		if (savedGames.Count > 0)
		{
			return savedGames[savedGames.Count - 1];
		}
		return null;
	}

	public override SaveMetaData GetMetaData(int slotID)
	{
		List<SaveMetaData> savedGames = GetSavedGames();
		return savedGames.Find((SaveMetaData a) => a.saveSlot == slotID);
	}

	public override Texture2D GetTexture(int slotID)
	{
		byte[] array = LoadCloudBinaryData("save_" + slotID + ".png");
		if (storedTextures.ContainsKey(slotID))
		{
			UnityEngine.Object.DestroyImmediate(storedTextures[slotID]);
		}
		Texture2D texture2D = null;
		if (array != null)
		{
			texture2D = new Texture2D(1, 1);
			texture2D.LoadImage(array);
			storedTextures[slotID] = texture2D;
		}
		return texture2D;
	}

	public static string GetLocalDataPath()
	{
		char directorySeparatorChar = Path.DirectorySeparatorChar;
		string text = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + directorySeparatorChar + "Ndemic Creations" + directorySeparatorChar + "Plague Inc. Evolved" + directorySeparatorChar + "Saves" + directorySeparatorChar;
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public static string LoadLocalData(string filename, bool quiet = false)
	{
		byte[] array = LoadLocalBinaryData(filename, quiet);
		if (array != null)
		{
			return Encoding.UTF8.GetString(array);
		}
		return null;
	}

	public static byte[] LoadLocalBinaryData(string filename, bool quiet = false)
	{
		//Discarded unreachable code: IL_001a
		string path = Path.Combine(GetLocalDataPath(), filename);
		try
		{
			return File.ReadAllBytes(path);
		}
		catch (Exception ex)
		{
			if (!quiet)
			{
				UnityEngine.Debug.LogError("Error reading local file: '" + filename + "'\n" + ex);
			}
		}
		return null;
	}

	public static void SaveLocalData(string filename, string data)
	{
		SaveLocalData(filename, Encoding.UTF8.GetBytes(data));
	}

	public static void SaveLocalData(string filename, byte[] data)
	{
		string path = Path.Combine(GetLocalDataPath(), filename);
		try
		{
			File.WriteAllBytes(path, data);
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("Error writing local file '" + filename + "'\n" + ex);
		}
	}

	public static string LoadCloudData(string filename)
	{
		byte[] array = LoadCloudBinaryData(filename);
		if (array != null)
		{
			return Encoding.UTF8.GetString(array);
		}
		UnityEngine.Debug.LogWarning("CLOUD: Could not load cloud data - " + filename);
		return null;
	}

	public static void DeleteLocalData(string filename, bool quiet = false)
	{
		string path = Path.Combine(GetLocalDataPath(), filename);
		try
		{
			File.Delete(path);
		}
		catch (Exception ex)
		{
			if (!quiet)
			{
				UnityEngine.Debug.LogError("Error writing local file '" + filename + "'\n" + ex);
			}
		}
	}

	public static void SaveCloudData(string filename, string data)
	{
		SaveCloudData(filename, Encoding.UTF8.GetBytes(data));
	}

	public static void SaveCloudData(string filename, byte[] data)
	{
		try
		{
			if (!SteamRemoteStorage.FileWrite(filename, data, data.Length))
			{
				UnityEngine.Debug.LogError("Unable to write cloud file '" + filename + "'");
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("Error writing cloud file '" + filename + "'\n" + ex);
		}
	}

	public static bool ExistsCloudData(string filename)
	{
		if (!string.IsNullOrEmpty(filename))
		{
			return SteamRemoteStorage.FileExists(filename);
		}
		return false;
	}

	public static byte[] LoadCloudBinaryData(string filename, bool quiet = false)
	{
		if (!SteamManager.Initialized)
		{
			return null;
		}
		int fileSize = SteamRemoteStorage.GetFileSize(filename);
		if (fileSize > 0)
		{
			byte[] array = new byte[fileSize];
			try
			{
				if (SteamRemoteStorage.FileRead(filename, array, fileSize) > 0)
				{
					return array;
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("Error reading cloud file: '" + filename + "'\n" + ex);
			}
		}
		else if (!quiet)
		{
			UnityEngine.Debug.LogWarning($"CLOUD: Couldn't read \"{filename}\", file does not exist");
		}
		return null;
	}

	public static void DeleteCloudData(string filename, bool quiet = false)
	{
		if (SteamManager.Initialized && !SteamRemoteStorage.FileDelete(filename) && !quiet)
		{
			UnityEngine.Debug.LogError("Error deleting: '" + filename + "'");
		}
	}
}
