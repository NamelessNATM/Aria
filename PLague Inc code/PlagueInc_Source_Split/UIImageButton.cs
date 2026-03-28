// Extracted from Monolith
public class UIImageButton : UIButton
{
	public UISprite target;

	public string normalSprite;

	public string hoverSprite;

	public string pressedSprite;

	public string disabledSprite;

	public override bool isEnabled
	{
		get
		{
			Collider component = GetComponent<Collider>();
			return (bool)component && component.enabled;
		}
		set
		{
			Collider component = GetComponent<Collider>();
			if ((bool)component && component.enabled != value)
			{
				component.enabled = value;
				UpdateImage();
			}
		}
	}

	protected override void OnEnable()
	{
		if (target == null)
		{
			target = GetComponentInChildren<UISprite>();
		}
		UpdateImage();
	}

	private void UpdateImage()
	{
		if (!(target != null))
		{
			return;
		}
		if (isEnabled)
		{
			if (isSelected)
			{
				target.spriteName = pressedSprite;
			}
			else
			{
				target.spriteName = ((!UICamera.IsHighlighted(base.gameObject)) ? normalSprite : hoverSprite);
			}
		}
		else
		{
			target.spriteName = disabledSprite;
		}
		target.MakePixelPerfect();
	}

	public override void OnHover(bool isOver)
	{
		if (isEnabled && target != null)
		{
			target.spriteName = (isSelected ? pressedSprite : ((!isOver) ? normalSprite : hoverSprite));
			target.MakePixelPerfect();
		}
	}

	public override void OnSelected(bool s)
	{
		isSelected = s;
		UpdateImage();
	}

	public override void OnPress(bool isPressed)
	{
		if (isPressed)
		{
			target.spriteName = pressedSprite;
			target.MakePixelPerfect();
		}
		else
		{
			UpdateImage();
		}
	}

	private void OnClick()
	{
		if (isEnabled)
		{
			UIButton.current = this;
			EventDelegate.Execute(onClick);
			UIButton.current = null;
		}
	}
}
[AddComponentMenu("NGUI/Interaction/Play Sound")]
