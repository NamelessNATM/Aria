// Extracted from Monolith
public class AnimatedWidgetFillAmount : MonoBehaviour
{
	[Range(0f, 1f)]
	public float fillAmount = 1f;

	private UISprite mWidget;

	private void Awake()
	{
		mWidget = GetComponent<UISprite>();
	}

	private void Update()
	{
		mWidget.fillAmount = fillAmount;
	}
}
[ExecuteInEditMode]
