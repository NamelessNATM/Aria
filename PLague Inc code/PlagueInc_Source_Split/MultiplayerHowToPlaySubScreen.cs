// Extracted from Monolith
public class MultiplayerHowToPlaySubScreen : CMainSubScreen
{
	public List<UIButton> buttons;

	public List<float> locations;

	public UIDraggablePanel dragPanel;

	public UIScrollBar dragScroll;

	public UIButton buttonUp;

	public UIButton buttonDown;

	private float mnCurrent;

	private float mnTarget;

	private bool isInstant;

	public override void Initialise()
	{
		base.Initialise();
		for (int i = 0; i < buttons.Count; i++)
		{
			EventDelegate.Add(buttons[i].onClick, GoTo);
		}
		dragScroll.onDragFinished = UpdateTargets;
		EventDelegate.Set(buttonUp.onClick, MoveUp);
		EventDelegate.Set(buttonDown.onClick, MoveDown);
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			if (isInstant)
			{
				mnCurrent = mnTarget;
				dragPanel.SetDragAmount(0f, mnCurrent, updateScrollbars: false);
			}
			isInstant = false;
		}
	}

	private void GoTo()
	{
		GoTo(buttons.IndexOf(UIButton.current));
	}

	public void GoTo(int index, bool instant = false)
	{
		if (index >= 0 && index < locations.Count)
		{
			mnTarget = locations[index];
			isInstant = instant;
			if (!isInstant)
			{
				CSoundManager.instance.PlaySFX("helppage_swish");
			}
		}
	}

	private void Update()
	{
		if (mnCurrent != mnTarget)
		{
			mnCurrent += (mnTarget - mnCurrent) * Time.deltaTime * 7f;
			if ((double)Mathf.Abs(mnCurrent - mnTarget) < 0.005)
			{
				mnCurrent = mnTarget;
			}
			dragPanel.SetDragAmount(0f, mnCurrent, updateScrollbars: false);
		}
	}

	private void UpdateTargets()
	{
		mnCurrent = (mnTarget = dragScroll.value);
	}

	private void MoveUp()
	{
		mnTarget = Mathf.Clamp(mnCurrent - 0.1f, 0f, 1f);
	}

	private void MoveDown()
	{
		mnTarget = Mathf.Clamp(mnCurrent + 0.1f, 0f, 1f);
	}
}
