// Extracted from Monolith
	public enum ENetworkState
	{
		Idle,
		CreatingLobby,
		SearchingLobbies,
		SearchLobbyTimeout,
		JoiningLobby,
		InLobby,
		InGame,
		WaitingForReconnect,
		JoinLobbyFailed
	}

	public static INetwork network;

	public static void InitialiseSteam()
	{
		network = GameObject.Find("SteamNetwork").GetComponent<CNetworkSteam>();
		if (!network)
		{
			UnityEngine.Debug.LogError("Unable to find CNetworkSteam component therefore steam initialization failed");
		}
	}
}
