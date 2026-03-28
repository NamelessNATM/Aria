// Extracted from Monolith
public class INetworkView : MonoBehaviour
{
	public byte viewID;

	private INetwork network;

	private void OnEnable()
	{
		network = CNetworkManager.network;
	}

	public void RPC(NetworkChannel channel, string method, RPCTarget target, params object[] parameters)
	{
		network.RPC(channel, this, method, parameters, target);
	}

	public void RPC(NetworkChannel channel, string method, RPCTarget target, bool flush, params object[] parameters)
	{
		INetwork obj = network;
		bool flush2 = flush;
		obj.RPC(channel, this, method, parameters, target, null, flush2);
	}

	public void RPC(NetworkChannel channel, string method, IPlayerInfo player, params object[] parameters)
	{
		network.RPC(channel, this, method, parameters, RPCTarget.Player, player);
	}

	public void RPC(NetworkChannel channel, string method, IPlayerInfo player, bool flush, params object[] parameters)
	{
		network.RPC(channel, this, method, parameters, RPCTarget.Player, player, flush);
	}
}
[Serializable]
