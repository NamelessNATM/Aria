// Extracted from Monolith
public class TechHistory : History
{
	public string id;

	public bool evolved;

	public TechHistory(string id, bool evolved, int turn, int sort, Disease disease = null)
	{
		this.id = id;
		this.evolved = evolved;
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
