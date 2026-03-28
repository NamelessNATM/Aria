// Extracted from Monolith
public class NetworkRPCCache : MonoBehaviour
{
	public static NetworkRPCCache instance;

	public List<string> rpcMethodNames;

	public void Awake()
	{
		instance = this;
	}

	public string GetMethodName(int id)
	{
		if (id >= 0 && rpcMethodNames.Count > id)
		{
			return rpcMethodNames[id];
		}
		return string.Empty;
	}

	public int GetMethodID(string methodName)
	{
		if (rpcMethodNames.Contains(methodName))
		{
			return rpcMethodNames.IndexOf(methodName);
		}
		UnityEngine.Debug.LogError("Unknown RPC Method: " + methodName);
		return -1;
	}
}
namespace AurochDigital
{
