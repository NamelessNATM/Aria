// Extracted from Monolith
public class NexusObject : ScaleObject
{
	[HideInInspector]
	public CountryView countryView;

	[HideInInspector]
	public Country country;

	[HideInInspector]
	public Disease localDisease;

	[HideInInspector]
	public Disease disease;

	[HideInInspector]
	public NexusStatus nexusStatus;

	public Animator animator;

	public void Initialise(Disease d, CountryView parent, bool isShow)
	{
		countryView = parent;
		country = countryView.GetCountry();
		SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
		localDisease = CGameManager.localPlayerInfo.disease;
		disease = d;
		countryView.AttachNexus(this);
		nexusStatus = NexusStatus.Hidden;
		if (isShow)
		{
			animator.SetTrigger("show");
		}
	}

	public void SetFound()
	{
		nexusStatus = NexusStatus.Found;
		if (localDisease == disease || CGameManager.game.IsReplayActive)
		{
			animator.SetTrigger("death");
		}
		else
		{
			animator.SetTrigger("show");
		}
	}

	public void DestroyNexus(float delay = 0f)
	{
		nexusStatus = NexusStatus.Destroyed;
		StartCoroutine(CoDestroyNexus(delay));
	}

	private IEnumerator CoDestroyNexus(float delay)
	{
		yield return new WaitForSeconds(delay);
		animator.SetTrigger("death");
	}

	public override void SetScaleFactor(float factor)
	{
		float num = min + factor * (max - min);
		Vector3 localScale = new Vector3(num, num, num);
		base.transform.localScale = localScale;
	}

	public void Cleanup()
	{
		CInterfaceManager.instance.RemoveScaleObject(this);
	}
}
