// Extracted from Monolith
	protected struct ControlMap
	{
		public string actionName { get; private set; }

		public KeyCode keyCode { get; private set; }

		public bool isPrimary { get; private set; }

		public ControlMap(string actionName, KeyCode keyCode, bool isPrimary)
		{
			this.actionName = actionName;
			this.keyCode = keyCode;
			this.isPrimary = isPrimary;
		}
	}

	private const int MIN_HEIGHT = 600;

	private const int MIN_WIDTH = 800;

	private CSettingsOverlay settingsOverlay;

	private CConfirmOverlay confirmOverlay;

	private CConfirmOverlay controlsConfirmOverlay;

	private COptionsManager optionsManager;

	public Animator savingAnimator;

	[Header("Category")]
	public UIToggle toggleAccessability;

	public UIToggle toggleAudio;

	public UIToggle toggleControls;

	public UIToggle toggleGameplay;

	public UIToggle toggleVideo;

	public GameObject catagoryAccessability;

	public GameObject catagoryAudio;

	public GameObject catagoryControls;

	public GameObject catagoryGameplay;

	public GameObject catagoryVideo;

	private GameObject catagoryActive;

	[Header("Accessability")]
	protected int mnLangCurrent;

	public UIButton accessLangPrev;

	public UIButton accessLangNext;

	public UILabel accessLangName;

	public UIDropdownPopupList accessLanguageDropdown;

	public UIButton accessFontPrev;

	public UIButton accessFontNext;

	public UILabel accessFontName;

	public UILabelAutotranslate[] translateLabels;

	[Header("Audio")]
	public PercentageSlider audioMasterSlider;

	public PercentageSlider audioMusicSlider;

	public PercentageSlider audioSFXSlider;

	[Header("Controls")]
	public GameObject controlsActionTemplate;

	public UITable controlsActionParent;

	public UIPanel controlActionPanel;

	public UIButton controlsResetButton;

	public UIButton controlsApplyButton;

	[Header("General")]
	public OptionsSelector generalInterface;

	public OptionsSelector generalTooltip;

	public OptionsSelector generalAutopause;

	public OptionsSelector generalPopups;

	public OptionsSelector generalBackpause;

	public OptionsSelector generalPlayVideo;

	public OptionsSelector generalPityMode;

	public UIButton generalReset;

	public PercentageSlider generalMouseSensitivity;

	public PercentageSlider generalKeySensitivity;

	[Header("Video")]
	public UIDropdownPopupList videoResolutionPopup;

	public UIDropdownPopupList videoAAPopup;

	public UIDropdownPopupList videoFPSPopup;

	public OptionsSelector videoWindowed;

	public OptionsSelector videoDynamics;

	public OptionsSelector videoParticles;

	public OptionsSelector videoVSync;

	public OptionsSelector videoAnisotropic;

	public UIButton videoApplySettings;

	[Header("Language")]
	public UIButton helpTranslateButton;

	protected List<GameObject> categories = new List<GameObject>();

	[NonSerialized]
	public int mnTargetResWidth;

	[NonSerialized]
	public int mnTargetResHeight;

	protected EState meDynamics;

	protected EState meParticles;

	protected EWindowedType meTargetWindowed;

	protected EAntiAliasing meTargetAA;

	protected ETargetFPS meTargetFPS;

	protected AnisotropicFiltering meAnisotropic;

	protected EVSync meVSync;

	private bool firstAwakeMaster = true;

	private bool firstAwakeMusic = true;

	private bool firstAwakeSFX = true;

	protected int mnActions;

	protected List<ActionLabel> actions = new List<ActionLabel>();

	protected Dictionary<string, ControlMap> controlsMapped = new Dictionary<string, ControlMap>();

	private UIToggle currentToggle;

	private bool langHack;

	private bool resolutionsPopulated;

	public override void Initialise()
	{
		base.Initialise();
		optionsManager = COptionsManager.instance;
		categories.Add(catagoryAccessability);
		categories.Add(catagoryAudio);
		categories.Add(catagoryControls);
		categories.Add(catagoryGameplay);
		categories.Add(catagoryVideo);
		EventDelegate.Set(toggleAccessability.onChange, ChangeCatagory);
		EventDelegate.Set(toggleAudio.onChange, ChangeCatagory);
		EventDelegate.Set(toggleControls.onChange, ChangeCatagory);
		EventDelegate.Set(toggleGameplay.onChange, ChangeCatagory);
		EventDelegate.Set(toggleVideo.onChange, ChangeCatagory);
		int count = CActionManager.instance.mAction.Count;
		for (int i = 0; i < count; i++)
		{
			if (!CActionManager.instance.mAction[i].Contains("SC_INPUT"))
			{
				AddAction(CActionManager.instance.mAction[i], CActionManager.instance.mActionLoc[i], CActionManager.instance.ActionMap1KeyCodes()[i], CActionManager.instance.ActionMap2KeyCodes()[i]);
			}
		}
		settingsOverlay = CUIManager.instance.GetOverlay("Red_Settings_Overlay") as CSettingsOverlay;
		confirmOverlay = CUIManager.instance.GetOverlay("Red_Confirm_Overlay") as CConfirmOverlay;
		controlsConfirmOverlay = CUIManager.instance.GetOverlay("Red_Confirm_Overlay_Single") as CConfirmOverlay;
		CActionManager.instance.AddListener("SC_INPUT_TAB_LEFT", TabLeft, base.gameObject, -1);
		CActionManager.instance.AddListener("SC_INPUT_TAB_RIGHT", TabRight, base.gameObject, -1);
		langHack = false;
		helpTranslateButton.gameObject.SetActive(value: false);
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			SetCatagory(catagoryGameplay);
			toggleGameplay.value = true;
			mnLangCurrent = CLocalisationManager.GetCurrentLanguageID();
			audioMasterSlider.SetValue(CSoundManager.instance.MasterVolume);
			audioMusicSlider.SetValue(CSoundManager.instance.MusicVolumeBase);
			audioSFXSlider.SetValue(CSoundManager.instance.SFXVolumeBase);
			generalMouseSensitivity.SetValue(COptionsManager.instance.mouseSensivity);
			generalKeySensitivity.SetValue(COptionsManager.instance.keySensivity);
			generalInterface.SetByName(optionsManager.InterfaceType.ToString());
			generalTooltip.SetByName(optionsManager.Tooltips.ToString());
			generalBackpause.Set(optionsManager.mbBackPause ? 1 : 0);
			generalBackpause.gameObject.SetActive(!CGameManager.IsMultiplayerGame);
			generalAutopause.Set(optionsManager.mbAutoPause ? 1 : 0);
			generalPopups.Set(optionsManager.mbExtraPopups ? 1 : 0);
			generalPlayVideo.SetByName(optionsManager.videoSettings.playVideo.ToString());
			if ((bool)generalPityMode)
			{
				generalPityMode.Set(optionsManager.mbPityMode ? 1 : 0);
			}
			if (CGameManager.gameType == IGame.GameType.Tutorial)
			{
				generalInterface.Set(1);
				generalInterface.gameObject.SetActive(value: false);
				generalAutopause.Set(0);
				generalAutopause.gameObject.SetActive(value: false);
				generalPopups.Set(1);
				generalPopups.gameObject.SetActive(value: false);
				generalBackpause.Set(0);
				generalBackpause.gameObject.SetActive(value: false);
				generalPlayVideo.gameObject.SetActive(value: false);
				if ((bool)generalPityMode)
				{
					generalPityMode.Set(0);
					generalPityMode.gameObject.SetActive(value: false);
				}
			}
			else
			{
				savingAnimator.ResetTrigger("Show");
			}
			videoDynamics.SetByName(optionsManager.ShowDynamics.ToString());
			videoParticles.SetByName(optionsManager.ShowParticles.ToString());
			videoWindowed.SetByName(optionsManager.videoSettings.windowMode.ToString());
			videoAnisotropic.SetByName(optionsManager.videoSettings.anisotropicFiltering.ToString());
			videoVSync.SetByName(optionsManager.videoSettings.vSync.ToString());
			mnTargetResWidth = optionsManager.videoSettings.windowWidth;
			mnTargetResHeight = optionsManager.videoSettings.windowHeight;
			meTargetWindowed = optionsManager.videoSettings.windowMode;
			meTargetAA = optionsManager.videoSettings.msaaLevel;
			meDynamics = optionsManager.ShowDynamics;
			meParticles = optionsManager.ShowParticles;
			meTargetFPS = optionsManager.videoSettings.targetFps;
			meAnisotropic = optionsManager.videoSettings.anisotropicFiltering;
			UnityEngine.Debug.Log("Set Active: local: " + meTargetFPS.ToString() + " options " + optionsManager.videoSettings.targetFps);
			StartCoroutine(PopulateResolutionDropdown());
			StartCoroutine(AddEventListeners());
			SetControlsText();
			ClearLocalControlMaps();
			return;
		}
		RemoveEventListeners();
		if (CGameManager.gameType == IGame.GameType.Tutorial)
		{
			generalInterface.SetByName(optionsManager.InterfaceType.ToString());
			generalInterface.gameObject.SetActive(value: true);
			generalAutopause.Set(optionsManager.mbAutoPause ? 1 : 0);
			generalAutopause.gameObject.SetActive(value: true);
			generalPopups.Set(optionsManager.mbExtraPopups ? 1 : 0);
			generalPopups.gameObject.SetActive(value: true);
			generalBackpause.Set(optionsManager.mbBackPause ? 1 : 0);
			generalBackpause.gameObject.SetActive(value: true);
			generalPlayVideo.gameObject.SetActive(value: true);
			if ((bool)generalPityMode)
			{
				generalPityMode.Set(optionsManager.mbPityMode ? 1 : 0);
				generalPityMode.gameObject.SetActive(value: true);
			}
		}
	}

	protected IEnumerator AddEventListeners()
	{
		yield return null;
		EventDelegate.Set(accessLanguageDropdown.onSelect, LanguageChange);
		EventDelegate.Set(audioMasterSlider.slider.onChange, ChangeMasterVolume);
		EventDelegate.Set(audioMusicSlider.slider.onChange, ChangeMusicVolume);
		EventDelegate.Set(audioSFXSlider.slider.onChange, ChangeSFXVolume);
		generalInterface.AddCallbackDelegate(ChangeInterface);
		generalTooltip.AddCallbackDelegate(ChangeTooltip);
		generalAutopause.AddCallbackDelegate(ChangeAutopause);
		generalPopups.AddCallbackDelegate(ChangePopups);
		generalBackpause.AddCallbackDelegate(ChangeBackPause);
		generalPlayVideo.AddCallbackDelegate(ChangeVideoPlayback);
		EventDelegate.Set(generalMouseSensitivity.slider.onChange, ChangeMouseSensitivity);
		EventDelegate.Set(generalKeySensitivity.slider.onChange, ChangeKeySensitivity);
		EventDelegate.Set(generalReset.onClick, ResetGameProgessPopup);
		if ((bool)generalPityMode)
		{
			generalPityMode.AddCallbackDelegate(ChangePityMode);
		}
		videoWindowed.AddCallbackDelegate(ChangeWindowed);
		videoDynamics.AddCallbackDelegate(ChangeDynamics);
		videoParticles.AddCallbackDelegate(ChangeParticles);
		videoAnisotropic.AddCallbackDelegate(ChangeAnisotropic);
		videoVSync.AddCallbackDelegate(ChangeVSync);
		EventDelegate.Set(videoResolutionPopup.onSelect, ChangeResolution);
		EventDelegate.Set(videoAAPopup.onSelect, ChangeAA);
		EventDelegate.Set(videoFPSPopup.onSelect, ChangeTargetFPS);
		EventDelegate.Set(videoApplySettings.onClick, ApplyVideo);
		EventDelegate.Set(helpTranslateButton.onClick, TranslatePopup);
		if ((bool)controlsResetButton)
		{
			EventDelegate.Set(controlsResetButton.onClick, ResetControlsPopup);
			EventDelegate.Set(controlsApplyButton.onClick, ApplyControls);
		}
	}

	protected void RemoveEventListeners()
	{
		EventDelegate.Remove(accessLanguageDropdown.onSelect, LanguageChange);
		EventDelegate.Remove(audioMasterSlider.slider.onChange, ChangeMasterVolume);
		EventDelegate.Remove(audioMusicSlider.slider.onChange, ChangeMusicVolume);
		EventDelegate.Remove(audioSFXSlider.slider.onChange, ChangeSFXVolume);
		generalInterface.RemoveCallbackDelegate();
		generalTooltip.RemoveCallbackDelegate();
		generalAutopause.RemoveCallbackDelegate();
		generalPopups.RemoveCallbackDelegate();
		generalBackpause.RemoveCallbackDelegate();
		generalPlayVideo.RemoveCallbackDelegate();
		EventDelegate.Remove(generalMouseSensitivity.slider.onChange, ChangeMouseSensitivity);
		EventDelegate.Remove(generalKeySensitivity.slider.onChange, ChangeKeySensitivity);
		EventDelegate.Remove(generalReset.onClick, ResetGameProgessPopup);
		videoWindowed.RemoveCallbackDelegate();
		videoDynamics.RemoveCallbackDelegate();
		videoParticles.RemoveCallbackDelegate();
		videoAnisotropic.RemoveCallbackDelegate();
		videoVSync.RemoveCallbackDelegate();
		EventDelegate.Remove(videoResolutionPopup.onSelect, ChangeResolution);
		EventDelegate.Remove(videoAAPopup.onSelect, ChangeAA);
		EventDelegate.Remove(videoFPSPopup.onSelect, ChangeTargetFPS);
		EventDelegate.Remove(videoApplySettings.onClick, ApplyVideo);
		EventDelegate.Remove(helpTranslateButton.onClick, TranslatePopup);
		if ((bool)controlsResetButton)
		{
			EventDelegate.Remove(controlsResetButton.onClick, ResetControlsPopup);
			EventDelegate.Remove(controlsApplyButton.onClick, ApplyControls);
		}
	}

	protected override void Back()
	{
		if (controlsMapped.Count > 0)
		{
			ApplyControlsPopup(ApplyControlsBack, CancelControlsBack);
			return;
		}
		optionsManager.SavePrefs();
		IGameScreen screen = CUIManager.instance.GetScreen("MainMenuScreen");
		screen.enabled = false;
		base.Back();
	}

	public void SetCatagory(GameObject catagory)
	{
		if (catagory == null || catagoryActive == catagory)
		{
			return;
		}
		for (int i = 0; i < categories.Count; i++)
		{
			if (categories[i] != catagory)
			{
				catagoryActive = catagory;
				categories[i].SetActive(value: false);
			}
		}
		catagory.SetActive(value: true);
	}

	private void TabLeft(CActionManager.ActionType actionType)
	{
		if (actionType == CActionManager.ActionType.START)
		{
			if (toggleGameplay.value)
			{
				toggleGameplay.value = false;
				toggleAccessability.value = true;
				UIToggle.current = toggleAccessability;
			}
			else if (toggleAudio.value)
			{
				toggleAudio.value = false;
				toggleGameplay.value = true;
				UIToggle.current = toggleGameplay;
			}
			else if (toggleVideo.value)
			{
				toggleVideo.value = false;
				toggleAudio.value = true;
				UIToggle.current = toggleAudio;
			}
			else if (toggleControls.value)
			{
				toggleControls.value = false;
				toggleVideo.value = true;
				UIToggle.current = toggleVideo;
			}
			else if (toggleAccessability.value)
			{
				toggleAccessability.value = false;
				toggleControls.value = true;
				UIToggle.current = toggleControls;
			}
			ChangeCatagory();
		}
	}

	private void TabRight(CActionManager.ActionType actionType)
	{
		if (actionType == CActionManager.ActionType.START)
		{
			if (toggleGameplay.value)
			{
				toggleGameplay.value = false;
				toggleAudio.value = true;
				UIToggle.current = toggleAudio;
			}
			else if (toggleAudio.value)
			{
				toggleAudio.value = false;
				toggleVideo.value = true;
				UIToggle.current = toggleVideo;
			}
			else if (toggleVideo.value)
			{
				toggleVideo.value = false;
				toggleControls.value = true;
				UIToggle.current = toggleControls;
			}
			else if (toggleControls.value)
			{
				toggleControls.value = false;
				toggleAccessability.value = true;
				UIToggle.current = toggleAccessability;
			}
			else if (toggleAccessability.value)
			{
				toggleAccessability.value = false;
				toggleGameplay.value = true;
				UIToggle.current = toggleGameplay;
			}
			ChangeCatagory();
		}
	}

	protected void ChangeCatagory()
	{
		currentToggle = null;
		if (controlsMapped.Count > 0)
		{
			currentToggle = UIToggle.current;
			ApplyControlsPopup(ApplyControlsCategory, CancelControlsCategory);
			return;
		}
		CActionManager.instance.RemoveListener("INPUT_EXIT", Back, base.gameObject);
		CActionManager.instance.AddListener("INPUT_EXIT", Back, base.gameObject, 1);
		if (UIToggle.current.value)
		{
			switch (UIToggle.current.name)
			{
			case "Toggle_Options_Accessability":
				SetCatagory(catagoryAccessability);
				break;
			case "Toggle_Options_Audio":
				SetCatagory(catagoryAudio);
				break;
			case "Toggle_Options_Controls":
				SetCatagory(catagoryControls);
				controlsActionParent.Reposition();
				SetControlsText();
				CActionManager.instance.RemoveListener("INPUT_EXIT", Back, base.gameObject);
				break;
			case "Toggle_Options_Gameplay":
				SetCatagory(catagoryGameplay);
				break;
			case "Toggle_Options_Video":
				SetCatagory(catagoryVideo);
				break;
			}
		}
	}

	protected void LanguageChange()
	{
		string text = (CLocalisationManager.ActiveLanguage = UIDropdownPopupList.current.value);
		for (int i = 0; i < translateLabels.Length; i++)
		{
			translateLabels[i].AutoTranslate();
		}
	}

	protected void ChangeMasterVolume()
	{
		float value = UISlider.current.value;
		CSoundManager.instance.SetVolumeMaster(value);
		audioMasterSlider.SetValue(value);
	}

	protected void ChangeMusicVolume()
	{
		float value = UISlider.current.value;
		CSoundManager.instance.SetVolumeMusic(value);
		audioMusicSlider.SetValue(value);
	}

	protected void ChangeSFXVolume()
	{
		float value = UISlider.current.value;
		CSoundManager.instance.SetVolumeSFX(value);
		audioSFXSlider.SetValue(value);
	}

	protected void AddAction(string actionName, string actionLoc, KeyCode keyCode1, KeyCode keyCode2)
	{
		mnActions++;
		ActionLabel component = NGUITools.AddChild(controlsActionParent.gameObject, controlsActionTemplate).GetComponent<ActionLabel>();
		component.name = mnActions + "_" + actionName;
		component.transform.localScale = Vector3.one;
		component.SetText(actionLoc, CLocalisationManager.GetTextFromKeyCode(keyCode1), CLocalisationManager.GetTextFromKeyCode(keyCode2));
		for (int i = 0; i < component.cursorAnchors.Length; i++)
		{
			component.cursorAnchors[i].panel = controlActionPanel;
		}
		component.onUpdate = TryChangeControl;
		CControllerCursorAnchor[] componentsInChildren = component.GetComponentsInChildren<CControllerCursorAnchor>();
		for (int j = 0; j < componentsInChildren.Length; j++)
		{
			componentsInChildren[j].panel = controlsActionParent.mPanel;
		}
		actions.Add(component);
	}

	protected void SetControlsText()
	{
		for (int i = 0; i < actions.Count; i++)
		{
			actions[i].SetText(CActionManager.instance.mActionLoc[i], CLocalisationManager.GetTextFromKeyCode(CActionManager.instance.ActionMap1KeyCodes()[i]), CLocalisationManager.GetTextFromKeyCode(CActionManager.instance.ActionMap2KeyCodes()[i]));
		}
	}

	protected void TryChangeControl(ActionLabel actionObject, KeyCode keyCode, bool isPrimary)
	{
		string textFromKeyCode = CLocalisationManager.GetTextFromKeyCode(keyCode);
		int index = actions.FindIndex((ActionLabel x) => x == actionObject);
		CActionManager.Context context = CActionManager.instance.mActionContext[index];
		List<int> action1Indexes = FindMatchingActions(CompareCurrentControls(CActionManager.instance.ActionMap1KeyCodes(), isPrimary: true), keyCode, context);
		List<int> action2Indexes = FindMatchingActions(CompareCurrentControls(CActionManager.instance.ActionMap2KeyCodes(), isPrimary: false), keyCode, context);
		bool flag = false;
		int currentBinding = -1;
		string empty = string.Empty;
		string value = string.Empty;
		if (action1Indexes.Count > 0)
		{
			flag = true;
			currentBinding = 0;
			value = CLocalisationManager.GetText(CActionManager.instance.mActionLoc[action1Indexes[0]]) + " " + CLocalisationManager.GetText("FE_Options_Controls_Primary");
		}
		else if (action2Indexes.Count > 0)
		{
			flag = true;
			currentBinding = 1;
			value = CLocalisationManager.GetText(CActionManager.instance.mActionLoc[action2Indexes[0]]) + " " + CLocalisationManager.GetText("FE_Options_Controls_Alternate");
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("keycode", textFromKeyCode);
		dictionary.Add("mapping", value);
		Dictionary<string, string> variables = dictionary;
		if (flag)
		{
			confirmOverlay.ShowLocalised("FE_Options_Controls_Assist_Title", "FE_Options_Controls_Assist_Body", "OK", "MP_Cancel", delegate
			{
				ActionLabel actionObject2 = null;
				bool isPrimary2 = true;
				if (currentBinding == 0)
				{
					actionObject2 = actions[action1Indexes[0]];
					isPrimary2 = true;
				}
				else if (currentBinding == 1)
				{
					actionObject2 = actions[action2Indexes[0]];
					isPrimary2 = false;
				}
				DoChangeControl(actionObject2, KeyCode.None, isPrimary2);
				DoChangeControl(actionObject, keyCode, isPrimary);
			}, null, null, variables, isEscapeable: false);
		}
		else
		{
			DoChangeControl(actionObject, keyCode, isPrimary);
		}
	}

	private void DoChangeControl(ActionLabel actionObject, KeyCode keyCode, bool isPrimary)
	{
		if (!(actionObject == null))
		{
			string textFromKeyCode = CLocalisationManager.GetTextFromKeyCode(keyCode);
			int index = actions.FindIndex((ActionLabel x) => x == actionObject);
			if (isPrimary)
			{
				actionObject.primaryInput.value = textFromKeyCode;
				actionObject.actionPrimary.SetInitialText(textFromKeyCode, useLocalisation: false);
			}
			else
			{
				actionObject.alternateInput.value = textFromKeyCode;
				actionObject.actionAlternate.SetInitialText(textFromKeyCode, useLocalisation: false);
			}
			string actionName = CActionManager.instance.mAction[index];
			AddLocalControlMap(actionName, new ControlMap(actionName, keyCode, isPrimary));
			actionObject.primaryInput.isSelected = false;
			actionObject.alternateInput.isSelected = false;
		}
	}

	private List<KeyCode> CompareCurrentControls(List<KeyCode> actions, bool isPrimary)
	{
		for (int i = 0; i < actions.Count; i++)
		{
			if (controlsMapped.TryGetValue(CActionManager.instance.mAction[i], out var value) && value.isPrimary == isPrimary)
			{
				actions[i] = value.keyCode;
			}
		}
		return actions;
	}

	private List<int> FindMatchingActions(List<KeyCode> actions, KeyCode keyCode, CActionManager.Context context)
	{
		List<int> list = new List<int>();
		if (keyCode == KeyCode.None)
		{
			return list;
		}
		for (int i = 0; i < actions.Count; i++)
		{
			if (actions[i] == keyCode)
			{
				CActionManager.Context context2 = CActionManager.instance.mActionContext[i];
				if (context2 == CActionManager.Context.Global || context2 == context)
				{
					list.Add(i);
				}
			}
		}
		return list;
	}

	private void AddLocalControlMap(string actionName, ControlMap controlMap)
	{
		if ((bool)controlsApplyButton)
		{
			controlsApplyButton.isEnabled = true;
			UILabel[] componentsInChildren = controlsApplyButton.GetComponentsInChildren<UILabel>(includeInactive: true);
			UILabel[] array = componentsInChildren;
			foreach (UILabel uILabel in array)
			{
				uILabel.alpha = 1f;
			}
		}
		controlsMapped[actionName] = controlMap;
	}

	private void ClearLocalControlMaps()
	{
		if ((bool)controlsApplyButton)
		{
			controlsApplyButton.isEnabled = false;
			UILabel[] componentsInChildren = controlsApplyButton.GetComponentsInChildren<UILabel>(includeInactive: true);
			UILabel[] array = componentsInChildren;
			foreach (UILabel uILabel in array)
			{
				uILabel.alpha = 0.5f;
			}
		}
		controlsMapped.Clear();
	}

	private void ApplyControlsPopup(CConfirmOverlay.PressDelegate pressAAction, CConfirmOverlay.PressDelegate pressBAction)
	{
		confirmOverlay.ShowLocalised("FE_Options_Controls_Apply_Title", "FE_Options_Controls_Apply_Text", "OK", "MP_Cancel", pressAAction, pressBAction);
	}

	private void CancelControlsBack()
	{
		ClearLocalControlMaps();
		Back();
	}

	private void CancelControlsCategory()
	{
		UIToggle.current = currentToggle;
		ClearLocalControlMaps();
		ChangeCatagory();
	}

	private void ApplyControlsBack()
	{
		ApplyControls();
		Back();
	}

	private void ApplyControlsCategory()
	{
		UIToggle.current = currentToggle;
		ApplyControls();
		ChangeCatagory();
	}

	private void ApplyControls()
	{
		foreach (KeyValuePair<string, ControlMap> item in controlsMapped)
		{
			ControlMap value = item.Value;
			CActionManager.instance.ActionReplace(value.actionName, value.keyCode, value.isPrimary);
			UnityEngine.Debug.Log("Replace: " + value.actionName + " " + CLocalisationManager.GetTextFromKeyCode(value.keyCode) + " " + value.isPrimary);
		}
		ClearLocalControlMaps();
	}

	private void ResetControlsPopup()
	{
		confirmOverlay.ShowLocalised("FE_Options_Controls_Reset_Title", "FE_Options_Controls_Reset_Text", "FE_Reset_Controls_Button_Warning", "MP_Cancel", ResetControls);
	}

	private void ResetControls()
	{
		CActionManager.instance.ResetToDefaultActions();
		for (int i = 0; i < actions.Count; i++)
		{
			actions[i].SetText(CActionManager.instance.mActionLoc[i], CLocalisationManager.GetTextFromKeyCode(CActionManager.instance.mActions1[i]), CLocalisationManager.GetTextFromKeyCode(CActionManager.instance.mActions2[i]));
		}
		ClearLocalControlMaps();
	}

	protected void ChangeInterface(bool isNext)
	{
		COptionsManager.instance.InterfaceType = (EInterfaceType)(int)Enum.Parse(typeof(EInterfaceType), generalInterface.Move(isNext));
		savingAnimator.SetTrigger("Show");
	}

	protected void ChangeTooltip(bool isNext)
	{
		COptionsManager.instance.Tooltips = (EState)(int)Enum.Parse(typeof(EState), generalTooltip.Move(isNext));
		savingAnimator.SetTrigger("Show");
	}

	protected void ChangeAutopause(bool isNext)
	{
		COptionsManager.instance.AutoPause = (EState)(int)Enum.Parse(typeof(EState), generalAutopause.Move(isNext));
		savingAnimator.SetTrigger("Show");
	}

	protected void ChangeBackPause(bool isNext)
	{
		COptionsManager.instance.BackgroundPause = (EState)(int)Enum.Parse(typeof(EState), generalBackpause.Move(isNext));
		Application.runInBackground = !COptionsManager.instance.mbBackPause || CGameManager.IsMultiplayerGame;
		PlayerPrefs.SetInt("isRunInBG", (!COptionsManager.instance.mbBackPause) ? 1 : 0);
		savingAnimator.SetTrigger("Show");
	}

	protected void ChangeVideoPlayback(bool isNext)
	{
		COptionsManager.instance.videoSettings.playVideo = (EState)(int)Enum.Parse(typeof(EState), generalPlayVideo.Move(isNext));
		savingAnimator.SetTrigger("Show");
	}

	protected void ChangePopups(bool isNext)
	{
		COptionsManager.instance.ExtraPopups = (EState)(int)Enum.Parse(typeof(EState), generalPopups.Move(isNext));
		savingAnimator.SetTrigger("Show");
	}

	protected void ChangeMouseSensitivity()
	{
		float value = UISlider.current.value;
		COptionsManager.instance.mouseSensivity = value;
		generalMouseSensitivity.SetValue(value);
		savingAnimator.SetTrigger("Show");
	}

	protected void ChangeKeySensitivity()
	{
		float value = UISlider.current.value;
		COptionsManager.instance.keySensivity = value;
		generalKeySensitivity.SetValue(value);
		savingAnimator.SetTrigger("Show");
	}

	protected void ChangePityMode(bool isNext)
	{
		COptionsManager.instance.PityMode = (EState)(int)Enum.Parse(typeof(EState), generalPityMode.Move(isNext));
		savingAnimator.SetTrigger("Show");
	}

	protected void ChangeDynamics(bool isNext)
	{
		meDynamics = (EState)(int)Enum.Parse(typeof(EState), videoDynamics.Move(isNext));
	}

	protected void ChangeParticles(bool isNext)
	{
		meParticles = (EState)(int)Enum.Parse(typeof(EState), videoParticles.Move(isNext));
	}

	protected void ChangeVSync(bool isNext)
	{
		meVSync = (EVSync)(int)Enum.Parse(typeof(EVSync), videoVSync.Move(isNext));
	}

	protected void ChangeAnisotropic(bool isNext)
	{
		meAnisotropic = (AnisotropicFiltering)(int)Enum.Parse(typeof(AnisotropicFiltering), videoAnisotropic.Move(isNext));
	}

	protected void ChangeWindowed(bool isNext)
	{
		meTargetWindowed = (EWindowedType)(int)Enum.Parse(typeof(EWindowedType), videoWindowed.Move(isNext));
	}

	protected void ChangeAA()
	{
		if (UIDropdownPopupList.current.value == "None")
		{
			meTargetAA = (EAntiAliasing)(int)Enum.Parse(typeof(EAntiAliasing), EAntiAliasing.AA_0.ToString());
		}
		else
		{
			meTargetAA = (EAntiAliasing)(int)Enum.Parse(typeof(EAntiAliasing), UIDropdownPopupList.current.value);
		}
	}

	protected void ChangeResolution()
	{
		string value = UIDropdownPopupList.current.value;
		value = value.Trim();
		GetResolution(value);
	}

	protected void ChangeTargetFPS()
	{
		string value = UIDropdownPopupList.current.value;
		meTargetFPS = (ETargetFPS)(int)Enum.Parse(typeof(ETargetFPS), value);
	}

	protected bool GetResolution(string resolutionString)
	{
		string[] array = resolutionString.Split('x');
		if (array.Length == 2 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2) && (result != optionsManager.videoSettings.windowWidth || result2 != optionsManager.videoSettings.windowHeight))
		{
			mnTargetResWidth = result;
			mnTargetResHeight = result2;
			return true;
		}
		mnTargetResWidth = optionsManager.videoSettings.windowWidth;
		mnTargetResHeight = optionsManager.videoSettings.windowHeight;
		return false;
	}

	private void ApplyVideo()
	{
		StartCoroutine(DoApplyVideo());
	}

	private IEnumerator DoApplyVideo()
	{
		CInterfaceManager.instance.BufferRenderTextures();
		savingAnimator.SetTrigger("Show");
		yield return null;
		mnTargetResWidth = Mathf.Max(mnTargetResWidth, 800);
		mnTargetResHeight = Mathf.Max(mnTargetResHeight, 600);
		UnityEngine.Debug.Log("Setting screen resolution for vid: " + mnTargetResWidth + "x" + mnTargetResHeight);
		Screen.SetResolution(mnTargetResWidth, mnTargetResHeight, meTargetWindowed == EWindowedType.Fullscreen);
		QualitySettings.antiAliasing = (int)meTargetAA;
		Application.targetFrameRate = (int)meTargetFPS;
		QualitySettings.vSyncCount = (int)meVSync;
		QualitySettings.anisotropicFiltering = meAnisotropic;
		settingsOverlay.SetButtonText(CLocalisationManager.GetText("FE_Options_Screen_Resolution_Accept"), CLocalisationManager.GetText("FE_Options_Screen_Resolution_Revert"));
		settingsOverlay.SetText(CLocalisationManager.GetText("FE_Options_Screen_Resolution_Title"), CLocalisationManager.GetText("FE_Options_Screen_Resolution_Message"));
		settingsOverlay.ACallback = ConfirmApply;
		settingsOverlay.BCallback = CancelApply;
		settingsOverlay.TCallback = CancelApply;
		settingsOverlay.ResetCountdown(10f);
		CUIManager.instance.ShowOverlay(settingsOverlay, -1f);
		yield return null;
		CInterfaceManager.instance.RestoreRenderTextures();
	}

	private void CancelApply()
	{
		StartCoroutine(DoCancelApply());
	}

	private IEnumerator DoCancelApply()
	{
		CInterfaceManager.instance.BufferRenderTextures();
		yield return null;
		mnTargetResWidth = optionsManager.videoSettings.windowWidth;
		mnTargetResHeight = optionsManager.videoSettings.windowHeight;
		meTargetWindowed = optionsManager.videoSettings.windowMode;
		meTargetAA = optionsManager.videoSettings.msaaLevel;
		meDynamics = optionsManager.ShowDynamics;
		meParticles = optionsManager.ShowParticles;
		meVSync = optionsManager.videoSettings.vSync;
		meTargetFPS = optionsManager.videoSettings.targetFps;
		meAnisotropic = optionsManager.videoSettings.anisotropicFiltering;
		videoResolutionPopup.SetByValue(mnTargetResWidth + "x" + mnTargetResHeight);
		videoAAPopup.SetByValue(meTargetAA.ToString());
		videoFPSPopup.SetByValue(meTargetFPS.ToString());
		videoDynamics.SetByName(meDynamics.ToString());
		videoParticles.SetByName(meParticles.ToString());
		videoWindowed.SetByName(meTargetWindowed.ToString());
		videoAnisotropic.SetByName(meAnisotropic.ToString());
		videoVSync.SetByName(meVSync.ToString());
		mnTargetResWidth = Mathf.Max(mnTargetResWidth, 800);
		mnTargetResHeight = Mathf.Max(mnTargetResHeight, 600);
		UnityEngine.Debug.Log("Setting screen resolution: " + mnTargetResWidth + "x" + mnTargetResHeight);
		Screen.SetResolution(mnTargetResWidth, mnTargetResHeight, meTargetWindowed == EWindowedType.Fullscreen);
		QualitySettings.antiAliasing = (int)meTargetAA;
		QualitySettings.vSyncCount = (int)meVSync;
		Application.targetFrameRate = (int)meTargetFPS;
		QualitySettings.anisotropicFiltering = meAnisotropic;
		optionsManager.SetDynamics(meDynamics == EState.On);
		optionsManager.SetParticles(meParticles == EState.On);
		yield return null;
		CInterfaceManager.instance.RestoreRenderTextures();
	}

	private void ConfirmApply()
	{
		optionsManager.videoSettings.windowWidth = mnTargetResWidth;
		optionsManager.videoSettings.windowHeight = mnTargetResHeight;
		optionsManager.videoSettings.windowMode = meTargetWindowed;
		optionsManager.videoSettings.msaaLevel = meTargetAA;
		optionsManager.ShowDynamics = meDynamics;
		optionsManager.ShowParticles = meParticles;
		optionsManager.videoSettings.targetFps = meTargetFPS;
		optionsManager.videoSettings.anisotropicFiltering = meAnisotropic;
		optionsManager.videoSettings.vSync = meVSync;
		optionsManager.videoSettings.targetFps = meTargetFPS;
		optionsManager.SavePrefs();
	}

	public IEnumerator PopulateResolutionDropdown(bool force = false)
	{
		yield return null;
		if (resolutionsPopulated && !force)
		{
			yield break;
		}
		videoAAPopup.CreateNameListFromEnum<EAntiAliasing>("FE_Options_");
		videoAAPopup.SetByValue(optionsManager.videoSettings.msaaLevel.ToString());
		videoFPSPopup.CreateValueListFromEnum<ETargetFPS, int>();
		videoFPSPopup.SetByValue(optionsManager.videoSettings.targetFps.ToString());
		List<string> names = new List<string>();
		List<string> values = new List<string>();
		for (int j = 0; j < CLocalisationManager.GetLanguageNum(); j++)
		{
			string val = CLocalisationManager.GetLanguageName(j);
			values.Add(val);
			names.Add(CLocalisationManager.GetLanguageNameLocalised(val));
		}
		accessLanguageDropdown.AddListElements(null, names, values);
		accessLanguageDropdown.SetByValue(CLocalisationManager.ActiveLanguage);
		Dictionary<string, List<string>> resolutionMap = new Dictionary<string, List<string>>();
		for (int i = 0; i < Screen.resolutions.Length; i++)
		{
			if (Screen.resolutions[i].height >= 600 && Screen.resolutions[i].width >= 800)
			{
				int resId = (int)(100f * (float)Screen.resolutions[i].width / (float)Screen.resolutions[i].height);
				string resText = Screen.resolutions[i].width + "x" + Screen.resolutions[i].height;
				string resName = ((resId >= 175 && resId < 180) ? "16:9" : ((resId >= 158 && resId < 162) ? "16:10" : ((resId >= 131 && resId < 135) ? "4:3" : ((resId < 122 || resId >= 128) ? "Other" : "5:4"))));
				if (!resolutionMap.ContainsKey(resName))
				{
					resolutionMap[resName] = new List<string>();
				}
				resolutionMap[resName].Add(resText);
			}
		}
		foreach (KeyValuePair<string, List<string>> pair in resolutionMap)
		{
			videoResolutionPopup.AddListElements(pair.Key, pair.Value);
		}
		videoResolutionPopup.SetByValue(mnTargetResWidth + "x" + mnTargetResHeight);
		videoResolutionPopup.titleLabel.text = mnTargetResWidth + "x" + mnTargetResHeight;
		videoResolutionPopup.Reposition();
		resolutionsPopulated = true;
		langHack = true;
	}

	private void TranslatePopup()
	{
		confirmOverlay.ShowLocalised("FE_Options_Translations_Assist_Title", "FE_Options_Translations_Assist_Text", "FE_Options_Translations_Assist_Translate_Yes_Button", "FE_Options_Translations_Assist_Translate_No_Button", ShowTranslateWebsite);
	}

	private void ShowTranslateWebsite()
	{
		Application.OpenURL("http://l.ndemiccreations.com/?http://translation.ndemiccreations.com/");
	}

	private void ResetGameProgessPopup()
	{
		confirmOverlay.ShowLocalised("FE_Options_Reset_Progress_Title", "FE_Confirm_Progress_Reset", "OK", "MP_Cancel", DoResetGameProgess);
	}

	private void DoResetGameProgess()
	{
		CPlayerInfoSteam.ClearAllSteamStats();
		COptionsManager.instance.ResetPityMode();
	}
}
