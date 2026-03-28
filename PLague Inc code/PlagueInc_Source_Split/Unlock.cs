// Extracted from Monolith
	public struct Unlock
	{
		public Disease.EDiseaseType? disease;

		public Gene gene;

		public IGame.GameType gameType;
	}

	public delegate void OnChangeScreen(IGameScreen screen);

	public delegate void OnChangeOverlays(List<CGameOverlay> overlays);

	private const string EARLY_ACCESS_URL = "http://www.ndemiccreations.com/en/31-plague-inc-evolved-early-access";

	[Header("Cameras")]
	public Camera mpCamera;

	public Camera[] renderEffectCameras;

	public Camera earthCamera;

	[Header("Screens")]
	public IGameScreen mpBlackoutScreen;

	public GameObject introVideoScreen;

	[Header("Effects")]
	public CountryParticles reanimateEffect;

	public CountryParticles rampageEffect;

	[Header("Misc")]
	public GameObject hexGrid;

	public OnChangeScreen onChangeScreen;

	public OnChangeOverlays onChangeOverlays;

	private GameObject introVideoInstance;

	internal bool canSkipVideo;

	private Vector2 camInitialPos;

	private Vector2 camPos;

	private bool mbCameraMoving;

	private Dictionary<string, IGameScreen> mGameScreens;

	private Dictionary<string, CGameOverlay> mGameOverlays;

	private IGameScreen mpCurrentScreen;

	private List<CGameOverlay> mlCurrentOverlays = new List<CGameOverlay>();

	private List<IGameScreen> mlScreenStack;

	public static CUIManager instance;

	public CConfirmOverlay redConfirmOverlay;

	public CConfirmOverlay redSmallConfirmOverlay;

	public CConfirmImageOverlay redConfirmImageOverlay;

	public CConfirmOverlay rateModal;

	public CConfirmOverlay standardConfirmOverlay;

	public CConfirmOverlay earlyAccessConfirmOverlay;

	public CConfirmOverlay kickstarterConfirmOverlay;

	public CConfirmOverlay mobileConfirmOverlay;

	public CConfirmOverlay redSingleButtonConfirmOverlay;

	public CPopupOverlay popupOverlay;

	public CChatOverlay chatOverlay;

	public IGameScreen[] allScreens;

	public CGameOverlay[] allOverlays;

	public IGameScreen initialScreen;

	public IGameScreen errorScreen;

	public IGameScreen dllErrorScreen;

	private List<ScreenHistory> screenHistory = new List<ScreenHistory>();

	private IDictionary<string, string> screenSubstitutions = new Dictionary<string, string>();

	public int CameraPixelSize => Screen.height;

	public Camera NGUICamera => mpCamera;

	private void Awake()
	{
		instance = this;
		if (Application.isPlaying)
		{
			for (int i = 0; i < allScreens.Length; i++)
			{
				if (allScreens[i].transform.parent == null)
				{
					IGameScreen gameScreen = UnityEngine.Object.Instantiate(allScreens[i], mpCamera.transform.position, Quaternion.identity) as IGameScreen;
					gameScreen.name = allScreens[i].name;
					gameScreen.transform.parent = mpCamera.transform;
					gameScreen.transform.localScale = allScreens[i].transform.localScale;
					gameScreen.transform.localPosition = allScreens[i].transform.localPosition;
					if (allScreens[i] == initialScreen)
					{
						initialScreen = gameScreen;
					}
					if (allScreens[i] == errorScreen)
					{
						errorScreen = gameScreen;
					}
					if (allScreens[i] == dllErrorScreen)
					{
						dllErrorScreen = gameScreen;
					}
					allScreens[i] = gameScreen;
					gameScreen.gameObject.SetActive(value: true);
					Animator[] componentsInChildren = gameScreen.GetComponentsInChildren<Animator>(includeInactive: true);
					Animator[] array = componentsInChildren;
					foreach (Animator animator in array)
					{
						animator.applyRootMotion = false;
					}
				}
			}
			for (int k = 0; k < allOverlays.Length; k++)
			{
				if (allOverlays[k].transform.parent == null)
				{
					CGameOverlay cGameOverlay = UnityEngine.Object.Instantiate(allOverlays[k], mpCamera.transform.position, Quaternion.identity) as CGameOverlay;
					cGameOverlay.name = allOverlays[k].name;
					cGameOverlay.transform.parent = mpCamera.transform;
					cGameOverlay.transform.localScale = allOverlays[k].transform.localScale;
					cGameOverlay.transform.localPosition = allOverlays[k].transform.localPosition;
					cGameOverlay.gameObject.SetActive(value: true);
					if (allOverlays[k] == redConfirmOverlay)
					{
						redConfirmOverlay = cGameOverlay as CConfirmOverlay;
					}
					if (allOverlays[k] == standardConfirmOverlay)
					{
						standardConfirmOverlay = cGameOverlay as CConfirmOverlay;
					}
					if (allOverlays[k] == redSmallConfirmOverlay)
					{
						redSmallConfirmOverlay = cGameOverlay as CConfirmOverlay;
					}
					if (allOverlays[k] == earlyAccessConfirmOverlay)
					{
						earlyAccessConfirmOverlay = cGameOverlay as CConfirmOverlay;
					}
					if (allOverlays[k] == kickstarterConfirmOverlay)
					{
						kickstarterConfirmOverlay = cGameOverlay as CConfirmOverlay;
					}
					if (allOverlays[k] == mobileConfirmOverlay)
					{
						mobileConfirmOverlay = cGameOverlay as CConfirmOverlay;
					}
					if (allOverlays[k] == redSingleButtonConfirmOverlay)
					{
						redSingleButtonConfirmOverlay = cGameOverlay as CConfirmOverlay;
					}
					if (allOverlays[k] == rateModal)
					{
						rateModal = cGameOverlay as CConfirmOverlay;
					}
					if (allOverlays[k] == redConfirmImageOverlay)
					{
						redConfirmImageOverlay = cGameOverlay as CConfirmImageOverlay;
					}
					if (allOverlays[k] == popupOverlay)
					{
						popupOverlay = cGameOverlay as CPopupOverlay;
					}
					allOverlays[k] = cGameOverlay;
					Animator[] componentsInChildren2 = cGameOverlay.GetComponentsInChildren<Animator>(includeInactive: true);
					Animator[] array2 = componentsInChildren2;
					foreach (Animator animator2 in array2)
					{
						animator2.applyRootMotion = false;
					}
				}
			}
			if (mpBlackoutScreen.transform.parent == null)
			{
				IGameScreen gameScreen2 = UnityEngine.Object.Instantiate(mpBlackoutScreen, mpCamera.transform.position, Quaternion.identity) as IGameScreen;
				gameScreen2.name = mpBlackoutScreen.name;
				gameScreen2.transform.parent = mpCamera.transform;
				gameScreen2.transform.localScale = mpBlackoutScreen.transform.localScale;
				gameScreen2.transform.localPosition = mpBlackoutScreen.transform.localPosition;
				mpBlackoutScreen = gameScreen2;
				gameScreen2.gameObject.SetActive(value: true);
			}
		}
		hexGrid.gameObject.SetActive(value: true);
	}

	private string GetComponentPath(Component obj)
	{
		string text = "/" + obj.name;
		while (obj.transform.parent != null)
		{
			obj = obj.transform.parent;
			text = "/" + obj.name + text;
		}
		return text;
	}

	public void Initialise()
	{
		if (mGameScreens == null)
		{
			mGameScreens = new Dictionary<string, IGameScreen>();
			mGameOverlays = new Dictionary<string, CGameOverlay>();
		}
		else
		{
			mGameScreens.Clear();
			mGameOverlays.Clear();
		}
		for (int i = 0; i < allScreens.Length; i++)
		{
			AddScreen(allScreens[i]);
		}
		AddScreen(mpBlackoutScreen);
		for (int j = 0; j < allOverlays.Length; j++)
		{
			AddOverlay(allOverlays[j]);
		}
		camInitialPos = new Vector2(mpCamera.transform.position.x, mpCamera.transform.position.y);
		camPos = new Vector2(camInitialPos.x, camInitialPos.y);
		mbCameraMoving = false;
		InitScreens();
		HideInactive();
		SetupScreens();
		mpCurrentScreen = mpBlackoutScreen;
		mpBlackoutScreen.SetActive(b: true);
		Camera_Zoom.instance.enabled = false;
		if (Main.DLLLoadError)
		{
			ShowDLLErrorScreen();
		}
		else if (Main.showSplashVideo)
		{
			CNetworkSteam cNetworkSteam = CNetworkManager.network as CNetworkSteam;
			if (cNetworkSteam != null && cNetworkSteam.WasGameStartedBySteamLobbyInvite)
			{
				ShowOverlay("SplashScreen", -1f);
				Main.showSplashVideo = false;
			}
			else
			{
				StartCoroutine(IntroVideo());
			}
		}
		else
		{
			ShowOverlay("SplashScreen", -1f);
		}
		CActionManager.instance.AddListener("SC_INPUT_CLOSE_PAUSE_MENU", ClosePauseScreen, base.gameObject);
	}

	private IEnumerator IntroVideo()
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForSeconds(0.1f);
		yield return new WaitForEndOfFrame();
		introVideoInstance = NGUITools.AddChild(mpCamera.gameObject, introVideoScreen);
		introVideoInstance.transform.parent = mpCamera.transform;
		introVideoInstance.transform.localScale = introVideoScreen.transform.localScale;
		introVideoInstance.transform.localPosition = introVideoScreen.transform.localPosition;
		introVideoInstance.name = introVideoScreen.name;
		introVideoScreen = null;
	}

	public void IntroSplashReadyToPlay()
	{
		mpBlackoutScreen.SetActive(b: false);
	}

	public void ShowInitialScreen()
	{
		SetActiveScreen(initialScreen, 0f, 0f);
	}

	public void ShowErrorScreen()
	{
		SetActiveScreen(errorScreen, 0f, 0f);
	}

	public void ShowDLLErrorScreen()
	{
		SetActiveScreen(dllErrorScreen, 0f, 0f);
	}

	public void Update()
	{
		if (mbCameraMoving)
		{
			if (Mathf.Pow(camPos.x - mpCamera.transform.position.x, 2f) + Mathf.Pow(camPos.y - mpCamera.transform.position.y, 2f) > 1E-06f)
			{
				Vector3 position = mpCamera.transform.position;
				position.x += (camPos.x - position.x) * Time.deltaTime * 7f;
				position.y += (camPos.y - position.y) * Time.deltaTime * 7f;
				mpCamera.transform.position = position;
			}
			else
			{
				Vector3 position2 = mpCamera.transform.position;
				position2.x = camPos.x;
				position2.y = camPos.y;
				mpCamera.transform.position = position2;
				mbCameraMoving = false;
			}
		}
	}

	public void TrackCameraToPosition(float x, float y)
	{
		camPos.x = x;
		camPos.y = y;
		mbCameraMoving = true;
	}

	public void TrackCameraToOrigin()
	{
		camPos.x = camInitialPos.x;
		camPos.y = camInitialPos.y;
		mbCameraMoving = true;
	}

	public void TrackCameraToOriginOffset(float xOffset, float yOffset)
	{
		camPos.x = camInitialPos.x + xOffset;
		camPos.y = camInitialPos.y + yOffset;
		mbCameraMoving = true;
	}

	public void InitScreens()
	{
		foreach (KeyValuePair<string, IGameScreen> mGameScreen in mGameScreens)
		{
			mGameScreen.Value.Initialise();
		}
		foreach (KeyValuePair<string, CGameOverlay> mGameOverlay in mGameOverlays)
		{
			mGameOverlay.Value.Initialise();
		}
	}

	public void SetupScreens()
	{
		foreach (KeyValuePair<string, IGameScreen> mGameScreen in mGameScreens)
		{
			mGameScreen.Value.Setup();
		}
		foreach (KeyValuePair<string, CGameOverlay> mGameOverlay in mGameOverlays)
		{
			mGameOverlay.Value.Setup();
		}
	}

	public void HideInactive()
	{
		foreach (KeyValuePair<string, IGameScreen> mGameScreen in mGameScreens)
		{
			if (mGameScreen.Value != mpCurrentScreen)
			{
				mGameScreen.Value.SetActive(b: false);
			}
		}
		foreach (KeyValuePair<string, CGameOverlay> mGameOverlay in mGameOverlays)
		{
			if (mlCurrentOverlays.IndexOf(mGameOverlay.Value) < 0)
			{
				mGameOverlay.Value.SetActive(b: false);
			}
		}
	}

	public bool GetOpenOverlay(out CGameOverlay overlay)
	{
		if (mGameOverlays == null)
		{
			overlay = null;
			return false;
		}
		foreach (KeyValuePair<string, CGameOverlay> mGameOverlay in mGameOverlays)
		{
			if (mGameOverlay.Value.gameObject.activeInHierarchy)
			{
				overlay = mGameOverlay.Value;
				return true;
			}
		}
		overlay = null;
		return false;
	}

	public void HideAllOverlays()
	{
		foreach (CGameOverlay mlCurrentOverlay in mlCurrentOverlays)
		{
			mlCurrentOverlay.SetActive(b: false);
		}
		mlCurrentOverlays.Clear();
	}

	public virtual void SaveBreadcrumb(IGameScreen screen, List<IGameSubScreen> subScreens = null)
	{
		if (screen == null)
		{
			screen = mpCurrentScreen;
		}
		ScreenHistory item = default(ScreenHistory);
		item.screen = screen;
		item.subScreens = new List<IGameSubScreen>();
		for (int i = 0; i < subScreens.Count; i++)
		{
			IGameSubScreen item2 = subScreens[i];
			item.subScreens.Add(item2);
		}
		screenHistory.Add(item);
	}

	public virtual void SaveBreadcrumbCurrent()
	{
		ScreenHistory item = default(ScreenHistory);
		item.screen = mpCurrentScreen;
		item.subScreens = new List<IGameSubScreen>();
		for (int i = 0; i < mpCurrentScreen.subScreens.Count; i++)
		{
			IGameSubScreen gameSubScreen = mpCurrentScreen.subScreens[i];
			if ((bool)gameSubScreen && gameSubScreen.gameObject.activeSelf)
			{
				item.subScreens.Add(gameSubScreen);
			}
		}
		screenHistory.Add(item);
	}

	public void GoBack()
	{
		if (this.screenHistory.Count > 0)
		{
			ScreenHistory screenHistory = this.screenHistory.Last();
			if (mpCurrentScreen == screenHistory.screen)
			{
				mpCurrentScreen.SetActiveSubScreen(null);
				for (int i = 0; i < screenHistory.subScreens.Count; i++)
				{
					mpCurrentScreen.SetActiveSubScreen(screenHistory.subScreens[i]);
				}
			}
			else
			{
				SetActiveScreen(screenHistory.screen, 0f, 0f, screenHistory.subScreens);
			}
			this.screenHistory.Remove(this.screenHistory.LastOrDefault());
		}
		else
		{
			UnityEngine.Debug.LogError(string.Concat("Tried to go back from ", mpCurrentScreen, " - no screen history to go back to"));
			if ((bool)CGameManager.game && CGameManager.game.CurrentGameState == IGame.GameState.InProgress)
			{
				OpenGameScreen();
			}
			else
			{
				SetActiveScreen("MainMenuScreen", 0f, 0f);
			}
		}
	}

	public void ClearHistory()
	{
		screenHistory.Clear();
	}

	public void OpenGameScreen()
	{
		SaveBreadcrumbCurrent();
		CHUDScreen newScreen = GetScreen("HUDScreen") as CHUDScreen;
		SetActiveScreen(newScreen, 0f, 0f);
	}

	public void OpenPauseScreen(bool canSave = true)
	{
		CPauseScreen cPauseScreen = instance.GetScreen("PauseScreen") as CPauseScreen;
		if (instance.GetCurrentScreen() != cPauseScreen)
		{
			instance.SaveBreadcrumbCurrent();
		}
		instance.SetActiveScreen(cPauseScreen, 0f, 0f);
		if (CNetworkManager.network != null && CNetworkManager.network.NumberOfConnectedPlayers > 1)
		{
			canSave = false;
			cPauseScreen.SetLoadState(canLoad: false);
		}
		cPauseScreen.SetSaveState(canSave);
	}

	public void OpenMultiplayerPauseScreen(bool saveBreadcrumb = true)
	{
		if (saveBreadcrumb)
		{
			instance.SaveBreadcrumbCurrent();
		}
		CPauseScreen cPauseScreen = instance.GetScreen("PauseScreen") as CPauseScreen;
		instance.SetActiveScreen(cPauseScreen, 0f, 0f);
		cPauseScreen.SetActiveSubScreen(cPauseScreen.GetSubScreen("Pause_Sub_MP"));
	}

	public void ClosePauseScreen(CActionManager.ActionType actionType)
	{
		if (actionType == CActionManager.ActionType.START)
		{
			CPauseScreen cPauseScreen = instance.GetScreen("PauseScreen") as CPauseScreen;
			if (mpCurrentScreen == cPauseScreen && !instance.GetOpenOverlay(out var _))
			{
				GoBack();
			}
		}
	}

	public void OpenCountryScreen(Country country = null, Disease disease = null)
	{
		if (!IsEndScreenShowing())
		{
			country = country ?? CInterfaceManager.instance.SelectedCountryView.GetCountry();
			disease = disease ?? CGameManager.localPlayerInfo.disease;
			SaveBreadcrumbCurrent();
			CCountryScreen cCountryScreen = GetScreen("CountryScreen") as CCountryScreen;
			cCountryScreen.SetCountry(country, disease);
			SetActiveScreen(cCountryScreen, 0f, 0f);
		}
	}

	public void OpenWorldScreen()
	{
		if (!IsEndScreenShowing())
		{
			SaveBreadcrumbCurrent();
			CWorldScreen newScreen = GetScreen("WorldScreen") as CWorldScreen;
			SetActiveScreen(newScreen, 0f, 0f);
		}
	}

	private bool IsEndScreenShowing()
	{
		CGameOverlay overlay = GetOverlay("MP_WinOverlay");
		if (overlay.gameObject.activeSelf)
		{
			return true;
		}
		overlay = GetOverlay("MP_LoseOverlay");
		if (overlay.gameObject.activeSelf)
		{
			return true;
		}
		overlay = GetOverlay("MP_DrawOverlay");
		if (overlay.gameObject.activeSelf)
		{
			return true;
		}
		return false;
	}

	public void OpenDiseaseScreen()
	{
		if (!IsEndScreenShowing())
		{
			SaveBreadcrumbCurrent();
			CDiseaseScreen newScreen = GetScreen("DiseaseScreen") as CDiseaseScreen;
			SetActiveScreen(newScreen, 0f, 0f);
		}
	}

	public CGraphScreen OpenGraphScreen(string graph = null)
	{
		graph = graph ?? "Population";
		SaveBreadcrumbCurrent();
		CGraphScreen cGraphScreen = GetScreen("GraphScreen") as CGraphScreen;
		cGraphScreen.SetGraphExclusive(graph);
		SetActiveScreen(cGraphScreen, 0f, 0f);
		return cGraphScreen;
	}

	public void WaitForFrame(Action action)
	{
		StartCoroutine(WaitForFrameCo(action));
	}

	private IEnumerator WaitForFrameCo(Action action)
	{
		yield return new WaitForEndOfFrame();
		action?.Invoke();
	}

	public void AddScreen(IGameScreen screen)
	{
		mGameScreens[screen.name] = screen;
		screen.SetActive(b: false);
	}

	public void RemoveScreen(string screenName)
	{
		if (screenName.Length != 0 && mGameScreens.ContainsKey(screenName))
		{
			IGameScreen component = mGameScreens[screenName].GetComponent<IGameScreen>();
			mGameScreens.Remove(screenName);
			component.DestroySelf();
		}
	}

	public IGameScreen GetScreen(string screenName)
	{
		if (screenName.Length != 0)
		{
			if (screenSubstitutions.ContainsKey(screenName))
			{
				screenName = screenSubstitutions[screenName];
			}
			if (mGameScreens.ContainsKey(screenName))
			{
				return mGameScreens[screenName];
			}
		}
		return null;
	}

	public void SetSubScreen(IGameSubScreen sub)
	{
		CActionManager.instance.ClearDoubleClick();
		mpCurrentScreen.SetActiveSubScreen(sub);
	}

	public void SetActiveScreen(string screenName, float fFadeOutDuration = 0f, float fFadeInDuration = 0f, List<IGameSubScreen> overrideSubScreens = null)
	{
		CActionManager.instance.ClearDoubleClick();
		IGameScreen screen = GetScreen(screenName);
		if (screen != null)
		{
			SetActiveScreen(screen, fFadeOutDuration, fFadeInDuration, overrideSubScreens);
		}
		else
		{
			UnityEngine.Debug.LogError("Unknown screen: '" + screenName + "'");
		}
	}

	public void BackToScreen(string screenName, float fFadeOutDuration = 0f, float fFadeInDuration = 0f)
	{
		if (mGameScreens.ContainsKey(screenName))
		{
			IGameScreen newScreen = mGameScreens[screenName];
			SetActiveScreen(newScreen, fFadeOutDuration, fFadeInDuration, null, goBack: true);
		}
	}

	public void SetActiveScreen(IGameScreen newScreen, float fFadeOutDuration = 0f, float fFadeInDuration = 0f, List<IGameSubScreen> overrideSubScreens = null, bool goBack = false)
	{
		if (newScreen != mpCurrentScreen)
		{
			StopAllCoroutines();
			StartCoroutine(CoSetActiveScreen(newScreen, fFadeOutDuration, fFadeInDuration, overrideSubScreens, goBack));
			CSteamControllerManager.instance.UpdateActionSet(newScreen);
		}
	}

	public void ClearAllCameras()
	{
		Camera[] array = renderEffectCameras;
		foreach (Camera camera in array)
		{
			camera.enabled = false;
		}
	}

	public void AddScreenSubstitution(string screen1, string screen2)
	{
		screenSubstitutions[screen1] = screen2;
	}

	public void ClearScreenSubstitutions()
	{
		screenSubstitutions.Clear();
	}

	private IEnumerator CoSetActiveScreen(IGameScreen screen, float fFadeOutDuration, float fFadeInDuration, List<IGameSubScreen> overrideSubScreens, bool goBack)
	{
		if (!(mpCurrentScreen != screen))
		{
			yield break;
		}
		Camera[] array = renderEffectCameras;
		foreach (Camera camera2 in array)
		{
			bool stage1 = screen != null && screen.enabledRenderEffectCameras.Contains(camera2.name);
			bool stage2 = mpCurrentScreen != null && mpCurrentScreen.enabledRenderEffectCameras.Contains(camera2.name);
			camera2.enabled = stage1 || stage2;
		}
		if (mpCurrentScreen != null)
		{
			if (fFadeOutDuration > 0f)
			{
				while (mpCurrentScreen.Alpha > 0f)
				{
					mpCurrentScreen.Alpha -= Time.deltaTime / fFadeOutDuration;
					yield return null;
				}
			}
			else
			{
				mpCurrentScreen.Alpha = 0f;
			}
			mpCurrentScreen.SetActive(b: false);
		}
		mpCurrentScreen = screen;
		if (overrideSubScreens != null)
		{
			mpCurrentScreen.overrideSubScreens = overrideSubScreens;
		}
		if (!(screen != null))
		{
			yield break;
		}
		Camera_Zoom.instance.enabled = screen.enableZoomCamera;
		screen.reloadHistory = goBack;
		if (fFadeInDuration > 0f)
		{
			screen.Alpha = 0f;
			screen.SetActive(b: true);
			while (screen.Alpha < 1f)
			{
				screen.Alpha += Time.deltaTime / fFadeInDuration;
				yield return null;
			}
		}
		else
		{
			screen.Alpha = 1f;
			screen.SetActive(b: true);
		}
		Camera[] array2 = renderEffectCameras;
		foreach (Camera camera in array2)
		{
			camera.enabled = screen.enabledRenderEffectCameras.Contains(camera.name);
		}
		if (onChangeScreen != null)
		{
			onChangeScreen(screen);
		}
	}

	public IGameScreen GetCurrentScreen()
	{
		return mpCurrentScreen;
	}

	public GameObject GetCurrentScreenChild(string textureName)
	{
		Transform transform = mpCurrentScreen.transform.FindChild(textureName);
		if (transform != null)
		{
			return transform.gameObject;
		}
		return null;
	}

	public void AddOverlay(CGameOverlay overlay)
	{
		mGameOverlays[overlay.name] = overlay;
	}

	public void RemoveOverlay(string overlayName)
	{
		if (overlayName.Length != 0 && mGameOverlays.ContainsKey(overlayName))
		{
			UnityEngine.Object.DestroyImmediate(mGameOverlays[overlayName]);
			mGameOverlays.Remove(overlayName);
		}
	}

	public void ShowOverlay(string screenName, float nFadeInTime = -1f)
	{
		if (screenName.Length != 0 && !IsActiveOverlay(screenName) && mGameOverlays.ContainsKey(screenName))
		{
			ShowOverlay(mGameOverlays[screenName], nFadeInTime);
		}
	}

	public void ShowOverlay(CGameOverlay pOverlay, float nFadeInTime = -1f)
	{
		if (!(pOverlay == null))
		{
			pOverlay.SetActive(b: true);
			pOverlay.GetComponent<UIPanel>().alpha = 1f;
			if (!mlCurrentOverlays.Contains(pOverlay))
			{
				mlCurrentOverlays.Add(pOverlay);
			}
			if (onChangeOverlays != null)
			{
				onChangeOverlays(mlCurrentOverlays);
			}
		}
	}

	public CGameOverlay GetOverlay(string overlayName)
	{
		if (mGameOverlays.ContainsKey(overlayName))
		{
			return mGameOverlays[overlayName];
		}
		return null;
	}

	public void HideOverlay(string screenName, float nFadeOutTime = -1f)
	{
		if (screenName.Length != 0 && IsActiveOverlay(screenName) && mGameOverlays.ContainsKey(screenName))
		{
			HideOverlay(mGameOverlays[screenName], nFadeOutTime);
		}
	}

	public void ShowEarlyAccess()
	{
		CConfirmOverlay cConfirmOverlay = instance.earlyAccessConfirmOverlay;
		cConfirmOverlay.ShowLocalised("IG_Early_Access_Warning_Title_Generic", "IG_Early_Access_Warning_Text_Generic", "IG_Early_Access_Warning_Text_Generic_Link_Button", "OK", delegate
		{
			Application.OpenURL("http://www.ndemiccreations.com/en/31-plague-inc-evolved-early-access");
		});
	}

	public void HideOverlay(CGameOverlay pOverlay, float nFadeOutTime = -1f)
	{
		if (!(pOverlay == null))
		{
			mlCurrentOverlays.Remove(pOverlay);
			pOverlay.SetActive(b: false);
		}
	}

	public bool IsActiveOverlay(string overlayName)
	{
		if (mGameOverlays.ContainsKey(overlayName))
		{
			return mlCurrentOverlays.Find((CGameOverlay o) => o.name == overlayName) != null;
		}
		return false;
	}

	public bool IsHovering()
	{
		return UICamera.hoveredObject != null;
	}

	public GameObject GetHover()
	{
		return UICamera.hoveredObject;
	}

	public CConfirmOverlay LocalisedConfirmOverlay(CConfirmOverlay overlay, string title, string body, string buttonA = null, string buttonB = null, CConfirmOverlay.PressDelegate pressA = null, CConfirmOverlay.PressDelegate pressB = null, CConfirmOverlay.PressDelegate update = null)
	{
		overlay.Title = CLocalisationManager.GetText(title);
		overlay.Body = CLocalisationManager.GetText(body);
		overlay.ButtonTextA = ((buttonA != null) ? CLocalisationManager.GetText(buttonA) : null);
		overlay.ButtonTextB = ((buttonB != null) ? CLocalisationManager.GetText(buttonB) : null);
		overlay.UpdateCallback = update;
		overlay.ACallback = pressA;
		overlay.BCallback = pressB;
		ShowOverlay(overlay, -1f);
		return overlay;
	}

	public CConfirmOverlay RawConfirmOverlay(CConfirmOverlay overlay, string title, string body, string buttonA = null, string buttonB = null, CConfirmOverlay.PressDelegate pressA = null, CConfirmOverlay.PressDelegate pressB = null, CConfirmOverlay.PressDelegate update = null)
	{
		overlay.Title = title;
		overlay.Body = body;
		overlay.ButtonTextA = ((buttonA != null) ? buttonA : null);
		overlay.ButtonTextB = ((buttonB != null) ? buttonB : null);
		overlay.UpdateCallback = update;
		overlay.ACallback = pressA;
		overlay.BCallback = pressB;
		ShowOverlay(overlay, -1f);
		return overlay;
	}

	private string CapsToSprite(string name)
	{
		string text = name[0].ToString();
		string text2 = name.Substring(1);
		return $"{text.ToUpper()}{text2.ToLower()}";
	}

	public void ShowUnlockPopup(Unlock unlock)
	{
		StartCoroutine(UnlockPopup(unlock));
	}

	private IEnumerator UnlockPopup(Unlock unlock)
	{
		yield return null;
		CConfirmImageOverlay popup = instance.redConfirmImageOverlay;
		Disease.EDiseaseType? disease = unlock.disease;
		Gene gene = unlock.gene;
		if (disease.HasValue || gene != null)
		{
			if (disease.HasValue && gene != null)
			{
				popup.ShowLocalised("FE_Plagues_New_Plague_Gene_Discovered_Title", "FE_Plagues_New_Plague_Gene_Discovered_Text", null, "OK");
				string diseaseName2 = CGameManager.GetDiseaseName(disease.Value);
				popup.Title = popup.Title.Replace("%GAMEMODE", CLocalisationManager.GetText(CGameManager.GetGameModeName(unlock.gameType)));
				popup.Body = popup.Body.Replace("%plague", CLocalisationManager.GetText(diseaseName2));
				popup.Body = popup.Body.Replace("%gene", CLocalisationManager.GetText(gene.geneName));
				popup.Body = popup.Body.Replace("%gamemode", CLocalisationManager.GetText(CGameManager.GetGameModeName(unlock.gameType)));
				popup.SpriteName = CapsToSprite(disease.Value.ToString());
			}
			else if (!disease.HasValue && gene != null)
			{
				popup.ShowLocalised("New Gene Discovered", "FE_Plagues_New_Gene_Discovered_Text", null, "OK");
				popup.Title = popup.Title.ToUpper();
				popup.Body = popup.Body.Replace("%gene", CLocalisationManager.GetText(gene.geneName));
				popup.Body = popup.Body.Replace("%gamemode", CLocalisationManager.GetText(CGameManager.GetGameModeName(unlock.gameType)));
				popup.SpriteName = gene.geneGraphic.Replace("'", string.Empty);
			}
			else if (disease.HasValue && gene == null)
			{
				string diseaseName = CGameManager.GetDiseaseName(disease.Value);
				popup.ShowLocalised("FE_Plagues_New_Plague_Discovered_Title", "FE_Plagues_New_Plague_Discovered_Text", null, "OK");
				popup.Title = popup.Title.Replace("%GAMEMODE", CLocalisationManager.GetText(CGameManager.GetGameModeName(unlock.gameType)));
				popup.Body = popup.Body.Replace("%plague", CLocalisationManager.GetText(diseaseName));
				popup.Body = popup.Body.Replace("%gamemode", CLocalisationManager.GetText(CGameManager.GetGameModeName(unlock.gameType)));
				popup.SpriteName = CapsToSprite(disease.Value.ToString());
			}
		}
	}
}
