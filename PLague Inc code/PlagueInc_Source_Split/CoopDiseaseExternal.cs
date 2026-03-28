// Extracted from Monolith
public class CoopDiseaseExternal
{
	public static GCHandle[] diseaseHandles;

	public static IntPtr[] diseasePointers;

	public static GCHandle[] countryHandles;

	public static IntPtr[] countryPointers;

	public static GCHandle[] localDiseaseHandles;

	public static IntPtr[] localDiseasePointers;

	[DllImport("PlagueExternalCoop")]
	public static extern void DiseaseTest(IntPtr d);

	public static void DiseaseTest(CoopDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		DiseaseTest(gCHandle.AddrOfPinnedObject());
		gCHandle.Free();
	}

	public static IntPtr GetPointer(CoopDiseaseData d, bool ignoreError = false)
	{
		if (d != null && diseasePointers != null && d.id < diseasePointers.Length)
		{
			return diseasePointers[d.id];
		}
		if (!ignoreError)
		{
			UnityEngine.Debug.LogError("Unable to get pointer for: " + (d?.id ?? (-1)));
		}
		return IntPtr.Zero;
	}

	public static IntPtr GetPointer(CoopLocalDiseaseData ld)
	{
		return localDiseasePointers[ld.diseaseID * countryPointers.Length + ld.countryNumber];
	}

	public static IntPtr GetPointer(CoopCountryData c)
	{
		return countryPointers[c.countryNumber];
	}

	[DllImport("PlagueExternalCoop")]
	public static extern void SetDiseases(IntPtr[] d, int num);

	public static void SetDiseases(CoopDiseaseData[] d)
	{
		if (diseaseHandles != null)
		{
			GCHandle[] array = diseaseHandles;
			for (int i = 0; i < array.Length; i++)
			{
				GCHandle gCHandle = array[i];
				if (gCHandle.IsAllocated)
				{
					gCHandle.Free();
				}
			}
		}
		diseaseHandles = new GCHandle[d.Length];
		diseasePointers = new IntPtr[d.Length];
		for (int j = 0; j < d.Length; j++)
		{
			GCHandle gCHandle2 = GCHandle.Alloc(d[j], GCHandleType.Pinned);
			diseaseHandles[j] = gCHandle2;
			ref IntPtr reference = ref diseasePointers[j];
			reference = gCHandle2.AddrOfPinnedObject();
		}
		SetDiseases(diseasePointers, d.Length);
	}

	[DllImport("PlagueExternalCoop")]
	public static extern void SetCountries(IntPtr[] c, int num);

	public static void SetCountries(CoopCountryData[] c)
	{
		if (countryHandles != null)
		{
			GCHandle[] array = countryHandles;
			for (int i = 0; i < array.Length; i++)
			{
				GCHandle gCHandle = array[i];
				if (gCHandle.IsAllocated)
				{
					gCHandle.Free();
				}
			}
		}
		countryHandles = new GCHandle[c.Length];
		countryPointers = new IntPtr[c.Length];
		for (int j = 0; j < c.Length; j++)
		{
			GCHandle gCHandle2 = GCHandle.Alloc(c[j], GCHandleType.Pinned);
			countryHandles[j] = gCHandle2;
			ref IntPtr reference = ref countryPointers[j];
			reference = gCHandle2.AddrOfPinnedObject();
		}
		SetCountries(countryPointers, c.Length);
	}

	[DllImport("PlagueExternalCoop")]
	public static extern void SetLocalDiseases(IntPtr[] c, int num);

	public static void SetLocalDiseases(CoopLocalDiseaseData[] ld)
	{
		if (localDiseaseHandles != null)
		{
			GCHandle[] array = localDiseaseHandles;
			for (int i = 0; i < array.Length; i++)
			{
				GCHandle gCHandle = array[i];
				if (gCHandle.IsAllocated)
				{
					gCHandle.Free();
				}
			}
		}
		localDiseaseHandles = new GCHandle[ld.Length];
		localDiseasePointers = new IntPtr[ld.Length];
		for (int j = 0; j < ld.Length; j++)
		{
			GCHandle gCHandle2 = GCHandle.Alloc(ld[j], GCHandleType.Pinned);
			localDiseaseHandles[j] = gCHandle2;
			ref IntPtr reference = ref localDiseasePointers[j];
			reference = gCHandle2.AddrOfPinnedObject();
		}
		SetLocalDiseases(localDiseasePointers, ld.Length);
	}

	[DllImport("PlagueExternalCoop")]
	public static extern void DiseaseUpdate(IntPtr d, long totalPop);

	public static void DiseaseUpdate(CoopDiseaseData d, long totalPop)
	{
		DiseaseUpdate(GetPointer(d), totalPop);
	}

	[DllImport("PlagueExternalCoop")]
	public static extern void DiseasePostLocalUpdate(IntPtr d, long totalPop, long infectedPop, long deadPop);

	public static void DiseasePostLocalUpdate(CoopDiseaseData dat, long totalPop, long infectedPop, long deadPop)
	{
		DiseasePostLocalUpdate(GetPointer(dat), totalPop, infectedPop, deadPop);
	}

	[DllImport("PlagueExternalCoop")]
	public static extern void DiseaseInitialise(IntPtr d);

	public static void DiseaseInitialise(CoopDiseaseData d)
	{
		GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
		DiseaseInitialise(gCHandle.AddrOfPinnedObject());
		gCHandle.Free();
	}

	[DllImport("PlagueExternalCoop")]
	public static extern int GetGeneticDriftCost(IntPtr d, int cost);

	public static int GetGeneticDriftCost(CoopDiseaseData d, int cost)
	{
		IntPtr pointer = GetPointer(d);
		if (pointer == IntPtr.Zero)
		{
			UnityEngine.Debug.LogError(string.Concat("NULL ERROR IN GENETIC DRIFT - NO POINTER FOR ", d, " (ID: ", d?.id ?? (-1)));
			return cost;
		}
		return GetGeneticDriftCost(pointer, cost);
	}

	[DllImport("PlagueExternalCoop")]
	public static extern int CheckEvo(IntPtr d);

	public static bool CheckEvo(CoopDiseaseData d)
	{
		int num = CheckEvo(GetPointer(d));
		return num > 0;
	}

	[DllImport("PlagueExternalCoop")]
	public static extern void SetEvoPoints(IntPtr d, int points);

	public static void SetEvoPoints(CoopDiseaseData d, int points)
	{
		IntPtr pointer = GetPointer(d, ignoreError: true);
		if (pointer == IntPtr.Zero)
		{
			GCHandle gCHandle = GCHandle.Alloc(d, GCHandleType.Pinned);
			SetEvoPoints(gCHandle.AddrOfPinnedObject(), points);
			gCHandle.Free();
		}
		else
		{
			SetEvoPoints(pointer, points);
		}
	}

	[DllImport("PlagueExternalCoop")]
	public static extern int CheckTurn(IntPtr d);

	public static bool CheckTurn(CoopDiseaseData d)
	{
		int num = CheckTurn(GetPointer(d));
		return num > 0;
	}

	[DllImport("PlagueExternalCoop")]
	public static extern void SetTurn(IntPtr d, int turn);

	public static void SetTurn(CoopDiseaseData d, int turn)
	{
		SetTurn(GetPointer(d), turn);
	}

	public static void Cleanup()
	{
		if (diseaseHandles != null)
		{
			GCHandle[] array = diseaseHandles;
			for (int i = 0; i < array.Length; i++)
			{
				GCHandle gCHandle = array[i];
				if (gCHandle.IsAllocated)
				{
					gCHandle.Free();
				}
			}
		}
		diseaseHandles = null;
		diseasePointers = null;
		if (countryHandles != null)
		{
			GCHandle[] array2 = countryHandles;
			for (int j = 0; j < array2.Length; j++)
			{
				GCHandle gCHandle2 = array2[j];
				if (gCHandle2.IsAllocated)
				{
					gCHandle2.Free();
				}
			}
		}
		countryHandles = null;
		countryPointers = null;
		if (localDiseaseHandles != null)
		{
			GCHandle[] array3 = localDiseaseHandles;
			for (int k = 0; k < array3.Length; k++)
			{
				GCHandle gCHandle3 = array3[k];
				if (gCHandle3.IsAllocated)
				{
					gCHandle3.Free();
				}
			}
		}
		localDiseaseHandles = null;
		localDiseasePointers = null;
	}
}
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 8)]
