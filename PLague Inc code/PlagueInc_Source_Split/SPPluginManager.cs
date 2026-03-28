// Extracted from Monolith
public class SPPluginManager
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void ExternalDebug(string str);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate float ExternalFloatRandProvider(float min, float max);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate int ExternalIntRandProvider(int min, int max);

	private static ExternalDebug debugCallback;

	private static ExternalFloatRandProvider floatRandCallback;

	private static ExternalIntRandProvider intRandCallback;

	private static void ExternalDebugCallback(string str)
	{
		UnityEngine.Debug.Log("::External Debug:: " + str);
	}

	[DllImport("PlagueExternal")]
	public static extern void SetDebugFunction(IntPtr fp);

	[DllImport("PlagueExternal")]
	public static extern void SetFloatRandFunction(IntPtr fp);

	[DllImport("PlagueExternal")]
	public static extern void SetIntRandFunction(IntPtr fp);

	public static void InitialisePluginCallbacks()
	{
		floatRandCallback = ModelUtils.FloatRand;
		IntPtr functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(floatRandCallback);
		SetFloatRandFunction(functionPointerForDelegate);
		intRandCallback = ModelUtils.IntRand;
		functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(intRandCallback);
		SetIntRandFunction(functionPointerForDelegate);
	}
}
