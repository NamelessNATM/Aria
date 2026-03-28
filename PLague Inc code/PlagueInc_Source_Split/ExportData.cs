// Extracted from Monolith
public class ExportData : IDisposable
{
	public delegate void IconsLoadedEvent();

	[OptionalField]
	public string publishedID;

	[OptionalField]
	public VisibilityStatus visibility;

	public string diseaseDataText;

	public string governmentActionsDataText;

	public string countryDataText;

	public string routeDataText;

	public string scenarioDataText;

	[OptionalField]
	public string govNeuraxDataText;

	[OptionalField]
	public string govNecroaDataText;

	[OptionalField]
	public string govSimianDataText;

	[OptionalField]
	public Dictionary<string, string> localisationText = new Dictionary<string, string>();

	[OptionalField]
	public string eventDataText;

	[OptionalField]
	public string aaDataText;

	private Dictionary<string, byte[]> m_userUploadedIcons;

	[NonSerialized]
	public Dictionary<string, int> imageCounter;

	[NonSerialized]
	public int iconsLoading;

	[NonSerialized]
	private Dictionary<string, Texture2D> m_loadedIcons;

	public event IconsLoadedEvent onIconsLoaded;

	public void ClearCounter()
	{
		if (imageCounter == null)
		{
			imageCounter = new Dictionary<string, int>();
		}
		else
		{
			imageCounter.Clear();
		}
	}

	public void AddUserUploadedIcon(string name, Texture2D icon)
	{
		if (m_userUploadedIcons == null)
		{
			m_userUploadedIcons = new Dictionary<string, byte[]>();
		}
		if (imageCounter == null)
		{
			imageCounter = new Dictionary<string, int>();
		}
		if (icon == null)
		{
			UnityEngine.Debug.Log("Can't upload a null user icon");
			return;
		}
		if (!m_userUploadedIcons.ContainsKey(name))
		{
			byte[] value = icon.EncodeToPNG();
			m_userUploadedIcons[name] = value;
			imageCounter[name] = 1;
		}
		else
		{
			Dictionary<string, int> dictionary;
			Dictionary<string, int> dictionary2 = (dictionary = imageCounter);
			string key;
			string key2 = (key = name);
			int num = dictionary[key];
			dictionary2[key2] = num + 1;
		}
		iconsLoading--;
		if (iconsLoading < 1 && this.onIconsLoaded != null)
		{
			this.onIconsLoaded();
		}
	}

	public void RemoveUserUploadedIcon(string name)
	{
		if (!string.IsNullOrEmpty(name) && m_userUploadedIcons.ContainsKey(name))
		{
			Dictionary<string, int> dictionary;
			Dictionary<string, int> dictionary2 = (dictionary = imageCounter);
			string key;
			string key2 = (key = name);
			int num = dictionary[key];
			dictionary2[key2] = num - 1;
			if (imageCounter[name] <= 0)
			{
				UnityEngine.Debug.Log("Delete " + name);
				m_userUploadedIcons.Remove(name);
				imageCounter.Remove(name);
			}
		}
	}

	public Texture2D TryGetUserUploadedIcon(string named)
	{
		if (m_userUploadedIcons == null)
		{
			return null;
		}
		if (m_loadedIcons == null)
		{
			m_loadedIcons = new Dictionary<string, Texture2D>();
		}
		if (m_loadedIcons.ContainsKey(named))
		{
			return m_loadedIcons[named];
		}
		Texture2D texture2D = null;
		if (HasUserDefinedIcon(named))
		{
			texture2D = new Texture2D(180, 180);
			if (texture2D.LoadImage(m_userUploadedIcons[named]))
			{
				m_loadedIcons[named] = texture2D;
			}
			else
			{
				texture2D = null;
			}
		}
		return texture2D;
	}

	public bool HasUserDefinedIcon(string named)
	{
		if (string.IsNullOrEmpty(named))
		{
			return false;
		}
		return m_userUploadedIcons != null && m_userUploadedIcons.ContainsKey(named);
	}

	public Dictionary<string, Texture2D> GetCustomIcons()
	{
		if (m_userUploadedIcons == null)
		{
			return null;
		}
		Dictionary<string, Texture2D> dictionary = new Dictionary<string, Texture2D>();
		foreach (KeyValuePair<string, byte[]> userUploadedIcon in m_userUploadedIcons)
		{
			Texture2D texture2D = new Texture2D(100, 100);
			texture2D.LoadImage(userUploadedIcon.Value);
			dictionary[userUploadedIcon.Key] = texture2D;
		}
		return dictionary;
	}

	public Scenario GetScenario()
	{
		Scenario scenario = new Scenario();
		scenario.filename = GetScenarioInformation().scenTitle;
		scenario.isOfficial = false;
		scenario.scenarioInformation = GetScenarioInformation();
		scenario.routeData = routeDataText;
		scenario.countryData = countryDataText;
		scenario.actionsData = governmentActionsDataText;
		scenario.actionsDataNeurax = govNeuraxDataText;
		scenario.actionsDataSimian = govSimianDataText;
		scenario.actionsDataZombie = govNecroaDataText;
		scenario.localisationText = localisationText;
		scenario.customIcons = GetCustomIcons();
		scenario.diseaseData = diseaseDataText;
		scenario.eventData = eventDataText;
		scenario.aaData = aaDataText;
		return scenario;
	}

	public ScenarioInformation GetScenarioInformation()
	{
		ScenarioInformation scenarioInformation = DataImporter.ImportScenarioInformation(scenarioDataText);
		if (HasUserDefinedIcon(scenarioInformation.scenIcon))
		{
			scenarioInformation.customScenIcon = TryGetUserUploadedIcon(scenarioInformation.scenIcon);
		}
		return scenarioInformation;
	}

	public void Dispose()
	{
		if (m_loadedIcons == null)
		{
			return;
		}
		foreach (KeyValuePair<string, Texture2D> loadedIcon in m_loadedIcons)
		{
			UnityEngine.Object.Destroy(loadedIcon.Value);
		}
		m_loadedIcons.Clear();
	}

	public static ExportData DeserialiseScenario(byte[] data)
	{
		//Discarded unreachable code: IL_0036, IL_0054
		try
		{
			object obj = null;
			using (MemoryStream serializationStream = new MemoryStream(data))
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				obj = binaryFormatter.Deserialize(serializationStream);
			}
			return obj as ExportData;
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("Local File Deserialisation Failed:\n" + ex);
			return null;
		}
	}

	public static byte[] SerialiseScenario(ExportData export)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(memoryStream, export);
		byte[] buffer = memoryStream.GetBuffer();
		binaryFormatter = null;
		return buffer;
	}

	public static ExportData GetFromPath(string folderPath, bool isLegacy)
	{
		if (isLegacy)
		{
			byte[] data = File.ReadAllBytes(folderPath);
			return DeserialiseScenario(data);
		}
		return LocalLoadExport(folderPath);
	}

	private static ExportData LocalLoadExport(string filepath)
	{
		ExportData exportData = new ExportData();
		exportData.scenarioDataText = GetFileData(filepath, "/scenario.txt");
		exportData.countryDataText = GetFileData(filepath, "/countries.txt");
		exportData.diseaseDataText = GetFileData(filepath, "/disease.txt");
		exportData.routeDataText = GetFileData(filepath, "/routes.txt");
		exportData.governmentActionsDataText = GetFileData(filepath, "/govactions_standard.txt");
		exportData.govNeuraxDataText = GetFileData(filepath, "/govactions_neurax.txt");
		exportData.govNecroaDataText = GetFileData(filepath, "/govactions_zombie.txt");
		exportData.govSimianDataText = GetFileData(filepath, "/govactions_simian_flu.txt");
		exportData.eventDataText = GetFileData(filepath, "/events.txt");
		exportData.aaDataText = GetFileData(filepath, "/aa.txt");
		string[] languages = CLocalisationManager.GetLanguages();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array = languages;
		foreach (string text in array)
		{
			string fileData = GetFileData(filepath, "/" + CLocalisationManager.GetLanguageCode(text) + ".txt");
			if (!string.IsNullOrEmpty(fileData))
			{
				dictionary[text] = fileData;
			}
		}
		exportData.localisationText = dictionary;
		string[] localFiles = GetLocalFiles(filepath, ".png");
		exportData.iconsLoading = localFiles.Length;
		string[] array2 = localFiles;
		foreach (string filename in array2)
		{
			PNGLoader.instance.LocalLoadPNG(filename, filepath, exportData.AddUserUploadedIcon, -1, -1);
		}
		return exportData;
	}

	private static string GetFileData(string filepath, string filename)
	{
		if (File.Exists(filepath + filename))
		{
			StreamReader streamReader = File.OpenText(filepath + filename);
			string result = streamReader.ReadToEnd();
			streamReader.Close();
			return result;
		}
		return null;
	}

	private static string[] GetLocalFiles(string filepath, string extension = ".txt")
	{
		string[] fileSystemEntries = Directory.GetFileSystemEntries(filepath, "*" + extension);
		for (int i = 0; i < fileSystemEntries.Length; i++)
		{
			fileSystemEntries[i] = Path.GetFileName(fileSystemEntries[i]);
		}
		return fileSystemEntries;
	}
}
