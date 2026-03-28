// Extracted from Monolith
	public enum DisplaySpeed
	{
		Normal,
		Instant,
		Faster
	}

	public static UITooltip instance;

	public Camera uiCamera;

	public UILabel text;

	public UISprite background;

	[Header("Behaviour")]
	public float appearSpeed = 10f;

	public float tooltipDelay;

	public bool scalingTransitions = true;

	[Tooltip("The cameras to check for tooltips through.")]
	public Camera[] tooltipCameras;

	[Tooltip("Layer to look for tooltip colliders on.")]
	public LayerMask tooltipLayer;

	[Tooltip("Should significant mouse movement dismiss tooltips?")]
	public bool mouseMoveDismiss = true;

	[Tooltip("Sensitivity to mouse movement for dismissing tooltips")]
	[Range(0f, 0.25f)]
	public float mouseMoveThreshold = 0.05f;

	private float tooltipShowTimer;

	private bool tooltipShowing;

	private bool tooltipInterrupted;

	private string lastText;

	private UIStretch stretch;

	private Transform mTrans;

	private float mTarget;

	private float mCurrent;

	private Vector3 mPos;

	private Vector3 mSize = Vector3.zero;

	private UIWidget[] mWidgets;

	public static bool Suppressed { get; set; }

	private void Awake()
	{
		instance = this;
	}

	private void OnDestroy()
	{
		instance = null;
	}

	private void Start()
	{
		mTrans = base.transform;
		mWidgets = GetComponentsInChildren<UIWidget>();
		mPos = mTrans.localPosition;
		if (uiCamera == null)
		{
			uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		SetAlpha(0f);
		stretch = background.GetComponent<UIStretch>();
	}

	private void Update()
	{
		if (mCurrent != mTarget)
		{
			mCurrent = Mathf.Lerp(mCurrent, mTarget, Time.deltaTime * appearSpeed);
			if (Mathf.Abs(mCurrent - mTarget) < 0.001f)
			{
				mCurrent = mTarget;
			}
			SetAlpha(mCurrent * mCurrent);
			if (scalingTransitions)
			{
				Vector3 vector = mSize * 0.25f;
				vector.y = 0f - vector.y;
				Vector3 localScale = Vector3.one * (1.5f - mCurrent * 0.5f);
				Vector3 localPosition = Vector3.Lerp(mPos - vector, mPos, mCurrent);
				mTrans.localPosition = localPosition;
				mTrans.localScale = localScale;
			}
		}
		if (Mathf.Pow(Input.GetAxis("Mouse X"), 2f) + Mathf.Pow(Input.GetAxis("Mouse Y"), 2f) > mouseMoveThreshold)
		{
			if (mouseMoveDismiss)
			{
				HideTooltip();
			}
			tooltipInterrupted = false;
			tooltipShowTimer = 0f;
		}
		if (Input.GetMouseButton(0) || CSteamControllerManager.instance.GetAction(CSteamControllerManager.instance.currentSelectAction) || Suppressed)
		{
			HideTooltip();
			tooltipInterrupted = true;
		}
		if (tooltipInterrupted)
		{
			return;
		}
		TooltipUnderMouse(tooltipCameras, out var tooltip);
		if ((bool)tooltip && !string.IsNullOrEmpty(tooltip.Text))
		{
			string text = tooltip.Text;
			tooltipShowTimer += Time.deltaTime;
			bool flag = tooltip.displaySpeed == DisplaySpeed.Instant || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
			bool flag2 = !tooltipShowing || text != lastText;
			bool flag3 = tooltipShowTimer >= ((tooltip.displaySpeed != 0) ? (tooltipDelay / 2f) : tooltipDelay) || flag;
			lastText = text;
			if (flag2 && flag3)
			{
				ShowTooltip(text);
			}
		}
		else
		{
			HideTooltip();
		}
	}

	private bool TooltipUnderMouse(Camera[] cameras, out TooltipBase tooltip)
	{
		foreach (Camera camera in cameras)
		{
			Ray ray = camera.ScreenPointToRay(Input.mousePosition);
			if (Physics.Raycast(ray, out var hitInfo, float.PositiveInfinity, tooltipLayer))
			{
				tooltip = hitInfo.collider.GetComponent<TooltipBase>();
				if (tooltip == null)
				{
					tooltip = hitInfo.collider.GetComponentInParent<TooltipBase>();
				}
				return tooltip != null;
			}
		}
		tooltip = null;
		return false;
	}

	private void ShowTooltip(string text)
	{
		tooltipShowing = true;
		ShowText(text);
	}

	private void HideTooltip()
	{
		tooltipShowTimer = 0f;
		tooltipShowing = false;
		ShowText(null);
	}

	private void SetAlpha(float val)
	{
		int i = 0;
		for (int num = mWidgets.Length; i < num; i++)
		{
			UIWidget uIWidget = mWidgets[i];
			Color color = uIWidget.color;
			color.a = val;
			uIWidget.color = color;
		}
	}

	private void SetText(string tooltipText)
	{
		if (text != null && !string.IsNullOrEmpty(tooltipText))
		{
			mTarget = 1f;
			if (text != null)
			{
				text.text = tooltipText;
			}
			mPos = Input.mousePosition;
			if (background != null)
			{
				Transform transform = text.transform;
				Vector3 localScale = transform.localScale;
				mSize.x = text.width;
				mSize.y = text.height;
				mSize.x *= localScale.x;
				mSize.y *= localScale.y;
				mSize.x += background.border.z + background.border.x;
				mSize.y += background.border.w + background.border.y;
				if ((bool)stretch)
				{
					mSize.x -= stretch.borderPadding.x;
					mSize.y -= stretch.borderPadding.y;
				}
			}
			if (uiCamera != null)
			{
				Rect pixelRect = uiCamera.pixelRect;
				Vector2 vector = new Vector2(mSize.x, mSize.y);
				float num = uiCamera.orthographicSize / mTrans.parent.lossyScale.y;
				float num2 = (float)Screen.height * 0.5f / num;
				vector *= num2;
				float num3 = 32f;
				float num4 = 32f;
				Vector3 vector2 = mPos;
				vector2.y = mPos.y - vector.y / 2f - num3;
				vector2.x = mPos.x + num4;
				vector2.x = Mathf.Clamp(vector2.x, pixelRect.xMin, pixelRect.xMax - vector.x);
				if (vector2.y < pixelRect.yMin + vector.y / 2f)
				{
					vector2.y = mPos.y + vector.y / 2f;
				}
				mPos = vector2;
				mTrans.position = uiCamera.ScreenToWorldPoint(mPos);
				mPos = mTrans.localPosition;
				mPos.x = Mathf.Round(mPos.x);
				mPos.y = Mathf.Round(mPos.y);
				mTrans.localPosition = mPos;
			}
			else
			{
				if (mPos.x + mSize.x > (float)Screen.width)
				{
					mPos.x = (float)Screen.width - mSize.x;
				}
				if (mPos.y - mSize.y < 0f)
				{
					mPos.y = mSize.y;
				}
				mPos.x -= (float)Screen.width * 0.5f;
				mPos.y -= (float)Screen.height * 0.5f;
			}
		}
		else
		{
			mTarget = 0f;
		}
	}

	public static void ShowText(string tooltipText)
	{
		if (instance != null)
		{
			instance.SetText(tooltipText);
		}
	}

	private void OnDrawGizmos()
	{
		Ray ray = uiCamera.ScreenPointToRay(Input.mousePosition);
		Gizmos.DrawSphere(ray.origin + ray.direction * 10f, 0.05f);
	}
}
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/UI/Viewport Camera")]
