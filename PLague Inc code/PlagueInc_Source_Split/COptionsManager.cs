// Extracted from Monolith
public class COptionsManager : MonoBehaviour
{
	public static COptionsManager instance;

	public CVideoSettings videoSettings = new CVideoSettings();

	public string version;

	private HashSet<TooltipBase> tooltipObjects = new HashSet<TooltipBase>();

	private HashSet<GameObject> interfaceObjects = new HashSet<GameObject>();

	public bool mbAutoPause = true;

	public bool mbBackPause = true;

	public bool mbExtraPopups = true;

	private EState meTooltips;

	private EInterfaceType meInterfaceType;

	internal List<GameObject> mpDynamicsObjects = new List<GameObject>();

	internal List<GameObject> mpParticlesObjects = new List<GameObject>();

	public float mouseSensivity;

	public float keySensivity;

	public bool mbPityMode;

	public EState AutoPause
	{
		set
		{
			mbAutoPause = value == EState.On;
		}
	}

	public EState BackgroundPause
	{
		set
		{
			mbBackPause = value == EState.On;
		}
	}

	public EState ExtraPopups
	{
		set
		{
			mbExtraPopups = value == EState.On;
			IGame game = CGameManager.game;
			if ((bool)game)
			{
				game.UpdateExtraPopups(mbExtraPopups);
			}
		}
	}

	public EState Tooltips
	{
		get
		{
			return meTooltips;
		}
		set
		{
			meTooltips = value;
			foreach (TooltipBase tooltipObject in tooltipObjects)
			{
				if (!tooltipObject.ignoreOptionsSettings)
				{
					tooltipObject.gameObject.SetActive(meTooltips == EState.On);
				}
			}
		}
	}

	public EInterfaceType InterfaceType
	{
		get
		{
			return meInterfaceType;
		}
		set
		{
			meInterfaceType = value;
			foreach (GameObject interfaceObject in interfaceObjects)
			{
				interfaceObject.SetActive(meInterfaceType == EInterfaceType.Full);
			}
		}
	}

	public EState ShowDynamics
	{
		get
		{
			return videoSettings.dynamicEffects;
		}
		set
		{
			videoSettings.dynamicEffects = value;
		}
	}

	public EState ShowParticles
	{
		get
		{
			return videoSettings.particleEffects;
		}
		set
		{
			videoSettings.particleEffects = value;
		}
	}

	public float MouseSensivityConverted
	{
		get
		{
			return mouseSensivity + 0.1f;
		}
		set
		{
			mouseSensivity = Mathf.Clamp01(value);
		}
	}

	public float KeySensivityConverted
	{
		get
		{
			return keySensivity + 0.1f;
		}
		set
		{
			keySensivity = Mathf.Clamp01(value);
		}
	}

	public EState PityMode
	{
		set
		{
			mbPityMode = value == EState.On;
			if (mbPityMode)
			{
				SetPityModeStatus(Disease.EDiseaseType.BACTERIA, -1);
			}
		}
	}

	public void AddDynamicsObject(GameObject ob)
	{
		if ((bool)ob)
		{
			mpDynamicsObjects.Add(ob);
			ob.SetActive(videoSettings.dynamicEffects == EState.On);
		}
	}

	public void AddParticlesObject(GameObject object_)
	{
		if ((bool)object_)
		{
			mpParticlesObjects.Add(object_);
			object_.SetActive(videoSettings.particleEffects == EState.On);
		}
	}

	private void Awake()
	{
		if ((bool)instance)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		LoadPrefs();
	}

	public void SetDynamics(bool isActive)
	{
		for (int i = 0; i < mpDynamicsObjects.Count; i++)
		{
			mpDynamicsObjects[i].SetActive(isActive);
		}
	}

	public void SetParticles(bool isActive)
	{
		for (int i = 0; i < mpParticlesObjects.Count; i++)
		{
			mpParticlesObjects[i].SetActive(isActive);
		}
	}

	public void ResetPityMode()
	{
		PlayerPrefs.DeleteKey("Pity_Mode_Popup_Status");
	}

	public void SetPityModeStatus(Disease.EDiseaseType type, int completed)
	{
		PlayerPrefs.SetString("Pity_Mode_Popup_Status", type.ToString() + "_" + completed);
	}

	public int GetPityModeStatus(Disease.EDiseaseType type)
	{
		string @string = PlayerPrefs.GetString("Pity_Mode_Popup_Status", string.Empty);
		if (string.IsNullOrEmpty(@string))
		{
			return 0;
		}
		string[] array = @string.Split(new char[1] { '_' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length >= 2)
		{
			int result = 0;
			int.TryParse(array[1], out result);
			if (result < 0)
			{
				return result;
			}
			if (array[0] == type.ToString())
			{
				return result;
			}
		}
		return 0;
	}

	public void SavePrefs()
	{
		PlayerPrefs.SetString("Pref_Accessability_Language", CLocalisationManager.ActiveLanguage);
		PlayerPrefs.SetFloat("Pref_Audio_MasterVolume", CSoundManager.instance.MasterVolume);
		PlayerPrefs.SetFloat("Pref_Audio_MusicVolume", CSoundManager.instance.MusicVolumeBase);
		PlayerPrefs.SetFloat("Pref_Audio_SFXVolume", CSoundManager.instance.SFXVolumeBase);
		PlayerPrefs.SetInt("Pref_General_BackPause", mbBackPause ? 1 : 0);
		PlayerPrefs.SetInt("Pref_General_AutoPause", mbAutoPause ? 1 : 0);
		PlayerPrefs.SetInt("Pref_General_ExtraPopups", mbExtraPopups ? 1 : 0);
		PlayerPrefs.SetString("Pref_General_Interface", meInterfaceType.ToString());
		PlayerPrefs.SetString("Pref_General_Tooltip", meTooltips.ToString());
		PlayerPrefs.SetFloat("Pref_General_Mouse_Sensitivity", mouseSensivity);
		PlayerPrefs.SetFloat("Pref_General_Key_Sensitivity", keySensivity);
		PlayerPrefs.SetInt("Pref_General_PityMode", mbPityMode ? 1 : 0);
		Application.runInBackground = !mbBackPause || CGameManager.IsMultiplayerGame;
		PlayerPrefs.SetInt("isRunInBG", (!mbBackPause) ? 1 : 0);
		Application.targetFrameRate = (int)videoSettings.targetFps;
		QualitySettings.antiAliasing = (int)videoSettings.msaaLevel;
		QualitySettings.vSyncCount = (int)videoSettings.vSync;
		QualitySettings.anisotropicFiltering = videoSettings.anisotropicFiltering;
		SetDynamics(videoSettings.dynamicEffects == EState.On);
		SetParticles(videoSettings.particleEffects == EState.On);
		string contents = DataExporter.SerializeData(videoSettings, "videooptions");
		try
		{
			File.WriteAllText(Path.Combine(string.Empty, "VideoConfig.txt"), contents);
		}
		catch (UnauthorizedAccessException ex)
		{
			UnityEngine.Debug.LogError(ex.Message);
		}
		PlayerPrefs.SetString("Pref_General_PlayVideo", videoSettings.playVideo.ToString());
		PlayerPrefs.SetString("Pref_Video_Dynamics", videoSettings.dynamicEffects.ToString());
		PlayerPrefs.SetString("Pref_Video_Particles", videoSettings.particleEffects.ToString());
		PlayerPrefs.SetInt("Pref_Video_ResolutionW", videoSettings.windowWidth);
		PlayerPrefs.SetInt("Pref_Video_ResolutionH", videoSettings.windowHeight);
		PlayerPrefs.SetString("Pref_Video_WindowMode", videoSettings.windowMode.ToString());
		PlayerPrefs.SetString("Pref_Video_AA", videoSettings.msaaLevel.ToString());
		PlayerPrefs.SetString("Pref_Video_Anisotropic", videoSettings.anisotropicFiltering.ToString());
		PlayerPrefs.SetString("Pref_Video_FPS", videoSettings.targetFps.ToString());
		PlayerPrefs.SetString("Pref_Video_VSync", videoSettings.vSync.ToString());
	}

	public void LoadPrefs()
	{
		bool flag = false;
		bool flag2 = false;
		string path = Path.Combine(string.Empty, "VideoConfig.txt");
		try
		{
			if (File.Exists(path))
			{
				flag = true;
				using StreamReader streamReader = new StreamReader(path);
				while (streamReader.Peek() >= 0)
				{
					string txt = streamReader.ReadToEnd();
					DataImporter.UnserializeData(videoSettings, txt, "videooptions");
				}
			}
			else
			{
				UnityEngine.Debug.Log("Config file not detected creating default");
				if (PlayerPrefs.HasKey("Pref_Video_ResolutionW"))
				{
					videoSettings.dynamicEffects = (EState)(int)Enum.Parse(typeof(EState), PlayerPrefs.GetString("Pref_Video_Dynamics"));
					videoSettings.particleEffects = (EState)(int)Enum.Parse(typeof(EState), PlayerPrefs.GetString("Pref_Video_Particles"));
					videoSettings.windowWidth = PlayerPrefs.GetInt("Pref_Video_ResolutionW");
					videoSettings.windowHeight = PlayerPrefs.GetInt("Pref_Video_ResolutionH");
					videoSettings.windowMode = (EWindowedType)(int)Enum.Parse(typeof(EWindowedType), PlayerPrefs.GetString("Pref_Video_WindowMode"));
					videoSettings.msaaLevel = (EAntiAliasing)(int)Enum.Parse(typeof(EAntiAliasing), PlayerPrefs.GetString("Pref_Video_AA"));
					videoSettings.anisotropicFiltering = (AnisotropicFiltering)(int)Enum.Parse(typeof(AnisotropicFiltering), PlayerPrefs.GetString("Pref_Video_Anisotropic"));
					videoSettings.targetFps = (ETargetFPS)(int)Enum.Parse(typeof(ETargetFPS), PlayerPrefs.GetString("Pref_Video_FPS"));
					videoSettings.vSync = (EVSync)(int)Enum.Parse(typeof(EVSync), PlayerPrefs.GetString("Pref_Video_VSync"));
					videoSettings.playVideo = (EState)(int)Enum.Parse(typeof(EState), PlayerPrefs.GetString("Pref_General_PlayVideo"));
				}
				else
				{
					TextAsset textAsset = Resources.Load("Data/Config/VideoConfig") as TextAsset;
					File.WriteAllText(path, textAsset.text);
					LoadPrefs();
					DataImporter.UnserializeData(videoSettings, textAsset.text, "videooptions");
				}
				flag2 = true;
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.Log(ex.Message);
		}
		LoadInGamePrefs();
		if (flag && !flag2)
		{
			videoSettings.windowWidth = Mathf.Max(videoSettings.windowWidth, 800);
			videoSettings.windowHeight = Mathf.Max(videoSettings.windowHeight, 600);
			Resolution[] resolutions = Screen.resolutions;
			bool flag3 = false;
			bool flag4 = false;
			Resolution[] array = resolutions;
			for (int i = 0; i < array.Length; i++)
			{
				Resolution resolution = array[i];
				if (videoSettings.windowWidth == resolution.width)
				{
					flag3 = true;
				}
				if (videoSettings.windowHeight == resolution.height)
				{
					flag4 = true;
				}
			}
			if (flag3 && flag4)
			{
				UnityEngine.Debug.Log("Setting resolution: " + videoSettings.windowWidth + "x" + videoSettings.windowHeight);
				Screen.SetResolution(videoSettings.windowWidth, videoSettings.windowHeight, videoSettings.windowMode == EWindowedType.Fullscreen);
			}
			else
			{
				videoSettings.windowWidth = Screen.width;
				videoSettings.windowHeight = Screen.height;
				UnityEngine.Debug.Log("Could not find supported resolution, using native: " + videoSettings.windowWidth + "x" + videoSettings.windowHeight);
			}
		}
		else
		{
			videoSettings.windowWidth = Screen.width;
			videoSettings.windowHeight = Screen.height;
			UnityEngine.Debug.Log("Found native resolution: " + videoSettings.windowWidth + "x" + videoSettings.windowHeight);
		}
		Application.runInBackground = !mbBackPause || CGameManager.IsMultiplayerGame;
		PlayerPrefs.SetInt("isRunInBG", (!mbBackPause) ? 1 : 0);
		Application.targetFrameRate = (int)videoSettings.targetFps;
		QualitySettings.antiAliasing = (int)videoSettings.msaaLevel;
		QualitySettings.vSyncCount = (int)videoSettings.vSync;
		QualitySettings.anisotropicFiltering = videoSettings.anisotropicFiltering;
		SetDynamics(videoSettings.dynamicEffects == EState.On);
		SetParticles(videoSettings.particleEffects == EState.On);
		string contents = DataExporter.SerializeData(videoSettings, "videooptions");
		File.WriteAllText(path, contents);
	}

	public void LoadInGamePrefs()
	{
		if (PlayerPrefs.GetInt("Pref_Accessability_Language_Initialise", 0) == 0)
		{
			PlayerPrefs.SetInt("Pref_Accessability_Language_Initialise", 1);
		}
		else
		{
			CLocalisationManager.ActiveLanguage = PlayerPrefs.GetString("Pref_Accessability_Language", string.Empty);
		}
		CSoundManager.instance.MasterVolume = PlayerPrefs.GetFloat("Pref_Audio_MasterVolume", 1f);
		CSoundManager.instance.MusicVolume = PlayerPrefs.GetFloat("Pref_Audio_MusicVolume", 1f);
		CSoundManager.instance.SFXVolume = PlayerPrefs.GetFloat("Pref_Audio_SFXVolume", 1f);
		mbBackPause = PlayerPrefs.GetInt("Pref_General_BackPause", 1) == 1;
		mbAutoPause = PlayerPrefs.GetInt("Pref_General_AutoPause", 1) == 1;
		mbExtraPopups = PlayerPrefs.GetInt("Pref_General_ExtraPopups", 1) == 1;
		mouseSensivity = PlayerPrefs.GetFloat("Pref_General_Mouse_Sensitivity", 0.9f);
		keySensivity = PlayerPrefs.GetFloat("Pref_General_Key_Sensitivity", 0.9f);
		mbPityMode = PlayerPrefs.GetInt("Pref_General_PityMode", 0) == 1;
		string @string = PlayerPrefs.GetString("Pref_General_Interface", EInterfaceType.Full.ToString());
		meInterfaceType = (EInterfaceType)(int)Enum.Parse(typeof(EInterfaceType), @string);
		@string = PlayerPrefs.GetString("Pref_General_PlayVideo", EState.On.ToString());
		videoSettings.playVideo = (EState)(int)Enum.Parse(typeof(EState), @string);
		@string = PlayerPrefs.GetString("Pref_General_Tooltip", EState.On.ToString());
		meTooltips = (EState)(int)Enum.Parse(typeof(EState), @string);
	}

	public bool IsCurrentVersion()
	{
		return PlayerPrefs.GetString("Version_Number", "0.0") == version;
	}

	public void SetVersion()
	{
		PlayerPrefs.SetString("Version_Number", version);
	}

	public bool IsLocalisationAccepted()
	{
		return PlayerPrefs.GetInt("Localisation_Accept", 0) == 1;
	}

	public void SetLocalisationAccepted(bool isAccepted)
	{
		PlayerPrefs.SetInt("Localisation_Accept", isAccepted ? 1 : 0);
	}

	public void StatsLoaded()
	{
		string activeLanguage = CLocalisationManager.ActiveLanguage;
		if (string.IsNullOrEmpty(activeLanguage) || !CLocalisationManager.LanguageExists(activeLanguage))
		{
			string text = SteamApps.GetCurrentGameLanguage();
			if (string.IsNullOrEmpty(text))
			{
				text = "english";
			}
			activeLanguage = (CLocalisationManager.ActiveLanguage = CLocalisationManager.SteamLanguageConversion(text));
			PlayerPrefs.SetString("Pref_Accessability_Language", activeLanguage);
		}
	}

	public void StatsNotLoaded()
	{
		string activeLanguage = CLocalisationManager.ActiveLanguage;
		if (string.IsNullOrEmpty(activeLanguage))
		{
			CLocalisationManager.ActiveLanguage = "English";
		}
	}

	public void RegisterTooltip(TooltipBase tooltip)
	{
		tooltipObjects.Add(tooltip);
		if (!tooltip.ignoreOptionsSettings)
		{
			tooltip.gameObject.SetActive(Tooltips == EState.On);
		}
	}

	public void UnregisterTooltip(TooltipBase tooltip)
	{
		tooltipObjects.Remove(tooltip);
	}

	public void RegisterInterface(GameObject interface_)
	{
		interfaceObjects.Add(interface_);
		interface_.SetActive(InterfaceType == EInterfaceType.Full);
	}
}
