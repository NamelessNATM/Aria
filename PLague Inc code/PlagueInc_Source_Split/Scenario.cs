// Extracted from Monolith
public class Scenario
{
	public delegate void IconsLoadedEvent();

	public string filename;

	public string gamestartData;

	public string countryData;

	public string routeData;

	public string actionsData;

	public string actionsDataZombie;

	public string actionsDataNeurax;

	public string actionsDataSimian;

	public string eventData;

	public string diseaseData;

	public string aaData;

	public bool fromResources;

	public bool fromNdemic;

	public bool isOfficial;

	public ScenarioInformation scenarioInformation;

	public Dictionary<string, Texture2D> customIcons = new Dictionary<string, Texture2D>();

	public Dictionary<string, string> localisationText;

	internal int iconsLoading;

	public Texture2D customScenarioIcon
	{
		get
		{
			if (scenarioInformation != null && !string.IsNullOrEmpty(scenarioInformation.scenIcon) && customIcons != null && customIcons.ContainsKey(scenarioInformation.scenIcon))
			{
				return customIcons[scenarioInformation.scenIcon];
			}
			return null;
		}
	}

	public event IconsLoadedEvent onIconsLoaded;

	public static Scenario LoadScenario(string fileName, bool isResources, bool isNdemic, string localFilePath = "")
	{
		if (!isResources && !Directory.Exists(localFilePath))
		{
			return null;
		}
		Scenario scenario = new Scenario();
		scenario.fromResources = isResources;
		scenario.fromNdemic = isNdemic;
		scenario.filename = fileName;
		scenario.gamestartData = scenario.ReadText("scenario");
		scenario.countryData = scenario.ReadText("countries");
		scenario.routeData = scenario.ReadText("routes");
		scenario.actionsData = scenario.ReadText("govactions_standard");
		scenario.actionsDataZombie = scenario.ReadText("govactions_zombie");
		scenario.actionsDataNeurax = scenario.ReadText("govactions_neurax");
		scenario.actionsDataSimian = scenario.ReadText("govactions_simian_flu");
		scenario.aaData = scenario.ReadText("aa");
		scenario.diseaseData = scenario.ReadText("disease");
		string[] languages = CLocalisationManager.GetLanguages();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array = languages;
		foreach (string text in array)
		{
			string value = scenario.ReadText(CLocalisationManager.GetLanguageCode(text));
			if (!string.IsNullOrEmpty(value))
			{
				dictionary[text] = value;
			}
		}
		scenario.localisationText = dictionary;
		if (!isResources)
		{
			scenario.eventData = scenario.ReadText("events");
			UnityEngine.Debug.Log("GAMESTART: " + scenario.gamestartData);
			scenario.scenarioInformation = DataImporter.ImportScenarioInformation(scenario.gamestartData);
			scenario.customIcons = new Dictionary<string, Texture2D>();
			if (isNdemic)
			{
				string[] localFiles = CustomScenarioCache.GetLocalFiles(scenario.filename, ".png");
				scenario.iconsLoading = localFiles.Length;
				string[] array2 = localFiles;
				foreach (string text2 in array2)
				{
					PNGLoader.instance.LocalLoadPNG(text2, Path.Combine(CustomScenarioCache.GetDirectory(), scenario.filename), scenario.AddCustomIcon, -1, -1);
				}
			}
			else
			{
				CSLocalUGCHandler cSLocalUGCHandler = new CSLocalUGCHandler();
				string[] localFiles2 = cSLocalUGCHandler.GetLocalFiles(scenario.filename, ".png");
				scenario.iconsLoading = localFiles2.Length;
				string[] array3 = localFiles2;
				foreach (string text3 in array3)
				{
					PNGLoader.instance.LocalLoadPNG(text3, Path.Combine(CSLocalUGCHandler.GetScenarioDataPath(), scenario.filename), scenario.AddCustomIcon, -1, -1);
				}
			}
		}
		return scenario;
	}

	private void AddCustomIcon(string imageName, Texture2D image)
	{
		iconsLoading--;
		if (image != null && !customIcons.ContainsKey(imageName))
		{
			customIcons[imageName] = image;
		}
		if (iconsLoading < 1 && this.onIconsLoaded != null)
		{
			this.onIconsLoaded();
		}
	}

	public bool FileExists(string file)
	{
		if (fromResources)
		{
			return EncodedResources.Load("Data/OfficialScenarios/" + filename + "/" + file) != null;
		}
		string empty = string.Empty;
		empty = ((!fromNdemic) ? (CSLocalUGCHandler.GetScenarioDataPath() + "/" + filename + "/" + file) : CustomScenarioCache.GetPath(long.Parse(scenarioInformation.id)));
		return File.Exists(empty) || File.Exists(empty + ".txt");
	}

	public string ReadText(string txtfile)
	{
		return ReadText(scenarioInformation, txtfile, filename, fromResources, fromNdemic);
	}

	private static string ReadText(ScenarioInformation scenarioInformation, string txtfile, string filename, bool isResources, bool isNdemic)
	{
		if (isResources)
		{
			string text = "Data/OfficialScenarios/" + filename + "/" + txtfile;
			TextAsset textAsset = EncodedResources.Load(text);
			if (textAsset == null)
			{
				UnityEngine.Debug.Log("Not Found: " + txtfile + "   in: " + text);
				return null;
			}
			return textAsset.text;
		}
		string empty = string.Empty;
		empty = ((!isNdemic) ? Path.Combine(CSLocalUGCHandler.GetScenarioDataPath(), filename) : CustomScenarioCache.GetPath(long.Parse(filename)));
		string text2 = Path.Combine(empty, txtfile);
		if (File.Exists(text2))
		{
			return File.ReadAllText(text2);
		}
		if (File.Exists(text2 + ".txt"))
		{
			return File.ReadAllText(text2 + ".txt");
		}
		return null;
	}

	public string GetActionData(Disease.EDiseaseType diseaseType)
	{
		return diseaseType switch
		{
			Disease.EDiseaseType.NEURAX => actionsDataNeurax, 
			Disease.EDiseaseType.NECROA => actionsDataZombie, 
			Disease.EDiseaseType.SIMIAN_FLU => actionsDataSimian, 
			_ => actionsData, 
		};
	}
}
