// Extracted from Monolith
public class MPGameStats : GameStats
{
	public ulong totalUninfected;

	public ulong totalShared;

	public ulong totalSingleInfected;

	public ulong totalUncontrolledInfected;

	public new int geneticDomination;

	public MPGameStats(Disease disease, Disease other = null)
		: base(disease, other)
	{
		if (other == null)
		{
			UnityEngine.Debug.LogError("other disease is null");
			return;
		}
		ulong num = (ulong)other.GetCurrentTotalUncontrolledInfected();
		if (num > (ulong)disease.totalControlledInfected)
		{
			num = (ulong)disease.totalControlledInfected;
		}
		totalUninfected = (ulong)disease.totalUninfected;
		totalUncontrolledInfected = (ulong)disease.GetCurrentTotalUncontrolledInfected();
		totalShared = totalUncontrolledInfected + num;
		totalSingleInfected = (ulong)disease.totalControlledInfected - num;
		if (CGameManager.IsCoopMPGame)
		{
			geneticDomination = ((CoopDisease)disease).currentScore;
		}
	}
}
