// Extracted from Monolith
public class MPCountryExternal
{
	[DllImport("PlagueExternalMP")]
	public static extern void CountryTest(IntPtr c);

	public static void CountryTest(MPCountryData c)
	{
		GCHandle gCHandle = GCHandle.Alloc(c, GCHandleType.Pinned);
		CountryTest(gCHandle.AddrOfPinnedObject());
		gCHandle.Free();
	}

	[DllImport("PlagueExternalMP")]
	public static extern double GetPublicOrderEffect(IntPtr ld);

	public static double GetPublicOrderEffect(MPLocalDiseaseData ld)
	{
		double result = 0.0;
		try
		{
			GCHandle gCHandle = GCHandle.Alloc(ld, GCHandleType.Pinned);
			result = GetPublicOrderEffect(gCHandle.AddrOfPinnedObject());
			gCHandle.Free();
			return result;
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("Exception in unmanaged code: " + ex);
			return result;
		}
	}

	[DllImport("PlagueExternalMP")]
	public static extern void UpdatePublicOrder(IntPtr c, double infectedPublicOrder, double difficultyVariable);

	public static void UpdatePublicOrder(MPCountryData c, double infectedPublicOrder, double difficultyVariable)
	{
		try
		{
			GCHandle gCHandle = GCHandle.Alloc(c, GCHandleType.Pinned);
			UpdatePublicOrder(gCHandle.AddrOfPinnedObject(), infectedPublicOrder, difficultyVariable);
			gCHandle.Free();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("Exception in unmanaged code: " + ex);
		}
	}
}
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 8)]
