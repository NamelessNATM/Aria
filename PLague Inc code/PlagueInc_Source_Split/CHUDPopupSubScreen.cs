// Extracted from Monolith
public class CHUDPopupSubScreen : IGameSubScreen
{
	public delegate void OnClose();

	public UILabel title;

	public UILabel description;

	public UISprite image;

	public UITexture customImage;

	public UIImageButton close;

	public GameObject controllerClose;

	public UISprite controllerGlyph;

	public OnClose onClose;

	public override void Initialise()
	{
		base.Initialise();
		if (close != null)
		{
			EventDelegate.Set(close.onClick, OnMessageClose);
		}
		CActionManager.instance.AddListener("INPUT_EXIT", OnMessageClose, base.gameObject, 10);
	}

	public void Update()
	{
		if (!(controllerClose == null) && !(controllerGlyph == null))
		{
			CSteamControllerManager instance = CSteamControllerManager.instance;
			if (instance.controllerActive && instance.GetGlyphNames(ESteamControllerDigitalAction.main_back_deselect, out var names, smallerVersion: true) > 0)
			{
				controllerGlyph.spriteName = names[0];
				close.gameObject.SetActive(value: false);
				controllerClose.SetActive(value: true);
			}
			else
			{
				controllerClose.SetActive(value: false);
				close.gameObject.SetActive(value: true);
			}
		}
	}

	public void SetMessage(string titleText, string messageText, string iconName, Texture2D customIcon = null)
	{
		if (customImage == null || customIcon == null)
		{
			if (customImage != null)
			{
				customImage.gameObject.SetActive(value: false);
			}
			SetMessageLegacy(titleText, messageText, iconName);
			return;
		}
		title.text = titleText.ToUpper();
		description.text = messageText;
		if (customIcon != null)
		{
			image.gameObject.SetActive(value: false);
			customImage.gameObject.SetActive(value: true);
			customImage.mainTexture = customIcon;
			return;
		}
		customImage.gameObject.SetActive(value: false);
		if (string.IsNullOrEmpty(iconName))
		{
			image.gameObject.SetActive(value: false);
			return;
		}
		image.gameObject.SetActive(value: true);
		image.spriteName = iconName;
	}

	public void SetMessageLegacy(string titleText, string messageText, string iconName)
	{
		title.text = titleText.ToUpper();
		description.text = messageText;
		if (string.IsNullOrEmpty(iconName))
		{
			image.gameObject.SetActive(value: false);
			return;
		}
		image.gameObject.SetActive(value: true);
		image.spriteName = iconName;
	}

	protected override void Back()
	{
		OnMessageClose();
	}

	public void OnMessageClose(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			OnMessageClose();
		}
	}

	public void OnMessageClose()
	{
		SetActive(b: false);
		if (onClose != null)
		{
			onClose();
		}
	}
}
