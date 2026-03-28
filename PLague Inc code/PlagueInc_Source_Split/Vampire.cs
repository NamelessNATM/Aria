// Extracted from Monolith
public class Vampire
{
	private static int idCounter = 0;

	public int id;

	public Disease actingDisease;

	public float vampireHealth = 10f;

	public float vampireHealthMax = 100f;

	public Vector3? currentPosition;

	public Country currentCountry;

	public static List<Vampire> recycle = new List<Vampire>();

	private Vampire()
	{
		id = ++idCounter;
	}

	public static void ResetCounter(int to = 0)
	{
		idCounter = to;
	}

	public static int GetCounter()
	{
		return idCounter;
	}

	public static Vampire Create()
	{
		Vampire vampire = null;
		if (recycle.Count > 0)
		{
			vampire = recycle[0];
			recycle.RemoveAt(0);
			vampire.actingDisease = null;
			vampire.currentPosition = null;
			vampire.currentCountry = null;
			vampire.vampireHealth = 10f;
			vampire.vampireHealthMax = 100f;
			vampire.id = ++idCounter;
		}
		else
		{
			vampire = new Vampire();
		}
		return vampire;
	}

	public void Destroy()
	{
		recycle.Add(this);
	}
}
