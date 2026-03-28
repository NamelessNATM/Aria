// Extracted from Monolith
public class UILabelAutoupper : MonoBehaviour
{
	private UILabel label;

	private void Awake()
	{
		if (label == null)
		{
			label = GetComponent<UILabel>();
		}
		if (label != null)
		{
			label.onChange = AutoUpper;
		}
	}

	public void AutoUpper()
	{
		if (Application.isPlaying)
		{
			if (label == null)
			{
				label = GetComponent<UILabel>();
			}
			if (label != null)
			{
				label.text = label.text.ToUpper();
			}
		}
	}

	private void OnEnable()
	{
		AutoUpper();
	}
}
