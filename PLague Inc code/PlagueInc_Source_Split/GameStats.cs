// Extracted from Monolith
public class GameStats
{
	public int turn;

	public int infectiousness;

	public int severity;

	public int lethality;

	public int totalDNAEarned;

	public int dnaPointsSpent;

	public ulong totalHealthy;

	public ulong totalInfected;

	public ulong totalDead;

	public ulong totalZombie;

	public ulong apeTotalHealthy;

	public ulong apeTotalInfected;

	public ulong apeTotalDead;

	public float cureProgress;

	public float cureRequirements;

	public int geneticDomination;

	public GameStats()
	{
	}

	public GameStats(Disease disease, Disease other = null)
	{
		turn = disease.turnNumber;
		totalDNAEarned = disease.dnaPointsGained;
		dnaPointsSpent = disease.evoPointsSpent;
		infectiousness = Mathf.FloorToInt(disease.globalInfectiousness);
		severity = Mathf.FloorToInt(disease.globalSeverity);
		lethality = Mathf.FloorToInt(disease.globalLethality);
		totalHealthy = (ulong)disease.totalHealthy;
		totalInfected = (ulong)disease.totalInfected;
		totalZombie = (ulong)disease.totalZombie;
		totalDead = (ulong)disease.totalDead;
		apeTotalHealthy = (ulong)disease.apeTotalHealthy;
		apeTotalInfected = (ulong)disease.apeTotalInfected;
		apeTotalDead = (ulong)disease.apeTotalDead;
		cureRequirements = disease.cureRequirements;
		cureProgress = disease.globalCureResearch;
	}
}
