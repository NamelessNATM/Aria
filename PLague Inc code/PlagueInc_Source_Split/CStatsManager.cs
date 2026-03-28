// Extracted from Monolith
public static class CStatsManager
{
	public static void Initialise()
	{
	}

	public static Color GetColorFromText(string colorText)
	{
		string[] array = colorText.Split(',');
		float r = float.Parse(array[0]);
		float g = float.Parse(array[1]);
		float b = float.Parse(array[2]);
		return new Color(r, g, b, 1f);
	}
}
