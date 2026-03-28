// Extracted from Monolith
public class CoopPluginManager
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void ExternalDebug(string str);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate double ExternalDoubleRandProvider(double min, double max);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate int ExternalIntRandProvider(int min, int max);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate double ExternalTransferPopulationProvider(int countryNumber, double number, Country.EPopulationType PT_from, int diseaseID, Country.EPopulationType PT_to);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void ExternalLethalAttackProvider(int countryNumber, double number, int diseaseID);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void ExternalImmuneShockProvider(int countryNumber, int diseaseID);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void ExternalBenignMimicProvider(int countryNumber, int diseaseID);

	private static ExternalDebug debugCallback;

	private static ExternalDoubleRandProvider doubleRandCallback;

	private static ExternalIntRandProvider intRandCallback;

	private static ExternalTransferPopulationProvider transferPopulationCallback;

	private static ExternalLethalAttackProvider lethalAttackCallback;

	private static ExternalImmuneShockProvider immuneShockCallback;

	private static ExternalBenignMimicProvider benignMimicCallback;

	[DllImport("PlagueExternalCoop")]
	public static extern int GetHandshake();

	private static void ExternalDebugCallback(string str)
	{
	}

	private static double ExternalTransferPopulation(int countryNumber, double number, Country.EPopulationType PT_from, int diseaseID, Country.EPopulationType PT_to)
	{
		Country country = World.instance.GetCountry(countryNumber);
		Disease disease = World.instance.GetDisease(diseaseID);
		if (country == null || disease == null)
		{
			UnityEngine.Debug.LogError(string.Concat("Attempt to transfer with null country or disease: ", countryNumber, " disease: ", diseaseID, " c: ", country, " d: ", disease));
			return 0.0;
		}
		return country.TransferPopulation(number, PT_from, disease, PT_to, 0.0);
	}

	private static void ExternalLethalAttack(int countryNumber, double number, int diseaseID)
	{
		CoopCountry coopCountry = World.instance.GetCountry(countryNumber) as CoopCountry;
		Disease disease = World.instance.GetDisease(diseaseID);
		if (coopCountry == null || disease == null)
		{
			UnityEngine.Debug.LogError(string.Concat("Attempt to transfer with null country or disease: ", countryNumber, " disease: ", diseaseID, " c: ", coopCountry, " d: ", disease));
		}
		else
		{
			coopCountry.CountryLethalAttack(number, disease);
		}
	}

	private static void ExternalImmuneShock(int countryNumber, int diseaseID)
	{
		CoopCountry coopCountry = World.instance.GetCountry(countryNumber) as CoopCountry;
		Disease disease = World.instance.GetDisease(diseaseID);
		if (coopCountry == null || disease == null)
		{
			UnityEngine.Debug.LogError(string.Concat("Attempt to transfer with null country or disease: ", countryNumber, " disease: ", diseaseID, " c: ", coopCountry, " d: ", disease));
		}
		else
		{
			coopCountry.CountryImmuneShock(disease);
		}
	}

	private static void ExternalBenignMimic(int countryNumber, int diseaseID)
	{
		CoopCountry coopCountry = World.instance.GetCountry(countryNumber) as CoopCountry;
		CoopDisease coopDisease = World.instance.GetDisease(diseaseID) as CoopDisease;
		if (coopCountry == null || coopDisease == null)
		{
			UnityEngine.Debug.LogError(string.Concat("Attempt to transfer with null country or disease: ", countryNumber, " disease: ", diseaseID, " c: ", coopCountry, " d: ", coopDisease));
		}
		else
		{
			coopCountry.CountryBenignMimic(coopDisease);
		}
	}

	[DllImport("PlagueExternalCoop")]
	public static extern void SetDebugFunction(IntPtr fp);

	[DllImport("PlagueExternalCoop")]
	public static extern void SetDoubleRandFunction(IntPtr fp);

	[DllImport("PlagueExternalCoop")]
	public static extern void SetIntRandFunction(IntPtr fp);

	[DllImport("PlagueExternalCoop")]
	public static extern void SetTransferPopulationFunction(IntPtr fp);

	[DllImport("PlagueExternalCoop")]
	public static extern void SetImmuneShockFunction(IntPtr fp);

	[DllImport("PlagueExternalCoop")]
	public static extern void SetBenignMimicFunction(IntPtr fp);

	[DllImport("PlagueExternalCoop")]
	public static extern void SetLethalAttackFunction(IntPtr fp);

	public static void InitialisePluginCallbacks()
	{
		doubleRandCallback = ModelUtils.DoubleRand;
		IntPtr functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(doubleRandCallback);
		SetDoubleRandFunction(functionPointerForDelegate);
		intRandCallback = ModelUtils.IntRand;
		functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(intRandCallback);
		SetIntRandFunction(functionPointerForDelegate);
		transferPopulationCallback = ExternalTransferPopulation;
		functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(transferPopulationCallback);
		SetTransferPopulationFunction(functionPointerForDelegate);
		lethalAttackCallback = ExternalLethalAttack;
		functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(lethalAttackCallback);
		SetLethalAttackFunction(functionPointerForDelegate);
		immuneShockCallback = ExternalImmuneShock;
		functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(immuneShockCallback);
		SetImmuneShockFunction(functionPointerForDelegate);
		benignMimicCallback = ExternalBenignMimic;
		functionPointerForDelegate = Marshal.GetFunctionPointerForDelegate(benignMimicCallback);
		SetBenignMimicFunction(functionPointerForDelegate);
		UnityEngine.Debug.Log("/HS/  PlagueExternalCoop Plugin Handshake [" + GetHandshake() + "]");
	}
}
