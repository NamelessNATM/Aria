// Extracted from Monolith
	public class TutorialPopupOverlay : CGameOverlay
	{
		[SerializeField]
		private PopupType popupType;

		[SerializeField]
		private UILabel popupTitle;

		[SerializeField]
		private UILabel popupMessage;

		[SerializeField]
		private TweenAlpha popupHighlight;

		[SerializeField]
		private UIButton okButton;

		[SerializeField]
		private UILabel okButtonTitle;

		public UIStretch frameStretch;

		public int standardFramePadding = -60;

		public int controllerFramePadding;

		public GameObject glyphsGameObject;

		public GameObject glyph1GameObject;

		public GameObject glyph2GameObject;

		public UISprite glyph1Tex;

		public UISprite glyph2Tex;

		public GameObject controllerClose;

		public UISprite controllerGlyph;

		public static TutorialPopupOverlay Current;

		public ButtonType ButtonType { get; set; }

		public bool hasButton => okButton.gameObject.activeSelf;

		public override void Initialise()
		{
			Current = null;
			popupHighlight.gameObject.SetActive(value: false);
			base.Initialise();
			CActionManager.instance.AddListener("INPUT_GOBACK", DoClickAction, base.gameObject, 1);
			CActionManager.instance.AddListener("INPUT_EXIT", DoClickAction, base.gameObject, 10);
		}

		private void OnEnable()
		{
			popupHighlight.gameObject.SetActive(value: false);
		}

		public void Update()
		{
			if (!(controllerClose == null) && !(controllerGlyph == null))
			{
				CSteamControllerManager instance = CSteamControllerManager.instance;
				if (instance.controllerActive && instance.GetGlyphNames(ESteamControllerDigitalAction.main_back_deselect, out var names, smallerVersion: true) > 0)
				{
					controllerGlyph.spriteName = names[0];
					okButton.gameObject.SetActive(value: false);
					controllerClose.SetActive(value: true);
				}
				else
				{
					controllerClose.SetActive(value: false);
					okButton.gameObject.SetActive(value: true);
				}
			}
		}

		public void SetButtonState(bool state)
		{
			if (okButton != null)
			{
				okButton.gameObject.SetActive(state);
			}
			else
			{
				UnityEngine.Debug.LogWarning("Trying to set button state when not available for" + Current);
			}
		}

		public void SetTitle(string titleText)
		{
			if (popupTitle != null)
			{
				popupTitle.text = titleText;
			}
			else
			{
				UnityEngine.Debug.LogWarning("Trying to set title when not available for" + Current);
			}
		}

		public void SetMessage(string messageText)
		{
			if (popupMessage != null)
			{
				popupMessage.text = messageText;
			}
			else
			{
				UnityEngine.Debug.LogWarning("Trying to set text when not available for" + Current);
			}
		}

		public void PlayHighlight()
		{
			if (popupHighlight != null)
			{
				popupHighlight.gameObject.SetActive(value: true);
				popupHighlight.Reset();
				popupHighlight.PlayForward();
			}
			else
			{
				UnityEngine.Debug.LogWarning("Trying to play highlight when not available for" + Current);
			}
		}

		public void SetButtonTitle(string buttonText)
		{
			if (okButtonTitle != null)
			{
				okButtonTitle.text = buttonText;
			}
			else
			{
				UnityEngine.Debug.LogWarning("Trying to set button title when not available for" + Current);
			}
		}

		private void DoClickAction(CActionManager.ActionType action)
		{
			if (action == CActionManager.ActionType.START && ((okButton != null && okButton.gameObject.activeInHierarchy) || (controllerClose != null && controllerClose.activeInHierarchy)))
			{
				DoClick();
			}
		}

		public void DoClick()
		{
			foreach (EventDelegate item in okButton.onClick)
			{
				item.Execute();
			}
		}

		public void RegisterClickCallbacks(EventDelegate.Callback okButtonCallback)
		{
			EventDelegate.Callback callback = null;
			callback = delegate
			{
				Current = this;
				okButtonCallback();
				ButtonType = ButtonType.Invalid;
				popupHighlight.gameObject.SetActive(value: false);
			};
			EventDelegate.Set(okButton.onClick, callback);
		}
	}
