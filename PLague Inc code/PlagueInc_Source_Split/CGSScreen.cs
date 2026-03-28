// Extracted from Monolith
public class CGSScreen : IGameScreen, ITutorial
{
	public UIImageButton previousButton;

	public UIImageButton nextButton;

	public UILabel nextText;

	public UILabel titleLabel;

	public GameObject titleLabelContainer;

	public UIPanel progressPanel;

	public UILabel progressTitle;

	public UISlider progressBar;

	public UILabel progressValue;

	public CGSGeneSubScreen geneSubScreen;

	private bool completed;

	internal Disease.ECheatType[] cheats = new Disease.ECheatType[0];

	private int screenIndex;

	private IGameSetupSubScreen currentScreen;

	private List<IGameSetupSubScreen> availableSubScreens = new List<IGameSetupSubScreen>();

	private List<IGameSetupSubScreen> lockedSubScreens = new List<IGameSetupSubScreen>();

	public bool resetCheatsOnEnter = true;

	public List<Disease.EDiseaseType> DiseaseTypesUnlocked { get; set; }

	public List<Gene> AllGenes { get; set; }

	public List<Gene> UnlockedGenes { get; set; }

	public Disease.EDiseaseType DiseaseType { get; set; }

	public string DiseaseName { get; set; }

	public uint Difficulty { get; set; }

	public bool AllScreensSeen { get; set; }

	public Dictionary<Gene.EGeneCategory, Gene> SelectedGenes { get; set; }

	public CGSScreen()
	{
		DiseaseTypesUnlocked = new List<Disease.EDiseaseType>();
		AllGenes = new List<Gene>();
		UnlockedGenes = new List<Gene>();
		SelectedGenes = new Dictionary<Gene.EGeneCategory, Gene>();
	}

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(previousButton.onClick, OnClickPrevious);
		EventDelegate.Set(nextButton.onClick, OnClickNext);
		CActionManager.instance.AddListener("INPUT_ACCEPT", OnInsertAction, base.gameObject);
		CActionManager.instance.AddListener("INPUT_CONTINUE", OnConfirmAction, base.gameObject);
		CActionManager.instance.AddListener("INPUT_EXIT", OnClickPreviousAction, base.gameObject);
		TutorialSystem.RegisterInterface(this);
	}

	public void SetupCGS()
	{
		AllScreensSeen = false;
		if (cheats == null || resetCheatsOnEnter)
		{
			cheats = new Disease.ECheatType[0];
		}
		SelectedGenes.Clear();
		foreach (IGameSubScreen subScreen in subScreens)
		{
			if ((bool)subScreen)
			{
				subScreen.Setup();
			}
		}
		CGameOverlay overlay = CUIManager.instance.GetOverlay("Cheat_Overlay");
		overlay.Setup();
		completed = false;
		CGSDiseaseSubScreen cGSDiseaseSubScreen = (CGSDiseaseSubScreen)GetSubScreen("DiseaseSelection");
		cGSDiseaseSubScreen.SetDiseaseInfoPanels();
		for (int i = 0; i < subScreens.Count; i++)
		{
			subScreens[i].SetActive(b: false);
			((IGameSetupSubScreen)subScreens[i]).setupComplete = false;
			((IGameSetupSubScreen)subScreens[i]).screenIndex = i;
		}
		SetCanContinue(enabled: true);
		resetCheatsOnEnter = true;
	}

	public override void SetActive(bool active)
	{
		base.SetActive(active);
		if (!active)
		{
			return;
		}
		SetupCGS();
		Camera_Zoom.instance.SetCameraToDefault();
		nextText.text = CLocalisationManager.GetText("FE_Continue");
		availableSubScreens.Clear();
		lockedSubScreens.Clear();
		for (int i = 0; i < subScreens.Count; i++)
		{
			IGameSetupSubScreen gameSetupSubScreen = subScreens[i] as IGameSetupSubScreen;
			if (gameSetupSubScreen.CheckScreenLocked())
			{
				lockedSubScreens.Add(gameSetupSubScreen);
				gameSetupSubScreen.setupComplete = true;
			}
			else
			{
				availableSubScreens.Add(gameSetupSubScreen);
			}
		}
		currentScreen = availableSubScreens[screenIndex = 0];
		SetActiveSubScreen(currentScreen);
	}

	private void OnClickPreviousAction(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			if (geneSubScreen.selectedGenePanel.activeInHierarchy || geneSubScreen.geneListPanel.activeInHierarchy)
			{
				geneSubScreen.ViewGene(null);
				geneSubScreen.ChooseCategory(Gene.EGeneCategory.NONE);
			}
			else
			{
				OnClickPrevious();
			}
		}
	}

	public void OnClickPrevious()
	{
		if (!previousButton.isEnabled)
		{
			return;
		}
		if (currentScreen is CGSNameSubScreen)
		{
			((CGSNameSubScreen)currentScreen).SaveName();
		}
		if (AllScreensSeen)
		{
			AllScreensSeen = false;
		}
		if (!(currentScreen != null) || currentScreen.CheckClickPrevious())
		{
			if (screenIndex > 0)
			{
				SetActiveSubScreen(currentScreen = availableSubScreens[--screenIndex]);
				CInterfaceManager.instance.SetDiseaseCreationProgress((float)screenIndex * 1f / (float)availableSubScreens.Count);
			}
			else
			{
				CGameManager.ClearGame();
				SetupCGS();
				CUIManager.instance.BackToScreen("MainMenuScreen", 0f, 0f);
			}
			nextText.text = CLocalisationManager.GetText("FE_Continue");
			DynamicMusic.instance.SetMenuMenuMusic(0.35f);
		}
	}

	private void OnInsertAction(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START && geneSubScreen.IsGeneSelected())
		{
			geneSubScreen.ToggleGene();
		}
	}

	private void OnConfirmAction(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			OnClickNext();
		}
	}

	public void OnClickNext()
	{
		if (!completed && !(currentScreen == null) && currentScreen.ChooseOption())
		{
			int num = availableSubScreens.Count - 2;
			int num2 = availableSubScreens.Count - 1;
			if (screenIndex == num)
			{
				nextText.text = CLocalisationManager.GetText("FE_Play");
			}
			if (screenIndex < num2)
			{
				SetActiveSubScreen(currentScreen = availableSubScreens[++screenIndex]);
				CInterfaceManager.instance.SetDiseaseCreationProgress((float)screenIndex * 1f / (float)availableSubScreens.Count);
				DynamicMusic.instance.SetMenuMenuMusic(-0.35f);
			}
			else
			{
				completed = true;
				CompleteGameSetup();
			}
		}
	}

	public void JumpToSubScreen(IGameSetupSubScreen screen)
	{
		if (lockedSubScreens.Contains(screen) || screenIndex != availableSubScreens.Count)
		{
			return;
		}
		int i;
		for (i = 0; i < availableSubScreens.Count; i++)
		{
			if (availableSubScreens[i] == screen)
			{
				currentScreen = screen;
				screenIndex = i;
				SetActiveSubScreen(currentScreen);
				i++;
				break;
			}
		}
		for (; i < availableSubScreens.Count; i++)
		{
			availableSubScreens[i].SetActive(b: false);
		}
		nextText.text = CLocalisationManager.GetText("FE_Continue");
		CInterfaceManager.instance.SetDiseaseCreationProgress((float)screenIndex / 5f);
	}

	public override void SetActiveSubScreen(IGameSubScreen screen)
	{
		base.SetActiveSubScreen(screen);
		foreach (IGameSetupSubScreen availableSubScreen in availableSubScreens)
		{
			if (availableSubScreen != screen)
			{
				availableSubScreen.SetActive(b: false);
			}
		}
		if (screen == null)
		{
			progressPanel.gameObject.SetActive(value: false);
			titleLabel.text = CLocalisationManager.GetText("FE_Plagues_Summary_Title");
		}
		else if (screen is IGameSetupSubScreen)
		{
			IGameSetupSubScreen gameSetupSubScreen = screen as IGameSetupSubScreen;
			if (gameSetupSubScreen.showTitle)
			{
				titleLabelContainer.SetActive(value: true);
				titleLabel.text = CLocalisationManager.GetText(gameSetupSubScreen.title);
			}
			else
			{
				titleLabelContainer.SetActive(value: false);
			}
			if (gameSetupSubScreen.progressBar)
			{
				progressPanel.gameObject.SetActive(value: true);
				float progress = gameSetupSubScreen.GetProgress();
				progressTitle.text = CLocalisationManager.GetText(gameSetupSubScreen.progressTitle);
				progressValue.text = Mathf.FloorToInt(progress * 100f) + "%";
				progressBar.value = progress;
			}
			else
			{
				progressPanel.gameObject.SetActive(value: false);
			}
		}
	}

	public void SetCanContinue(bool enabled)
	{
		nextButton.isEnabled = enabled;
	}

	public void CompleteGameSetup()
	{
		SetCanContinue(enabled: false);
		StartCoroutine(FinishGameSetup());
	}

	private IEnumerator FinishGameSetup()
	{
		yield return null;
		CInterfaceManager.instance.SetPortRendererState(isActive: true);
		CGameManager.game.Difficulty = Difficulty;
		CGameManager.game.ChooseCheats(cheats);
		CGameManager.game.ChooseDisease(DiseaseName, DiseaseType);
		CGameManager.game.ChooseGenes(new List<Gene>(SelectedGenes.Values).ToArray());
		CInterfaceManager.instance.SetDiseaseCreationProgress(1f);
		DynamicMusic.instance.FadeOut();
		CInterfaceManager.instance.InitialiseCountryViews();
		if (!CGameManager.IsMultiplayerGame || CNetworkManager.network.IsServer)
		{
			CUIManager.instance.SetActiveScreen("StartCountryScreen", 0f, 0f);
		}
	}

	public void ChooseGene(Gene gene)
	{
		SelectedGenes[gene.geneCategory] = gene;
	}

	public void ClearGene(Gene.EGeneCategory category)
	{
		SelectedGenes.Remove(category);
	}

	public Gene GetSelectedGene(Gene.EGeneCategory category)
	{
		if (SelectedGenes.ContainsKey(category))
		{
			return SelectedGenes[category];
		}
		return null;
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
		switch (withModule.Name)
		{
		case "32A":
		case "33A":
		case "34A":
			EventDelegate.Remove(previousButton.onClick, OnClickPrevious);
			EventDelegate.Remove(nextButton.onClick, OnClickNext);
			CActionManager.instance.RemoveListener("INPUT_ACCEPT", OnInsertAction, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_CONTINUE", OnConfirmAction, base.gameObject);
			CActionManager.instance.RemoveListener("INPUT_EXIT", OnClickPreviousAction, base.gameObject);
			break;
		}
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
		switch (completedModule.Name)
		{
		case "33B":
		case "32B":
		case "34D":
			EventDelegate.Set(previousButton.onClick, OnClickPrevious);
			EventDelegate.Set(nextButton.onClick, OnClickNext);
			CActionManager.instance.AddListener("INPUT_ACCEPT", OnInsertAction, base.gameObject);
			CActionManager.instance.AddListener("INPUT_CONTINUE", OnConfirmAction, base.gameObject);
			CActionManager.instance.AddListener("INPUT_EXIT", OnClickPreviousAction, base.gameObject);
			break;
		}
	}

	public void OnTutorialSkip(AurochDigital.Tutorial.Module skippedModule)
	{
	}

	public void OnTutorialModeExit(AurochDigital.Tutorial.Module currentModule)
	{
		EventDelegate.Set(previousButton.onClick, OnClickPrevious);
		EventDelegate.Set(nextButton.onClick, OnClickNext);
		CActionManager.instance.AddListener("INPUT_ACCEPT", OnInsertAction, base.gameObject);
		CActionManager.instance.AddListener("INPUT_CONTINUE", OnConfirmAction, base.gameObject);
		CActionManager.instance.AddListener("INPUT_EXIT", OnClickPreviousAction, base.gameObject);
	}

	public void OnTutorialSuspend(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialResume(AurochDigital.Tutorial.Module currentModule)
	{
	}
}
