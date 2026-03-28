// Extracted from Monolith
public class CDiseaseStatsSubScreen : IGameSubScreen
{
	public UILabel startDate;

	public UILabel startLocation;

	public UILabel plagueType;

	public UILabel difficulty;

	public UILabel geneticComplexity;

	public UILabel dnaUsed;

	public UILabel dailyInfections;

	public UILabel dailyDeaths;

	public UILabel averageInfection;

	public UILabel averageDeaths;

	public override void Refresh()
	{
		base.Refresh();
		Disease disease = (gameScreen as CDiseaseScreen).disease;
		if (disease == null)
		{
			return;
		}
		startDate.text = CUtils.FormatDateShort(new DateTime(World.instance.startDate));
		if (disease.nexus != null)
		{
			startLocation.text = CLocalisationManager.GetText(disease.nexus.name);
		}
		else
		{
			startLocation.text = string.Empty;
		}
		plagueType.text = CGameManager.GetDiseaseNameLoc(disease.diseaseType);
		difficulty.text = CLocalisationManager.GetText(CGameManager.DifficultyNames[(uint)disease.difficulty]);
		int num = Mathf.FloorToInt(disease.globalSeverity * (float)(disease.evoPoints * 2 + disease.evoPointsSpent));
		if (num > 18000)
		{
			geneticComplexity.text = CLocalisationManager.GetText("Complex");
		}
		else if (num > 6000)
		{
			geneticComplexity.text = CLocalisationManager.GetText("Standard");
		}
		else
		{
			geneticComplexity.text = CLocalisationManager.GetText("Simple");
		}
		dnaUsed.text = disease.evoPointsSpent.ToString();
		dailyInfections.text = ((disease.infectedThisTurn > 0) ? Mathf.Max(0f, disease.infectedThisTurn).ToString("###################.") : "0");
		dailyDeaths.text = ((disease.deadThisTurn > 0) ? Mathf.Max(0f, disease.deadThisTurn).ToString("###################.") : "0");
		if (disease.averageInfected > 0.0)
		{
			if (disease.averageInfected > 1.0)
			{
				averageInfection.text = ((long)disease.averageInfected).ToString("###################.");
			}
			else
			{
				averageInfection.text = "1";
			}
		}
		else
		{
			averageInfection.text = "0";
		}
		if (disease.averageDead > 0.0)
		{
			if (disease.averageDead > 1.0)
			{
				averageDeaths.text = ((long)disease.averageDead).ToString("###################.");
			}
			else
			{
				averageDeaths.text = "1";
			}
		}
		else
		{
			averageDeaths.text = "0";
		}
	}
}
