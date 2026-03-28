// Extracted from Monolith
public class CNetworkSteam : INetwork
{
	public delegate void OnUserStatsReceived(CSteamID forSteamUserID);

	public delegate void OnGameVersionMismatch(bool isOlder);

	public delegate void OnRPCSent(RPCData rpcData);

	public delegate void OnRPCReceive(RPCData rpcData);

	public int GameNetworkVersion;

	public bool IsBeta;

	private int StatsVersion = 7;

	private Callback<UserStatsReceived_t> userStatsReceivedCallback;

	private Callback<UserStatsStored_t> userStatsStoredCallback;

	private Callback<P2PSessionRequest_t> p2pSessionRequestCallback;

	private Callback<P2PSessionConnectFail_t> p2pSessionConnectFailCallback;

	private Callback<GlobalStatsReceived_t> globalStatsReceivedCallback;

	private IDictionary<Type, HashSet<MethodInfo>> rpcMethodCache;

	private List<RPCData> incomingRPCs;

	private GameObject pollObject;

	private SteamLobbyHandler steamLobbyHandler;

	private bool isServer;

	private bool isOfflineGame;

	public OnUserStatsReceived onUserStatsReceived;

	public OnGameVersionMismatch onGameVersionMismatch;

	private int logBufferSize;

	private int totalDataSent;

	private float dataTime;

	private CConfirmOverlay inviteDialogue;

	private bool joinDialogueShowing;

	private CSteamID lobbyId;

	private List<CSteamID> inviteLobbyIDs = new List<CSteamID>();

	private List<CSteamID> inviteUserIDs = new List<CSteamID>();

	public SteamLobbyHandler LobbyHandler => steamLobbyHandler;

	public override bool IsServer => isServer || isOfflineGame;

	public override bool IsOfflineGame => isOfflineGame;

	public override bool IsInternetAvailable => SteamManager.Initialized && SteamUser.BLoggedOn();

	public override CNetworkManager.ENetworkState NetworkState
	{
		get
		{
			return base.NetworkState;
		}
		set
		{
			if (value != base.NetworkState)
			{
				base.NetworkState = value;
				if (this.onNetworkStateChanged != null)
				{
					this.onNetworkStateChanged(value);
				}
			}
		}
	}

	public bool WasGameStartedBySteamLobbyInvite
	{
		get
		{
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			foreach (string text in commandLineArgs)
			{
				if (text == "+connect_lobby")
				{
					return true;
				}
			}
			return false;
		}
	}

	public event Action<CNetworkManager.ENetworkState> onNetworkStateChanged;

	public event OnRPCSent onRPCSent;

	public event OnRPCReceive onRPCReceive;

	public override IPlayerInfo GetPlayerInfo(string playerID)
	{
		CSteamID steamID = default(CSteamID);
		if (ulong.TryParse(playerID, out steamID.m_SteamID) && connectedPlayerInfos != null && connectedPlayerInfos.Count > 0)
		{
			return connectedPlayerInfos.Find((IPlayerInfo player) => (player as CPlayerInfoSteam).steamID == steamID) as CPlayerInfoSteam;
		}
		return null;
	}

	public override void OnInitialize()
	{
		rpcMethodCache = new Dictionary<Type, HashSet<MethodInfo>>();
		incomingRPCs = new List<RPCData>();
		UnityEngine.Debug.Log("*******************************************SteamManager.Initialized:" + SteamManager.Initialized);
		if (SteamManager.Initialized)
		{
			SteamManager.AddCleanupCallback(base.Terminate);
			userStatsReceivedCallback = Callback<UserStatsReceived_t>.Create(UserStatsReceived);
			userStatsStoredCallback = Callback<UserStatsStored_t>.Create(UserStatsStored);
			p2pSessionRequestCallback = Callback<P2PSessionRequest_t>.Create(P2PSessionRequestCallback);
			p2pSessionConnectFailCallback = Callback<P2PSessionConnectFail_t>.Create(P2PSessionConnectFail);
			globalStatsReceivedCallback = Callback<GlobalStatsReceived_t>.Create(GlobalStatsReceived);
			if (localPlayerInfo == null)
			{
				CSteamID steamID = SteamUser.GetSteamID();
				localPlayerInfo = new CPlayerInfoSteam();
				localPlayerInfo.name = SteamFriends.GetPersonaName();
				((CPlayerInfoSteam)localPlayerInfo).steamID = steamID;
				((CPlayerInfoSteam)localPlayerInfo).countryCode = SteamUtils.GetIPCountry();
				DownloadAvatarTexture(localPlayerInfo as CPlayerInfoSteam, isLarge: true);
				MultiplayerRankings.instance.Init();
				SteamUserStats.RequestCurrentStats();
				SteamUserStats.RequestGlobalStats(0);
			}
			if (!connectedPlayerInfos.Contains(localPlayerInfo))
			{
				connectedPlayerInfos.Add(localPlayerInfo);
			}
			if (!pollObject)
			{
				pollObject = new GameObject("Steam Network Poller");
				pollObject.AddComponent<SteamNetworkPoller>();
				pollObject.transform.parent = base.gameObject.transform;
			}
			steamLobbyHandler = new SteamLobbyHandler();
			steamLobbyHandler.Initialize();
			SteamLobbyHandler obj = steamLobbyHandler;
			obj.onSteamLobbyDataUpdated = (SteamLobbyHandler.OnSteamLobbyDataUpdated)Delegate.Combine(obj.onSteamLobbyDataUpdated, new SteamLobbyHandler.OnSteamLobbyDataUpdated(OnLobbyDataUpdated));
			SteamLobbyHandler obj2 = steamLobbyHandler;
			obj2.onSteamLobbyCreated = (SteamLobbyHandler.OnSteamLobbyCreated)Delegate.Combine(obj2.onSteamLobbyCreated, new SteamLobbyHandler.OnSteamLobbyCreated(OnSteamLobbyCreated));
			SteamLobbyHandler obj3 = steamLobbyHandler;
			obj3.onSteamLobbyEntered = (SteamLobbyHandler.OnSteamLobbyEntered)Delegate.Combine(obj3.onSteamLobbyEntered, new SteamLobbyHandler.OnSteamLobbyEntered(OnSteamLobbyEntered));
			SteamLobbyHandler obj4 = steamLobbyHandler;
			obj4.onSteamLobbiesFound = (SteamLobbyHandler.OnSteamLobbiesFound)Delegate.Combine(obj4.onSteamLobbiesFound, new SteamLobbyHandler.OnSteamLobbiesFound(OnSteamLobbiesFound));
			SteamLobbyHandler obj5 = steamLobbyHandler;
			obj5.onSteamLobbyInvite = (SteamLobbyHandler.OnSteamLobbyInvite)Delegate.Combine(obj5.onSteamLobbyInvite, new SteamLobbyHandler.OnSteamLobbyInvite(OnSteamLobbyInvite));
			SteamLobbyHandler obj6 = steamLobbyHandler;
			obj6.onSteamLobbyConnectionError = (SteamLobbyHandler.OnSteamLobbyConnectionError)Delegate.Combine(obj6.onSteamLobbyConnectionError, new SteamLobbyHandler.OnSteamLobbyConnectionError(OnSteamLobbyConnectionError));
		}
		else
		{
			UnityEngine.Debug.LogError("Unable to validate steam interface");
		}
		NetworkState = CNetworkManager.ENetworkState.Idle;
	}

	public override void OnTerminate()
	{
		UnityEngine.Debug.Log("CNetworkSteam.OnTerminate");
		if (userStatsReceivedCallback != null)
		{
			userStatsReceivedCallback.Unregister();
		}
		if (userStatsStoredCallback != null)
		{
			userStatsStoredCallback.Unregister();
		}
		if (globalStatsReceivedCallback != null)
		{
			globalStatsReceivedCallback.Unregister();
		}
		if (p2pSessionRequestCallback != null)
		{
			p2pSessionRequestCallback.Unregister();
		}
		if (p2pSessionConnectFailCallback != null)
		{
			p2pSessionConnectFailCallback.Unregister();
		}
		if (rpcMethodCache != null)
		{
			rpcMethodCache.Clear();
		}
		if (incomingRPCs != null)
		{
			incomingRPCs.Clear();
		}
		for (int i = 0; i < connectedPlayerInfos.Count; i++)
		{
			if (connectedPlayerInfos[i] != LocalPlayerInfo)
			{
				try
				{
					SteamNetworking.CloseP2PSessionWithUser((connectedPlayerInfos[i] as CPlayerInfoSteam).steamID);
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError("Error closing p2p session:\n" + ex);
				}
			}
		}
		if (steamLobbyHandler != null)
		{
			SteamLobbyHandler obj = steamLobbyHandler;
			obj.onSteamLobbyDataUpdated = (SteamLobbyHandler.OnSteamLobbyDataUpdated)Delegate.Remove(obj.onSteamLobbyDataUpdated, new SteamLobbyHandler.OnSteamLobbyDataUpdated(OnLobbyDataUpdated));
			SteamLobbyHandler obj2 = steamLobbyHandler;
			obj2.onSteamLobbyCreated = (SteamLobbyHandler.OnSteamLobbyCreated)Delegate.Remove(obj2.onSteamLobbyCreated, new SteamLobbyHandler.OnSteamLobbyCreated(OnSteamLobbyCreated));
			SteamLobbyHandler obj3 = steamLobbyHandler;
			obj3.onSteamLobbyEntered = (SteamLobbyHandler.OnSteamLobbyEntered)Delegate.Remove(obj3.onSteamLobbyEntered, new SteamLobbyHandler.OnSteamLobbyEntered(OnSteamLobbyEntered));
			SteamLobbyHandler obj4 = steamLobbyHandler;
			obj4.onSteamLobbiesFound = (SteamLobbyHandler.OnSteamLobbiesFound)Delegate.Remove(obj4.onSteamLobbiesFound, new SteamLobbyHandler.OnSteamLobbiesFound(OnSteamLobbiesFound));
			SteamLobbyHandler obj5 = steamLobbyHandler;
			obj5.onSteamLobbyInvite = (SteamLobbyHandler.OnSteamLobbyInvite)Delegate.Remove(obj5.onSteamLobbyInvite, new SteamLobbyHandler.OnSteamLobbyInvite(OnSteamLobbyInvite));
			SteamLobbyHandler obj6 = steamLobbyHandler;
			obj6.onSteamLobbyConnectionError = (SteamLobbyHandler.OnSteamLobbyConnectionError)Delegate.Remove(obj6.onSteamLobbyConnectionError, new SteamLobbyHandler.OnSteamLobbyConnectionError(OnSteamLobbyConnectionError));
			steamLobbyHandler.Terminate();
		}
		isServer = false;
		isOfflineGame = false;
		NetworkState = CNetworkManager.ENetworkState.Idle;
	}

	private void LoadPlayerData(ref CPlayerInfoSteam steamPlayer, bool requestUserStats = false)
	{
		CSteamID steamID = steamPlayer.steamID;
		if (requestUserStats)
		{
			SteamUserStats.RequestUserStats(steamID);
		}
		steamPlayer.name = SteamFriends.GetFriendPersonaName(steamID);
		DownloadAvatarTexture(steamPlayer, isLarge: true);
	}

	private void DownloadAvatarTexture(CPlayerInfoSteam steamPlayer, bool isLarge)
	{
		StartCoroutine(LoadAvatarTextureCo(steamPlayer, isLarge));
	}

	private IEnumerator LoadAvatarTextureCo(CPlayerInfoSteam steamPlayer, bool isLarge)
	{
		int handle = -1;
		if (isLarge)
		{
			steamPlayer.largeAvatar = null;
			while (handle == -1)
			{
				handle = SteamFriends.GetLargeFriendAvatar(steamPlayer.steamID);
				yield return null;
			}
		}
		else
		{
			steamPlayer.avatar = null;
			while (handle == -1)
			{
				handle = SteamFriends.GetSmallFriendAvatar(steamPlayer.steamID);
				yield return null;
			}
		}
		Texture2D texture = null;
		if (SteamUtils.GetImageSize(handle, out var width, out var height))
		{
			byte[] channels = new byte[4 * width * height];
			bool hasLoadedTexture = false;
			float startTime = Time.time;
			while (!hasLoadedTexture && Time.time < startTime + 10f)
			{
				if (SteamUtils.GetImageRGBA(handle, channels, channels.Length * 1))
				{
					Color32[] colors = new Color32[width * height];
					for (int colorIndex = 0; colorIndex < colors.Length; colorIndex++)
					{
						int offset = colorIndex * 4;
						colors[colorIndex].r = channels[offset++];
						colors[colorIndex].g = channels[offset++];
						colors[colorIndex].b = channels[offset++];
						colors[colorIndex].a = channels[offset++];
					}
					texture = new Texture2D((int)width, (int)height, TextureFormat.RGBA32, mipmap: false);
					texture.SetPixels32(colors);
					texture.Apply();
					hasLoadedTexture = true;
				}
				yield return null;
			}
		}
		if (isLarge)
		{
			steamPlayer.largeAvatar = texture;
		}
		else
		{
			steamPlayer.avatar = texture;
		}
	}

	public override void SaveLocalPlayerData()
	{
		FieldInfo[] fields = typeof(PlayerStats).GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (fieldInfo.FieldType == typeof(int))
			{
				if (!SteamUserStats.SetStat(fieldInfo.Name, (int)fieldInfo.GetValue(localPlayerInfo.playerStats)))
				{
					UnityEngine.Debug.LogError("Failed to write " + fieldInfo.Name);
				}
			}
			else if (fieldInfo.FieldType == typeof(float))
			{
				if (!SteamUserStats.SetStat(fieldInfo.Name, (float)fieldInfo.GetValue(localPlayerInfo.playerStats)))
				{
					UnityEngine.Debug.LogError("Failed to write " + fieldInfo.Name);
				}
			}
			else
			{
				UnityEngine.Debug.LogError("Unsupported field type: " + fieldInfo.FieldType);
			}
		}
		SteamUserStats.StoreStats();
	}

	public void CheckForPreStartupLobyInvite()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		CMainStartSubScreen cMainStartSubScreen = UnityEngine.Object.FindObjectOfType<CMainStartSubScreen>();
		IGameScreen gameScreen = cMainStartSubScreen.gameScreen;
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			string text = commandLineArgs[i];
			if (text == "+connect_lobby")
			{
				ulong result = 0uL;
				if (ulong.TryParse(commandLineArgs[i + 1], out result))
				{
					CSteamID lobbyID = new CSteamID(result);
					Analytics.Event("MP Invited Game", "Offline");
					Analytics.Event("Start Multiplayer");
					CGameManager.gameType = IGame.GameType.Classic;
					CUIManager.instance.SaveBreadcrumbCurrent();
					gameScreen.HideSubScreen("Start");
					CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("MultiplayerLobby"));
					LobbyHandler.EnterLobby(lobbyID);
				}
				break;
			}
		}
	}

	private void GlobalStatsReceived(GlobalStatsReceived_t globalStats)
	{
		UnityEngine.Debug.Log("GLOBAL STATS RECEIVED CALLBACK");
		if (globalStats.m_nGameID == SteamUtils.GetAppID().m_AppId && globalStats.m_eResult == EResult.k_EResultOK)
		{
			UnityEngine.Debug.Log("global stats receivd for :" + globalStats.m_nGameID);
			SteamUserStats.GetGlobalStat("MP_Coop_Lifetime_Bubbles_Popped", out double pData);
			UnityEngine.Debug.Log("COOP GLOBAL BUBBLES: " + pData);
			SteamUserStats.GetGlobalStat("MP_VS_Lifetime_Bubbles_Popped", out pData);
			UnityEngine.Debug.Log("VS GLOBAL BUBBLES: " + pData);
			SteamUserStats.GetGlobalStat("SP_Lifetime_Bubbles_Popped", out pData);
			UnityEngine.Debug.Log("SP GLOBAL BUBBLES: " + pData);
		}
	}

	private void UserStatsReceived(UserStatsReceived_t userStats)
	{
		UnityEngine.Debug.Log("USER STATS RECEIVED CALLBACK");
		if (userStats.m_nGameID == SteamUtils.GetAppID().m_AppId && userStats.m_eResult == EResult.k_EResultOK)
		{
			UnityEngine.Debug.Log("User stats received for :" + userStats.m_steamIDUser);
			IPlayerInfo playerInfo = connectedPlayerInfos.Find((IPlayerInfo a) => (a as CPlayerInfoSteam).steamID == userStats.m_steamIDUser);
			if (playerInfo != null)
			{
				FieldInfo[] fields = typeof(PlayerStats).GetFields();
				FieldInfo[] array = fields;
				foreach (FieldInfo fieldInfo in array)
				{
					if (fieldInfo.FieldType == typeof(int))
					{
						if (!SteamUserStats.GetUserStat(userStats.m_steamIDUser, fieldInfo.Name, out int pData))
						{
							UnityEngine.Debug.LogWarning("Failed to read " + fieldInfo.Name);
						}
						else
						{
							fieldInfo.SetValue(playerInfo.playerStats, pData);
						}
					}
					else if (fieldInfo.FieldType == typeof(float))
					{
						if (!SteamUserStats.GetUserStat(userStats.m_steamIDUser, fieldInfo.Name, out float pData2))
						{
							UnityEngine.Debug.LogWarning("Failed to read " + fieldInfo.Name);
						}
						else
						{
							fieldInfo.SetValue(playerInfo.playerStats, pData2);
						}
					}
					else
					{
						UnityEngine.Debug.LogWarning("Unsupported field type: " + fieldInfo.FieldType);
					}
				}
				playerInfo.statsLoaded = true;
				if (SteamUser.GetSteamID() == userStats.m_steamIDUser)
				{
					if (StatsVersion > playerInfo.playerStats.MP_StatsVersion)
					{
						playerInfo.playerStats.Reset(StatsVersion);
					}
					bool flag = false;
					if (playerInfo.playerStats.MP_Coop_BestScore_v4_0 <= 0)
					{
						flag = true;
						playerInfo.playerStats.MP_Coop_BestScore_v4_0 = 999999;
					}
					if (playerInfo.playerStats.MP_Coop_BestScore_v4_1 <= 0)
					{
						flag = true;
						playerInfo.playerStats.MP_Coop_BestScore_v4_1 = 999999;
					}
					if (playerInfo.playerStats.MP_Coop_BestScore_v4_2 <= 0)
					{
						flag = true;
						playerInfo.playerStats.MP_Coop_BestScore_v4_2 = 999999;
					}
					if (flag)
					{
						CNetworkManager.network.SaveLocalPlayerData();
					}
				}
				if (onUserStatsReceived != null)
				{
					onUserStatsReceived(userStats.m_steamIDUser);
				}
			}
			else
			{
				UnityEngine.Debug.LogError("Received stats for unknown steam ID: " + userStats.m_steamIDUser);
				for (int j = 0; j < connectedPlayerInfos.Count; j++)
				{
					UnityEngine.Debug.LogError("Player " + j + " ID: " + (connectedPlayerInfos[j] as CPlayerInfoSteam).steamID);
				}
			}
		}
		else
		{
			UnityEngine.Debug.Log("Failed to download user stats");
		}
	}

	private void UserStatsStored(UserStatsStored_t value)
	{
		if (value.m_nGameID == SteamUtils.GetAppID().m_AppId)
		{
			if (value.m_eResult == EResult.k_EResultOK)
			{
				UnityEngine.Debug.Log("Successfully saved stats to the server.");
			}
			else
			{
				UnityEngine.Debug.LogWarning("Failed to save stats to the server.");
			}
		}
	}

	public override void ConnectGameSession()
	{
		MultiplayerLobbyScreen.instance.LobbyDebug("CNetworkSteam.ConnectGameSession - IsServer:" + IsServer);
		if (IsServer)
		{
			UnityEngine.Debug.Log(Time.realtimeSinceStartup + " SEND CONNECT RPC");
			networkView.RPC(NetworkChannel.Game, "RPCConnectGameSession", RPCTarget.Others, true);
		}
	}

	public void P2PSessionConnectFail(P2PSessionConnectFail_t fail)
	{
		EP2PSessionError eP2PSessionError = (EP2PSessionError)fail.m_eP2PSessionError;
		EP2PSessionError eP2PSessionError2 = eP2PSessionError;
		if (eP2PSessionError2 == EP2PSessionError.k_EP2PSessionErrorTimeout)
		{
			UnityEngine.Debug.LogError(string.Concat("P2P session connection failure to ", fail.m_steamIDRemote, " error: The remote user isn't responding. This could be because no physical connection could be made, or the remote end isn't calling AcceptP2PSessionWithUser. ", NetworkState));
		}
		else
		{
			UnityEngine.Debug.LogError(string.Concat("P2P session connection failure to ", fail.m_steamIDRemote, " error: ", fail.m_eP2PSessionError));
		}
		MultiplayerGame multiplayerGame = CGameManager.game as MultiplayerGame;
		if (NetworkState == CNetworkManager.ENetworkState.InGame)
		{
			multiplayerGame.EndGame(IGame.EndGameReason.LOST_CONNECTION);
		}
		else if (CGameManager.game != null)
		{
			CGameManager.game.AddChatMessage(null, "Connection has been lost");
		}
	}

	public void P2PSessionRequestCallback(P2PSessionRequest_t request)
	{
		UnityEngine.Debug.Log("REQUEST CALLBACK: " + request.m_steamIDRemote);
		if (connectedPlayerInfos.Find((IPlayerInfo a) => (a as CPlayerInfoSteam).steamID == request.m_steamIDRemote) != null)
		{
			SteamNetworking.AcceptP2PSessionWithUser(request.m_steamIDRemote);
		}
		else if (LobbyHandler.IsUserInLobby(request.m_steamIDRemote))
		{
			SteamNetworking.AcceptP2PSessionWithUser(request.m_steamIDRemote);
		}
		else
		{
			UnityEngine.Debug.LogError("P2P request from user not in lobby: " + request.m_steamIDRemote);
		}
	}

	[RPC]
	private void RPCConnectGameSession()
	{
		MultiplayerLobbyScreen.instance.LobbyDebug(Time.realtimeSinceStartup + " RPCConnectGameSession - from:" + (localPlayerInfo as CPlayerInfoSteam).steamID.ToString());
		UnityEngine.Debug.Log(Time.realtimeSinceStartup + " RPC CONNECT GAME SESSION: ");
		networkView.RPC(NetworkChannel.Game, "RPCGameSessionConnected", RPCTarget.All, (localPlayerInfo as CPlayerInfoSteam).steamID.ToString());
	}

	[RPC]
	private void RPCGameSessionConnected(string playerID)
	{
		MultiplayerLobbyScreen.instance.LobbyDebug(Time.realtimeSinceStartup + " RPCGameSessionConnected(" + playerID + ")");
		UnityEngine.Debug.Log(Time.realtimeSinceStartup + " SESSION CONNECTED: " + playerID);
		NetworkState = CNetworkManager.ENetworkState.InGame;
	}

	private EP2PSend SendType(bool flush)
	{
		return (!flush) ? EP2PSend.k_EP2PSendReliableWithBuffering : EP2PSend.k_EP2PSendReliable;
	}

	private void LogRPCSend(RPCData rpcData, int packet, bool flush)
	{
	}

	public override void SendRPC(RPCData rpcData, IPlayerInfo targetPlayerInfo = null, bool flush = false)
	{
		if (isOfflineGame)
		{
			if (targetPlayerInfo != null && targetPlayerInfo == LocalPlayerInfo)
			{
				incomingRPCs.Add(rpcData);
			}
			else if (rpcData.target == RPCTarget.Host)
			{
				RPCData.ExpandMethodParameters(ref rpcData, this);
				incomingRPCs.Add(rpcData);
			}
		}
		else if (targetPlayerInfo != null)
		{
			if (targetPlayerInfo == LocalPlayerInfo)
			{
				incomingRPCs.Add(rpcData);
			}
			else
			{
				byte[] array = rpcData.Serialize();
				RPCData.TrimMethodParameters(ref rpcData);
				CSteamID steamID = (targetPlayerInfo as CPlayerInfoSteam).steamID;
				LogRPCSend(rpcData, array.Length, flush);
				SteamNetworking.SendP2PPacket(steamID, array, (uint)array.Length, SendType(flush), (int)rpcData.channel);
			}
		}
		else if (rpcData.target == RPCTarget.Host)
		{
			if (IsServer)
			{
				RPCData.ExpandMethodParameters(ref rpcData, this);
				incomingRPCs.Add(rpcData);
			}
			else
			{
				RPCData.TrimMethodParameters(ref rpcData);
				byte[] array2 = rpcData.Serialize();
				CSteamID lobbyOwner = SteamMatchmaking.GetLobbyOwner(steamLobbyHandler.CurrentLobbyID);
				LogRPCSend(rpcData, array2.Length, flush);
				SteamNetworking.SendP2PPacket(lobbyOwner, array2, (uint)array2.Length, SendType(flush), (int)rpcData.channel);
			}
		}
		else
		{
			RPCData.TrimMethodParameters(ref rpcData);
			byte[] array3 = rpcData.Serialize();
			for (int i = 0; i < connectedPlayerInfos.Count; i++)
			{
				CPlayerInfoSteam cPlayerInfoSteam = connectedPlayerInfos[i] as CPlayerInfoSteam;
				if (cPlayerInfoSteam != localPlayerInfo as CPlayerInfoSteam)
				{
					LogRPCSend(rpcData, array3.Length, flush);
					SteamNetworking.SendP2PPacket(cPlayerInfoSteam.steamID, array3, (uint)array3.Length, SendType(flush), (int)rpcData.channel);
				}
			}
			if (rpcData.target == RPCTarget.All)
			{
				RPCData.ExpandMethodParameters(ref rpcData, this);
				incomingRPCs.Add(rpcData);
			}
			else
			{
				rpcData.Recycle();
			}
		}
		if (this.onRPCSent != null)
		{
			this.onRPCSent(rpcData);
		}
	}

	public void PollSteamNetwork(NetworkChannel channel)
	{
		bool flag = true;
		while (flag)
		{
			uint pcubMsgSize = 0u;
			if (SteamNetworking.IsP2PPacketAvailable(out pcubMsgSize, (int)channel) && pcubMsgSize != 0)
			{
				byte[] array = new byte[pcubMsgSize];
				if (SteamNetworking.ReadP2PPacket(array, pcubMsgSize, out var _, out var _, (int)channel))
				{
					RPCData rpcData = RPCData.Unserialize(array);
					RPCData.ExpandMethodParameters(ref rpcData, this);
					incomingRPCs.Add(rpcData);
				}
			}
			else
			{
				flag = false;
			}
		}
		if (channel > (NetworkChannel)0 || NetworkState != CNetworkManager.ENetworkState.JoiningLobby)
		{
			for (int i = 0; i < incomingRPCs.Count; i++)
			{
				RPCData rPCData = incomingRPCs[i];
				ProcessRPC(rPCData);
				rPCData.Recycle();
			}
		}
		else if (incomingRPCs.Count > 0)
		{
			foreach (RPCData incomingRPC in incomingRPCs)
			{
				incomingRPC.Recycle();
			}
			UnityEngine.Debug.LogWarning("Received and ignored " + incomingRPCs.Count + " RPC calls due to not being connected.");
		}
		incomingRPCs.Clear();
	}

	private void ProcessRPC(RPCData rpcData)
	{
		if (rpcData == null)
		{
			return;
		}
		INetworkView networkView = CNetworkManager.network.FindNetworkView(rpcData.viewID);
		if (!networkView)
		{
			UnityEngine.Debug.LogError("NetworkView not found for id: " + rpcData.viewID);
			return;
		}
		Type[] array = Type.EmptyTypes;
		if (rpcData.parameters.Length > 0)
		{
			array = new Type[rpcData.parameters.Length];
			for (int i = 0; i < rpcData.parameters.Length; i++)
			{
				array[i] = ((rpcData.parameters[i] != null) ? rpcData.parameters[i].GetType() : null);
			}
		}
		MonoBehaviour[] components = networkView.GetComponents<MonoBehaviour>();
		bool flag = false;
		bool flag2 = false;
		MonoBehaviour[] array2 = components;
		foreach (MonoBehaviour monoBehaviour in array2)
		{
			Type type = monoBehaviour.GetType();
			HashSet<MethodInfo> hashSet;
			if (!rpcMethodCache.ContainsKey(type))
			{
				hashSet = new HashSet<MethodInfo>();
				MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				for (int k = 0; k < methods.Length; k++)
				{
					if (methods[k].IsDefined(typeof(RPC), inherit: false))
					{
						hashSet.Add(methods[k]);
					}
				}
				rpcMethodCache[type] = hashSet;
			}
			else
			{
				hashSet = rpcMethodCache[type];
			}
			foreach (MethodInfo item in hashSet)
			{
				if (!(item.Name == rpcData.method))
				{
					continue;
				}
				flag2 = true;
				ParameterInfo[] parameters = item.GetParameters();
				if (parameters.Length != rpcData.parameters.Length)
				{
					continue;
				}
				bool flag3 = true;
				bool flag4 = false;
				for (int l = 0; l < parameters.Length; l++)
				{
					if (array[l] != null && parameters[l].ParameterType != array[l] && !parameters[l].ParameterType.IsAssignableFrom(array[l]))
					{
						bool flag5 = (parameters[l].ParameterType == typeof(double) && (array[l] == typeof(float) || array[l] == typeof(int) || array[l] == typeof(long))) || (parameters[l].ParameterType == typeof(float) && array[l] == typeof(int)) || (parameters[l].ParameterType == typeof(long) && array[l] == typeof(int));
						if (parameters[l].ParameterType.IsArray && array[l].IsArray)
						{
							flag4 = true;
						}
						if (!flag5 && !flag4)
						{
							flag3 = false;
							UnityEngine.Debug.Log(string.Concat("COULDNT MATCH ON FIELD: ", parameters[l].Name, " parameter type: ", parameters[l].ParameterType, " arg: ", array[l]));
						}
						break;
					}
				}
				if (!flag3)
				{
					continue;
				}
				try
				{
					if (flag4)
					{
						for (int m = 0; m < parameters.Length; m++)
						{
							if (!parameters[m].ParameterType.IsArray || !array[m].IsArray)
							{
								continue;
							}
							Type elementType = parameters[m].ParameterType.GetElementType();
							if (elementType != typeof(object))
							{
								object[] array3 = (object[])rpcData.parameters[m];
								Array array4 = Array.CreateInstance(elementType, array3.Length);
								for (int n = 0; n < array3.Length; n++)
								{
									array4.SetValue(Convert.ChangeType(array3[n], elementType), n);
								}
								rpcData.parameters[m] = array4;
							}
						}
					}
					flag = true;
					item.Invoke(monoBehaviour, rpcData.parameters);
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError("Error calling: " + rpcData.ToString() + " (on " + networkView.name + ")\n" + ex);
				}
			}
		}
		if (!flag)
		{
			if (flag2)
			{
				UnityEngine.Debug.LogError("Unable to match [RPC] call " + rpcData.ToString() + " (on " + networkView.name + ") - Method found but parameters do not match");
			}
			else
			{
				UnityEngine.Debug.LogError("No [RPC] receiver found for " + rpcData.ToString() + " (on " + networkView.name + ") - no Method found with that name");
			}
		}
	}

	public override void SetIsOfflineGame(bool offline)
	{
		isOfflineGame = offline;
	}

	private void OnSteamLobbyCreated(CSteamID steamLobbyID)
	{
		UnityEngine.Debug.Log("Created lobby : " + steamLobbyID);
		isServer = false;
		isOfflineGame = false;
		NetworkState = CNetworkManager.ENetworkState.InLobby;
	}

	private void OnSteamLobbyEntered(CSteamID joinedSteamLobbyID, bool isLocked, uint chatPermissions)
	{
		UnityEngine.Debug.Log("Entered lobby : " + joinedSteamLobbyID);
		isServer = false;
		isOfflineGame = false;
		NetworkState = CNetworkManager.ENetworkState.InLobby;
	}

	private void OnSteamLobbiesFound(IList<CSteamID> lobbies)
	{
		UnityEngine.Debug.Log(lobbies.Count + " lobbies found");
	}

	private void OnSteamLobbyInvite(CSteamID InviterSteamID, CSteamID toSteamLobbyID)
	{
		if (!joinDialogueShowing)
		{
			UnityEngine.Debug.Log(string.Concat("Lobby invite received from ", InviterSteamID, " to lobby: ", toSteamLobbyID));
			inviteLobbyIDs.Add(toSteamLobbyID);
			inviteUserIDs.Add(InviterSteamID);
			SteamMatchmaking.RequestLobbyData(toSteamLobbyID);
		}
	}

	private void OnSteamLobbyConnectionError()
	{
		if (CUIManager.instance.GetCurrentScreen() == CUIManager.instance.initialScreen)
		{
			Analytics.Event("MP Connection Failure");
			IGameScreen screen = CUIManager.instance.GetScreen("MainMenuScreen");
			screen.HideAllSubScreens();
			screen.ShowInitialSubScreen();
			(screen as CMainMenuScreen).OnNetworkConnectionError();
		}
	}

	private void ConfirmJoinLobby(IGame.GameType gameType)
	{
		UnityEngine.Debug.Log("ConfirmJoinLobby");
		joinDialogueShowing = false;
		CUIManager.instance.HideAllOverlays();
		if (CUIManager.instance.GetCurrentScreen() == CUIManager.instance.initialScreen)
		{
			Analytics.Event("MP Invited Game", "Menu");
			Analytics.Event("Start Multiplayer");
			CUIManager.instance.ClearHistory();
			IGameScreen screen = CUIManager.instance.GetScreen("MainMenuScreen");
			CUIManager.instance.SaveBreadcrumbCurrent();
			screen.HideAllSubScreens();
			MultiplayerLobbyScreen multiplayerLobbyScreen = CUIManager.instance.GetCurrentScreen().GetSubScreen("MultiplayerLobby") as MultiplayerLobbyScreen;
			multiplayerLobbyScreen.SetGameType(gameType);
			CUIManager.instance.SetSubScreen(multiplayerLobbyScreen);
			LobbyHandler.EnterLobby(lobbyId);
		}
		else if (CGameManager.game != null)
		{
			joinDialogueShowing = true;
			inviteDialogue = CUIManager.instance.standardConfirmOverlay;
			CConfirmOverlay cConfirmOverlay = inviteDialogue;
			CConfirmOverlay.PressDelegate pressA = delegate
			{
				JoinWhenInSingleplayer();
			};
			cConfirmOverlay.ShowLocalised("IG_No_Save_Game_Warning_Title", "IG_No_Save_Game_Warning_Text", "Yes", "No", pressA, delegate
			{
				CancelJoinLobby();
			});
		}
	}

	private void JoinWhenInSingleplayer()
	{
		CGameManager.ClearGame();
		CUIManager.instance.SetupScreens();
		DynamicMusic.instance.FadeOut();
		IGameScreen screen = CUIManager.instance.GetScreen("MainMenuScreen");
		CUIManager.instance.ClearHistory();
		List<IGameSubScreen> list = new List<IGameSubScreen>();
		list.Add(screen.GetSubScreen("Main_Sub_Main"));
		CUIManager.instance.SaveBreadcrumb(screen, list);
		list.Clear();
		list.Add(screen.GetSubScreen("MultiplayerLobby"));
		CUIManager.instance.SetActiveScreen(screen, 0f, 0f, list);
		CGameManager.gameType = IGame.GameType.Classic;
		LobbyHandler.EnterLobby(lobbyId);
		Analytics.Event("MP Invited Game", "SinglePlayer");
		Analytics.Event("Start Multiplayer");
	}

	private void CancelJoinLobby()
	{
		UnityEngine.Debug.Log("CancelJoinLobby");
		joinDialogueShowing = false;
		inviteDialogue.Hide();
	}

	private void OnLobbyDataUpdated(CSteamID lobbyID, CSteamID playerID)
	{
		for (int i = 0; i < inviteLobbyIDs.Count; i++)
		{
			if (!(inviteLobbyIDs[i] == lobbyID))
			{
				continue;
			}
			GameParameters lobbyParams = LobbyHandler.GetLobbyParameters(lobbyID);
			joinDialogueShowing = true;
			inviteDialogue = CUIManager.instance.standardConfirmOverlay;
			if (lobbyParams.multiplayerGameVersion != GameNetworkVersion)
			{
				string title = "FE_Multiplayer_PopUp_Friend_Invite_Title";
				string body = "FE_Multiplayer_PopUp_Update_Error_Text";
				CConfirmOverlay cConfirmOverlay = inviteDialogue;
				CConfirmOverlay.PressDelegate pressA = delegate
				{
					CancelJoinLobby();
				};
				Dictionary<string, string> variables = new Dictionary<string, string> { 
				{
					"u",
					SteamFriends.GetFriendPersonaName(inviteUserIDs[i])
				} };
				cConfirmOverlay.ShowLocalised(title, body, "OK", null, pressA, null, null, variables, isEscapeable: false);
			}
			else
			{
				string title2 = "MP_PopUp_Lobby_Invite_Title";
				string body2 = "MP_PopUp_Lobby_Invite_Text";
				if (lobbyParams.gameType == IGame.GameType.CoopMP)
				{
					title2 = "MP_Coop_PopUp_Lobby_Invite_Title";
					body2 = "MP_Coop_PopUp_Lobby_Invite_Text";
				}
				CConfirmOverlay cConfirmOverlay2 = inviteDialogue;
				CConfirmOverlay.PressDelegate pressA = delegate
				{
					CancelJoinLobby();
				};
				cConfirmOverlay2.ShowLocalised(title2, body2, "No", "Yes", pressA, delegate
				{
					ConfirmJoinLobby(lobbyParams.gameType);
				}, null, new Dictionary<string, string> { 
				{
					"u",
					SteamFriends.GetFriendPersonaName(inviteUserIDs[i])
				} }, isEscapeable: false);
				lobbyId = lobbyID;
			}
			inviteLobbyIDs.RemoveAt(i);
			inviteUserIDs.RemoveAt(i);
			return;
		}
		for (int j = 0; j < LobbyHandler.ConnectedLobbyMembers.Count; j++)
		{
			CSteamID steamID = LobbyHandler.ConnectedLobbyMembers[j];
			if (steamID != ((CPlayerInfoSteam)localPlayerInfo).steamID)
			{
				CPlayerInfoSteam cPlayerInfoSteam = connectedPlayerInfos.Find((IPlayerInfo p) => ((CPlayerInfoSteam)p).steamID == steamID) as CPlayerInfoSteam;
				if (cPlayerInfoSteam == null)
				{
					cPlayerInfoSteam = new CPlayerInfoSteam();
					cPlayerInfoSteam.steamID = steamID;
					LoadPlayerData(ref cPlayerInfoSteam, requestUserStats: true);
					connectedPlayerInfos.Add(cPlayerInfoSteam);
				}
			}
		}
		connectedPlayerInfos.RemoveAll((IPlayerInfo playerInfo) => !LobbyHandler.ConnectedLobbyMembers.Contains((playerInfo as CPlayerInfoSteam).steamID));
		isServer = LobbyHandler.IsOwner;
	}

	public List<CPlayerInfoSteam> GetAllFriends()
	{
		List<CPlayerInfoSteam> list = new List<CPlayerInfoSteam>();
		int friendCount = SteamFriends.GetFriendCount(EFriendFlags.k_EFriendFlagAll);
		for (int i = 0; i < friendCount; i++)
		{
			CPlayerInfoSteam cPlayerInfoSteam = new CPlayerInfoSteam();
			cPlayerInfoSteam.steamID = SteamFriends.GetFriendByIndex(i, EFriendFlags.k_EFriendFlagAll);
			if (cPlayerInfoSteam.steamID == SteamUser.GetSteamID())
			{
				continue;
			}
			EPersonaState friendPersonaState = SteamFriends.GetFriendPersonaState(cPlayerInfoSteam.steamID);
			cPlayerInfoSteam.isOnline = true;
			switch (friendPersonaState)
			{
			case EPersonaState.k_EPersonaStateAway:
				cPlayerInfoSteam.playerStatus = "Away";
				break;
			case EPersonaState.k_EPersonaStateBusy:
				cPlayerInfoSteam.playerStatus = "Busy";
				break;
			case EPersonaState.k_EPersonaStateOffline:
				cPlayerInfoSteam.playerStatus = "Offline";
				cPlayerInfoSteam.isOnline = false;
				break;
			default:
				cPlayerInfoSteam.playerStatus = "Online";
				break;
			}
			if (cPlayerInfoSteam.isOnline && SteamFriends.GetFriendGamePlayed(cPlayerInfoSteam.steamID, out var pFriendGameInfo))
			{
				if (pFriendGameInfo.m_gameID.m_GameID == SteamUtils.GetAppID().m_AppId)
				{
					cPlayerInfoSteam.isInGame = true;
				}
				else
				{
					cPlayerInfoSteam.playerStatus = "Playing other game";
				}
			}
			cPlayerInfoSteam.name = SteamFriends.GetFriendPersonaName(cPlayerInfoSteam.steamID);
			DownloadAvatarTexture(cPlayerInfoSteam, isLarge: true);
			list.Add(cPlayerInfoSteam);
		}
		list.Sort((CPlayerInfoSteam y, CPlayerInfoSteam x) => x.isInGame.CompareTo(y.isInGame) * 10 + x.isOnline.CompareTo(y.isOnline));
		return list;
	}

	[ContextMenu("Test ratings")]
	private void TestRatings()
	{
		int p1Rating = 1000;
		CPlayerInfoSteam.CalculateResult(isWin: true, ref p1Rating, 1000);
		UnityEngine.Debug.Log("   p1Rating:" + p1Rating);
	}
}
namespace AurochDigital
{
	[Serializable]
