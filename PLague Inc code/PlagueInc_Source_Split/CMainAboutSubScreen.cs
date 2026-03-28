// Extracted from Monolith
public class CMainAboutSubScreen : CMainSubScreen
{
	public UIButton buttonCredits;

	public UIButton buttonLisences;

	public UIButton buttonReport;

	public UIButton buttonPrivacy;

	public UIButton buttonHowToPlay;

	public UILabel labelVersion;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(buttonCredits.onClick, Credits);
		EventDelegate.Set(buttonLisences.onClick, Licenses);
		EventDelegate.Set(buttonReport.onClick, Report);
		EventDelegate.Set(buttonPrivacy.onClick, Privacy);
		EventDelegate.Set(buttonHowToPlay.onClick, HowToPlay);
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			labelVersion.text = CLocalisationManager.GetText("FE_Info_Text").Replace("%version", COptionsManager.instance.version) + " (MP: " + (CNetworkManager.network as CNetworkSteam).GameNetworkVersion + ")";
		}
	}

	private void Credits()
	{
		CUIManager.instance.SaveBreadcrumbCurrent();
		gameScreen.HideSubScreen("Start");
		CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("Menu_Sub_Credits"));
	}

	private void Licenses()
	{
		CUIManager.instance.SaveBreadcrumbCurrent();
		gameScreen.HideSubScreen("Start");
		CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("Menu_Sub_Licenses"));
	}

	private void Report()
	{
		CUIManager.instance.SaveBreadcrumbCurrent();
		gameScreen.HideSubScreen("Start");
		CMainReportSubScreen cMainReportSubScreen = gameScreen.GetSubScreen("Menu_Sub_ReportBug") as CMainReportSubScreen;
		cMainReportSubScreen.SetDefaults();
		CUIManager.instance.SetSubScreen(cMainReportSubScreen);
	}

	private void Privacy()
	{
		CUIManager.instance.SaveBreadcrumbCurrent();
		gameScreen.HideSubScreen("Start");
		CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("Menu_Sub_Privacy"));
	}

	private void HowToPlay()
	{
		CUIManager.instance.SaveBreadcrumbCurrent();
		gameScreen.HideSubScreen("Start");
		CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("Main_Sub_HowToPlay"));
	}
}
