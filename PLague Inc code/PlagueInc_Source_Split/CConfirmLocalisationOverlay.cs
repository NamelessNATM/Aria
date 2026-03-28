// Extracted from Monolith
public class CConfirmLocalisationOverlay : CConfirmOverlay
{
	public UIToggle acceptToggle;

	public UILabel acceptLabel;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Add(acceptToggle.onChange, ToggleAccept);
	}

	private void ToggleAccept()
	{
		COptionsManager.instance.SetLocalisationAccepted(UIToggle.current.value);
	}

	protected override void APressed()
	{
		if (ACallback != null)
		{
			ACallback();
		}
	}

	protected override void BPressed()
	{
		if (BCallback != null)
		{
			BCallback();
		}
	}

	public void Show(string title, string body, string buttonA = null, string buttonB = null, string toggle = null, PressDelegate pressA = null, PressDelegate pressB = null, PressDelegate update = null)
	{
		if (string.IsNullOrEmpty(toggle))
		{
			acceptToggle.gameObject.SetActive(value: false);
			acceptLabel.gameObject.SetActive(value: false);
		}
		else
		{
			acceptToggle.gameObject.SetActive(value: true);
			acceptLabel.gameObject.SetActive(value: true);
			acceptLabel.text = toggle;
		}
		base.Title = title;
		base.Body = body;
		base.ButtonTextA = ((buttonA != null) ? buttonA : null);
		base.ButtonTextB = ((buttonB != null) ? buttonB : null);
		UpdateCallback = update;
		ACallback = pressA;
		BCallback = pressB;
		CUIManager.instance.ShowOverlay(this, -1f);
	}
}
