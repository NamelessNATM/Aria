// Extracted from Monolith
	public enum EventTypeGet
	{
		WaitTimes,
		ActiveGames
	}

	private static NdemicAnalytics _instance;

	public static NdemicAnalytics instance
	{
		get
		{
			if (_instance == null)
			{
				GameObject gameObject = new GameObject("Ndemic Analytics");
				_instance = gameObject.AddComponent<NdemicAnalytics>();
			}
			return _instance;
		}
	}

	private static bool isOwner => clientID == hostID;

	private static CSteamID lobbyID
	{
		get
		{
			CNetworkSteam cNetworkSteam = CNetworkManager.network as CNetworkSteam;
			if (cNetworkSteam != null)
			{
				return cNetworkSteam.LobbyHandler.CurrentLobbyID;
			}
			return CSteamID.Nil;
		}
	}

	private static CSteamID hostID => SteamMatchmaking.GetLobbyOwner(lobbyID);

	private static CSteamID clientID => SteamUser.GetSteamID();

	private static string lobbyIDHash
	{
		get
		{
			if (lobbyID != CSteamID.Nil)
			{
				return Md5Sum(lobbyID.ToString());
			}
			return string.Empty;
		}
	}

	private static string hostIDHash
	{
		get
		{
			if (hostID != CSteamID.Nil)
			{
				return Md5Sum(hostID.ToString());
			}
			return string.Empty;
		}
	}

	private static string clientIDHash
	{
		get
		{
			if (clientID != CSteamID.Nil)
			{
				return Md5Sum(clientID.ToString());
			}
			return string.Empty;
		}
	}

	public static void OpenURL(string link)
	{
		if (!string.IsNullOrEmpty(link) && link != "0")
		{
			Application.OpenURL("http://l.ndemiccreations.com/?" + link);
		}
	}

	private void Awake()
	{
		if (_instance == null)
		{
			_instance = this;
		}
	}

	protected IEnumerator Post(string url, WWWForm data)
	{
		WWW www = new WWW(url, data);
		yield return www;
		if (!string.IsNullOrEmpty(www.error))
		{
			UnityEngine.Debug.LogError(www.error);
		}
		else
		{
			UnityEngine.Debug.Log("Ndemic Analytics sent: " + url);
		}
	}

	protected IEnumerator Post(string url)
	{
		WWW www = new WWW(url);
		yield return www;
		if (!string.IsNullOrEmpty(www.error))
		{
			UnityEngine.Debug.LogError(www.error);
		}
		else
		{
			UnityEngine.Debug.Log("Ndemic Analytics sent: " + url);
		}
	}

	protected IEnumerator Get(string url, Action<string> callback)
	{
		WWW www = new WWW(url);
		yield return www;
		if (!string.IsNullOrEmpty(www.error))
		{
			UnityEngine.Debug.LogError(www.error);
			yield break;
		}
		UnityEngine.Debug.Log(url + "Ndemic Analytics recieved: " + www.text);
		callback?.Invoke(www.text);
	}

	public static void RecordTechAnalytics(IGame.GameType gameType, int difficulty, string steamID, string steamName, int rating, bool isValidForStats, int winner, List<Technology> techs, List<Gene> genes, Disease.EDiseaseType diseaseType, string countryID, string coopAllyName = "", string coopAllySteamID = "")
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		if (techs != null)
		{
			for (int i = 0; i < techs.Count; i++)
			{
				Technology technology = techs[i];
				if (CGameManager.localPlayerInfo.disease.IsTechEvolved(technology.id))
				{
					stringBuilder.Append(technology.id).Append(",");
				}
			}
		}
		if (techs != null)
		{
			for (int j = 0; j < genes.Count; j++)
			{
				if (genes[j] == null || string.IsNullOrEmpty(genes[j].id))
				{
					stringBuilder2.Append("empty,");
				}
				else
				{
					stringBuilder2.Append(genes[j].id).Append(",");
				}
			}
		}
		string url = "http://s.ndemiccreations.com/plague/winlosestats";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("steamID", steamID);
		wWWForm.AddField("steamName", steamName);
		wWWForm.AddField("ladderIncrease", rating * 5 - 4 + 37 * Encoding.UTF8.GetBytes(steamName).Length);
		wWWForm.AddField("validForStats", isValidForStats ? 1 : 0);
		wWWForm.AddField("rating", rating);
		wWWForm.AddField("win", winner);
		wWWForm.AddField("diseaseType", diseaseType.ToString());
		wWWForm.AddField("techs", stringBuilder.ToString());
		wWWForm.AddField("genes", stringBuilder2.ToString());
		wWWForm.AddField("country", countryID);
		UnityEngine.Debug.Log("----isValidForStats:" + isValidForStats + ", rating:" + rating);
		if (gameType == IGame.GameType.CoopMP)
		{
			wWWForm.AddField("type", "coop");
			wWWForm.AddField("difficulty", difficulty);
			wWWForm.AddField("coopBestAlly", coopAllyName);
			wWWForm.AddField("allySteamID", coopAllySteamID);
		}
		instance.StartCoroutine(instance.RecordTechCo(gameType, difficulty, url, wWWForm, isValidForStats));
	}

	private IEnumerator RecordTechCo(IGame.GameType gameType, int difficulty, string url, WWWForm data, bool isValidForStats)
	{
		yield return instance.StartCoroutine(instance.Post(url, data));
		if (isValidForStats)
		{
			MultiplayerRankings.instance.LoadMyMultiplayerRanking(gameType, difficulty);
		}
	}

	public static void PostEvent(EventTypePost analyticsType, int value = -1, int value2 = -1, int value3 = -1, string value4 = "")
	{
		string text = string.Empty;
		if (string.IsNullOrEmpty(lobbyIDHash) || string.IsNullOrEmpty(clientIDHash) || string.IsNullOrEmpty(hostIDHash))
		{
			UnityEngine.Debug.Log("Analytics cannot be stored");
			return;
		}
		switch (analyticsType)
		{
		case EventTypePost.GameStart:
			text = "http://s.ndemiccreations.com/plague/mpstats_gamestart?lobbyid=" + WWW.EscapeURL(lobbyIDHash) + ((!isOwner) ? ("&clientid=" + WWW.EscapeURL(clientIDHash)) : ("&hostid=" + WWW.EscapeURL(clientIDHash))) + "&wait=" + value + "&rating=" + value2 + "&opp_rating=" + value3 + "&country=" + value4;
			break;
		case EventTypePost.SendPing:
			text = "http://s.ndemiccreations.com/plague/mpstats_ping?lobbyid=" + WWW.EscapeURL(lobbyIDHash) + "&steamid=" + WWW.EscapeURL(clientIDHash);
			break;
		case EventTypePost.Disconnect:
			text = "http://s.ndemiccreations.com/plague/mpstats_disconnect?lobbyid=" + WWW.EscapeURL(lobbyIDHash) + "&steamid=" + WWW.EscapeURL(clientIDHash);
			break;
		case EventTypePost.Finish:
			text = "http://s.ndemiccreations.com/plague/mpstats_finish?lobbyid=" + WWW.EscapeURL(lobbyIDHash) + "&steamid=" + WWW.EscapeURL(clientIDHash);
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (CGameManager.gameType == IGame.GameType.CoopMP)
			{
				text += "&type=coop";
			}
			instance.StartCoroutine(instance.Post(text));
		}
	}

	public static void GetEvent(EventTypeGet analyticsType, Action<string> callback)
	{
		string text = string.Empty;
		switch (analyticsType)
		{
		case EventTypeGet.WaitTimes:
			text = "http://s.ndemiccreations.com/plague/mpstats_waittimes";
			break;
		case EventTypeGet.ActiveGames:
			text = "http://s.ndemiccreations.com/plague/mpstats_activegames";
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (CGameManager.gameType == IGame.GameType.CoopMP)
			{
				text += "?type=coop";
			}
			instance.StartCoroutine(instance.Get(text, callback));
		}
	}

	private static string Md5Sum(string strToEncrypt)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		byte[] bytes = uTF8Encoding.GetBytes(strToEncrypt);
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		byte[] array = mD5CryptoServiceProvider.ComputeHash(bytes);
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			text += Convert.ToString(array[i], 16).PadLeft(2, '0');
		}
		return text.PadLeft(32, '0');
	}
}
