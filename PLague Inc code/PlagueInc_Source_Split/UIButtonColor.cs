// Extracted from Monolith
public class UIButtonColor : UIWidgetContainer
{
	public List<EventDelegate> onHoverOver = new List<EventDelegate>();

	public List<EventDelegate> onHoverOut = new List<EventDelegate>();

	public GameObject tweenTarget;

	public Color hover = new Color(0.6f, 1f, 0.2f, 1f);

	public Color pressed = Color.grey;

	public float duration = 0.2f;

	private bool noColor;

	protected Color mColor;

	protected bool mStarted;

	protected bool mHighlighted;

	internal UIButtonColor[] attachedButtons;

	public Color disabledColor = Color.grey;

	internal bool isSelected;

	public Color defaultColor
	{
		get
		{
			Start();
			return mColor;
		}
		set
		{
			Start();
			mColor = value;
		}
	}

	public virtual bool isEnabled
	{
		get
		{
			if (!base.enabled)
			{
				return false;
			}
			Collider component = GetComponent<Collider>();
			return (bool)component && component.enabled;
		}
		set
		{
			Collider component = GetComponent<Collider>();
			if (component != null)
			{
				component.enabled = value;
			}
			if (base.enabled == value)
			{
				return;
			}
			base.enabled = value;
			if (!noColor)
			{
				Color color = ((!value) ? disabledColor : (isSelected ? pressed : ((!UICamera.IsHighlighted(base.gameObject)) ? mColor : hover)));
				if ((bool)tweenTarget)
				{
					TweenColor.Begin(tweenTarget, duration, color);
				}
			}
		}
	}

	private void Start()
	{
		if (!mStarted)
		{
			Init();
			mStarted = true;
		}
	}

	public static void SetSelected(UIButtonColor button, bool b)
	{
		if (button.attachedButtons == null)
		{
			button.attachedButtons = button.GetComponents<UIButtonColor>();
		}
		for (int i = 0; i < button.attachedButtons.Length; i++)
		{
			button.attachedButtons[i].OnSelected(b);
		}
	}

	public static void SetEnabled(UIButtonColor button, bool b)
	{
		if (button.attachedButtons == null)
		{
			button.attachedButtons = button.GetComponents<UIButtonColor>();
		}
		for (int i = 0; i < button.attachedButtons.Length; i++)
		{
			button.attachedButtons[i].isEnabled = b;
		}
	}

	public virtual void OnSelected(bool s)
	{
		isSelected = s;
		if (isEnabled && (bool)tweenTarget && !noColor)
		{
			Color color = (isSelected ? pressed : ((!UICamera.IsHighlighted(base.gameObject)) ? mColor : hover));
			TweenColor.Begin(tweenTarget, duration, color);
		}
	}

	protected virtual void OnEnable()
	{
		if (mStarted && mHighlighted)
		{
			OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	protected virtual void OnDisable()
	{
		if (mStarted && tweenTarget != null && !noColor)
		{
			TweenColor component = tweenTarget.GetComponent<TweenColor>();
			if (component != null)
			{
				component.color = mColor;
				component.enabled = false;
			}
		}
	}

	protected void Init()
	{
		if (tweenTarget == null)
		{
			tweenTarget = base.gameObject;
		}
		UIWidget component = tweenTarget.GetComponent<UIWidget>();
		if (component != null)
		{
			mColor = component.color;
		}
		else
		{
			Renderer component2 = tweenTarget.GetComponent<Renderer>();
			if (component2 != null)
			{
				mColor = component2.material.color;
			}
			else
			{
				Light component3 = tweenTarget.GetComponent<Light>();
				if (component3 != null)
				{
					mColor = component3.color;
				}
				else
				{
					noColor = true;
				}
			}
		}
		OnEnable();
	}

	public virtual void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			if (!mStarted)
			{
				Start();
			}
			if (!noColor)
			{
				Color color = (isPressed ? pressed : ((!UICamera.IsHighlighted(base.gameObject)) ? mColor : hover));
				TweenColor.Begin(tweenTarget, duration, color);
			}
		}
	}

	public virtual void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			if (!mStarted)
			{
				Start();
			}
			if (!noColor)
			{
				Color color = (isSelected ? pressed : ((!isOver) ? mColor : hover));
				TweenColor.Begin(tweenTarget, duration, color);
			}
			mHighlighted = isOver;
			if (isOver)
			{
				EventDelegate.Execute(onHoverOver);
			}
			else
			{
				EventDelegate.Execute(onHoverOut);
			}
		}
	}
}
[AddComponentMenu("Game/UI/Button Key Binding")]
