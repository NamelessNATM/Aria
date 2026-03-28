// Extracted from Monolith
public class AbilityHistory : History
{
	public EAbilityType ability;

	public AbilityHistory(EAbilityType ability, int turn, int sort, Disease disease = null)
	{
		this.ability = ability;
		base.turn = turn;
		base.sort = sort;
		if (disease == null)
		{
			base.disease = CGameManager.localPlayerInfo.disease;
		}
		else
		{
			base.disease = disease;
		}
	}
}
