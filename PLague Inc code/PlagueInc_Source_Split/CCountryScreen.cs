// Extracted from Monolith
public class CCountryScreen : IGameScreen, ITutorial
{
	[Header("General")]
	public UILabel TitleText;

	public UILabel TagText;

	public UIButton buttonCountryNext;

	public UIButton buttonCountryPrev;

	public UIButton buttonMap;

	public DefconObject defcon;

	[Header("Graph Buttons")]
	public UIButton buttonGraph;

	public UIButton buttonCureGraph;

	public UIEventListener buttonGraphFull;

	public UIEventListener buttonCureGraphFull;

	[Header("Map")]
	public List<CountryIcon> mpIcons;

	[Header("Border Status")]
	public List<CountryBorder> mpBorders;

	[Header("Chart")]
	public PieChart Chart;

	public UILabel chartPopulation;

	[Header("Cure")]
	public List<UISprite> cureFlasks;

	public UILabel cureFunding;

	public UILabel cureRank;

	[Header("Stats")]
	public UILabel statsDeadValue;

	public UILabel statsInfectedValue;

	public UILabel statsHealthyValue;

	public UILabel statsZombieValue;

	public GameObject statsZombieObject;

	[Header("Government")]
	public GovernmentActionObject actionsTemplate;

	public GameObject actionsParent;

	public GameObject ciaParent;

	public UILabel ciaTitle;

	public UILabel ciaText;

	public UILabel ciaTextExtended;

	public GameObject mapPlus;

	public GameObject mapMinus;

	public List<GovernmentActionObject> mpActions;

	public UIDraggablePanel dragPanel;

	public UIGrid contentGrid;

	protected Country mpCountry;

	protected Disease mpDisease;

	protected LocalDisease mpLocalDisease;

	private UIEventListener.VoidDelegate onButtonGraphFullDoubleClick;

	private UIEventListener.VoidDelegate onButtonCureGraphFullDoubleClick;

	public GameObject mapPlusToolTip;

	public GameObject mapMinusToolTip;

	public Country Country => mpCountry;

	public override float Alpha
	{
		set
		{
			base.Alpha = value;
		}
	}

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(buttonCountryNext.onClick, CountryNext);
		EventDelegate.Set(buttonCountryPrev.onClick, CountryPrev);
		EventDelegate.Set(buttonMap.onClick, ToggleCIA);
		EventDelegate.Set(buttonGraph.onClick, GraphClick);
		EventDelegate.Set(buttonCureGraph.onClick, CureGraphClick);
		CActionManager.instance.AddListener("INPUT_GOBACK", GoBack, base.gameObject);
		CActionManager.instance.AddListener("INPUT_EXIT", GoBack, base.gameObject);
		CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
		CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
		onButtonGraphFullDoubleClick = delegate
		{
			GraphClick();
		};
		onButtonCureGraphFullDoubleClick = delegate
		{
			CureGraphClick();
		};
		UIEventListener uIEventListener = buttonGraphFull;
		uIEventListener.onDoubleClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onDoubleClick, onButtonGraphFullDoubleClick);
		UIEventListener uIEventListener2 = buttonCureGraphFull;
		uIEventListener2.onDoubleClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener2.onDoubleClick, onButtonCureGraphFullDoubleClick);
		TutorialSystem.RegisterInterface(this);
	}

	public void Update()
	{
	}

	public override void Setup()
	{
		if (mpActions.Count < 8)
		{
			for (int i = 0; i < 8; i++)
			{
				GameObject gameObject = NGUITools.AddChild(actionsParent.gameObject, actionsTemplate.gameObject);
				GovernmentActionObject component = gameObject.GetComponent<GovernmentActionObject>();
				component.name = i + "Action";
				mpActions.Add(component);
			}
			return;
		}
		for (int j = 0; j < mpActions.Count; j++)
		{
			if (j < 8)
			{
				mpActions[j].SetAction(string.Empty, string.Empty);
			}
			else
			{
				mpActions[j].gameObject.SetActive(value: false);
			}
		}
	}

	public override void SetActive(bool isActive)
	{
		base.SetActive(isActive);
		CountryStateCamera instance = CountryStateCamera.instance;
		if (isActive)
		{
			if (CHUDScreen.instance != null)
			{
				CHUDScreen.instance.AutoCloseChat();
			}
			contentGrid.Reposition();
			ciaParent.SetActive(value: false);
			mapPlus.SetActive(value: true);
			mapMinus.SetActive(value: false);
			if (CGameManager.gameType == IGame.GameType.Tutorial)
			{
				TutorialSystem.SetLocalisedDictionary(new string[3] { "18B", "18C", "18D" }, new Dictionary<string, string>
				{
					{
						"country",
						CLocalisationManager.GetText(Country.name)
					},
					{
						"disease",
						World.instance.GetDisease(0).name
					}
				});
				TutorialSystem.MarkModuleComplete("17A");
				TutorialSystem.CheckModule(() => true, "18A", updateSection: true);
				CGameManager.SetPaused(state: true, forced: true);
			}
			if (instance != null && instance.baseImage != null && instance.baseImage.transform.parent != null)
			{
				instance.baseImage.transform.parent.localPosition = new Vector3(instance.currentCountryScreenOffset.x, instance.currentCountryScreenOffset.y, 1f);
				instance.baseImage.transform.parent.localScale = new Vector3(instance.currentCountryScreenScale.x, instance.currentCountryScreenScale.y, 1f);
			}
		}
		else
		{
			if (CGameManager.gameType == IGame.GameType.Tutorial && TutorialSystem.IsModuleComplete("18F"))
			{
				CGameManager.SetPaused(state: false, forced: true);
			}
			if (instance != null && instance.baseImage != null && instance.baseImage.transform.parent != null)
			{
				instance.baseImage.transform.parent.localPosition = new Vector3(instance.currentHudScreenOffset.x, instance.currentHudScreenOffset.y, 1f);
				instance.baseImage.transform.parent.localScale = new Vector3(instance.currentHudScreenScale.x, instance.currentHudScreenScale.y, 1f);
			}
		}
		if (World.instance != null)
		{
			Refresh();
		}
		instance.countryScreenIsActive = isActive;
		if (CountryStateCamera.instance != null)
		{
			CountryStateCamera.instance.animateImage = isActive;
		}
	}

	public override void Refresh()
	{
		base.Refresh();
		RefreshIcons();
		SetCureStatus();
		SetChart();
		SetStats();
		SetActions();
		TagText.text = CGameManager.GetDefconText(mpDisease.zdayDone, mpCountry.zombiePercent, mpCountry.publicOrder, mpCountry.isDestroyed);
		defcon.SetDefconState(CGameManager.GetDefconState(mpLocalDisease.localPriority));
	}

	public void SetCountry(Country country, Disease disease)
	{
		SetCountry(CInterfaceManager.instance.GetCountryView(country.id), disease);
	}

	public void SetCountry(CountryView c, Disease d)
	{
		mpCountry = c.GetCountry();
		mpDisease = d;
		mpLocalDisease = mpCountry.GetLocalDisease(d);
		TitleText.text = CLocalisationManager.GetText(mpCountry.name);
		TagText.text = CGameManager.GetDefconText(mpDisease.zdayDone, mpCountry.zombiePercent, mpCountry.publicOrder, mpCountry.isDestroyed);
		Vector3 position = c.transform.position;
		Vector3 size = c.GetComponent<MeshFilter>().mesh.bounds.size;
		float num = Mathf.Clamp((size.x - 0.8f) / 17.3f * -12f - 3.5f, -15.5f, -3.5f);
		float num2 = Mathf.Clamp((size.z - 1.5f) / 12.3f * -12f - 3.5f, -15.5f, -3.5f);
		CountryCamera.instance.transform.position = new Vector3(position.x, position.y, (!(num < num2)) ? num2 : num);
		RefreshIcons();
		WorldMapController.instance.SetSelectedCountry(c);
		CInterfaceManager.instance.UpdateCountryState();
		SetCIAInfo();
	}

	public void RefreshIcons()
	{
		CountryIcon.SetIcons(mpIcons, mpCountry);
		foreach (CountryBorder mpBorder in mpBorders)
		{
			mpBorder.Country = mpCountry;
		}
	}

	public virtual void SetChart()
	{
		float[] factors = new float[4] { mpCountry.totalHealthy, mpLocalDisease.infectedPopulation, mpCountry.totalDead, mpLocalDisease.zombie };
		Chart.SetFactors(factors);
		chartPopulation.text = mpCountry.originalPopulation.ToString();
	}

	public void SetCureStatus()
	{
		List<Country> cureContributors = mpDisease.GetCureContributors();
		int num = cureContributors.IndexOf(mpCountry) + 1;
		if (num >= 0)
		{
			int num2 = num % 10;
			if (num > 10 && num < 20)
			{
				num2 = 4;
			}
			cureRank.text = num + num2 switch
			{
				1 => "st", 
				2 => "nd", 
				3 => "rd", 
				_ => "th", 
			};
		}
		else
		{
			cureRank.text = "-";
		}
		cureFunding.text = mpLocalDisease.localCureResearch.ToString("c2");
		float num3 = mpLocalDisease.flaskBroken + mpLocalDisease.flaskResearched + mpLocalDisease.flaskEmpty;
		int flaskResearched = mpLocalDisease.flaskResearched;
		int num4 = flaskResearched + mpLocalDisease.flaskEmpty;
		for (int i = 0; i < cureFlasks.Count; i++)
		{
			UISprite uISprite = cureFlasks[i];
			if ((float)i < num3)
			{
				uISprite.gameObject.SetActive(value: true);
				string text = ((i < mpLocalDisease.flaskResearched) ? "CureBeaker_Active" : ((i >= num4) ? "CureBeaker_Destroyed" : "CureBeaker_Potential"));
				if (text != uISprite.spriteName)
				{
					uISprite.spriteName = text;
					uISprite.MarkAsChanged();
				}
			}
			else
			{
				uISprite.gameObject.SetActive(value: false);
			}
		}
	}

	public string FormatPopulation(long pop)
	{
		return pop.ToString("N0");
	}

	public virtual void SetStats()
	{
		if (World.instance.diseases.Count > 1)
		{
			statsHealthyValue.text = FormatPopulation(mpCountry.totalHealthy);
			statsInfectedValue.text = FormatPopulation(mpCountry.totalInfected) + " (" + FormatPopulation(mpLocalDisease.infectedPopulation) + ")";
			statsDeadValue.text = FormatPopulation(mpCountry.deadPopulation) + " (" + FormatPopulation(mpLocalDisease.killedPopulation) + ")";
		}
		else
		{
			statsHealthyValue.text = mpCountry.totalHealthy.ToString();
			statsInfectedValue.text = mpLocalDisease.infectedPopulation.ToString();
			statsDeadValue.text = mpCountry.deadPopulation.ToString();
		}
		if (mpDisease.zdayOrDone || mpDisease.vday || mpDisease.vdayDone)
		{
			statsZombieValue.text = mpLocalDisease.zombie.ToString();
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

	public void SetActions()
	{
		bool flag = false;
		int num = 0;
		for (int num2 = mpCountry.governmentActionEvents.Count - 1; num2 >= 0; num2--)
		{
			Country.GovernmentActionEvent governmentActionEvent = mpCountry.governmentActionEvents[num2];
			GovernmentAction governmentAction = World.instance.governmentActionManager.FindAction(governmentActionEvent.id, mpDisease);
			if (governmentAction != null)
			{
				string text = CLocalisationManager.GetText(governmentAction.actionName);
				if (!string.IsNullOrEmpty(text) && text != "0")
				{
					GovernmentActionObject governmentActionObject;
					if (num < mpActions.Count)
					{
						governmentActionObject = mpActions[num];
						governmentActionObject.gameObject.SetActive(value: true);
					}
					else
					{
						GameObject gameObject = NGUITools.AddChild(actionsParent.gameObject, actionsTemplate.gameObject);
						governmentActionObject = gameObject.GetComponent<GovernmentActionObject>();
						governmentActionObject.name = num + "Action";
						mpActions.Add(governmentActionObject);
						flag = true;
					}
					governmentActionObject.SetAction(text, string.Empty);
					num++;
				}
			}
			else
			{
				UnityEngine.Debug.LogError("Unknown local government action in " + mpCountry.id + ": '" + governmentActionEvent.id + "'");
			}
		}
		for (int i = num; i < mpActions.Count; i++)
		{
			if (i < 8)
			{
				mpActions[i].SetAction(string.Empty, string.Empty);
			}
			else
			{
				mpActions[i].gameObject.SetActive(value: false);
			}
		}
		if (flag)
		{
			contentGrid.Reposition();
			dragPanel.ResetPosition();
		}
	}

	private void CountryNext()
	{
		int num = World.instance.countries.IndexOf(mpCountry);
		num++;
		if (num >= World.instance.countries.Count)
		{
			num = 0;
		}
		Country country = World.instance.countries[num];
		Disease disease = CGameManager.localPlayerInfo.disease;
		SetCountry(CInterfaceManager.instance.GetCountryView(country.id), disease);
		Refresh();
	}

	private void CountryPrev()
	{
		int num = World.instance.countries.IndexOf(mpCountry);
		num--;
		if (num < 0)
		{
			num = World.instance.countries.Count - 1;
		}
		Country country = World.instance.countries[num];
		Disease disease = CGameManager.localPlayerInfo.disease;
		SetCountry(CInterfaceManager.instance.GetCountryView(country.id), disease);
		Refresh();
	}

	private void GraphClick()
	{
		CUIManager.instance.OpenGraphScreen("Population");
	}

	private void CureGraphClick()
	{
		CUIManager.instance.OpenGraphScreen("Cure");
	}

	private void ToggleCIA()
	{
		ciaParent.SetActive(!ciaParent.activeSelf);
		mapPlus.SetActive(!ciaParent.activeSelf);
		mapMinus.SetActive(ciaParent.activeSelf);
		if (COptionsManager.instance.InterfaceType == EInterfaceType.Full)
		{
			mapPlusToolTip.SetActive(!ciaParent.activeSelf);
			mapMinusToolTip.SetActive(ciaParent.activeSelf);
		}
		if (CGameManager.gameType == IGame.GameType.Tutorial && TutorialSystem.IsModuleActive("18G"))
		{
			PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
			pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
		}
	}

	private void SetCIAInfo()
	{
		if (mpCountry.countryDescription != "0")
		{
			ciaText.text = CLocalisationManager.GetText(mpCountry.countryDescription);
		}
		else
		{
			GenerateCIADescription();
		}
		ciaTextExtended.text = CLocalisationManager.GetText(mpCountry.countryDescriptionExtended);
	}

	private void GenerateCIADescription()
	{
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		dictionary.Add("Hot", mpCountry.hot);
		dictionary.Add("Cold", mpCountry.cold);
		dictionary.Add("Humid", mpCountry.humid);
		dictionary.Add("Arid", mpCountry.arid);
		dictionary.Add("Rich", mpCountry.wealthy);
		dictionary.Add("Poor", mpCountry.poverty);
		dictionary.Add("Urban", mpCountry.urban);
		dictionary.Add("Rural", mpCountry.rural);
		ciaText.text = CLocalisationManager.GetText("Country Report") + ": ";
		foreach (KeyValuePair<string, bool> item in dictionary)
		{
			if (item.Value)
			{
				UILabel uILabel = ciaText;
				uILabel.text = uILabel.text + CLocalisationManager.GetText(item.Key) + ". ";
			}
		}
	}

	private void GoBack(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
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

	private void GoToWorld(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			CUIManager.instance.SetActiveScreen("WorldScreen", 0f, 0f);
		}
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
		switch (withModule.Name)
		{
		case "18A":
		{
			EventDelegate.Remove(buttonCountryNext.onClick, CountryNext);
			EventDelegate.Remove(buttonCountryPrev.onClick, CountryPrev);
			EventDelegate.Remove(buttonMap.onClick, ToggleCIA);
			EventDelegate.Remove(buttonGraph.onClick, GraphClick);
			EventDelegate.Remove(buttonCureGraph.onClick, CureGraphClick);
			CActionManager.instance.RemoveListener("INPUT_GOBACK", GoBack, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_EXIT", GoBack, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_WORLD", GoToWorld, base.gameObject);
			UIEventListener uIEventListener = buttonGraphFull;
			uIEventListener.onDoubleClick = (UIEventListener.VoidDelegate)Delegate.Remove(uIEventListener.onDoubleClick, onButtonGraphFullDoubleClick);
			UIEventListener uIEventListener2 = buttonCureGraphFull;
			uIEventListener2.onDoubleClick = (UIEventListener.VoidDelegate)Delegate.Remove(uIEventListener2.onDoubleClick, onButtonCureGraphFullDoubleClick);
			break;
		}
		case "18E":
			EventDelegate.Set(buttonMap.onClick, ToggleCIA);
			break;
		}
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
		switch (completedModule.Name)
		{
		case "18F":
			EventDelegate.Set(buttonCountryNext.onClick, CountryNext);
			EventDelegate.Set(buttonCountryPrev.onClick, CountryPrev);
			EventDelegate.Set(buttonMap.onClick, ToggleCIA);
			EventDelegate.Set(buttonGraph.onClick, GraphClick);
			EventDelegate.Set(buttonCureGraph.onClick, CureGraphClick);
			CActionManager.instance.AddListener("INPUT_GOBACK", GoBack, base.gameObject);
			CActionManager.instance.AddListener("INPUT_EXIT", GoBack, base.gameObject);
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
			CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
			buttonGraphFull.onDoubleClick = onButtonGraphFullDoubleClick;
			buttonCureGraphFull.onDoubleClick = onButtonCureGraphFullDoubleClick;
			break;
		}
	}

	public void OnTutorialSkip(AurochDigital.Tutorial.Module skippedModule)
	{
	}

	public void OnTutorialModeExit(AurochDigital.Tutorial.Module currentModule)
	{
		EventDelegate.Set(buttonCountryNext.onClick, CountryNext);
		EventDelegate.Set(buttonCountryPrev.onClick, CountryPrev);
		EventDelegate.Set(buttonMap.onClick, ToggleCIA);
		EventDelegate.Set(buttonGraph.onClick, GraphClick);
		EventDelegate.Set(buttonCureGraph.onClick, CureGraphClick);
		CActionManager.instance.AddListener("INPUT_GOBACK", GoBack, base.gameObject);
		CActionManager.instance.AddListener("INPUT_EXIT", GoBack, base.gameObject);
		CActionManager.instance.AddListener("INPUT_DISEASE", GoToDisease, base.gameObject);
		CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
		buttonGraphFull.onDoubleClick = onButtonGraphFullDoubleClick;
		buttonCureGraphFull.onDoubleClick = onButtonCureGraphFullDoubleClick;
	}

	public void OnTutorialSuspend(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialResume(AurochDigital.Tutorial.Module currentModule)
	{
	}
}
