// Extracted from Monolith
public class Analytics : MonoBehaviour
{
	public static Analytics instance;

	public GoogleAnalytics ga;

	private static string os;

	private void Awake()
	{
		instance = this;
		ga.appVersion = COptionsManager.instance.version;
		string text = "Plague Inc. Evolved Version " + COptionsManager.instance.version + "\n";
		text = text + "OS: " + SystemInfo.operatingSystem + "\n";
		string text2 = text;
		text = text2 + "Processor: " + SystemInfo.processorType + " Count: " + SystemInfo.processorCount + "\n";
		text2 = text;
		text = text2 + "Graphics: " + SystemInfo.graphicsDeviceID + "/" + SystemInfo.graphicsDeviceName + "/" + SystemInfo.graphicsDeviceVendor + "/" + SystemInfo.graphicsDeviceVersion + "/" + SystemInfo.graphicsMemorySize + "/" + SystemInfo.graphicsPixelFillrate + " Shader: " + SystemInfo.graphicsShaderLevel + "\n";
		text2 = text;
		text = text2 + "Memory: system - " + SystemInfo.systemMemorySize + " graphics - " + SystemInfo.graphicsMemorySize + "\n";
		UnityEngine.Debug.Log("System Info:\n" + text);
		os = "PC";
	}

	public static void Event(string name, bool addOS = true)
	{
		instance.ga.LogScreen(os + " " + name);
	}

	public static void Event(string name, string param, bool addOS = true)
	{
		instance.ga.LogEvent(os + " " + name, param);
	}

	public static void Event(string name, int val, bool addOS = true)
	{
		instance.ga.LogEventValue(os + " " + name, val);
	}
}
