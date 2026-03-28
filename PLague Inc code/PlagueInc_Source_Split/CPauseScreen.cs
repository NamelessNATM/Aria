// Extracted from Monolith
public class CPauseScreen : IGameScreen
{
	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			if (CHUDScreen.instance != null)
			{
				CHUDScreen.instance.AutoCloseChat();
			}
			PIETutorialSystem.SuspendActiveTutorial();
		}
		else
		{
			PIETutorialSystem.ResumeActiveTutorial();
		}
	}

	public void SetSaveState(bool canSave)
	{
		CPauseMainSubScreen cPauseMainSubScreen = GetSubScreen("Pause_Sub_Main") as CPauseMainSubScreen;
		cPauseMainSubScreen.SetSaveEnabled(canSave);
	}

	public void SetLoadState(bool canLoad)
	{
		CPauseMainSubScreen cPauseMainSubScreen = GetSubScreen("Pause_Sub_Main") as CPauseMainSubScreen;
		cPauseMainSubScreen.SetLoadEnabled(canLoad && CGameManager.gameType != IGame.GameType.Tutorial);
	}

	public void OnEnable()
	{
	}

	public void OnDisable()
	{
	}
}
