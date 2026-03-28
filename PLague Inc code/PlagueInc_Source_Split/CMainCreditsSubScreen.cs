// Extracted from Monolith
public class CMainCreditsSubScreen : CMainSubScreen
{
	public GameObject mpCreditParent;

	public GameObject mpCreditParent2;

	private Vector3 origPos1;

	private Vector3 origPos2;

	private Vector3 mResetPosition;

	public override void Initialise()
	{
		base.Initialise();
		origPos1 = mpCreditParent.transform.localPosition;
		origPos2 = mpCreditParent2.transform.localPosition;
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			mpCreditParent.transform.localPosition = origPos1;
			mpCreditParent2.transform.localPosition = origPos2;
			mpCreditParent.GetComponent<UITable>().repositionNow = true;
			mpCreditParent2.GetComponent<UITable>().repositionNow = true;
		}
	}

	private void Start()
	{
		mResetPosition = mpCreditParent.transform.localPosition;
	}

	private void Update()
	{
		Vector3 localPosition = mpCreditParent.transform.localPosition;
		Vector3 localPosition2 = mpCreditParent2.transform.localPosition;
		localPosition.y += Time.deltaTime * 50f;
		localPosition2.y += Time.deltaTime * 50f;
		mpCreditParent.transform.localPosition = localPosition;
		mpCreditParent2.transform.localPosition = localPosition2;
		if (localPosition.y > 6000f)
		{
			mpCreditParent.transform.localPosition = mResetPosition;
		}
		if (localPosition2.y > 6000f)
		{
			mpCreditParent2.transform.localPosition = mResetPosition;
		}
	}
}
