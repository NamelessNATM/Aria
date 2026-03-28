// Extracted from Monolith
public class MultiplayerPrototypeScreen : IGameSubScreen
{
	private CUIManager uiManager;

	private GameParameters gameParameters;

	[Header("Buttons")]
	public UIButton createLobbyButton;

	public UIButton exitLobbyButton;

	public UIButton findLobbyButton;

	public UIButton cancelFindLobbyButton;

	public UIButton startGameButton;

	public UIButton backButton;

	[Header("Popup lists")]
	public UIPopupList diseaseModePopupList;

	public UIPopupList friendModePopupList;

	public UIPopupList winConditionPopupList;

	public UIPopupList countryStartChoicePopupList;

	public UIPopupList numberOfPlayersPopupList;

	public UIToggle randomCountryStatToggle;

	[Header("Tables")]
	public UITable friendsTable;

	public MPFriendTableCell friendTableCell;

	private IList<MPFriendTableCell> friendButtons;

	public GameObject creatingLobbyOverlayPrefab;

	public override void Initialise()
	{
		base.Initialise();
		uiManager = CUIManager.instance;
		EventDelegate.Set(createLobbyButton.onClick, OnCreateLobbyButtonClick);
		EventDelegate.Set(exitLobbyButton.onClick, OnExitLobbyButtonClick);
		EventDelegate.Set(findLobbyButton.onClick, OnSearchLobbyButtonClick);
		EventDelegate.Set(cancelFindLobbyButton.onClick, OnAbortLobbySearchButtonClick);
		EventDelegate.Set(backButton.onClick, OnGoBack);
		EventDelegate.Set(startGameButton.onClick, OnStartGameButtonClick);
		EventDelegate.Set(diseaseModePopupList.onChange, OnDiseaseModeSelection);
		EventDelegate.Set(friendModePopupList.onChange, OnFriendModeSelection);
		EventDelegate.Set(winConditionPopupList.onChange, OnWinConditionSelection);
		EventDelegate.Set(countryStartChoicePopupList.onChange, OnCountryChoiceSelection);
		EventDelegate.Set(numberOfPlayersPopupList.onChange, OnNumberOfPlayersSelection);
		EventDelegate.Set(randomCountryStatToggle.onChange, OnStartRandomValueChange);
		friendButtons = new List<MPFriendTableCell>();
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
	}

	public void Update()
	{
		CNetworkSteam cNetworkSteam = CNetworkManager.network as CNetworkSteam;
		if (cNetworkSteam != null)
		{
			if (cNetworkSteam.NetworkState == CNetworkManager.ENetworkState.SearchLobbyTimeout)
			{
			}
			createLobbyButton.isEnabled = cNetworkSteam.NetworkState == CNetworkManager.ENetworkState.Idle;
			exitLobbyButton.isEnabled = cNetworkSteam.NetworkState == CNetworkManager.ENetworkState.InLobby;
			cancelFindLobbyButton.isEnabled = cNetworkSteam.NetworkState == CNetworkManager.ENetworkState.SearchingLobbies;
			startGameButton.isEnabled = cNetworkSteam.NetworkState == CNetworkManager.ENetworkState.InLobby && cNetworkSteam.NumberOfConnectedPlayers == gameParameters.numberOfPlayers && cNetworkSteam.IsServer;
			backButton.isEnabled = cNetworkSteam.NetworkState != CNetworkManager.ENetworkState.InGame;
			if (cNetworkSteam.NetworkState == CNetworkManager.ENetworkState.InLobby && cNetworkSteam.NumberOfConnectedPlayers == gameParameters.numberOfPlayers && cNetworkSteam.IsServer)
			{
				OnStartGameButtonClick();
			}
		}
	}

	public void OnGoBack()
	{
		try
		{
		}
		catch
		{
		}
		try
		{
		}
		catch
		{
		}
		uiManager.GoBack();
	}

	public void OnCreateLobbyButtonClick()
	{
	}

	public void OnExitLobbyButtonClick()
	{
		UnityEngine.Debug.Log("Exit lobby button clicked");
	}

	public void OnSearchLobbyButtonClick()
	{
		UnityEngine.Debug.Log("Search lobby button clicked");
	}

	public void OnAbortLobbySearchButtonClick()
	{
		UnityEngine.Debug.Log("Abort lobby search button clicked");
	}

	public void OnStartGameButtonClick()
	{
		UnityEngine.Debug.Log("Start game button clicked");
		(CGameManager.game as MultiplayerGame).ConnectGameSession();
	}

	public void OnDiseaseModeSelection()
	{
	}

	public void OnFriendModeSelection()
	{
		UnityEngine.Debug.Log("Friend mode selection selection made :" + friendModePopupList.value);
		try
		{
			INetwork.FriendMode friendMode = (INetwork.FriendMode)(int)Enum.Parse(typeof(INetwork.FriendMode), friendModePopupList.value);
			gameParameters.friendMode = friendMode;
		}
		catch (OverflowException ex)
		{
			UnityEngine.Debug.LogError(ex.Message);
		}
	}

	public void OnWinConditionSelection()
	{
	}

	public void OnCountryChoiceSelection()
	{
	}

	public void OnNumberOfPlayersSelection()
	{
		UnityEngine.Debug.Log("Number of players selection made :" + numberOfPlayersPopupList.value);
		try
		{
			int numberOfPlayers = int.Parse(numberOfPlayersPopupList.value);
			gameParameters.numberOfPlayers = numberOfPlayers;
		}
		catch (OverflowException ex)
		{
			UnityEngine.Debug.LogError(ex.Message);
		}
	}

	public void OnStartRandomValueChange()
	{
		CNetworkSteam cNetworkSteam = CNetworkManager.network as CNetworkSteam;
		bool value = randomCountryStatToggle.value;
		(CGameManager.game as MultiplayerGame).WantRandomGame = value;
	}

	private void UpdateFriendsTable()
	{
		CNetworkSteam cNetworkSteam = CNetworkManager.network as CNetworkSteam;
		if (cNetworkSteam != null)
		{
			List<CPlayerInfoSteam> allFriends = cNetworkSteam.GetAllFriends();
			StartCoroutine(SpawnFriendsButtons(allFriends));
		}
	}

	public IEnumerator SpawnFriendsButtons(List<CPlayerInfoSteam> friends)
	{
		yield return new WaitForSeconds(0.25f);
		int count = 0;
		for (int i = 0; i < friends.Count || i < friendButtons.Count; i++)
		{
			count++;
			if (count == 2)
			{
				count = 0;
				friendsTable.repositionNow = true;
				friendsTable.Reposition();
				yield return null;
			}
			if (i >= friends.Count)
			{
				MPFriendTableCell tableCell2 = friendButtons[i];
				MPFriendTableCell.PoolObject(tableCell2);
				friendButtons.RemoveAt(i);
				i--;
				continue;
			}
			MPFriendTableCell tableCell;
			if (i >= friendButtons.Count)
			{
				tableCell = MPFriendTableCell.CreateObject(friendTableCell);
				tableCell.name = "Friend_" + i;
				tableCell.transform.parent = friendsTable.transform;
				tableCell.transform.localPosition = Vector3.zero;
				tableCell.transform.localScale = Vector3.one;
				friendButtons.Add(tableCell);
			}
			else
			{
				tableCell = friendButtons[i];
			}
			CPlayerInfoSteam friend = friends[i];
			tableCell.Populate(friend.steamID, friend.name, friend.avatar, friend.isOnline, OnFriendTableCellSelect);
		}
		friendsTable.repositionNow = true;
		friendsTable.Reposition();
	}

	private void OnFriendTableCellSelect(CSteamID selectedSteamID)
	{
		UnityEngine.Debug.Log(string.Concat("Friend : ", selectedSteamID, " clicked"));
		CNetworkSteam cNetworkSteam = CNetworkManager.network as CNetworkSteam;
		if (cNetworkSteam != null && cNetworkSteam.LobbyHandler != null)
		{
			cNetworkSteam.LobbyHandler.InviteUserToLobby(selectedSteamID);
		}
	}
}
