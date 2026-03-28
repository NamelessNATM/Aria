// Extracted from Monolith
	public class CountryListColourTints
	{
		public Color p1PartialInfectedTint;

		public Color p2PartialInfectedTint;

		public Color jointPartialInfectedTint;

		public Color p1FullyInfectedTint;

		public Color p2FullyInfectedTint;

		public Color jointFullyInfectedTint;
	}

	public CountryLabel HealthyCountry;

	public CountryLabel InfectedCountry;

	public CountryLabel DeadCountry;

	public UISprite infectedBackground;

	public GameObject statusDetail;

	public CControllerCursorAnchor[] cursorAnchors;

	public CountryListColourTints spColourTints;

	public CountryListColourTints apeColourTints;

	public CountryListColourTints mpColourTints;

	private CountryListColourTints colourTints;

	private Color startingInfectedBackgroundColour;

	private void Awake()
	{
		startingInfectedBackgroundColour = infectedBackground.color;
	}

	public void SetCountries(Country healthy, Country infected, Country dead, bool showDetail, bool apes = false, int coopToggleState = 1)
	{
		HealthyCountry.Country = healthy;
		InfectedCountry.Country = infected;
		DeadCountry.Country = dead;
		HealthyCountry.tooltip.Apes = apes;
		InfectedCountry.tooltip.Apes = apes;
		DeadCountry.tooltip.Apes = apes;
		statusDetail.SetActive(showDetail);
		if (infected == null)
		{
			infectedBackground.color = startingInfectedBackgroundColour;
			return;
		}
		Disease disease = CNetworkManager.network.LocalPlayerInfo.disease;
		LocalDisease localDisease = infected.GetLocalDisease(disease);
		LocalDisease localDisease2 = ((World.instance.diseases.Count <= 1) ? null : infected.GetLocalDisease((disease != World.instance.diseases[0]) ? World.instance.diseases[0] : World.instance.diseases[1]));
		if (disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
		{
			colourTints = apeColourTints;
		}
		else if (CGameManager.IsMultiplayerGame)
		{
			colourTints = mpColourTints;
		}
		else
		{
			colourTints = spColourTints;
		}
		switch (coopToggleState)
		{
		case 1:
			if (localDisease.allInfected >= infected.originalPopulation - (infected.totalDead + infected.totalZombie))
			{
				infectedBackground.color = colourTints.p1FullyInfectedTint;
			}
			else if (localDisease.allInfected > 0)
			{
				infectedBackground.color = colourTints.p1PartialInfectedTint;
			}
			else
			{
				infectedBackground.color = startingInfectedBackgroundColour;
			}
			break;
		case 2:
			if (localDisease2.allInfected >= infected.originalPopulation - (infected.totalDead + infected.totalZombie))
			{
				infectedBackground.color = colourTints.p2FullyInfectedTint;
			}
			else if (localDisease2.allInfected > 0)
			{
				infectedBackground.color = colourTints.p2PartialInfectedTint;
			}
			else
			{
				infectedBackground.color = startingInfectedBackgroundColour;
			}
			break;
		case 3:
			if (infected.doubleInfected)
			{
				infectedBackground.color = colourTints.jointFullyInfectedTint;
			}
			else if (localDisease.allInfected >= infected.originalPopulation - (infected.totalDead + infected.totalZombie))
			{
				infectedBackground.color = colourTints.p1FullyInfectedTint;
			}
			else if (localDisease2.allInfected >= infected.originalPopulation - (infected.totalDead + infected.totalZombie))
			{
				infectedBackground.color = colourTints.p2FullyInfectedTint;
			}
			else if (localDisease.allInfected > 0 && localDisease2.allInfected > 0)
			{
				infectedBackground.color = colourTints.jointPartialInfectedTint;
			}
			else if (localDisease.allInfected > 0)
			{
				infectedBackground.color = colourTints.p1PartialInfectedTint;
			}
			else if (localDisease2.allInfected > 0)
			{
				infectedBackground.color = colourTints.p2PartialInfectedTint;
			}
			else
			{
				infectedBackground.color = startingInfectedBackgroundColour;
			}
			break;
		}
	}
}
