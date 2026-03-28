// Extracted from Monolith
	public struct ActionSetScreenAssignment
	{
		public ESteamControllerActionSet actionSet;

		public IGameScreen[] screens;
	}

	public static CSteamControllerManager instance;

	public Camera uiCamera;

	public Camera bubbleCamera;

	public UITexture fakeCursor;

	[Header("Action Sets")]
	public ActionSetScreenAssignment[] actionSetScreenAssignments;

	public ESteamControllerActionSet defaultActionSet;

	[Range(0f, 90f)]
	[Header("UI Navigation")]
	public float navDirScanAngle = 45f;

	[Range(0f, 0.1f)]
	public float navSmoothing;

	public int navNewScreenAutoSnapFrames = 2;

	public float navHoldDelay = 0.45f;

	public float navHoldSkipTime = 0.08f;

	[Range(0.4f, 2.5f)]
	[Header("Scrolling")]
	public float swipeScrollSensitivity = 1f;

	[Range(0.4f, 2.5f)]
	public float joystickScrollSensitivity = 1f;

	public bool allowHorizontalScroll = true;

	[Header("Bubble Snapping")]
	public float bsMoveThreshold = 23.15f;

	public int bsSamplesForDirAvg = 9;

	[Range(0f, 45f)]
	public float bsDirScanAngle = 26.6f;

	[Range(0f, 0.1f)]
	public float bsSmoothing = 0.0232f;

	[Range(0f, 150f)]
	public int bsBreakoutPixels = 22;

	[Range(0.01f, 5f)]
	public float bsHoldThreshold = 0.296f;

	[Header("Joystick Cursor")]
	public float joystickCursorSensitivity = 18.7f;

	public AnimationCurve joystickCursorCurve;

	[Tooltip("Show currrent action set and state of all inputs being read from the controller.")]
	[Header("Debug")]
	public bool debugInput;

	public bool debugTuning;

	[Tooltip("Simulate the controller cursor using keys Y G H J.")]
	public bool debugCursorWithKeys;

	[Tooltip("Simulate controller Up Down Left Right actions using keys F C V B.")]
	public bool debugUDLRWithKeys;

	[Tooltip("Shows a debug overlay in the build containing text input logs.")]
	public bool debugTextInput;

	public bool debugFakeCursor;

	private ControllerHandle_t[] controllerHandles = new ControllerHandle_t[16];

	private Dictionary<ESteamControllerActionSet, ControllerActionSetHandle_t> actionSetHandles = new Dictionary<ESteamControllerActionSet, ControllerActionSetHandle_t>();

	private Dictionary<ESteamControllerDigitalAction, ControllerDigitalActionHandle_t> digitalActionHandles = new Dictionary<ESteamControllerDigitalAction, ControllerDigitalActionHandle_t>();

	private Dictionary<ESteamControllerAnalogAction, ControllerAnalogActionHandle_t> analogActionHandles = new Dictionary<ESteamControllerAnalogAction, ControllerAnalogActionHandle_t>();

	private Dictionary<ESteamControllerDigitalAction, ControllerDigitalActionData_t> digitalActionData = new Dictionary<ESteamControllerDigitalAction, ControllerDigitalActionData_t>();

	private Dictionary<ESteamControllerDigitalAction, ControllerDigitalActionData_t> digitalActionDataPrevious = new Dictionary<ESteamControllerDigitalAction, ControllerDigitalActionData_t>();

	private Dictionary<ESteamControllerAnalogAction, ControllerAnalogActionData_t> analogActionData = new Dictionary<ESteamControllerAnalogAction, ControllerAnalogActionData_t>();

	[NonSerialized]
	public HashSet<CControllerCursorAnchor> cursorAnchors = new HashSet<CControllerCursorAnchor>();

	private ESteamControllerAnalogAction currentSwipeCursorAction;

	private ESteamControllerAnalogAction currentJoystickCursorAction;

	private ESteamControllerAnalogAction currentSwipeScrollAction;

	private ESteamControllerAnalogAction currentJoystickScrollAction;

	private ESteamControllerDigitalAction currentUpAction;

	private ESteamControllerDigitalAction currentDownAction;

	private ESteamControllerDigitalAction currentLeftAction;

	private ESteamControllerDigitalAction currentRightAction;

	private Camera currentCamera;

	private Callback<GamepadTextInputDismissed_t> gamepadTextInputDismissedCallback;

	private bool initialized;

	private ControllerHandle_t activeControllerHandle;

	private float controllerButtonTimeStamp;

	private int lastDigitalActionCall = -1;

	private int lastAnalogActionCall = -1;

	private Queue<Vector2> scrollBuffer = new Queue<Vector2>();

	private EControllerActionOrigin[] actionOrigins = new EControllerActionOrigin[8];

	public Dictionary<EControllerActionOrigin, string> actionOriginGlyphLookup = new Dictionary<EControllerActionOrigin, string>
	{
		{
			EControllerActionOrigin.k_EControllerActionOrigin_None,
			string.Empty
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_A,
			"button_a"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_B,
			"button_b"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_X,
			"button_x"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_Y,
			"button_y"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftBumper,
			"shoulder_l"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_RightBumper,
			"shoulder_r"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftGrip,
			"grip_l"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_RightGrip,
			"grip_r"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_Start,
			"button_start"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_Back,
			"button_select"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftPad_Touch,
			"pad_l_touch"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftPad_Swipe,
			"pad_l_swipe"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftPad_Click,
			"pad_l_click"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftPad_DPadNorth,
			"pad_l_dpad_n"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftPad_DPadSouth,
			"pad_l_dpad_s"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftPad_DPadWest,
			"pad_l_dpad_w"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftPad_DPadEast,
			"pad_l_dpad_e"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_RightPad_Touch,
			"pad_r_touch"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_RightPad_Swipe,
			"pad_r_swipe"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_RightPad_Click,
			"pad_r_click"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_RightPad_DPadNorth,
			"pad_r_dpad_n"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_RightPad_DPadSouth,
			"pad_r_dpad_s"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_RightPad_DPadWest,
			"pad_r_dpad_w"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_RightPad_DPadEast,
			"pad_r_dpad_e"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftTrigger_Pull,
			"trigger_l_pull"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftTrigger_Click,
			"trigger_l_click"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_RightTrigger_Pull,
			"trigger_r_pull"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_RightTrigger_Click,
			"trigger_r_click"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftStick_Move,
			"stick_move"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftStick_Click,
			"stick_click"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftStick_DPadNorth,
			"stick_dpad_n"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftStick_DPadSouth,
			"stick_dpad_s"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftStick_DPadWest,
			"stick_dpad_w"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_LeftStick_DPadEast,
			"stick_dpad_e"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_Gyro_Move,
			"gyro"
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_Gyro_Pitch,
			string.Empty
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_Gyro_Yaw,
			string.Empty
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_Gyro_Roll,
			string.Empty
		},
		{
			EControllerActionOrigin.k_EControllerActionOrigin_Count,
			string.Empty
		}
	};

	private int lastControllerCheck = -1;

	private bool controllerDetected;

	private bool firstControllerDetected;

	private string textInputDebugString = "-- Text Input Debug --\n\n";

	private Action<string> textInputCallback;

	private uint textInputCharacterLimit;

	private Vector2 combinedNavDirection = Vector2.zero;

	private Vector2 combinedNavHoldDirection = Vector2.zero;

	private bool controllerCursorLocked;

	private static Vector3 screenCenter = new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f, 0f);

	private Vector3 refMousePosition = screenCenter;

	private Vector3 smoothedRefMousePosition = screenCenter;

	private Vector3 smoothingVelocity = Vector3.zero;

	private float controllerCursorTimeStamp;

	private float controllerNavTimeStamp;

	private Vector3 previousRealMousePosition = Vector3.zero;

	private float mouseTimeStamp;

	[NonSerialized]
	public CControllerCursorAnchor currentCursorAnchor;

	private CControllerCursorAnchor lastCursorAnchor;

	private Vector3 lastAnchorPosition = screenCenter;

	private Queue<Vector2> controllerCursorDeltas = new Queue<Vector2>();

	private bool cursorSwipePanning;

	private bool lockToBubble;

	[NonSerialized]
	public CGameOverlay openOverlay;

	[NonSerialized]
	public UIDropdownPopupList openDropdown;

	private float navHoldTimer;

	private float navSkipTimer = float.PositiveInfinity;

	private bool mouseBusy;

	private bool fakeCursorActive;

	private string fakeCursorDebugString = "-- Fake Cursor Debug --\n\n";

	private int searchNearestCount;

	private Dictionary<CControllerCursorAnchor, bool> cursorAnchorValidity = new Dictionary<CControllerCursorAnchor, bool>();

	private int lastValidityCheck = -1;

	private string input1 = "2.3";

	private string input2 = "9";

	private string input3 = "26.7";

	private string input4 = "0.0232";

	private string input5 = "0.295";

	private string input6 = "60";

	public ESteamControllerActionSet currentActionSet { get; set; }

	public ESteamControllerDigitalAction currentSelectAction { get; set; }

	public bool controllerActive => CheckConnectedControllers() && (controllerCursorTimeStamp > mouseTimeStamp || controllerNavTimeStamp >= mouseTimeStamp || controllerButtonTimeStamp >= mouseTimeStamp);

	public bool controllerCursorActive => controllerCursorTimeStamp > mouseTimeStamp && controllerCursorTimeStamp > controllerNavTimeStamp;

	public bool controllerNavActive => controllerNavTimeStamp > 0f && controllerNavTimeStamp >= mouseTimeStamp && controllerNavTimeStamp >= controllerCursorTimeStamp;

	private bool applyNavSmoothing => navSmoothing > 0f && controllerNavTimeStamp > mouseTimeStamp && controllerNavTimeStamp >= controllerCursorTimeStamp && (!isMainGameActionSet || (currentCursorAnchor != null && currentCursorAnchor.bonusObject == null));

	private bool isMainGameActionSet => currentActionSet == ESteamControllerActionSet.MainGame;

	private void Awake()
	{
		instance = this;
	}

	public void Initialize()
	{
		SteamController.Init();
		foreach (int value in Enum.GetValues(typeof(ESteamControllerActionSet)))
		{
			actionSetHandles[(ESteamControllerActionSet)value] = SteamController.GetActionSetHandle(((ESteamControllerActionSet)value).ToString());
		}
		foreach (int value2 in Enum.GetValues(typeof(ESteamControllerDigitalAction)))
		{
			if (value2 != 0)
			{
				digitalActionHandles[(ESteamControllerDigitalAction)value2] = SteamController.GetDigitalActionHandle(((ESteamControllerDigitalAction)value2).ToString());
			}
		}
		foreach (int value3 in Enum.GetValues(typeof(ESteamControllerAnalogAction)))
		{
			if (value3 != 0)
			{
				analogActionHandles[(ESteamControllerAnalogAction)value3] = SteamController.GetAnalogActionHandle(((ESteamControllerAnalogAction)value3).ToString());
			}
		}
		currentActionSet = defaultActionSet;
		UpdateCrossSetActions();
		gamepadTextInputDismissedCallback = Callback<GamepadTextInputDismissed_t>.Create(TextInputDismissed);
		CActionManager.instance.AddListener("SC_INPUT_CHAT_MESSAGE", StartChatMessageAction, base.gameObject);
		initialized = true;
	}

	public bool GetAction(ESteamControllerDigitalAction action)
	{
		return GetAction(action, 0);
	}

	public bool GetActionUp(ESteamControllerDigitalAction action)
	{
		return GetAction(action, 1);
	}

	public bool GetActionDown(ESteamControllerDigitalAction action)
	{
		return GetAction(action, -1);
	}

	private bool GetAction(ESteamControllerDigitalAction action, int upDown)
	{
		if (action != 0 && CheckConnectedControllers())
		{
			if (lastDigitalActionCall != Time.frameCount)
			{
				digitalActionDataPrevious = new Dictionary<ESteamControllerDigitalAction, ControllerDigitalActionData_t>(digitalActionData);
				digitalActionData.Clear();
				lastDigitalActionCall = Time.frameCount;
			}
			if (!digitalActionData.TryGetValue(action, out var value))
			{
				value = SteamController.GetDigitalActionData(activeControllerHandle, digitalActionHandles[action]);
				digitalActionData[action] = value;
			}
			bool flag = false;
			bool flag2 = false;
			if (upDown != 0 && digitalActionDataPrevious.TryGetValue(action, out var value2))
			{
				flag = value2.bActive;
				flag2 = value2.bState;
			}
			if (value.bActive && ((upDown == 0 && value.bState) || (upDown < 0 && value.bState && flag && !flag2) || (upDown > 0 && !value.bState && flag && flag2)))
			{
				controllerButtonTimeStamp = Time.time;
				return true;
			}
		}
		return false;
	}

	public bool GetAction(ESteamControllerAnalogAction action, out Vector2 state)
	{
		if (action != 0 && CheckConnectedControllers())
		{
			if (lastAnalogActionCall != Time.frameCount)
			{
				analogActionData.Clear();
				lastAnalogActionCall = Time.frameCount;
			}
			if (!analogActionData.TryGetValue(action, out var value))
			{
				value = SteamController.GetAnalogActionData(activeControllerHandle, analogActionHandles[action]);
				analogActionData[action] = value;
			}
			if (value.bActive)
			{
				state.x = value.x;
				state.y = value.y;
				return true;
			}
		}
		state = Vector2.zero;
		return false;
	}

	public bool GetCursorAction(out Vector2 cursorDelta)
	{
		GetAction(currentSwipeCursorAction, out var state);
		state.y = 0f - state.y;
		cursorDelta = state;
		GetAction(currentJoystickCursorAction, out var state2);
		if (state2 != Vector2.zero)
		{
			float magnitude = state2.magnitude;
			cursorDelta += state2 * (joystickCursorCurve.Evaluate(magnitude) / magnitude) * joystickCursorSensitivity;
		}
		return cursorDelta != Vector2.zero;
	}

	public float GetScrollAction()
	{
		if (!CheckConnectedControllers())
		{
			return 0f;
		}
		GetAction(currentSwipeScrollAction, out var state);
		state.y = 0f - state.y;
		GetAction(currentJoystickScrollAction, out var state2);
		Vector2 zero = Vector2.zero;
		if (allowHorizontalScroll)
		{
			scrollBuffer.Enqueue(state + state2);
			while (scrollBuffer.Count > bsSamplesForDirAvg)
			{
				scrollBuffer.Dequeue();
			}
			int count = scrollBuffer.Count;
			foreach (Vector2 item in scrollBuffer)
			{
				zero += item;
			}
			zero /= (float)count;
		}
		if (allowHorizontalScroll && Mathf.Abs(zero.x) > Mathf.Abs(zero.y))
		{
			return state.x * swipeScrollSensitivity / 1080f + state2.x * joystickScrollSensitivity / 64.5f;
		}
		return state.y * swipeScrollSensitivity / 1080f + state2.y * joystickScrollSensitivity / 64.5f;
	}

	public int GetGlyphNames(ESteamControllerDigitalAction action, out List<string> names, bool smallerVersion = false)
	{
		names = new List<string>();
		int digitalActionOrigins = SteamController.GetDigitalActionOrigins(activeControllerHandle, actionSetHandles[currentActionSet], digitalActionHandles[action], actionOrigins);
		for (int i = 0; i < digitalActionOrigins; i++)
		{
			string text = actionOriginGlyphLookup[actionOrigins[i]];
			if (!string.IsNullOrEmpty(text))
			{
				names.Add(text + ((!smallerVersion) ? string.Empty : "_small"));
			}
		}
		return names.Count;
	}

	public int GetGlyphNames(ESteamControllerAnalogAction action, out List<string> names, bool smallerVersion = false)
	{
		names = new List<string>();
		int analogActionOrigins = SteamController.GetAnalogActionOrigins(activeControllerHandle, actionSetHandles[currentActionSet], analogActionHandles[action], actionOrigins);
		for (int i = 0; i < analogActionOrigins; i++)
		{
			string text = actionOriginGlyphLookup[actionOrigins[i]];
			if (!string.IsNullOrEmpty(text))
			{
				names.Add(text + ((!smallerVersion) ? string.Empty : "_small"));
			}
		}
		return names.Count;
	}

	private bool CheckConnectedControllers()
	{
		if (lastControllerCheck != Time.frameCount && initialized)
		{
			bool flag = controllerDetected;
			if (SteamController.GetConnectedControllers(controllerHandles) > 0)
			{
				if (!firstControllerDetected)
				{
					SetScreenMaxResolution();
					firstControllerDetected = true;
				}
				controllerDetected = true;
				activeControllerHandle = controllerHandles[0];
				SteamController.ActivateActionSet(activeControllerHandle, actionSetHandles[currentActionSet]);
			}
			else
			{
				controllerDetected = false;
			}
			lastControllerCheck = Time.frameCount;
			if (isMainGameActionSet && controllerDetected != flag)
			{
				CHUDAbilitySubScreen abilitySubscreen = CHUDScreen.instance.abilitySubscreen;
				if (abilitySubscreen.gameObject.activeInHierarchy)
				{
					abilitySubscreen.Refresh();
				}
			}
		}
		return controllerDetected;
	}

	private void SetScreenMaxResolution()
	{
		Resolution[] resolutions = Screen.resolutions;
		Resolution resolution = default(Resolution);
		for (int i = 0; i < resolutions.Length; i++)
		{
			if (resolutions[i].width * resolutions[i].height > resolution.width * resolution.height)
			{
				resolution = resolutions[i];
			}
		}
		UnityEngine.Debug.Log("Setting screen resolution: " + resolution.width + "x" + resolution.height + " resolutions: " + resolutions.Length);
		Screen.SetResolution(resolution.width, resolution.height, fullscreen: true);
		COptionsManager.instance.videoSettings.windowWidth = resolution.width;
		COptionsManager.instance.videoSettings.windowHeight = resolution.height;
		CMainOptionsSubScreen cMainOptionsSubScreen = CUIManager.instance.GetScreen("MainMenuScreen").GetSubScreen("Main_Sub_Options") as CMainOptionsSubScreen;
		cMainOptionsSubScreen.mnTargetResWidth = resolution.width;
		cMainOptionsSubScreen.mnTargetResHeight = resolution.height;
		StartCoroutine(cMainOptionsSubScreen.PopulateResolutionDropdown(force: true));
	}

	public void UpdateActionSet(IGameScreen screen)
	{
		ActionSetScreenAssignment[] array = actionSetScreenAssignments;
		for (int i = 0; i < array.Length; i++)
		{
			ActionSetScreenAssignment actionSetScreenAssignment = array[i];
			IGameScreen[] screens = actionSetScreenAssignment.screens;
			foreach (IGameScreen gameScreen in screens)
			{
				if (gameScreen.GetType() == screen.GetType())
				{
					currentActionSet = actionSetScreenAssignment.actionSet;
					UpdateCrossSetActions();
					return;
				}
			}
		}
		currentActionSet = defaultActionSet;
		UpdateCrossSetActions();
	}

	private void StartChatMessageAction(CActionManager.ActionType actionType)
	{
		if (actionType == CActionManager.ActionType.START && CGameManager.IsMultiplayerGame && !CGameManager.IsAIGame)
		{
			OpenTextInput(230, TrySubmitChatMessage, CLocalisationManager.GetText("MP_Chat_Message"), string.Empty);
		}
	}

	public void OpenTextInput(int characterLimit, Action<string> onDismissed, string textDescription, string existingText = "")
	{
		textInputCallback = onDismissed;
		textInputCharacterLimit = (uint)characterLimit;
		SteamUtils.ShowGamepadTextInput(EGamepadTextInputMode.k_EGamepadTextInputModeNormal, EGamepadTextInputLineMode.k_EGamepadTextInputLineModeMultipleLines, textDescription, textInputCharacterLimit, existingText);
		if (debugTextInput)
		{
			textInputDebugString = textInputDebugString + "Text input opened, char limit: " + textInputCharacterLimit + "\n\n";
		}
	}

	private void TextInputDismissed(GamepadTextInputDismissed_t info)
	{
		if (debugTextInput)
		{
			textInputDebugString += "TextInputDismissed() called\n";
		}
		string pchText = string.Empty;
		if (info.m_bSubmitted)
		{
			if (debugTextInput)
			{
				textInputDebugString += "...text submitted, retrieving...\n";
			}
			SteamUtils.GetEnteredGamepadTextInput(out pchText, textInputCharacterLimit);
			if (debugTextInput)
			{
				textInputDebugString = textInputDebugString + "...text: '" + pchText + "'\n";
			}
		}
		if (textInputCallback != null)
		{
			if (debugTextInput)
			{
				textInputDebugString = textInputDebugString + "...callback exists, sending '" + pchText + "'\n\n";
			}
			textInputCallback(pchText.Trim());
			textInputCallback = null;
		}
	}

	private void TrySubmitChatMessage(string message)
	{
		if (!string.IsNullOrEmpty(message))
		{
			CChatOverlay chatOverlay = CHUDScreen.instance.chatOverlay;
			if (chatOverlay != null)
			{
				chatOverlay.SubmitChat(message);
			}
		}
	}

	private void Update()
	{
		combinedNavDirection = Vector2.zero;
		combinedNavHoldDirection = Vector2.zero;
		if (GetActionDown(currentUpAction) || (debugUDLRWithKeys && Input.GetKeyDown(KeyCode.F)))
		{
			combinedNavDirection.y += 1f;
		}
		if (GetActionDown(currentDownAction) || (debugUDLRWithKeys && Input.GetKeyDown(KeyCode.V)))
		{
			combinedNavDirection.y -= 1f;
		}
		if (GetActionDown(currentLeftAction) || (debugUDLRWithKeys && Input.GetKeyDown(KeyCode.C)))
		{
			combinedNavDirection.x -= 1f;
		}
		if (GetActionDown(currentRightAction) || (debugUDLRWithKeys && Input.GetKeyDown(KeyCode.B)))
		{
			combinedNavDirection.x += 1f;
		}
		if (GetAction(currentUpAction) || (debugUDLRWithKeys && Input.GetKey(KeyCode.F)))
		{
			combinedNavHoldDirection.y += 1f;
		}
		if (GetAction(currentDownAction) || (debugUDLRWithKeys && Input.GetKey(KeyCode.V)))
		{
			combinedNavHoldDirection.y -= 1f;
		}
		if (GetAction(currentLeftAction) || (debugUDLRWithKeys && Input.GetKey(KeyCode.C)))
		{
			combinedNavHoldDirection.x -= 1f;
		}
		if (GetAction(currentRightAction) || (debugUDLRWithKeys && Input.GetKey(KeyCode.B)))
		{
			combinedNavHoldDirection.x += 1f;
		}
		if (!controllerCursorLocked)
		{
			UpdateControllerCursor();
			UpdateFakeCursor(controllerCursorActive || applyNavSmoothing || cursorSwipePanning);
		}
	}

	private void UpdateControllerCursor()
	{
		if (!initialized)
		{
			return;
		}
		GetCursorAction(out var cursorDelta);
		if (debugCursorWithKeys)
		{
			if (Input.GetKey(KeyCode.Y))
			{
				cursorDelta.y += bsMoveThreshold + 1f;
			}
			if (Input.GetKey(KeyCode.H))
			{
				cursorDelta.y -= bsMoveThreshold + 1f;
			}
			if (Input.GetKey(KeyCode.G))
			{
				cursorDelta.x -= bsMoveThreshold + 1f;
			}
			if (Input.GetKey(KeyCode.J))
			{
				cursorDelta.x += bsMoveThreshold + 1f;
			}
		}
		if (cursorDelta.x != 0f || cursorDelta.y != 0f)
		{
			controllerCursorTimeStamp = Time.time;
		}
		if (combinedNavDirection != Vector2.zero)
		{
			controllerNavTimeStamp = Time.time;
		}
		if (Input.GetAxis("Mouse X") != 0f || Input.GetAxis("Mouse Y") != 0f)
		{
			mouseTimeStamp = Time.time;
		}
		ProMouse proMouse = ProMouse.Instance;
		mouseBusy = proMouse.MouseBusy;
		if (controllerActive)
		{
			CUIManager.instance.GetOpenOverlay(out openOverlay);
			UIDropdownPopupList.GetOpenDropdownList(out openDropdown);
			if (controllerCursorTimeStamp >= controllerNavTimeStamp && !cursorSwipePanning)
			{
				if (currentCursorAnchor != null)
				{
					if (navSmoothing > 0f && currentCursorAnchor.isStandard)
					{
						refMousePosition = currentCamera.WorldToScreenPoint(currentCursorAnchor.transform.position);
					}
					if (currentCursorAnchor.isStandard || cursorDelta != Vector2.zero)
					{
						currentCursorAnchor = null;
					}
				}
				refMousePosition.x += cursorDelta.x;
				refMousePosition.y += cursorDelta.y;
				if (isMainGameActionSet)
				{
					UpdateControllerCursorBubbleNavigation(cursorDelta);
				}
			}
			navHoldTimer = ((!(combinedNavDirection == Vector2.zero) || !(combinedNavHoldDirection != Vector2.zero)) ? 0f : (navHoldTimer + Time.deltaTime));
			if (navHoldTimer > navHoldDelay)
			{
				if (navSkipTimer > navHoldSkipTime)
				{
					UpdateControllerCursorUINavigation(combinedNavHoldDirection);
					navSkipTimer = 0f;
				}
				else
				{
					UpdateControllerCursorUINavigation(combinedNavDirection);
				}
				navSkipTimer += Time.deltaTime;
			}
			else
			{
				UpdateControllerCursorUINavigation(combinedNavDirection);
				navSkipTimer = float.PositiveInfinity;
			}
			if (cursorSwipePanning && cursorDelta.sqrMagnitude < bsHoldThreshold * bsHoldThreshold)
			{
				lockToBubble = false;
			}
			UpdateRefMousePosition(cursorDelta);
			Vector3 vector = smoothedRefMousePosition;
			if (applyNavSmoothing || cursorSwipePanning)
			{
				smoothedRefMousePosition = Vector3.SmoothDamp(smoothedRefMousePosition, refMousePosition, ref smoothingVelocity, (!cursorSwipePanning) ? navSmoothing : bsSmoothing);
				if (cursorSwipePanning && !lockToBubble && (currentCursorAnchor.isPopupMessage ? ((refMousePosition - smoothedRefMousePosition).sqrMagnitude < Mathf.Pow(3f * (float)Screen.height / 1080f, 2f)) : ApproximatelyEqual(smoothedRefMousePosition, refMousePosition)))
				{
					cursorSwipePanning = false;
				}
			}
			else
			{
				smoothedRefMousePosition = refMousePosition;
			}
			if (!mouseBusy && smoothedRefMousePosition != vector)
			{
				proMouse.SetCursorPosition(Mathf.RoundToInt(smoothedRefMousePosition.x), Mathf.RoundToInt(smoothedRefMousePosition.y));
			}
		}
		else
		{
			if (currentCursorAnchor != null && !mouseBusy)
			{
				proMouse.SetCursorPosition(Mathf.RoundToInt(refMousePosition.x), Mathf.RoundToInt(refMousePosition.y));
				currentCursorAnchor = null;
			}
			if (!mouseBusy)
			{
				refMousePosition = Input.mousePosition;
			}
			smoothedRefMousePosition = refMousePosition;
			controllerCursorDeltas.Clear();
			cursorSwipePanning = false;
			smoothingVelocity = Vector3.zero;
		}
	}

	private void UpdateRefMousePosition(Vector2 controllerCursorDelta)
	{
		if (currentCursorAnchor != null)
		{
			Camera camera = ((!(currentCursorAnchor.bonusObject == null)) ? bubbleCamera : uiCamera);
			Vector3 vector = camera.WorldToScreenPoint(currentCursorAnchor.transform.position);
			if (!CursorAnchorValid(currentCursorAnchor, bubble: false, anyType: true) || !IsPositionOnScreen(vector) || (cursorSwipePanning && controllerCursorDelta != Vector2.zero && !lockToBubble && lastCursorAnchor != null && lastCursorAnchor == currentCursorAnchor && vector != lastAnchorPosition && (refMousePosition - smoothedRefMousePosition).sqrMagnitude < Mathf.Pow((float)bsBreakoutPixels * (float)Screen.height / 1080f, 2f)))
			{
				currentCursorAnchor = null;
				refMousePosition = smoothedRefMousePosition;
				refMousePosition.x += controllerCursorDelta.x;
				refMousePosition.y += controllerCursorDelta.y;
				cursorSwipePanning = false;
			}
			else
			{
				refMousePosition = vector;
				searchNearestCount = 0;
			}
			lastCursorAnchor = currentCursorAnchor;
			lastAnchorPosition = vector;
		}
		refMousePosition.x = Mathf.Clamp(refMousePosition.x, 0f, (float)Screen.width - 1f);
		refMousePosition.y = Mathf.Clamp(refMousePosition.y, 0f, (float)Screen.height - 1f);
	}

	private void UpdateControllerCursorBubbleNavigation(Vector2 cursorDelta)
	{
		controllerCursorDeltas.Enqueue(cursorDelta);
		while (controllerCursorDeltas.Count > bsSamplesForDirAvg)
		{
			controllerCursorDeltas.Dequeue();
		}
		if (cursorDelta.sqrMagnitude >= bsMoveThreshold * bsMoveThreshold)
		{
			Vector2 zero = Vector2.zero;
			int count = controllerCursorDeltas.Count;
			while (controllerCursorDeltas.Count > 0)
			{
				zero += controllerCursorDeltas.Dequeue();
			}
			zero /= (float)count;
			if (GetNearestBubbleAnchor(refMousePosition, zero, out var anchor))
			{
				currentCursorAnchor = anchor;
				cursorSwipePanning = true;
				lockToBubble = true;
				smoothingVelocity = cursorDelta / Time.deltaTime;
			}
		}
	}

	private bool GetNearestBubbleAnchor(Vector3 currentPosition, Vector2 direction, out CControllerCursorAnchor anchor)
	{
		anchor = null;
		if (CInterfaceManager.instance.mpBonuses.Count <= 0)
		{
			return false;
		}
		float num = float.PositiveInfinity;
		foreach (CControllerCursorAnchor cursorAnchor in cursorAnchors)
		{
			if (!CursorAnchorValid(cursorAnchor, bubble: true) || (currentCursorAnchor != null && cursorAnchor == currentCursorAnchor))
			{
				continue;
			}
			Camera camera = ((!cursorAnchor.isPopupMessage) ? bubbleCamera : uiCamera);
			Vector3 position = camera.WorldToScreenPoint(cursorAnchor.transform.position);
			if (!IsPositionOnScreen(position))
			{
				continue;
			}
			Vector2 to = new Vector2(position.x - currentPosition.x, position.y - currentPosition.y);
			if (Vector2.Angle(direction, to) <= bsDirScanAngle)
			{
				float sqrMagnitude = to.sqrMagnitude;
				if (sqrMagnitude < num)
				{
					anchor = cursorAnchor;
					num = sqrMagnitude;
				}
			}
		}
		return anchor != null;
	}

	private bool IsPositionOnScreen(Vector3 position)
	{
		return position.x >= 0f && position.x <= (float)Screen.width && position.y >= 0f && position.y <= (float)Screen.height;
	}

	private void UpdateFakeCursor(bool active)
	{
		if (fakeCursorActive != active)
		{
			if (debugFakeCursor)
			{
				string text = fakeCursorDebugString;
				fakeCursorDebugString = text + "UpdateFakeCursor(controllerCursorActive[" + controllerCursorActive + "] || applyNavSmoothing[" + applyNavSmoothing + "] || cursorSwipePanning[" + cursorSwipePanning + "]) = " + active + " (fake cursor" + ((!active) ? " not " : " ") + "active)\n\n";
			}
			Cursor.visible = !active;
			fakeCursor.gameObject.SetActive(active);
			fakeCursorActive = active;
		}
		if (fakeCursorActive)
		{
			float num = Mathf.Min(Screen.width, (float)Screen.height * 1.7777778f);
			float num2 = Mathf.Min(Screen.height, (float)Screen.width * 0.5625f);
			fakeCursor.width = Mathf.RoundToInt(61440f / num);
			fakeCursor.height = Mathf.RoundToInt(34560f / num2);
			Vector3 vector = uiCamera.ScreenToWorldPoint(smoothedRefMousePosition);
			fakeCursor.transform.position = new Vector3(vector.x, vector.y, fakeCursor.transform.position.z);
		}
	}

	public void LockAndHideCursor(bool lockedHidden)
	{
		if (lockedHidden)
		{
			Cursor.visible = false;
			fakeCursor.gameObject.SetActive(value: false);
			fakeCursorActive = false;
		}
		controllerCursorLocked = lockedHidden;
	}

	private void UpdateControllerCursorUINavigation(Vector2 navDirection)
	{
		bool flag = false;
		if (navDirection != Vector2.zero)
		{
			CControllerCursorAnchor cControllerCursorAnchor = null;
			if (currentCursorAnchor != null && currentCursorAnchor.isStandard)
			{
				if (navDirection.y > 0f && navDirection.x == 0f)
				{
					if (currentCursorAnchor.up != null && CursorAnchorValid(currentCursorAnchor.up))
					{
						cControllerCursorAnchor = currentCursorAnchor.up;
					}
					else if (currentCursorAnchor.up2 != null && CursorAnchorValid(currentCursorAnchor.up2))
					{
						cControllerCursorAnchor = currentCursorAnchor.up2;
					}
				}
				else if (navDirection.y < 0f && navDirection.x == 0f)
				{
					if (currentCursorAnchor.down != null && CursorAnchorValid(currentCursorAnchor.down))
					{
						cControllerCursorAnchor = currentCursorAnchor.down;
					}
					else if (currentCursorAnchor.down2 != null && CursorAnchorValid(currentCursorAnchor.down2))
					{
						cControllerCursorAnchor = currentCursorAnchor.down2;
					}
				}
				else if (navDirection.x < 0f && navDirection.y == 0f)
				{
					if (currentCursorAnchor.left != null && CursorAnchorValid(currentCursorAnchor.left))
					{
						cControllerCursorAnchor = currentCursorAnchor.left;
					}
					else if (currentCursorAnchor.left2 != null && CursorAnchorValid(currentCursorAnchor.left2))
					{
						cControllerCursorAnchor = currentCursorAnchor.left2;
					}
				}
				else if (navDirection.x > 0f && navDirection.y == 0f)
				{
					if (currentCursorAnchor.right != null && CursorAnchorValid(currentCursorAnchor.right))
					{
						cControllerCursorAnchor = currentCursorAnchor.right;
					}
					else if (currentCursorAnchor.right2 != null && CursorAnchorValid(currentCursorAnchor.right2))
					{
						cControllerCursorAnchor = currentCursorAnchor.right2;
					}
				}
			}
			if (cControllerCursorAnchor == null)
			{
				float num = float.PositiveInfinity;
				foreach (CControllerCursorAnchor cursorAnchor in cursorAnchors)
				{
					if (!CursorAnchorValid(cursorAnchor) || (currentCursorAnchor != null && cursorAnchor == currentCursorAnchor))
					{
						continue;
					}
					Vector3 vector = uiCamera.WorldToScreenPoint(cursorAnchor.transform.position);
					Vector2 to = new Vector2(vector.x - refMousePosition.x, vector.y - refMousePosition.y);
					if (Vector2.Angle(navDirection, to) <= navDirScanAngle)
					{
						float sqrMagnitude = to.sqrMagnitude;
						if (sqrMagnitude < num)
						{
							cControllerCursorAnchor = cursorAnchor;
							num = sqrMagnitude;
						}
					}
				}
			}
			currentCursorAnchor = cControllerCursorAnchor ?? currentCursorAnchor;
			flag = currentCursorAnchor == null;
		}
		bool flag2 = currentCursorAnchor != null && currentCursorAnchor.isStandard && !CursorAnchorValid(currentCursorAnchor);
		if (!flag2 && !flag)
		{
			return;
		}
		if (flag2 && searchNearestCount >= navNewScreenAutoSnapFrames - 1)
		{
			currentCursorAnchor = null;
		}
		float num2 = float.PositiveInfinity;
		int num3 = 0;
		foreach (CControllerCursorAnchor cursorAnchor2 in cursorAnchors)
		{
			if (cursorAnchor2.priority >= num3 && CursorAnchorValid(cursorAnchor2))
			{
				Vector3 vector2 = currentCamera.WorldToScreenPoint(cursorAnchor2.transform.position);
				float sqrMagnitude2 = (vector2 - refMousePosition).sqrMagnitude;
				if (cursorAnchor2.priority > num3)
				{
					num2 = float.PositiveInfinity;
					num3 = cursorAnchor2.priority;
				}
				if (cursorAnchor2.priority >= num3 && sqrMagnitude2 < num2)
				{
					currentCursorAnchor = cursorAnchor2;
					num2 = sqrMagnitude2;
				}
			}
		}
		searchNearestCount++;
	}

	private bool CursorAnchorValid(CControllerCursorAnchor anchor, bool bubble = false, bool anyType = false)
	{
		if (lastValidityCheck != Time.frameCount)
		{
			cursorAnchorValidity.Clear();
			lastValidityCheck = Time.frameCount;
		}
		if (!cursorAnchorValidity.TryGetValue(anchor, out var value))
		{
			value = anchor.gameObject.activeInHierarchy && (anyType || bubble == (anchor.bonusObject != null)) && anchor.isValid;
			cursorAnchorValidity[anchor] = value;
		}
		return value;
	}

	private bool ApproximatelyEqual(Vector3 a, Vector3 b)
	{
		for (int i = 0; i < 3; i++)
		{
			if (!Mathf.Approximately(a[i], b[i]))
			{
				return false;
			}
		}
		return true;
	}

	private void UpdateCrossSetActions()
	{
		switch (currentActionSet)
		{
		case ESteamControllerActionSet.MainGame:
			currentSwipeCursorAction = ESteamControllerAnalogAction.main_cursor_swipe;
			currentJoystickCursorAction = ESteamControllerAnalogAction.main_cursor_joystick;
			currentSwipeScrollAction = ESteamControllerAnalogAction.none;
			currentJoystickScrollAction = ESteamControllerAnalogAction.none;
			currentUpAction = ESteamControllerDigitalAction.main_pan_up;
			currentDownAction = ESteamControllerDigitalAction.main_pan_down;
			currentLeftAction = ESteamControllerDigitalAction.main_pan_left;
			currentRightAction = ESteamControllerDigitalAction.main_pan_right;
			currentSelectAction = ESteamControllerDigitalAction.main_select;
			currentCamera = bubbleCamera;
			break;
		case ESteamControllerActionSet.DiseaseScreen:
			currentSwipeCursorAction = ESteamControllerAnalogAction.disease_cursor_swipe;
			currentJoystickCursorAction = ESteamControllerAnalogAction.disease_cursor_joystick;
			currentSwipeScrollAction = ESteamControllerAnalogAction.disease_scroll_swipe;
			currentJoystickScrollAction = ESteamControllerAnalogAction.disease_scroll_joystick;
			currentUpAction = ESteamControllerDigitalAction.disease_up;
			currentDownAction = ESteamControllerDigitalAction.disease_down;
			currentLeftAction = ESteamControllerDigitalAction.disease_left;
			currentRightAction = ESteamControllerDigitalAction.disease_right;
			currentSelectAction = ESteamControllerDigitalAction.disease_select;
			currentCamera = uiCamera;
			break;
		case ESteamControllerActionSet.WorldScreen:
			currentSwipeCursorAction = ESteamControllerAnalogAction.world_cursor_swipe;
			currentJoystickCursorAction = ESteamControllerAnalogAction.world_cursor_joystick;
			currentSwipeScrollAction = ESteamControllerAnalogAction.world_scroll_swipe;
			currentJoystickScrollAction = ESteamControllerAnalogAction.world_scroll_joystick;
			currentUpAction = ESteamControllerDigitalAction.world_up;
			currentDownAction = ESteamControllerDigitalAction.world_down;
			currentLeftAction = ESteamControllerDigitalAction.world_left;
			currentRightAction = ESteamControllerDigitalAction.world_right;
			currentSelectAction = ESteamControllerDigitalAction.world_select;
			currentCamera = uiCamera;
			break;
		case ESteamControllerActionSet.Menu:
			currentSwipeCursorAction = ESteamControllerAnalogAction.menu_cursor_swipe;
			currentJoystickCursorAction = ESteamControllerAnalogAction.menu_cursor_joystick;
			currentSwipeScrollAction = ESteamControllerAnalogAction.menu_scroll_swipe;
			currentJoystickScrollAction = ESteamControllerAnalogAction.menu_scroll_joystick;
			currentUpAction = ESteamControllerDigitalAction.menu_up;
			currentDownAction = ESteamControllerDigitalAction.menu_down;
			currentLeftAction = ESteamControllerDigitalAction.menu_left;
			currentRightAction = ESteamControllerDigitalAction.menu_right;
			currentSelectAction = ESteamControllerDigitalAction.menu_select;
			currentCamera = uiCamera;
			break;
		}
	}

	private void OnGUI()
	{
		if (debugFakeCursor)
		{
			GUI.TextArea(new Rect(50f, 25f, 400f, Screen.height - 50), fakeCursorDebugString);
		}
		if (debugTextInput)
		{
			GUI.TextArea(new Rect(50f, 50f, 250f, Screen.height - 100), textInputDebugString);
		}
		if (debugTuning)
		{
			int num = ((!debugTextInput) ? 50 : 310);
			int num2 = Mathf.RoundToInt((float)Screen.height / 2f - 132.5f);
			GUI.TextArea(new Rect(num, num2, 200f, 20f), "Move Threshold");
			input1 = GUI.TextField(new Rect(num, num2 + 20, 200f, 20f), input1, 25);
			GUI.TextArea(new Rect(num, num2 + 45, 200f, 20f), "Samples For Dir Avg");
			input2 = GUI.TextField(new Rect(num, num2 + 65, 200f, 20f), input2, 25);
			GUI.TextArea(new Rect(num, num2 + 90, 200f, 20f), "Dir Scan Angle");
			input3 = GUI.TextField(new Rect(num, num2 + 110, 200f, 20f), input3, 25);
			GUI.TextArea(new Rect(num, num2 + 135, 200f, 20f), "Smoothing");
			input4 = GUI.TextField(new Rect(num, num2 + 155, 200f, 20f), input4, 25);
			GUI.TextArea(new Rect(num, num2 + 180, 200f, 20f), "Hold Threshold");
			input5 = GUI.TextField(new Rect(num, num2 + 200, 200f, 20f), input5, 25);
			GUI.TextArea(new Rect(num, num2 + 225, 200f, 20f), "Joystick Cursor Sensitivity");
			input6 = GUI.TextField(new Rect(num, num2 + 245, 200f, 20f), input6, 25);
			if (!string.IsNullOrEmpty(input1))
			{
				bsMoveThreshold = float.Parse(input1, CultureInfo.InvariantCulture.NumberFormat);
			}
			if (!string.IsNullOrEmpty(input2))
			{
				bsSamplesForDirAvg = int.Parse(input2, CultureInfo.InvariantCulture.NumberFormat);
			}
			if (!string.IsNullOrEmpty(input3))
			{
				bsDirScanAngle = float.Parse(input3, CultureInfo.InvariantCulture.NumberFormat);
			}
			if (!string.IsNullOrEmpty(input4))
			{
				bsSmoothing = float.Parse(input4, CultureInfo.InvariantCulture.NumberFormat);
			}
			if (!string.IsNullOrEmpty(input5))
			{
				bsHoldThreshold = float.Parse(input5, CultureInfo.InvariantCulture.NumberFormat);
			}
			if (!string.IsNullOrEmpty(input6))
			{
				joystickCursorSensitivity = float.Parse(input6, CultureInfo.InvariantCulture.NumberFormat);
			}
		}
		if (!debugInput || !initialized)
		{
			return;
		}
		string text = "Controller Detected: " + ((!CheckConnectedControllers()) ? "No" : "Yes") + " (test menu 'select' button: up[" + Convert.ToInt32(GetActionUp(ESteamControllerDigitalAction.menu_select)) + "] down[" + Convert.ToInt32(GetActionDown(ESteamControllerDigitalAction.menu_select)) + "] continuous[" + Convert.ToInt32(GetAction(ESteamControllerDigitalAction.menu_select)) + "])";
		text = text + "\nCurrent Action Set: " + currentActionSet;
		text += "\nActions Being Retrieved: ";
		foreach (KeyValuePair<ESteamControllerDigitalAction, ControllerDigitalActionData_t> digitalActionDatum in digitalActionData)
		{
			string text2 = text;
			text = text2 + digitalActionDatum.Key.ToString() + "[" + ((!digitalActionDatum.Value.bActive) ? "-" : Convert.ToInt32(digitalActionDatum.Value.bState).ToString()) + "] ";
		}
		foreach (KeyValuePair<ESteamControllerAnalogAction, ControllerAnalogActionData_t> analogActionDatum in analogActionData)
		{
			string text2 = text;
			text = text2 + analogActionDatum.Key.ToString() + "[" + ((!analogActionDatum.Value.bActive) ? "-" : (analogActionDatum.Value.x + "," + analogActionDatum.Value.y)) + "] ";
		}
		float num3 = 128f;
		float num4 = 51f;
		GUI.TextArea(new Rect(num4, (float)Screen.height - num4 - num3, (float)Screen.width - num4 * 2f, num3), text);
	}

	public void Terminate()
	{
		SteamController.Shutdown();
	}
}
