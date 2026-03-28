// Extracted from Monolith
public class CMainHelpSubScreen : CMainSubScreen
{
	public UIButton buttonTutorial;

	public UIButton buttonHowToPlay;

	public CConfirmOverlay mpConfirm;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(buttonTutorial.onClick, ConfirmTutorial);
		EventDelegate.Set(buttonHowToPlay.onClick, HowToPlay);
	}

	public override void SetActive(bool active)
	{
		base.SetActive(active);
		if (active)
		{
			mpConfirm = CUIManager.instance.redConfirmOverlay;
		}
	}

	private void ConfirmTutorial()
	{
		CConfirmOverlay cConfirmOverlay = mpConfirm;
		CConfirmOverlay.PressDelegate pressB = StartTutorial;
		cConfirmOverlay.ShowLocalised("XML Title", "XML Start Tutorial?", "No", "Yes", null, pressB);
	}

	private void HowToPlay()
	{
		CUIManager.instance.SaveBreadcrumbCurrent();
		gameScreen.HideSubScreen("Start");
		CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("Main_Sub_HowToPlay"));
	}

	private void StartTutorial()
	{
		CGSScreen newScreen = CUIManager.instance.GetScreen("GameSetupScreen") as CGSScreen;
		CUIManager.instance.SetActiveScreen(newScreen, 0f, 0f);
	}
}
