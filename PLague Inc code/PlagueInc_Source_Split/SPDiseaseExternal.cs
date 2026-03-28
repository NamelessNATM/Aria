// Extracted from Monolith
public class SPDiseaseExternal
{
	[DllImport("PlagueExternal")]
	public static extern void DiseaseTest(IntPtr d);

	public static void DiseaseTest(SPDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		DiseaseTest(gCHandle.AddrOfPinnedObject());
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void DiseaseUpdate(IntPtr d);

	public static void DiseaseUpdate(SPDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		DiseaseUpdate(gCHandle.AddrOfPinnedObject());
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void DiseasePrepareTotals(IntPtr d);

	public static void DiseasePrepareTotals(SPDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		DiseasePrepareTotals(gCHandle.AddrOfPinnedObject());
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void DiseaseCountryUpdate(IntPtr d, IntPtr c, IntPtr ld);

	public static void DiseaseCountryUpdate(SPDiseaseData d, SPCountryData c, SPLocalDiseaseData ld)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(c, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(ld, GCHandleType.Pinned);
		DiseaseCountryUpdate(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject());
		gCHandle.Free();
		gCHandle2.Free();
		gCHandle3.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void DiseasePostCountryUpdate(IntPtr d, int countryCount, long totalPop);

	public static void DiseasePostCountryUpdate(SPDiseaseData dat, int countryCount, long totalPop)
	{
		GCHandle gCHandle = GCHandle.Alloc(dat, GCHandleType.Pinned);
		DiseasePostCountryUpdate(gCHandle.AddrOfPinnedObject(), countryCount, totalPop);
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void DiseasePostLocalUpdate(IntPtr d, long totalPop);

	public static void DiseasePostLocalUpdate(SPDiseaseData dat, long totalPop)
	{
		GCHandle gCHandle = GCHandle.Alloc(dat, GCHandleType.Pinned);
		DiseasePostLocalUpdate(gCHandle.AddrOfPinnedObject(), totalPop);
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void DiseaseInitialise(IntPtr d);

	public static void DiseaseInitialise(SPDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		DiseaseInitialise(gCHandle.AddrOfPinnedObject());
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern int GetGeneticDriftCost(IntPtr d, int cost);

	public static int GetGeneticDriftCost(SPDiseaseData d, int cost)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		int geneticDriftCost = GetGeneticDriftCost(gCHandle.AddrOfPinnedObject(), cost);
		gCHandle.Free();
		return geneticDriftCost;
	}

	[DllImport("PlagueExternal")]
	public static extern int CheckEvo(IntPtr d);

	public static bool CheckEvo(SPDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		int num = CheckEvo(gCHandle.AddrOfPinnedObject());
		gCHandle.Free();
		return num > 0;
	}

	[DllImport("PlagueExternal")]
	public static extern void SetEvoPoints(IntPtr d, int points);

	public static void SetEvoPoints(SPDiseaseData d, int points)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		SetEvoPoints(gCHandle.AddrOfPinnedObject(), points);
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern int CheckTurn(IntPtr d);

	public static bool CheckTurn(SPDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		int num = CheckTurn(gCHandle.AddrOfPinnedObject());
		gCHandle.Free();
		return num > 0;
	}

	[DllImport("PlagueExternal")]
	public static extern void SetTurn(IntPtr d, int turn);

	public static void SetTurn(SPDiseaseData d, int turn)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		SetTurn(gCHandle.AddrOfPinnedObject(), turn);
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void DiseaseUpdate_Vampire(IntPtr d);

	public static void DiseaseUpdate_Vampire(SPDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		DiseaseUpdate_Vampire(gCHandle.AddrOfPinnedObject());
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void DiseasePrepareTotals_Vampire(IntPtr d);

	public static void DiseasePrepareTotals_Vampire(SPDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		DiseasePrepareTotals_Vampire(gCHandle.AddrOfPinnedObject());
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void DiseaseCountryUpdate_Vampire(IntPtr d, IntPtr c, IntPtr ld);

	public static void DiseaseCountryUpdate_Vampire(SPDiseaseData d, SPCountryData c, SPLocalDiseaseData ld)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		GCHandle gCHandle2 = GCHandle.Alloc(c, GCHandleType.Pinned);
		GCHandle gCHandle3 = GCHandle.Alloc(ld, GCHandleType.Pinned);
		DiseaseCountryUpdate_Vampire(gCHandle.AddrOfPinnedObject(), gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject());
		gCHandle.Free();
		gCHandle2.Free();
		gCHandle3.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void DiseasePostCountryUpdate_Vampire(IntPtr d, int countryCount, long totalPop);

	public static void DiseasePostCountryUpdate_Vampire(SPDiseaseData dat, int countryCount, long totalPop)
	{
		GCHandle gCHandle = GCHandle.Alloc(dat, GCHandleType.Pinned);
		DiseasePostCountryUpdate_Vampire(gCHandle.AddrOfPinnedObject(), countryCount, totalPop);
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern void DiseasePostLocalUpdate_Vampire(IntPtr d, long totalPop);

	public static void DiseasePostLocalUpdate_Vampire(SPDiseaseData dat, long totalPop)
	{
		GCHandle gCHandle = GCHandle.Alloc(dat, GCHandleType.Pinned);
		DiseasePostLocalUpdate_Vampire(gCHandle.AddrOfPinnedObject(), totalPop);
		gCHandle.Free();
	}
}
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 8)]
