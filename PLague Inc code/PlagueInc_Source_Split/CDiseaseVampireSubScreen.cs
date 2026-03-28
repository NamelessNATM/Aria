// Extracted from Monolith
public class CDiseaseVampireSubScreen : CDiseaseNeuraxSubScreen
{
	private int abilitiesResearched;

	public GameObject therianthropyImage;

	public GameObject shadowBlessingImage;

	public GameObject bloodRageImage;

	public override void ForceRefresh()
	{
		Setup();
		Refresh();
	}

	public override void Setup()
	{
		base.Setup();
		therianthropyImage.SetActive(value: false);
		shadowBlessingImage.SetActive(value: false);
		bloodRageImage.SetActive(value: false);
		currentStage = 0;
		abilitiesResearched = 0;
		glowSprite.enabled = false;
		glowSpriteBack.enabled = false;
	}

	public override void EvolveTech(Disease d, Technology tech, bool devolve, int cost)
	{
		int num = currentStage;
		UnityEngine.Debug.Log("EVOLVETECH: " + tech.id + " DEVOLVE: " + devolve + " abilities: " + abilitiesResearched);
		if (tech.gridType == Technology.ETechType.ability)
		{
			if (devolve)
			{
				abilitiesResearched--;
			}
			else
			{
				abilitiesResearched++;
			}
			for (int i = 0; i < costBounds.Length && costBounds[i] <= abilitiesResearched; i++)
			{
				currentStage = i + 1;
			}
		}
		if (tech.id == "therianthropy")
		{
			therianthropyImage.SetActive(!devolve);
		}
		if (tech.id == "shadow_blessing")
		{
			glowSprite.enabled = !devolve;
			glowSpriteBack.enabled = !devolve;
			shadowBlessingImage.SetActive(!devolve);
		}
		if (tech.id == "blood_rage")
		{
			bloodRageImage.SetActive(!devolve);
		}
		if (num != currentStage)
		{
			UnityEngine.Debug.Log("STAGE: " + currentStage);
			Refresh();
		}
	}
}
