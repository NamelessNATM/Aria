// Extracted from Monolith
	public enum Direction
	{
		Down,
		Up
	}

	public delegate void OnReposition();

	public int columns;

	public Direction direction;

	public bool sorted;

	public bool hideInactive = true;

	public bool keepWithinPanel;

	public bool repositionNow;

	public OnReposition onReposition;

	public Vector2 padding = Vector2.zero;

	[NonSerialized]
	public UIPanel mPanel;

	private UIDraggablePanel mDrag;

	private bool mStarted;

	private List<Transform> mChildren = new List<Transform>();

	private UICenterOnChild centerOnChild;

	public List<Transform> children
	{
		get
		{
			if (mChildren.Count == 0)
			{
				Transform transform = base.transform;
				mChildren.Clear();
				for (int i = 0; i < transform.childCount; i++)
				{
					Transform child = transform.GetChild(i);
					if ((bool)child && (bool)child.gameObject && (!hideInactive || NGUITools.GetActive(child.gameObject)))
					{
						mChildren.Add(child);
					}
				}
				if (sorted)
				{
					mChildren.Sort(SortByName);
				}
			}
			return mChildren;
		}
	}

	private void Awake()
	{
		centerOnChild = GetComponent<UICenterOnChild>();
	}

	private void Update()
	{
		CSteamControllerManager instance = CSteamControllerManager.instance;
		if (Application.isPlaying && instance.controllerNavActive && centerOnChild != null && UICamera.hoveredObject != null && instance.GetScrollAction() == 0f)
		{
			for (int i = 0; i < children.Count; i++)
			{
				Transform transform = mChildren[i];
				if (transform.gameObject == UICamera.hoveredObject || transform == UICamera.hoveredObject.transform.parent)
				{
					centerOnChild.enabled = true;
					if (centerOnChild.centeredObject != transform.gameObject && transform.GetComponentsInChildren<CControllerCursorAnchor>().Contains(instance.currentCursorAnchor))
					{
						centerOnChild.Recenter(transform);
					}
					break;
				}
			}
		}
		else if (centerOnChild != null)
		{
			centerOnChild.enabled = false;
		}
	}

	public static int SortByName(Transform a, Transform b)
	{
		return string.Compare(a.name, b.name);
	}

	private void RepositionVariableSize(List<Transform> children)
	{
		float num = 0f;
		float num2 = 0f;
		int num3 = ((columns <= 0) ? 1 : (children.Count / columns + 1));
		int num4 = ((columns <= 0) ? children.Count : columns);
		Bounds[,] array = new Bounds[num3, num4];
		Bounds[] array2 = new Bounds[num4];
		Bounds[] array3 = new Bounds[num3];
		int num5 = 0;
		int num6 = 0;
		int i = 0;
		for (int count = children.Count; i < count; i++)
		{
			Transform transform = children[i];
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(transform);
			Vector3 localScale = transform.localScale;
			bounds.min = Vector3.Scale(bounds.min, localScale);
			bounds.max = Vector3.Scale(bounds.max, localScale);
			array[num6, num5] = bounds;
			array2[num5].Encapsulate(bounds);
			array3[num6].Encapsulate(bounds);
			if (++num5 >= columns && columns > 0)
			{
				num5 = 0;
				num6++;
			}
		}
		num5 = 0;
		num6 = 0;
		int j = 0;
		for (int count2 = children.Count; j < count2; j++)
		{
			Transform transform2 = children[j];
			Bounds bounds2 = array[num6, num5];
			Bounds bounds3 = array2[num5];
			Bounds bounds4 = array3[num6];
			Vector3 localPosition = transform2.localPosition;
			localPosition.x = num + bounds2.extents.x - bounds2.center.x;
			localPosition.x += bounds2.min.x - bounds3.min.x + padding.x;
			if (direction == Direction.Down)
			{
				localPosition.y = 0f - num2 - bounds2.extents.y - bounds2.center.y;
				localPosition.y += (bounds2.max.y - bounds2.min.y - bounds4.max.y + bounds4.min.y) * 0.5f - padding.y;
			}
			else
			{
				localPosition.y = num2 + (bounds2.extents.y - bounds2.center.y);
				localPosition.y -= (bounds2.max.y - bounds2.min.y - bounds4.max.y + bounds4.min.y) * 0.5f - padding.y;
			}
			num += bounds3.max.x - bounds3.min.x + padding.x * 2f;
			transform2.localPosition = localPosition;
			if (++num5 >= columns && columns > 0)
			{
				num5 = 0;
				num6++;
				num = 0f;
				num2 += bounds4.size.y + padding.y * 2f;
			}
		}
	}

	public void Reposition()
	{
		if (mStarted)
		{
			Transform target = base.transform;
			mChildren.Clear();
			List<Transform> list = children;
			if (list.Count > 0)
			{
				RepositionVariableSize(list);
			}
			if (mDrag != null)
			{
				mDrag.UpdateScrollbars(recalculateBounds: true);
				mDrag.RestrictWithinBounds(instant: true);
			}
			else if (mPanel != null)
			{
				mPanel.ConstrainTargetToBounds(target, immediate: true);
			}
			if (onReposition != null)
			{
				onReposition();
			}
		}
		else
		{
			repositionNow = true;
		}
	}

	public void ForceReposition()
	{
		if (!mStarted)
		{
			Start();
		}
		Reposition();
	}

	private void Start()
	{
		if (!mStarted)
		{
			mStarted = true;
			if (keepWithinPanel)
			{
				mPanel = NGUITools.FindInParents<UIPanel>(base.gameObject);
				mDrag = NGUITools.FindInParents<UIDraggablePanel>(base.gameObject);
			}
			Reposition();
		}
	}

	private void LateUpdate()
	{
		if (repositionNow)
		{
			repositionNow = false;
			Reposition();
		}
	}
}
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Toggle")]
