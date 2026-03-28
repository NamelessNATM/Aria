// Extracted from Monolith
public class CDiseaseScreen : IGameScreen, ITutorial
{
	public static CDiseaseScreen instance;

	internal Disease disease;

	private string bodyScreen = string.Empty;

	private Technology previewTech;

	private Technology previewTechDevolve;

	private Dictionary<Technology, TechHex> timerHexes = new Dictionary<Technology, TechHex>();

	private int currentSubscreen;

	internal CDiseaseBodySubScreen bodySubScreen;

	[Header("UI Elements")]
	public UILabel diseaseTitle;

	public UIToggle[] diseaseToggles;

	public UIButton buttonGraphExpand;

	public UIEventListener wholeGraphButton;

	[Header("Genes UI Elements")]
	public UISprite[] geneModification;

	public UISprite[] geneModificationBackground;

	public TooltipDiseaseGenesObject[] geneTooltips;

	[Header("Disease Stats UI Elements")]
	public UISlider infectivity;

	public UISlider severity;

	public UISlider lethality;

	public UISlider infectivityPreview;

	public UISlider severityPreview;

	public UISlider lethalityPreview;

	private int lastDna;

	[Header("DNA UI Elements")]
	public UILabel dnaPoints;

	public UILabel dnaIncreaseLabel;

	public UILabel dnaIncreaseDirection;

	public UITweener[] dnaIncreaseTweens;

	public UILabelAutotranslate abilitiesToggleText;

	public UILabelAutotranslate abilitiesTraitText;

	public UILabelAutotranslate abilitiesDescriptionText;

	public IGameSubScreen diseaseUpgradeDefault;

	public IGameSubScreen diseaseUpgradeScreen;

	private Color increaseColor = Color.white;

	private Color decreaseColor;

	private Coroutine tutorial12ACoroutine;

	private void Awake()
	{
		instance = this;
	}

	public override void Initialise()
	{
		base.Initialise();
		decreaseColor = dnaIncreaseLabel.color;
		for (int i = 0; i < diseaseToggles.Length; i++)
		{
			EventDelegate.Set(diseaseToggles[i].onChange, ChangeTab);
		}
		EventDelegate.Set(buttonGraphExpand.onClick, GraphExpandClick);
		UIEventListener uIEventListener = wholeGraphButton;
		uIEventListener.onDoubleClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onDoubleClick, (UIEventListener.VoidDelegate)delegate
		{
			GraphExpandClick();
		});
		CActionManager.instance.AddListener("INPUT_DISEASE", GoToHUD, base.gameObject);
		CActionManager.instance.AddListener("INPUT_GOBACK", GoBack, base.gameObject);
		CActionManager.instance.AddListener("INPUT_EXIT", GoBack, base.gameObject);
		CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
		CActionManager.instance.AddListener("INPUT_LEFT", TabLeft, base.gameObject);
		CActionManager.instance.AddListener("INPUT_RIGHT", TabRight, base.gameObject);
		CActionManager.instance.AddListener("INPUT_TAB_1", ChangeTab1, base.gameObject);
		CActionManager.instance.AddListener("INPUT_TAB_2", ChangeTab2, base.gameObject);
		CActionManager.instance.AddListener("INPUT_TAB_3", ChangeTab3, base.gameObject);
		CActionManager.instance.AddListener("INPUT_TAB_4", ChangeTab4, base.gameObject);
		CActionManager.instance.AddListener("SC_INPUT_TAB_LEFT", TabLeft, base.gameObject);
		CActionManager.instance.AddListener("SC_INPUT_TAB_RIGHT", TabRight, base.gameObject);
		TutorialSystem.RegisterInterface(this);
	}

	public override void Setup()
	{
		base.Setup();
		currentSubscreen = 0;
		timerHexes.Clear();
		((CUpgradeSubScreen)diseaseUpgradeScreen).Reset();
		((CUpgradeSubScreen)diseaseUpgradeScreen).EnableEvolveButtons(b: true);
	}

	public override void SetActive(bool isActive)
	{
		if (isActive)
		{
			if (CHUDScreen.instance != null)
			{
				CHUDScreen.instance.AutoCloseChat();
			}
			if (CGameManager.gameType == IGame.GameType.Tutorial)
			{
				TutorialSystem.MarkModuleComplete("6A");
				TutorialSystem.MarkModuleComplete("11A");
				TutorialSystem.MarkModuleComplete("11B");
				if (tutorial12ACoroutine != null)
				{
					CUIManager.instance.StopCoroutine(tutorial12ACoroutine);
				}
				tutorial12ACoroutine = CUIManager.instance.StartCoroutine(Execute12ATutorial());
				CGameManager.SetPaused(state: true, forced: true);
			}
			dnaIncreaseLabel.gameObject.SetActive(value: false);
			disease = CInterfaceManager.instance.localPlayerDisease;
			switch (disease.diseaseType)
			{
			case Disease.EDiseaseType.NECROA:
				bodyScreen = "Disease_Sub_Necroa";
				break;
			case Disease.EDiseaseType.NEURAX:
				bodyScreen = "Disease_Sub_Neurax";
				break;
			case Disease.EDiseaseType.SIMIAN_FLU:
				bodyScreen = "Disease_Sub_Simian";
				break;
			case Disease.EDiseaseType.VAMPIRE:
				bodyScreen = "Disease_Sub_Vampire";
				break;
			default:
				bodyScreen = "Disease_Sub_Body";
				break;
			}
			if (disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
			{
				if (abilitiesToggleText.originalLabelText != "Vampires")
				{
					abilitiesToggleText.SetInitialText("Vampires");
					abilitiesTraitText.SetInitialText("IG_Vampires_Trait");
					abilitiesDescriptionText.SetInitialText("Spend DNA points to develop your vampire's powers!");
				}
			}
			else if (abilitiesToggleText.originalLabelText != "IG_Abilities")
			{
				abilitiesToggleText.SetInitialText("IG_Abilities");
				abilitiesTraitText.SetInitialText("IG_Abilities_Trait");
				abilitiesDescriptionText.SetInitialText("IG_Abilities_Default");
			}
			if (disease != null)
			{
				lastDna = disease.evoPoints;
				string text = CLocalisationManager.GetText("IG_Overview").ToUpper();
				text = text.Replace("%S", disease.name);
				diseaseTitle.text = text;
				dnaPoints.text = disease.evoPoints.ToString();
				infectivity.value = disease.globalInfectiousness / 100f;
				severity.value = disease.globalSeverity / 100f;
				lethality.value = disease.globalLethality / 100f;
				int num = 0;
				for (num = 0; num < disease.genes.Count; num++)
				{
					Gene gene = disease.genes[num];
					if (num < geneModification.Length && geneModification[num] != null)
					{
						UISprite uISprite = geneModification[num];
						uISprite.spriteName = gene.geneGraphic.Replace("'", string.Empty);
						GameObject gameObject = uISprite.transform.parent.gameObject;
						gameObject.SetActive(value: true);
						geneTooltips[num].gene = gene;
						switch (gene.geneCategory)
						{
						case Gene.EGeneCategory.simian1:
							geneModificationBackground[num].spriteName = "GeneModification_DiseaseScreen_Human";
							break;
						case Gene.EGeneCategory.simian2:
							geneModificationBackground[num].spriteName = "GeneModification_DiseaseScreen_Ape";
							break;
						case Gene.EGeneCategory.zombie:
							geneModificationBackground[num].spriteName = "GeneModification_DiseaseScreen_Necroa";
							break;
						case Gene.EGeneCategory.blood:
						case Gene.EGeneCategory.flight:
						case Gene.EGeneCategory.shadow:
							geneModificationBackground[num].spriteName = "GeneModification_DiseaseScreen_Vampire";
							break;
						default:
							geneModificationBackground[num].spriteName = "GeneModification_DiseaseScreen";
							break;
						}
					}
				}
				for (; num < geneModification.Length; num++)
				{
					geneModification[num].transform.parent.gameObject.SetActive(value: false);
				}
			}
			((CUpgradeSubScreen)diseaseUpgradeScreen).EnableEvolveButtons(b: true);
			foreach (KeyValuePair<Technology, TechHex> timerHex in timerHexes)
			{
				timerHex.Value.StartEvolveAnim();
			}
		}
		else
		{
			CUIManager.instance.HideOverlay("Red_Confirm_Overlay_Devolve", -1f);
			if (CGameManager.gameType == IGame.GameType.Tutorial)
			{
				CGameManager.SetPaused(state: false, forced: true);
			}
		}
		base.SetActive(isActive);
		if (isActive)
		{
			diseaseToggles[currentSubscreen].value = true;
			SetTab();
		}
	}

	public void OnGameStarted()
	{
		CEvolutionHistorySubScreen cEvolutionHistorySubScreen = GetSubScreen("EvolutionHistory") as CEvolutionHistorySubScreen;
		cEvolutionHistorySubScreen.OnGameStarted();
	}

	public override void Refresh()
	{
		base.Refresh();
		if (disease != null)
		{
			int num = disease.evoPoints - lastDna;
			if (num != 0)
			{
				dnaIncreaseLabel.gameObject.SetActive(value: true);
				dnaIncreaseLabel.text = Mathf.Abs(num).ToString();
				dnaIncreaseDirection.text = ((num <= 0) ? "-" : "+");
				dnaIncreaseLabel.color = ((num <= 0) ? decreaseColor : increaseColor);
				dnaIncreaseDirection.color = ((num <= 0) ? decreaseColor : increaseColor);
				for (int i = 0; i < dnaIncreaseTweens.Length; i++)
				{
					dnaIncreaseTweens[i].Reset();
					dnaIncreaseTweens[i].PlayForward();
				}
			}
		}
		RefreshPreview();
	}

	public void RefreshPreview()
	{
		if (disease == null)
		{
			return;
		}
		lastDna = disease.evoPoints;
		dnaPoints.text = disease.evoPoints.ToString();
		if (previewTechDevolve != null && disease.IsTechEvolved(previewTechDevolve))
		{
			infectivity.value = (disease.globalInfectiousnessMax - previewTechDevolve.changeToInfectiousness) / 100f;
			severity.value = (disease.globalSeverityMax - previewTechDevolve.changeToSeverity) / 100f;
			lethality.value = (disease.globalLethalityMax - previewTechDevolve.changeToLethality) / 100f;
		}
		else
		{
			infectivity.value = disease.globalInfectiousnessMax / 100f;
			severity.value = disease.globalSeverityMax / 100f;
			lethality.value = disease.globalLethalityMax / 100f;
		}
		if (previewTech != null && disease.IsTechEvolved(previewTech))
		{
			previewTech = null;
		}
		float num;
		float num2;
		float num3;
		if (previewTech != null)
		{
			num = previewTech.changeToInfectiousness;
			num2 = previewTech.changeToSeverity;
			num3 = previewTech.changeToLethality;
		}
		else
		{
			if (previewTechDevolve == null)
			{
				infectivity.value = disease.globalInfectiousnessMax / 100f;
				severity.value = disease.globalSeverityMax / 100f;
				lethality.value = disease.globalLethalityMax / 100f;
				infectivityPreview.value = 0f;
				severityPreview.value = 0f;
				lethalityPreview.value = 0f;
				return;
			}
			num = 0f - previewTechDevolve.changeToInfectiousness;
			num2 = 0f - previewTechDevolve.changeToSeverity;
			num3 = 0f - previewTechDevolve.changeToLethality;
		}
		if (num > 0f)
		{
			infectivity.value = disease.globalInfectiousnessMax / 100f;
			infectivityPreview.value = (disease.globalInfectiousnessMax + num) / 100f;
		}
		else
		{
			infectivityPreview.value = disease.globalInfectiousnessMax / 100f;
			infectivity.value = (disease.globalInfectiousnessMax + num) / 100f;
		}
		if (num2 > 0f)
		{
			severity.value = disease.globalSeverityMax / 100f;
			severityPreview.value = (disease.globalSeverityMax + num2) / 100f;
		}
		else
		{
			severityPreview.value = disease.globalSeverityMax / 100f;
			severity.value = (disease.globalSeverityMax + num2) / 100f;
		}
		if (num3 > 0f)
		{
			lethality.value = disease.globalLethalityMax / 100f;
			lethalityPreview.value = (disease.globalLethalityMax + num3) / 100f;
		}
		else
		{
			lethalityPreview.value = disease.globalLethalityMax / 100f;
			lethality.value = (disease.globalLethalityMax + num3) / 100f;
		}
	}

	public void PreviewTech(Technology tech)
	{
		if (tech != null && disease != null && disease.IsTechEvolved(tech))
		{
			previewTech = null;
			previewTechDevolve = null;
			RefreshPreview();
			return;
		}
		if (tech == null || disease == null)
		{
			previewTech = null;
		}
		else
		{
			previewTech = tech;
		}
		previewTechDevolve = null;
		RefreshPreview();
	}

	public void PreviewTechDevolve(Technology tech)
	{
		if (tech == null || disease == null || !disease.IsTechEvolved(tech))
		{
			previewTechDevolve = null;
		}
		else
		{
			previewTechDevolve = tech;
		}
		previewTech = null;
		RefreshPreview();
	}

	private void GoBack(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START && !CUIManager.instance.IsActiveOverlay("Red_Confirm_Overlay_Devolve"))
		{
			CUIManager.instance.SetActiveScreen("HUDScreen", 0f, 0f);
		}
	}

	private void GoToHUD(CActionManager.ActionType type)
	{
		if (type != 0)
		{
			return;
		}
		if (CGameManager.gameType == IGame.GameType.Tutorial)
		{
			if (TutorialSystem.IsModuleActive("14B"))
			{
				PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
				pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
			}
			CUIManager.instance.WaitForFrame(CUIManager.instance.OpenGameScreen);
		}
		else
		{
			CUIManager.instance.OpenGameScreen();
		}
	}

	private void GoToWorld(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			CUIManager.instance.OpenWorldScreen();
		}
	}

	private void GraphExpandClick()
	{
		if ((CGameManager.gameType != IGame.GameType.Tutorial || !TutorialSystem.IsModuleActive("12A")) && !TutorialSystem.IsModuleActive("12B") && !TutorialSystem.IsModuleActive("13A") && !TutorialSystem.IsModuleActive("13B") && !TutorialSystem.IsModuleActive("13C") && !TutorialSystem.IsModuleActive("14A") && !TutorialSystem.IsModuleActive("14B"))
		{
			CUIManager.instance.OpenGraphScreen("Disease");
		}
	}

	private void ChangeTab1(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			diseaseToggles[0].value = true;
		}
	}

	private void ChangeTab2(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			diseaseToggles[1].value = true;
		}
	}

	private void ChangeTab3(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			diseaseToggles[2].value = true;
		}
	}

	private void ChangeTab4(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			diseaseToggles[3].value = true;
		}
	}

	private void TabLeft(CActionManager.ActionType actionType)
	{
		if (actionType == CActionManager.ActionType.START)
		{
			int num = currentSubscreen - 1;
			if (num < 0)
			{
				num = diseaseToggles.Length - 1;
			}
			if (diseaseToggles[num].enabled)
			{
				diseaseToggles[num].value = true;
				currentSubscreen = num;
			}
		}
	}

	private void TabRight(CActionManager.ActionType actionType)
	{
		if (actionType == CActionManager.ActionType.START)
		{
			int num = currentSubscreen + 1;
			if (num >= diseaseToggles.Length)
			{
				num = 0;
			}
			if (diseaseToggles[num].enabled)
			{
				diseaseToggles[num].value = true;
				currentSubscreen = num;
			}
		}
	}

	private void ChangeTab()
	{
		switch (UIToggle.current.name)
		{
		case "Toggle_Transmission":
			currentSubscreen = 1;
			break;
		case "Toggle_Symptoms":
			currentSubscreen = 2;
			break;
		case "Toggle_Ablities":
			currentSubscreen = 3;
			break;
		default:
			currentSubscreen = 0;
			break;
		}
		SetTab();
	}

	private void SetTab()
	{
		switch (currentSubscreen)
		{
		case 0:
			SetActiveSubScreen(GetSubScreen("Disease_SubScreen"));
			SetActiveSubScreen(GetSubScreen("DiseaseStats_SubScreen"));
			SetActiveSubScreen(GetSubScreen("Disease_Sub_Graph"));
			SetActiveSubScreen(GetSubScreen("EvolutionHistory"));
			break;
		case 1:
			SetActiveSubScreen(GetSubScreen("DiseaseUpgrade_Default_SubScreen"));
			SetActiveSubScreen(GetSubScreen("Disease_Window_Small"));
			SetActiveSubScreen(GetSubScreen("Transmission_SubScreen"));
			bodySubScreen = GetSubScreen(bodyScreen) as CDiseaseBodySubScreen;
			SetActiveSubScreen(bodySubScreen);
			bodySubScreen.Refresh();
			break;
		case 2:
			SetActiveSubScreen(GetSubScreen("DiseaseUpgrade_Default_SubScreen"));
			SetActiveSubScreen(GetSubScreen("Disease_Window_Small"));
			SetActiveSubScreen(GetSubScreen("Symptoms_SubScreen"));
			bodySubScreen = GetSubScreen(bodyScreen) as CDiseaseBodySubScreen;
			SetActiveSubScreen(bodySubScreen);
			bodySubScreen.Refresh();
			break;
		case 3:
			SetActiveSubScreen(GetSubScreen("DiseaseUpgrade_Default_SubScreen"));
			SetActiveSubScreen(GetSubScreen("Disease_Window_Small"));
			SetActiveSubScreen(GetSubScreen("Abilities_SubScreen"));
			bodySubScreen = GetSubScreen(bodyScreen) as CDiseaseBodySubScreen;
			SetActiveSubScreen(bodySubScreen);
			bodySubScreen.Refresh();
			break;
		}
	}

	public void EvolveDisease(TechHex hex, Technology tech, bool devolve, int cost)
	{
		bodySubScreen.EvolveTech(disease, tech, devolve, cost);
		if (hex != null && CGameManager.IsMultiplayerGame)
		{
			timerHexes[tech] = hex;
			hex.StartEvolveAnim();
			((CUpgradeSubScreen)diseaseUpgradeScreen).EnableEvolveButtons(b: false);
		}
		if (CGameManager.gameType == IGame.GameType.Tutorial && TutorialSystem.IsModuleActive("13C") && tech.name == "Livestock 1")
		{
			PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
			pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
		}
	}

	public void EndEvolve(Technology tech)
	{
		if (timerHexes.ContainsKey(tech))
		{
			UnityEngine.Debug.Log("Try End Called");
			timerHexes[tech].StopEvolveAnim(OnEvolveAnimationEnded);
		}
		else
		{
			UnityEngine.Debug.Log("Try End Failed");
		}
		if (GetSubScreen("Transmission_SubScreen") != null)
		{
			GetSubScreen("Transmission_SubScreen").Refresh();
		}
		if (GetSubScreen("Symptoms_SubScreen") != null)
		{
			GetSubScreen("Symptoms_SubScreen").Refresh();
		}
		if (GetSubScreen("Abilities_SubScreen") != null)
		{
			GetSubScreen("Abilities_SubScreen").Refresh();
		}
	}

	private void OnEvolveAnimationEnded(Technology tech)
	{
		timerHexes.Remove(tech);
		((CUpgradeSubScreen)diseaseUpgradeScreen).EnableEvolveButtons(b: true);
	}

	private IEnumerator Execute12ATutorial()
	{
		yield return new WaitForEndOfFrame();
		TutorialSystem.CheckModule(() => true, "12A", updateSection: true);
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
		switch (withModule.Name)
		{
		case "12A":
			CActionManager.instance.RemoveListener("INPUT_DISEASE", GoToHUD, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_GOBACK", GoBack, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_EXIT", GoBack, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_LEFT", TabLeft, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_RIGHT", TabRight, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_TAB_1", ChangeTab1, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_TAB_2", ChangeTab2, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_TAB_3", ChangeTab3, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_TAB_4", ChangeTab4, base.gameObject);
			diseaseToggles[1].enabled = false;
			diseaseToggles[2].enabled = false;
			diseaseToggles[3].enabled = false;
			break;
		case "12B":
			diseaseToggles[1].enabled = true;
			CActionManager.instance.AddListener("INPUT_TAB_2", ChangeTab2, base.gameObject);
			break;
		case "13A":
			diseaseToggles[0].enabled = false;
			break;
		case "14B":
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToHUD, base.gameObject);
			break;
		}
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
		switch (completedModule.Name)
		{
		case "14B":
			CActionManager.instance.AddListener("INPUT_DISEASE", GoToHUD, base.gameObject);
			CActionManager.instance.AddListener("INPUT_GOBACK", GoBack, base.gameObject);
			CActionManager.instance.AddListener("INPUT_EXIT", GoBack, base.gameObject);
			CActionManager.instance.AddListener("INPUT_WORLD", GoToWorld, base.gameObject);
			CActionManager.instance.AddListener("INPUT_LEFT", TabLeft, base.gameObject);
			CActionManager.instance.AddListener("INPUT_RIGHT", TabRight, base.gameObject);
			CActionManager.instance.AddListener("INPUT_TAB_1", ChangeTab1, base.gameObject);
			CActionManager.instance.AddListener("INPUT_TAB_3", ChangeTab3, base.gameObject);
			CActionManager.instance.AddListener("INPUT_TAB_4", ChangeTab4, base.gameObject);
			diseaseToggles[0].enabled = true;
			diseaseToggles[1].enabled = true;
			diseaseToggles[2].enabled = true;
			diseaseToggles[3].enabled = true;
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
