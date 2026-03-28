// Extracted from Monolith
public class CSLocalUGCHandler
{
	public List<ScenarioInformation> cachedScenariosInformation = new List<ScenarioInformation>();

	public bool CacheLocalScenarioData()
	{
		cachedScenariosInformation.Clear();
		string[] localFolders = GetLocalFolders();
		if (localFolders != null)
		{
			string[] array = localFolders;
			foreach (string text in array)
			{
				if (LocalScenarioInfoExists(text))
				{
					ScenarioInformation scenarioInformation = GetScenarioInformation(text);
					scenarioInformation.fileName = text;
					cachedScenariosInformation.Add(scenarioInformation);
				}
			}
		}
		return (localFolders != null && localFolders.Length > 0) ? true : false;
	}

	public Scenario LocalCreateScenario(string filename)
	{
		Scenario scenario = Scenario.LoadScenario(filename, isResources: false, isNdemic: false, Path.Combine(GetScenarioDataPath(), filename));
		if (scenario != null)
		{
			scenario.isOfficial = false;
		}
		return scenario;
	}

	public void GetLocalImageFromFile(string filename, string image, PNGLoader.TextureLoaded onTextureLoaded)
	{
		filename = Path.GetFileName(filename);
		PNGLoader.instance.LocalLoadPNG(image, Path.Combine(GetScenarioDataPath(), filename), onTextureLoaded, -1, -1);
	}

	public string[] GetLocalFiles(string savename, string extension = ".txt")
	{
		savename = Path.GetFileName(savename);
		string[] fileSystemEntries = Directory.GetFileSystemEntries(Path.Combine(GetScenarioDataPath(), savename), "*" + extension);
		for (int i = 0; i < fileSystemEntries.Length; i++)
		{
			fileSystemEntries[i] = Path.GetFileName(fileSystemEntries[i]);
		}
		return fileSystemEntries;
	}

	private string[] GetLocalFolders()
	{
		string[] directories = Directory.GetDirectories(GetScenarioDataPath());
		string[] array = new string[directories.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Path.GetFileName(directories[i]);
		}
		return array;
	}

	private ScenarioInformation GetScenarioInformation(string filename)
	{
		filename = Path.GetFileName(filename);
		string text = Path.Combine(GetScenarioDataPath(), filename);
		ScenarioInformation result = null;
		if (File.Exists(text + "/scenario.txt"))
		{
			StreamReader streamReader = File.OpenText(text + "/scenario.txt");
			result = DataImporter.ImportScenarioInformation(streamReader.ReadToEnd());
			streamReader.Close();
		}
		return result;
	}

	public static string GetScenarioDataPath()
	{
		char directorySeparatorChar = Path.DirectorySeparatorChar;
		string text = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + directorySeparatorChar + "Ndemic Creations" + directorySeparatorChar + "Plague Inc. Evolved" + directorySeparatorChar + "Scenario Creator" + directorySeparatorChar;
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public static bool LocalExists(string filename)
	{
		filename = Path.GetFileName(filename);
		string path = Path.Combine(GetScenarioDataPath(), filename);
		return Directory.Exists(path);
	}

	public static bool LocalScenarioInfoExists(string filename)
	{
		filename = Path.GetFileName(filename);
		string text = Path.Combine(GetScenarioDataPath(), filename);
		return File.Exists(text + "/scenario.txt");
	}

	public static void LocalSaveExport(string filename, ExportData export, ulong id = 0)
	{
		try
		{
			string scenarioDataPath = GetScenarioDataPath();
			filename = Path.GetFileName(filename);
			string text = Path.Combine(scenarioDataPath, filename);
			Directory.CreateDirectory(text);
			File.WriteAllText(text + "/scenario.txt", export.scenarioDataText);
			if (!string.IsNullOrEmpty(export.countryDataText))
			{
				File.WriteAllText(text + "/countries.txt", export.countryDataText);
			}
			if (!string.IsNullOrEmpty(export.diseaseDataText))
			{
				File.WriteAllText(text + "/disease.txt", export.diseaseDataText);
			}
			if (!string.IsNullOrEmpty(export.routeDataText))
			{
				File.WriteAllText(text + "/routes.txt", export.routeDataText);
			}
			if (!string.IsNullOrEmpty(export.governmentActionsDataText))
			{
				File.WriteAllText(text + "/govactions_standard.txt", export.governmentActionsDataText);
			}
			if (!string.IsNullOrEmpty(export.govNeuraxDataText))
			{
				File.WriteAllText(text + "/govactions_neurax.txt", export.govNeuraxDataText);
			}
			if (!string.IsNullOrEmpty(export.govNecroaDataText))
			{
				File.WriteAllText(text + "/govactions_zombie.txt", export.govNecroaDataText);
			}
			if (!string.IsNullOrEmpty(export.govSimianDataText))
			{
				File.WriteAllText(text + "/govactions_simian.txt", export.govSimianDataText);
			}
			foreach (KeyValuePair<string, Texture2D> customIcon in export.GetCustomIcons())
			{
				byte[] buffer = customIcon.Value.EncodeToPNG();
				string text2 = customIcon.Key;
				if (!text2.EndsWith(".png"))
				{
					text2 += ".png";
				}
				FileStream fileStream = File.Open(Path.Combine(text, text2), FileMode.Create);
				BinaryWriter binaryWriter = new BinaryWriter(fileStream);
				binaryWriter.Write(buffer);
				fileStream.Close();
			}
			PublishData publishData = new PublishData();
			publishData.hasPublished = 0;
			publishData.publishId = id.ToString();
			publishData.visibility = VisibilityStatus.Public;
			LocalSavePublish(filename, publishData);
			UnityEngine.Debug.Log("Save Compete");
		}
		catch (Exception message)
		{
			UnityEngine.Debug.Log(message);
		}
		finally
		{
			UnityEngine.Debug.Log("Exit Save");
		}
	}

	public static void LocalSavePublish(string filename, PublishData publish)
	{
		filename = Path.GetFileName(filename);
		string scenarioDataPath = GetScenarioDataPath();
		string text = Path.Combine(scenarioDataPath, filename);
		string text2 = PublishDataExporter.StartExport(publish);
		if (!string.IsNullOrEmpty(text2))
		{
			File.WriteAllText(text + "/publish.txt", text2);
		}
	}
}
