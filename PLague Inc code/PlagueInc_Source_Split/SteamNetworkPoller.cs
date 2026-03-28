// Extracted from Monolith
public class SteamNetworkPoller : MonoBehaviour
{
	private CNetworkSteam network;

	private void OnEnable()
	{
		network = CNetworkManager.network as CNetworkSteam;
		if (!network)
		{
			UnityEngine.Debug.LogError("Unable to initialize SteamNetworkPoller");
		}
	}

	private void Update()
	{
		network.PollSteamNetwork(NetworkChannel.Game);
	}
}
