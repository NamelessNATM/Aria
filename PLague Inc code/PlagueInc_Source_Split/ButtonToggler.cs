// Extracted from Monolith
public class ButtonToggler : MonoBehaviour
{
	private UIButton mpButton;

	private bool currentState;

	public GameObject stateOn;

	public GameObject stateOff;

	public bool startState;

	private void OnEnable()
	{
		if (mpButton == null)
		{
			mpButton = GetComponent<UIButton>();
			EventDelegate.Add(mpButton.onClick, ChangeState);
			SetState(startState);
		}
	}

	public void ChangeState()
	{
		SetState(!currentState);
	}

	private void SetState(bool state)
	{
		currentState = state;
		stateOn.SetActive(currentState);
		stateOff.SetActive(!currentState);
	}
}
