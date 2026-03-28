// Extracted from Monolith
public class CPauseMPSubScreen : CMainSubScreen
{
	public UIButton buttonQuit;

	public IGameSubScreen optionsSubscreen;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Add(buttonQuit.onClick, Quit);
		EventDelegate.Add(buttonBack.onClick, Back);
	}

	public override void SetActive(bool active)
	{
		base.SetActive(active);
	}

	private void Quit()
	{
		CConfirmOverlay redConfirmOverlay = CUIManager.instance.redConfirmOverlay;
		CConfirmOverlay.PressDelegate pressB = ConfirmQuit;
		redConfirmOverlay.ShowLocalised("MP_Confirm_Quit_Title", "MP_Confirm_Quit_Body", "No", "Yes", null, pressB);
	}

	private void ConfirmQuit()
	{
		CUIManager.instance.popupOverlay.Close();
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
}
