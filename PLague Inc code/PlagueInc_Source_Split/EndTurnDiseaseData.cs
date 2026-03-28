// Extracted from Monolith
public class EndTurnDiseaseData
{
	public string name;

	public int evoPoints;

	public int dnaPointsGained;

	public long totalInfected;

	public long totalControlledInfected;

	public double infectedPointsPot;

	public double infectedPointsPotAll;

	public long totalDead;

	public long totalZombie;

	public long deadThisTurn;

	public long zombiesThisTurn;

	public float cureCompletePercent;

	public float infectedIncomeTurnDNA;

	public double globalHealthyPercent;

	public double infectedIncome;

	public double incomeRemainder;

	public double infectedThisTurn;

	public float globalSeverity;

	public long infectedApesThisTurn;

	public long currentInfectedApes;

	public void Populate(Disease d)
	{
		name = d.name;
		evoPoints = d.evoPoints;
		dnaPointsGained = d.dnaPointsGained;
		totalInfected = d.totalInfected;
		totalControlledInfected = d.totalControlledInfected;
		infectedPointsPot = d.infectedPointsPot;
		infectedPointsPotAll = d.infectedPointsPotAll;
		totalDead = d.totalDead;
		totalZombie = d.totalZombie;
		deadThisTurn = d.deadThisTurn;
		zombiesThisTurn = d.zombiesThisTurn;
		cureCompletePercent = d.cureCompletePercent;
		globalHealthyPercent = d.globalHealthyPercent;
		infectedThisTurn = d.infectedThisTurn;
		globalSeverity = d.globalSeverity;
		infectedApesThisTurn = d.infectedApesThisTurn;
		currentInfectedApes = d.GetCurrentTotalInfectedApes();
		if (d is MPDisease)
		{
			MPDisease mPDisease = d as MPDisease;
			infectedIncomeTurnDNA = mPDisease.infectedIncomeTurnDNA;
			infectedIncome = mPDisease.infectedIncome;
			incomeRemainder = mPDisease.incomeRemainder;
		}
	}
}
