// Extracted from Monolith
public class CMainPrivacySubScreen : CMainSubScreen
{
	public UITable privacyPolicyTable;

	public void OnEnable()
	{
		StartCoroutine(waitToReposition());
	}

	private IEnumerator waitToReposition()
	{
		yield return new WaitForEndOfFrame();
		privacyPolicyTable.repositionNow = true;
	}
}
