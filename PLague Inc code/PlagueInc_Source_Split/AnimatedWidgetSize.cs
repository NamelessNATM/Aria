// Extracted from Monolith
public class AnimatedWidgetSize : MonoBehaviour
{
	public UIWidget widget;

	[SerializeField]
	private float width = 100f;

	[SerializeField]
	private float height = 100f;

	private void Start()
	{
		if (widget != null)
		{
			width = widget.width;
			height = widget.height;
		}
	}

	private void Update()
	{
		if (widget != null)
		{
			widget.width = Mathf.RoundToInt(width);
			widget.height = Mathf.RoundToInt(height);
		}
	}
}
[RequireComponent(typeof(UIPopupList))]
[AddComponentMenu("NGUI/Interaction/Language Selection")]
