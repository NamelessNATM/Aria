// Extracted from Monolith
public class DynamicNewsLoader : MonoBehaviour
{
	public static DynamicNewsLoader instance;

	private string gameInfoURL = "http://s.ndemiccreations.com/plague/multiplayerConfig.txt";

	private string dynamicNewsURL = "http://s-cdn.ndemiccreations.com/LANG/plague/dn/0";

	private string dynamicPopupURL = "http://s.ndemiccreations.com/plague/open";

	private string dynamicPopupURLTest = "http://s1.ndemiccreations.com/plague/open";

	internal string dynamicNewsText;

	internal string dynamicPopupText;

	private int sessionID;

	private string loadedLanguage;

	private void Start()
	{
		instance = this;
		CLocalisationManager.languageChangeEvent += LanguageChanged;
		string languageCode = CLocalisationManager.GetLanguageCode(CLocalisationManager.ActiveLanguage);
		sessionID = CUtils.IntRand(0, (int)Mathf.Pow(2f, 30f));
		StartCoroutine(LoadMultiplayerVersionConfig(isThrowPopup: false));
		StartCoroutine(LoadPopup(languageCode));
		StartCoroutine(LoadNews(languageCode));
	}

	public void RefreshMultiplayerConfig()
	{
		StartCoroutine(LoadMultiplayerVersionConfig(isThrowPopup: true));
	}

	private IEnumerator LoadMultiplayerVersionConfig(bool isThrowPopup)
	{
		WWW www = new WWW(gameInfoURL + "?rnd=" + UnityEngine.Random.Range(0, 9999999));
		yield return www;
		if (www.isDone && string.IsNullOrEmpty(www.error))
		{
			string[] qParams = www.text.Split('&');
			for (int i = 0; i < qParams.Length; i++)
			{
				string pName = qParams[i].Split('=')[0];
				string pData = Uri.UnescapeDataString(qParams[i].Split('=')[1]);
				switch (pName)
				{
				case "version":
					int.TryParse(pData, out CGameManager.multiplayerVersionRequired);
					break;
				case "beta_version":
					int.TryParse(pData, out CGameManager.betaMultiplayerVersionRequired);
					break;
				case "rating_start":
					int.TryParse(pData, out CGameManager.multiplayerLobbyRatingSearchStartBounds);
					break;
				case "rating_increment":
					int.TryParse(pData, out CGameManager.multiplayerLobbyRatingSearchIncrement);
					break;
				case "min_refresh":
					int.TryParse(pData, out CGameManager.multiplayerLobbyMinRefresh);
					break;
				case "max_refresh":
					int.TryParse(pData, out CGameManager.multiplayerLobbyMaxRefresh);
					break;
				case "dist_wait_1":
					int.TryParse(pData, out CGameManager.multiplayerLobbyDistanceWait1);
					break;
				case "dist_wait_2":
					int.TryParse(pData, out CGameManager.multiplayerLobbyDistanceWait2);
					break;
				case "ignore_rating_wait":
					int.TryParse(pData, out CGameManager.multiplayerIgnoreRankWaitTime);
					break;
				case "ignore_rating_on_version":
					int.TryParse(pData, out CGameManager.multiplayerIgnoreRatingOnVersion);
					break;
				case "ignore_last_player":
					int.TryParse(pData, out CGameManager.multiplayerIgnoreLastPlayerWaitTime);
					break;
				}
			}
			if ((isThrowPopup && (CNetworkManager.network as CNetworkSteam).GameNetworkVersion < CGameManager.multiplayerVersionRequired) || ((CNetworkManager.network as CNetworkSteam).IsBeta && (CNetworkManager.network as CNetworkSteam).GameNetworkVersion < CGameManager.betaMultiplayerVersionRequired))
			{
				IGameScreen screen = CUIManager.instance.GetScreen("MainMenuScreen");
				screen.HideAllSubScreens();
				screen.ShowInitialSubScreen();
				(screen as CMainMenuScreen).OnMultiplayerVersionError();
			}
		}
		else
		{
			CGameManager.multiplayerVersionRequired = 99999999;
			UnityEngine.Debug.LogError("Error game info: " + www.error);
		}
	}

	private void LanguageChanged(string str, string code)
	{
		StopAllCoroutines();
		StartCoroutine(LoadNews(code));
		StartCoroutine(LoadPopup(code));
	}

	private IEnumerator LoadNews(string code)
	{
		if (code != loadedLanguage)
		{
			CGameManager.dynamicNewsText = PlayerPrefs.GetString("lastDynamicNews" + code, string.Empty);
			WWW www = new WWW(dynamicNewsURL.Replace("LANG", code));
			yield return www;
			if (www.isDone && string.IsNullOrEmpty(www.error))
			{
				dynamicNewsText = www.text;
				PlayerPrefs.SetString("lastDynamicNews" + code, dynamicNewsText);
				CGameManager.dynamicNewsText = dynamicNewsText;
			}
			else
			{
				UnityEngine.Debug.LogError("Error loading news: " + www.error);
			}
			loadedLanguage = code;
		}
	}

	private IEnumerator LoadPopup(string code)
	{
		if (!(code != loadedLanguage))
		{
			yield break;
		}
		string serverRequest7 = CUtils.LoadData("Dynamic/game_services_request");
		if (!string.IsNullOrEmpty(serverRequest7))
		{
			serverRequest7 = serverRequest7.Replace("Player_UID", SystemInfo.deviceUniqueIdentifier);
			serverRequest7 = serverRequest7.Replace("\"Player_SID\"", sessionID.ToString());
			serverRequest7 = serverRequest7.Replace("Player_Lang", code);
			serverRequest7 = serverRequest7.Replace("Player_Ver", COptionsManager.instance.version);
			serverRequest7 = serverRequest7.Replace("Player_Popups", PlayerPrefs.GetString("Dynamic_Popups_Shown", string.Empty));
			serverRequest7 = serverRequest7.Replace("Player_Files", PlayerPrefs.GetString("Dynamic_Files_Shown", string.Empty));
			serverRequest7 = serverRequest7.Replace("\"Player_FirstTime\"", PlayerPrefs.GetString("Player_FirstTime", "0"));
		}
		WWW www = new WWW(postData: Encoding.ASCII.GetBytes(serverRequest7), url: dynamicPopupURL);
		yield return www;
		if (www.isDone && string.IsNullOrEmpty(www.error))
		{
			dynamicPopupText = www.text;
			JSONNode jsonNode = JSON.Parse(dynamicPopupText);
			JSONNode jsonMsg = jsonNode["msg"];
			if (jsonMsg == null)
			{
				CGameManager.dynamicPopupText = string.Empty;
			}
			else
			{
				CGameManager.dynamicPopupText = jsonMsg.ToString();
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Error loading popup: " + www.error);
		}
		loadedLanguage = code;
	}
}
