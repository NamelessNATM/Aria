// Extracted from Monolith
public class ListPlagueTypes : MonoBehaviour
{
	public UIDropdownPopupList list;

	private IEnumerator Start()
	{
		EventDelegate.Add(list.onSelect, DoSomethingCool);
		list.AddElement(CLocalisationManager.GetText("Bacteria"));
		list.AddElement(CLocalisationManager.GetText("Virus"));
		list.AddElement(CLocalisationManager.GetText("Fungus"));
		list.AddElement(CLocalisationManager.GetText("Parasite"));
		list.AddElement(CLocalisationManager.GetText("Prion"));
		list.AddElement(CLocalisationManager.GetText("Nano-Virus"));
		list.AddElement(CLocalisationManager.GetText("Bio-Weapon"));
		list.AddElement(CLocalisationManager.GetText("Neurax Worm"));
		list.AddElement(CLocalisationManager.GetText("Necroa Virus"));
		yield return new WaitForEndOfFrame();
		list.Reposition();
	}

	private void DoSomethingCool()
	{
		UnityEngine.Debug.Log("This is cool: " + UIDropdownPopupList.current.value);
	}
}
