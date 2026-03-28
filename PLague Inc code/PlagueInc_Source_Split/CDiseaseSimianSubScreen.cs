// Extracted from Monolith
public class CDiseaseSimianSubScreen : CDiseaseBodySubScreen
{
	public CDiseaseStage human;

	public CDiseaseStage monkey;

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			human.Set();
			monkey.Set();
		}
	}

	public override void Setup()
	{
		base.Setup();
		human.Reset();
		monkey.Reset();
	}

	public override void EvolveTech(Disease d, Technology tech, bool devolve, int cost)
	{
		int num = 1;
		if (d.globalSeverityMax + d.globalLethalityMax > 75f)
		{
			num = 7;
		}
		else if (d.globalSeverityMax + d.globalLethalityMax > 50f)
		{
			num = 6;
		}
		else if (d.globalSeverityMax + d.globalLethalityMax > 30f)
		{
			num = 5;
		}
		else if (d.globalSeverityMax + d.globalLethalityMax > 18f)
		{
			num = 4;
		}
		else if (d.globalSeverityMax + d.globalLethalityMax > 10f)
		{
			num = 3;
		}
		else if (d.globalSeverityMax + d.globalLethalityMax > 5f)
		{
			num = 2;
		}
		if (num != human.currentStage)
		{
			human.SetCurrentStage(num);
		}
		num = 1;
		if (d.apeIntelligence > 7f)
		{
			num = 7;
		}
		else if (d.apeIntelligence > 6f)
		{
			num = 6;
		}
		else if (d.apeIntelligence > 5f)
		{
			num = 5;
		}
		else if (d.apeIntelligence > 3f)
		{
			num = 4;
		}
		else if (d.apeIntelligence > 1f)
		{
			num = 3;
		}
		else if (d.apeIntelligence > 0f)
		{
			num = 2;
		}
		if (num != monkey.currentStage)
		{
			monkey.SetCurrentStage(num);
		}
	}
}
