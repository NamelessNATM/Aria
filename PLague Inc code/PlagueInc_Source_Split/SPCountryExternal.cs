// Extracted from Monolith
public class SPCountryExternal
{
	[DllImport("PlagueExternal")]
	public static extern void CountryTest(IntPtr c);

	public static void CountryTest(SPCountryData c)
	{
		GCHandle gCHandle = GCHandle.Alloc(c, GCHandleType.Pinned);
		CountryTest(gCHandle.AddrOfPinnedObject());
		gCHandle.Free();
	}

	[DllImport("PlagueExternal")]
	public static extern float GetPublicOrderEffect(IntPtr ld);

	public static float GetPublicOrderEffect(SPLocalDiseaseData ld)
	{
		GCHandle gCHandle = GCHandle.Alloc(ld, GCHandleType.Pinned);
		float publicOrderEffect = GetPublicOrderEffect(gCHandle.AddrOfPinnedObject());
		gCHandle.Free();
		return publicOrderEffect;
	}

	[DllImport("PlagueExternal")]
	public static extern void UpdatePublicOrder(IntPtr c, float infectedPublicOrder, float difficultyVariable);

	public static void UpdatePublicOrder(SPCountryData c, float infectedPublicOrder, float difficultyVariable)
	{
		GCHandle gCHandle = GCHandle.Alloc(c, GCHandleType.Pinned);
		UpdatePublicOrder(gCHandle.AddrOfPinnedObject(), infectedPublicOrder, difficultyVariable);
		gCHandle.Free();
	}
}
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 8)]
