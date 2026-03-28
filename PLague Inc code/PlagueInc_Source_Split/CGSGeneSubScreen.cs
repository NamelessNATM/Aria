// Extracted from Monolith
public class CGSGeneSubScreen : IGameSetupSubScreen, ITutorial
{
	public GeneTypeButton[] geneTypeButtons;

	public GeneSelectButton[] geneSelectButtons;

	public GeneTypeButton[] selectedGeneButtons;

	public UILabel geneCategoryLabel;

	public UILabel selectedGeneName;

	public UILabel selectedGeneDescription;

	public UISprite selectedGeneIcon;

	public UISprite selectedGeneBG;

	public UIButton insertGeneButtonIcon;

	public UIButton insertGeneButton;

	public UIButton clearGeneButton;

	public GameObject lockedGeneButton;

	public GameObject selectedGenePanel;

	public GameObject geneListPanel;

	private CGSScreen gameSetupScreen;

	private string mCurrentDescription;

	private GeneTypeButton selectedCategoryButton;

	public LayerMask layerMask;

	private Gene.EGeneCategory[] standardCategories = new Gene.EGeneCategory[5]
	{
		Gene.EGeneCategory.dna,
		Gene.EGeneCategory.mutation,
		Gene.EGeneCategory.travel,
		Gene.EGeneCategory.environmental,
		Gene.EGeneCategory.evolve
	};

	private Gene.EGeneCategory[] necroaCategories = new Gene.EGeneCategory[5]
	{
		Gene.EGeneCategory.dna,
		Gene.EGeneCategory.mutation,
		Gene.EGeneCategory.travel,
		Gene.EGeneCategory.environmental,
		Gene.EGeneCategory.zombie
	};

	private Gene.EGeneCategory[] simianCategories = new Gene.EGeneCategory[5]
	{
		Gene.EGeneCategory.dna,
		Gene.EGeneCategory.simian1,
		Gene.EGeneCategory.travel,
		Gene.EGeneCategory.environmental,
		Gene.EGeneCategory.simian2
	};

	private Gene.EGeneCategory[] vampireCategories = new Gene.EGeneCategory[5]
	{
		Gene.EGeneCategory.blood,
		Gene.EGeneCategory.flight,
		Gene.EGeneCategory.travel,
		Gene.EGeneCategory.environmental,
		Gene.EGeneCategory.shadow
	};

	private string[] spriteNames = new string[15]
	{
		"Gene_Mod_Base_Selected", "Gene_Mod_Base_Locked", "Gene_Mod_Base_Normal", "Gene_Mod_Necroa_Selected", "Gene_Mod_Necroa_Locked", "Gene_Mod_Necroa_Normal", "Gene_Mod_Human_Selected", "Gene_Mod_Human_Locked", "Gene_Mod_Human_Normal", "Gene_Mod_Ape_Selected",
		"Gene_Mod_Ape_Locked", "Gene_Mod_Ape_Normal", "Gene_Mod_Vampire_Selected", "Gene_Mod_Vampire_Locked", "Gene_Mod_Vampire_Normal"
	};

	private Gene selectedGene;

	public override bool CheckScreenLocked()
	{
		if (CGameManager.game.SetupParameters.lockAllGenes)
		{
			List<Gene> defaultGenes = CGameManager.game.SetupParameters.defaultGenes;
			gameSetupScreen.SelectedGenes.Clear();
			for (int i = 0; i < defaultGenes.Count; i++)
			{
				InsertGene(defaultGenes[i]);
			}
			return true;
		}
		return false;
	}

	public override void Initialise()
	{
		base.Initialise();
		gameSetupScreen = gameScreen as CGSScreen;
		EventDelegate.Set(insertGeneButtonIcon.onClick, OnClickInsertGene);
		EventDelegate.Set(insertGeneButton.onClick, OnClickInsertGene);
		EventDelegate.Set(clearGeneButton.onClick, OnClickClearGene);
		TutorialSystem.RegisterInterface(this);
	}

	public override void Setup()
	{
		base.Setup();
		gameSetupScreen.SelectedGenes.Clear();
		for (int i = 0; i < selectedGeneButtons.Length; i++)
		{
			selectedGeneButtons[i].ChooseGene(null);
		}
	}

	public override void SetActive(bool isActive)
	{
		base.SetActive(isActive);
		if (!isActive)
		{
			return;
		}
		PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
		if (pIETutorialSystem != null && pIETutorialSystem.JustPlayedTutorial && !pIETutorialSystem.CompletedGeneTutorial)
		{
			geneListPanel.SetActive(value: false);
			TutorialSystem.CheckModule(() => true, "34A", updateSection: true);
			pIETutorialSystem.CompletedGeneTutorial = false;
		}
		selectedGene = null;
		Disease.EDiseaseType diseaseType = (gameScreen as CGSScreen).DiseaseType;
		for (int i = 0; i < geneTypeButtons.Length; i++)
		{
			switch (diseaseType)
			{
			case Disease.EDiseaseType.NECROA:
				geneTypeButtons[i].category = necroaCategories[i];
				break;
			case Disease.EDiseaseType.SIMIAN_FLU:
				geneTypeButtons[i].category = simianCategories[i];
				break;
			case Disease.EDiseaseType.VAMPIRE:
				geneTypeButtons[i].category = vampireCategories[i];
				break;
			default:
				geneTypeButtons[i].category = standardCategories[i];
				break;
			}
			geneTypeButtons[i].subScreen = this;
			geneTypeButtons[i].Clear();
			gameSetupScreen.ClearGene(geneTypeButtons[i].category);
		}
		for (int j = 0; j < geneTypeButtons.Length; j++)
		{
			string geneName = PlayerPrefs.GetString("CGSGene-" + gameSetupScreen.DiseaseType.ToString() + "-" + geneTypeButtons[j].category, null);
			if (!string.IsNullOrEmpty(geneName))
			{
				Gene gene = gameSetupScreen.AllGenes.Find((Gene a) => a.id == geneName);
				if (gene != null && gameSetupScreen.UnlockedGenes.Contains(gene))
				{
					PrefsGeneAdd(geneTypeButtons[j], gene);
				}
			}
			else
			{
				PrefsGeneRemove(geneTypeButtons[j]);
			}
		}
		ChooseCategory(Gene.EGeneCategory.NONE);
		ViewGene(null);
		CheckUnlockPopups();
	}

	private void CheckUnlockPopups()
	{
		foreach (Gene unlockedGene in gameSetupScreen.UnlockedGenes)
		{
			if (PlayerPrefs.GetInt("UnlockPopupGeneShown-" + unlockedGene.id, 0) < 1)
			{
				PlayerPrefs.SetInt("UnlockPopupGeneShown-" + unlockedGene.id, 1);
				CUIManager.Unlock unlock = default(CUIManager.Unlock);
				unlock.gene = unlockedGene;
				unlock.gameType = IGame.GameType.Classic;
				CUIManager.Unlock unlock2 = unlock;
				CUIManager.instance.ShowUnlockPopup(unlock2);
				break;
			}
		}
	}

	public override float GetProgress()
	{
		return 1f * (float)gameSetupScreen.UnlockedGenes.Count / (float)gameSetupScreen.AllGenes.Count;
	}

	public void ChooseCategory(Gene.EGeneCategory category)
	{
		if (TutorialSystem.IsModuleSectionActive("Genes") || (selectedCategoryButton != null && category == selectedCategoryButton.category))
		{
			return;
		}
		if (selectedCategoryButton != null)
		{
			selectedCategoryButton.SetSelected(isActive: false);
		}
		List<Gene> list;
		if (category == Gene.EGeneCategory.NONE)
		{
			list = new List<Gene>();
			selectedCategoryButton = null;
		}
		else
		{
			list = gameSetupScreen.AllGenes.FindAll((Gene a) => a.geneCategory == category);
			for (int i = 0; i < geneTypeButtons.Length; i++)
			{
				if (geneTypeButtons[i].category == category)
				{
					selectedCategoryButton = geneTypeButtons[i];
					selectedCategoryButton.SetSelected(isActive: true);
					break;
				}
			}
			geneCategoryLabel.text = CLocalisationManager.GetText(CGameManager.GeneCategoryNames[category]);
		}
		NGUITools.SetActive(selectedGenePanel, state: false);
		for (int j = 0; j < geneSelectButtons.Length; j++)
		{
			geneSelectButtons[j].subScreen = this;
			if (list.Count > j)
			{
				geneSelectButtons[j].SetGene(list[j]);
				geneSelectButtons[j].SetActive(b: true);
				geneSelectButtons[j].SetLocked(!gameSetupScreen.UnlockedGenes.Contains(list[j]));
			}
			else
			{
				geneSelectButtons[j].SetActive(b: false);
			}
		}
		if (gameSetupScreen.SelectedGenes.ContainsKey(category))
		{
			ViewGene(gameSetupScreen.SelectedGenes[category]);
		}
		else
		{
			ViewGene(null);
		}
		geneListPanel.SetActive(category != Gene.EGeneCategory.NONE);
	}

	public bool IsGeneSelected()
	{
		return selectedGene != null;
	}

	public void ViewGene(Gene gene)
	{
		if (gene == null)
		{
			NGUITools.SetActive(selectedGenePanel, state: false);
			for (int i = 0; i < geneSelectButtons.Length; i++)
			{
				geneSelectButtons[i].SetSelected(b: false);
			}
			selectedGene = null;
			return;
		}
		selectedGene = gene;
		for (int j = 0; j < geneSelectButtons.Length; j++)
		{
			geneSelectButtons[j].SetSelected(gene != null && geneSelectButtons[j].gene == gene);
		}
		if (gene != null)
		{
			int num = 0;
			if (gene.geneCategory == Gene.EGeneCategory.zombie)
			{
				num = 3;
			}
			if (gene.geneCategory == Gene.EGeneCategory.simian1)
			{
				num = 6;
			}
			if (gene.geneCategory == Gene.EGeneCategory.simian2)
			{
				num = 9;
			}
			if (gene.geneCategory == Gene.EGeneCategory.blood || gene.geneCategory == Gene.EGeneCategory.flight || gene.geneCategory == Gene.EGeneCategory.shadow)
			{
				num = 12;
			}
			selectedGeneName.text = CLocalisationManager.GetText(gene.geneName);
			mCurrentDescription = gene.geneDescription;
			selectedGeneDescription.text = CLocalisationManager.GetText(mCurrentDescription);
			bool flag = gameSetupScreen.UnlockedGenes.Contains(gene);
			string text = gene.geneGraphic.Replace("'", string.Empty);
			if (gameSetupScreen.GetSelectedGene(gene.geneCategory) == gene)
			{
				selectedGeneIcon.spriteName = text + "_0";
				NGUITools.SetActive(clearGeneButton.gameObject, state: true);
				NGUITools.SetActive(insertGeneButton.gameObject, state: false);
				NGUITools.SetActive(lockedGeneButton, state: false);
				selectedGeneIcon.alpha = 1f;
				selectedGeneBG.spriteName = spriteNames[num];
			}
			else
			{
				selectedGeneIcon.spriteName = text;
				NGUITools.SetActive(clearGeneButton.gameObject, state: false);
				NGUITools.SetActive(insertGeneButton.gameObject, flag);
				NGUITools.SetActive(lockedGeneButton, !flag);
				selectedGeneIcon.alpha = ((!flag) ? 0.5f : 1f);
				selectedGeneBG.spriteName = spriteNames[num + ((!flag) ? 1 : 2)];
			}
			NGUITools.SetActive(selectedGenePanel, state: true);
		}
		else
		{
			NGUITools.SetActive(selectedGenePanel, state: false);
		}
	}

	public void OnClickInsertGene()
	{
		ToggleGene(selectedGene);
	}

	private void OnClickClearGene()
	{
		if (selectedCategoryButton != null)
		{
			ClearGene();
		}
	}

	public void ToggleGene(Gene g = null)
	{
		if (!gameSetupScreen.UnlockedGenes.Contains(g))
		{
			return;
		}
		if (g != null)
		{
			selectedGene = g;
		}
		for (int i = 0; i < geneTypeButtons.Length; i++)
		{
			if (geneTypeButtons[i].selected == selectedGene)
			{
				ClearGene();
				return;
			}
		}
		InsertGene(selectedGene);
	}

	public void ClearGene()
	{
		PlayerPrefs.DeleteKey("CGSGene-" + gameSetupScreen.DiseaseType.ToString() + "-" + selectedCategoryButton.category);
		selectedCategoryButton.ChooseGene(null);
		gameSetupScreen.ClearGene(selectedCategoryButton.category);
		ViewGene(selectedGene);
	}

	public void PrefsGeneAdd(GeneTypeButton selectedCategoryButton, Gene gene)
	{
		if (gameSetupScreen.UnlockedGenes.Contains(gene))
		{
			selectedCategoryButton.ChooseGene(gene);
			gameSetupScreen.ChooseGene(gene);
		}
	}

	public void PrefsGeneRemove(GeneTypeButton selectedCategoryButton)
	{
		selectedCategoryButton.ChooseGene(null);
		gameSetupScreen.ClearGene(selectedCategoryButton.category);
	}

	public void InsertGene(Gene gene)
	{
		gameSetupScreen.ChooseGene(gene);
		PlayerPrefs.SetString("CGSGene-" + gameSetupScreen.DiseaseType.ToString() + "-" + gene.geneCategory, gene.id);
		for (int i = 0; i < geneTypeButtons.Length; i++)
		{
			if (geneTypeButtons[i].category == gene.geneCategory)
			{
				geneTypeButtons[i].ChooseGene(gene);
				break;
			}
		}
		for (int j = 0; j < selectedGeneButtons.Length; j++)
		{
			if (selectedGeneButtons[j].category == gene.geneCategory)
			{
				selectedGeneButtons[j].ChooseGene(gene);
				break;
			}
		}
		if (!selectedGeneIcon.spriteName.EndsWith("_0"))
		{
			selectedGeneIcon.spriteName += "_0";
		}
		int num = 0;
		if (selectedGene.geneCategory == Gene.EGeneCategory.zombie)
		{
			num = 3;
		}
		if (selectedGene.geneCategory == Gene.EGeneCategory.simian1)
		{
			num = 6;
		}
		if (selectedGene.geneCategory == Gene.EGeneCategory.simian2)
		{
			num = 9;
		}
		if (selectedGene.geneCategory == Gene.EGeneCategory.blood || selectedGene.geneCategory == Gene.EGeneCategory.flight || selectedGene.geneCategory == Gene.EGeneCategory.shadow)
		{
			num = 12;
		}
		selectedGeneBG.spriteName = spriteNames[num];
		NGUITools.SetActive(clearGeneButton.gameObject, state: true);
		NGUITools.SetActive(insertGeneButton.gameObject, state: false);
	}

	private void Update()
	{
		if (CUIManager.instance.GetHover() == lockedGeneButton)
		{
			if (gameSetupScreen.UnlockedGenes.Contains(selectedGene))
			{
				selectedGeneDescription.text = CLocalisationManager.GetText(mCurrentDescription);
			}
			else
			{
				selectedGeneDescription.text = CLocalisationManager.GetText("FE_Disease_Gene_Locked_Message");
			}
		}
		else
		{
			selectedGeneDescription.text = CLocalisationManager.GetText(mCurrentDescription);
		}
		if (Input.GetMouseButtonDown(0) || CSteamControllerManager.instance.GetActionDown(CSteamControllerManager.instance.currentSelectAction))
		{
			Ray ray = CUIManager.instance.NGUICamera.ScreenPointToRay(Input.mousePosition);
			if (!Physics.Raycast(ray, out var _, 1000000f, layerMask))
			{
				ChooseCategory(Gene.EGeneCategory.NONE);
			}
		}
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
		switch (withModule.Name)
		{
		case "34A":
			EventDelegate.Remove(insertGeneButtonIcon.onClick, OnClickInsertGene);
			EventDelegate.Remove(insertGeneButton.onClick, OnClickInsertGene);
			EventDelegate.Remove(clearGeneButton.onClick, OnClickClearGene);
			break;
		}
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
		switch (completedModule.Name)
		{
		case "34D":
			EventDelegate.Set(insertGeneButtonIcon.onClick, OnClickInsertGene);
			EventDelegate.Set(insertGeneButton.onClick, OnClickInsertGene);
			EventDelegate.Set(clearGeneButton.onClick, OnClickClearGene);
			break;
		}
	}

	public void OnTutorialSkip(AurochDigital.Tutorial.Module skippedModule)
	{
	}

	public void OnTutorialModeExit(AurochDigital.Tutorial.Module currentModule)
	{
		EventDelegate.Set(insertGeneButtonIcon.onClick, OnClickInsertGene);
		EventDelegate.Set(insertGeneButton.onClick, OnClickInsertGene);
		EventDelegate.Set(clearGeneButton.onClick, OnClickClearGene);
	}

	public void OnTutorialSuspend(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialResume(AurochDigital.Tutorial.Module currentModule)
	{
	}
}
