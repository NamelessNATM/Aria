// Extracted from Monolith
		public class NumericalFilterDesc
		{
			public string key;

			public int value;

			public ELobbyComparison comparisonType;
		}

		public delegate void OnSteamLobbyCreated(CSteamID steamLobbyID);

		public delegate void OnSteamLobbyEntered(CSteamID joinedSteamLobbyID, bool isLocked, uint chatPermissions);

		public delegate void OnSteamGameVersionMismatch(bool isOlder);

		public delegate void OnSteamLobbiesFound(IList<CSteamID> lobbies);

		public delegate void OnSteamLobbyDataUpdated(CSteamID steamLobbyID, CSteamID dataUpdatedSteamID);

		public delegate void OnSteamLobbyInvite(CSteamID InviterSteamID, CSteamID toSteamLobbyID);

		public delegate void OnSteamLobbyConnectionError();

		private CallResult<LobbyCreated_t> lobbyCreatedCallResult;

		private CallResult<LobbyEnter_t> lobbyEnterCallResult;

		private CallResult<LobbyMatchList_t> lobbyMatchListCallResult;

		private Callback<LobbyDataUpdate_t> lobbyDataUpdateCallback;

		private Callback<LobbyInvite_t> lobbyInviteCallback;

		private Callback<LobbyChatUpdate_t> lobbyChatUpdateCallback;

		private GameParameters currentLobbyGameParameters;

		private int currentRatingDifferential;

		private CSteamID currentLobbyID;

		private float lobbyWaitTime;

		private IList<CSteamID> connectedLobbyMembers;

		public OnSteamLobbyCreated onSteamLobbyCreated;

		public OnSteamLobbyEntered onSteamLobbyEntered;

		public OnSteamGameVersionMismatch onSteamGameVersionMismatch;

		public OnSteamLobbiesFound onSteamLobbiesFound;

		public OnSteamLobbyDataUpdated onSteamLobbyDataUpdated;

		public OnSteamLobbyInvite onSteamLobbyInvite;

		public OnSteamLobbyConnectionError onSteamLobbyConnectionError;

		public IList<CSteamID> ConnectedLobbyMembers => connectedLobbyMembers;

		public bool IsOwner => currentLobbyID != CSteamID.Nil && SteamUser.GetSteamID() == SteamMatchmaking.GetLobbyOwner(currentLobbyID);

		public CSteamID CurrentLobbyID => currentLobbyID;

		public void Initialize()
		{
			lobbyEnterCallResult = CallResult<LobbyEnter_t>.Create(SteamLobbyEntered);
			lobbyDataUpdateCallback = Callback<LobbyDataUpdate_t>.Create(SteamLobbyUpdated);
			lobbyDataUpdateCallback.Register(SteamLobbyUpdated);
			lobbyInviteCallback = Callback<LobbyInvite_t>.Create(SteamLobbyInvite);
			lobbyInviteCallback.Register(SteamLobbyInvite);
			lobbyChatUpdateCallback = Callback<LobbyChatUpdate_t>.Create(SteamLobbyChatUpdate);
			lobbyChatUpdateCallback.Register(SteamLobbyChatUpdate);
			currentLobbyID = CSteamID.Nil;
			connectedLobbyMembers = new List<CSteamID>();
		}

		public void Terminate()
		{
			onSteamLobbyCreated = null;
			onSteamLobbyEntered = null;
			onSteamGameVersionMismatch = null;
			onSteamLobbiesFound = null;
			onSteamLobbyDataUpdated = null;
			onSteamLobbyConnectionError = null;
			if (lobbyCreatedCallResult != null)
			{
				lobbyCreatedCallResult.Cancel();
				lobbyCreatedCallResult = null;
			}
			if (lobbyEnterCallResult != null)
			{
				lobbyEnterCallResult.Cancel();
				lobbyEnterCallResult = null;
			}
			if (lobbyMatchListCallResult != null)
			{
				lobbyMatchListCallResult.Cancel();
				lobbyMatchListCallResult = null;
			}
			if (lobbyDataUpdateCallback != null)
			{
				lobbyDataUpdateCallback.Unregister();
				lobbyDataUpdateCallback = null;
			}
			if (lobbyInviteCallback != null)
			{
				lobbyInviteCallback.Unregister();
				lobbyInviteCallback = null;
			}
			if (currentLobbyID != CSteamID.Nil)
			{
				SteamMatchmaking.LeaveLobby(currentLobbyID);
			}
			currentLobbyID = CSteamID.Nil;
			connectedLobbyMembers.Clear();
		}

		public void FindLobby(GameParameters gameParameters, int ratingDifferential, float waitTime, string lastPlayerIDPlayed, bool isSilent = false)
		{
			CNetworkSteam cNetworkSteam = CNetworkManager.network as CNetworkSteam;
			if (!isSilent)
			{
				cNetworkSteam.NetworkState = CNetworkManager.ENetworkState.SearchingLobbies;
			}
			int num = gameParameters.playerRating - ratingDifferential;
			int num2 = gameParameters.playerRating + ratingDifferential;
			if (waitTime >= (float)CGameManager.multiplayerIgnoreRankWaitTime || gameParameters.multiplayerGameVersion == CGameManager.multiplayerIgnoreRatingOnVersion || CGameManager.IsCoopMPGame)
			{
				num = 0;
				num2 = 9999999;
			}
			List<StringFilterDesc> list = new List<StringFilterDesc>();
			if (waitTime < (float)CGameManager.multiplayerIgnoreLastPlayerWaitTime)
			{
				list.Add(new StringFilterDesc
				{
					key = "hostPlayerID",
					value = lastPlayerIDPlayed,
					comparisonType = ELobbyComparison.k_ELobbyComparisonNotEqual
				});
			}
			List<NumericalFilterDesc> list2 = new List<NumericalFilterDesc>();
			list2.Add(new NumericalFilterDesc
			{
				key = "playerRating",
				value = num,
				comparisonType = ELobbyComparison.k_ELobbyComparisonEqualToOrGreaterThan
			});
			list2.Add(new NumericalFilterDesc
			{
				key = "playerRating",
				value = num2,
				comparisonType = ELobbyComparison.k_ELobbyComparisonEqualToOrLessThan
			});
			list2.Add(new NumericalFilterDesc
			{
				key = "multiplayerGameVersion",
				value = gameParameters.multiplayerGameVersion,
				comparisonType = ELobbyComparison.k_ELobbyComparisonEqual
			});
			list2.Add(new NumericalFilterDesc
			{
				key = "multiplayerGameType",
				value = (int)gameParameters.gameType,
				comparisonType = ELobbyComparison.k_ELobbyComparisonEqual
			});
			List<NumericalFilterDesc> withNumericalFilters = list2;
			MultiplayerLobbyScreen.instance.LobbyDebug("FIND LOBBY between " + num + " and " + num2 + " with version " + gameParameters.multiplayerGameVersion + " after waiting for " + waitTime + " seconds");
			List<KeyValuePair<string, int>> withNearValueFilters = null;
			if (!CGameManager.IsCoopMPGame)
			{
				List<KeyValuePair<string, int>> list3 = new List<KeyValuePair<string, int>>();
				list3.Add(new KeyValuePair<string, int>("playerRating", gameParameters.playerRating));
				withNearValueFilters = list3;
			}
			ELobbyDistanceFilter withDistanceFilter = ELobbyDistanceFilter.k_ELobbyDistanceFilterDefault;
			if (waitTime > (float)CGameManager.multiplayerLobbyDistanceWait2)
			{
				withDistanceFilter = ELobbyDistanceFilter.k_ELobbyDistanceFilterWorldwide;
			}
			else if (waitTime > (float)CGameManager.multiplayerLobbyDistanceWait1)
			{
				withDistanceFilter = ELobbyDistanceFilter.k_ELobbyDistanceFilterFar;
			}
			currentRatingDifferential = ratingDifferential;
			currentLobbyGameParameters = gameParameters;
			RequestLobbyList(list, withNumericalFilters, withNearValueFilters, withDistanceFilter);
		}

		public void CancelFindLobby()
		{
			if (lobbyMatchListCallResult != null && lobbyMatchListCallResult.IsActive())
			{
				lobbyMatchListCallResult.Cancel();
			}
		}

		public void CreateLobby(GameParameters gameParameters)
		{
			UnityEngine.Debug.Log("SteamLobbyHandler.CreateLobby");
			currentLobbyGameParameters = gameParameters;
			ELobbyType eLobbyType = ELobbyType.k_ELobbyTypePrivate;
			int numberOfPlayers = gameParameters.numberOfPlayers;
			if (numberOfPlayers < 1)
			{
				UnityEngine.Debug.Log("Not creating lobby as max members is 0");
				return;
			}
			CNetworkSteam cNetworkSteam = CNetworkManager.network as CNetworkSteam;
			cNetworkSteam.NetworkState = CNetworkManager.ENetworkState.CreatingLobby;
			if (lobbyCreatedCallResult != null && lobbyCreatedCallResult.IsActive())
			{
				lobbyCreatedCallResult.Cancel();
				MultiplayerLobbyScreen.instance.LobbyDebug("Lobby creation query alreadyin process therefore cancelling before new query");
			}
			lobbyCreatedCallResult = CallResult<LobbyCreated_t>.Create(SteamLobbyCreated);
			SteamAPICall_t hAPICall = SteamMatchmaking.CreateLobby(eLobbyType, numberOfPlayers);
			lobbyCreatedCallResult.Set(hAPICall);
			MultiplayerLobbyScreen.instance.LobbyDebug(string.Concat("Creating lobby. Type : ", eLobbyType, " MaxMembers :", numberOfPlayers, " by user: ", SteamUser.GetSteamID()));
		}

		public void InviteUserToLobby(CSteamID inviteeSteamID)
		{
			if (currentLobbyID != CSteamID.Nil && currentLobbyID.IsLobby() && currentLobbyID.IsValid() && inviteeSteamID != CSteamID.Nil)
			{
				Analytics.Event("MP Attempted Friend Invite");
				if (!SteamMatchmaking.InviteUserToLobby(currentLobbyID, inviteeSteamID))
				{
					UnityEngine.Debug.Log(string.Concat("Could not invite user :", inviteeSteamID, " to lobby. As your not connected to steamservers"));
				}
			}
			else
			{
				UnityEngine.Debug.Log(string.Concat("Could not invite user :", inviteeSteamID, " to lobby. Ensure your lobby owner and  whether current lobby is valid"));
			}
		}

		public void EnterLobby(CSteamID lobbyID)
		{
			LeaveLobby();
			CNetworkManager.network.NetworkState = CNetworkManager.ENetworkState.JoiningLobby;
			UnityEngine.Debug.Log("EnterLobby - lobbyID:" + lobbyID);
			if (lobbyEnterCallResult != null && lobbyEnterCallResult.IsActive())
			{
				lobbyEnterCallResult.Cancel();
				UnityEngine.Debug.Log("Lobby joining query alreadyin process therefore cancelling before new query");
			}
			lobbyEnterCallResult = CallResult<LobbyEnter_t>.Create(SteamLobbyEntered);
			SteamAPICall_t hAPICall = SteamMatchmaking.JoinLobby(lobbyID);
			lobbyEnterCallResult.Set(hAPICall);
			UnityEngine.Debug.Log("Joining lobby. LobbyID: " + lobbyID);
		}

		public void LeaveLobby()
		{
			UnityEngine.Debug.Log("SteamLobbyHandler.LeaveLobby - currentLobbyID:" + currentLobbyID);
			if (currentLobbyID != CSteamID.Nil)
			{
				UnityEngine.Debug.Log("Leaving lobby. LobbyID: " + currentLobbyID);
				SteamMatchmaking.LeaveLobby(currentLobbyID);
				connectedLobbyMembers.Clear();
				currentLobbyID = CSteamID.Nil;
			}
		}

		public void RequestLobbyList(IList<StringFilterDesc> withStringFilters = null, IList<NumericalFilterDesc> withNumericalFilters = null, IList<KeyValuePair<string, int>> withNearValueFilters = null, ELobbyDistanceFilter withDistanceFilter = ELobbyDistanceFilter.k_ELobbyDistanceFilterDefault, int maxResults = 50)
		{
			string text = string.Empty;
			string text2;
			if (withStringFilters != null)
			{
				foreach (StringFilterDesc withStringFilter in withStringFilters)
				{
					text2 = text;
					text = string.Concat(text2, "STR [", withStringFilter.key, "]: ", withStringFilter.value, ", comp:", withStringFilter.comparisonType, ", ");
					SteamMatchmaking.AddRequestLobbyListStringFilter(withStringFilter.key, withStringFilter.value, withStringFilter.comparisonType);
				}
			}
			if (withNumericalFilters != null)
			{
				foreach (NumericalFilterDesc withNumericalFilter in withNumericalFilters)
				{
					text2 = text;
					text = string.Concat(text2, "NUM [", withNumericalFilter.key, "]: ", withNumericalFilter.value, ", comp:", withNumericalFilter.comparisonType, ", ");
					SteamMatchmaking.AddRequestLobbyListNumericalFilter(withNumericalFilter.key, withNumericalFilter.value, withNumericalFilter.comparisonType);
				}
			}
			if (withNearValueFilters != null)
			{
				foreach (KeyValuePair<string, int> withNearValueFilter in withNearValueFilters)
				{
					text2 = text;
					text = text2 + "NEAR [" + withNearValueFilter.Key + "]: " + withNearValueFilter.Value + ", ";
					SteamMatchmaking.AddRequestLobbyListNearValueFilter(withNearValueFilter.Key, withNearValueFilter.Value);
				}
			}
			text2 = text;
			text = string.Concat(text2, "DIST: ", withDistanceFilter, ", ");
			SteamMatchmaking.AddRequestLobbyListDistanceFilter(withDistanceFilter);
			text2 = text;
			text = text2 + "MAX RES: " + maxResults + ", ";
			SteamMatchmaking.AddRequestLobbyListResultCountFilter(maxResults);
			MultiplayerLobbyScreen.instance.LobbyDebug(text);
			if (lobbyMatchListCallResult != null && lobbyMatchListCallResult.IsActive())
			{
				lobbyMatchListCallResult.Cancel();
				MultiplayerLobbyScreen.instance.LobbyDebug("Lobby list request query alreadyin process therefore cancelling before new query");
			}
			lobbyMatchListCallResult = CallResult<LobbyMatchList_t>.Create(SteamLobbyMatchList);
			SteamAPICall_t hAPICall = SteamMatchmaking.RequestLobbyList();
			lobbyMatchListCallResult.Set(hAPICall);
		}

		public GameParameters GetLobbyParameters()
		{
			return GetLobbyParameters(currentLobbyID);
		}

		public GameParameters GetLobbyParameters(CSteamID lobbyID)
		{
			IDictionary<string, string> queryData = GameParameters.GetEmptyLobbyData();
			GetLobbyData(lobbyID, ref queryData);
			GameParameters gameParameters = new GameParameters();
			try
			{
				if (queryData.ContainsKey("hostPlayerID"))
				{
					gameParameters.hostPlayerID = queryData["hostPlayerID"];
				}
				if (queryData.ContainsKey("friendMode"))
				{
					gameParameters.friendMode = (INetwork.FriendMode)(int)Enum.Parse(typeof(INetwork.FriendMode), queryData["friendMode"]);
				}
				if (queryData.ContainsKey("multiplayerGameVersion"))
				{
					gameParameters.multiplayerGameVersion = int.Parse(queryData["multiplayerGameVersion"]);
				}
				if (queryData.ContainsKey("playerRating"))
				{
					gameParameters.playerRating = int.Parse(queryData["playerRating"]);
				}
				if (queryData.ContainsKey("multiplayerGameType"))
				{
					gameParameters.gameType = (IGame.GameType)int.Parse(queryData["multiplayerGameType"]);
					return gameParameters;
				}
				return gameParameters;
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("Cannot parse diseaseMode: " + ex);
				return gameParameters;
			}
		}

		public void AbortLobbyListRequest()
		{
			if (lobbyMatchListCallResult != null && lobbyMatchListCallResult.IsActive())
			{
				lobbyMatchListCallResult.Cancel();
				UnityEngine.Debug.Log("Lobby list request query alreadyin process therefore cancelling");
			}
		}

		public void GetLobbyData(CSteamID forSteamLobbyID, ref IDictionary<string, string> queryData)
		{
			int numLobbyMembers = SteamMatchmaking.GetNumLobbyMembers(forSteamLobbyID);
			bool flag = false;
			for (int i = 0; i < numLobbyMembers; i++)
			{
				CSteamID lobbyMemberByIndex = SteamMatchmaking.GetLobbyMemberByIndex(forSteamLobbyID, i);
				if (SteamUser.GetSteamID() == lobbyMemberByIndex)
				{
					flag = true;
					break;
				}
			}
			if (queryData == null)
			{
				return;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(queryData);
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				queryData[item.Key] = SteamMatchmaking.GetLobbyData(forSteamLobbyID, item.Key);
			}
		}

		public void SetCurrentLobbyScope(ELobbyType lobbyType)
		{
			if (currentLobbyID != CSteamID.Nil && SteamUser.GetSteamID() == SteamMatchmaking.GetLobbyOwner(currentLobbyID))
			{
				SteamMatchmaking.SetLobbyType(currentLobbyID, lobbyType);
			}
			else
			{
				UnityEngine.Debug.LogError("Could not change lobby scope");
			}
		}

		public bool IsUserInLobby(CSteamID userSteamID)
		{
			for (int i = 0; i < SteamMatchmaking.GetNumLobbyMembers(currentLobbyID); i++)
			{
				if (SteamMatchmaking.GetLobbyMemberByIndex(currentLobbyID, i) == userSteamID)
				{
					return true;
				}
			}
			return false;
		}

		private void SteamLobbyCreated(LobbyCreated_t result, bool ioFailure)
		{
			if (!ioFailure && result.m_eResult == EResult.k_EResultOK)
			{
				ulong ulSteamIDLobby = result.m_ulSteamIDLobby;
				CSteamID nil = CSteamID.Nil;
				if (ulSteamIDLobby != nil.m_SteamID)
				{
					MultiplayerLobbyScreen.instance.LobbyDebug("Lobby created successfully. LobbyID :" + result.m_ulSteamIDLobby);
					currentLobbyID = new CSteamID(result.m_ulSteamIDLobby);
					connectedLobbyMembers.Add(SteamUser.GetSteamID());
					if (currentLobbyGameParameters != null)
					{
						if (currentLobbyGameParameters.friendMode == INetwork.FriendMode.Public)
						{
							MultiplayerLobbyScreen.instance.LobbyDebug("Set to public lobby");
							SetCurrentLobbyScope(ELobbyType.k_ELobbyTypePublic);
						}
						foreach (KeyValuePair<string, string> lobbyDatum in currentLobbyGameParameters.GetLobbyData())
						{
							MultiplayerLobbyScreen.instance.LobbyDebug("Setting lobby data for Lobby : " + result.m_ulSteamIDLobby + " Key: " + lobbyDatum.Key + " Value: " + lobbyDatum.Value);
							if (!SteamMatchmaking.SetLobbyData(new CSteamID(result.m_ulSteamIDLobby), lobbyDatum.Key, lobbyDatum.Value))
							{
								UnityEngine.Debug.LogError("Error Setting lobby data for Lobby : " + result.m_ulSteamIDLobby + " Key: " + lobbyDatum.Key + " Value: " + lobbyDatum.Value);
							}
						}
					}
					if (onSteamLobbyCreated != null)
					{
						onSteamLobbyCreated(currentLobbyID);
					}
					return;
				}
			}
			UnityEngine.Debug.Log("Lobby creation failed. Reason :" + result.m_eResult);
			if (onSteamLobbyConnectionError != null)
			{
				onSteamLobbyConnectionError();
			}
		}

		private void SteamLobbyEntered(LobbyEnter_t result, bool ioFailure)
		{
			MultiplayerLobbyScreen.instance.LobbyDebug("SteamLobbyEntered - ioFailure:" + ioFailure + ", res:" + (EChatRoomEnterResponse)result.m_EChatRoomEnterResponse);
			if (0 == 0 && !ioFailure && result.m_EChatRoomEnterResponse == 1)
			{
				currentLobbyID = new CSteamID(result.m_ulSteamIDLobby);
				MultiplayerLobbyScreen.instance.LobbyDebug("Joined lobby - owner: " + SteamMatchmaking.GetLobbyOwner(currentLobbyID));
				GameParameters lobbyParameters = GetLobbyParameters();
				MultiplayerLobbyScreen.instance.SetGameType(lobbyParameters.gameType);
				MultiplayerLobbyScreen.instance.CreateGame();
				UnityEngine.Debug.Log("----LOBBY GAME VERIONS:" + lobbyParameters.multiplayerGameVersion + ", my game version:" + (CNetworkManager.network as CNetworkSteam).GameNetworkVersion);
				int numLobbyMembers = SteamMatchmaking.GetNumLobbyMembers(currentLobbyID);
				if (numLobbyMembers == 2)
				{
					connectedLobbyMembers.Clear();
					for (int i = 0; i < numLobbyMembers; i++)
					{
						connectedLobbyMembers.Add(SteamMatchmaking.GetLobbyMemberByIndex(currentLobbyID, i));
					}
					if (onSteamLobbyEntered != null)
					{
						onSteamLobbyEntered(currentLobbyID, result.m_bLocked, result.m_rgfChatPermissions);
					}
				}
				else
				{
					UnityEngine.Debug.Log("Lobby enter failed. Reason: not enough members in lobby");
					LeaveLobby();
					CNetworkManager.network.NetworkState = CNetworkManager.ENetworkState.JoinLobbyFailed;
				}
			}
			else
			{
				EChatRoomEnterResponse eChatRoomEnterResponse = (EChatRoomEnterResponse)result.m_EChatRoomEnterResponse;
				UnityEngine.Debug.Log("Lobby enter failed. Reason :" + eChatRoomEnterResponse);
				CNetworkManager.network.NetworkState = CNetworkManager.ENetworkState.JoinLobbyFailed;
				string empty = string.Empty;
				EChatRoomEnterResponse eChatRoomEnterResponse2 = eChatRoomEnterResponse;
				empty = ((eChatRoomEnterResponse2 != EChatRoomEnterResponse.k_EChatRoomEnterResponseDoesntExist) ? string.Empty : "MP_PopUp_Lobby_Error_No_Longer_Exists");
				CConfirmOverlay overlay = CUIManager.instance.redSingleButtonConfirmOverlay;
				CUIManager.instance.LocalisedConfirmOverlay(pressA: delegate
				{
					CUIManager.instance.HideOverlay(overlay, -1f);
				}, overlay: overlay, title: "MP_PopUp_Lobby_Error_Title", body: empty, buttonA: "OK");
			}
		}

		private void SteamLobbyMatchList(LobbyMatchList_t result, bool ioFailure)
		{
			if (!ioFailure)
			{
				MultiplayerLobbyScreen.instance.LobbyDebug("SteamLobbyMatchList.result.m_nLobbiesMatching:" + result.m_nLobbiesMatching);
				bool flag = false;
				if (result.m_nLobbiesMatching != 0)
				{
					IList<CSteamID> list = new List<CSteamID>();
					for (int i = 0; i < result.m_nLobbiesMatching; i++)
					{
						CSteamID lobbyByIndex = SteamMatchmaking.GetLobbyByIndex(i);
						if (lobbyByIndex.IsValid())
						{
							list.Add(lobbyByIndex);
						}
					}
					if (onSteamLobbiesFound != null)
					{
						onSteamLobbiesFound(list);
					}
					foreach (CSteamID item in list)
					{
						MultiplayerLobbyScreen.instance.LobbyDebug(string.Concat("----currentLobbyID:", currentLobbyID, ", lobby id[", item, "]"));
						if (currentLobbyID != item)
						{
							EnterLobby(item);
							flag = true;
							break;
						}
					}
				}
				if (!flag && currentLobbyID == CSteamID.Nil)
				{
					CreateLobby(currentLobbyGameParameters);
				}
			}
			else
			{
				UnityEngine.Debug.Log("Failed whilst retrieving match list. ioFailure : " + ioFailure);
			}
		}

		private void SteamLobbyUpdated(LobbyDataUpdate_t result)
		{
			if (result.m_bSuccess != 0)
			{
				if (onSteamLobbyDataUpdated != null)
				{
					onSteamLobbyDataUpdated(new CSteamID(result.m_ulSteamIDLobby), new CSteamID(result.m_ulSteamIDMember));
				}
			}
			else
			{
				UnityEngine.Debug.Log("Tried to request lobby data from invalid lobby");
			}
		}

		private void SteamLobbyInvite(LobbyInvite_t result)
		{
			CSteamID toSteamLobbyID = new CSteamID(result.m_ulSteamIDLobby);
			if (toSteamLobbyID.IsValid())
			{
				if (onSteamLobbyInvite != null)
				{
					onSteamLobbyInvite(new CSteamID(result.m_ulSteamIDUser), toSteamLobbyID);
				}
			}
			else
			{
				UnityEngine.Debug.Log("Invitation recieved from " + result.m_ulSteamIDUser + " however inviter lobby is invalid");
			}
		}

		private void SteamLobbyChatUpdate(LobbyChatUpdate_t result)
		{
			CSteamID cSteamID = new CSteamID(result.m_ulSteamIDLobby);
			if (cSteamID.IsValid() && cSteamID.IsLobby())
			{
				MultiplayerLobbyScreen.instance.LobbyDebug(string.Concat("Lobby chat update. Lobby ID: ", cSteamID, " ", (EChatMemberStateChange)result.m_rgfChatMemberStateChange));
				int rgfChatMemberStateChange = (int)result.m_rgfChatMemberStateChange;
				if ((rgfChatMemberStateChange & 1) == 1)
				{
					connectedLobbyMembers.Add(new CSteamID(result.m_ulSteamIDUserChanged));
				}
				else if ((rgfChatMemberStateChange & 4) == 4)
				{
					connectedLobbyMembers.Remove(new CSteamID(result.m_ulSteamIDUserChanged));
					SteamNetworking.CloseP2PSessionWithUser(new CSteamID(result.m_ulSteamIDUserChanged));
				}
				else if ((rgfChatMemberStateChange & 2) == 2)
				{
					connectedLobbyMembers.Remove(new CSteamID(result.m_ulSteamIDUserChanged));
					SteamNetworking.CloseP2PSessionWithUser(new CSteamID(result.m_ulSteamIDUserChanged));
				}
				else if ((rgfChatMemberStateChange & 8) == 8)
				{
					connectedLobbyMembers.Remove(new CSteamID(result.m_ulSteamIDUserChanged));
					SteamNetworking.CloseP2PSessionWithUser(new CSteamID(result.m_ulSteamIDUserChanged));
				}
				else if ((rgfChatMemberStateChange & 0x10) == 16)
				{
					connectedLobbyMembers.Remove(new CSteamID(result.m_ulSteamIDUserChanged));
					SteamNetworking.CloseP2PSessionWithUser(new CSteamID(result.m_ulSteamIDUserChanged));
				}
				if (onSteamLobbyDataUpdated != null)
				{
					onSteamLobbyDataUpdated(currentLobbyID, new CSteamID(result.m_ulSteamIDUserChanged));
				}
			}
		}

		public INetwork.FriendMode GetCurrentLobbyType()
		{
			GameParameters lobbyParameters = GetLobbyParameters();
			return lobbyParameters.friendMode;
		}
	}
}
