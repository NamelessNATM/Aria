// Extracted from Monolith
public class ListResolutions : MonoBehaviour
{
	public UIDropdownPopupList list;

	private IEnumerator Start()
	{
		EventDelegate.Add(list.onSelect, DoSomethingCool);
		list.AddHeader("16:9");
		list.AddElement("1920x1080");
		list.AddElement("1600x900");
		list.AddElement("1366x768");
		list.AddElement("1280x720");
		list.AddHeader("16:10");
		list.AddElement("1920x1200");
		list.AddElement("1680x1050");
		list.AddElement("144x900");
		list.AddElement("1280x800");
		yield return new WaitForEndOfFrame();
		list.Reposition();
	}

	private void DoSomethingCool()
	{
		UnityEngine.Debug.Log("This is cool: " + UIDropdownPopupList.current.value);
	}
}
