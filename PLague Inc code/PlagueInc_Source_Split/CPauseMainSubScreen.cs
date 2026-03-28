// Extracted from Monolith
public class CPauseMainSubScreen : CMainSubScreen
{
	public UIButton buttonQuit;

	public UIButton buttonLoad;

	public UIButton buttonSave;

	public UIButton buttonRestart;

	public IGameSubScreen optionsSubscreen;

	public IGameSubScreen saveSubscreen;

	public IGameSubScreen loadSubscreen;

	public IGameSubScreen helpSubscreen;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Add(buttonQuit.onClick, Quit);
		EventDelegate.Add(buttonBack.onClick, Back);
		EventDelegate.Add(buttonRestart.onClick, Restart);
		buttonSave.GetComponent<ButtonChooseSubScreen>().onClickCallback = OnSaveClicked;
	}

	public override void SetActive(bool active)
	{
		base.SetActive(active);
		if (active)
		{
			SetLoadEnabled(CGameManager.saves.GetSavedGames().Count > 0);
			if (CGameManager.gameType == IGame.GameType.Tutorial)
			{
				buttonSave.GetComponent<ButtonChooseSubScreen>().enabled = false;
			}
			else
			{
				buttonSave.GetComponent<ButtonChooseSubScreen>().enabled = true;
			}
		}
	}

	private void Quit()
	{
		CConfirmOverlay redConfirmOverlay = CUIManager.instance.redConfirmOverlay;
		CPauseSaveSubScreen cPauseSaveSubScreen = saveSubscreen as CPauseSaveSubScreen;
		if (cPauseSaveSubScreen.isGameSavedDuringThisPlaythrough)
		{
			CConfirmOverlay.PressDelegate pressB = ConfirmQuit;
			redConfirmOverlay.ShowLocalised("IG_Confirm_Exit_Title", "FE_Are_You_Sure", "No", "Yes", null, pressB);
		}
		else
		{
			CConfirmOverlay.PressDelegate pressB = ConfirmQuit;
			redConfirmOverlay.ShowLocalised("IG_No_Save_Game_Warning_Title", "IG_No_Save_Game_Warning_Text", "No", "Yes", null, pressB);
		}
	}

	private void ConfirmQuit()
	{
		string text = ((!CGameManager.IsMultiplayerGame) ? "Main_Sub_NewGame" : "Main_Sub_Multi");
		if (CGameManager.IsMultiplayerGame)
		{
			CNetworkManager.network.TerminateAndReinitialise();
		}
		CGameManager.ClearGame();
		CUIManager.instance.SetupScreens();
		DynamicMusic.instance.FadeOut();
		IGameScreen screen = CUIManager.instance.GetScreen("MainMenuScreen");
		CUIManager.instance.ClearHistory();
		List<IGameSubScreen> list = new List<IGameSubScreen>();
		list.Add(screen.GetSubScreen("Main_Sub_Main"));
		CUIManager.instance.SaveBreadcrumb(screen, list);
		list.Clear();
		list.Add(screen.GetSubScreen(text));
		CUIManager.instance.SetActiveScreen(screen, 0f, 0f, list);
		TutorialSystem.Instance.ResetAndRewind();
	}

	private void Restart()
	{
		CConfirmOverlay redConfirmOverlay = CUIManager.instance.redConfirmOverlay;
		CPauseSaveSubScreen cPauseSaveSubScreen = saveSubscreen as CPauseSaveSubScreen;
		if (cPauseSaveSubScreen.isGameSavedDuringThisPlaythrough)
		{
			CConfirmOverlay.PressDelegate pressB = ConfirmRestart;
			redConfirmOverlay.ShowLocalised("IG_Confirm_Exit_Title", "FE_Are_You_Sure", "No", "Yes", null, pressB);
		}
		else
		{
			CConfirmOverlay.PressDelegate pressB = ConfirmRestart;
			redConfirmOverlay.ShowLocalised("IG_No_Save_Game_Warning_Title", "IG_No_Save_Game_Warning_Text", "No", "Yes", null, pressB);
		}
	}

	private void ConfirmRestart()
	{
		IGame.GameType gameType = CGameManager.gameType;
		Disease.EDiseaseType diseaseType = CGameManager.localPlayerInfo.disease.diseaseType;
		Scenario currentLoadedScenario = CGameManager.game.CurrentLoadedScenario;
		CGSScreen cGSScreen = CUIManager.instance.GetScreen("GameSetupScreen") as CGSScreen;
		Disease.ECheatType[] cheats = cGSScreen.cheats;
		CGameManager.ClearGame();
		TutorialSystem.Instance.ResetAndRewind();
		DynamicMusic.instance.FadeOut();
		CUIManager.instance.ClearHistory();
		CUIManager.instance.SetupScreens();
		CGameManager.gameType = gameType;
		cGSScreen.cheats = cheats;
		cGSScreen.resetCheatsOnEnter = false;
		if (CGameManager.gameType == IGame.GameType.SpeedRun)
		{
			CGameManager.CreateGame(currentLoadedScenario, diseaseType);
		}
		else
		{
			CGameManager.CreateGame(currentLoadedScenario);
		}
		cGSScreen.OnClickNext();
		cGSScreen.OnClickNext();
		cGSScreen.OnClickNext();
	}

	public void SetSaveEnabled(bool b)
	{
		buttonSave.isEnabled = b;
	}

	private void OnSaveClicked(bool active)
	{
		if (!active)
		{
			CConfirmOverlay standardConfirmOverlay = CUIManager.instance.standardConfirmOverlay;
			standardConfirmOverlay.ShowLocalised("Tutorial_Save_Game_Warning_Title", "Tutorial_Save_Game_Warning_Text", null, "OK");
		}
	}

	public void SetLoadEnabled(bool b)
	{
		buttonLoad.isEnabled = b;
	}
}
