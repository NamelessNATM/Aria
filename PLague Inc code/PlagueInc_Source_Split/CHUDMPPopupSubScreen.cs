// Extracted from Monolith
public class CHUDMPPopupSubScreen : CHUDPopupSubScreen
{
	public float fadeOffDelay = 5f;

	public float fadeOffDuration = 1.5f;

	public override void Initialise()
	{
		base.Initialise();
	}

	private void OnEnable()
	{
	}

	private void OnFadeOff()
	{
	}

	public override void SetActive(bool b)
	{
		panel.enabled = b;
		base.SetActive(b);
	}
}
