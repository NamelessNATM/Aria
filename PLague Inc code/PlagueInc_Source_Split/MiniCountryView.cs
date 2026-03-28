// Extracted from Monolith
public class MiniCountryView : MonoBehaviour
{
	private Country country;

	public Color healthyColour;

	public void Setup()
	{
	}

	public void UpdateColour(Disease d)
	{
		if (country == null && World.instance != null)
		{
			country = World.instance.GetCountry(base.name);
		}
		if (!GetComponent<Renderer>().enabled || country == null)
		{
			return;
		}
		Color color = healthyColour;
		LocalDisease localDisease = country.GetLocalDisease(d);
		if (localDisease != null)
		{
			if (localDisease.infectedPopulation > 0)
			{
				color = CGameManager.game.GetColourSet(d).infectedColour;
				UnityEngine.Debug.Log("INFECTED COLOR: " + color);
			}
			else if (country.healthyPopulation < 1)
			{
				color = CGameManager.game.GetColourSet(d).deadColour;
			}
			color.a = 0.5f;
			GetComponent<Renderer>().material.color = color;
		}
	}

	public void Filter(Disease d, int mask, bool infected, bool dead, bool healthy)
	{
		if (country == null && World.instance != null)
		{
			country = World.instance.GetCountry(base.name);
		}
		if (country == null)
		{
			return;
		}
		bool flag = false;
		LocalDisease localDisease = country.GetLocalDisease(d);
		if (localDisease != null)
		{
			flag = ((localDisease.infectedPopulation > 0) ? infected : ((country.healthyPopulation >= 1) ? healthy : dead));
			if (flag && mask != 0)
			{
				int num = 0;
				num |= (country.hot ? 1 : 0);
				num |= (country.cold ? 2 : 0);
				num |= (country.wealthy ? 4 : 0);
				num |= (country.poverty ? 8 : 0);
				num |= (country.arid ? 16 : 0);
				num |= (country.humid ? 32 : 0);
				num |= (country.urban ? 64 : 0);
				num |= (country.rural ? 128 : 0);
				num &= mask;
				flag = num >= mask;
			}
		}
		GetComponent<Renderer>().enabled = flag;
		if (flag)
		{
			UpdateColour(d);
		}
	}
}
