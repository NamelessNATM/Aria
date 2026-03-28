// Extracted from Monolith
public class CDiseaseNecroaSubScreen : CDiseaseNeuraxSubScreen
{
	public int zombieActiveState = 4;

	private int currentMin;

	private int currentMax;

	public override void Setup()
	{
		base.Setup();
		currentMin = 1;
		currentMax = zombieActiveState - 1;
	}

	public override void ForceRefresh()
	{
		Setup();
		Refresh();
	}

	public override void EvolveTech(Disease d, Technology tech, bool devolve, int cost)
	{
		int num = currentStage;
		if (tech.id == "cytopathic_reanimation")
		{
			currentMin = zombieActiveState;
			currentMax = costBounds.Length;
			currentStage = zombieActiveState;
		}
		else if (devolve)
		{
			if (currentStage >= currentMin + 1 && cost < costBounds[currentStage - 1])
			{
				currentStage--;
			}
		}
		else if (currentStage < currentMax && currentStage < costBounds.Length && cost >= costBounds[currentStage])
		{
			currentStage++;
		}
		if (num != currentStage)
		{
			UnityEngine.Debug.Log("STAGE: " + currentStage);
			Refresh();
		}
	}
}
