// Extracted from Monolith
public class ListGameModeTypes : MonoBehaviour
{
	public UIDropdownPopupList list;

	private IEnumerator Start()
	{
		EventDelegate.Add(list.onSelect, DoSomethingCool);
		list.AddElement(CLocalisationManager.GetText("FE_Game_Mode_Classic"));
		list.AddElement(CLocalisationManager.GetText("Speed Run"));
		list.AddElement(CLocalisationManager.GetText("FE_Game_Mode_Official_Scenarios"));
		list.AddElement(CLocalisationManager.GetText("FE_Game_Mode_Custom_Scenarios"));
		yield return new WaitForEndOfFrame();
		list.Reposition();
	}

	private void DoSomethingCool()
	{
		UnityEngine.Debug.Log("This is cool: " + UIDropdownPopupList.current.value);
	}
}
