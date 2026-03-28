// Extracted from Monolith
public class CWorldScreen : IGameScreen, ITutorial
{
	public static CWorldScreen instance;

	public Camera WorldCamera;

	[Header("General")]
	public UILabel mpTitle;

	public UIButton buttonHelp;

	[Header("Border Status")]
	public UILabel BoarderOpenText;

	public UILabel BoarderClosedText;

	public UILabel AirOpenText;

	public UILabel AirClosedText;

	public UILabel SeaOpenText;

	public UILabel SeaClosedText;

	public DefconObject defcon;

	[Header("Map")]
	public UIToggle mapRich;

	public UIToggle mapPoor;

	public UIToggle mapRural;

	public UIToggle mapUrban;

	public UIToggle mapHot;

	public UIToggle mapCold;

	public UIToggle mapHumid;

	public UIToggle mapArid;

	[Header("Chart")]
	public PieChart Chart;

	public UILabel ChartTotal;

	public UIImageButton GraphExpand;

	public UIImageButton CureExpand;

	public UIEventListener GraphWholeExpand;

	public UIEventListener CureWholeExpand;

	[Header("Cure")]
	public UILabel StatusValue;

	public UILabel StatusPercent;

	public UILabel StatusDays;

	public UISlider StatusCureBar;

	public UISprite StatusCureFlask;

	[Header("Research Countries")]
	public UILabel[] KeyCountries;

	[Header("Research Priority")]
	public UILabel PriorityValue;

	public UILabel PriorityDestroyedTitle;

	public UILabel PriorityActiveTitle;

	public UILabel PriorityPotentialTitle;

	public UISlider PriorityActiveBar;

	public UISlider PriorityDestroyedBar;

	[Header("Stats")]
	public UILabel StatsDeadValue;

	public UILabel StatsInfectedValue;

	public UILabel StatsHealthyValue;

	public UILabel statsZombieValue;

	public GameObject statsZombieObject;

	[Header("Status")]
	public UILabel StatusTitle;

	public StatusLabel statusTemplate;

	public GameObject StatusContents;

	public UIScrollBar StatusScroll;

	public UIGrid StatusGrid;

	public UISprite StatusInfectedSprite;

	private List<StatusLabel> StatusBuffer;

	private Dictionary<UIToggle, Country.Trait> mFilterMap;

	[Header("Cure ETA")]
	public UILabel CureETADate;

	public UILabel cureETATitle;

	private DateTime cureDate;

	private UIEventListener.VoidDelegate onButtonGraphExpandDoubleClick;

	private UIEventListener.VoidDelegate onButtonCureExpandDoubleClick;

	public MiniMapController mapController => MiniMapController.instance;

	public override float Alpha
	{
		set
		{
			base.Alpha = value;
		}
	}

	protected virtual void Awake()
	{
		instance = this;
	}

	public virtual void OnGameStarted()
	{
	}

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(buttonHelp.onClick, WorldHelp);
		EventDelegate.Add(mapHot.onChange, FilterAdditional);
		EventDelegate.Add(mapCold.onChange, FilterAdditional);
		EventDelegate.Add(mapArid.onChange, FilterAdditional);
		EventDelegate.Add(mapHumid.onChange, FilterAdditional);
		EventDelegate.Add(mapRural.onChange, FilterAdditional);
		EventDelegate.Add(mapUrban.onChange, FilterAdditional);
		EventDelegate.Add(mapRich.onChange, FilterAdditional);
		EventDelegate.Add(mapPoor.onChange, FilterAdditional);
		onButtonCureExpandDoubleClick = delegate
		{
			GraphExpandClick();
		};
		onButtonGraphExpandDoubleClick = delegate
		{
			CureExpandClick();
		};
		UIEventListener graphWholeExpand = GraphWholeExpand;
		graphWholeExpand.onDoubleClick = (UIEventListener.VoidDelegate)Delegate.Combine(graphWholeExpand.onDoubleClick, onButtonGraphExpandDoubleClick);
		UIEventListener cureWholeExpand = CureWholeExpand;
		cureWholeExpand.onDoubleClick = (UIEventListener.VoidDelegate)Delegate.Combine(cureWholeExpand.onDoubleClick, onButtonCureExpandDoubleClick);
		mFilterMap = new Dictionary<UIToggle, Country.Trait>();
		mFilterMap.Add(mapHot, Country.Trait.Hot);
		mFilterMap.Add(mapCold, Country.Trait.Cold);
		mFilterMap.Add(mapArid, Country.Trait.Arid);
		mFilterMap.Add(mapHumid, Country.Trait.Humid);
		mFilterMap.Add(mapRural, Country.Trait.Rural);
		mFilterMap.Add(mapUrban, Country.Trait.Urban);
		mFilterMap.Add(mapRich, Country.Trait.Rich);
		mFilterMap.Add(mapPoor, Country.Trait.Poor);
		CActionManager.instance.AddListener("INPUT_WORLD", GoBack, base.gameObject);
		CActionManager.instance.AddListener("INPUT_GOBACK", GoBack, base.gameObject);
		CActionManager.instance.AddListener("INPUT_EXIT", GoBack, base.gameObject);
		CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
		EventDelegate.Set(GraphExpand.onClick, GraphExpandClick);
		EventDelegate.Set(CureExpand.onClick, CureExpandClick);
		TutorialSystem.RegisterInterface(this);
	}

	public override void SetActive(bool isActive)
	{
		base.SetActive(isActive);
		if (isActive)
		{
			if (CHUDScreen.instance != null)
			{
				CHUDScreen.instance.AutoCloseChat();
			}
			if (CGameManager.gameType == IGame.GameType.Tutorial)
			{
				TutorialSystem.SetLocalisedDictionary("21C", new Dictionary<string, string> { 
				{
					"disease",
					World.instance.GetDisease(0).name
				} });
				TutorialSystem.MarkModuleComplete("19A");
				TutorialSystem.MarkModuleComplete("19B");
				TutorialSystem.CheckModule(() => true, "20A", updateSection: true);
				CGameManager.SetPaused(state: true, forced: true);
			}
		}
		else if (CGameManager.gameType == IGame.GameType.Tutorial)
		{
			CGameManager.SetPaused(state: false, forced: true);
		}
		if (World.instance == null)
		{
			return;
		}
		StatusScroll.value = 0f;
		if (StatusBuffer == null)
		{
			StatusBuffer = new List<StatusLabel>();
			Transform parent = StatusGrid.transform;
			int count = World.instance.countries.Count;
			UIPanel component = StatusContents.GetComponent<UIPanel>();
			for (int i = 0; i < count; i++)
			{
				StatusLabel statusLabel = UnityEngine.Object.Instantiate(statusTemplate);
				statusLabel.transform.parent = parent;
				statusLabel.transform.localScale = Vector3.one;
				statusLabel.transform.localPosition = Vector3.zero;
				for (int j = 0; j < statusLabel.cursorAnchors.Length; j++)
				{
					statusLabel.cursorAnchors[j].panel = component;
				}
				StatusBuffer.Add(statusLabel);
			}
		}
		Refresh();
		MiniMapController.instance.SetMiniMapActive(isActive);
	}

	public override void Refresh()
	{
		base.Refresh();
		Disease disease = CNetworkManager.network.LocalPlayerInfo.disease;
		defcon.SetDefconState(CGameManager.GetDefconState(disease.globalPriority));
		List<Country> countries = World.instance.countries;
		int count = countries.Count;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		for (int i = 0; i < count; i++)
		{
			Country country = countries[i];
			if (country.borderStatus)
			{
				num++;
			}
			else
			{
				num4++;
			}
			if (country.hasAirport)
			{
				if (country.airportStatus)
				{
					num2++;
				}
				else
				{
					num5++;
				}
			}
			if (country.hasPorts)
			{
				if (country.portStatus)
				{
					num3++;
				}
				else
				{
					num6++;
				}
			}
		}
		SetBoarderStatus(num, num4, num2, num5, num3, num6);
		MiniMapController.instance.RefreshFilters();
		SetChart(disease);
		SetCureStatus(disease);
		SetKeyResearchers(disease);
		SetResearchPriority(disease);
		long totalPopulation = World.instance.totalPopulation;
		long currentTotalInfected = disease.GetCurrentTotalInfected();
		long currentTotalKilled = disease.GetCurrentTotalKilled();
		long currentTotalZombie = disease.GetCurrentTotalZombie();
		totalPopulation -= currentTotalInfected + currentTotalKilled + currentTotalZombie;
		SetWorldStats(totalPopulation, currentTotalInfected, currentTotalKilled, currentTotalZombie);
		mpTitle.text = CGameManager.GetWorldDefconText();
		SetCountryList();
	}

	private void FilterAdditional()
	{
		if (mFilterMap != null && mFilterMap.ContainsKey(UIToggle.current))
		{
			Country.Trait trait = mFilterMap[UIToggle.current];
			bool value = UIToggle.current.value;
			mapController.SetTraitFiltered(trait, value);
		}
	}

	public virtual void SetCountryList()
	{
		if (CNetworkManager.network.LocalPlayerInfo == null)
		{
			return;
		}
		Disease disease = CNetworkManager.network.LocalPlayerInfo.disease;
		List<Country> list = new List<Country>();
		List<Country> list2 = new List<Country>();
		List<Country> list3 = new List<Country>();
		for (int i = 0; i < World.instance.countries.Count; i++)
		{
			Country country = World.instance.countries[i];
			LocalDisease localDisease = country.GetLocalDisease(disease);
			if (localDisease != null && country.totalDead == country.originalPopulation)
			{
				list3.Add(country);
			}
			else if (localDisease != null && (localDisease.infectedPopulation > 0 || localDisease.zombie > 0))
			{
				list2.Add(country);
			}
			else
			{
				list.Add(country);
			}
		}
		list2.Sort((Country c1, Country c2) => c2.myUninfectedPercentage.CompareTo(c1.myUninfectedPercentage));
		SetWorldStatus(list, list2, list3);
	}

	public virtual void GraphExpandClick()
	{
		CUIManager.instance.OpenGraphScreen("Population");
	}

	private void CureExpandClick()
	{
		CUIManager.instance.OpenGraphScreen("Cure");
	}

	public void SetBoarderStatus(int boarder, int boarderClosed, int air, int airClosed, int sea, int seaClosed)
	{
		BoarderOpenText.text = boarder.ToString();
		BoarderClosedText.text = boarderClosed.ToString();
		AirOpenText.text = air.ToString();
		AirClosedText.text = airClosed.ToString();
		SeaOpenText.text = sea.ToString();
		SeaClosedText.text = seaClosed.ToString();
	}

	public virtual void SetChart(Disease disease)
	{
		float[] factors = new float[4] { disease.totalHealthy, disease.totalInfected, disease.totalDead, disease.totalZombie };
		Chart.SetFactors(factors);
		ChartTotal.text = World.instance.totalPopulation.ToString();
	}

	public void SetCureStatus(Disease disease)
	{
		float num = Mathf.Clamp01(disease.cureCompletePercent);
		if (disease.cureFlag)
		{
			StatusValue.text = CLocalisationManager.GetText("IG_Status_Research_Complete");
			StatusPercent.text = string.Empty;
			StatusDays.text = string.Empty;
		}
		else if (num <= 0f)
		{
			StatusValue.text = CLocalisationManager.GetText("IG_Status_No_Research");
			StatusPercent.text = string.Empty;
			StatusDays.text = string.Empty;
			cureETATitle.text = string.Empty;
			CureETADate.text = string.Empty;
		}
		else
		{
			StatusValue.text = CLocalisationManager.GetText("IG_Status_Researching");
			StatusPercent.text = Mathf.FloorToInt(num * 100f) + "%";
			if (disease.CureDaysRemaining <= 0)
			{
				StatusDays.text = string.Empty;
				CureETADate.text = CLocalisationManager.GetText("Unknown");
			}
			else
			{
				int num2 = disease.CureDaysRemaining / 365;
				if (num2 > 0)
				{
					if (num2 > 1)
					{
						StatusDays.text = CLocalisationManager.GetText("IG_Days_Until_Completion").Replace("%days", (disease.CureDaysRemaining % 365).ToString()).Replace("%years", num2.ToString());
					}
					else
					{
						StatusDays.text = CLocalisationManager.GetText("IG_Days_Until_Completion_Singular").Replace("%days", (disease.CureDaysRemaining % 365).ToString()).Replace("%year", num2.ToString());
					}
				}
				else
				{
					StatusDays.text = CLocalisationManager.GetText("IG_Days_Until_Completion_Days_Only").Replace("%days", (disease.CureDaysRemaining % 365).ToString());
				}
				cureDate = CGameManager.currentGameDate;
				cureDate = cureDate.AddDays(disease.CureDaysRemaining);
				CureETADate.text = cureDate.Day + "-" + cureDate.Month + "-" + cureDate.Year;
			}
			cureETATitle.text = CLocalisationManager.GetText("IG_Cure_ETA");
		}
		StatusCureBar.value = num;
		StatusCureFlask.fillAmount = num;
	}

	public void SetKeyResearchers(Disease disease)
	{
		Country[] topCureContributors = disease.GetTopCureContributors();
		for (int i = 0; i < KeyCountries.Length; i++)
		{
			if (topCureContributors != null && i < topCureContributors.Length && topCureContributors[i] != null)
			{
				KeyCountries[i].text = CLocalisationManager.GetText(topCureContributors[i].name);
			}
			else
			{
				KeyCountries[i].text = string.Empty;
			}
		}
	}

	public void SetResearchPriority(Disease disease)
	{
		string empty = string.Empty;
		empty = ((disease.cureResearchAllocationAverage > 0.4f) ? "High" : ((disease.cureResearchAllocationAverage > 0.1f) ? "Medium" : ((!(disease.cureResearchAllocationAverage > 0f)) ? "None" : "Low")));
		PriorityValue.text = CLocalisationManager.GetText(empty);
		int num = disease.totalFlaskBroken + disease.totalFlaskResearched + disease.totalFlaskEmpty;
		PriorityActiveBar.value = (float)disease.totalFlaskResearched / (float)num;
		PriorityDestroyedBar.value = (float)disease.totalFlaskBroken / (float)num;
	}

	public string FormatPopulation(long pop)
	{
		return pop.ToString("N0");
	}

	public void SetWorldStats(long healthyGlobal, long infectedGlobal, long deadGlobal, long zombieGlobal)
	{
		if (World.instance.diseases.Count > 1)
		{
			long totalInfected = World.instance.GetTotalInfected();
			long totalDead = World.instance.GetTotalDead();
			StatsHealthyValue.text = FormatPopulation(World.instance.totalPopulation - totalInfected - totalDead);
			StatsInfectedValue.text = FormatPopulation(totalInfected);
			StatsDeadValue.text = FormatPopulation(totalDead);
		}
		else
		{
			StatsHealthyValue.text = healthyGlobal.ToString();
			StatsInfectedValue.text = infectedGlobal.ToString();
			StatsDeadValue.text = deadGlobal.ToString();
		}
		if (zombieGlobal > 0)
		{
			statsZombieValue.text = zombieGlobal.ToString();
			if (!statsZombieObject.activeSelf)
			{
				statsZombieObject.SetActive(value: true);
			}
		}
		else if ((bool)statsZombieObject && statsZombieObject.activeSelf)
		{
			statsZombieObject.SetActive(value: false);
		}
	}

	public void SetWorldStatus(List<Country> healthyCountries, List<Country> infectedCountries, List<Country> deadCountries, int coopToggleState = 1)
	{
		int num = ((healthyCountries.Count <= infectedCountries.Count) ? infectedCountries.Count : healthyCountries.Count);
		if (deadCountries.Count > num)
		{
			num = deadCountries.Count;
		}
		int num2 = ((StatusBuffer != null) ? StatusBuffer.Count : 0);
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < num2; i++)
		{
			StatusLabel statusLabel = StatusBuffer[i];
			if (i >= num)
			{
				statusLabel.gameObject.SetActive(value: false);
				continue;
			}
			statusLabel.gameObject.SetActive(value: true);
			Country healthy = ((i >= healthyCountries.Count) ? null : healthyCountries[i]);
			Country infected = ((i >= infectedCountries.Count) ? null : infectedCountries[i]);
			Country dead = ((i >= deadCountries.Count) ? null : deadCountries[i]);
			statusLabel.SetCountries(healthy, infected, dead, i % 2 == 0, apes: false, coopToggleState);
			zero.y = i * -34;
			statusLabel.transform.localPosition = zero;
		}
		StatusScroll.ForceUpdate();
		StatusGrid.Reposition();
	}

	private void WorldHelp()
	{
		List<IGameSubScreen> list = new List<IGameSubScreen>();
		CPauseScreen cPauseScreen = CUIManager.instance.GetScreen("PauseScreen") as CPauseScreen;
		CMainHowToPlaySubScreen cMainHowToPlaySubScreen = cPauseScreen.GetSubScreen("Pause_Sub_Help") as CMainHowToPlaySubScreen;
		list.Add(cMainHowToPlaySubScreen);
		CUIManager.instance.SetActiveScreen(cPauseScreen, 0.5f, 0.5f, list);
		cMainHowToPlaySubScreen.GoTo(7, instant: true);
	}

	private void GoBack(CActionManager.ActionType type)
	{
		if (type != 0)
		{
			return;
		}
		if (CGameManager.gameType == IGame.GameType.Tutorial)
		{
			if (TutorialSystem.IsModuleActive("21D"))
			{
				PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
				pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
			}
			CUIManager.instance.WaitForFrame(CUIManager.instance.OpenGameScreen);
		}
		else
		{
			CUIManager.instance.SetActiveScreen("HUDScreen", 0f, 0f);
		}
	}

	private void GoToDisease(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			CUIManager.instance.SetActiveScreen("DiseaseScreen", 0f, 0f);
		}
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
		switch (withModule.Name)
		{
		case "20A":
		{
			EventDelegate.Remove(buttonHelp.onClick, WorldHelp);
			EventDelegate.Remove(GraphExpand.onClick, GraphExpandClick);
			EventDelegate.Remove(CureExpand.onClick, CureExpandClick);
			CActionManager.instance.RemoveListener("INPUT_WORLD", GoBack, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_GOBACK", GoBack, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_EXIT", GoBack, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			UIEventListener graphWholeExpand = GraphWholeExpand;
			graphWholeExpand.onDoubleClick = (UIEventListener.VoidDelegate)Delegate.Remove(graphWholeExpand.onDoubleClick, onButtonGraphExpandDoubleClick);
			UIEventListener cureWholeExpand = CureWholeExpand;
			cureWholeExpand.onDoubleClick = (UIEventListener.VoidDelegate)Delegate.Remove(cureWholeExpand.onDoubleClick, onButtonCureExpandDoubleClick);
			break;
		}
		case "21D":
			CActionManager.instance.AddListener("INPUT_WORLD", GoBack, base.gameObject);
			break;
		}
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
		switch (completedModule.Name)
		{
		case "21D":
		{
			EventDelegate.Set(buttonHelp.onClick, WorldHelp);
			EventDelegate.Set(GraphExpand.onClick, GraphExpandClick);
			EventDelegate.Set(CureExpand.onClick, CureExpandClick);
			CActionManager.instance.AddListener("INPUT_GOBACK", GoBack, base.gameObject);
			CActionManager.instance.AddListener("INPUT_EXIT", GoBack, base.gameObject);
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			UIEventListener graphWholeExpand = GraphWholeExpand;
			graphWholeExpand.onDoubleClick = (UIEventListener.VoidDelegate)Delegate.Combine(graphWholeExpand.onDoubleClick, onButtonGraphExpandDoubleClick);
			UIEventListener cureWholeExpand = CureWholeExpand;
			cureWholeExpand.onDoubleClick = (UIEventListener.VoidDelegate)Delegate.Combine(cureWholeExpand.onDoubleClick, onButtonCureExpandDoubleClick);
			break;
		}
		}
	}

	public void OnTutorialSkip(AurochDigital.Tutorial.Module skippedModule)
	{
	}

	public void OnTutorialModeExit(AurochDigital.Tutorial.Module currentModule)
	{
		EventDelegate.Set(buttonHelp.onClick, WorldHelp);
		EventDelegate.Set(GraphExpand.onClick, GraphExpandClick);
		EventDelegate.Set(CureExpand.onClick, CureExpandClick);
		CActionManager.instance.AddListener("INPUT_WORLD", GoBack, base.gameObject);
		CActionManager.instance.AddListener("INPUT_GOBACK", GoBack, base.gameObject);
		CActionManager.instance.AddListener("INPUT_EXIT", GoBack, base.gameObject);
		CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
		GraphWholeExpand.onDoubleClick = onButtonGraphExpandDoubleClick;
		CureWholeExpand.onDoubleClick = onButtonCureExpandDoubleClick;
	}

	public void OnTutorialSuspend(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialResume(AurochDigital.Tutorial.Module currentModule)
	{
	}
}
