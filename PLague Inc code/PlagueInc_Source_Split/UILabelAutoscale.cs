// Extracted from Monolith
public class UILabelAutoscale : MonoBehaviour
{
	public int pixelPadding;

	private UILabel label;

	private void AutoScale()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (label == null)
		{
			label = GetComponent<UILabel>();
		}
		if (!(label != null))
		{
			return;
		}
		float num = label.localSize.x * label.transform.localScale.x;
		float num2 = num + (float)pixelPadding;
		float x = num2 / num;
		for (int i = 0; i < label.transform.childCount; i++)
		{
			UIStretch component = label.transform.GetChild(i).gameObject.GetComponent<UIStretch>();
			if (component != null)
			{
				component.relativeSize.x = x;
			}
		}
	}

	private void OnEnable()
	{
		AutoScale();
	}
}
