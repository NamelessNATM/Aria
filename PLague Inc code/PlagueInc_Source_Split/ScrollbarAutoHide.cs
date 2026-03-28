// Extracted from Monolith
public class ScrollbarAutoHide : MonoBehaviour
{
	public UIDraggablePanel contents;

	[Tooltip("The objects which should be hidden when no scrolling can take place.")]
	public GameObject[] scrollbarElements;

	public bool horizontal;

	public bool vertical;

	public void Awake()
	{
		UIPanel panel = contents.panel;
		panel.onChange = (UIPanel.OnChangeDelegate)Delegate.Combine(panel.onChange, new UIPanel.OnChangeDelegate(OnPanelChange));
	}

	public void OnDestroy()
	{
		UIPanel panel = contents.panel;
		panel.onChange = (UIPanel.OnChangeDelegate)Delegate.Remove(panel.onChange, new UIPanel.OnChangeDelegate(OnPanelChange));
	}

	private void OnPanelChange()
	{
		bool active = (contents.shouldMoveVertically && vertical) || (contents.shouldMoveHorizontally && horizontal);
		GameObject[] array = scrollbarElements;
		foreach (GameObject gameObject in array)
		{
			gameObject.SetActive(active);
		}
	}
}
