// Extracted from Monolith
public class CCountrySelect : BaseMapScreen, ITutorial
{
	public UIButton pauseButton;

	public UILabel mpDate;

	public UILabel mpContextTitleText;

	public UILabel mpHealthyText;

	public TooltipPopulationBarObject mpHealthyTooltip;

	public UIScrollBar mpZoomScroll;

	public GameObject mpInfoPanel;

	public List<CountryIcon> mpIcons;

	public List<CountryBorder> mpBorders;

	public CHUDPopupSubScreen popupSubscreen;

	public CHUDMPPopupSubScreen mpPopupSubscreen;

	public GameObject mpPanels;

	public UILabel mpInstructionLabel;

	public UISlider mpCountdown;

	public UILabel mpBonusDNALabel;

	public GameObject mpBonusDNAContainer;

	[Header("Chat")]
	public Transform chatHolder;

	public CChatOverlay chatOverlayPfb;

	private CountryView mpSelectedCountry;

	private bool mbAllowInteraction;

	private string title1;

	private string text1;

	private string title2;

	private string text2;

	private string icon1;

	private string icon2;

	public static CCountrySelect instance;

	private bool isResetStuff;

	private int popupIndex;

	private BonusObject p2BonusObject;

	public CChatOverlay chatOverlay { get; private set; }

	private void Awake()
	{
		instance = this;
	}

	private void Update()
	{
		if (Input.GetMouseButtonDown(1) || CSteamControllerManager.instance.GetActionDown(ESteamControllerDigitalAction.main_back_deselect))
		{
			WorldMapController.instance.SetSelectedCountry();
			SetContextWorld();
			if (!CGameManager.game.SetupParameters.fixedStartCountry)
			{
				CInterfaceManager.instance.SetUserBubble(null);
				mpSelectedCountry = null;
			}
		}
	}

	public override void Setup()
	{
		base.Setup();
		isResetStuff = true;
		popupIndex = 0;
		if ((bool)chatOverlayPfb && chatOverlay == null)
		{
			chatOverlay = UnityEngine.Object.Instantiate(chatOverlayPfb);
			chatOverlay.transform.parent = chatHolder;
			chatOverlay.transform.localPosition = Vector3.zero;
			chatOverlay.transform.localScale = Vector3.one;
		}
	}

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Add(mpZoomScroll.onChange, ZoomCamera);
		EventDelegate.Set(pauseButton.onClick, GoToPause);
		Camera_Zoom.instance.RegisterScrollBar(mpZoomScroll);
		mpPopupSubscreen.SetActive(b: false);
		TutorialSystem.RegisterInterface(this);
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			if (CHUDScreen.instance != null)
			{
				CHUDScreen.instance.AutoCloseChat();
			}
			if (!isResetStuff)
			{
				isResetStuff = true;
				return;
			}
			ClearCountrySelections();
			CInterfaceManager.instance.SetUserBubble(null);
			CInterfaceManager.instance.SetP2UserBubble(null);
			CActionManager.instance.AddListener("INPUT_EXIT", PressReturn, base.gameObject);
			CActionManager.instance.AddListener("INPUT_CONTINUE", PressContinue, base.gameObject, 1);
			CUIManager.instance.ClearHistory();
			CInterfaceManager.instance.SetUserBubble(null);
			mpDate.text = CUtils.FormatDateShort(new DateTime(World.instance.startDate));
			mpSelectedCountry = null;
			if (CGameManager.game.SetupParameters.fixedStartCountry)
			{
				CountryView countryView = null;
				countryView = ((!(CGameManager.game.SetupParameters.startCountryID == "random")) ? CInterfaceManager.instance.GetCountryView(CGameManager.game.SetupParameters.startCountryID) : CInterfaceManager.instance.GetCountryView(World.instance.countries[UnityEngine.Random.Range(0, World.instance.countries.Count)].id));
				if (countryView != null)
				{
					mpSelectedCountry = countryView;
					SpawnCountryBubble(mpSelectedCountry, mpSelectedCountry.transform.position);
					WorldMapController.instance.SetSelectedCountry(mpSelectedCountry);
					SetContextCountry(mpSelectedCountry.GetCountry());
				}
				else
				{
					CGameManager.game.SetupParameters.fixedStartCountry = false;
				}
			}
			else
			{
				mpSelectedCountry = null;
				WorldMapController.instance.SetSelectedCountry();
				WorldMapController.instance.SetSelectedCountry(null, CountryView.EOverlayState.P2);
				WorldMapController.instance.SetSelectedCountry(null, CountryView.EOverlayState.P2_INTENT);
				SetContextWorld();
				if (CGameManager.gameType == IGame.GameType.VersusMP)
				{
					(CGameManager.game as MultiplayerGame).ChooseCountry("notRandom");
				}
				else if (CGameManager.gameType == IGame.GameType.CoopMP)
				{
					(CGameManager.game as CooperativeGame).ChooseCountry("notRandom");
				}
			}
			Camera_Zoom.instance.SetCameraToDefault();
			mpInfoPanel.SetActive(value: false);
			mbAllowInteraction = false;
			CUIManager.instance.popupOverlay.SetActive(isActive: false);
			popupIndex = 0;
			if (!CGameManager.IsMultiplayerGame)
			{
				if (CGameManager.gameType != IGame.GameType.Tutorial)
				{
					title1 = string.Empty;
					text1 = string.Empty;
					title2 = string.Empty;
					text2 = string.Empty;
					icon1 = string.Empty;
					icon2 = string.Empty;
					Scenario currentLoadedScenario = CGameManager.game.CurrentLoadedScenario;
					if (currentLoadedScenario != null && CUtils.IsValidScenarioText(currentLoadedScenario.scenarioInformation.scenInitPopup1Title))
					{
						title1 = CLocalisationManager.GetText(currentLoadedScenario.scenarioInformation.scenInitPopup1Title).Replace("%D", CGameManager.localPlayerInfo.disease.name);
					}
					else
					{
						title1 = CLocalisationManager.GetText("IG_Start_Pop_Up_Text_Title");
					}
					if (currentLoadedScenario != null && CUtils.IsValidScenarioText(currentLoadedScenario.scenarioInformation.scenInitPopup1Text))
					{
						text1 = CLocalisationManager.GetText(currentLoadedScenario.scenarioInformation.scenInitPopup1Text).Replace("%D", CGameManager.localPlayerInfo.disease.name);
					}
					else
					{
						text1 = CLocalisationManager.GetText("You are a new %s. To win, you must evolve and spread across the world - wiping out all humans in the ultimate Plague!").Replace("%s", CGameManager.GetDiseaseNameLoc(CGameManager.localPlayerInfo.disease.diseaseType));
					}
					if (currentLoadedScenario != null && CUtils.IsValidScenarioText(currentLoadedScenario.scenarioInformation.scenInitPopup2Title))
					{
						title2 = CLocalisationManager.GetText(currentLoadedScenario.scenarioInformation.scenInitPopup2Title).Replace("%D", CGameManager.localPlayerInfo.disease.name);
					}
					else
					{
						title2 = CLocalisationManager.GetText("IG_Start_Title");
					}
					if (currentLoadedScenario != null && CUtils.IsValidScenarioText(currentLoadedScenario.scenarioInformation.scenInitPopup2Text))
					{
						text2 = CLocalisationManager.GetText(currentLoadedScenario.scenarioInformation.scenInitPopup2Text).Replace("%D", CGameManager.localPlayerInfo.disease.name);
					}
					else
					{
						text2 = CLocalisationManager.GetText("IG_Start_Message");
					}
					icon2 = "popup_infected";
					Texture2D texture2D = null;
					if (currentLoadedScenario != null)
					{
						texture2D = currentLoadedScenario.customScenarioIcon;
						if (texture2D == null)
						{
							icon1 = currentLoadedScenario.scenarioInformation.scenIcon;
							if (string.IsNullOrEmpty(icon1))
							{
								icon1 = "popup_disease";
							}
						}
					}
					else
					{
						icon1 = "popup_disease";
						if (CGameManager.localPlayerInfo.disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
						{
							title1 = "Something is waking...";
							text1 = "Centuries ago, a human close to death was infected by a sentient pathogen, the Shadow Plague. Buried deep underground, the human was slowly consumed and transformed...";
							icon1 = "vamp_shadow_plague";
							title2 = "Choose where your vampire emerges";
							text2 = "The Shadow Plague has fully mutated the DNA of its host into a being of great power. Now, driven by eternal hunger, it is time to re-join the world. This time, humanity will fall!";
							icon2 = "popup_hand";
						}
					}
					popupSubscreen.SetMessage(title1, text1, icon1, texture2D);
					popupSubscreen.SetActive(b: true);
					popupSubscreen.onClose = SecondMessage;
					SetActiveSubScreen(popupSubscreen);
					mpZoomScroll.gameObject.SetActive(value: false);
				}
				else
				{
					TutorialSystem.CheckModule(() => true, "1A", updateSection: true);
					mpZoomScroll.gameObject.SetActive(value: true);
					mpInfoPanel.SetActive(value: true);
					Camera_Zoom.instance.enabled = true;
					if (TutorialSystem.Instance.TutorialState == 1 && TutorialSystem.IsModuleComplete("1A") && !TutorialSystem.IsModuleComplete("1B") && !TutorialSystem.IsModuleComplete("2A"))
					{
						mbAllowInteraction = true;
					}
				}
			}
			else if (popupIndex == 0)
			{
				if (CGameManager.IsCoopMPGame)
				{
					title1 = CLocalisationManager.GetLocalisedText("MP_Coop_Game_Start_Message1_Title");
					text1 = CLocalisationManager.GetLocalisedText("MP_Coop_Game_Start_Message1_Text");
					title2 = CLocalisationManager.GetLocalisedText("MP_Coop_Game_Start_Message2_Title");
					text2 = CLocalisationManager.GetLocalisedText("MP_Coop_Game_Start_Message2_Text");
				}
				else
				{
					title1 = CLocalisationManager.GetLocalisedText("MP_Start_Game_Popup1_Title");
					text1 = CLocalisationManager.GetLocalisedText("MP_Start_Game_Popup1_Text");
					title2 = CLocalisationManager.GetLocalisedText("MP_Start_Game_Popup2_Title");
					text2 = CLocalisationManager.GetLocalisedText("MP_Start_Game_Popup2_Text");
				}
				icon1 = "MP_popup_vs";
				icon2 = "MP_popup_nexus";
				CPopupOverlay popupOverlay = CUIManager.instance.popupOverlay;
				popupOverlay.SetMessage(title1, text1, icon1);
				popupOverlay.SetActive(isActive: true);
				popupOverlay.SetScreenContext(new List<string> { base.name, "HUDScreenMP" });
				popupOverlay.onNext = SecondMPMessage;
				popupIndex++;
			}
			SetContextWorld();
			if (CGameManager.IsMultiplayerGame && !CGameManager.IsAIGame)
			{
				chatOverlay.gameObject.SetActive(value: true);
				chatOverlay.Init(CGameManager.game, isShowChatItemBG: false, isInitOpen: false, 0, string.Empty);
				chatOverlay.Clear();
				mpInstructionLabel.SetText(CLocalisationManager.GetText("MP_Nexus_PickNexus"));
			}
			else
			{
				chatOverlay.gameObject.SetActive(value: false);
			}
			mpPanels.SetActive(CGameManager.IsMultiplayerGame);
		}
		else if (isResetStuff)
		{
			ClearCountrySelections();
			CInterfaceManager.instance.SetUserBubble(null);
			CInterfaceManager.instance.SetP2UserBubble(null);
		}
	}

	public void ClearCountrySelections()
	{
		if (CGameManager.localPlayerInfo != null && WorldMapController.instance != null)
		{
			WorldMapController.instance.SetSelectedCountry();
			WorldMapController.instance.SetSelectedCountry(null, CountryView.EOverlayState.P2);
			WorldMapController.instance.SetSelectedCountry(null, CountryView.EOverlayState.P2_INTENT);
		}
	}

	public void ShowPopup(PopupMessage message)
	{
		string parameterisedText = CLocalisationManager.GetParameterisedText(message.title, message.diseases, message.countries);
		string parameterisedText2 = CLocalisationManager.GetParameterisedText(message.message, message.diseases, message.countries);
		popupSubscreen.SetMessage(parameterisedText, parameterisedText2, message.icon);
		popupSubscreen.SetActive(b: true);
		popupSubscreen.onClose = SecondMessage;
		SetActiveSubScreen(popupSubscreen);
	}

	public void Cancel()
	{
		WorldMapController.instance.SetSelectedCountry();
		SetContextWorld();
	}

	public void CountrySelected(CountryView cv, Vector3 bubblePos)
	{
		if (cv != null)
		{
			if (CGameManager.gameType == IGame.GameType.CoopMP)
			{
				CooperativeGame cooperativeGame = CGameManager.game as CooperativeGame;
				cooperativeGame.SendSelectedCountry(cv.countryID, bubblePos);
			}
			Country country = cv.GetCountry();
			CInterfaceManager.instance.SelectedCountryView = cv;
			CInterfaceManager.instance.AddForcedPositionBubble(country, bubblePos, BonusIcon.EBonusIconType.INFECT);
			country.initialSpawnPosition = bubblePos;
			CGameManager.game.ChooseCountry(cv.name);
			if (CGameManager.localPlayerInfo.disease.HasCheat(Disease.ECheatType.DOUBLE_STRAIN) && CGameManager.localPlayerInfo.disease.secondNexus == null)
			{
				Invoke("SecondNexusCheatMessage", 1f);
			}
		}
	}

	private void SecondNexusCheatMessage()
	{
		string text = CLocalisationManager.GetText("Double Strain Cheat");
		string text2 = CLocalisationManager.GetText("There are two Patient Zeroes this time! Select a second country for your disease to start in, then pop the start bubble to confirm.");
		string iconName = "biohazard_bonus_icon";
		popupSubscreen.SetMessage(text, text2, iconName);
		popupSubscreen.SetActive(b: true);
		popupSubscreen.onClose = AllowInteraction;
		SetActiveSubScreen(popupSubscreen);
	}

	private void SecondMessage()
	{
		popupSubscreen.SetMessage(title2, text2, icon2);
		popupSubscreen.SetActive(b: true);
		popupSubscreen.onClose = AllowInteraction;
		SetActiveSubScreen(popupSubscreen);
	}

	private void SecondMPMessage(CPopupOverlay popupOverlay)
	{
		if ((CGameManager.gameType == IGame.GameType.VersusMP && ((MultiplayerGame)CGameManager.game).WantRandomGame) || (CGameManager.gameType == IGame.GameType.CoopMP && ((CooperativeGame)CGameManager.game).WantRandomGame))
		{
			popupOverlay.Close();
			AllowInteraction();
			CGameManager.game.ChooseCountry("random");
		}
		else
		{
			popupOverlay.SetMessage(title2, text2, icon2);
			popupOverlay.SetActive(isActive: true);
			popupOverlay.onClose = AllowInteraction;
			popupIndex++;
		}
	}

	public void AllowInteraction()
	{
		HideSubScreen(popupSubscreen.category);
		mpZoomScroll.gameObject.SetActive(value: true);
		mpInfoPanel.SetActive(value: true);
		mbAllowInteraction = true;
		Camera_Zoom.instance.enabled = true;
	}

	public override void OnCountryClick(CountryView cv, Vector3 hit, bool downCountrySameAsUp)
	{
		if (Camera_Zoom.instance.IsScrolling || !mbAllowInteraction)
		{
			return;
		}
		WorldMapController.instance.SetSelectedCountry(cv);
		if (!CGameManager.game.SetupParameters.fixedStartCountry)
		{
			CInterfaceManager.instance.SetUserBubble(null);
		}
		if (cv == null)
		{
			SetContextWorld();
			return;
		}
		if (cv == CInterfaceManager.instance.P2IntentSelectedCountryView || cv == CInterfaceManager.instance.P2SelectedCountryView || (CGameManager.gameType == IGame.GameType.VersusMP && ((MultiplayerGame)CGameManager.game).WantRandomGame) || (CGameManager.gameType == IGame.GameType.CoopMP && ((CooperativeGame)CGameManager.game).WantRandomGame))
		{
			SetContextCountry(cv.GetCountry());
			return;
		}
		SetContextCountry(cv.GetCountry());
		IPlayerInfo localPlayerInfo = CGameManager.localPlayerInfo;
		bool fixedStartCountry = CGameManager.game.SetupParameters.fixedStartCountry;
		bool flag = localPlayerInfo.disease.HasCheat(Disease.ECheatType.DOUBLE_STRAIN) && localPlayerInfo.disease.secondNexus == null;
		if ((!fixedStartCountry || (flag && localPlayerInfo.disease.nexus != null)) && (localPlayerInfo.disease == null || localPlayerInfo.disease.nexus == null || flag) && (CGameManager.gameType != IGame.GameType.VersusMP || ((MultiplayerGame)CGameManager.game).IsAlowedToPickNexus) && (CGameManager.gameType != IGame.GameType.CoopMP || ((CooperativeGame)CGameManager.game).IsAlowedToPickNexus) && (localPlayerInfo.disease.nexus == null || localPlayerInfo.disease.nexus.id != cv.countryID))
		{
			SpawnCountryBubble(cv, hit);
			if (TutorialSystem.IsModuleActive("1B"))
			{
				TutorialSystem.SetLocalisedDictionary("2A", new Dictionary<string, string> { 
				{
					"country",
					CLocalisationManager.GetText(cv.GetCountry().name)
				} });
				PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
				pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
			}
		}
	}

	public void OnP2PreselectCountry(Country country, Vector3 position)
	{
		CountryView countryView = CInterfaceManager.instance.GetCountryView(country.id);
		WorldMapController.instance.SetSelectedCountry(countryView, CountryView.EOverlayState.P2_INTENT);
		BonusIcon bonusIcon = new BonusIcon();
		bonusIcon.disableAutoHide = true;
		bonusIcon.type = BonusIcon.EBonusIconType.COUNTRY_SELECT_P2_INTENTION;
		p2BonusObject = BonusObject.CreateBonus(bonusIcon.type, bonusIcon.disease);
		p2BonusObject.Initialise(bonusIcon, countryView, position);
		p2BonusObject.SetUnclickable(b: true);
		CInterfaceManager.instance.SetP2UserBubble(p2BonusObject);
	}

	public void OnP2FullySelectCountry(Country country, Vector3 position)
	{
		CountryView countryView = CInterfaceManager.instance.GetCountryView(country.id);
		WorldMapController.instance.SetSelectedCountry(countryView, CountryView.EOverlayState.P2);
		BonusIcon bonusIcon = new BonusIcon();
		bonusIcon.disableAutoHide = true;
		bonusIcon.type = BonusIcon.EBonusIconType.COUNTRY_SELECT_P2_SELECTED;
		p2BonusObject = BonusObject.CreateBonus(bonusIcon.type, bonusIcon.disease);
		p2BonusObject.Initialise(bonusIcon, countryView, position);
		p2BonusObject.SetUnclickable(b: true);
		CInterfaceManager.instance.SetP2UserBubble(p2BonusObject);
	}

	private void SpawnCountryBubble(CountryView countryView, Vector3 position)
	{
		if (Input.GetKey(KeyCode.LeftShift))
		{
			OnP2PreselectCountry(countryView.GetCountry(), position);
			return;
		}
		BonusIcon bonusIcon = new BonusIcon();
		bonusIcon.disableAutoHide = true;
		bonusIcon.type = BonusIcon.EBonusIconType.COUNTRY_SELECT;
		BonusObject bonusObject = BonusObject.CreateBonus(bonusIcon.type, bonusIcon.disease);
		bonusObject.Initialise(bonusIcon, countryView, position);
		CInterfaceManager.instance.SetUserBubble(bonusObject);
		if (CGameManager.gameType == IGame.GameType.CoopMP)
		{
			CooperativeGame cooperativeGame = CGameManager.game as CooperativeGame;
			cooperativeGame.SendIntentCountry(countryView.countryID, position);
		}
	}

	public void SetContextWorld()
	{
		mpContextTitleText.text = CLocalisationManager.GetText("World");
		mpHealthyText.text = World.instance.totalPopulation.ToString();
		if (CGameManager.IsMultiplayerGame)
		{
			mpHealthyTooltip.gameObject.SetActive(value: false);
		}
		else
		{
			mpHealthyTooltip.gameObject.SetActive(value: true);
			mpHealthyTooltip.Variables = new Dictionary<string, string> { 
			{
				"population",
				$"{World.instance.totalPopulation:#,##0}"
			} };
		}
		SetBonusDNA(null);
		foreach (CountryIcon mpIcon in mpIcons)
		{
			mpIcon.gameObject.SetActive(value: false);
		}
		foreach (CountryBorder mpBorder in mpBorders)
		{
			mpBorder.gameObject.SetActive(value: false);
		}
	}

	public void SetContextCountry(Country country)
	{
		if (country.originalPopulation == 0L)
		{
			return;
		}
		mpContextTitleText.text = CLocalisationManager.GetText(country.name);
		mpHealthyText.text = country.totalHealthy.ToString();
		if (CGameManager.IsMultiplayerGame)
		{
			mpHealthyTooltip.gameObject.SetActive(value: false);
		}
		else
		{
			mpHealthyTooltip.gameObject.SetActive(value: true);
			mpHealthyTooltip.Variables = new Dictionary<string, string> { 
			{
				"population",
				$"{country.totalHealthy:#,##0}"
			} };
		}
		foreach (CountryBorder mpBorder in mpBorders)
		{
			mpBorder.Country = country;
		}
		for (int i = 0; i < mpIcons.Count; i++)
		{
			mpIcons[i].gameObject.SetActive(value: true);
		}
		CountryIcon.SetIcons(mpIcons, country);
		CountryStateCamera.instance.UpdateCountryState(country);
	}

	public void SetBonusDNA(CountryView countryView)
	{
		if (countryView == null)
		{
			mpBonusDNALabel.text = "-";
		}
		else
		{
			mpBonusDNALabel.text = countryView.GetCountry().startCountryEvoBonus.ToString();
		}
	}

	private void ZoomCamera()
	{
		Camera_Zoom.instance.SetZoomFactor(mpZoomScroll.value);
	}

	private void ClickReturn(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START && popupSubscreen.gameObject.activeSelf)
		{
			popupSubscreen.OnMessageClose();
		}
	}

	private void PressReturn(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			GoToPause();
		}
	}

	private void PressContinue(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			chatOverlay.Toggle();
		}
	}

	private void GoToPause()
	{
		isResetStuff = false;
		if (CGameManager.IsMultiplayerGame)
		{
			CUIManager.instance.OpenMultiplayerPauseScreen();
		}
		else
		{
			CUIManager.instance.OpenPauseScreen(canSave: false);
		}
	}

	public void SetMPMessage(string text)
	{
		mpInstructionLabel.text = text;
	}

	public void SetMPCountdown(float timer)
	{
		mpCountdown.value = timer;
	}

	public void ClearMPCountdown()
	{
		mpCountdown.value = 1f;
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
		switch (withModule.Name)
		{
		case "1A":
			CActionManager.instance.RemoveListener("INPUT_EXIT", PressReturn, base.gameObject);
			break;
		}
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
		switch (completedModule.Name)
		{
		case "1A":
			AllowInteraction();
			break;
		case "1B":
			pauseButton.gameObject.SetActive(value: false);
			TutorialSystem.CheckModule(() => true, "2A");
			break;
		case "2A":
			pauseButton.gameObject.SetActive(value: false);
			break;
		case "4A":
			break;
		}
	}

	public void OnTutorialModeExit(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialSkip(AurochDigital.Tutorial.Module skippedModule)
	{
	}

	public void OnTutorialSuspend(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialResume(AurochDigital.Tutorial.Module currentModule)
	{
	}
}
