// Extracted from Monolith
public class CPopupOverlay : CGameOverlay
{
	public delegate void OnClose();

	public delegate void OnNext(CPopupOverlay popupOverlay);

	public UILabel title;

	public UILabel description;

	public UISprite image;

	public UITexture customImage;

	public UIImageButton close;

	public GameObject controllerClose;

	public UISprite controllerGlyph;

	public OnClose onClose;

	public OnNext onNext;

	private List<IGameScreen> screenContext;

	private bool isActive;

	public override void Initialise()
	{
		base.Initialise();
		if (close != null)
		{
			EventDelegate.Set(close.onClick, OnMessageAction);
		}
		CActionManager.instance.AddListener("INPUT_GOBACK", OnMessageAction, base.gameObject, -1);
		CActionManager.instance.AddListener("INPUT_EXIT", OnMessageAction, base.gameObject, 10);
		CUIManager instance = CUIManager.instance;
		instance.onChangeScreen = (CUIManager.OnChangeScreen)Delegate.Combine(instance.onChangeScreen, new CUIManager.OnChangeScreen(OnScreenChange));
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

	public override void SetActive(bool isActive)
	{
		base.SetActive(isActive);
		if (isActive)
		{
			this.isActive = true;
		}
	}

	public void SetScreenContext(List<string> screenNames)
	{
		screenContext = new List<IGameScreen>();
		foreach (string screenName in screenNames)
		{
			IGameScreen screen = CUIManager.instance.GetScreen(screenName);
			if (screen != null)
			{
				screenContext.Add(screen);
			}
		}
	}

	public void SetScreenContext(List<IGameScreen> screenContext)
	{
		this.screenContext = screenContext;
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

	public void OnMessageAction(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			OnMessageAction();
		}
	}

	public void OnMessageAction()
	{
		SetActive(isActive: false);
		if (onNext != null)
		{
			isActive = false;
			onNext(this);
			onNext = null;
		}
		else if (onClose != null)
		{
			screenContext = null;
			isActive = false;
			onClose();
			onClose = null;
		}
	}

	public void Close()
	{
		SetActive(isActive: false);
		screenContext = null;
		isActive = false;
		onNext = null;
		onClose = null;
	}

	public void OnScreenChange(IGameScreen screen)
	{
		if (screenContext != null && !(screen == null) && isActive)
		{
			SetActive(screenContext.Exists((IGameScreen x) => x == screen));
		}
	}
}
