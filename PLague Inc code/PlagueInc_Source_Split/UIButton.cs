// Extracted from Monolith
public class UIButton : UIButtonColor
{
	public static UIButton current;

	public List<EventDelegate> onClick = new List<EventDelegate>();

	private void OnClick()
	{
		if (isEnabled)
		{
			current = this;
			EventDelegate.Execute(onClick);
			current = null;
		}
	}
}
[AddComponentMenu("NGUI/Interaction/Button Activate")]
