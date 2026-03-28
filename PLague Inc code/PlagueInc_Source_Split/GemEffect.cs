// Extracted from Monolith
public class GemEffect
{
	private static int idCounter;

	public int id;

	public Disease disease;

	public MPCountry country;

	public int lifeTime;

	public int pauseTime;

	public bool wasDestroyed;

	public string abilityName;

	public Vector3? position;

	public float infectivityModifer;

	public bool isInfectityAMultiplyer;

	public float lethalityModifer;

	public bool isLethalityAMultiplyer;

	public float severityModifer;

	public bool isSeverityAMultiplyer;

	public float localConditionMultiplierMin;

	public float localConditionMultiplierMax;

	public bool providesVisibility;

	public bool smashGems;

	public int cost;

	public GemEffect()
	{
		id = ++idCounter;
	}

	public GemEffect(Disease d, Country c, GemAbility ga)
	{
		disease = d;
		country = (MPCountry)c;
		country.AddGem(this);
		lifeTime = ga.duration;
		if (ga.infectivity != null)
		{
			infectivityModifer = ReadModifyer(ga.infectivity);
			isInfectityAMultiplyer = IsMultiplyer(ga.infectivity);
		}
		if (ga.lethality != null)
		{
			lethalityModifer = ReadModifyer(ga.lethality);
			isLethalityAMultiplyer = IsMultiplyer(ga.lethality);
		}
		if (ga.severity != null)
		{
			severityModifer = ReadModifyer(ga.severity);
			isSeverityAMultiplyer = IsMultiplyer(ga.severity);
		}
		localConditionMultiplierMin = ga.localConditionMultiplierMin;
		localConditionMultiplierMax = ga.localConditionMultiplierMax;
		providesVisibility = ga.providesVisibility;
		smashGems = ga.smashGems;
		id = ++idCounter;
		abilityName = ga.name;
		cost = ga.cost;
	}

	public static int GetCounter()
	{
		return idCounter;
	}

	public static void ResetCounter(int to = 0)
	{
		idCounter = to;
	}

	private bool IsMultiplyer(string modifyer)
	{
		char c = modifyer[0];
		return c == '*';
	}

	private float ReadModifyer(string modifyer)
	{
		char c = modifyer[0];
		modifyer = modifyer.Remove(0, 1);
		float num = float.Parse(modifyer);
		float num2 = 0f;
		switch (c)
		{
		case '/':
			num2 = 1f / num;
			break;
		case '*':
		case '+':
			num2 = num;
			break;
		case '-':
			num2 = 0f - num;
			break;
		default:
			num2 = 1f;
			UnityEngine.Debug.LogError("Unsupported operation " + c);
			break;
		}
		return num2;
	}

	public void SetCountry(Country c, int pause)
	{
		if (country != null)
		{
			country.RemoveGem(this);
		}
		country = (MPCountry)c;
		country.AddGem(this);
		pauseTime = pause;
	}

	public override string ToString()
	{
		return "GemEffect(" + id + ", " + ((disease != null) ? disease.name : "null") + "/" + ((country != null) ? country.name : "null") + ")";
	}

	internal void Destroy()
	{
		lifeTime = 0;
		wasDestroyed = true;
	}
}
