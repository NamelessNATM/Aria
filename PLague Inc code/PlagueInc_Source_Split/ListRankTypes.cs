// Extracted from Monolith
public class ListRankTypes : MonoBehaviour
{
	public UIDropdownPopupList list;

	private IEnumerator Start()
	{
		EventDelegate.Add(list.onSelect, DoSomethingCool);
		list.AddElement(CLocalisationManager.GetText("FE_Ranking_Local"));
		list.AddElement(CLocalisationManager.GetText("FE_Ranking_Global"));
		list.AddElement(CLocalisationManager.GetText("FE_Ranking_Friends"));
		yield return new WaitForEndOfFrame();
		list.Reposition();
	}

	private void DoSomethingCool()
	{
		UnityEngine.Debug.Log("This is cool: " + UIDropdownPopupList.current.value);
	}
}
