// Extracted from Monolith
	public enum Arrangement
	{
		Horizontal,
		Vertical
	}

	public Arrangement arrangement;

	public bool repositionNow;

	public bool hideInactive = true;

	public int padding;

	private List<MonoBehaviour> widgets = new List<MonoBehaviour>();

	private int _height;

	private int _width;

	public int height => _height;

	public int width => _width;

	private void Start()
	{
		GetChildWidgets();
	}

	private void GetChildWidgets()
	{
		widgets.Clear();
		for (int i = 0; i < base.transform.childCount; i++)
		{
			Transform child = base.transform.GetChild(i);
			UIPanel component = child.GetComponent<UIPanel>();
			if ((bool)component)
			{
				widgets.Add(component);
				continue;
			}
			UIDynamicWidget component2 = child.GetComponent<UIDynamicWidget>();
			if ((bool)component2)
			{
				widgets.Add(component2);
				continue;
			}
			UIDynamicGrid component3 = child.GetComponent<UIDynamicGrid>();
			if ((bool)component3)
			{
				widgets.Add(component3);
			}
		}
		widgets.Sort(SortByName);
	}

	private void LateUpdate()
	{
		if (!Application.isPlaying)
		{
			if (repositionNow)
			{
				GetChildWidgets();
				Reposition();
				repositionNow = false;
			}
		}
		else
		{
			Reposition();
		}
	}

	public void Reposition()
	{
		int num = 0;
		int num2 = 0;
		_height = 0;
		_width = 0;
		for (int i = 0; i < widgets.Count; i++)
		{
			MonoBehaviour monoBehaviour = widgets[i];
			if (NGUITools.GetActive(monoBehaviour.gameObject) || !hideInactive)
			{
				Transform transform = monoBehaviour.transform;
				int num3 = 0;
				int num4 = 0;
				if (monoBehaviour is UIPanel)
				{
					UIPanel uIPanel = monoBehaviour as UIPanel;
					num3 = (int)uIPanel.clipRange.z;
					num4 = (int)uIPanel.clipRange.w;
				}
				else if (monoBehaviour is UIDynamicGrid)
				{
					UIDynamicGrid uIDynamicGrid = monoBehaviour as UIDynamicGrid;
					num3 = uIDynamicGrid.width;
					num4 = uIDynamicGrid.height;
				}
				else if (monoBehaviour is UIDynamicWidget)
				{
					UIDynamicWidget uIDynamicWidget = monoBehaviour as UIDynamicWidget;
					num3 = uIDynamicWidget.width;
					num4 = uIDynamicWidget.height;
				}
				if (arrangement == Arrangement.Horizontal)
				{
					transform.localPosition = new Vector3(num, transform.localPosition.y, transform.localPosition.z);
					num += num3 + padding;
					_height = Mathf.Max(_height, num4);
					_width = Mathf.Max(_width, num);
				}
				else
				{
					transform.localPosition = new Vector3(transform.localPosition.x, -num2, transform.localPosition.z);
					num2 += num4 + padding;
					_height = Mathf.Max(_height, num2);
					_width = Mathf.Max(_width, num3);
				}
			}
		}
		UIDraggablePanel uIDraggablePanel = NGUITools.FindInParents<UIDraggablePanel>(base.gameObject);
		if (uIDraggablePanel != null)
		{
			uIDraggablePanel.UpdateScrollbars(recalculateBounds: true);
		}
	}

	public static int SortByName(MonoBehaviour a, MonoBehaviour b)
	{
		return string.Compare(a.name, b.name);
	}
}
