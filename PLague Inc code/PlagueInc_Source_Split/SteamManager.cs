// Extracted from Monolith
public class SteamManager : MonoBehaviour
{
	public delegate void SteamManagerCleanup();

	private static SteamManager s_instance;

	private bool m_bInitialized;

	private SteamAPIWarningMessageHook_t m_SteamAPIWarningMessageHook;

	private static SteamManager Instance => s_instance ?? new GameObject("SteamManager").AddComponent<SteamManager>();

	public static bool Initialized => Instance.m_bInitialized;

	public static event SteamManagerCleanup cleanupFunctions;

	public static void AddCleanupCallback(SteamManagerCleanup callback)
	{
		SteamManager.cleanupFunctions = (SteamManagerCleanup)Delegate.Combine(SteamManager.cleanupFunctions, callback);
	}

	private static void SteamAPIDebugTextHook(int nSeverity, StringBuilder pchDebugText)
	{
		UnityEngine.Debug.LogWarning(pchDebugText);
	}

	private void Awake()
	{
		//Discarded unreachable code: IL_0081
		if (s_instance != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		s_instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		if (!Packsize.Test())
		{
			UnityEngine.Debug.LogError("[Steamworks.NET] Packsize Test returned false, the wrong version of Steamworks.NET is being run in this platform.", this);
		}
		try
		{
			if (SteamAPI.RestartAppIfNecessary(new AppId_t(246620u)))
			{
				Application.Quit();
				return;
			}
		}
		catch (DllNotFoundException ex)
		{
			UnityEngine.Debug.LogError("[Steamworks.NET] Could not load [lib]steam_api.dll/so/dylib. It's likely not in the correct location. Refer to the README for more details.\n" + ex, this);
			Application.Quit();
			return;
		}
		m_bInitialized = SteamAPI.Init();
		if (!m_bInitialized)
		{
			UnityEngine.Debug.LogError("[Steamworks.NET] SteamAPI_Init() failed. Refer to Valve's documentation or the comment above this line for more information.", this);
			return;
		}
		string pchName = string.Empty;
		SteamApps.GetCurrentBetaName(out pchName, 30);
		int appBuildId = SteamAppList.GetAppBuildId(new AppId_t(246620u));
		UnityEngine.Debug.Log("//////////////////////////////////////////////\nPlague Inc: Branch[" + pchName + "] BuildID[" + appBuildId + "]\n//////////////////////////////////////////////");
	}

	private void OnEnable()
	{
		if (s_instance == null)
		{
			s_instance = this;
		}
		if (m_bInitialized && m_SteamAPIWarningMessageHook == null)
		{
			m_SteamAPIWarningMessageHook = SteamAPIDebugTextHook;
			SteamClient.SetWarningMessageHook(m_SteamAPIWarningMessageHook);
		}
	}

	private void OnDestroy()
	{
		if (!(s_instance != this))
		{
			if (SteamManager.cleanupFunctions != null)
			{
				SteamManager.cleanupFunctions();
			}
			SteamManager.cleanupFunctions = null;
			s_instance = null;
			if (m_bInitialized)
			{
				SteamAPI.Shutdown();
			}
		}
	}

	private void Update()
	{
		if (m_bInitialized)
		{
			SteamAPI.RunCallbacks();
		}
	}
}
