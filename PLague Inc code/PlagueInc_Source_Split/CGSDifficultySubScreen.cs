// Extracted from Monolith
public class CGSDifficultySubScreen : IGameSetupSubScreen, ITutorial
{
	public UILabel cheatsLabel;

	public UILabel difficultySelectedLabel;

	public UILabel difficultyDescriptionLabel;

	public UILabel[] difficultyBullets;

	public DifficultySelectButton[] buttons;

	public UISprite difficultyIcon;

	public string[] difficultySprites;

	public UIImageButton cheatButton;

	private CGSScreen cgsScreen;

	private DifficultySelectButton selected;

	public override void Initialise()
	{
		base.Initialise();
		cgsScreen = gameScreen as CGSScreen;
		for (int i = 0; i < buttons.Length; i++)
		{
			buttons[i].subScreen = this;
			buttons[i].SetSelected(isActive: false);
			EventDelegate.Set(buttons[i].button.onClick, buttons[i].OnButtonClick);
		}
		int @int = PlayerPrefs.GetInt("CGSDifficulty-last", 1);
		@int = Mathf.Clamp(@int, 0, buttons.Length - 1);
		ChooseDifficulty(buttons[@int]);
		EventDelegate.Set(cheatButton.onClick, ShowCheats);
		TutorialSystem.RegisterInterface(this);
	}

	private void Update()
	{
		bool flag = false;
		if (CSteamControllerManager.instance.controllerNavActive)
		{
			if (CUIManager.instance.IsHovering())
			{
				DifficultySelectButton component = CUIManager.instance.GetHover().GetComponent<DifficultySelectButton>();
				if (component != null)
				{
					if (selected == null || selected != component)
					{
						ChooseDifficulty(component);
					}
					flag = true;
				}
			}
			for (int i = 0; i < buttons.Length; i++)
			{
				buttons[i].SetSelected(isActive: false);
			}
		}
		if (!flag && selected != null && !selected.isSelected)
		{
			selected.SetSelected(isActive: true);
		}
	}

	public override void SetActive(bool isActive)
	{
		base.SetActive(isActive);
		if (isActive)
		{
			PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
			if (pIETutorialSystem != null && pIETutorialSystem.JustPlayedTutorial && !pIETutorialSystem.CompletedDifficultyTutorial)
			{
				if (pIETutorialSystem.DidWinTutorial)
				{
					TutorialSystem.CheckModule(() => true, "32A", updateSection: true);
				}
				else
				{
					TutorialSystem.CheckModule(() => true, "33A", updateSection: true);
				}
				pIETutorialSystem.CompletedDifficultyTutorial = true;
				pIETutorialSystem.JustPlayedTutorial = false;
			}
			int num = Mathf.Clamp(PlayerPrefs.GetInt("CGSDifficulty-last", 0), 0, buttons.Length - 1);
			ChooseDifficulty(buttons[num]);
			CheatSelected(cgsScreen.cheats);
			cheatButton.isEnabled = !CGameManager.game.SetupParameters.lockAllCheats;
		}
		if (!isActive)
		{
			CUIManager.instance.HideOverlay("Cheat_Overlay", -1f);
		}
	}

	public override bool CheckClickPrevious()
	{
		if (CUIManager.instance.IsActiveOverlay("Cheat_Overlay"))
		{
			CUIManager.instance.HideOverlay("Cheat_Overlay", -1f);
			return false;
		}
		return true;
	}

	public override bool ChooseOption()
	{
		if (CUIManager.instance.IsActiveOverlay("Cheat_Overlay"))
		{
			CGSCheatOverlay.instance.SaveSettings();
			return false;
		}
		return base.ChooseOption();
	}

	public override bool CheckScreenLocked()
	{
		if (CGameManager.game.SetupParameters.lockDifficulty)
		{
			string[] array = CGameManager.game.SetupParameters.difficulty.Replace(" ", string.Empty).Split(',');
			if (array.Length == 1)
			{
				uint num = (uint)Mathf.Max(CGameManager.Difficulties.IndexOf(array[0]), 0);
				cgsScreen.Difficulty = num;
				difficultySelectedLabel.text = CLocalisationManager.GetText(CGameManager.DifficultyNames[num]);
				difficultyIcon.spriteName = difficultySprites[num];
				difficultyIcon.MakePixelPerfect();
				return true;
			}
			HashSet<string> hashSet = new HashSet<string>();
			for (int i = 0; i < array.Length; i++)
			{
				hashSet.Add(array[i]);
			}
			for (int j = 0; j < buttons.Length; j++)
			{
				buttons[j].SetEnabled(hashSet.Contains(CGameManager.Difficulties[j]));
			}
		}
		else
		{
			for (int k = 0; k < buttons.Length; k++)
			{
				buttons[k].SetEnabled(isActive: true);
			}
		}
		return false;
	}

	public void ChooseDifficulty(DifficultySelectButton button, bool nextScreen = false)
	{
		if (selected != null)
		{
			selected.SetSelected(isActive: false);
		}
		button.SetSelected(isActive: true);
		selected = button;
		cgsScreen.Difficulty = (uint)button.difficulty;
		PlayerPrefs.SetInt("CGSDifficulty-last", button.difficulty);
		difficultySelectedLabel.text = CLocalisationManager.GetText(CGameManager.DifficultyNames[(uint)button.difficulty]);
		string[] array = CLocalisationManager.GetText(CGameManager.DifficultyDescriptions[(uint)button.difficulty]).Split(new string[1] { "\n" }, StringSplitOptions.None);
		difficultyDescriptionLabel.text = array[0];
		int num = 0;
		for (num = 1; num < array.Length && num <= difficultyBullets.Length; num++)
		{
			difficultyBullets[num - 1].text = array[num];
		}
		for (; num <= difficultyBullets.Length; num++)
		{
			difficultyBullets[num - 1].text = string.Empty;
		}
		difficultyIcon.spriteName = difficultySprites[button.difficulty];
		difficultyIcon.MakePixelPerfect();
		if (nextScreen)
		{
			cgsScreen.OnClickNext();
		}
	}

	public void ShowCheats()
	{
		CGSCheatOverlay component = CUIManager.instance.GetOverlay("Cheat_Overlay").GetComponent<CGSCheatOverlay>();
		component.cheatSelected = CheatSelected;
		CUIManager.instance.ShowOverlay("Cheat_Overlay", -1f);
	}

	public void CheatSelected(Disease.ECheatType[] cheats)
	{
		cheatsLabel.gameObject.SetActive(cheats.Length > 0);
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
		switch (withModule.Name)
		{
		case "32A":
		case "33A":
		{
			for (int i = 0; i < buttons.Length; i++)
			{
				EventDelegate.Remove(buttons[i].button.onClick, buttons[i].OnButtonClick);
			}
			EventDelegate.Remove(cheatButton.onClick, ShowCheats);
			break;
		}
		}
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
		switch (completedModule.Name)
		{
		case "32B":
		case "33B":
		{
			for (int i = 0; i < buttons.Length; i++)
			{
				EventDelegate.Set(buttons[i].button.onClick, buttons[i].OnButtonClick);
			}
			EventDelegate.Set(cheatButton.onClick, ShowCheats);
			break;
		}
		}
	}

	public void OnTutorialSkip(AurochDigital.Tutorial.Module skippedModule)
	{
	}

	public void OnTutorialModeExit(AurochDigital.Tutorial.Module currentModule)
	{
		for (int i = 0; i < buttons.Length; i++)
		{
			EventDelegate.Set(buttons[i].button.onClick, buttons[i].OnButtonClick);
		}
		EventDelegate.Set(cheatButton.onClick, ShowCheats);
	}

	public void OnTutorialSuspend(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialResume(AurochDigital.Tutorial.Module currentModule)
	{
	}
}
