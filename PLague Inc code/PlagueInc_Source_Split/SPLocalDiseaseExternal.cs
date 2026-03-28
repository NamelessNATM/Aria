// Extracted from Monolith
public class SPLocalDiseaseExternal
{
	[DllImport("PlagueExternal")]
	public static extern void LocalDiseaseTest(IntPtr ld);

	public static void LocalDiseaseTest(SPLocalDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		LocalDiseaseTest(gCHandle.AddrOfPinnedObject());
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void LocalDiseaseUpdate(IntPtr ld, IntPtr c, IntPtr d);

	public static void LocalDiseaseUpdate(SPLocalDiseaseData ld, SPCountryData c, SPDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(c, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(d, GCHandleType.Pinned);
		LocalDiseaseUpdate(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject());
		gCHandle3.Free();
		gCHandle2.Free();
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void LocalDiseaseUpdateSecond(IntPtr ld, IntPtr c, IntPtr d);

	public static void LocalDiseaseUpdateSecond(SPLocalDiseaseData ld, SPCountryData c, SPDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(c, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(d, GCHandleType.Pinned);
		LocalDiseaseUpdateSecond(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject());
		gCHandle3.Free();
		gCHandle2.Free();
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void LocalSimianUpdateSecond(IntPtr ld, IntPtr c, IntPtr d, int hordeMoving);

	public static void LocalSimianUpdateSecond(SPLocalDiseaseData ld, SPCountryData c, SPDiseaseData d, int hordeMoving)
	{
		GCHandle gCHandle = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(c, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(d, GCHandleType.Pinned);
		LocalSimianUpdateSecond(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject(), hordeMoving);
		gCHandle3.Free();
		gCHandle2.Free();
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void LocalDiseaseApeLabUpdate(IntPtr ld, IntPtr c, IntPtr d, int masterLab);

	public static void LocalDiseaseApeLabUpdate(SPLocalDiseaseData ld, SPCountryData c, SPDiseaseData d, int masterLab)
	{
		GCHandle gCHandle = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(c, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(d, GCHandleType.Pinned);
		LocalDiseaseApeLabUpdate(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject(), masterLab);
		gCHandle3.Free();
		gCHandle2.Free();
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void LocalDiseaseApeActivityUpdate(IntPtr ld, IntPtr c, IntPtr d, int actual_ape_H2I);

	public static void LocalDiseaseApeActivityUpdate(SPLocalDiseaseData ld, SPCountryData c, SPDiseaseData d, int actual_ape_H2I)
	{
		GCHandle gCHandle = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(c, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(d, GCHandleType.Pinned);
		LocalDiseaseApeActivityUpdate(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject(), actual_ape_H2I);
		gCHandle3.Free();
		gCHandle2.Free();
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void LocalDiseaseApeRampageUpdate(IntPtr ld, IntPtr c, IntPtr d);

	public static void LocalDiseaseApeRampageUpdate(SPLocalDiseaseData ld, SPCountryData c, SPDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(c, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(d, GCHandleType.Pinned);
		LocalDiseaseApeRampageUpdate(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject());
		gCHandle3.Free();
		gCHandle2.Free();
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern int SeaTransfer(IntPtr d, IntPtr ld, IntPtr source, IntPtr td, IntPtr destination);

	public static bool SeaTransfer(SPDiseaseData d, SPLocalDiseaseData ld, SPCountryData source, SPLocalDiseaseData td, SPCountryData destination)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(source, GCHandleType.Pinned);
		GCHandle gCHandle4 = GCHandle.Alloc(td, GCHandleType.Pinned);
		GCHandle gCHandle5 = GCHandle.Alloc(destination, GCHandleType.Pinned);
		int num = SeaTransfer(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject(), gCHandle4.AddrOfPinnedObject(), gCHandle5.AddrOfPinnedObject());
		gCHandle.Free();
		gCHandle2.Free();
		gCHandle3.Free();
		gCHandle4.Free();
		gCHandle5.Free();
		return num > 0;
	}

	[DllImport("PlagueExternal")]
	public static extern int AirTransfer(IntPtr d, IntPtr ld, IntPtr source, IntPtr td, IntPtr destination);

	public static bool AirTransfer(SPDiseaseData d, SPLocalDiseaseData ld, SPCountryData source, SPLocalDiseaseData td, SPCountryData destination)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(source, GCHandleType.Pinned);
		GCHandle gCHandle4 = GCHandle.Alloc(td, GCHandleType.Pinned);
		GCHandle gCHandle5 = GCHandle.Alloc(destination, GCHandleType.Pinned);
		int num = AirTransfer(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject(), gCHandle4.AddrOfPinnedObject(), gCHandle5.AddrOfPinnedObject());
		gCHandle.Free();
		gCHandle2.Free();
		gCHandle3.Free();
		gCHandle4.Free();
		gCHandle5.Free();
		return num > 0;
	}

	[DllImport("PlagueExternal")]
	public static extern int LandTransfer(IntPtr d, IntPtr ld, IntPtr source, IntPtr td, IntPtr destination, int landRoutesMult);

	public static bool LandTransfer(SPDiseaseData d, SPLocalDiseaseData ld, SPCountryData source, SPLocalDiseaseData td, SPCountryData destination, int landRoutesMult)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(source, GCHandleType.Pinned);
		GCHandle gCHandle4 = GCHandle.Alloc(td, GCHandleType.Pinned);
		GCHandle gCHandle5 = GCHandle.Alloc(destination, GCHandleType.Pinned);
		int num = LandTransfer(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject(), gCHandle4.AddrOfPinnedObject(), gCHandle5.AddrOfPinnedObject(), landRoutesMult);
		gCHandle.Free();
		gCHandle2.Free();
		gCHandle3.Free();
		gCHandle4.Free();
		gCHandle5.Free();
		return num > 0;
	}

	[DllImport("PlagueExternal")]
	public static extern int ZombieTransfer(IntPtr d, IntPtr ld, IntPtr source, IntPtr td, IntPtr destination);

	public static bool ZombieTransfer(SPDiseaseData d, SPLocalDiseaseData ld, SPCountryData source, SPLocalDiseaseData td, SPCountryData destination)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(source, GCHandleType.Pinned);
		GCHandle gCHandle4 = GCHandle.Alloc(td, GCHandleType.Pinned);
		GCHandle gCHandle5 = GCHandle.Alloc(destination, GCHandleType.Pinned);
		int num = ZombieTransfer(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject(), gCHandle4.AddrOfPinnedObject(), gCHandle5.AddrOfPinnedObject());
		gCHandle.Free();
		gCHandle2.Free();
		gCHandle3.Free();
		gCHandle4.Free();
		gCHandle5.Free();
		return num > 0;
	}

	[DllImport("PlagueExternal")]
	public static extern int ApeTransfer(IntPtr d, IntPtr ld, IntPtr source, IntPtr td, IntPtr destination);

	public static bool ApeTransfer(SPDiseaseData d, SPLocalDiseaseData ld, SPCountryData source, SPLocalDiseaseData td, SPCountryData destination)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(source, GCHandleType.Pinned);
		GCHandle gCHandle4 = GCHandle.Alloc(td, GCHandleType.Pinned);
		GCHandle gCHandle5 = GCHandle.Alloc(destination, GCHandleType.Pinned);
		int num = ApeTransfer(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject(), gCHandle4.AddrOfPinnedObject(), gCHandle5.AddrOfPinnedObject());
		gCHandle.Free();
		gCHandle2.Free();
		gCHandle3.Free();
		gCHandle4.Free();
		gCHandle5.Free();
		return num > 0;
	}

	[DllImport("PlagueExternal")]
	public static extern void LocalDiseaseUpdate_Vampire(IntPtr ld, IntPtr c, IntPtr d);

	public static void LocalDiseaseUpdate_Vampire(SPLocalDiseaseData ld, SPCountryData c, SPDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(c, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(d, GCHandleType.Pinned);
		LocalDiseaseUpdate_Vampire(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject());
		gCHandle3.Free();
		gCHandle2.Free();
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void LocalDiseaseUpdateSecond_Vampire(IntPtr ld, IntPtr c, IntPtr d);

	public static void LocalDiseaseUpdateSecond_Vampire(SPLocalDiseaseData ld, SPCountryData c, SPDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(c, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(d, GCHandleType.Pinned);
		LocalDiseaseUpdateSecond_Vampire(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject());
		gCHandle3.Free();
		gCHandle2.Free();
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void LocalDiseaseUpdateThird_Vampire(IntPtr ld, IntPtr c, IntPtr d);

	public static void LocalDiseaseUpdateThird_Vampire(SPLocalDiseaseData ld, SPCountryData c, SPDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(c, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(d, GCHandleType.Pinned);
		LocalDiseaseUpdateThird_Vampire(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject());
		gCHandle3.Free();
		gCHandle2.Free();
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void LocalDiseaseUpdateFourth_Vampire(IntPtr ld, IntPtr c, IntPtr d, float h1, float h2, float h3);

	public static void LocalDiseaseUpdateFourth_Vampire(SPLocalDiseaseData ld, SPCountryData c, SPDiseaseData d, float h1, float h2, float h3)
	{
		GCHandle gCHandle = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(c, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(d, GCHandleType.Pinned);
		LocalDiseaseUpdateFourth_Vampire(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject(), h1, h2, h3);
		gCHandle3.Free();
		gCHandle2.Free();
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern int SeaTransfer_Vampire(IntPtr d, IntPtr ld, IntPtr source, IntPtr td, IntPtr destination);

	public static bool SeaTransfer_Vampire(SPDiseaseData d, SPLocalDiseaseData ld, SPCountryData source, SPLocalDiseaseData td, SPCountryData destination)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(source, GCHandleType.Pinned);
		GCHandle gCHandle4 = GCHandle.Alloc(td, GCHandleType.Pinned);
		GCHandle gCHandle5 = GCHandle.Alloc(destination, GCHandleType.Pinned);
		int num = SeaTransfer_Vampire(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject(), gCHandle4.AddrOfPinnedObject(), gCHandle5.AddrOfPinnedObject());
		gCHandle.Free();
		gCHandle2.Free();
		gCHandle3.Free();
		gCHandle4.Free();
		gCHandle5.Free();
		return num > 0;
	}

	[DllImport("PlagueExternal")]
	public static extern int AirTransfer_Vampire(IntPtr d, IntPtr ld, IntPtr source, IntPtr td, IntPtr destination);

	public static bool AirTransfer_Vampire(SPDiseaseData d, SPLocalDiseaseData ld, SPCountryData source, SPLocalDiseaseData td, SPCountryData destination)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(source, GCHandleType.Pinned);
		GCHandle gCHandle4 = GCHandle.Alloc(td, GCHandleType.Pinned);
		GCHandle gCHandle5 = GCHandle.Alloc(destination, GCHandleType.Pinned);
		int num = AirTransfer_Vampire(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject(), gCHandle4.AddrOfPinnedObject(), gCHandle5.AddrOfPinnedObject());
		gCHandle.Free();
		gCHandle2.Free();
		gCHandle3.Free();
		gCHandle4.Free();
		gCHandle5.Free();
		return num > 0;
	}

	[DllImport("PlagueExternal")]
	public static extern int LandTransfer_Vampire(IntPtr d, IntPtr ld, IntPtr source, IntPtr td, IntPtr destination, int landRoutesMult);

	public static bool LandTransfer_Vampire(SPDiseaseData d, SPLocalDiseaseData ld, SPCountryData source, SPLocalDiseaseData td, SPCountryData destination, int landRoutesMult)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(ld, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(source, GCHandleType.Pinned);
		GCHandle gCHandle4 = GCHandle.Alloc(td, GCHandleType.Pinned);
		GCHandle gCHandle5 = GCHandle.Alloc(destination, GCHandleType.Pinned);
		int num = LandTransfer_Vampire(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject(), gCHandle4.AddrOfPinnedObject(), gCHandle5.AddrOfPinnedObject(), landRoutesMult);
		gCHandle.Free();
		gCHandle2.Free();
		gCHandle3.Free();
		gCHandle4.Free();
		gCHandle5.Free();
		return num > 0;
	}
}
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 8)]
