// Extracted from Monolith
public class MPLocalDiseaseExternal
{
	[DllImport("PlagueExternalMP")]
	public static extern void LocalDiseaseTest(IntPtr ld);

	public static void LocalDiseaseTest(MPLocalDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		LocalDiseaseTest(gCHandle.AddrOfPinnedObject());
		gCHandle.Free();
	}

	[DllImport("PlagueExternalMP")]
	public static extern void LocalDiseaseUpdate(IntPtr ld, IntPtr c, IntPtr d);

	public static void LocalDiseaseUpdate(MPLocalDiseaseData ld, MPCountryData c, MPDiseaseData d)
	{
		LocalDiseaseUpdate(MPDiseaseExternal.GetPointer(ld), MPDiseaseExternal.GetPointer(c), MPDiseaseExternal.GetPointer(d));
	}

	[DllImport("PlagueExternalMP")]
	public static extern void LocalDiseaseUpdateSecond(IntPtr ld, IntPtr c, IntPtr d);

	public static void LocalDiseaseUpdateSecond(MPLocalDiseaseData ld, MPCountryData c, MPDiseaseData d)
	{
		LocalDiseaseUpdateSecond(MPDiseaseExternal.GetPointer(ld), MPDiseaseExternal.GetPointer(c), MPDiseaseExternal.GetPointer(d));
	}

	[DllImport("PlagueExternalMP")]
	public static extern int SeaTransfer(IntPtr d, IntPtr ld, IntPtr source, IntPtr td, IntPtr destination);

	public static bool SeaTransfer(MPDiseaseData d, MPLocalDiseaseData ld, MPCountryData source, MPLocalDiseaseData td, MPCountryData destination)
	{
		int num = 0;
		num = SeaTransfer(MPDiseaseExternal.GetPointer(d), MPDiseaseExternal.GetPointer(ld), MPDiseaseExternal.GetPointer(source), MPDiseaseExternal.GetPointer(td), MPDiseaseExternal.GetPointer(destination));
		return num > 0;
	}

	[DllImport("PlagueExternalMP")]
	public static extern int AirTransfer(IntPtr d, IntPtr ld, IntPtr source, IntPtr td, IntPtr destination);

	public static bool AirTransfer(MPDiseaseData d, MPLocalDiseaseData ld, MPCountryData source, MPLocalDiseaseData td, MPCountryData destination)
	{
		int num = 0;
		num = AirTransfer(MPDiseaseExternal.GetPointer(d), MPDiseaseExternal.GetPointer(ld), MPDiseaseExternal.GetPointer(source), MPDiseaseExternal.GetPointer(td), MPDiseaseExternal.GetPointer(destination));
		return num > 0;
	}

	[DllImport("PlagueExternalMP")]
	public static extern int LandTransfer(IntPtr d, IntPtr ld, IntPtr source, IntPtr td, IntPtr destination, int landRoutesMult);

	public static bool LandTransfer(MPDiseaseData d, MPLocalDiseaseData ld, MPCountryData source, MPLocalDiseaseData td, MPCountryData destination, int landRoutesMult)
	{
		int num = 0;
		num = LandTransfer(MPDiseaseExternal.GetPointer(d), MPDiseaseExternal.GetPointer(ld), MPDiseaseExternal.GetPointer(source), MPDiseaseExternal.GetPointer(td), MPDiseaseExternal.GetPointer(destination), landRoutesMult);
		return num > 0;
	}
}
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 8)]
