// Extracted from Monolith
	public enum Style
	{
		None,
		Horizontal,
		Vertical,
		Both,
		BasedOnHeight,
		FillKeepingRatio,
		FitInternalKeepingRatio
	}

	public Camera uiCamera;

	public GameObject container;

	public Style style;

	public bool runOnlyOnce;

	public Vector2 relativeSize = Vector2.one;

	public Vector2 initialSize = Vector2.one;

	public Vector2 borderPadding = Vector2.zero;

	public bool shouldClampBoarders;

	public Vector2 boarderMin = Vector2.zero;

	public Vector2 boarderMax = Vector2.zero;

	public BoxCollider targetCollider;

	public Vector2 targetOffset = Vector2.zero;

	[HideInInspector]
	[SerializeField]
	private UIWidget widgetContainer;

	protected Transform mTrans;

	protected UIWidget mWidget;

	protected UISprite mSprite;

	protected UIPanel mPanel;

	protected UIRoot mRoot;

	protected Animation mAnim;

	protected Rect mRect;

	private void OnEnable()
	{
		mAnim = GetComponent<Animation>();
		mRect = default(Rect);
		mTrans = base.transform;
		mWidget = GetComponent<UIWidget>();
		mSprite = GetComponent<UISprite>();
		mPanel = GetComponent<UIPanel>();
	}

	private void Start()
	{
		if (container == null && widgetContainer != null)
		{
			container = widgetContainer.gameObject;
			widgetContainer = null;
		}
		if (uiCamera == null)
		{
			uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		mRoot = NGUITools.FindInParents<UIRoot>(base.gameObject);
		Update();
	}

	private void Update()
	{
		UpdateStretch();
	}

	public virtual void UpdateStretch()
	{
		if ((mAnim != null && mAnim.isPlaying) || style == Style.None)
		{
			return;
		}
		UIWidget uIWidget = ((!(container == null)) ? container.GetComponent<UIWidget>() : null);
		UIPanel uIPanel = ((!(container == null) || !(uIWidget == null)) ? container.GetComponent<UIPanel>() : null);
		float num = 1f;
		if (uIWidget != null)
		{
			Bounds bounds = uIWidget.CalculateBounds(base.transform.parent);
			mRect.x = bounds.min.x;
			mRect.y = bounds.min.y;
			mRect.width = bounds.size.x;
			mRect.height = bounds.size.y;
		}
		else if (uIPanel != null)
		{
			if (uIPanel.clipping == UIDrawCall.Clipping.None)
			{
				float num2 = ((!(mRoot != null)) ? 0.5f : ((float)mRoot.activeHeight / (float)Screen.height * 0.5f));
				mRect.xMin = (float)(-Screen.width) * num2;
				mRect.yMin = (float)(-Screen.height) * num2;
				mRect.xMax = 0f - mRect.xMin;
				mRect.yMax = 0f - mRect.yMin;
			}
			else
			{
				Vector4 clipRange = uIPanel.clipRange;
				mRect.x = clipRange.x - clipRange.z * 0.5f;
				mRect.y = clipRange.y - clipRange.w * 0.5f;
				mRect.width = clipRange.z;
				mRect.height = clipRange.w;
			}
		}
		else if (container != null)
		{
			Transform parent = base.transform.parent;
			Bounds bounds2 = ((!(parent != null)) ? NGUIMath.CalculateRelativeWidgetBounds(container.transform) : NGUIMath.CalculateRelativeWidgetBounds(parent, container.transform));
			mRect.x = bounds2.min.x;
			mRect.y = bounds2.min.y;
			mRect.width = bounds2.size.x;
			mRect.height = bounds2.size.y;
		}
		else
		{
			if (!(uiCamera != null))
			{
				return;
			}
			mRect = uiCamera.pixelRect;
			if (mRoot != null)
			{
				num = mRoot.pixelSizeAdjustment;
			}
		}
		float num3 = mRect.width;
		float num4 = mRect.height;
		if (num != 1f && num4 > 1f)
		{
			float num5 = (float)mRoot.activeHeight / num4;
			num3 *= num5;
			num4 *= num5;
		}
		Vector3 vector = ((!(mWidget != null)) ? mTrans.localScale : new Vector3(mWidget.width, mWidget.height));
		if (style == Style.BasedOnHeight)
		{
			vector.x = relativeSize.x * num4;
			vector.y = relativeSize.y * num4;
		}
		else if (style == Style.FillKeepingRatio)
		{
			float num6 = num3 / num4;
			float num7 = initialSize.x / initialSize.y;
			if (num7 < num6)
			{
				float num8 = num3 / initialSize.x;
				vector.x = num3;
				vector.y = initialSize.y * num8;
			}
			else
			{
				float num9 = num4 / initialSize.y;
				vector.x = initialSize.x * num9;
				vector.y = num4;
			}
		}
		else if (style == Style.FitInternalKeepingRatio)
		{
			float num10 = num3 / num4;
			float num11 = initialSize.x / initialSize.y;
			if (num11 > num10)
			{
				float num12 = num3 / initialSize.x;
				vector.x = num3;
				vector.y = initialSize.y * num12;
			}
			else
			{
				float num13 = num4 / initialSize.y;
				vector.x = initialSize.x * num13;
				vector.y = num4;
			}
		}
		else
		{
			if (style != Style.Vertical)
			{
				vector.x = relativeSize.x * num3;
			}
			if (style != Style.Horizontal)
			{
				vector.y = relativeSize.y * num4;
			}
		}
		int num14 = 0;
		int num15 = 0;
		int num16 = 0;
		int num17 = 0;
		if (mSprite != null)
		{
			float num18 = ((!(mSprite.atlas != null)) ? 1f : mSprite.atlas.pixelSize);
			vector.x -= borderPadding.x * num18;
			vector.y -= borderPadding.y * num18;
			if (style != Style.Vertical)
			{
				mSprite.width = Mathf.RoundToInt(vector.x);
			}
			if (style != Style.Horizontal)
			{
				mSprite.height = Mathf.RoundToInt(vector.y);
			}
			num14 = mSprite.width;
			num15 = mSprite.height;
			num16 = (int)((float)mSprite.width * 0.5f);
			num17 = 0;
			if (shouldClampBoarders)
			{
				mSprite.width = (int)Mathf.Clamp(mSprite.width, boarderMin.x, boarderMax.x);
				mSprite.height = (int)Mathf.Clamp(mSprite.height, boarderMin.y, boarderMax.y);
			}
			vector = Vector3.one;
		}
		else if (mWidget != null)
		{
			if (style != Style.Vertical)
			{
				mWidget.width = Mathf.RoundToInt(vector.x - borderPadding.x);
			}
			if (style != Style.Horizontal)
			{
				mWidget.height = Mathf.RoundToInt(vector.y - borderPadding.y);
			}
			num14 = mWidget.width;
			num15 = mWidget.height;
			num16 = (int)((float)mWidget.width * 0.5f);
			num17 = 0;
			if (shouldClampBoarders)
			{
				mWidget.width = (int)Mathf.Clamp(mWidget.width, boarderMin.x, boarderMax.x);
				mWidget.height = (int)Mathf.Clamp(mWidget.height, boarderMin.y, boarderMax.y);
			}
			vector = Vector3.one;
		}
		else if (mPanel != null)
		{
			Vector4 clipRange2 = mPanel.clipRange;
			if (style != Style.Vertical)
			{
				clipRange2.z = vector.x - borderPadding.x;
			}
			if (style != Style.Horizontal)
			{
				clipRange2.w = vector.y - borderPadding.y;
			}
			num14 = (int)clipRange2.z;
			num15 = (int)clipRange2.w;
			if (shouldClampBoarders)
			{
				clipRange2.z = Mathf.Clamp(clipRange2.z, boarderMin.x, boarderMax.x);
				clipRange2.w = Mathf.Clamp(clipRange2.w, boarderMin.y, boarderMax.y);
			}
			mPanel.clipRange = clipRange2;
			vector = Vector3.one;
		}
		else
		{
			if (style != Style.Vertical)
			{
				vector.x -= borderPadding.x;
			}
			if (style != Style.Horizontal)
			{
				vector.y -= borderPadding.y;
			}
			num14 = (int)vector.x;
			num15 = (int)vector.y;
			if (shouldClampBoarders)
			{
				vector.x = Mathf.Clamp(vector.x, boarderMin.x, boarderMax.x);
				vector.y = Mathf.Clamp(vector.y, boarderMin.y, boarderMax.y);
			}
		}
		if (targetCollider != null)
		{
			targetCollider.center = new Vector3((float)num16 + targetOffset.x, (float)num17 + targetOffset.y, 0f);
			targetCollider.size = new Vector3(num14, num15, targetCollider.bounds.size.z);
		}
		if (mTrans.localScale != vector)
		{
			mTrans.localScale = vector;
		}
		if (runOnlyOnce && Application.isPlaying)
		{
			UnityEngine.Object.Destroy(this);
		}
	}
}
[AddComponentMenu("NGUI/UI/StretchMultiple")]
[ExecuteInEditMode]
