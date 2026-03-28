// Extracted from Monolith
public class ScrollBarButton : MonoBehaviour
{
	public bool isDown = true;

	public UIButton button;

	public UIScrollBar scrollBar;

	private float dir;

	private void Awake()
	{
		button = GetComponent<UIButton>();
		if (scrollBar == null)
		{
			for (int i = 0; i < base.transform.parent.childCount; i++)
			{
				scrollBar = base.transform.parent.GetChild(i).GetComponent<UIScrollBar>();
				if (scrollBar != null)
				{
					break;
				}
			}
		}
		EventDelegate.Set(button.onClick, ScrollClick);
		dir = (isDown ? 1 : (-1));
	}

	private void ScrollClick()
	{
		if (scrollBar != null)
		{
			scrollBar.value += dir * (1f - scrollBar.barSize) * 0.1f;
		}
	}
}
