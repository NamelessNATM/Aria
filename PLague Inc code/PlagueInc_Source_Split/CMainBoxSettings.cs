// Extracted from Monolith
public class CMainBoxSettings : CMainSubScreen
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
	}

	private void OnEnable()
	{
		EventDelegate.Set(buttonA.onClick, APressed);
		EventDelegate.Set(buttonB.onClick, BPressed);
	}

	private void APressed()
	{
		if (ACallback != null)
		{
			ACallback();
		}
		gameScreen.HideSubScreen("Message");
	}

	private void BPressed()
	{
		if (BCallback != null)
		{
			BCallback();
		}
		gameScreen.HideSubScreen("Message");
	}

	public void SetText(string title, string text)
	{
		msgTitle.text = title;
		msgText.text = text;
	}

	public void SetButtonText(string aText, string bText)
	{
		buttonAText.text = aText;
		buttonBText.text = bText;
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
		if (mfCurrent <= 0f && TCallback != null)
		{
			TCallback();
			gameScreen.HideSubScreen("Message");
		}
	}
}
