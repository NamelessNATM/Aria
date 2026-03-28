// Extracted from Monolith
public class CHUDScreen : BaseMapScreen, ITutorial
{
	public static CHUDScreen instance;

	[SerializeField]
	[Header("HUDElements")]
	private GameObject diseaseHUDSubView;

	[SerializeField]
	private GameObject worldHUDSubView;

	[SerializeField]
	[Header("Game Speed / Clock")]
	private UIButton pauseButton;

	[SerializeField]
	private UIButton Speed0Button;

	[SerializeField]
	private UIButton Speed1Button;

	[SerializeField]
	private UIButton Speed2Button;

	[SerializeField]
	private UIButton Speed3Button;

	[SerializeField]
	private UIToggle speed0Toggle;

	[SerializeField]
	private UIToggle speed1Toggle;

	[SerializeField]
	private UIToggle speed2Toggle;

	[SerializeField]
	private UIToggle speed3Toggle;

	[SerializeField]
	private UILabel mpClockText;

	[SerializeField]
	private GameObject speedControlsContainer;

	[SerializeField]
	private CHUDMPPopupSubScreen mpMessage;

	[SerializeField]
	private UIButton mpEndGameButton;

	[SerializeField]
	private UILabel mpEndGameTitle;

	[Header("World / Cure")]
	[SerializeField]
	private UILabel cureText;

	[SerializeField]
	private UISlider cureBar;

	[SerializeField]
	private UILabel worldText;

	[SerializeField]
	private UIButton worldScreenButton;

	[SerializeField]
	private GameObject worldScreenControllerButton;

	[SerializeField]
	private UISprite worldScreenControllerButtonGlyph;

	[SerializeField]
	private ButtonChooseScreen worldBoxButtonChoose;

	[SerializeField]
	private Animator cureAnimator;

	[SerializeField]
	private CureParticles cureParticles;

	[SerializeField]
	private UISprite cureFillBottleGraphic;

	[Header("Disease / DNA")]
	[SerializeField]
	private UILabel diseaseText;

	[SerializeField]
	private UISlider diseaseBar;

	[SerializeField]
	private UIButton diseaseScreenButton;

	[SerializeField]
	private GameObject diseaseScreenControllerButton;

	[SerializeField]
	private UISprite diseaseScreenControllerButtonGlyph;

	[SerializeField]
	private ButtonChooseScreen diseaseBoxButtonChoose;

	[SerializeField]
	private UILabel dnaText;

	[SerializeField]
	private UILabel dnaIncreaseLabel;

	[SerializeField]
	private UITweener[] dnaIncreaseTweens;

	[SerializeField]
	private UILabel dnaDecreaseLabel;

	[SerializeField]
	private UITweener[] dnaDecreaseTweens;

	[Header("News")]
	public NewsHistory newsHistory;

	[SerializeField]
	private NewsItemObject newsObject;

	[SerializeField]
	private GameObject newsOffset;

	[SerializeField]
	private UIButton newsButton;

	[SerializeField]
	private UIButton newsButtonBox;

	[SerializeField]
	private UIButton newsButtonExpanded;

	[SerializeField]
	private DateTime currentDate;

	public GameObject newsScrollDetector;

	[SerializeField]
	[Header("Context Bars (Mode Specific)")]
	private UIButton countryContextButton;

	[SerializeField]
	private CHUDContextSubScreen baseSubscreen;

	[SerializeField]
	private CHUDNecroaSubScreen necroaSubscreen;

	[SerializeField]
	private CHUDSimianContextSubScreen simianSubScreen;

	[SerializeField]
	private CHUDContextSubScreen vampireSubscreen;

	[SerializeField]
	private DefconObject defconObject;

	[Header("Misc")]
	public CHUDAbilitySubScreen abilitySubscreen;

	[SerializeField]
	private GameObject actionsZombie;

	[SerializeField]
	private UIScrollBar mpZoomScroll;

	public CHUDGemSubScreen gemSubscreen;

	public GeneticDominanceBar geneticDominanceBar;

	public CoopBar coopBar;

	public CoopLabBar coopLabBar;

	[Header("Chat")]
	public Transform chatHolder;

	public CChatOverlay chatOverlayPfb;

	private DateTime mDate;

	private List<IGame.NewsItem> mlNews;

	private Animator actionsZombieAnimator;

	private CHUDPopupSubScreen popupSubscreen;

	private CHUDMPPopupSubScreen multiPlayerPopupSubscreen;

	private CHUDPopupSubScreen singlePlayerPopupSubscreen;

	private CHUDContextSubScreen contextSubscreen;

	private PopupMessage activePopup;

	private int lastDna;

	private float currentCureValue;

	private IEnumerator cureRoutine;

	private float scrollSpeed;

	private EHudMode meHudMode;

	private int lastNonZeroSpeed = 1;

	private float lastCountryClick = -1f;

	private Vector3 start = Vector3.zero;

	private Vector3 end = Vector3.zero;

	private DateTime startDate;

	private bool tutorialPauseState;

	private int dnaCountForTutorial11A;

	private MultiplayerData_Overlay multiplayerDataOverlay;

	private CNetworkSteam network;

	private Action<CActionManager.ActionType> inputSpeed1Action;

	private Action<CActionManager.ActionType> inputSpeed2Action;

	private Action<CActionManager.ActionType> inputSpeed3Action;

	private bool isLoopingCureSound;

	public AudioSource loopingCureSound;

	public VampireFlightRadiusObject vampireFlightRadiusPrefab;

	internal VampireFlightRadiusObject vampireFlightRadius;

	private bool hasPlayedLoopingCureSound;

	private int timesToPlay;

	private bool showDiseaseScreenButton = true;

	private bool showWorldScreenButton = true;

	public CChatOverlay chatOverlay { get; private set; }

	public EHudMode HudInterfaceMode
	{
		get
		{
			return meHudMode;
		}
		set
		{
			CInterfaceManager.instance.StopSpline();
			if ((bool)vampireFlightRadius)
			{
				vampireFlightRadius.Hide();
				if (CGameManager.localPlayerInfo.disease.IsTechEvolved("shadow_portal"))
				{
					foreach (Country country in World.instance.countries)
					{
						LocalDisease localDisease = country.GetLocalDisease(CGameManager.localPlayerInfo.disease);
						if (localDisease != null && localDisease.castleState == ECastleState.CASTLE_ALIVE)
						{
							CInterfaceManager.instance.GetCountryView(country.id).StopPulseBorders();
						}
					}
				}
			}
			switch (meHudMode)
			{
			case EHudMode.Neurax:
				if (CInterfaceManager.instance.HoverCountry != null)
				{
					WorldMapController.instance.SetSelectedCountry(CInterfaceManager.instance.HoverCountry);
					CInterfaceManager.instance.HoverCountry = null;
				}
				break;
			case EHudMode.Reanimate:
			case EHudMode.ImmuneShock:
			case EHudMode.InfectBoost:
			case EHudMode.LethalBoost:
				if (CInterfaceManager.instance.HoverCountry != null)
				{
					WorldMapController.instance.SetSelectedCountry(CInterfaceManager.instance.HoverCountry);
					CInterfaceManager.instance.HoverCountry = null;
					CSoundManager.instance.PlaySFX("aasuccess");
				}
				break;
			case EHudMode.BloodRage:
				if (CInterfaceManager.instance.HoverCountry != null)
				{
					WorldMapController.instance.SetSelectedCountry(CInterfaceManager.instance.HoverCountry);
					CInterfaceManager.instance.HoverCountry = null;
					CSoundManager.instance.PlaySFX("bloodrage_start");
				}
				break;
			case EHudMode.SendHorde:
				if (CInterfaceManager.instance.HoverCountry != null)
				{
					WorldMapController.instance.SetSelectedCountry(CInterfaceManager.instance.HoverCountry);
					CInterfaceManager.instance.HoverCountry = null;
					CSoundManager.instance.PlaySFX("horderelease");
				}
				break;
			case EHudMode.SendVampire:
				if (CInterfaceManager.instance.HoverCountry != null)
				{
					WorldMapController.instance.SetSelectedCountry(CInterfaceManager.instance.HoverCountry);
					CInterfaceManager.instance.HoverCountry = null;
					CSoundManager.instance.PlaySFX("vampire_move_release");
				}
				foreach (Country country2 in World.instance.countries)
				{
					CountryView countryView = CInterfaceManager.instance.GetCountryView(country2.id);
					if ((bool)countryView.mpCastleObject)
					{
						countryView.mpCastleObject.SetPortalActive(active: false);
					}
				}
				break;
			case EHudMode.SendUnscheduledFlight:
			case EHudMode.NukeStrike:
				if (CInterfaceManager.instance.HoverCountry != null)
				{
					WorldMapController.instance.SetSelectedCountry(CInterfaceManager.instance.HoverCountry);
					CInterfaceManager.instance.HoverCountry = null;
				}
				break;
			case EHudMode.SendApeHorde:
			case EHudMode.SendApeColony:
				if (CInterfaceManager.instance.HoverCountry != null)
				{
					WorldMapController.instance.SetSelectedCountry(CInterfaceManager.instance.HoverCountry);
					CInterfaceManager.instance.HoverCountry = null;
					CSoundManager.instance.PlaySFX("ape_move_release");
				}
				break;
			case EHudMode.SelectHorde:
			case EHudMode.SelectUnscheduledFlight:
				WorldMapController.instance.SetSelectedCountry();
				break;
			case EHudMode.SelectApeHorde:
				WorldMapController.instance.SetSelectedCountry();
				break;
			case EHudMode.SelectVampire:
				WorldMapController.instance.SetSelectedCountry();
				break;
			}
			meHudMode = value;
			CInterfaceManager.instance.SetCursorSelection(meHudMode);
			switch (meHudMode)
			{
			case EHudMode.Neurax:
			case EHudMode.SendHorde:
			case EHudMode.SendUnscheduledFlight:
			case EHudMode.NukeStrike:
				CInterfaceManager.instance.SetLineType(meHudMode);
				WorldMapController.instance.SetSelectedCountry();
				break;
			case EHudMode.SendVampire:
			{
				CInterfaceManager.instance.SetHighlightMode(Disease.EDiseaseType.VAMPIRE);
				CInterfaceManager.instance.SetLineType(meHudMode);
				WorldMapController.instance.SetSelectedCountry();
				if (!vampireFlightRadius)
				{
					vampireFlightRadius = UnityEngine.Object.Instantiate(vampireFlightRadiusPrefab);
					vampireFlightRadius.transform.parent = CInterfaceManager.instance.transform;
					vampireFlightRadius.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
					CInterfaceManager.instance.mpScaleObjects.Add(vampireFlightRadius);
				}
				vampireFlightRadius.Show();
				vampireFlightRadius.transform.position = CInterfaceManager.instance.splineStartPosition + new Vector3(0f, 0f, 0f);
				vampireFlightRadius.SetFlightRadius(CNetworkManager.network.LocalPlayerInfo.disease.GetMaxVampireFlightDistance());
				bool flag = CGameManager.localPlayerInfo.disease.IsTechEvolved("shadow_portal");
				foreach (Country country3 in World.instance.countries)
				{
					LocalDisease localDisease2 = country3.GetLocalDisease(CGameManager.localPlayerInfo.disease);
					if (localDisease2 != null && localDisease2.castleState == ECastleState.CASTLE_ALIVE)
					{
						CountryView countryView2 = CInterfaceManager.instance.GetCountryView(country3.id);
						if (flag)
						{
							countryView2.BeginPulseBorders(Color.white, 1f);
						}
						if ((bool)countryView2.mpCastleObject)
						{
							countryView2.mpCastleObject.SetPortalActive(flag);
						}
					}
				}
				break;
			}
			case EHudMode.SendApeHorde:
			case EHudMode.SendApeColony:
				CInterfaceManager.instance.SetHighlightMode(Disease.EDiseaseType.SIMIAN_FLU);
				CInterfaceManager.instance.SetLineType(meHudMode);
				WorldMapController.instance.SetSelectedCountry();
				break;
			case EHudMode.Reanimate:
			case EHudMode.SelectHorde:
			case EHudMode.SelectUnscheduledFlight:
			case EHudMode.ImmuneShock:
			case EHudMode.InfectBoost:
			case EHudMode.LethalBoost:
				CSoundManager.instance.PlaySFX("aasuccess");
				break;
			case EHudMode.BloodRage:
			case EHudMode.SelectVampire:
			case EHudMode.CreateCastle:
				CInterfaceManager.instance.SetHighlightMode(Disease.EDiseaseType.VAMPIRE);
				CSoundManager.instance.PlaySFX("aasuccess");
				break;
			case EHudMode.ApeRampage:
			case EHudMode.SelectApeHorde:
			case EHudMode.ApeCreateColony:
				CInterfaceManager.instance.SetHighlightMode(Disease.EDiseaseType.SIMIAN_FLU);
				CSoundManager.instance.PlaySFX("aasuccess");
				break;
			case EHudMode.PlaceGem:
				CSoundManager.instance.PlaySFX("aasuccess");
				WorldMapController.instance.SetSelectedCountry();
				break;
			case EHudMode.MoveGem:
				WorldMapController.instance.SetSelectedCountry();
				break;
			default:
				if (CInterfaceManager.instance.TabMode == EHudTabMode.NORMAL)
				{
					CInterfaceManager.instance.SetHighlightMode(null);
				}
				break;
			}
			CInterfaceManager.instance.SetCountryHighlights();
			if (!CGameManager.IsMultiplayerGame)
			{
				CGameManager.pauseInterface = meHudMode != EHudMode.Normal;
				CGameManager.SetPaused((meHudMode != EHudMode.Normal && meHudMode != EHudMode.PlaceGem && meHudMode != EHudMode.MoveGem && meHudMode != EHudMode.SelectUnscheduledFlight && meHudMode != EHudMode.SendUnscheduledFlight && meHudMode != EHudMode.NukeStrike && meHudMode != EHudMode.ImmuneShock) || TutorialSystem.IsModuleActive(string.Empty));
			}
		}
	}

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
		}
	}

	public static void SetInstance()
	{
		(CUIManager.instance.GetScreen("HUDScreen") as CHUDScreen).SetInstanceToThis();
	}

	public void SetInstanceToThis()
	{
		instance = this;
	}

	public override void Initialise()
	{
		base.Initialise();
		mlNews = new List<IGame.NewsItem>();
		actionsZombieAnimator = actionsZombie.GetComponent<Animator>();
		multiPlayerPopupSubscreen = subScreens.Find((IGameSubScreen a) => a is CHUDMPPopupSubScreen) as CHUDMPPopupSubScreen;
		singlePlayerPopupSubscreen = subScreens.Find((IGameSubScreen a) => a is CHUDPopupSubScreen) as CHUDPopupSubScreen;
		popupSubscreen = singlePlayerPopupSubscreen;
		newsObject.onFinishMovement = BufferNews;
		Camera_Zoom.instance.RegisterScrollBar(mpZoomScroll);
		if ((bool)mpEndGameButton)
		{
			EventDelegate.Set(mpEndGameButton.onClick, ShowEndGameScreen);
		}
		EventDelegate.Set(mpZoomScroll.onChange, ZoomCamera);
		EventDelegate.Set(newsButton.onClick, newsHistory.ToggleNews);
		EventDelegate.Set(newsButtonExpanded.onClick, newsHistory.ToggleNews);
		EventDelegate.Set(Speed0Button.onClick, OnClickSetSpeed);
		EventDelegate.Set(Speed1Button.onClick, OnClickSetSpeed);
		EventDelegate.Set(Speed2Button.onClick, OnClickSetSpeed);
		EventDelegate.Set(Speed3Button.onClick, OnClickSetSpeed);
		speed0Toggle = Speed0Button.GetComponent<UIToggle>();
		speed1Toggle = Speed1Button.GetComponent<UIToggle>();
		speed2Toggle = Speed2Button.GetComponent<UIToggle>();
		speed3Toggle = Speed3Button.GetComponent<UIToggle>();
		EventDelegate.Set(pauseButton.onClick, GoToPause);
		CActionManager.instance.AddListener("INPUT_CONTINUE", PressContinue, base.gameObject, 1);
		CActionManager.instance.AddListener("INPUT_GOBACK", ClickReturn, base.gameObject);
		CActionManager.instance.AddListener("INPUT_EXIT", PressReturn, base.gameObject);
		CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
		CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
		CActionManager.instance.AddListener("INPUT_NEWS", newsHistory.ToggleNews, base.gameObject);
		inputSpeed1Action = delegate(CActionManager.ActionType type)
		{
			SetSpeed(type, 1);
		};
		inputSpeed2Action = delegate(CActionManager.ActionType type)
		{
			SetSpeed(type, 2);
		};
		inputSpeed3Action = delegate(CActionManager.ActionType type)
		{
			SetSpeed(type, 3);
		};
		CActionManager.instance.AddListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
		CActionManager.instance.AddListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
		CActionManager.instance.AddListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
		CActionManager.instance.AddListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
		CActionManager.instance.AddListener("SC_INPUT_SPEED_INC", IncreaseSpeed, base.gameObject);
		CActionManager.instance.AddListener("SC_INPUT_SPEED_DEC", DecreaseSpeed, base.gameObject);
		CActionManager.instance.AddListener("SC_INPUT_OPEN_PAUSE_MENU", GoToPause, base.gameObject);
		newsHistory.Init();
		TutorialSystem.RegisterInterface(this);
		dnaCountForTutorial11A = int.MaxValue;
	}

	public override void Setup()
	{
		base.Setup();
		hasPlayedLoopingCureSound = false;
		newsObject.offset = newsOffset.transform.localPosition.x - 200f;
		activePopup = null;
		mlNews.Clear();
		newsHistory.Init();
		singlePlayerPopupSubscreen.SetActive(b: false);
		multiPlayerPopupSubscreen.SetActive(b: false);
		if ((bool)mpEndGameButton)
		{
			mpEndGameButton.gameObject.SetActive(value: false);
		}
		speedControlsContainer.SetActive(value: true);
		if (CGameManager.IsMultiplayerGame)
		{
			popupSubscreen = multiPlayerPopupSubscreen;
			Vector3 localPosition = speed0Toggle.transform.parent.localPosition;
			localPosition.x = -152f;
			speed0Toggle.transform.parent.localPosition = localPosition;
			bool active = CGameManager.IsCoopMPGame || CGameManager.IsAIGame;
			speed2Toggle.gameObject.SetActive(active);
			speed3Toggle.gameObject.SetActive(active);
			if (CGameManager.IsCoopMPGame)
			{
				geneticDominanceBar.transform.parent.gameObject.SetActive(value: false);
				coopBar.transform.parent.gameObject.SetActive(value: true);
				coopBar.ResetBuffs();
				coopLabBar.gameObject.SetActive(value: true);
				coopLabBar.Setup();
			}
			else if (CGameManager.IsVersusMPGame)
			{
				if (!CGameManager.IsAIGame)
				{
					localPosition = speed0Toggle.transform.parent.localPosition;
					localPosition.x += 81f;
					speed0Toggle.transform.parent.localPosition = localPosition;
				}
				coopBar.transform.parent.gameObject.SetActive(value: false);
				coopLabBar.gameObject.SetActive(value: false);
				geneticDominanceBar.transform.parent.gameObject.SetActive(value: true);
				geneticDominanceBar.ResetBuffs();
			}
			if (!chatOverlayPfb)
			{
				return;
			}
			if (chatOverlay != null)
			{
				UnityEngine.Object.Destroy(chatOverlay.gameObject);
			}
			if (!CGameManager.IsAIGame)
			{
				chatOverlay = UnityEngine.Object.Instantiate(chatOverlayPfb);
				chatOverlay.transform.parent = chatHolder;
				chatOverlay.transform.localPosition = Vector3.zero;
				chatOverlay.transform.localScale = Vector3.one;
				CCountrySelect cCountrySelect = (CCountrySelect)CUIManager.instance.GetScreen("StartCountryScreen");
				if (cCountrySelect != null)
				{
					chatOverlay.Init(CGameManager.game, isShowChatItemBG: false, cCountrySelect.chatOverlay.isOpen, cCountrySelect.chatOverlay.scrollIndex, cCountrySelect.chatOverlay.chatIpt.value);
				}
				else
				{
					chatOverlay.Init(CGameManager.game, isShowChatItemBG: false, isInitOpen: false, 0, string.Empty);
				}
			}
		}
		else
		{
			popupSubscreen = singlePlayerPopupSubscreen;
		}
	}

	public void SetEnable(bool enabled)
	{
		Animator component = GetComponent<Animator>();
		if (component != null)
		{
			if (enabled)
			{
				component.SetTrigger("Default");
			}
			else
			{
				component.SetTrigger("MP_Endgame");
			}
		}
	}

	public void Default()
	{
		if (CInterfaceManager.instance.HoverCountry != null)
		{
			CInterfaceManager.instance.HoverCountry.SetSelected(CountryView.EOverlayState.OFF);
			CInterfaceManager.instance.HoverCountry = null;
		}
		abilitySubscreen.AbilityExit();
		if (HudInterfaceMode == EHudMode.PlaceGem)
		{
			gemSubscreen.AbilityExit();
		}
		if (HudInterfaceMode == EHudMode.MoveGem)
		{
			CInterfaceManager.instance.CancelGem();
		}
		WorldMapController.instance.SetSelectedCountry();
		HudInterfaceMode = EHudMode.Normal;
	}

	private void OnClickSetSpeed()
	{
		IntObject component = UIButton.current.gameObject.GetComponent<IntObject>();
		if (component != null)
		{
			if (!CGameManager.IsMultiplayerGame && component.intVal > 0)
			{
				CGameManager.SetPaused(state: false, forced: true);
			}
			SetSpeed(component.intVal);
		}
	}

	private void SetSpeed(CActionManager.ActionType type, int speed)
	{
		if (type == CActionManager.ActionType.START)
		{
			SetSpeed(speed);
		}
	}

	private void ToggleSpeed(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START && (!CUIManager.instance.GetOpenOverlay(out var overlay) || overlay.GetType() != typeof(MultiplayerResultOverlay)))
		{
			if (CGameManager.game.WantedSpeed == 0)
			{
				CGameManager.SetPaused(state: false, forced: true);
				SetSpeed(lastNonZeroSpeed);
			}
			else
			{
				SetSpeed(0);
			}
		}
	}

	private void IncreaseSpeed(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START && (!CUIManager.instance.GetOpenOverlay(out var overlay) || overlay.GetType() != typeof(MultiplayerResultOverlay)))
		{
			if (CGameManager.game.WantedSpeed == 0)
			{
				CGameManager.SetPaused(state: false, forced: true);
				SetSpeed(1);
			}
			else
			{
				SetSpeed(Mathf.Min(CGameManager.game.WantedSpeed + 1, 3));
			}
		}
	}

	private void DecreaseSpeed(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START && (!CUIManager.instance.GetOpenOverlay(out var overlay) || overlay.GetType() != typeof(MultiplayerResultOverlay)))
		{
			if (CGameManager.game.WantedSpeed <= 1)
			{
				SetSpeed(0);
			}
			else
			{
				SetSpeed(CGameManager.game.WantedSpeed - 1);
			}
		}
	}

	private void SetSpeed(int speed)
	{
		if (CUIManager.instance.GetOpenOverlay(out var overlay) && overlay.GetType() == typeof(MultiplayerResultOverlay))
		{
			return;
		}
		if (TutorialSystem.IsModuleActive("7B") || TutorialSystem.IsModuleActive("8A") || TutorialSystem.IsModuleActive("9A"))
		{
			PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
			pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
		}
		if (CGameManager.IsMultiplayerGame || CGameManager.game.WantedSpeed != speed)
		{
			if (!CGameManager.IsVersusMPGame)
			{
				CGameManager.lastSpeed = speed;
			}
			if (speed != 0)
			{
				lastNonZeroSpeed = speed;
			}
			CInterfaceManager.instance.SetGameSpeed(speed);
		}
	}

	private void PressContinue(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			if ((bool)GetActiveSubScreen("popup"))
			{
				ClosePopup();
			}
			else if (chatOverlay != null)
			{
				chatOverlay.Toggle();
			}
		}
	}

	public void AutoCloseChat()
	{
		if (chatOverlay != null)
		{
			chatOverlay.Hide();
		}
	}

	private void PressReturn(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			if ((bool)GetActiveSubScreen("popup"))
			{
				ClosePopup();
			}
			else if (newsHistory.isActive)
			{
				newsHistory.ToggleNews();
			}
			else if (HudInterfaceMode != EHudMode.Normal)
			{
				CInterfaceManager.instance.TargetBubbleCancel();
			}
			else if (!CUIManager.instance.IsActiveOverlay("ConfirmOverlay"))
			{
				GoToPause();
			}
		}
	}

	private void ClickReturn(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START && (bool)GetActiveSubScreen("popup"))
		{
			ClosePopup();
		}
	}

	private void GoToDisease(CActionManager.ActionType type)
	{
		if (type != 0 || (CUIManager.instance.GetOpenOverlay(out var overlay) && overlay.GetType() == typeof(MultiplayerResultOverlay)))
		{
			return;
		}
		if (CGameManager.gameType == IGame.GameType.Tutorial)
		{
			if (TutorialSystem.IsModuleActive("6A") || TutorialSystem.IsModuleActive("11B"))
			{
				PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
				pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
			}
			dnaCountForTutorial11A = int.MaxValue;
			CUIManager.instance.WaitForFrame(CUIManager.instance.OpenDiseaseScreen);
		}
		else
		{
			CUIManager.instance.OpenDiseaseScreen();
		}
	}

	private void GoToWorld(CActionManager.ActionType type)
	{
		if (type != 0 || (CUIManager.instance.GetOpenOverlay(out var overlay) && overlay.GetType() == typeof(MultiplayerResultOverlay)))
		{
			return;
		}
		if (CGameManager.gameType == IGame.GameType.Tutorial)
		{
			if (TutorialSystem.IsModuleActive("19B"))
			{
				PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
				pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
			}
			CUIManager.instance.WaitForFrame(CUIManager.instance.OpenWorldScreen);
		}
		else if (CInterfaceManager.instance.SelectedCountryView != null && CSteamControllerManager.instance.controllerActive)
		{
			CUIManager.instance.OpenCountryScreen();
		}
		else
		{
			CUIManager.instance.OpenWorldScreen();
		}
	}

	private void GoToPause()
	{
		GoToPause(CActionManager.ActionType.START);
	}

	private void GoToPause(CActionManager.ActionType actionType)
	{
		if (actionType == CActionManager.ActionType.START)
		{
			if (CGameManager.IsMultiplayerGame)
			{
				CUIManager.instance.OpenMultiplayerPauseScreen();
			}
			else
			{
				CUIManager.instance.OpenPauseScreen();
			}
		}
	}

	public override void SetActive(bool isActive)
	{
		base.SetActive(isActive);
		if (CGameManager.gameType != IGame.GameType.Tutorial)
		{
			diseaseBoxButtonChoose.gameObject.SetActive(isActive);
			diseaseScreenButton.gameObject.SetActive(isActive);
			worldBoxButtonChoose.gameObject.SetActive(isActive);
			worldScreenButton.gameObject.SetActive(isActive);
			countryContextButton.gameObject.SetActive(isActive);
		}
		if (isActive)
		{
			instance = this;
			SetEnable(enabled: true);
			diseaseHUDSubView.SetActive(isActive);
			worldHUDSubView.SetActive(isActive);
			if (activePopup != null)
			{
				ShowPopup(activePopup);
			}
			HudInterfaceMode = EHudMode.Normal;
			dnaIncreaseLabel.gameObject.SetActive(value: false);
			dnaDecreaseLabel.gameObject.SetActive(value: false);
			actionsZombieAnimator.SetTrigger("Start");
			SetActiveSubScreen(contextSubscreen);
			lastDna = CInterfaceManager.instance.localPlayerDisease.evoPoints;
			DisplayCurrentContext();
			Refresh();
			if (CGameManager.localPlayerInfo.disease.cureCompletePerc >= 1f)
			{
				CureCompleteAnimation();
			}
			else if (timesToPlay > 0)
			{
				PlayCureThresholdAnimation(CGameManager.localPlayerInfo.disease.cureCompletePerc);
			}
			if (!CGameManager.IsMultiplayerGame)
			{
				SetButtonState(CGameManager.game.WantedSpeed);
			}
			if (CNetworkManager.network != null && CGameManager.IsMultiplayerGame && CNetworkManager.network.NumberOfConnectedPlayers >= 1)
			{
				CUIManager.instance.ShowOverlay("Multiplayer_Data_Overlay", -1f);
				CUIManager.instance.ShowOverlay("Multiplayer_Events", -1f);
				multiplayerDataOverlay = (MultiplayerData_Overlay)CUIManager.instance.GetOverlay("Multiplayer_Data_Overlay");
			}
		}
		else
		{
			if (meHudMode != 0 && meHudMode != EHudMode.Normal)
			{
				CInterfaceManager.instance.TargetBubbleCancel();
			}
			if (World.instance != null && World.instance.gameEnded && CInterfaceManager.instance.resultOverlay != null)
			{
				CInterfaceManager.instance.resultOverlay.Continue();
			}
			CUIManager.instance.HideOverlay("Multiplayer_Data_Overlay", -1f);
			CUIManager.instance.HideOverlay("Multiplayer_Events", -1f);
		}
		if (CGameManager.game != null)
		{
			CGameManager.pauseHud = !isActive;
			if (CGameManager.gameType == IGame.GameType.Tutorial)
			{
				if (!isActive)
				{
					tutorialPauseState = CGameManager.game.IsPaused;
					CGameManager.SetPaused(!isActive);
				}
				else
				{
					CGameManager.SetPaused(tutorialPauseState);
				}
			}
			else if (!CGameManager.IsMultiplayerGame)
			{
				CGameManager.SetPaused(!isActive);
			}
		}
		network = CNetworkManager.network as CNetworkSteam;
	}

	public override void Refresh()
	{
		base.Refresh();
		Disease disease = CNetworkManager.network.LocalPlayerInfo.disease;
		SetDNAPoints(disease.evoPoints);
		SetCurePercent(Mathf.Clamp01(disease.cureCompletePercent));
		SetDay(disease.turnNumber);
		MultiPlayerDataUpdate();
		if (CGameManager.IsVersusMPGame)
		{
			geneticDominanceBar.Refresh();
		}
		else if (CGameManager.IsCoopMPGame)
		{
			coopBar.Refresh();
			coopLabBar.Refresh();
		}
	}

	public void MPGameEnded(MultiplayerResultOverlay.MultiplayerResult result)
	{
		coopLabBar.gameObject.SetActive(value: false);
		mpEndGameButton.gameObject.SetActive(value: true);
		mpEndGameTitle.gameObject.SetActive(value: true);
		switch (result)
		{
		case MultiplayerResultOverlay.MultiplayerResult.Win:
			mpEndGameTitle.text = CLocalisationManager.GetText("MP_Endgame_Win");
			break;
		case MultiplayerResultOverlay.MultiplayerResult.Draw:
			mpEndGameTitle.text = CLocalisationManager.GetText("MP_Endgame_Draw");
			break;
		case MultiplayerResultOverlay.MultiplayerResult.Lose:
			mpEndGameTitle.text = CLocalisationManager.GetText("MP_Endgame_Loss");
			break;
		}
	}

	private void MultiPlayerDataUpdate()
	{
		if (!(multiplayerDataOverlay != null) || !(CNetworkManager.network != null) || !CGameManager.IsMultiplayerGame || CNetworkManager.network.NumberOfConnectedPlayers < 1)
		{
			return;
		}
		CountryView selectedCountryView = CInterfaceManager.instance.SelectedCountryView;
		StringBuilder stringBuilder = new StringBuilder();
		if (selectedCountryView != null)
		{
			Country country = selectedCountryView.GetCountry();
			stringBuilder.AppendLine("Country: " + country.name);
			stringBuilder.AppendLine("Original Population: " + country.originalPopulation);
		}
		else
		{
			stringBuilder.AppendLine("World");
			stringBuilder.AppendLine(string.Empty);
		}
		stringBuilder.AppendLine("Healthy: " + MPPlayerData.GetHealthy() + " [" + MPPlayerData.GetHealthyPercentage().ToString("f2") + "%]");
		stringBuilder.AppendLine("Dead: " + MPPlayerData.GetDeadTotal() + " [" + MPPlayerData.GetDeadTotalPercentage().ToString("f2") + "%]");
		stringBuilder.AppendLine("---");
		foreach (Disease disease in World.instance.diseases)
		{
			stringBuilder.AppendLine(MPPlayerData.GetPlayerDiseaseName(disease) + "'s total infected: " + MPPlayerData.GetPlayerTotalInfected(disease).ToString("N0") + " [" + MPPlayerData.GetPlayerTotalInfectedPercentage(disease).ToString("f2") + "%]");
			stringBuilder.AppendLine(MPPlayerData.GetPlayerDiseaseName(disease) + "'s single infected: " + MPPlayerData.GetPlayerSingleInfected(disease).ToString("N0") + " [" + MPPlayerData.GetPlayerSingleInfectedPercentage(disease).ToString("f2") + "%]");
			stringBuilder.AppendLine(MPPlayerData.GetPlayerDiseaseName(disease) + "'s dead: " + MPPlayerData.GetPlayerDead(disease) + " [" + MPPlayerData.GetPlayerDeadPercentage(disease).ToString("f2") + "%]");
			stringBuilder.AppendLine("---");
		}
		stringBuilder.AppendLine("Joint Infected" + MPPlayerData.GetJointInfected().ToString("N0") + " [" + MPPlayerData.GetJointInfectedPercentage().ToString("f2") + "%]");
		multiplayerDataOverlay.playerLabels[0].SetText(stringBuilder.ToString());
	}

	public override void OnCountryHover(CountryView cv, Vector3 hit)
	{
		switch (meHudMode)
		{
		case EHudMode.Reanimate:
		case EHudMode.SelectHorde:
		case EHudMode.ApeRampage:
		case EHudMode.SelectApeHorde:
		case EHudMode.ApeCreateColony:
		case EHudMode.SelectUnscheduledFlight:
		case EHudMode.ImmuneShock:
		case EHudMode.BenignMimic:
		case EHudMode.InfectBoost:
		case EHudMode.LethalBoost:
		case EHudMode.BloodRage:
		case EHudMode.SelectVampire:
		case EHudMode.CreateCastle:
		{
			bool flag2 = false;
			if (CInterfaceManager.instance.HoverCountry != null)
			{
				if (CInterfaceManager.instance.IsValidHoverState(meHudMode, CInterfaceManager.instance.HoverCountry))
				{
					CInterfaceManager.instance.HoverCountry.SetSelected(CountryView.EOverlayState.VALID);
				}
				else
				{
					CInterfaceManager.instance.HoverCountry.SetSelected(CountryView.EOverlayState.OFF);
				}
			}
			CInterfaceManager.instance.HoverCountry = cv;
			ECursorMode eCursorMode2;
			if (CInterfaceManager.instance.HoverCountry == null)
			{
				eCursorMode2 = ECursorMode.NORMAL;
				contextSubscreen.SetContextWorld();
			}
			else
			{
				if (flag2 = CInterfaceManager.instance.IsValidHoverState(meHudMode, CInterfaceManager.instance.HoverCountry))
				{
					eCursorMode2 = ((!Input.GetMouseButton(0) && !CSteamControllerManager.instance.GetAction(ESteamControllerDigitalAction.main_select)) ? ECursorMode.HOVER : ECursorMode.CLICK);
					flag2 = true;
				}
				else
				{
					eCursorMode2 = ECursorMode.NORMAL;
				}
				CInterfaceManager.instance.HoverCountry.SetSelected(flag2 ? CountryView.EOverlayState.SELECTED : CountryView.EOverlayState.OFF);
				contextSubscreen.SetContextCountry(cv.GetCountry());
			}
			if (eCursorMode2 != CInterfaceManager.instance.cursorMode)
			{
				CInterfaceManager.instance.SetCursorMode(eCursorMode2);
			}
			break;
		}
		case EHudMode.Neurax:
		case EHudMode.SendHorde:
		case EHudMode.SendApeHorde:
		case EHudMode.SendApeColony:
		case EHudMode.SendUnscheduledFlight:
		case EHudMode.NukeStrike:
		case EHudMode.SendVampire:
		{
			bool flag3 = false;
			if (meHudMode == EHudMode.SendVampire && CInterfaceManager.instance.localPlayerDisease.castleReturnSpeed > 0f)
			{
				for (int i = 0; i < World.instance.countries.Count; i++)
				{
					Country country = World.instance.countries[i];
					if (country.GetLocalDisease(CInterfaceManager.instance.localPlayerDisease).castleState == ECastleState.CASTLE_ALIVE)
					{
						CInterfaceManager.instance.GetCountryView(country.id).SetSelected(CountryView.EOverlayState.PORTAL_TARGET);
					}
				}
			}
			if (CInterfaceManager.instance.HoverCountry != null)
			{
				if (CInterfaceManager.instance.IsValidHoverState(meHudMode, CInterfaceManager.instance.HoverCountry))
				{
					CInterfaceManager.instance.HoverCountry.SetSelected(CountryView.EOverlayState.VALID);
				}
				else
				{
					CInterfaceManager.instance.HoverCountry.SetSelected(CountryView.EOverlayState.OFF);
				}
			}
			CInterfaceManager.instance.HoverCountry = cv;
			ECursorMode eCursorMode3;
			if (CUIManager.instance.IsHovering())
			{
				eCursorMode3 = ECursorMode.NORMAL;
				contextSubscreen.SetContextWorld();
				CInterfaceManager.instance.StopSpline();
			}
			else
			{
				CountryView mpTargetBubbleStart2 = CInterfaceManager.instance.mpTargetBubbleStart;
				CountryView hoverCountry2 = GetHoverCountry(meHudMode, mpTargetBubbleStart2, CInterfaceManager.instance.HoverCountry, CInterfaceManager.instance.splineStartPosition, hit, meHudMode == EHudMode.SendApeColony);
				if (flag3 = CInterfaceManager.instance.IsValidHoverState(meHudMode, mpTargetBubbleStart2, hoverCountry2))
				{
					eCursorMode3 = ((!Input.GetMouseButton(0) && !CSteamControllerManager.instance.GetAction(ESteamControllerDigitalAction.main_select)) ? ECursorMode.HOVER : ECursorMode.CLICK);
					if (CInterfaceManager.instance.HoverCountry == hoverCountry2)
					{
						Color color = CGameManager.game.GetColourSet(CGameManager.localPlayerInfo.disease.id).lineColour;
						if (CGameManager.IsCoopMPGame)
						{
							Country country2 = mpTargetBubbleStart2.GetCountry();
							LocalDisease localDisease = country2.GetLocalDisease(CInterfaceManager.instance.localPlayerDisease);
							LocalDisease localDisease2 = ((localDisease != country2.localDiseases[0]) ? country2.localDiseases[0] : country2.localDiseases[1]);
							color = ((localDisease.allInfected < localDisease2.allInfected) ? CGameManager.game.GetColourSet(localDisease2.disease.id).lineColour : CGameManager.game.GetColourSet(localDisease.disease.id).lineColour);
						}
						CInterfaceManager.instance.SetSplineRenderer(hit, color, meHudMode == EHudMode.Neurax);
					}
					else
					{
						CInterfaceManager.instance.SetSplineRenderer(hit, CInterfaceManager.instance.colorLineDisabled, meHudMode == EHudMode.Neurax);
					}
				}
				else
				{
					eCursorMode3 = ECursorMode.NORMAL;
					CInterfaceManager.instance.SetSplineRenderer(hit, CInterfaceManager.instance.colorLineDisabled, meHudMode == EHudMode.Neurax);
				}
				CInterfaceManager.instance.HoverCountry = hoverCountry2;
				if (hoverCountry2 != null)
				{
					contextSubscreen.SetContextCountry(hoverCountry2.GetCountry());
					hoverCountry2.SetSelected(flag3 ? CountryView.EOverlayState.SELECTED : CountryView.EOverlayState.OFF);
				}
				else
				{
					contextSubscreen.SetContextWorld();
				}
			}
			if (eCursorMode3 != CInterfaceManager.instance.cursorMode)
			{
				CInterfaceManager.instance.SetCursorMode(eCursorMode3);
			}
			break;
		}
		case EHudMode.PlaceGem:
		case EHudMode.MoveGem:
		{
			bool flag = false;
			if (CInterfaceManager.instance.HoverCountry != null)
			{
				if (CInterfaceManager.instance.IsValidHoverState(meHudMode, CInterfaceManager.instance.HoverCountry))
				{
					CInterfaceManager.instance.HoverCountry.SetSelected(CountryView.EOverlayState.VALID);
				}
				else
				{
					CInterfaceManager.instance.HoverCountry.SetSelected(CountryView.EOverlayState.OFF);
				}
			}
			CInterfaceManager.instance.HoverCountry = cv;
			ECursorMode eCursorMode = ECursorMode.NORMAL;
			if (CUIManager.instance.IsHovering())
			{
				eCursorMode = ECursorMode.NORMAL;
				contextSubscreen.SetContextWorld();
			}
			else
			{
				CountryView mpTargetBubbleStart = CInterfaceManager.instance.mpTargetBubbleStart;
				CountryView hoverCountry = GetHoverCountry(meHudMode, mpTargetBubbleStart, CInterfaceManager.instance.HoverCountry, CInterfaceManager.instance.splineStartPosition, hit, meHudMode == EHudMode.SendApeColony);
				if (meHudMode == EHudMode.MoveGem)
				{
					Vector3 position = Vector3.zero;
					Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
					if (Physics.Raycast(ray, out var hitInfo, float.PositiveInfinity, 1))
					{
						position = hitInfo.point;
					}
					if (flag = CInterfaceManager.instance.IsValidHoverState(meHudMode, mpTargetBubbleStart, hoverCountry))
					{
						eCursorMode = ((!Input.GetMouseButton(0) && !CSteamControllerManager.instance.GetAction(ESteamControllerDigitalAction.main_select)) ? ECursorMode.HOVER : ECursorMode.CLICK);
						CInterfaceManager.instance.movingGem.transform.position = position;
					}
					else
					{
						eCursorMode = ECursorMode.NORMAL;
						CInterfaceManager.instance.movingGem.transform.position = position;
					}
				}
				else if (flag = CInterfaceManager.instance.IsValidHoverState(meHudMode, mpTargetBubbleStart, hoverCountry))
				{
					eCursorMode = ((!Input.GetMouseButton(0) && !CSteamControllerManager.instance.GetAction(ESteamControllerDigitalAction.main_select)) ? ECursorMode.HOVER : ECursorMode.CLICK);
				}
				CInterfaceManager.instance.HoverCountry = hoverCountry;
				if (hoverCountry != null)
				{
					contextSubscreen.SetContextCountry(hoverCountry.GetCountry());
					hoverCountry.SetSelected(flag ? CountryView.EOverlayState.SELECTED : CountryView.EOverlayState.OFF);
				}
				else
				{
					contextSubscreen.SetContextWorld();
				}
			}
			if (eCursorMode != CInterfaceManager.instance.cursorMode)
			{
				CInterfaceManager.instance.SetCursorMode(eCursorMode);
			}
			break;
		}
		}
	}

	public override void OnCountryClick(CountryView clickedCountryView, Vector3 hit, bool downCountrySameAsUp)
	{
		if ((Camera_Zoom.instance.IsScrolling && CUIManager.instance.IsHovering()) || (CGameManager.game.CurrentGameState != IGame.GameState.EndGame && CGameManager.game.CurrentGameState != IGame.GameState.InProgress) || (CGameManager.gameType == IGame.GameType.Tutorial && TutorialSystem.IsModuleSectionActive("Evolving a Tech")) || TutorialSystem.IsModuleSectionActive("Controlling Time/Pausing") || TutorialSystem.IsModuleSectionActive("Infecting New Country") || TutorialSystem.IsModuleSectionActive("Country Info") || TutorialSystem.IsModuleSectionActive("ZoomIn/Out") || TutorialSystem.IsModuleSectionActive("News Screen") || TutorialSystem.IsModuleSectionActive("World/Cure") || TutorialSystem.IsModuleSectionActive("Free Play"))
		{
			return;
		}
		if (meHudMode != EHudMode.SendVampire)
		{
			WorldMapController.instance.SetSelectedCountry(clickedCountryView);
			CInterfaceManager.instance.UpdateCountryState();
		}
		if (HudInterfaceMode != EHudMode.Normal && CGameManager.game.CurrentGameState != IGame.GameState.InProgress)
		{
			HudInterfaceMode = EHudMode.Normal;
		}
		EHudMode eHudMode = meHudMode;
		if (eHudMode != EHudMode.SendHorde && (clickedCountryView == null || !downCountrySameAsUp))
		{
			return;
		}
		switch (meHudMode)
		{
		case EHudMode.Normal:
		{
			bool flag = false;
			if (clickedCountryView == CInterfaceManager.instance.SelectedCountryView)
			{
				if (Time.realtimeSinceStartup - lastCountryClick < 0.3f)
				{
					flag = true;
					lastCountryClick = -1f;
				}
				else
				{
					lastCountryClick = Time.realtimeSinceStartup;
				}
			}
			else
			{
				lastCountryClick = -1f;
			}
			if (flag && (CGameManager.gameType != IGame.GameType.Tutorial || TutorialSystem.IsModuleComplete("6A")) && !TutorialSystem.IsModuleSectionActive("Controlling Time/Pausing") && !TutorialSystem.IsModuleSectionActive("Evolving a Tech") && !TutorialSystem.IsModuleSectionActive("Infecting New Country") && !TutorialSystem.IsModuleSectionActive("Free Play") && !TutorialSystem.IsModuleSectionActive("ZoomIn/Out") && !TutorialSystem.IsModuleSectionActive("News Screen") && !TutorialSystem.IsModuleSectionActive("World/Cure") && !TutorialSystem.IsModuleSectionActive("Country Info"))
			{
				CUIManager.instance.OpenCountryScreen();
			}
			break;
		}
		case EHudMode.Reanimate:
			if (clickedCountryView != null && CInterfaceManager.instance.IsValidHoverState(meHudMode, clickedCountryView))
			{
				Disease disease10 = CGameManager.localPlayerInfo.disease;
				long num = CGameManager.game.Reanimate(clickedCountryView.GetCountry(), disease10);
				if (num > 0)
				{
					SetDNAPoints(disease10.evoPoints);
					CInterfaceManager.instance.SetNecroaDisplay(num, hit);
					clickedCountryView.ReanimateEffect(num);
					abilitySubscreen.UseAbility(EAbilityType.reanimate);
					HudInterfaceMode = EHudMode.Normal;
				}
			}
			break;
		case EHudMode.ImmuneShock:
			if (clickedCountryView != null && CInterfaceManager.instance.IsValidHoverState(meHudMode, clickedCountryView))
			{
				Disease disease4 = CGameManager.localPlayerInfo.disease;
				int activeAbilityCost4 = CGameManager.GetActiveAbilityCost(EAbilityType.immune_shock, disease4);
				if (disease4.evoPoints >= activeAbilityCost4)
				{
					CGameManager.game.ImmuneShock(clickedCountryView.GetCountry().id, hit, CGameManager.localPlayerInfo);
					abilitySubscreen.UseAbility(EAbilityType.immune_shock);
					HudInterfaceMode = EHudMode.Normal;
				}
			}
			break;
		case EHudMode.BenignMimic:
			if (clickedCountryView != null && CInterfaceManager.instance.IsValidHoverState(meHudMode, clickedCountryView))
			{
				Disease disease14 = CGameManager.localPlayerInfo.disease;
				int activeAbilityCost11 = CGameManager.GetActiveAbilityCost(EAbilityType.benign_mimic, disease14);
				if (disease14.evoPoints >= activeAbilityCost11)
				{
					CGameManager.game.BenignMimic(clickedCountryView.GetCountry().id, hit, CGameManager.localPlayerInfo);
					abilitySubscreen.UseAbility(EAbilityType.benign_mimic);
					HudInterfaceMode = EHudMode.Normal;
				}
			}
			break;
		case EHudMode.InfectBoost:
			if (clickedCountryView != null && CInterfaceManager.instance.IsValidHoverState(meHudMode, clickedCountryView))
			{
				Disease disease11 = CGameManager.localPlayerInfo.disease;
				int activeAbilityCost9 = CGameManager.GetActiveAbilityCost(EAbilityType.infect_boost, disease11);
				if (disease11.evoPoints >= activeAbilityCost9)
				{
					CGameManager.game.InfectBoost(clickedCountryView.GetCountry().id, hit, CGameManager.localPlayerInfo);
					abilitySubscreen.UseAbility(EAbilityType.infect_boost);
					HudInterfaceMode = EHudMode.Normal;
				}
			}
			break;
		case EHudMode.LethalBoost:
			if (clickedCountryView != null && CInterfaceManager.instance.IsValidHoverState(meHudMode, clickedCountryView))
			{
				Disease disease6 = CGameManager.localPlayerInfo.disease;
				int activeAbilityCost6 = CGameManager.GetActiveAbilityCost(EAbilityType.lethal_boost, disease6);
				if (disease6.evoPoints >= activeAbilityCost6)
				{
					CGameManager.game.LethalBoost(clickedCountryView.GetCountry().id, hit, CGameManager.localPlayerInfo);
					abilitySubscreen.UseAbility(EAbilityType.lethal_boost);
					HudInterfaceMode = EHudMode.Normal;
				}
			}
			break;
		case EHudMode.SelectHorde:
			if (clickedCountryView.GetCountry().totalZombie > 0)
			{
				CSoundManager.instance.PlaySFX("hordein");
				CInterfaceManager.instance.splineStartPosition = hit;
				CInterfaceManager.instance.mpTargetBubbleStart = clickedCountryView;
				HudInterfaceMode = EHudMode.SendHorde;
			}
			break;
		case EHudMode.SelectVampire:
		{
			Country country2 = clickedCountryView.GetCountry();
			Disease disease9 = CGameManager.localPlayerInfo.disease;
			if (country2.GetLocalDisease(disease9).zombie > 0)
			{
				Vampire closestVampire = disease9.GetClosestVampire(country2, hit);
				if (closestVampire != null)
				{
					CSoundManager.instance.PlaySFX("vampire_move_bubble");
					CInterfaceManager.instance.splineStartPosition = closestVampire.currentPosition.Value;
					CInterfaceManager.instance.mpTargetBubbleStart = clickedCountryView;
					HudInterfaceMode = EHudMode.SendVampire;
				}
			}
			break;
		}
		case EHudMode.SendVampire:
		{
			CountryView mpTargetBubbleStart5 = CInterfaceManager.instance.mpTargetBubbleStart;
			CountryView hoverCountry5 = CInterfaceManager.instance.HoverCountry;
			Disease disease7 = CGameManager.localPlayerInfo.disease;
			int activeAbilityCost7 = CGameManager.GetActiveAbilityCost(EAbilityType.vampiretravel, disease7);
			if (hoverCountry5 != null && disease7.evoPoints >= activeAbilityCost7)
			{
				WorldMapController.instance.SetSelectedCountry(hoverCountry5);
				CInterfaceManager.instance.UpdateCountryState();
				CInterfaceManager.instance.TargetBubbleSuccess(hoverCountry5, hit);
				CGameManager.game.CreateVampireVehicle(mpTargetBubbleStart5.GetCountry(), hoverCountry5.GetCountry(), disease7, CInterfaceManager.instance.splineStartPosition, CInterfaceManager.instance.splineEndPosition);
				SetDNAPoints(disease7.evoPoints);
				CSoundManager.instance.PlaySFX("vampire_move_release");
				abilitySubscreen.UseAbility(EAbilityType.vampiretravel);
				CInterfaceManager.instance.UpdateVampires();
				CGameManager.game.ForceSpawnVehicles();
			}
			break;
		}
		case EHudMode.CreateCastle:
		{
			Disease disease15 = CGameManager.localPlayerInfo.disease;
			if (clickedCountryView != null && CInterfaceManager.instance.IsValidHoverState(meHudMode, clickedCountryView))
			{
				int activeAbilityCost12 = CGameManager.GetActiveAbilityCost(EAbilityType.castle, disease15);
				if (disease15.evoPoints >= activeAbilityCost12)
				{
					CGameManager.game.CreateCastle(clickedCountryView.GetCountry(), disease15, hit);
					SetDNAPoints(disease15.evoPoints);
					CSoundManager.instance.PlaySFX("lair_created");
					abilitySubscreen.UseAbility(EAbilityType.castle);
					HudInterfaceMode = EHudMode.Normal;
				}
			}
			break;
		}
		case EHudMode.BloodRage:
		{
			Disease disease8 = CGameManager.localPlayerInfo.disease;
			int activeAbilityCost8 = CGameManager.GetActiveAbilityCost(EAbilityType.bloodrage, disease8);
			if (clickedCountryView != null && disease8.evoPoints >= activeAbilityCost8 && CInterfaceManager.instance.IsValidHoverState(meHudMode, clickedCountryView))
			{
				CGameManager.game.UseBloodRage(clickedCountryView, CGameManager.localPlayerInfo.disease);
				SetDNAPoints(disease8.evoPoints);
				if (clickedCountryView.GetCountry().GetLocalDisease(disease8).consumeFlag > 0)
				{
					CSoundManager.instance.PlaySFX("bloodrage_start");
				}
				abilitySubscreen.UseAbility(EAbilityType.bloodrage);
				HudInterfaceMode = EHudMode.Normal;
			}
			break;
		}
		case EHudMode.ApeRampage:
		{
			Disease disease2 = CGameManager.localPlayerInfo.disease;
			int activeAbilityCost2 = CGameManager.GetActiveAbilityCost(EAbilityType.rampage, disease2);
			if (clickedCountryView != null && disease2.evoPoints >= activeAbilityCost2 && CInterfaceManager.instance.IsValidHoverState(meHudMode, clickedCountryView))
			{
				CGameManager.game.UseApeRampage(clickedCountryView, CGameManager.localPlayerInfo.disease);
				SetDNAPoints(disease2.evoPoints);
				CSoundManager.instance.PlaySFX("ape_rampage");
				abilitySubscreen.UseAbility(EAbilityType.rampage);
				HudInterfaceMode = EHudMode.Normal;
			}
			break;
		}
		case EHudMode.ApeCreateColony:
		{
			Disease disease13 = CGameManager.localPlayerInfo.disease;
			if (clickedCountryView != null && CInterfaceManager.instance.IsValidHoverState(meHudMode, clickedCountryView))
			{
				int activeAbilityCost10 = CGameManager.GetActiveAbilityCost(EAbilityType.create_colony, disease13);
				if (disease13.evoPoints >= activeAbilityCost10)
				{
					CGameManager.game.CreateApeColony(clickedCountryView.GetCountry(), disease13, hit);
					SetDNAPoints(disease13.evoPoints);
					CSoundManager.instance.PlaySFX("ape_colony_created");
					abilitySubscreen.UseAbility(EAbilityType.create_colony);
					HudInterfaceMode = EHudMode.Normal;
				}
			}
			break;
		}
		case EHudMode.SelectApeHorde:
		{
			Country country3 = clickedCountryView.GetCountry();
			LocalDisease localDisease2 = CGameManager.localPlayerInfo.disease.GetLocalDisease(country3);
			if (localDisease2.apeInfectedPopulation > 0)
			{
				CGameManager.game.ClearExistingHorde(country3);
				CSoundManager.instance.PlaySFX("ape_move_bubble");
				if (country3.apeColonyPosition.HasValue)
				{
					CInterfaceManager.instance.splineStartPosition = country3.apeColonyPosition.Value;
					HudInterfaceMode = EHudMode.SendApeColony;
				}
				else
				{
					CInterfaceManager.instance.splineStartPosition = hit;
					HudInterfaceMode = EHudMode.SendApeHorde;
				}
				CInterfaceManager.instance.mpTargetBubbleStart = clickedCountryView;
			}
			break;
		}
		case EHudMode.SendHorde:
			if (CInterfaceManager.instance.mpTargetBubbleStart != clickedCountryView)
			{
				CountryView mpTargetBubbleStart3 = CInterfaceManager.instance.mpTargetBubbleStart;
				CountryView hoverCountry3 = GetHoverCountry(meHudMode, mpTargetBubbleStart3, clickedCountryView, CInterfaceManager.instance.splineStartPosition, hit, allowSameCountry: false);
				Disease disease3 = CGameManager.localPlayerInfo.disease;
				int activeAbilityCost3 = CGameManager.GetActiveAbilityCost(EAbilityType.zombie_horde, disease3);
				if (hoverCountry3 != null && disease3.evoPoints >= activeAbilityCost3)
				{
					World.instance.AddAchievement(EAchievement.A_FlashMob);
					CInterfaceManager.instance.TargetBubbleSuccess(hoverCountry3, hit);
					CGameManager.game.CreateZombieVehicle(mpTargetBubbleStart3.GetCountry(), hoverCountry3.GetCountry(), disease3, CInterfaceManager.instance.splineStartPosition, CInterfaceManager.instance.splineEndPosition);
					SetDNAPoints(disease3.evoPoints);
					CSoundManager.instance.PlaySFX("horderelease");
					abilitySubscreen.UseAbility(EAbilityType.zombie_horde);
				}
			}
			break;
		case EHudMode.SendApeHorde:
		case EHudMode.SendApeColony:
		{
			CountryView mpTargetBubbleStart2 = CInterfaceManager.instance.mpTargetBubbleStart;
			CountryView hoverCountry2 = GetHoverCountry(meHudMode, mpTargetBubbleStart2, clickedCountryView, CInterfaceManager.instance.splineStartPosition, hit, allowSameCountry: true);
			Disease disease = CGameManager.localPlayerInfo.disease;
			int activeAbilityCost = CGameManager.GetActiveAbilityCost(EAbilityType.move, disease);
			if (hoverCountry2 != null && disease.evoPoints >= activeAbilityCost)
			{
				SetDNAPoints(disease.evoPoints);
				CGameManager.game.CreateApeVehicle(mpTargetBubbleStart2.GetCountry(), hoverCountry2.GetCountry(), disease, CInterfaceManager.instance.splineStartPosition, hit);
				CInterfaceManager.instance.TargetBubbleSuccess(hoverCountry2, hit);
				CSoundManager.instance.PlaySFX("ape_move_release");
				abilitySubscreen.UseAbility(EAbilityType.move);
			}
			break;
		}
		case EHudMode.Neurax:
			if (clickedCountryView != null && CInterfaceManager.instance.mpTargetBubbleStart != clickedCountryView)
			{
				Country country4 = CInterfaceManager.instance.mpTargetBubbleStart.GetCountry();
				CInterfaceManager.instance.TargetBubbleSuccess(clickedCountryView, hit);
				CGameManager.game.CreateNeuraxVehicle(country4, clickedCountryView.GetCountry(), CGameManager.localPlayerInfo.disease, CInterfaceManager.instance.splineStartPosition, CInterfaceManager.instance.splineEndPosition);
			}
			break;
		case EHudMode.PlaceGem:
		{
			Disease disease12 = CGameManager.localPlayerInfo.disease;
			int gemCost = gemSubscreen.GetGemCost();
			if (clickedCountryView != null && disease12.evoPoints >= gemCost)
			{
				gemSubscreen.UseAbility(hit);
				SetDNAPoints(disease12.evoPoints);
				HudInterfaceMode = EHudMode.Normal;
			}
			break;
		}
		case EHudMode.MoveGem:
			CInterfaceManager.instance.DoGemPlace(clickedCountryView, hit);
			WorldMapController.instance.SetSelectedCountry();
			HudInterfaceMode = EHudMode.Normal;
			break;
		case EHudMode.SelectUnscheduledFlight:
		{
			Country country = clickedCountryView.GetCountry();
			LocalDisease localDisease = country.GetLocalDisease(CGameManager.localPlayerInfo.disease);
			if (localDisease.allInfected > 1000 || (CGameManager.IsCoopMPGame && country.localDiseases.Where((LocalDisease l_d) => l_d.allInfected > 1000).Count() > 0))
			{
				CSoundManager.instance.PlaySFX("neuraxin");
				CInterfaceManager.instance.splineStartPosition = hit;
				CInterfaceManager.instance.mpTargetBubbleStart = clickedCountryView;
				HudInterfaceMode = EHudMode.SendUnscheduledFlight;
			}
			break;
		}
		case EHudMode.SendUnscheduledFlight:
			if (CInterfaceManager.instance.mpTargetBubbleStart != clickedCountryView)
			{
				CountryView mpTargetBubbleStart4 = CInterfaceManager.instance.mpTargetBubbleStart;
				CountryView hoverCountry4 = GetHoverCountry(meHudMode, mpTargetBubbleStart4, clickedCountryView, CInterfaceManager.instance.splineStartPosition, hit, allowSameCountry: false);
				Disease disease5 = CGameManager.localPlayerInfo.disease;
				int activeAbilityCost5 = CGameManager.GetActiveAbilityCost(EAbilityType.unscheduled_flight, disease5);
				if (hoverCountry4 != null && disease5.evoPoints >= activeAbilityCost5)
				{
					CInterfaceManager.instance.TargetBubbleSuccess(hoverCountry4, hit);
					CGameManager.game.CreateUnscheduledFlight(mpTargetBubbleStart4.GetCountry(), hoverCountry4.GetCountry(), disease5, CInterfaceManager.instance.splineStartPosition, CInterfaceManager.instance.splineEndPosition);
					CSoundManager.instance.PlaySFX("neuraxrelease");
					SetDNAPoints(disease5.evoPoints);
					abilitySubscreen.UseAbility(EAbilityType.unscheduled_flight);
				}
			}
			break;
		case EHudMode.NukeStrike:
		{
			CInterfaceManager cInterfaceManager = CInterfaceManager.instance;
			CountryView mpTargetBubbleStart = CInterfaceManager.instance.mpTargetBubbleStart;
			if (clickedCountryView != null && clickedCountryView != mpTargetBubbleStart)
			{
				CountryView hoverCountry = GetHoverCountry(meHudMode, mpTargetBubbleStart, clickedCountryView, cInterfaceManager.splineStartPosition, hit, allowSameCountry: false);
				if (cInterfaceManager.nukeBubble != null)
				{
					World.instance.bonusIcons.Remove(cInterfaceManager.nukeBubble.mpBonus);
					cInterfaceManager.nukeBubble.mbBlocked = true;
					cInterfaceManager.nukeBubble.DoBubblePop(CNetworkManager.network.LocalPlayerInfo.disease);
				}
				CGameManager.game.CreateNukeLaunch(mpTargetBubbleStart.GetCountry(), hoverCountry.GetCountry(), CGameManager.localPlayerInfo.disease, cInterfaceManager.splineStartPosition, hit);
				CSoundManager.instance.PlaySFX("nuke_launch");
				abilitySubscreen.UseAbility(EAbilityType.nuke);
			}
			break;
		}
		}
	}

	private CountryView GetHoverCountry(EHudMode hudMode, CountryView cvFrom, CountryView cvTo, Vector3 mapStart, Vector3 mapHit, bool allowSameCountry)
	{
		if (hudMode == EHudMode.SendHorde)
		{
			Vector3 vector = mapStart;
			Vector3 vector2 = mapHit;
			vector.z -= 0.2f;
			vector2.z -= 0.7f;
			RaycastHit[] array = Physics.CapsuleCastAll(vector - Vector3.forward * 2f, vector2 - Vector3.forward * 2f, 0.01f, Vector3.forward, 5f, CInterfaceManager.instance.countryLayer);
			start = vector;
			end = vector2;
			CountryView countryView = null;
			float num = (vector2 - vector).magnitude;
			countryView = CInterfaceManager.instance.GetHoverCountry(setVar: false);
			int num2 = 0;
			for (int i = 0; i < array.Length; i++)
			{
				Collider collider = array[i].collider;
				CountryView component = collider.GetComponent<CountryView>();
				if (!(component == null) && (!(component == cvFrom) || allowSameCountry))
				{
					float num3 = Vector3.Distance(array[i].point, vector);
					num2++;
					if (num < 0f || num3 < num)
					{
						num = num3;
						countryView = component;
					}
				}
			}
			return countryView;
		}
		return cvTo;
	}

	private void OnDrawGizmos()
	{
		Vector3 vector = end - start;
		Gizmos.color = Color.red;
		for (int i = 0; i < 10; i++)
		{
			Gizmos.DrawWireSphere(start + Vector3.forward + i * vector / 10f, 0.05f);
			Gizmos.DrawWireSphere(start - Vector3.forward + i * vector / 10f, 0.05f);
		}
		Gizmos.color = Color.green;
		Gizmos.DrawLine(start, end);
	}

	public void DisplayCurrentContext()
	{
		if (CInterfaceManager.instance.SelectedCountryView != null)
		{
			contextSubscreen.SetContextCountry(CInterfaceManager.instance.SelectedCountryView.GetCountry());
		}
		else
		{
			contextSubscreen.SetContextWorld();
		}
	}

	public void SetContextType()
	{
		if (CGameManager.localPlayerInfo.disease.diseaseType == Disease.EDiseaseType.NECROA)
		{
			contextSubscreen = necroaSubscreen;
		}
		else if (CGameManager.localPlayerInfo.disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
		{
			contextSubscreen = simianSubScreen;
		}
		else if (CGameManager.localPlayerInfo.disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
		{
			contextSubscreen = vampireSubscreen;
		}
		else
		{
			contextSubscreen = baseSubscreen;
		}
	}

	private void Update()
	{
		CSteamControllerManager cSteamControllerManager = CSteamControllerManager.instance;
		if ((Input.GetMouseButtonDown(1) || cSteamControllerManager.GetActionDown(ESteamControllerDigitalAction.main_back_deselect)) && !TutorialSystem.IsModuleActive(string.Empty))
		{
			CInterfaceManager.instance.TargetBubbleCancel();
		}
		if (Input.GetKeyDown(KeyCode.LeftControl))
		{
			scrollSpeed = CGameManager.game.WantedSpeed;
		}
		else if (Input.GetKey(KeyCode.LeftControl))
		{
			scrollSpeed = Mathf.Clamp(scrollSpeed + Input.GetAxis("Mouse ScrollWheel") * 9f, 0f, 3f);
			int num = (int)scrollSpeed;
			if (CGameManager.game != null && !CGameManager.IsMultiplayerGame && CGameManager.game.WantedSpeed != num)
			{
				SetSpeed(num);
			}
		}
		if (showDiseaseScreenButton)
		{
			if (cSteamControllerManager.controllerActive && cSteamControllerManager.GetGlyphNames(ESteamControllerDigitalAction.main_open_disease, out var names) > 0)
			{
				diseaseScreenControllerButtonGlyph.spriteName = names[0];
				diseaseScreenButton.gameObject.SetActive(value: false);
				diseaseScreenControllerButton.SetActive(value: true);
			}
			else
			{
				diseaseScreenControllerButton.SetActive(value: false);
				diseaseScreenButton.gameObject.SetActive(value: true);
			}
		}
		if (showWorldScreenButton)
		{
			if (cSteamControllerManager.controllerActive && cSteamControllerManager.GetGlyphNames(ESteamControllerDigitalAction.main_open_world, out var names2) > 0)
			{
				worldScreenControllerButtonGlyph.spriteName = names2[0];
				worldScreenButton.gameObject.SetActive(value: false);
				worldScreenControllerButton.SetActive(value: true);
			}
			else
			{
				worldScreenControllerButton.SetActive(value: false);
				worldScreenButton.gameObject.SetActive(value: true);
			}
		}
	}

	public void CloseTutorialPopup(CActionManager.ActionType type)
	{
		if (type != 0)
		{
			return;
		}
		PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
		if (pIETutorialSystem != null)
		{
			TutorialPopupOverlay currentPopupOverlay = pIETutorialSystem.GetCurrentPopupOverlay();
			if (currentPopupOverlay != null && currentPopupOverlay.gameObject.activeInHierarchy)
			{
				if (currentPopupOverlay.hasButton)
				{
					CGameManager.pausePopup = false;
					currentPopupOverlay.DoClick();
				}
				if (TutorialSystem.IsModuleActive("26B") && newsHistory.isActive)
				{
					pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
					newsHistory.ToggleNews();
				}
				return;
			}
			if ((bool)GetActiveSubScreen("popup"))
			{
				ClosePopup();
				return;
			}
			if (newsHistory.isActive)
			{
				newsHistory.ToggleNews();
				return;
			}
		}
		GoToPause();
	}

	public void ClosePopup()
	{
		activePopup = null;
		CGameManager.pausePopup = false;
		if (!CGameManager.IsMultiplayerGame)
		{
			CGameManager.SetPaused(state: false);
		}
		HideSubScreen("popup");
	}

	public void ShowPopup(PopupMessage message, CHUDPopupSubScreen.OnClose close = null)
	{
		if (CGameManager.IsMultiplayerGame)
		{
			MultiplayerEventsPopup.instance.SendPopupMessage(message);
			return;
		}
		activePopup = message;
		Scenario currentLoadedScenario = CGameManager.game.CurrentLoadedScenario;
		Texture2D customIcon = null;
		if (currentLoadedScenario != null && currentLoadedScenario.customIcons != null && currentLoadedScenario.customIcons.ContainsKey(message.icon))
		{
			UnityEngine.Debug.Log("Found Custom Icon " + message.icon);
			customIcon = currentLoadedScenario.customIcons[message.icon];
		}
		string text = null;
		Disease disease = message.disease;
		if (disease != null && disease.techEvolved.Count > 0 && disease.history[message.disease.history.Count - 1] is TechHistory techHistory)
		{
			Technology technology = disease.GetTechnology(techHistory.id);
			text = CLocalisationManager.GetText(technology.name);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "IG_No_Evolution";
		}
		string text2 = CLocalisationManager.GetParameterisedText(message.title, message.diseases, message.countries);
		if (message.country != null)
		{
			text2 = text2.Replace("%C", CLocalisationManager.GetText(message.country.name));
		}
		if (message.disease != null)
		{
			text2 = text2.Replace("%D", message.disease.name);
		}
		text2 = text2.Replace("%E", CLocalisationManager.GetText(text));
		string text3 = CLocalisationManager.GetParameterisedText(message.message, message.diseases, message.countries);
		if (message.country != null)
		{
			text3 = text3.Replace("%C", CLocalisationManager.GetText(message.country.name));
		}
		if (message.disease != null)
		{
			text3 = text3.Replace("%D", message.disease.name);
		}
		text3 = text3.Replace("%E", CLocalisationManager.GetText(text));
		popupSubscreen.SetMessage(text2, text3, message.icon, customIcon);
		popupSubscreen.onClose = close ?? new CHUDPopupSubScreen.OnClose(ClosePopup);
		popupSubscreen.SetActive(b: true);
		SetActiveSubScreen(popupSubscreen);
	}

	public void AddNews(List<IGame.NewsItem> news)
	{
		if (news.Count > 0)
		{
			mlNews.AddRange(news);
			AddArchiveNews(news);
			SetNextNews();
		}
	}

	public void AddArchiveNews(List<IGame.NewsItem> news)
	{
		for (int i = 0; i < news.Count; i++)
		{
			DateTime dateTime = startDate.AddDays(news[i].turn);
			newsHistory.AddNewsHistory(news[i], dateTime.Day + "-" + dateTime.Month + "-" + dateTime.Year);
		}
		if (news.Count > 0)
		{
			newsHistory.Reposition();
		}
	}

	public void SetNextNews()
	{
		if (mlNews.Count <= 0 || newsObject.IsDisplaying)
		{
			return;
		}
		List<IGame.NewsItem> list = new List<IGame.NewsItem>();
		for (int i = 0; i < mlNews.Count; i++)
		{
			if (mlNews[i].turn >= World.instance.DiseaseTurn - ((mlNews[i].priority <= 1) ? 3 : 10))
			{
				list.Add(mlNews[i]);
			}
		}
		mlNews = list;
		if (mlNews.Count > 0)
		{
			IGame.NewsItem newsItem = mlNews[0];
			newsObject.SetNewsItem(newsItem);
			mlNews.RemoveAt(0);
		}
	}

	public void BufferNews()
	{
		SetNextNews();
	}

	public void SetWorldText(string name)
	{
		worldText.text = name;
	}

	public void SetCurePercent(float cure)
	{
		if (cure <= 0.001f || float.IsNaN(cure))
		{
			cureText.text = "0%";
			cureBar.value = 0f;
		}
		else
		{
			if (cure > 0.999f)
			{
				cure = 1f;
			}
			cureText.text = Mathf.FloorToInt(cure * 100f) + "%";
			cureBar.value = cure;
			if (cure >= 1f && !isLoopingCureSound && !hasPlayedLoopingCureSound)
			{
				float num = 5f;
				StartCoroutine(CoStopLoopingCureSound(num));
				isLoopingCureSound = true;
				hasPlayedLoopingCureSound = true;
				CSoundManager cSoundManager = CSoundManager.instance;
				float stopLoopAfter = num;
				cSoundManager.PlaySFX("cure_100_bubble", out loopingCureSound, loop: true, 1f, stopLoopAfter);
			}
			else if (cure < 1f)
			{
				hasPlayedLoopingCureSound = false;
				if (isLoopingCureSound)
				{
					StopLoopingCureSound();
				}
			}
		}
		cureFillBottleGraphic.fillAmount = cureBar.value;
		currentCureValue = cure;
	}

	public IEnumerator CoStopLoopingCureSound(float time)
	{
		yield return new WaitForSeconds(time);
		StopLoopingCureSound();
	}

	public void StopLoopingCureSound()
	{
		if (loopingCureSound != null)
		{
			loopingCureSound.Stop();
		}
		CSoundManager.instance.StopSFX("cure_100_bubble");
		isLoopingCureSound = false;
	}

	public void SetDiseaseName(string name)
	{
		diseaseText.text = name;
	}

	public void SetDNAPoints(int dna)
	{
		int num = dna - lastDna;
		if (num > 0)
		{
			lastDna = dna;
			dnaIncreaseLabel.gameObject.SetActive(value: true);
			dnaIncreaseLabel.text = Mathf.Abs(num).ToString();
			for (int i = 0; i < dnaIncreaseTweens.Length; i++)
			{
				dnaIncreaseTweens[i].Reset();
				dnaIncreaseTweens[i].PlayForward();
			}
		}
		else if (num < 0)
		{
			lastDna = dna;
			dnaDecreaseLabel.gameObject.SetActive(value: true);
			dnaDecreaseLabel.text = Mathf.Abs(num).ToString();
			for (int j = 0; j < dnaDecreaseTweens.Length; j++)
			{
				dnaDecreaseTweens[j].Reset();
				dnaDecreaseTweens[j].PlayForward();
			}
		}
		dnaText.text = dna.ToString();
		if (CGameManager.gameType == IGame.GameType.Tutorial && !TutorialSystem.IsModuleComplete("11A") && !TutorialSystem.IsModuleComplete("12A") && dnaCountForTutorial11A != int.MaxValue && dnaCountForTutorial11A <= dna)
		{
			if (!TutorialSystem.IsModuleActive(string.Empty))
			{
				TutorialSystem.CheckModule(() => true, "11A", updateSection: true);
				dnaCountForTutorial11A = int.MaxValue;
			}
			else
			{
				UnityEngine.Debug.LogWarning("Other module active delaying 11A");
				dnaCountForTutorial11A = lastDna + 15;
			}
		}
		float num2 = Mathf.Clamp01((float)dna * 0.01f);
		if (num2 <= 0.001f || float.IsNaN(dna))
		{
			diseaseBar.value = 0f;
		}
		else
		{
			diseaseBar.value = num2;
		}
		Disease disease = CGameManager.localPlayerInfo.disease;
		if (disease.diseaseType == Disease.EDiseaseType.NECROA)
		{
			abilitySubscreen.SetAbilityState(EAbilityType.reanimate, disease.evoPoints >= CGameManager.GetActiveAbilityCost(EAbilityType.reanimate, disease));
			abilitySubscreen.SetAbilityState(EAbilityType.zombie_horde, disease.evoPoints >= CGameManager.GetActiveAbilityCost(EAbilityType.zombie_horde, disease));
		}
		else if (disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
		{
			abilitySubscreen.SetAbilityState(EAbilityType.move, disease.evoPoints >= CGameManager.GetActiveAbilityCost(EAbilityType.move, disease));
			abilitySubscreen.SetAbilityState(EAbilityType.rampage, disease.evoPoints >= CGameManager.GetActiveAbilityCost(EAbilityType.rampage, disease));
			abilitySubscreen.SetAbilityState(EAbilityType.create_colony, disease.evoPoints >= CGameManager.GetActiveAbilityCost(EAbilityType.create_colony, disease));
		}
		else if (disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
		{
			abilitySubscreen.SetAbilityState(EAbilityType.bloodrage, disease.evoPoints >= CGameManager.GetActiveAbilityCost(EAbilityType.bloodrage, disease));
			abilitySubscreen.SetAbilityState(EAbilityType.castle, disease.evoPoints >= CGameManager.GetActiveAbilityCost(EAbilityType.castle, disease));
			abilitySubscreen.SetAbilityState(EAbilityType.vampiretravel, disease.evoPoints >= CGameManager.GetActiveAbilityCost(EAbilityType.vampiretravel, disease));
		}
		else if (CGameManager.IsMultiplayerGame)
		{
			abilitySubscreen.SetAbilityState(EAbilityType.unscheduled_flight, disease.evoPoints >= CGameManager.GetActiveAbilityCost(EAbilityType.unscheduled_flight, disease));
			abilitySubscreen.SetAbilityState(EAbilityType.immune_shock, disease.evoPoints >= CGameManager.GetActiveAbilityCost(EAbilityType.immune_shock, disease));
			if (CGameManager.IsCoopMPGame)
			{
				abilitySubscreen.SetAbilityState(EAbilityType.infect_boost, disease.evoPoints >= CGameManager.GetActiveAbilityCost(EAbilityType.infect_boost, disease));
				abilitySubscreen.SetAbilityState(EAbilityType.lethal_boost, disease.evoPoints >= CGameManager.GetActiveAbilityCost(EAbilityType.lethal_boost, disease));
			}
		}
	}

	public void SetStartDate(DateTime date)
	{
		startDate = date;
		mpClockText.text = startDate.Day + "-" + startDate.Month + "-" + startDate.Year;
	}

	public void SetDay(int turn)
	{
		mDate = startDate.AddDays(turn);
		CGameManager.currentGameDate = mDate;
		mpClockText.text = mDate.Day + "-" + mDate.Month + "-" + mDate.Year;
	}

	private void ZoomCamera()
	{
		Camera_Zoom.instance.SetZoomFactor(mpZoomScroll.value);
	}

	public void SetButtonState(int speed, int mySpeed = 0, int oppSpeed = 0)
	{
		if (CGameManager.IsMultiplayerGame && !CGameManager.IsAIGame)
		{
			if (mpMessage == null)
			{
				return;
			}
			speed0Toggle.value = false;
			speed1Toggle.value = false;
			speed2Toggle.value = false;
			speed3Toggle.value = false;
			mpMessage.gameObject.SetActive(value: false);
			bool flag = false;
			if (speed < 0)
			{
				flag = true;
				speed0Toggle.value = true;
				mpMessage.gameObject.SetActive(value: true);
				mpMessage.title.text = CLocalisationManager.GetText("MP_Speed_Resume_In") + " " + -speed + "...";
				CSoundManager.instance.PlaySFX("pause_count");
			}
			else if (speed == 0)
			{
				flag = true;
				speed0Toggle.value = true;
				if (mySpeed == 0 && oppSpeed == 0)
				{
					mpMessage.gameObject.SetActive(value: true);
					mpMessage.title.text = CLocalisationManager.GetText("MP_Speed_Click_To_Resume");
					CSoundManager.instance.PlaySFX("pause_accept");
				}
				else if (mySpeed == 1 && oppSpeed == 0)
				{
					mpMessage.gameObject.SetActive(value: true);
					mpMessage.title.text = CLocalisationManager.GetText("MP_Speed_Me_Resume_Request");
				}
				else if (mySpeed == 0 && oppSpeed == 1)
				{
					mpMessage.gameObject.SetActive(value: true);
					mpMessage.title.text = CLocalisationManager.GetText("MP_Speed_Opp_Resume_Request");
				}
			}
			else if (speed > 0)
			{
				string[] array = new string[3] { "Play", "FF", "FFF" };
				bool isCoopMPGame = CGameManager.IsCoopMPGame;
				if (oppSpeed == 0)
				{
					mpMessage.gameObject.SetActive(value: true);
					mpMessage.title.text = CLocalisationManager.GetText((!CGameManager.IsCoopMPGame) ? "MP_Speed_Opp_Pause_Request" : "MP_Coop_Speed_Opp_Pause_Request");
					CSoundManager.instance.PlaySFX("pause_request");
				}
				else if (mySpeed == 0)
				{
					mpMessage.gameObject.SetActive(value: true);
					mpMessage.title.text = CLocalisationManager.GetText((!CGameManager.IsCoopMPGame) ? "MP_Speed_Me_Pause_Request" : "MP_Coop_Speed_Me_Pause_Request");
					CSoundManager.instance.PlaySFX("pause_request");
				}
				else if (isCoopMPGame && oppSpeed > speed && oppSpeed > mySpeed)
				{
					mpMessage.gameObject.SetActive(value: true);
					mpMessage.title.text = CLocalisationManager.GetText("MP_Speed_Opp_FastForward_Request").Replace("%s", array[oppSpeed - 1]);
					CSoundManager.instance.PlaySFX("fast_forward_request");
				}
				else if (isCoopMPGame && mySpeed > speed && mySpeed > oppSpeed)
				{
					mpMessage.gameObject.SetActive(value: true);
					mpMessage.title.text = CLocalisationManager.GetText("MP_Speed_Me_FastForward_Request").Replace("%s", array[mySpeed - 1]);
					CSoundManager.instance.PlaySFX("fast_forward_request");
				}
				else if (isCoopMPGame && oppSpeed < speed && oppSpeed < mySpeed && ((CoopDisease)network.OpponentPlayerInfo.disease).isDefeated)
				{
					mpMessage.gameObject.SetActive(value: true);
					mpMessage.title.text = CLocalisationManager.GetText("MP_Speed_Opp_SlowDown_Request").Replace("%s", array[oppSpeed - 1]);
					CSoundManager.instance.PlaySFX("fast_forward_request");
				}
				else if (isCoopMPGame && mySpeed < speed && mySpeed < oppSpeed && ((CoopDisease)network.LocalPlayerInfo.disease).isDefeated)
				{
					mpMessage.gameObject.SetActive(value: true);
					mpMessage.title.text = CLocalisationManager.GetText("MP_Speed_Me_SlowDown_Request").Replace("%s", array[mySpeed - 1]);
					CSoundManager.instance.PlaySFX("fast_forward_request");
				}
			}
			speed0Toggle.Set(flag);
			speed1Toggle.Set(!flag);
			speed2Toggle.Set(speed == 2);
			speed3Toggle.Set(speed == 3);
		}
		else
		{
			speed0Toggle.Set(speed == 0);
			speed1Toggle.Set(speed == 1);
			speed2Toggle.Set(speed == 2);
			speed3Toggle.Set(speed == 3);
			if (mpMessage != null)
			{
				mpMessage.gameObject.SetActive(value: false);
			}
		}
	}

	public void CureCompleteAnimation()
	{
		timesToPlay = 0;
		if (cureAnimator != null)
		{
			cureAnimator.SetTrigger("CureComplete");
		}
	}

	public void StopCureAnimations()
	{
		timesToPlay = 0;
		if (cureAnimator != null)
		{
			cureAnimator.SetTrigger("Hidden");
		}
	}

	public void CureThresholdAnimation(float rate)
	{
		if (timesToPlay == 0)
		{
			PlayCureThresholdAnimation(rate);
		}
		timesToPlay = 1;
	}

	private void PlayCureThresholdAnimation(float rate)
	{
		if (base.gameObject.activeInHierarchy)
		{
			StartCoroutine(CoFlashCure(rate, 2f));
		}
	}

	private IEnumerator CoFlashCure(float rate, float time)
	{
		if (cureParticles != null)
		{
			cureParticles.SetParticleRate(rate);
		}
		if (cureAnimator != null)
		{
			cureAnimator.SetTrigger("Show");
		}
		CSoundManager.instance.PlaySFX("cure_bubble");
		CSoundManager.instance.PlaySFX("cure_hex");
		yield return new WaitForSeconds(time);
		timesToPlay = 0;
	}

	public void CleanUp()
	{
		newsObject.StopNewsItem();
		mlNews.Clear();
		newsHistory.CleanUp();
		abilitySubscreen.Cleanup();
	}

	public void ShowEndGameScreen()
	{
		CInterfaceManager.instance.Cleanup();
		CUIManager.instance.SetActiveScreen("MP_EndScreen", 0f, 0f);
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
		switch (withModule.Name)
		{
		case "1A":
		{
			PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
			CActionManager.instance.AddListener("INPUT_EXIT", CloseTutorialPopup, pIETutorialSystem.gameObject);
			CActionManager.instance.RemoveListener("INPUT_EXIT", PressReturn, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_NEWS", newsHistory.ToggleNews, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_WORLD", GoToWorld, base.gameObject);
			newsButton.gameObject.SetActive(value: false);
			diseaseBoxButtonChoose.gameObject.SetActive(value: false);
			diseaseScreenButton.gameObject.SetActive(value: false);
			showDiseaseScreenButton = false;
			diseaseScreenControllerButton.SetActive(value: false);
			worldBoxButtonChoose.gameObject.SetActive(value: false);
			worldScreenButton.gameObject.SetActive(value: false);
			showWorldScreenButton = false;
			worldScreenControllerButton.SetActive(value: false);
			countryContextButton.gameObject.SetActive(value: false);
			break;
		}
		case "3A":
		case "3B":
		case "5A":
			CGameManager.SetPaused(state: true, forced: true);
			Speed0Button.isEnabled = false;
			Speed1Button.isEnabled = false;
			Speed2Button.isEnabled = false;
			Speed3Button.isEnabled = false;
			CActionManager.instance.RemoveListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			break;
		case "6A":
			diseaseScreenButton.gameObject.SetActive(value: true);
			showDiseaseScreenButton = true;
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			break;
		case "7A":
			CGameManager.SetPaused(state: true, forced: true);
			Speed0Button.isEnabled = false;
			Speed1Button.isEnabled = false;
			Speed2Button.isEnabled = false;
			Speed3Button.isEnabled = false;
			diseaseBoxButtonChoose.gameObject.SetActive(value: false);
			diseaseScreenButton.gameObject.SetActive(value: false);
			showDiseaseScreenButton = false;
			diseaseScreenControllerButton.SetActive(value: false);
			worldBoxButtonChoose.gameObject.SetActive(value: false);
			worldScreenButton.gameObject.SetActive(value: false);
			showWorldScreenButton = false;
			worldScreenControllerButton.SetActive(value: false);
			countryContextButton.gameObject.SetActive(value: false);
			CActionManager.instance.RemoveListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			break;
		case "7B":
			Speed1Button.isEnabled = true;
			CActionManager.instance.AddListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			break;
		case "8A":
			Speed1Button.isEnabled = false;
			Speed2Button.isEnabled = true;
			CActionManager.instance.RemoveListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			break;
		case "9A":
			Speed2Button.isEnabled = false;
			Speed3Button.isEnabled = true;
			CActionManager.instance.RemoveListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			break;
		case "10A":
			Speed0Button.isEnabled = false;
			Speed1Button.isEnabled = false;
			Speed2Button.isEnabled = false;
			Speed3Button.isEnabled = false;
			CActionManager.instance.RemoveListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			break;
		case "11A":
			CGameManager.SetPaused(state: true, forced: true);
			Speed0Button.isEnabled = false;
			Speed1Button.isEnabled = false;
			Speed2Button.isEnabled = false;
			Speed3Button.isEnabled = false;
			diseaseBoxButtonChoose.gameObject.SetActive(value: false);
			diseaseScreenButton.gameObject.SetActive(value: false);
			showDiseaseScreenButton = false;
			diseaseScreenControllerButton.SetActive(value: false);
			worldBoxButtonChoose.gameObject.SetActive(value: false);
			worldScreenButton.gameObject.SetActive(value: false);
			showWorldScreenButton = false;
			worldScreenControllerButton.SetActive(value: false);
			countryContextButton.gameObject.SetActive(value: false);
			CActionManager.instance.RemoveListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			break;
		case "11B":
			diseaseBoxButtonChoose.gameObject.SetActive(value: true);
			diseaseScreenButton.gameObject.SetActive(value: true);
			showDiseaseScreenButton = true;
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			break;
		case "15A":
			CGameManager.SetPaused(state: true, forced: true);
			Speed0Button.isEnabled = false;
			Speed1Button.isEnabled = false;
			Speed2Button.isEnabled = false;
			Speed3Button.isEnabled = false;
			diseaseBoxButtonChoose.gameObject.SetActive(value: false);
			diseaseScreenButton.gameObject.SetActive(value: false);
			showDiseaseScreenButton = false;
			diseaseScreenControllerButton.SetActive(value: false);
			worldBoxButtonChoose.gameObject.SetActive(value: false);
			worldScreenButton.gameObject.SetActive(value: false);
			showWorldScreenButton = false;
			worldScreenControllerButton.SetActive(value: false);
			countryContextButton.gameObject.SetActive(value: false);
			CActionManager.instance.RemoveListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			break;
		case "17A":
			CGameManager.SetPaused(state: true, forced: true);
			Speed0Button.isEnabled = false;
			Speed1Button.isEnabled = false;
			Speed2Button.isEnabled = false;
			Speed3Button.isEnabled = false;
			diseaseBoxButtonChoose.gameObject.SetActive(value: false);
			diseaseScreenButton.gameObject.SetActive(value: false);
			showDiseaseScreenButton = false;
			diseaseScreenControllerButton.SetActive(value: false);
			worldBoxButtonChoose.gameObject.SetActive(value: false);
			worldScreenButton.gameObject.SetActive(value: false);
			showWorldScreenButton = false;
			worldScreenControllerButton.SetActive(value: false);
			countryContextButton.gameObject.SetActive(value: false);
			CActionManager.instance.RemoveListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			countryContextButton.gameObject.SetActive(value: true);
			break;
		case "19A":
			CGameManager.SetPaused(state: true, forced: true);
			Speed0Button.isEnabled = false;
			Speed1Button.isEnabled = false;
			Speed2Button.isEnabled = false;
			Speed3Button.isEnabled = false;
			diseaseBoxButtonChoose.gameObject.SetActive(value: false);
			diseaseScreenButton.gameObject.SetActive(value: false);
			showDiseaseScreenButton = false;
			diseaseScreenControllerButton.SetActive(value: false);
			worldBoxButtonChoose.gameObject.SetActive(value: false);
			worldScreenButton.gameObject.SetActive(value: false);
			showWorldScreenButton = false;
			worldScreenControllerButton.SetActive(value: false);
			countryContextButton.gameObject.SetActive(value: false);
			CActionManager.instance.RemoveListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			break;
		case "19B":
			worldBoxButtonChoose.gameObject.SetActive(value: true);
			worldScreenButton.gameObject.SetActive(value: true);
			showWorldScreenButton = true;
			CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
			break;
		case "22A":
		case "23A":
			CGameManager.SetPaused(state: true, forced: true);
			Speed0Button.isEnabled = false;
			Speed1Button.isEnabled = false;
			Speed2Button.isEnabled = false;
			Speed3Button.isEnabled = false;
			diseaseBoxButtonChoose.gameObject.SetActive(value: false);
			diseaseScreenButton.gameObject.SetActive(value: false);
			showDiseaseScreenButton = false;
			diseaseScreenControllerButton.SetActive(value: false);
			worldBoxButtonChoose.gameObject.SetActive(value: false);
			worldScreenButton.gameObject.SetActive(value: false);
			showWorldScreenButton = false;
			worldScreenControllerButton.SetActive(value: false);
			countryContextButton.gameObject.SetActive(value: false);
			CActionManager.instance.RemoveListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			break;
		case "25A":
			Speed0Button.isEnabled = false;
			Speed1Button.isEnabled = false;
			Speed2Button.isEnabled = false;
			Speed3Button.isEnabled = false;
			diseaseBoxButtonChoose.gameObject.SetActive(value: false);
			diseaseScreenButton.gameObject.SetActive(value: false);
			showDiseaseScreenButton = false;
			diseaseScreenControllerButton.SetActive(value: false);
			worldBoxButtonChoose.gameObject.SetActive(value: false);
			worldScreenButton.gameObject.SetActive(value: false);
			showWorldScreenButton = false;
			worldScreenControllerButton.SetActive(value: false);
			countryContextButton.gameObject.SetActive(value: false);
			CActionManager.instance.RemoveListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			CActionManager.instance.AddListener("INPUT_NEWS", newsHistory.ToggleNews, base.gameObject);
			break;
		case "26A":
			CGameManager.SetPaused(state: true, forced: true);
			Speed0Button.isEnabled = false;
			Speed1Button.isEnabled = false;
			Speed2Button.isEnabled = false;
			Speed3Button.isEnabled = false;
			diseaseBoxButtonChoose.gameObject.SetActive(value: false);
			diseaseScreenButton.gameObject.SetActive(value: false);
			showDiseaseScreenButton = false;
			diseaseScreenControllerButton.SetActive(value: false);
			worldBoxButtonChoose.gameObject.SetActive(value: false);
			worldScreenButton.gameObject.SetActive(value: false);
			showWorldScreenButton = false;
			worldScreenControllerButton.SetActive(value: false);
			countryContextButton.gameObject.SetActive(value: false);
			CActionManager.instance.RemoveListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			CActionManager.instance.AddListener("INPUT_NEWS", newsHistory.ToggleNews, base.gameObject);
			break;
		case "26B":
			CActionManager.instance.AddListener("INPUT_NEWS", newsHistory.ToggleNews, base.gameObject);
			break;
		case "27A":
			Speed0Button.isEnabled = false;
			Speed1Button.isEnabled = false;
			Speed2Button.isEnabled = false;
			Speed3Button.isEnabled = false;
			diseaseBoxButtonChoose.gameObject.SetActive(value: false);
			diseaseScreenButton.gameObject.SetActive(value: false);
			showDiseaseScreenButton = false;
			diseaseScreenControllerButton.SetActive(value: false);
			worldBoxButtonChoose.gameObject.SetActive(value: false);
			worldScreenButton.gameObject.SetActive(value: false);
			showWorldScreenButton = false;
			worldScreenControllerButton.SetActive(value: false);
			countryContextButton.gameObject.SetActive(value: false);
			CActionManager.instance.RemoveListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			break;
		}
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
		switch (completedModule.Name)
		{
		case "1A":
			WorldMapController.instance.SetSelectedCountry("china");
			break;
		case "3A":
		case "4B":
			Speed0Button.isEnabled = true;
			Speed1Button.isEnabled = true;
			Speed2Button.isEnabled = true;
			Speed3Button.isEnabled = true;
			CActionManager.instance.AddListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CGameManager.SetPaused(state: false, forced: true);
			break;
		case "6A":
			Speed0Button.isEnabled = true;
			Speed1Button.isEnabled = true;
			Speed2Button.isEnabled = true;
			Speed3Button.isEnabled = true;
			CActionManager.instance.AddListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CGameManager.SetPaused(state: false, forced: true);
			CActionManager.instance.AddListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.AddListener("INPUT_NEWS", newsHistory.ToggleNews, base.gameObject);
			newsButton.gameObject.SetActive(value: true);
			diseaseBoxButtonChoose.gameObject.SetActive(value: true);
			worldBoxButtonChoose.gameObject.SetActive(value: true);
			worldScreenButton.gameObject.SetActive(value: true);
			showWorldScreenButton = true;
			countryContextButton.gameObject.SetActive(value: true);
			break;
		case "9A":
			Speed0Button.isEnabled = true;
			Speed1Button.isEnabled = true;
			Speed2Button.isEnabled = true;
			Speed3Button.isEnabled = true;
			diseaseBoxButtonChoose.gameObject.SetActive(value: true);
			diseaseScreenButton.gameObject.SetActive(value: true);
			showDiseaseScreenButton = true;
			worldBoxButtonChoose.gameObject.SetActive(value: true);
			worldScreenButton.gameObject.SetActive(value: true);
			showWorldScreenButton = true;
			countryContextButton.gameObject.SetActive(value: true);
			CActionManager.instance.AddListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.AddListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			CGameManager.SetPaused(state: false, forced: true);
			if (!TutorialSystem.IsModuleComplete("12A"))
			{
				dnaCountForTutorial11A = lastDna + 15;
			}
			break;
		case "11B":
			Speed0Button.isEnabled = true;
			Speed1Button.isEnabled = true;
			Speed2Button.isEnabled = true;
			Speed3Button.isEnabled = true;
			diseaseBoxButtonChoose.gameObject.SetActive(value: true);
			diseaseScreenButton.gameObject.SetActive(value: true);
			showDiseaseScreenButton = true;
			worldBoxButtonChoose.gameObject.SetActive(value: true);
			worldScreenButton.gameObject.SetActive(value: true);
			showWorldScreenButton = true;
			countryContextButton.gameObject.SetActive(value: true);
			CActionManager.instance.AddListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.AddListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			break;
		case "16A":
			Speed0Button.isEnabled = true;
			Speed1Button.isEnabled = true;
			Speed2Button.isEnabled = true;
			Speed3Button.isEnabled = true;
			diseaseBoxButtonChoose.gameObject.SetActive(value: true);
			diseaseScreenButton.gameObject.SetActive(value: true);
			showDiseaseScreenButton = true;
			worldBoxButtonChoose.gameObject.SetActive(value: true);
			worldScreenButton.gameObject.SetActive(value: true);
			showWorldScreenButton = true;
			countryContextButton.gameObject.SetActive(value: true);
			CActionManager.instance.AddListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.AddListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			CGameManager.SetPaused(state: false, forced: true);
			break;
		case "17A":
			Speed0Button.isEnabled = true;
			Speed1Button.isEnabled = true;
			Speed2Button.isEnabled = true;
			Speed3Button.isEnabled = true;
			diseaseBoxButtonChoose.gameObject.SetActive(value: true);
			diseaseScreenButton.gameObject.SetActive(value: true);
			showDiseaseScreenButton = true;
			worldBoxButtonChoose.gameObject.SetActive(value: true);
			worldScreenButton.gameObject.SetActive(value: true);
			showWorldScreenButton = true;
			countryContextButton.gameObject.SetActive(value: true);
			CActionManager.instance.AddListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.AddListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			break;
		case "21F":
			Speed0Button.isEnabled = true;
			Speed1Button.isEnabled = true;
			Speed2Button.isEnabled = true;
			Speed3Button.isEnabled = true;
			diseaseBoxButtonChoose.gameObject.SetActive(value: true);
			diseaseScreenButton.gameObject.SetActive(value: true);
			showDiseaseScreenButton = true;
			worldBoxButtonChoose.gameObject.SetActive(value: true);
			worldScreenButton.gameObject.SetActive(value: true);
			showWorldScreenButton = true;
			countryContextButton.gameObject.SetActive(value: true);
			CActionManager.instance.AddListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.AddListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			break;
		case "24A":
			CGameManager.SetPaused(state: false, forced: true);
			Speed0Button.isEnabled = true;
			Speed1Button.isEnabled = true;
			Speed2Button.isEnabled = true;
			Speed3Button.isEnabled = true;
			diseaseBoxButtonChoose.gameObject.SetActive(value: true);
			diseaseScreenButton.gameObject.SetActive(value: true);
			showDiseaseScreenButton = true;
			worldBoxButtonChoose.gameObject.SetActive(value: true);
			worldScreenButton.gameObject.SetActive(value: true);
			showWorldScreenButton = true;
			countryContextButton.gameObject.SetActive(value: true);
			CActionManager.instance.AddListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.AddListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			break;
		case "26B":
			Speed0Button.isEnabled = true;
			Speed1Button.isEnabled = true;
			Speed2Button.isEnabled = true;
			Speed3Button.isEnabled = true;
			diseaseBoxButtonChoose.gameObject.SetActive(value: true);
			diseaseScreenButton.gameObject.SetActive(value: true);
			showDiseaseScreenButton = true;
			worldBoxButtonChoose.gameObject.SetActive(value: true);
			worldScreenButton.gameObject.SetActive(value: true);
			showWorldScreenButton = true;
			countryContextButton.gameObject.SetActive(value: true);
			CActionManager.instance.AddListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.AddListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			break;
		case "25A":
			Speed0Button.isEnabled = true;
			Speed1Button.isEnabled = true;
			Speed2Button.isEnabled = true;
			Speed3Button.isEnabled = true;
			diseaseBoxButtonChoose.gameObject.SetActive(value: true);
			diseaseScreenButton.gameObject.SetActive(value: true);
			showDiseaseScreenButton = true;
			worldBoxButtonChoose.gameObject.SetActive(value: true);
			worldScreenButton.gameObject.SetActive(value: true);
			showWorldScreenButton = true;
			countryContextButton.gameObject.SetActive(value: true);
			CActionManager.instance.AddListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.AddListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			break;
		case "27B":
		{
			CGameManager.SetPaused(state: false, forced: true);
			Speed0Button.isEnabled = true;
			Speed1Button.isEnabled = true;
			Speed2Button.isEnabled = true;
			Speed3Button.isEnabled = true;
			diseaseBoxButtonChoose.gameObject.SetActive(value: true);
			diseaseScreenButton.gameObject.SetActive(value: true);
			showDiseaseScreenButton = true;
			worldBoxButtonChoose.gameObject.SetActive(value: true);
			worldScreenButton.gameObject.SetActive(value: true);
			showWorldScreenButton = true;
			countryContextButton.gameObject.SetActive(value: true);
			CActionManager.instance.AddListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
			CActionManager.instance.AddListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.AddListener("INPUT_CONTINUE", PressContinue, base.gameObject);
			PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
			CActionManager.instance.RemoveListener("INPUT_EXIT", CloseTutorialPopup, pIETutorialSystem.gameObject);
			CActionManager.instance.AddListener("INPUT_EXIT", PressReturn, base.gameObject);
			break;
		}
		}
	}

	public void OnTutorialSkip(AurochDigital.Tutorial.Module skippedModule)
	{
	}

	public void OnTutorialModeExit(AurochDigital.Tutorial.Module currentModule)
	{
		CGameManager.SetPaused(state: false, forced: true);
		CActionManager.instance.AddListener("INPUT_NEWS", newsHistory.ToggleNews, base.gameObject);
		CActionManager.instance.AddListener("INPUT_CONTINUE", PressContinue, base.gameObject);
		CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
		CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
		CActionManager.instance.AddListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
		CActionManager.instance.AddListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
		CActionManager.instance.AddListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
		CActionManager.instance.AddListener("INPUT_TOGGLESPEED", ToggleSpeed, base.gameObject);
		Speed0Button.isEnabled = true;
		Speed1Button.isEnabled = true;
		Speed2Button.isEnabled = true;
		Speed3Button.isEnabled = true;
		diseaseBoxButtonChoose.gameObject.SetActive(value: true);
		diseaseScreenButton.gameObject.SetActive(value: true);
		showDiseaseScreenButton = true;
		worldBoxButtonChoose.gameObject.SetActive(value: true);
		worldScreenButton.gameObject.SetActive(value: true);
		showWorldScreenButton = true;
		countryContextButton.gameObject.SetActive(value: true);
		dnaCountForTutorial11A = int.MaxValue;
	}

	public void OnTutorialSuspend(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialResume(AurochDigital.Tutorial.Module currentModule)
	{
	}
}
