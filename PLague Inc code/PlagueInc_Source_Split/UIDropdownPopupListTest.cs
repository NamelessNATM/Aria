// Extracted from Monolith
public class UIDropdownPopupListTest : MonoBehaviour
{
	public UIDropdownPopupList list;

	private IEnumerator Start()
	{
		EventDelegate.Add(list.onSelect, DoSomethingCool);
		list.AddHeader("Header 1");
		list.AddElement("Choice 1");
		list.AddElement("False Choice", active: false);
		list.AddElement("Woot");
		list.AddElement("Woot");
		list.AddElement("Woot");
		list.AddHeader("Header 2");
		list.AddElement("False Choice", active: false);
		list.AddElement("Woot");
		list.AddElement("Woot");
		list.AddElement("Woot");
		yield return new WaitForEndOfFrame();
		list.Reposition();
	}

	private void DoSomethingCool()
	{
		UnityEngine.Debug.Log("This is cool: " + UIDropdownPopupList.current.value);
	}
}
[AddComponentMenu("NGUI/Interaction/Grid")]
[ExecuteInEditMode]
