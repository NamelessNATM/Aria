// Extracted from Monolith
public class CHUDGemSubScreen : IGameSubScreen
{
	public UILabel title;

	public GemButton abilityTemplate;

	public UITable gemParent;

	public UIButton gemHelp;

	public Animator gemAnimator;

	public CHUDGemsHelpSubScreen gemHelpSubScreen;

	private bool mbHasAnimated;

	private GemButton currentGem;

	private List<GemButton> gemButtons = new List<GemButton>();

	private Dictionary<string, GemButton> gemMap = new Dictionary<string, GemButton>();

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(gemHelp.onClick, ShowHelp);
	}

	public override void Setup()
	{
		base.Setup();
		Cleanup();
	}

	public override void SetActive(bool b)
	{
		if (!CGameManager.IsMultiplayerGame)
		{
			base.SetActive(b: false);
		}
		else
		{
			base.SetActive(b: false);
		}
	}

	private IEnumerator CheckAbilities()
	{
		yield return null;
		if (gemButtons.Count > 0)
		{
			gemParent.Reposition();
			if (!mbHasAnimated)
			{
				mbHasAnimated = true;
				gemAnimator.SetTrigger("Show");
			}
			else
			{
				gemAnimator.SetTrigger("ForceShow");
			}
		}
	}

	private void PopulateGemList()
	{
		MultiplayerGame multiplayerGame = CGameManager.game as MultiplayerGame;
		foreach (KeyValuePair<string, GemAbility> gemAbility in multiplayerGame.gemAbilities)
		{
			AddGem(gemAbility.Key, gemAbility.Value);
		}
	}

	public void AddGem(string type, GemAbility g)
	{
		if (!gemMap.ContainsKey(type))
		{
			GemButton component = NGUITools.AddChild(gemParent.gameObject, abilityTemplate.gameObject).GetComponent<GemButton>();
			gemButtons.Add(component);
			gemMap.Add(type, component);
			gemHelpSubScreen.AddGem(g);
			string text = gemButtons.Count.ToString();
			component.name = text + ".Gem";
			component.SetAbility(type, g, 0f, string.Empty);
			EventDelegate.Set(component.button.onClick, ClickAbility);
			if (base.gameObject.activeSelf)
			{
				StartCoroutine(CheckAbilities());
			}
		}
	}

	private void ClickAbility()
	{
		if (UIButton.current != null)
		{
			GemButton component = UIButton.current.GetComponent<GemButton>();
			StartAbility(component);
		}
	}

	public void StartAbility(GemButton button)
	{
		CHUDScreen cHUDScreen = (CHUDScreen)gameScreen;
		if (currentGem != null && currentGem.gemType == button.gemType)
		{
			cHUDScreen.Default();
			return;
		}
		cHUDScreen.HudInterfaceMode = EHudMode.PlaceGem;
		currentGem = button;
		button.highlight.SetActive(value: true);
	}

	public void UseAbility(Vector3 position)
	{
		GemButton gemButton = currentGem;
		string gemType = gemButton.gemType;
		Disease localPlayerDisease = CInterfaceManager.instance.localPlayerDisease;
		Country country = CInterfaceManager.instance.SelectedCountryView.GetCountry();
		MultiplayerGame multiplayerGame = (MultiplayerGame)CGameManager.game;
		multiplayerGame.CreateGem(multiplayerGame.gemAbilities[gemType], localPlayerDisease, country, position);
		CHUDScreen cHUDScreen = (CHUDScreen)gameScreen;
		cHUDScreen.Default();
	}

	public void AbilityExit()
	{
		for (int i = 0; i < gemButtons.Count; i++)
		{
			gemButtons[i].highlight.SetActive(value: false);
		}
		currentGem = null;
	}

	public void ShowHelp()
	{
		((CHUDScreen)gameScreen).ClosePopup();
		CGameManager.pausePopup = true;
		CGameManager.SetPaused(state: true);
		gemHelpSubScreen.onClose = CloseHelp;
		gameScreen.SetActiveSubScreen(gemHelpSubScreen);
	}

	public void CloseHelp()
	{
		CGameManager.pausePopup = false;
		CGameManager.SetPaused(state: false);
	}

	public void Cleanup()
	{
		while (gemButtons.Count > 0)
		{
			UnityEngine.Object.Destroy(gemButtons[0].gameObject);
			gemButtons.RemoveAt(0);
		}
		gemMap.Clear();
		mbHasAnimated = false;
	}

	public int GetGemCost()
	{
		return currentGem.Cost;
	}
}
