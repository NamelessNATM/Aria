// Extracted from Monolith
public class CMainNewSubScreen : CMainSubScreen, ITutorial
{
	public UIToggle buttonClassic;

	public UIToggle buttonSpeed;

	public UIToggle buttonOfficial;

	public UIToggle buttonCustom;

	public UIToggle buttonTutorial;

	public UIButton buttonStart;

	public UILabel textTypeTitle;

	public UILabel textTypeDescription;

	public UISprite spriteTypeImage;

	public UISprite spriteTypeGlow;

	public CConfirmOverlay mpConfirm;

	private bool tutorialFreePlay;

	private float clickTime;

	private UIToggle lastClicked;

	private UIToggle currentToggle;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(buttonStart.onClick, Forward);
		EventDelegate.Set(buttonClassic.GetComponent<UIImageButton>().onClick, ToggleClick);
		EventDelegate.Set(buttonSpeed.GetComponent<UIImageButton>().onClick, ToggleClick);
		EventDelegate.Set(buttonOfficial.GetComponent<UIImageButton>().onClick, ToggleClick);
		EventDelegate.Set(buttonCustom.GetComponent<UIImageButton>().onClick, ToggleClick);
		EventDelegate.Set(buttonTutorial.GetComponent<UIImageButton>().onClick, ToggleClick);
		EventDelegate.Set(buttonClassic.onChange, delegate
		{
			OnClickType(IGame.GameType.Classic);
		});
		EventDelegate.Set(buttonSpeed.onChange, delegate
		{
			OnClickType(IGame.GameType.SpeedRun, "Click Speed Run");
		});
		EventDelegate.Set(buttonOfficial.onChange, delegate
		{
			OnClickType(IGame.GameType.Official, "Click Official Scenario");
		});
		EventDelegate.Set(buttonCustom.onChange, delegate
		{
			OnClickType(IGame.GameType.Custom, "Click Custom Scenario");
		});
		EventDelegate.Set(buttonTutorial.onChange, delegate
		{
			OnClickType(IGame.GameType.Tutorial, "Click Tutorial");
		});
		TutorialSystem.RegisterInterface(this);
	}

	private void Update()
	{
		if (!CSteamControllerManager.instance.controllerNavActive)
		{
			return;
		}
		if (CUIManager.instance.IsHovering())
		{
			UIToggle component = CUIManager.instance.GetHover().GetComponent<UIToggle>();
			IGame.GameType gameType = CGameManager.gameType;
			if (component == buttonClassic)
			{
				gameType = IGame.GameType.Classic;
			}
			else if (component == buttonSpeed)
			{
				gameType = IGame.GameType.SpeedRun;
			}
			else if (component == buttonOfficial)
			{
				gameType = IGame.GameType.Official;
			}
			else if (component == buttonCustom)
			{
				gameType = IGame.GameType.Custom;
			}
			else if (component == buttonTutorial)
			{
				gameType = IGame.GameType.Tutorial;
			}
			if (CGameManager.gameType != gameType)
			{
				SetGameType(gameType);
			}
		}
		buttonClassic.value = false;
		buttonSpeed.value = false;
		buttonOfficial.value = false;
		buttonCustom.value = false;
		buttonTutorial.value = false;
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (!b)
		{
			return;
		}
		if (CSteamControllerManager.instance.controllerNavActive)
		{
			SetGameType((CGameManager.gameType != IGame.GameType.Invalid) ? CGameManager.gameType : IGame.GameType.Classic);
			return;
		}
		switch (CGameManager.gameType)
		{
		case IGame.GameType.Classic:
		case IGame.GameType.Invalid:
			(currentToggle = buttonClassic).value = true;
			SetGameType(IGame.GameType.Classic);
			break;
		case IGame.GameType.Custom:
			(currentToggle = buttonCustom).value = true;
			SetGameType(IGame.GameType.Custom);
			break;
		case IGame.GameType.Official:
			(currentToggle = buttonOfficial).value = true;
			SetGameType(IGame.GameType.Official);
			break;
		case IGame.GameType.SpeedRun:
			(currentToggle = buttonSpeed).value = true;
			SetGameType(IGame.GameType.SpeedRun);
			break;
		case IGame.GameType.Tutorial:
			(currentToggle = buttonTutorial).value = true;
			SetGameType(IGame.GameType.Tutorial);
			break;
		}
	}

	private void ToggleClick()
	{
		if (currentToggle != null)
		{
			if (CSteamControllerManager.instance.controllerNavActive || (lastClicked == currentToggle && lastClicked.value && Time.realtimeSinceStartup - clickTime < 0.3f))
			{
				Forward();
				return;
			}
			clickTime = Time.realtimeSinceStartup;
			lastClicked = currentToggle;
		}
	}

	private void OnClickType(IGame.GameType gameMode, string analytics = null)
	{
		if (!(UIToggle.current == null) && UIToggle.current.value)
		{
			if (!string.IsNullOrEmpty(analytics))
			{
				Analytics.Event(analytics);
			}
			currentToggle = UIToggle.current;
			SetGameType(gameMode);
		}
	}

	private void SetGameType(IGame.GameType eType)
	{
		CGameManager.gameType = eType;
		string text = null;
		switch (eType)
		{
		default:
			return;
		case IGame.GameType.Classic:
			textTypeTitle.text = CLocalisationManager.GetText("FE_Game_Mode_Classic");
			textTypeDescription.text = CLocalisationManager.GetText("FE_Game_Mode_Classic_Text");
			text = "Classic_Mode_";
			break;
		case IGame.GameType.SpeedRun:
			textTypeTitle.text = CLocalisationManager.GetText("Speed Run");
			textTypeDescription.text = CLocalisationManager.GetText("FE_Game_Mode_Speed_Run_Text");
			text = "Speedrun_Mode_";
			break;
		case IGame.GameType.Official:
			textTypeTitle.text = CLocalisationManager.GetText("FE_Game_Mode_Official_Scenarios");
			textTypeDescription.text = CLocalisationManager.GetText("FE_Game_Mode_Official_Scenarios_Text");
			text = "Scenario_Mode_";
			break;
		case IGame.GameType.Custom:
			textTypeTitle.text = CLocalisationManager.GetText("FE_Game_Mode_Custom_Scenarios");
			textTypeDescription.text = CLocalisationManager.GetText("FE_Game_Mode_Custom_Scenarios_Text");
			text = "Custom_Scenario_Mode_";
			break;
		case IGame.GameType.Tutorial:
			textTypeTitle.text = CLocalisationManager.GetText("FE_Help_Tutorial");
			textTypeDescription.text = CLocalisationManager.GetText("FE_Game_Mode_Tutorial_Text");
			text = "Tutorial_Mode_";
			break;
		}
		if (text != null)
		{
			spriteTypeImage.spriteName = text + "A";
			spriteTypeGlow.spriteName = text + "B";
			spriteTypeImage.MarkAsChanged();
			spriteTypeImage.MakePixelPerfect();
			spriteTypeGlow.MarkAsChanged();
			spriteTypeGlow.MakePixelPerfect();
		}
	}

	protected override void Forward()
	{
		switch (CGameManager.gameType)
		{
		case IGame.GameType.Classic:
			CUIManager.instance.SaveBreadcrumbCurrent();
			CGameManager.CreateGame();
			break;
		case IGame.GameType.SpeedRun:
			CUIManager.instance.SaveBreadcrumbCurrent();
			CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("Menu_Sub_Speedrun"));
			break;
		case IGame.GameType.Official:
			CUIManager.instance.SaveBreadcrumbCurrent();
			CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("Menu_Sub_Official"));
			break;
		case IGame.GameType.Custom:
			CUIManager.instance.SaveBreadcrumbCurrent();
			CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("Menu_Sub_Custom"));
			break;
		case IGame.GameType.Tutorial:
		{
			COptionsManager.instance.mbAutoPause = true;
			COptionsManager.instance.mbExtraPopups = tutorialFreePlay;
			COptionsManager.instance.mbBackPause = false;
			PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
			pIETutorialSystem.ResetAndRewind();
			CGameManager.CreateGame(null, Disease.EDiseaseType.TUTORIAL);
			CGSScreen newScreen = CUIManager.instance.GetScreen("GameSetupScreen") as CGSScreen;
			CUIManager.instance.SetActiveScreen(newScreen, 0f, 0f);
			break;
		}
		}
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
		switch (withModule.Name)
		{
		case "1A":
			tutorialFreePlay = false;
			COptionsManager.instance.mbExtraPopups = tutorialFreePlay;
			break;
		}
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
		switch (completedModule.Name)
		{
		case "27B":
			tutorialFreePlay = true;
			COptionsManager.instance.mbExtraPopups = tutorialFreePlay;
			break;
		}
	}

	public void OnTutorialSkip(AurochDigital.Tutorial.Module skippedModule)
	{
	}

	public void OnTutorialModeExit(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialSuspend(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialResume(AurochDigital.Tutorial.Module currentModule)
	{
	}
}
