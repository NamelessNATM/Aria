// Extracted from Monolith
	private enum EStatsLeaderboardsSelection
	{
		Stats,
		Leaderboards
	}

	[Header("Toggles")]
	public UIToggle leaderboards;

	public UIToggle stats;

	[Header("Buttons")]
	public UIButton back;

	public UIButton show;

	[Header("Labels")]
	public UILabel gameModeTitle;

	public UILabel gameModeText;

	[Header("Icon")]
	public UISprite icon;

	public UISprite iconGlow;

	private EStatsLeaderboardsSelection currentSelection = EStatsLeaderboardsSelection.Leaderboards;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Add(leaderboards.onChange, delegate
		{
			OnModeChanged(EStatsLeaderboardsSelection.Leaderboards);
		});
		EventDelegate.Add(stats.onChange, delegate
		{
			OnModeChanged(EStatsLeaderboardsSelection.Stats);
		});
		EventDelegate.Add(back.onClick, OnBackClicked);
		EventDelegate.Add(show.onClick, OnShowClicked);
		leaderboards.value = true;
		OnModeChanged(EStatsLeaderboardsSelection.Leaderboards, force: true);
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
			EStatsLeaderboardsSelection eStatsLeaderboardsSelection = currentSelection;
			if (component == leaderboards)
			{
				eStatsLeaderboardsSelection = EStatsLeaderboardsSelection.Leaderboards;
			}
			else if (component == stats)
			{
				eStatsLeaderboardsSelection = EStatsLeaderboardsSelection.Stats;
			}
			if (currentSelection != eStatsLeaderboardsSelection)
			{
				SetInfoPanel(eStatsLeaderboardsSelection);
			}
		}
		leaderboards.value = false;
		stats.value = false;
	}

	private void OnModeChanged(EStatsLeaderboardsSelection selection, bool force = false)
	{
		if (force || UIToggle.current.value)
		{
			SetInfoPanel(selection);
			if (CSteamControllerManager.instance.controllerNavActive)
			{
				OnShowClicked();
			}
		}
	}

	private void SetInfoPanel(EStatsLeaderboardsSelection selection)
	{
		currentSelection = selection;
		switch (currentSelection)
		{
		case EStatsLeaderboardsSelection.Leaderboards:
			gameModeTitle.text = CLocalisationManager.GetText("FE_Leaderboards");
			gameModeText.text = CLocalisationManager.GetText("FE_Leaderboards_Text");
			icon.spriteName = "Icon_Game_Leaderboards_A";
			iconGlow.spriteName = "Icon_Game_Leaderboards_B";
			break;
		case EStatsLeaderboardsSelection.Stats:
			gameModeTitle.text = CLocalisationManager.GetText("FE_Stats");
			gameModeText.text = CLocalisationManager.GetText("FE_Stats_Text");
			icon.spriteName = "Icon_Game_Stats_A";
			iconGlow.spriteName = "Icon_Game_Stats_B";
			break;
		}
		icon.MakePixelPerfect();
		iconGlow.MakePixelPerfect();
	}

	private void OnBackClicked()
	{
		CUIManager.instance.GoBack();
	}

	private void OnShowClicked()
	{
		switch (currentSelection)
		{
		case EStatsLeaderboardsSelection.Leaderboards:
			CUIManager.instance.SaveBreadcrumbCurrent();
			CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("Main_Sub_Highscore"));
			break;
		case EStatsLeaderboardsSelection.Stats:
			CUIManager.instance.SaveBreadcrumbCurrent();
			CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("Main_Sub_Statistics"));
			break;
		}
		base.gameObject.SetActive(value: false);
	}

	public override void SetActive(bool b)
	{
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(value: true);
		}
		base.SetActive(b);
	}
}
