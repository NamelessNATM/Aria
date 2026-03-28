// Extracted from Monolith
public class Main : MonoBehaviour
{
	private const uint appID = 246620u;

	internal static bool showSplashVideo = true;

	public static Main instance;

	[Header("Disease Colour Sets")]
	public DiseaseColourSet[] diseaseColourSets;

	public DiseaseColourSet[] zombieDiseaseColourSets;

	public DiseaseColourSet[] neuraxDiseaseColourSets;

	public DiseaseColourSet[] simianDiseaseColourSets;

	public DiseaseColourSet[] vampireDiseaseColourSets;

	public static bool DLLLoadError;

	public UIAtlas[] atlases;

	private bool reconnecting;

	private CConfirmOverlay mpDisconnect;

	private void Awake()
	{
		instance = this;
		CLocalisationManager.Initialise();
		CStatsManager.Initialise();
		CNetworkManager.InitialiseSteam();
		try
		{
			SPPluginManager.InitialisePluginCallbacks();
			MPPluginManager.InitialisePluginCallbacks();
			CoopPluginManager.InitialisePluginCallbacks();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("Error initialising plugins:\n" + ex);
			DLLLoadError = true;
		}
	}

	private IEnumerator Start()
	{
		yield return null;
		CSoundManager.instance.PlayMusic("test_music", loop: true);
		CGameManager.Initialise();
		CUIManager.instance.Initialise();
		if (DLLLoadError)
		{
			Analytics.Event("DLL Error");
			yield break;
		}
		yield return null;
		Analytics.Event("Game Opened");
		yield return new WaitForSeconds(0.5f);
		float timeout = 0f;
		while (!SteamManager.Initialized && timeout < 10f)
		{
			yield return null;
			timeout += Time.deltaTime;
		}
		if (!SteamManager.Initialized)
		{
			Analytics.Event("FAIL NO STEAM");
			COptionsManager.instance.StatsNotLoaded();
			CUIManager.instance.canSkipVideo = true;
			CUIManager.instance.initialScreen = CUIManager.instance.errorScreen;
			if (!showSplashVideo)
			{
				CUIManager.instance.ShowInitialScreen();
			}
		}
		else if (SteamApps.BIsSubscribedApp(new AppId_t(246620u)))
		{
			Analytics.Event("STEAM VALID");
			CNetworkSteam network = CNetworkManager.network as CNetworkSteam;
			if (network != null)
			{
				CNetworkSteam.OnUserStatsReceived onUserStatsReceived2 = null;
				onUserStatsReceived2 = delegate
				{
					CGameManager.CheckUnlocks();
					COptionsManager.instance.StatsLoaded();
					StatsLoaded();
					CNetworkSteam cNetworkSteam = network;
					cNetworkSteam.onUserStatsReceived = (CNetworkSteam.OnUserStatsReceived)Delegate.Remove(cNetworkSteam.onUserStatsReceived, onUserStatsReceived2);
				};
				network.onUserStatsReceived = (CNetworkSteam.OnUserStatsReceived)Delegate.Combine(network.onUserStatsReceived, onUserStatsReceived2);
				network.Initialize();
				CSteamControllerManager.instance.Initialize();
			}
			else
			{
				UnityEngine.Debug.LogError("CNetworkSteam not valid");
			}
		}
		else
		{
			Analytics.Event("FAIL NO STEAM");
			CUIManager.instance.canSkipVideo = true;
			CUIManager.instance.initialScreen = CUIManager.instance.errorScreen;
			if (!showSplashVideo)
			{
				CUIManager.instance.ShowInitialScreen();
			}
		}
	}

	private void ExtractDiseaseSprites()
	{
		HashSet<string> hashSet = new HashSet<string>();
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		List<Disease.EDiseaseType> enumList = CUtils.GetEnumList<Disease.EDiseaseType>();
		foreach (Disease.EDiseaseType item in enumList)
		{
			string txt = CGameManager.LoadGameText("Disease/" + DataImporter.GetDiseaseFile(item));
			Disease disease = DataImporter.ImportDisease(IGame.GameType.Classic, txt, loading: false, null);
			stringBuilder2.Append("*** Tech Sprites in: " + item.ToString() + " ***\n");
			stringBuilder3.Append("*** Tech Sprites in: " + item.ToString() + " ***\n");
			foreach (Technology technology in disease.technologies)
			{
				if (!hashSet.Contains(technology.baseGraphic))
				{
					hashSet.Add(technology.baseGraphic);
					stringBuilder.Append(technology.id + ":  " + technology.baseGraphic + "\n");
					stringBuilder2.Append(technology.id + ":  " + technology.baseGraphic + "\n");
					stringBuilder3.Append(technology.id + ":  " + technology.baseGraphic + "\n");
				}
				else
				{
					stringBuilder3.Append("DUPLUICATE: " + technology.id + ":  " + technology.baseGraphic + "\n");
				}
			}
		}
		File.WriteAllText(Application.dataPath + "/TechSprites.txt", stringBuilder.ToString());
		File.WriteAllText(Application.dataPath + "/TechSpritesReference.txt", stringBuilder2.ToString());
		File.WriteAllText(Application.dataPath + "/TechSpritesDuplicates.txt", stringBuilder3.ToString());
		HashSet<string> hashSet2 = new HashSet<string>();
		StringBuilder stringBuilder4 = new StringBuilder();
		UIAtlas[] array = atlases;
		foreach (UIAtlas uIAtlas in array)
		{
			stringBuilder4.Append("*** Sprites in Atlas: " + uIAtlas.name + " ***\n");
			int num = 0;
			foreach (UISpriteData sprite in uIAtlas.spriteList)
			{
				num++;
				hashSet2.Add(sprite.name);
				stringBuilder4.Append(num + ":  " + sprite.name + "\n");
			}
		}
		File.WriteAllText(Application.dataPath + "/AtlasSprites.txt", stringBuilder4.ToString());
		foreach (string item2 in hashSet)
		{
			if (hashSet2.Contains(item2))
			{
				hashSet2.Remove(item2);
			}
			else
			{
				UnityEngine.Debug.Log("Missing Sprite: " + item2);
			}
		}
		StringBuilder stringBuilder5 = new StringBuilder();
		stringBuilder5.Append("*** Unused Sprites Atlas ***\n");
		foreach (string item3 in hashSet2)
		{
			stringBuilder5.Append(item3 + "\n");
		}
		File.WriteAllText(Application.dataPath + "/RemainingSprites.txt", stringBuilder5.ToString());
	}

	private void Update()
	{
		CGameManager.GameUpdate();
		if (CNetworkManager.network.NetworkState == CNetworkManager.ENetworkState.WaitingForReconnect)
		{
			if (!reconnecting)
			{
				reconnecting = true;
				mpDisconnect = CUIManager.instance.standardConfirmOverlay;
				mpDisconnect.ShowLocalised("FE_Multiplayer_PopUp_Connection_Lost_Title", "FE_Multiplayer_PopUp_Connection_Lost_Text");
			}
		}
		else if (reconnecting)
		{
			reconnecting = false;
			if ((bool)mpDisconnect)
			{
				CUIManager.instance.HideOverlay(mpDisconnect, -1f);
			}
		}
	}

	public void StatsLoaded()
	{
		CUIManager.instance.canSkipVideo = true;
		if (!showSplashVideo)
		{
			CUIManager.instance.ShowInitialScreen();
		}
	}
}
