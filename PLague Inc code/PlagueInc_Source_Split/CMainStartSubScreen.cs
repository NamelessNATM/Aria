// Extracted from Monolith
public class CMainStartSubScreen : CMainSubScreen
{
	public UIButton buttonSinglePlayer;

	public UIButton buttonMultiPlayer;

	public UIButton buttonScenarioCreator;

	public UIButton buttonLeaderboard;

	public UIButton buttonOptions;

	public UIButton buttonQuit;

	public UIButton buttonLoad;

	public GameObject[] otherObjects;

	public CConfirmOverlay mpConfirm;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(buttonSinglePlayer.onClick, SinglePlayer);
		EventDelegate.Set(buttonMultiPlayer.onClick, MultiPlayer);
		EventDelegate.Set(buttonScenarioCreator.onClick, ScenarioCreator);
		EventDelegate.Set(buttonLeaderboard.onClick, Leaderboard);
		EventDelegate.Set(buttonOptions.onClick, Options);
		EventDelegate.Set(buttonQuit.onClick, Quit);
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			CGameManager.gameType = IGame.GameType.Classic;
			bool flag = CGameManager.saves.GetSavedGames().Count > 0;
			buttonLoad.isEnabled = flag;
			if (flag)
			{
				EventDelegate.Set(buttonLoad.onClick, Load);
			}
			else
			{
				EventDelegate.Set(buttonLoad.onClick, null);
			}
			if (PlayerPrefs.GetInt("isRunINBG", -1) > -1)
			{
				Application.runInBackground = PlayerPrefs.GetInt("isRunINBG") == 1;
			}
			PlayerPrefs.SetInt("isRunInBG", Application.runInBackground ? 1 : 0);
		}
		for (int i = 0; i < otherObjects.Length; i++)
		{
			otherObjects[i].SetActive(b);
		}
	}

	private void SinglePlayer()
	{
		CUIManager.instance.SaveBreadcrumbCurrent();
		gameScreen.HideSubScreen("Start");
		CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("Main_Sub_NewGame"));
	}

	public void ScenarioCreator()
	{
		mpConfirm = CUIManager.instance.redConfirmOverlay;
		CConfirmOverlay.PressDelegate pressA = delegate
		{
			Analytics.Event("Scenario Creator Launch Cancel");
		};
		CConfirmOverlay.PressDelegate pressB = delegate
		{
			try
			{
				Analytics.Event("Scenario Creator Main Game Launch");
				string empty2 = string.Empty;
				empty2 = "PlagueIncSC.exe";
				Proc proc = ProcessChecker.CheckIfProcessIsRunning(empty2.Substring(0, 11));
				if (proc == null)
				{
					Process process = new Process();
					process.StartInfo.FileName = empty2;
					process.StartInfo.ErrorDialog = false;
					process.StartInfo.Arguments = string.Empty;
					process.Start();
				}
				else
				{
					Process processById = Process.GetProcessById(proc.pid);
					processById.StartInfo.FileName = empty2;
					processById.StartInfo.ErrorDialog = false;
					processById.StartInfo.Arguments = string.Empty;
					processById.CloseMainWindow();
					processById.Start();
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.Log(ex.Message);
			}
		};
		string empty = string.Empty;
		empty = "UI_Scenario_Creator_Info_Text_Windows";
		mpConfirm.ShowLocalised("UI_Scenario_Creator_Info_Title", empty, "MP_Cancel", "UI_Launch", pressA, pressB);
	}

	private void MultiPlayer()
	{
		if (!CNetworkManager.network || !CNetworkManager.network.IsInternetAvailable)
		{
			CMainMenuScreen cMainMenuScreen = gameScreen as CMainMenuScreen;
			cMainMenuScreen.OnNetworkConnectionError();
			return;
		}
		UnityEngine.Debug.Log("---(CNetworkManager.network as CNetworkSteam).GameNetworkVersion:" + (CNetworkManager.network as CNetworkSteam).GameNetworkVersion + ", CGameManager.multiplayerVersionRequired:" + CGameManager.multiplayerVersionRequired + ", CGameManager.betaMultiplayerVersionRequired:" + CGameManager.betaMultiplayerVersionRequired);
		if ((CNetworkManager.network as CNetworkSteam).GameNetworkVersion < CGameManager.multiplayerVersionRequired)
		{
			UnityEngine.Debug.Log("NOPE");
			CMainMenuScreen cMainMenuScreen2 = gameScreen as CMainMenuScreen;
			cMainMenuScreen2.OnMultiplayerVersionError();
		}
		else
		{
			Analytics.Event("Start Multiplayer");
			CGameManager.gameType = IGame.GameType.Classic;
			CUIManager.instance.SaveBreadcrumbCurrent();
			gameScreen.HideSubScreen("Start");
			CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("Main_Sub_Multi"));
		}
	}

	private void Load()
	{
		CUIManager.instance.SaveBreadcrumbCurrent();
		gameScreen.HideSubScreen("Start");
		CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("Menu_Sub_Load"));
	}

	private void Leaderboard()
	{
		CUIManager.instance.SaveBreadcrumbCurrent();
		gameScreen.HideSubScreen("Start");
		CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("Main_Sub_Stats_Select"));
	}

	private void Options()
	{
		CUIManager.instance.SaveBreadcrumbCurrent();
		gameScreen.HideSubScreen("Start");
		CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("Main_Sub_Options"));
	}

	private void Quit()
	{
		mpConfirm = CUIManager.instance.redConfirmOverlay;
		CConfirmOverlay cConfirmOverlay = mpConfirm;
		CConfirmOverlay.PressDelegate pressB = QuitGame;
		cConfirmOverlay.ShowLocalised("IG_Confirm_Exit_Title", "FE_Are_You_Sure", "No", "Yes", null, pressB);
	}

	private void QuitGame()
	{
		Analytics.Event("Game Closed");
		Application.Quit();
	}

	protected override void Back()
	{
	}
}
