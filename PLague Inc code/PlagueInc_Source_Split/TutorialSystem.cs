// Extracted from Monolith
	public class TutorialSystem : MonoBehaviour
	{
		[SerializeField]
		private Camera[] uiCameras;

		protected IDictionary<string, AurochDigital.Tutorial.Module> modules;

		protected IList<ITutorial> tutorialInterfaces;

		protected string currentModuleName;

		protected string currentModuleSectionName;

		protected static string tutorialActivePrefKey = "TutorialActive";

		public static TutorialSystem Instance;

		protected bool StandaloneTutorialMode { get; set; }

		public int TutorialState { get; protected set; }

		private void Awake()
		{
			tutorialInterfaces = new List<ITutorial>();
		}

		protected virtual void Initialize()
		{
			TextAsset textAsset = EncodedResources.Load("Data/Tutorials/TutorialXMLData.xml");
			Tutorials tutorials = XMLManager.LoadXMLData<Tutorials>(textAsset.text);
			if (tutorials != null)
			{
				modules = new Dictionary<string, AurochDigital.Tutorial.Module>();
				foreach (AurochDigital.Tutorial.Module module in tutorials.modules)
				{
					modules[module.Name] = module;
				}
				TutorialState = PlayerPrefs.GetInt(tutorialActivePrefKey, -1);
				foreach (KeyValuePair<string, AurochDigital.Tutorial.Module> module2 in modules)
				{
					module2.Value.Complete = PlayerPrefs.GetInt(module2.Value.Name, 0);
				}
				if (TutorialState == -1)
				{
					TutorialState = 1;
					PlayerPrefs.SetInt(tutorialActivePrefKey, TutorialState);
					foreach (KeyValuePair<string, AurochDigital.Tutorial.Module> module3 in modules)
					{
						module3.Value.Complete = 0;
						PlayerPrefs.SetInt(module3.Value.Name, module3.Value.Complete);
					}
				}
				else if (TutorialState == 0)
				{
					foreach (KeyValuePair<string, AurochDigital.Tutorial.Module> module4 in modules)
					{
						PlayerPrefs.SetInt(module4.Value.Name, 1);
					}
				}
				else
				{
					foreach (KeyValuePair<string, AurochDigital.Tutorial.Module> module5 in modules)
					{
						module5.Value.Complete = PlayerPrefs.GetInt(module5.Value.Name, 0);
					}
				}
			}
			else
			{
				UnityEngine.Debug.LogError("Could not load XML:Data/Tutorials/ TutorialXMLData.xml");
			}
			if (StandaloneTutorialMode)
			{
				TutorialState = 1;
				PlayerPrefs.SetInt(tutorialActivePrefKey, TutorialState);
				foreach (KeyValuePair<string, AurochDigital.Tutorial.Module> module6 in modules)
				{
					module6.Value.Complete = 0;
					PlayerPrefs.SetInt(module6.Value.Name, module6.Value.Complete);
				}
			}
			currentModuleName = string.Empty;
			currentModuleSectionName = string.Empty;
		}

		public static void CheckModule(Func<bool> withCondition, string moduleName, bool updateSection = false)
		{
			TutorialSystem instance = Instance;
			if (instance == null || instance.TutorialState != 1)
			{
				return;
			}
			instance.modules.TryGetValue(moduleName, out var value);
			value.Complete = PlayerPrefs.GetInt(moduleName, value.Complete);
			if (value == null)
			{
				UnityEngine.Debug.LogError(string.Concat("Could not find module :", value, " to evaluate condition"));
			}
			else if (value.Complete == 1)
			{
				UnityEngine.Debug.LogWarning("Tutorial :" + value.Name + " already complete");
			}
			else if (!updateSection && value.SectionName != instance.currentModuleSectionName)
			{
				UnityEngine.Debug.LogWarning("Current section name do not match checked module section name [" + moduleName + "] ignoring module check");
			}
			else
			{
				if (!withCondition())
				{
					return;
				}
				foreach (ITutorial item in instance.tutorialInterfaces.ToList())
				{
					item.OnTutorialBegin(value);
				}
				instance.OnModuleUpdate(value);
			}
		}

		public void Refresh()
		{
			if (!modules.Any((KeyValuePair<string, AurochDigital.Tutorial.Module> x) => x.Value.Complete == 0))
			{
				DisableTutorial();
			}
		}

		public virtual void ResetAndRewind()
		{
			throw new NotImplementedException();
		}

		public static void DisableTutorial()
		{
			TutorialSystem instance = Instance;
			if (instance == null || instance.TutorialState != 1)
			{
				return;
			}
			instance.TutorialState = 0;
			PlayerPrefs.SetInt(tutorialActivePrefKey, instance.TutorialState);
			foreach (KeyValuePair<string, AurochDigital.Tutorial.Module> module in instance.modules)
			{
				PlayerPrefs.SetInt(module.Value.Name, 1);
				module.Value.Complete = 1;
			}
			if (!string.IsNullOrEmpty(instance.currentModuleName))
			{
				instance.modules.TryGetValue(instance.currentModuleName, out var value);
				foreach (ITutorial item in instance.tutorialInterfaces.ToList())
				{
					item.OnTutorialModeExit(value);
				}
			}
			instance.currentModuleName = string.Empty;
			instance.currentModuleSectionName = string.Empty;
		}

		public static void EnableTutorial()
		{
			TutorialSystem instance = Instance;
			if (instance == null || instance.TutorialState != 0)
			{
				return;
			}
			instance.TutorialState = 1;
			PlayerPrefs.SetInt(tutorialActivePrefKey, instance.TutorialState);
			foreach (KeyValuePair<string, AurochDigital.Tutorial.Module> module in instance.modules)
			{
				PlayerPrefs.SetInt(module.Value.Name, 0);
				module.Value.Complete = 0;
			}
			instance.currentModuleName = string.Empty;
			instance.currentModuleSectionName = string.Empty;
		}

		protected virtual void OnModuleUpdate(AurochDigital.Tutorial.Module module)
		{
			currentModuleName = string.Copy(module.Name);
			currentModuleSectionName = string.Copy(module.SectionName);
		}

		public static void RegisterInterface(ITutorial tutorialInterface)
		{
			TutorialSystem instance = Instance;
			if (instance != null && instance.tutorialInterfaces != null && !instance.tutorialInterfaces.Contains(tutorialInterface))
			{
				instance.tutorialInterfaces.Add(tutorialInterface);
			}
			else if (instance == null)
			{
				UnityEngine.Debug.LogError("Could not register:" + tutorialInterface);
			}
		}

		public static bool IsModuleActive(string moduleName = "")
		{
			TutorialSystem instance = Instance;
			if (instance == null || instance.TutorialState != 1)
			{
				return false;
			}
			if (string.IsNullOrEmpty(moduleName))
			{
				return (!string.IsNullOrEmpty(instance.currentModuleName)) ? true : false;
			}
			if (instance.currentModuleName == moduleName)
			{
				return true;
			}
			return false;
		}

		public static bool IsModuleSectionActive(string moduleSectionName = "")
		{
			TutorialSystem instance = Instance;
			if (instance == null || instance.TutorialState != 1)
			{
				return false;
			}
			if (string.IsNullOrEmpty(moduleSectionName))
			{
				return (!string.IsNullOrEmpty(instance.currentModuleSectionName)) ? true : false;
			}
			if (instance.currentModuleSectionName == moduleSectionName)
			{
				return true;
			}
			return false;
		}

		public static bool IsModuleComplete(string moduleName)
		{
			return (PlayerPrefs.GetInt(moduleName, 0) != 0) ? true : false;
		}

		public static bool IsModuleSectionComplete(string moduleSectionName = "")
		{
			TutorialSystem instance = Instance;
			if (instance == null || instance.TutorialState != 1)
			{
				return false;
			}
			if (string.IsNullOrEmpty(moduleSectionName))
			{
				foreach (KeyValuePair<string, AurochDigital.Tutorial.Module> module in instance.modules)
				{
					if (module.Value.Complete == 0)
					{
						return false;
					}
				}
				return true;
			}
			List<AurochDigital.Tutorial.Module> list = new List<AurochDigital.Tutorial.Module>();
			foreach (KeyValuePair<string, AurochDigital.Tutorial.Module> module2 in instance.modules)
			{
				if (module2.Value.SectionName == moduleSectionName)
				{
					list.Add(module2.Value);
				}
			}
			return !list.Exists((AurochDigital.Tutorial.Module s) => s.Complete == 0);
		}

		public static void MarkModuleComplete(string moduleName)
		{
			TutorialSystem instance = Instance;
			if (instance == null)
			{
				return;
			}
			foreach (KeyValuePair<string, AurochDigital.Tutorial.Module> module in instance.modules)
			{
				if (!(module.Value.Name == moduleName))
				{
					continue;
				}
				module.Value.Complete = 1;
				PlayerPrefs.SetInt(module.Value.Name, module.Value.Complete);
				UnityEngine.Debug.LogWarning("Module marked complete/skipped :" + moduleName);
				{
					foreach (ITutorial item in instance.tutorialInterfaces.ToList())
					{
						item.OnTutorialSkip(module.Value);
					}
					break;
				}
			}
		}

		public static AurochDigital.Tutorial.Module GetModule(string moduleName)
		{
			TutorialSystem instance = Instance;
			if (instance == null)
			{
				return null;
			}
			return instance.modules.SingleOrDefault((KeyValuePair<string, AurochDigital.Tutorial.Module> x) => x.Value.Name == moduleName).Value;
		}

		public static void SetLocalisedDictionary(string moduleName, Dictionary<string, string> localisedDictionary)
		{
			SetLocalisedDictionary(new string[1] { moduleName }, localisedDictionary);
		}

		public static void SetLocalisedDictionary(string[] moduleNames, Dictionary<string, string> localisedDictionary)
		{
			AurochDigital.Tutorial.Module[] array = new AurochDigital.Tutorial.Module[moduleNames.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = GetModule(moduleNames[i]);
			}
			AurochDigital.Tutorial.Module[] array2 = array;
			foreach (AurochDigital.Tutorial.Module module in array2)
			{
				if (module == null)
				{
					continue;
				}
				if (module.LocalisedDictionary == null)
				{
					module.LocalisedDictionary = localisedDictionary;
					continue;
				}
				foreach (KeyValuePair<string, string> item in localisedDictionary)
				{
					module.LocalisedDictionary[item.Key] = item.Value;
				}
			}
		}
	}
}
namespace AurochDigital.Tutorial
{
	[XmlRoot("Tutorials")]
