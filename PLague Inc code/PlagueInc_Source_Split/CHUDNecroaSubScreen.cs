// Extracted from Monolith
public class CHUDNecroaSubScreen : CHUDContextSubScreen
{
	[Header("Necroa Specific UI")]
	public GameObject actionsZombie;

	public UISprite barZombie;

	private bool mbZombie;

	public override void Initialise()
	{
		hudScreen = (CHUDScreen)gameScreen;
		EventDelegate.Set(buttonContext.onClick, base.OpenContextScreen);
		EventDelegate.Set(buttonContextBox.onClick, base.OpenContextScreen);
	}

	protected override void RefreshContextWorld()
	{
		long currentTotalInfected = mpDisease.GetCurrentTotalInfected();
		long currentTotalKilled = mpDisease.GetCurrentTotalKilled();
		currentHumanText.SetDeadNumber(currentTotalKilled.ToString());
		if (mpDisease.zdayOrDone)
		{
			if (!mbZombie)
			{
				mbZombie = true;
				currentHumanText.SetInfectedSprite("Necroa_Small");
				currentHumanText.SetInfectedText("IG_Zombies");
			}
			long currentTotalZombie = mpDisease.GetCurrentTotalZombie();
			currentHumanText.SetInfectedNumber(currentTotalZombie.ToString());
		}
		else
		{
			if (mbZombie)
			{
				mbZombie = false;
				currentHumanText.SetInfectedSprite("Infected");
				currentHumanText.SetInfectedText("IG_Infected");
			}
			currentHumanText.SetInfectedNumber(currentTotalInfected.ToString());
		}
	}

	protected override void RefreshContextCountry()
	{
		base.RefreshContextCountry();
		if (mpDisease.zdayOrDone)
		{
			if (!mbZombie)
			{
				mbZombie = true;
				currentHumanText.SetInfectedSprite("Necroa_Small");
				currentHumanText.SetInfectedText("IG_Zombies");
			}
			currentHumanText.SetInfectedNumber(mpLocalDisease.zombie.ToString());
		}
		else
		{
			if (mbZombie)
			{
				mbZombie = false;
				currentHumanText.SetInfectedSprite("Infected");
				currentHumanText.SetInfectedText("IG_Infected");
			}
			currentHumanText.SetInfectedNumber(mpLocalDisease.infectedPopulation.ToString());
		}
		currentHumanText.SetDeadNumber(mpLocalDisease.killedPopulation.ToString());
	}

	protected override void SetBar()
	{
		Population population = Population(global::Population.Type.Necroa);
		currentHumanBar.Population = population;
		Dictionary<Population.Demographic, float> dictionary = population.FudgedPercentages(0.01f);
		float num = dictionary[global::Population.Demographic.Zombie];
		float num2 = dictionary[global::Population.Demographic.Dead];
		barZombie.transform.localScale = new Vector3(num + num2, 1f, 1f);
	}
}
