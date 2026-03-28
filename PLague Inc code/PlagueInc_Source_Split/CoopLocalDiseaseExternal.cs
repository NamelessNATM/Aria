// Extracted from Monolith
public class CoopLocalDiseaseExternal
{
	[DllImport("PlagueExternalCoop")]
	public static extern void LocalDiseaseTest(IntPtr ld);

	public static void LocalDiseaseTest(CoopLocalDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		LocalDiseaseTest(gCHandle.AddrOfPinnedObject());
		gCHandle.Free();
	}

	[DllImport("PlagueExternalCoop")]
	public static extern void LocalDiseaseUpdate(IntPtr ld, IntPtr c, IntPtr d);

	public static void LocalDiseaseUpdate(CoopLocalDiseaseData ld, CoopCountryData c, CoopDiseaseData d)
	{
		LocalDiseaseUpdate(CoopDiseaseExternal.GetPointer(ld), CoopDiseaseExternal.GetPointer(c), CoopDiseaseExternal.GetPointer(d));
	}

	[DllImport("PlagueExternalCoop")]
	public static extern void LocalDiseaseUpdateSecond(IntPtr ld, IntPtr c, IntPtr d);

	public static void LocalDiseaseUpdateSecond(CoopLocalDiseaseData ld, CoopCountryData c, CoopDiseaseData d)
	{
		LocalDiseaseUpdateSecond(CoopDiseaseExternal.GetPointer(ld), CoopDiseaseExternal.GetPointer(c), CoopDiseaseExternal.GetPointer(d));
	}

	[DllImport("PlagueExternalCoop")]
	public static extern int SeaTransfer(IntPtr d, IntPtr ld, IntPtr source, IntPtr td, IntPtr destination);

	public static bool SeaTransfer(CoopDiseaseData d, CoopLocalDiseaseData ld, CoopCountryData source, CoopLocalDiseaseData td, CoopCountryData destination)
	{
		int num = 0;
		num = SeaTransfer(CoopDiseaseExternal.GetPointer(d), CoopDiseaseExternal.GetPointer(ld), CoopDiseaseExternal.GetPointer(source), CoopDiseaseExternal.GetPointer(td), CoopDiseaseExternal.GetPointer(destination));
		return num > 0;
	}

	[DllImport("PlagueExternalCoop")]
	public static extern int AirTransfer(IntPtr d, IntPtr ld, IntPtr source, IntPtr td, IntPtr destination);

	public static bool AirTransfer(CoopDiseaseData d, CoopLocalDiseaseData ld, CoopCountryData source, CoopLocalDiseaseData td, CoopCountryData destination)
	{
		int num = 0;
		num = AirTransfer(CoopDiseaseExternal.GetPointer(d), CoopDiseaseExternal.GetPointer(ld), CoopDiseaseExternal.GetPointer(source), CoopDiseaseExternal.GetPointer(td), CoopDiseaseExternal.GetPointer(destination));
		return num > 0;
	}

	[DllImport("PlagueExternalCoop")]
	public static extern int LandTransfer(IntPtr d, IntPtr ld, IntPtr source, IntPtr td, IntPtr destination, int landRoutesMult);

	public static bool LandTransfer(CoopDiseaseData d, CoopLocalDiseaseData ld, CoopCountryData source, CoopLocalDiseaseData td, CoopCountryData destination, int landRoutesMult)
	{
		int num = 0;
		num = LandTransfer(CoopDiseaseExternal.GetPointer(d), CoopDiseaseExternal.GetPointer(ld), CoopDiseaseExternal.GetPointer(source), CoopDiseaseExternal.GetPointer(td), CoopDiseaseExternal.GetPointer(destination), landRoutesMult);
		return num > 0;
	}
}
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 8)]
