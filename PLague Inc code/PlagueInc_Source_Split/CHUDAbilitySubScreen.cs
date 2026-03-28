// Extracted from Monolith
public class CHUDAbilitySubScreen : IGameSubScreen
{
	public UILabel title;

	public AbilityButton abilityTemplate;

	public UIGrid abilityParent;

	public UIButton abilityHelp;

	public Animator abilityAnimator;

	public CHUDNecroaSubScreen necroaSubscreen;

	private bool mbHasAnimated;

	private AbilityButton currentAbility;

	private List<AbilityButton> abilityButtons = new List<AbilityButton>();

	private Dictionary<EAbilityType, AbilityButton> abilitiesButtonMap = new Dictionary<EAbilityType, AbilityButton>();

	public CHUDAbilitiesHelpSubScreen abilityHelpScreen;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(abilityHelp.onClick, ShowHelp);
		CActionManager.instance.AddListener("INPUT_ABILITY1", delegate(CActionManager.ActionType type)
		{
			ActionAbility(type, 0);
		}, base.gameObject);
		CActionManager.instance.AddListener("INPUT_ABILITY2", delegate(CActionManager.ActionType type)
		{
			ActionAbility(type, 1);
		}, base.gameObject);
		CActionManager.instance.AddListener("INPUT_ABILITY3", delegate(CActionManager.ActionType type)
		{
			ActionAbility(type, 2);
		}, base.gameObject);
		CActionManager.instance.AddListener("SC_INPUT_AA_UP", ActionAbilityUp, base.gameObject);
		CActionManager.instance.AddListener("SC_INPUT_AA_DOWN", ActionAbilityDown, base.gameObject);
	}

	public override void Setup()
	{
		base.Setup();
		Cleanup();
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			StartCoroutine(CheckAbilities());
		}
	}

	public override void Refresh()
	{
		base.Refresh();
		StartCoroutine(CheckAbilities());
	}

	private IEnumerator CheckAbilities()
	{
		yield return null;
		if (abilityButtons.Count > 0)
		{
			abilityParent.Reposition();
			if (!mbHasAnimated)
			{
				mbHasAnimated = true;
				abilityAnimator.SetTrigger("Show");
			}
			else
			{
				abilityAnimator.SetTrigger("ForceShow");
			}
			bool steamControllerActive = CSteamControllerManager.instance.controllerActive;
			for (int i = 0; i < abilityButtons.Count; i++)
			{
				abilityButtons[i].shortcutKey.gameObject.SetActive(!steamControllerActive);
				abilityButtons[i].keyBackground.gameObject.SetActive(!steamControllerActive);
			}
		}
	}

	public void AddAbility(EAbilityType type, ActiveAbility aa)
	{
		AbilityButton component = NGUITools.AddChild(abilityParent.gameObject, abilityTemplate.gameObject).GetComponent<AbilityButton>();
		abilityButtons.Add(component);
		abilitiesButtonMap.Add(type, component);
		abilityAnimator.SetTrigger("PlayHighlight");
		CSoundManager.instance.PlaySFX("aa_flourish");
		string text = abilityButtons.Count.ToString();
		component.name = text + ".Action";
		component.SetAbility(type, aa, 0f, CActionManager.FriendlyName(CActionManager.instance.ActionGetKey("INPUT_ABILITY" + text)));
		EventDelegate.Set(component.button.onClick, ClickAbility);
		if (base.gameObject.activeInHierarchy)
		{
			StartCoroutine(CheckAbilities());
		}
	}

	private void ClickAbility()
	{
		if (UIButton.current != null)
		{
			StartAbility(UIButton.current.GetComponent<AbilityButton>());
		}
	}

	private void ActionAbilityUp(CActionManager.ActionType type)
	{
		if (type != 0)
		{
			return;
		}
		if (currentAbility == null)
		{
			ActionAbility(type, Mathf.Max(abilityButtons.Count - 1, 0));
			return;
		}
		for (int i = 0; i < abilityButtons.Count; i++)
		{
			if (abilityButtons[i] == currentAbility)
			{
				int num = i - 1;
				if (num >= 0)
				{
					ActionAbility(type, num);
				}
				else
				{
					((CHUDScreen)gameScreen).Default();
				}
				break;
			}
		}
	}

	private void ActionAbilityDown(CActionManager.ActionType type)
	{
		if (type != 0)
		{
			return;
		}
		if (currentAbility == null)
		{
			ActionAbility(type, 0);
			return;
		}
		for (int i = 0; i < abilityButtons.Count; i++)
		{
			if (abilityButtons[i] == currentAbility)
			{
				int num = i + 1;
				if (num < abilityButtons.Count)
				{
					ActionAbility(type, num);
				}
				else
				{
					((CHUDScreen)gameScreen).Default();
				}
				break;
			}
		}
	}

	private void ActionAbility(CActionManager.ActionType type, int id)
	{
		if (id >= abilityButtons.Count || type != 0)
		{
			return;
		}
		Disease disease = CGameManager.localPlayerInfo.disease;
		AbilityButton abilityButton = abilityButtons[id];
		if (abilityButton.gameObject.activeInHierarchy)
		{
			int activeAbilityCost = CGameManager.GetActiveAbilityCost(abilityButton.abilityType, CGameManager.localPlayerInfo.disease);
			if (disease.evoPoints < activeAbilityCost)
			{
				CSoundManager.instance.PlaySFX("aafail");
			}
			else if (currentAbility != null && currentAbility.abilityType == abilityButton.abilityType)
			{
				CHUDScreen cHUDScreen = (CHUDScreen)gameScreen;
				cHUDScreen.Default();
			}
			else
			{
				StartAbility(abilityButtons[id]);
			}
		}
	}

	public void StartAbility(AbilityButton button)
	{
		CHUDScreen cHUDScreen = (CHUDScreen)gameScreen;
		if (currentAbility != null && currentAbility.abilityType == button.abilityType)
		{
			cHUDScreen.Default();
			return;
		}
		if (World.instance.gameEnded)
		{
			cHUDScreen.Default();
			return;
		}
		switch (button.abilityType)
		{
		case EAbilityType.reanimate:
			cHUDScreen.HudInterfaceMode = EHudMode.Reanimate;
			break;
		case EAbilityType.zombie_horde:
			cHUDScreen.HudInterfaceMode = EHudMode.SelectHorde;
			break;
		case EAbilityType.move:
			cHUDScreen.HudInterfaceMode = EHudMode.SelectApeHorde;
			break;
		case EAbilityType.create_colony:
			cHUDScreen.HudInterfaceMode = EHudMode.ApeCreateColony;
			break;
		case EAbilityType.rampage:
			cHUDScreen.HudInterfaceMode = EHudMode.ApeRampage;
			break;
		case EAbilityType.unscheduled_flight:
			cHUDScreen.HudInterfaceMode = EHudMode.SelectUnscheduledFlight;
			break;
		case EAbilityType.immune_shock:
			cHUDScreen.HudInterfaceMode = EHudMode.ImmuneShock;
			break;
		case EAbilityType.benign_mimic:
			cHUDScreen.HudInterfaceMode = EHudMode.BenignMimic;
			break;
		case EAbilityType.infect_boost:
			cHUDScreen.HudInterfaceMode = EHudMode.InfectBoost;
			break;
		case EAbilityType.lethal_boost:
			cHUDScreen.HudInterfaceMode = EHudMode.LethalBoost;
			break;
		case EAbilityType.nuke:
			cHUDScreen.HudInterfaceMode = EHudMode.NukeStrike;
			break;
		case EAbilityType.bloodrage:
			cHUDScreen.HudInterfaceMode = EHudMode.BloodRage;
			break;
		case EAbilityType.vampiretravel:
			cHUDScreen.HudInterfaceMode = EHudMode.SelectVampire;
			break;
		case EAbilityType.castle:
			cHUDScreen.HudInterfaceMode = EHudMode.CreateCastle;
			break;
		default:
			currentAbility = null;
			return;
		}
		if (currentAbility != null)
		{
			currentAbility.highlight.SetActive(value: false);
		}
		currentAbility = button;
		button.highlight.SetActive(value: true);
	}

	public void UseAbility(EAbilityType type)
	{
		if (abilitiesButtonMap.ContainsKey(type))
		{
			abilitiesButtonMap[type].DoAbility();
		}
		CHUDScreen cHUDScreen = (CHUDScreen)gameScreen;
		cHUDScreen.Default();
	}

	public void SetAbilityState(EAbilityType type, bool state)
	{
		if (abilitiesButtonMap.ContainsKey(type))
		{
			abilitiesButtonMap[type].IsActive(state);
		}
	}

	public void AbilityExit()
	{
		for (int i = 0; i < abilityButtons.Count; i++)
		{
			abilityButtons[i].highlight.SetActive(value: false);
		}
		currentAbility = null;
	}

	public void ShowHelp()
	{
		((CHUDScreen)gameScreen).ClosePopup();
		CGameManager.pausePopup = true;
		if (!CGameManager.IsMultiplayerGame)
		{
			CGameManager.SetPaused(state: true);
		}
		abilityHelpScreen.onClose = CloseHelp;
		gameScreen.SetActiveSubScreen(abilityHelpScreen);
	}

	public void CloseHelp()
	{
		CGameManager.pausePopup = false;
		CGameManager.SetPaused(state: false);
	}

	public void Cleanup()
	{
		while (abilityButtons.Count > 0)
		{
			EventDelegate.Remove(abilityButtons[0].button.onClick, ClickAbility);
			UnityEngine.Object.Destroy(abilityButtons[0].gameObject);
			abilityButtons.RemoveAt(0);
		}
		abilitiesButtonMap.Clear();
		mbHasAnimated = false;
	}

	private void Update()
	{
	}
}
