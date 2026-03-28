// Extracted from Monolith
public class MultiplayerGameModeScreen : IGameSubScreen
{
	[Header("Toggles")]
	public UIToggle quickMatch;

	public UIToggle coop;

	public UIToggle howToPlay;

	[Header("Icons")]
	public UISprite gameTypeIcon_A;

	public UISprite gameTypeIcon_B;

	[Header("Buttons")]
	public UIButton back;

	public UIButton play;

	public UIButton next;

	[Header("Labels")]
	public UILabel gameModeTitle;

	public UILabel gameModeText;

	private IGame.GameType currentGameType = IGame.GameType.VersusMP;

	private IGame.GameType? currentInfoPanelGameType;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Add(quickMatch.onChange, delegate
		{
			OnModeChanged(IGame.GameType.VersusMP);
		});
		EventDelegate.Add(coop.onChange, delegate
		{
			OnModeChanged(IGame.GameType.CoopMP);
		});
		EventDelegate.Add(howToPlay.onChange, delegate
		{
			OnModeChanged(IGame.GameType.Invalid);
		});
		EventDelegate.Add(back.onClick, OnBackClicked);
		EventDelegate.Add(play.onClick, OnPlayClicked);
		EventDelegate.Add(next.onClick, OnNextClicked);
		quickMatch.value = true;
		OnModeChanged(IGame.GameType.VersusMP, force: true);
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
			IGame.GameType? gameType = null;
			if (component == quickMatch)
			{
				gameType = IGame.GameType.VersusMP;
			}
			else if (component == coop)
			{
				gameType = IGame.GameType.CoopMP;
			}
			else if (component == howToPlay)
			{
				gameType = IGame.GameType.Invalid;
			}
			if (gameType.HasValue)
			{
				IGame.GameType? gameType2 = currentInfoPanelGameType;
				if (gameType2.HasValue)
				{
					IGame.GameType? gameType3 = currentInfoPanelGameType;
					if (gameType3.GetValueOrDefault() == gameType.GetValueOrDefault() && !(gameType3.HasValue ^ gameType.HasValue))
					{
						goto IL_00ef;
					}
				}
				SetInfoPanel(gameType.Value);
				currentInfoPanelGameType = gameType;
			}
		}
		goto IL_00ef;
		IL_00ef:
		quickMatch.value = false;
		coop.value = false;
		howToPlay.value = false;
	}

	private void OnModeChanged(IGame.GameType gameType, bool force = false)
	{
		if (!force && !UIToggle.current.value)
		{
			return;
		}
		SetInfoPanel(gameType);
		if (CSteamControllerManager.instance.controllerNavActive)
		{
			if (gameType == IGame.GameType.Invalid)
			{
				OnNextClicked();
			}
			else
			{
				OnPlayClicked();
			}
		}
	}

	private void SetInfoPanel(IGame.GameType gameType)
	{
		currentGameType = gameType;
		switch (currentGameType)
		{
		case IGame.GameType.VersusMP:
			gameModeTitle.text = CLocalisationManager.GetText("MP_Mode_Screen_Vs_Game_Mode_Title");
			gameModeText.text = CLocalisationManager.GetText("MP_Mode_Screen_Vs_Game_Mode_Text");
			gameTypeIcon_A.spriteName = "Icon_Lobby_Versus_A";
			gameTypeIcon_B.spriteName = "Icon_Lobby_Versus_B";
			break;
		case IGame.GameType.CoopMP:
			gameModeTitle.text = CLocalisationManager.GetText("MP_Mode_Screen_Co_Op_Game_Mode_Title");
			gameModeText.text = CLocalisationManager.GetText("MP_Mode_Screen_Co_Op_Game_Mode_Text");
			gameTypeIcon_A.spriteName = "Icon_Lobby_Coop_A";
			gameTypeIcon_B.spriteName = "Icon_Lobby_Coop_B";
			break;
		case IGame.GameType.Invalid:
			gameModeTitle.text = CLocalisationManager.GetText("FE_Help_Guide_Title_MP");
			gameModeText.text = CLocalisationManager.GetText("MP_Mode_Screen_How_To_Play_Text");
			gameTypeIcon_A.spriteName = "Tutorial_Mode_A";
			gameTypeIcon_B.spriteName = "Tutorial_Mode_B";
			break;
		}
		play.gameObject.SetActive(currentGameType != IGame.GameType.Invalid);
		next.gameObject.SetActive(currentGameType == IGame.GameType.Invalid);
	}

	private void OnBackClicked()
	{
		CUIManager.instance.GoBack();
	}

	private void OnPlayClicked()
	{
		if (currentGameType != IGame.GameType.CoopMP)
		{
			currentGameType = IGame.GameType.VersusMP;
		}
		CUIManager.instance.SaveBreadcrumbCurrent();
		MultiplayerLobbyScreen multiplayerLobbyScreen = gameScreen.GetSubScreen("MultiplayerLobby") as MultiplayerLobbyScreen;
		multiplayerLobbyScreen.SetGameType(currentGameType);
		CUIManager.instance.SetSubScreen(multiplayerLobbyScreen);
	}

	private void OnNextClicked()
	{
		IGameSubScreen subScreen = gameScreen.GetSubScreen("Main_Sub_HowToPlay_MP");
		CUIManager.instance.SaveBreadcrumbCurrent();
		CUIManager.instance.SetSubScreen(subScreen);
	}
}
