// Extracted from Monolith
	public enum ContextState
	{
		World,
		Country
	}

	public delegate void StateChange(ContextState state);

	[Header("UI Elements")]
	public HudBarObject humanBar;

	protected HudBarObject currentHumanBar;

	public HudTextObject humanText;

	protected HudTextObject currentHumanText;

	public UILabel contextTitleText;

	public UIButton buttonContext;

	public UIButton buttonContextBox;

	public DefconObject defconObject;

	[Header("Trait / Border Icons")]
	public List<CountryIcon> mpIcons;

	public List<CountryBorder> borderIcons;

	private ContextState _state;

	[Header("Ability Screens")]
	public CHUDAbilitySubScreen abilitySubScreen;

	public CHUDAbilitiesHelpSubScreen abilityHelpSubScreen;

	protected CHUDScreen hudScreen;

	protected Disease mpDisease;

	protected LocalDisease mpLocalDisease;

	private EAbilityType[] allAbilities;

	private IDictionary<EAbilityType, bool> activeAbilities = new Dictionary<EAbilityType, bool>();

	public Country Country { get; private set; }

	public ContextState State
	{
		get
		{
			return _state;
		}
		set
		{
			_state = value;
			if (this.StateChanged != null)
			{
				this.StateChanged(value);
			}
		}
	}

	protected Population.Type PopType { get; set; }

	public event StateChange StateChanged;

	public override void Initialise()
	{
		base.Initialise();
		hudScreen = (CHUDScreen)gameScreen;
		EventDelegate.Set(buttonContext.onClick, OpenContextScreen);
		EventDelegate.Set(buttonContextBox.onClick, OpenContextScreen);
		if (!GetType().IsSubclassOf(typeof(CHUDContextSubScreen)))
		{
			TutorialSystem.RegisterInterface(this);
		}
	}

	public override void Setup()
	{
		mpDisease = null;
		if (CGameManager.localPlayerInfo != null)
		{
			mpDisease = CGameManager.localPlayerInfo.disease;
		}
		currentHumanBar = humanBar;
		currentHumanText = humanText;
		allAbilities = (EAbilityType[])Enum.GetValues(typeof(EAbilityType));
		activeAbilities.Clear();
	}

	protected void AddAbility(EAbilityType type)
	{
		ActiveAbility aa = CGameManager.game.Abilities[type];
		if (!abilitySubScreen)
		{
			UnityEngine.Debug.LogError(string.Concat("Tried to add ability of type '", type, "' but no subscreen"));
		}
		else if (!abilityHelpSubScreen)
		{
			UnityEngine.Debug.LogError(string.Concat("Tried to add ability of type '", type, "' but no help subscreen"));
		}
		else
		{
			abilitySubScreen.AddAbility(type, aa);
			abilityHelpSubScreen.AddAbility(type, aa);
		}
		activeAbilities[type] = true;
	}

	public override void SetActive(bool active)
	{
		base.SetActive(active);
		if (active)
		{
			mpDisease = CGameManager.localPlayerInfo.disease;
			Refresh();
		}
	}

	public virtual void CheckAbilities()
	{
		for (int i = 0; i < allAbilities.Length; i++)
		{
			if (!activeAbilities.ContainsKey(allAbilities[i]) && mpDisease.IsAbilityActive(allAbilities[i].ToString()))
			{
				AddAbility(allAbilities[i]);
			}
		}
	}

	public override void Refresh()
	{
		if (mpDisease != null && !(CGameManager.game == null))
		{
			if (State == ContextState.Country)
			{
				RefreshContextCountry();
			}
			else if (State == ContextState.World)
			{
				RefreshContextWorld();
			}
			SetBar();
			if (CGameManager.game.CurrentGameState == IGame.GameState.InProgress)
			{
				CheckAbilities();
			}
		}
	}

	public void RefreshBorders()
	{
	}

	public void OpenContextScreen()
	{
		if (State == ContextState.World)
		{
			CUIManager.instance.OpenWorldScreen();
		}
		else if (State == ContextState.Country)
		{
			if (CGameManager.gameType == IGame.GameType.Tutorial && TutorialSystem.IsModuleActive("17A"))
			{
				PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
				pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
			}
			else
			{
				CUIManager.instance.OpenCountryScreen(Country, mpLocalDisease.disease);
			}
		}
	}

	public void SetContextWorld()
	{
		Country = null;
		mpLocalDisease = null;
		contextTitleText.text = CLocalisationManager.GetText("World");
		CountryIcon.HideIcons(mpIcons);
		foreach (CountryBorder borderIcon in borderIcons)
		{
			borderIcon.Country = null;
		}
		State = ContextState.World;
		Refresh();
	}

	protected virtual void RefreshContextWorld()
	{
		long currentTotalInfected = mpDisease.GetCurrentTotalInfected();
		long totalDead = World.instance.GetTotalDead();
		currentHumanText.SetInfectedSprite("Infected");
		currentHumanText.SetInfectedText("IG_Infected");
		currentHumanText.SetInfectedNumber(currentTotalInfected.ToString());
		currentHumanText.SetDeadNumber(totalDead.ToString());
	}

	public void SetContextCountry(Country country)
	{
		if (country.originalPopulation == 0L)
		{
			SetContextWorld();
			return;
		}
		Country = country;
		mpLocalDisease = mpDisease.GetLocalDisease(country);
		contextTitleText.text = CLocalisationManager.GetText(country.name);
		CountryIcon.SetIcons(mpIcons, Country);
		foreach (CountryBorder borderIcon in borderIcons)
		{
			borderIcon.Country = Country;
		}
		State = ContextState.Country;
		Refresh();
	}

	protected virtual void RefreshContextCountry()
	{
		if (CGameManager.IsMultiplayerGame)
		{
			LocalDisease localDisease = null;
			LocalDisease localDisease2 = null;
			if (CGameManager.gameType == IGame.GameType.VersusMP)
			{
				MultiplayerGame multiplayerGame = (MultiplayerGame)CGameManager.game;
				localDisease = Country.GetLocalDisease(multiplayerGame.GetMyDisease());
				localDisease2 = Country.GetLocalDisease(multiplayerGame.GetTheirDisease());
			}
			else if (CGameManager.gameType == IGame.GameType.CoopMP)
			{
				CooperativeGame cooperativeGame = (CooperativeGame)CGameManager.game;
				localDisease = Country.GetLocalDisease(cooperativeGame.GetMyDisease());
				localDisease2 = Country.GetLocalDisease(cooperativeGame.GetTheirDisease());
			}
			if (CGameManager.game.CanSeeDots(Country))
			{
				currentHumanText.SetInfectedSprite("Infected");
				currentHumanText.SetInfectedText("IG_Infected");
				currentHumanText.SetInfectedNumber(localDisease.infectedPopulation.ToString());
				currentHumanText.SetDeadNumber((localDisease.killedPopulation + localDisease2.killedPopulation).ToString());
			}
			else
			{
				currentHumanText.SetInfectedSprite("Unknown");
				currentHumanText.SetInfectedText("Stats_Unknown");
				currentHumanText.SetInfectedNumber(Country.originalPopulation.ToString());
				currentHumanText.SetDeadNumber((localDisease.killedPopulation + localDisease2.killedPopulation).ToString());
			}
		}
		else
		{
			currentHumanText.SetInfectedNumber(mpLocalDisease.infectedPopulation.ToString());
			currentHumanText.SetDeadNumber(mpLocalDisease.killedPopulation.ToString());
		}
		foreach (CountryBorder borderIcon in borderIcons)
		{
			borderIcon.Refresh();
		}
	}

	protected Population Population(Population.Type type)
	{
		if (State == ContextState.Country)
		{
			return new Population(Country, type);
		}
		return new Population(World.instance, type);
	}

	protected virtual void SetBar()
	{
		currentHumanBar.Population = Population(global::Population.Type.Standard);
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
		switch (completedModule.Name)
		{
		case "17A":
			if (Country != null && mpLocalDisease != null)
			{
				CUIManager.instance.OpenCountryScreen(Country, mpLocalDisease.disease);
			}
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
