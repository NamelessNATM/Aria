// Extracted from Monolith
public class HudBarObject : MonoBehaviour
{
	public GameObject infected;

	public GameObject dead;

	public TooltipPopulationBarAll tooltip;

	private Population _population;

	public Population Population
	{
		get
		{
			return _population;
		}
		set
		{
			_population = value;
			tooltip.Population = value;
			Refresh();
		}
	}

	private Vector3 Scale(float scale)
	{
		return new Vector3(scale, 1f, 1f);
	}

	public virtual void Refresh()
	{
		Dictionary<Population.Demographic, float> dictionary = Population.FudgedPercentages(0.01f);
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		if (Population.Type_ == Population.Type.Simian)
		{
			num = dictionary[Population.Demographic.ApeIntelligent];
			num3 = dictionary[Population.Demographic.ApeDead];
		}
		else if (Population.Type_ == Population.Type.Necroa)
		{
			num = dictionary[Population.Demographic.Infected];
			num2 = dictionary[Population.Demographic.Zombie];
			num3 = dictionary[Population.Demographic.Dead];
		}
		else
		{
			num = dictionary[Population.Demographic.Infected];
			num3 = dictionary[Population.Demographic.Dead];
		}
		infected.transform.localScale = Scale(num + num2 + num3);
		dead.transform.localScale = Scale(num3);
	}
}
