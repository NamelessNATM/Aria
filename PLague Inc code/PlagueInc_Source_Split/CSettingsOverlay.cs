// Extracted from Monolith
public class CSettingsOverlay : CGameOverlay
{
	public delegate void ADelegate();

	public delegate void BDelegate();

	public delegate void TDelegate();

	public UIButton buttonA;

	public UIButton buttonB;

	public UILabel buttonAText;

	public UILabel buttonBText;

	public UILabel msgTitle;

	public UILabel msgText;

	public UILabel msgCountdown;

	public ADelegate ACallback;

	public BDelegate BCallback;

	public TDelegate TCallback;

	private float mfCurrent = 5f;

	public override void Initialise()
	{
		base.Initialise();
		if (buttonA != null)
		{
			EventDelegate.Set(buttonA.onClick, APressed);
			CActionManager.instance.AddListener("INPUT_CONTINUE", APressed, base.gameObject, 10);
		}
		if (buttonB != null)
		{
			EventDelegate.Set(buttonB.onClick, BPressed);
			CActionManager.instance.AddListener("INPUT_EXIT", BPressed, base.gameObject, 10);
		}
	}

	private void APressed(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			APressed();
		}
	}

	private void APressed()
	{
		CUIManager.instance.HideOverlay(this, -1f);
		if (ACallback != null)
		{
			ACallback();
		}
	}

	private void BPressed(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			BPressed();
		}
	}

	private void BPressed()
	{
		CUIManager.instance.HideOverlay(this, -1f);
		if (BCallback != null)
		{
			BCallback();
		}
	}

	public void SetText(string title, string text)
	{
		msgTitle.text = title;
		msgText.text = text;
	}

	public void SetButtonText(string aText, string bText)
	{
		if (aText == null)
		{
			buttonA.gameObject.SetActive(value: false);
		}
		else
		{
			buttonAText.text = aText;
			buttonA.gameObject.SetActive(value: true);
		}
		if (bText == null)
		{
			buttonB.gameObject.SetActive(value: false);
			return;
		}
		buttonBText.text = bText;
		buttonB.gameObject.SetActive(value: true);
	}

	public void ResetCountdown(float waitTime)
	{
		mfCurrent = waitTime;
	}

	private void Update()
	{
		mfCurrent -= Time.deltaTime;
		string text = CLocalisationManager.GetText("FE_Options_Screen_Resolution_Timer");
		msgCountdown.text = text.Replace("%s", Mathf.RoundToInt(mfCurrent).ToString());
		if (mfCurrent <= 0f)
		{
			CUIManager.instance.HideOverlay(this, -1f);
			if (TCallback != null)
			{
				TCallback();
			}
		}
	}
}
