// Extracted from Monolith
	public class CheatButtonLink
	{
		public Disease.ECheatType cheatType;

		public UIToggle toggle;

		public GameObject[] locked;

		public GameObject[] unlocked;

		public UISprite completionSprite;

		internal bool isLocked;

		public void SetCompletion(int level)
		{
			switch (level)
			{
			case 0:
				completionSprite.spriteName = "Rating_Copper";
				break;
			case 1:
				completionSprite.spriteName = "Rating_Silver";
				break;
			case 2:
				completionSprite.spriteName = "Rating_Gold";
				break;
			case 3:
				completionSprite.spriteName = "Rating_Mega";
				break;
			default:
				completionSprite.spriteName = "Rating_Empty";
				break;
			}
		}

		public void Lock(bool b)
		{
			isLocked = b;
			for (int i = 0; i < locked.Length; i++)
			{
				locked[i].SetActive(b);
			}
			for (int j = 0; j < unlocked.Length; j++)
			{
				unlocked[j].SetActive(!b);
			}
			if (isLocked)
			{
				toggle.value = false;
			}
		}
	}

	public delegate void CheatSelected(Disease.ECheatType[] cheats);

	public static CGSCheatOverlay instance;

	public GameObject cheatActiveWarning;

	public CheatSelected cheatSelected;

	private List<Disease.ECheatType> selectedCheats = new List<Disease.ECheatType>();

	public List<CheatButtonLink> toggles;

	public UIImageButton acceptButton;

	private CGSScreen cgsScreen;

	public void Awake()
	{
		instance = this;
	}

	public override void Initialise()
	{
		base.Initialise();
		for (int i = 0; i < toggles.Count; i++)
		{
			CheatButtonLink link = toggles[i];
			EventDelegate.Add(toggles[i].toggle.onChange, delegate
			{
				OnToggleChange(link);
			});
		}
		EventDelegate.Add(acceptButton.onClick, SaveSettings);
		CActionManager.instance.AddListener("INPUT_CONTINUE", PressContinue, base.gameObject);
		cgsScreen = CUIManager.instance.GetScreen("GameSetupScreen") as CGSScreen;
	}

	public override void Setup()
	{
		base.Setup();
		selectedCheats.Clear();
		for (int i = 0; i < toggles.Count; i++)
		{
			bool flag = false;
			for (int j = 0; j < cgsScreen.cheats.Length; j++)
			{
				if (toggles[i].cheatType == cgsScreen.cheats[j])
				{
					flag = true;
					break;
				}
			}
			toggles[i].toggle.value = flag;
			if (flag)
			{
				selectedCheats.Add(toggles[i].cheatType);
			}
		}
		cheatActiveWarning.SetActive(value: false);
	}

	private void OnToggleChange(CheatButtonLink link)
	{
		if (UIToggle.current.value)
		{
			if (link.cheatType == Disease.ECheatType.NONE)
			{
				UIToggle.current.value = false;
			}
			else if (!link.isLocked)
			{
				if (!selectedCheats.Contains(link.cheatType))
				{
					selectedCheats.Add(link.cheatType);
				}
			}
			else
			{
				UIToggle.current.value = false;
			}
		}
		else
		{
			selectedCheats.Remove(link.cheatType);
		}
		cheatActiveWarning.SetActive(selectedCheats != null && selectedCheats.Count > 0);
		if (cheatSelected != null)
		{
			cheatSelected(selectedCheats.ToArray());
		}
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (!b)
		{
			return;
		}
		cheatActiveWarning.SetActive(selectedCheats != null && selectedCheats.Count > 0);
		for (int i = 0; i < toggles.Count; i++)
		{
			if (toggles[i].cheatType == Disease.ECheatType.NONE)
			{
				toggles[i].Lock(b: true);
			}
			else
			{
				toggles[i].Lock(!CGameManager.localPlayerInfo.GetCheatUnlocked(toggles[i].cheatType));
			}
			toggles[i].SetCompletion(CGameManager.localPlayerInfo.GetCheatCompletion(toggles[i].cheatType));
		}
	}

	private void PressContinue(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			SaveSettings();
		}
	}

	public void SaveSettings()
	{
		cgsScreen.cheats = selectedCheats.ToArray();
		CUIManager.instance.HideOverlay(this, -1f);
	}
}
