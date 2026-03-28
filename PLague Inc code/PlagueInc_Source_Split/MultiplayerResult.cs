// Extracted from Monolith
	public enum MultiplayerResult
	{
		None,
		Win,
		Lose,
		Draw
	}

	public UILabel resultTitle;

	public UILabel resultSubTitle;

	public UILabel resultDescription;

	public UIButton endGameButton;

	public UIButton continueButton;

	private MultiplayerResult result;

	public override void Initialise()
	{
		base.Initialise();
		if (endGameButton != null)
		{
			EventDelegate.Set(endGameButton.onClick, GoToEndScreen);
		}
		if (continueButton != null)
		{
			EventDelegate.Set(continueButton.onClick, Continue);
		}
	}

	public void SetEnding(IGame.GameType gameType, Disease d, MultiplayerResult result, IGame.EndGameResult resultType)
	{
		this.result = result;
		string tagName = string.Empty;
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		bool flag = true;
		switch (gameType)
		{
		case IGame.GameType.VersusMP:
			switch (resultType)
			{
			case IGame.EndGameResult.Infected:
				text = "MP_End_Popup_Full_Infected_Subtitle_";
				text2 = "MP_End_Popup_Full_Infected_Text_";
				break;
			case IGame.EndGameResult.Dead:
				text = "MP_End_Popup_Disease_Dead_Subtitle_";
				text2 = "MP_End_Popup_Disease_Dead_Text_";
				break;
			case IGame.EndGameResult.Cured:
				text = "MP_End_Popup_Disease_Cure_Subtitle_";
				text2 = "MP_End_Popup_Disease_Cure_Text_";
				break;
			case IGame.EndGameResult.Disconnected:
				text = "MP_End_Popup_Disconnect_Subtitle_";
				text2 = "MP_End_Popup_Disconnect_Text_";
				break;
			case IGame.EndGameResult.Resigned:
				text = "MP_End_Popup_Resigned_Subtitle_";
				text2 = "MP_End_Popup_Resigned_Text_";
				break;
			case IGame.EndGameResult.Destroyed:
				text = "MP_End_Popup_Destroyed_Subtitle_";
				text2 = "MP_End_Popup_Destroyed_Text_";
				break;
			}
			break;
		case IGame.GameType.CoopMP:
			switch (resultType)
			{
			case IGame.EndGameResult.Dead:
				text = "Coop_End_Popup_Dead_Subtitle_";
				text2 = "Coop_End_Popup_Dead_Text_";
				break;
			case IGame.EndGameResult.Cured:
				text = "Coop_End_Popup_Cured_Subtitle_";
				text2 = "Coop_End_Popup_Cured_Text_";
				break;
			case IGame.EndGameResult.Disconnected:
			case IGame.EndGameResult.Resigned:
				text = "FE_Multiplayer_PopUp_Connection_Lost_Title";
				text2 = "FE_Multiplayer_PopUp_Connection_Lost_Text";
				flag = false;
				break;
			}
			break;
		}
		if (flag)
		{
			switch (result)
			{
			case MultiplayerResult.Win:
				tagName = "FE_EndGame_Title_Victory";
				text3 = "Win";
				break;
			case MultiplayerResult.Draw:
				tagName = "FE_EndGame_Title_Draw";
				text3 = "Draw";
				break;
			case MultiplayerResult.Lose:
				tagName = "FE_EndGame_Title_Defeat";
				text3 = "Loss";
				break;
			}
		}
		Disease disease = CGameManager.localPlayerInfo.disease;
		Disease disease2 = ((CGameManager.localPlayerInfo.disease != World.instance.diseases[0]) ? World.instance.diseases[0] : World.instance.diseases[1]);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (result == MultiplayerResult.Win)
		{
			num = Mathf.RoundToInt((float)World.instance.GetTotalHealthy() / (float)World.instance.totalPopulation * 100f);
			num2 = Mathf.RoundToInt(MPPlayerData.GetPlayerDeadPercentage(disease, PlayerDataContext.World));
			num3 = Mathf.RoundToInt(MPPlayerData.GetPlayerDeadPercentage(disease2, PlayerDataContext.World));
		}
		else
		{
			num = Mathf.CeilToInt((float)World.instance.GetTotalHealthy() / (float)World.instance.totalPopulation * 100f);
			num2 = Mathf.FloorToInt(MPPlayerData.GetPlayerDeadPercentage(disease, PlayerDataContext.World));
			num3 = Mathf.FloorToInt(MPPlayerData.GetPlayerDeadPercentage(disease2, PlayerDataContext.World));
		}
		resultTitle.text = CLocalisationManager.GetText(tagName);
		resultSubTitle.text = CLocalisationManager.GetText(text + text3).Replace("%plague1", disease.name).Replace("%plague2", disease2.name)
			.Replace("%deadpercent1", num2.ToString())
			.Replace("%deadpercent2", num3.ToString())
			.Replace("%s", World.instance.DiseaseTurn.ToString())
			.Replace("%healthy", num.ToString());
		resultDescription.text = CLocalisationManager.GetText(text2 + text3).Replace("%plague1", disease.name).Replace("%plague2", disease2.name)
			.Replace("%deadpercent1", num2.ToString())
			.Replace("%deadpercent2", num3.ToString())
			.Replace("%s", World.instance.DiseaseTurn.ToString())
			.Replace("%healthy", num.ToString());
	}

	public void Continue()
	{
		CHUDScreen cHUDScreen = CUIManager.instance.GetScreen("HUDScreen") as CHUDScreen;
		if (cHUDScreen != null)
		{
			cHUDScreen.SetEnable(enabled: true);
		}
		CUIManager.instance.HideOverlay(this, -1f);
		CHUDScreen.instance.MPGameEnded(result);
		CInterfaceManager.instance.resultOverlay = null;
	}

	public void GoToEndScreen()
	{
		CUIManager.instance.HideOverlay(this, -1f);
		CInterfaceManager.instance.Cleanup();
		CUIManager.instance.SetActiveScreen("MP_EndScreen", 0f, 0f);
	}
}
