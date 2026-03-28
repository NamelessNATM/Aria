// Extracted from Monolith
public class CConfirmOverlay : CGameOverlay
{
	public delegate void PressDelegate();

	public UIButton buttonA;

	public UIButton buttonB;

	public UILabel buttonAText;

	public UILabel buttonBText;

	public UILabel msgTitle;

	public UILabel msgText;

	public PressDelegate ACallback;

	public PressDelegate BCallback;

	public PressDelegate BufferCallback;

	public PressDelegate UpdateCallback;

	public UISlider progressBar;

	public bool IsEscapeable;

	public string Title
	{
		get
		{
			return (!(msgTitle != null)) ? "N/A" : msgTitle.text;
		}
		set
		{
			if (msgTitle != null)
			{
				msgTitle.text = value;
			}
		}
	}

	public string Body
	{
		get
		{
			return msgText.text;
		}
		set
		{
			msgText.text = value;
		}
	}

	public string ButtonTextA
	{
		get
		{
			return (!(buttonA != null)) ? string.Empty : buttonAText.text;
		}
		set
		{
			if (buttonA != null)
			{
				if (value == null)
				{
					buttonAText.text = "unset";
					buttonA.gameObject.SetActive(value: false);
				}
				else
				{
					buttonAText.text = value;
					buttonA.gameObject.SetActive(value: true);
				}
			}
		}
	}

	public string ButtonTextB
	{
		get
		{
			return (!(buttonB != null)) ? string.Empty : buttonBText.text;
		}
		set
		{
			if (buttonB != null)
			{
				if (value == null)
				{
					buttonBText.text = "unset";
					buttonB.gameObject.SetActive(value: false);
				}
				else
				{
					buttonBText.text = value;
					buttonB.gameObject.SetActive(value: true);
				}
			}
		}
	}

	public override void Initialise()
	{
		base.Initialise();
		if (buttonA != null)
		{
			EventDelegate.Set(buttonA.onClick, APressed);
			CActionManager.instance.AddListener("INPUT_EXIT", delegate
			{
				if (IsEscapeable)
				{
					CUIManager.instance.HideOverlay(this, -1f);
				}
			}, base.gameObject, 10);
		}
		if (buttonB != null)
		{
			EventDelegate.Set(buttonB.onClick, BPressed);
			CActionManager.instance.AddListener("INPUT_CONTINUE", BPressed, base.gameObject, 10);
		}
	}

	protected void APressed(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			if (buttonA.gameObject.activeSelf)
			{
				APressed();
			}
			else
			{
				BPressed();
			}
		}
	}

	protected virtual void APressed()
	{
		CUIManager.instance.HideOverlay(this, -1f);
		if (ACallback != null)
		{
			ACallback();
		}
	}

	protected void BPressed(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			if (buttonB.gameObject.activeSelf)
			{
				BPressed();
			}
			else
			{
				APressed();
			}
		}
	}

	protected virtual void BPressed()
	{
		CUIManager.instance.HideOverlay(this, -1f);
		if (BCallback != null)
		{
			BCallback();
		}
	}

	public void Update()
	{
		if (UpdateCallback != null)
		{
			UpdateCallback();
		}
	}

	public void ShowLocalised(string title, string body, string buttonA = null, string buttonB = null, PressDelegate pressA = null, PressDelegate pressB = null, PressDelegate update = null, Dictionary<string, string> variables = null, bool isEscapeable = true)
	{
		Title = CLocalisationManager.GetLocalisedText(title, variables);
		Body = CLocalisationManager.GetLocalisedText(body, variables);
		ButtonTextA = ((buttonA != null) ? CLocalisationManager.GetText(buttonA) : null);
		ButtonTextB = ((buttonB != null) ? CLocalisationManager.GetText(buttonB) : null);
		UpdateCallback = update;
		ACallback = pressA;
		BCallback = pressB;
		IsEscapeable = isEscapeable;
		CUIManager.instance.ShowOverlay(this, -1f);
	}

	public void Hide()
	{
		CUIManager.instance.HideOverlay(this, -1f);
	}
}
