// Extracted from Monolith
public class CGSDiseaseSubScreen : IGameSetupSubScreen
{
	[Header("Prefabs")]
	public CGSDiseaseSelectButton diseaseSelectButtonPrefab;

	public CGSDiseaseSelectButton diseaseSelectButtonPrefabNecroa;

	public CGSDiseaseSelectButton diseaseSelectButtonPrefabNeurax;

	public CGSDiseaseSelectButton diseaseSelectButtonPrefabSimian;

	public CGSDiseaseSelectButton diseaseSelectButtonPrefabVampire;

	public GameObject diseaseSpacer;

	[Header("Containers")]
	public UITable diseaseTable;

	public UIDraggablePanel scrollPanel;

	[Header("Currently Selected")]
	public UILabel diseaseSelectedName;

	public UISprite diseaseSelectedSprite;

	public UITexture diseaseRenderTarget;

	public Animation[] diseaseGeometryUIAnimations;

	[Header("Misc")]
	public CGSGeneSubScreen geneSubScreen;

	public List<IPlagueInfoPanel> plagueInfoPanels;

	public Disease.EDiseaseType[] allDiseases;

	public CControllerCursorAnchor continueButtonCursorAnchor;

	private CGSScreen gameSetupScreen;

	private List<CGSDiseaseSelectButton> buttons = new List<CGSDiseaseSelectButton>();

	private bool repositionMe;

	private CGSDiseaseSelectButton hoverDiseaseButton;

	private CGSDiseaseSelectButton selected;

	private Disease.EDiseaseType? backgroundType;

	private Disease.EDiseaseType selectedType;

	private Disease.EDiseaseType lastChosen;

	public override bool CheckScreenLocked()
	{
		if (CGameManager.game.SetupParameters.lockDiseaseType)
		{
			InitSelectDisease(CGameManager.game.SetupParameters.defaultDiseaseType, overrideLock: true);
			CGameManager.RecordGameTimeStart(CGameManager.game.SetupParameters.defaultDiseaseType);
			return true;
		}
		return false;
	}

	public override void Initialise()
	{
		base.Initialise();
		gameSetupScreen = gameScreen as CGSScreen;
		for (int i = 0; i < plagueInfoPanels.Count; i++)
		{
			plagueInfoPanels[i].Initialise();
		}
		NGUITools.AddChild(diseaseTable.gameObject, diseaseSpacer).name = "000000.Space";
		int num = 1;
		for (int j = 0; j < allDiseases.Length; j++)
		{
			CGSDiseaseSelectButton cGSDiseaseSelectButton = diseaseSelectButtonPrefab;
			if (allDiseases[j] == Disease.EDiseaseType.NECROA)
			{
				cGSDiseaseSelectButton = diseaseSelectButtonPrefabNecroa;
			}
			if (allDiseases[j] == Disease.EDiseaseType.NEURAX)
			{
				cGSDiseaseSelectButton = diseaseSelectButtonPrefabNeurax;
			}
			if (allDiseases[j] == Disease.EDiseaseType.SIMIAN_FLU)
			{
				cGSDiseaseSelectButton = diseaseSelectButtonPrefabSimian;
			}
			if (allDiseases[j] == Disease.EDiseaseType.VAMPIRE)
			{
				cGSDiseaseSelectButton = diseaseSelectButtonPrefabVampire;
			}
			GameObject gameObject = NGUITools.AddChild(diseaseTable.gameObject, cGSDiseaseSelectButton.gameObject);
			gameObject.name = num++.ToString("D6") + ".Disease Select button - " + allDiseases[j];
			CGSDiseaseSelectButton component = gameObject.GetComponent<CGSDiseaseSelectButton>();
			component.SetDisease(allDiseases[j]);
			component.SetLocked(b: true);
			component.scrollPanel = scrollPanel;
			component.cursorAnchor.panel = scrollPanel.GetComponent<UIPanel>();
			component.cursorAnchor.right = continueButtonCursorAnchor;
			if (allDiseases[j] == Disease.EDiseaseType.BACTERIA)
			{
				component.cursorAnchor.priority = 2;
			}
			buttons.Add(component);
			EventDelegate.Add(component.uiButton.onClick, ClickDisease);
		}
		NGUITools.AddChild(diseaseTable.gameObject, diseaseSpacer).name = num++.ToString("D6") + ".Space";
		repositionMe = true;
		diseaseRenderTarget.gameObject.SetActive(value: false);
		CActionManager.instance.AddListener("INPUT_UP", PrevSelection, base.gameObject);
		CActionManager.instance.AddListener("INPUT_DOWN", NextSelection, base.gameObject);
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			Scenario scenario = null;
			if (CGameManager.gameType == IGame.GameType.Official)
			{
				scenario = CGameManager.game.CurrentLoadedScenario;
			}
			for (int i = 0; i < buttons.Count; i++)
			{
				if (CGameManager.gameType == IGame.GameType.Official)
				{
					buttons[i].SetScenarioCompletion(CNetworkManager.network.LocalPlayerInfo.GetScenarioStars(scenario.scenarioInformation, buttons[i].diseaseType));
					continue;
				}
				int completion = -1;
				if (!buttons[i].locked)
				{
					if (CGameManager.gameType == IGame.GameType.Classic)
					{
						completion = CNetworkManager.network.LocalPlayerInfo.GetDiseaseCompletion(buttons[i].diseaseType);
					}
					else if (CGameManager.gameType == IGame.GameType.SpeedRun)
					{
						completion = CNetworkManager.network.LocalPlayerInfo.GetDiseaseCompletion(buttons[i].diseaseType);
					}
				}
				buttons[i].SetCompletion(completion);
			}
			if (repositionMe)
			{
				RepositionTable();
			}
			InitSelectDisease(lastChosen);
			SetDiseaseInfoPanels(lastChosen);
			CheckUnlockPopups();
		}
		else
		{
			SetDiseaseInfoPanels();
		}
	}

	private void CheckUnlockPopups()
	{
		Disease.EDiseaseType[] array = allDiseases;
		foreach (Disease.EDiseaseType eDiseaseType in array)
		{
			if (gameSetupScreen.DiseaseTypesUnlocked.Contains(eDiseaseType))
			{
				string key = $"UnlockPopupShown-{eDiseaseType}";
				if (eDiseaseType != 0 && PlayerPrefs.GetInt(key, 0) < 1)
				{
					PlayerPrefs.SetInt(key, 1);
					CUIManager.Unlock unlock = default(CUIManager.Unlock);
					unlock.disease = eDiseaseType;
					unlock.gameType = IGame.GameType.Classic;
					CUIManager.Unlock unlock2 = unlock;
					CUIManager.instance.ShowUnlockPopup(unlock2);
				}
			}
		}
	}

	private void InitSelectDisease(Disease.EDiseaseType type, bool overrideLock = false)
	{
		CGSDiseaseSelectButton button = GetButton(type);
		if (button != null)
		{
			if (overrideLock)
			{
				SetDiseaseType(type, instant: true);
			}
			else
			{
				SelectDisease(GetButton(type), instant: true, overrideLock);
			}
		}
		else
		{
			selectedType = type;
			diseaseSelectedName.text = CLocalisationManager.GetText(CGameManager.GetDiseaseName(selectedType));
			gameSetupScreen.DiseaseType = selectedType;
			SetBackgroundGeometry();
		}
	}

	public void RepositionTable()
	{
		for (int i = 0; i < buttons.Count; i++)
		{
			buttons[i].ClearScale();
		}
		diseaseTable.Reposition();
		for (int j = 0; j < buttons.Count; j++)
		{
			buttons[j].UpdateScale(force: true);
		}
	}

	private CGSDiseaseSelectButton GetButton(Disease.EDiseaseType type)
	{
		return buttons.Find((CGSDiseaseSelectButton a) => a.diseaseType == type);
	}

	public override void Setup()
	{
		base.Setup();
		for (int i = 0; i < plagueInfoPanels.Count; i++)
		{
			plagueInfoPanels[i].Setup();
		}
		selected = null;
		lastChosen = Disease.EDiseaseType.BACTERIA;
		if (CGameManager.game == null)
		{
			return;
		}
		IGame.GameSetupParameters setupParameters = CGameManager.game.SetupParameters;
		for (int j = 0; j < buttons.Count; j++)
		{
			bool flag = !gameSetupScreen.DiseaseTypesUnlocked.Contains(buttons[j].diseaseType);
			if (setupParameters.allowedDiseaseTypes != null && !setupParameters.allowedDiseaseTypes.Contains(buttons[j].diseaseType))
			{
				flag = true;
				if (buttons[j] != null)
				{
					buttons[j].gameObject.SetActive(value: false);
					buttons[j].SetLocked(flag);
				}
			}
			else
			{
				buttons[j].gameObject.SetActive(value: true);
				buttons[j].SetLocked(flag);
			}
			if (buttons[j].diseaseType.ToString() == PlayerPrefs.GetString("CGSDisease-last", Disease.EDiseaseType.BACTERIA.ToString()) && !flag)
			{
				lastChosen = buttons[j].diseaseType;
			}
		}
		diseaseTable.Reposition();
	}

	private void NextSelection(CActionManager.ActionType actionType)
	{
		if (actionType != 0)
		{
			return;
		}
		if (selected == null)
		{
			SelectDisease(buttons[0], instant: false, overrideLock: true);
			return;
		}
		for (int i = 0; i < buttons.Count; i++)
		{
			if (selected == buttons[i])
			{
				int num = i + 1;
				if (num < buttons.Count)
				{
					SelectDisease(buttons[num], instant: false, overrideLock: true);
				}
				else
				{
					SelectDisease(buttons[0], instant: false, overrideLock: true);
				}
				break;
			}
		}
	}

	private void PrevSelection(CActionManager.ActionType actionType)
	{
		if (actionType != 0)
		{
			return;
		}
		if (selected == null)
		{
			SelectDisease(buttons[buttons.Count - 1], instant: false, overrideLock: true);
			return;
		}
		for (int i = 0; i < buttons.Count; i++)
		{
			if (selected == buttons[i])
			{
				int num = i - 1;
				if (num >= 0)
				{
					SelectDisease(buttons[num], instant: false, overrideLock: true);
				}
				else
				{
					SelectDisease(buttons[buttons.Count - 1], instant: false, overrideLock: true);
				}
				break;
			}
		}
	}

	public override bool ChooseOption()
	{
		gameSetupScreen.DiseaseType = selectedType;
		geneSubScreen.Setup();
		gameSetupScreen.AllScreensSeen = false;
		return base.ChooseOption();
	}

	private void Update()
	{
		if (CUIManager.instance.IsHovering())
		{
			CGSDiseaseSelectButton component = CUIManager.instance.GetHover().GetComponent<CGSDiseaseSelectButton>();
			if (!(component != hoverDiseaseButton))
			{
				return;
			}
			if (hoverDiseaseButton != null)
			{
				hoverDiseaseButton.SetButtonText(hover: false);
				hoverDiseaseButton = null;
			}
			if (component != null)
			{
				hoverDiseaseButton = component;
				hoverDiseaseButton.SetButtonText(hover: true);
				if (CSteamControllerManager.instance.controllerNavActive)
				{
					SelectDisease(hoverDiseaseButton);
					SetDiseaseInfoPanels(selectedType);
				}
			}
		}
		else if (hoverDiseaseButton != null)
		{
			hoverDiseaseButton.SetButtonText(hover: false);
			hoverDiseaseButton = null;
		}
	}

	public override float GetProgress()
	{
		return 1f * (float)gameSetupScreen.DiseaseTypesUnlocked.Count / (float)allDiseases.Length;
	}

	private void ClickDisease()
	{
		SelectDisease(UIButton.current.GetComponent<CGSDiseaseSelectButton>());
		SetDiseaseInfoPanels(selectedType);
		if (CSteamControllerManager.instance.controllerActive)
		{
			gameSetupScreen.OnClickNext();
		}
	}

	public void SetDiseaseType(Disease.EDiseaseType type, bool instant = false)
	{
		selectedType = type;
		gameSetupScreen.DiseaseType = selectedType;
		lastChosen = selectedType;
		PlayerPrefs.SetString("CGSDisease-last", lastChosen.ToString());
		if (instant)
		{
			SetBackgroundGeometry();
		}
		else
		{
			UpdateBackgroundGeometry();
		}
	}

	public void SelectDisease(CGSDiseaseSelectButton button, bool instant = false, bool overrideLock = false)
	{
		if (button == null)
		{
			return;
		}
		if (!button.locked)
		{
			if (selectedType != button.diseaseType)
			{
				CGameManager.RecordGameTimeEnd();
				CGameManager.RecordGameTimeStart(button.diseaseType);
			}
			diseaseSelectedName.text = button.diseaseName.text;
			diseaseSelectedSprite.spriteName = button.diseaseSprite.spriteName;
			if (selected != null && selected != button)
			{
				selected.SetSelected(b: false);
				CSoundManager.instance.PlaySFX("Microscope_Focus");
			}
			selected = button;
			selected.SetSelected(b: true);
			SetDiseaseType(button.diseaseType, instant);
		}
		else
		{
			if (!overrideLock)
			{
				CSoundManager.instance.PlaySFX("aafail", loop: false, 0.3f);
			}
			SetDiseaseInfoPanels(button.diseaseType);
			diseaseSelectedName.text = button.diseaseName.text;
			diseaseSelectedSprite.spriteName = button.diseaseSprite.spriteName;
			button.SetSelected(b: true);
			selected = button;
		}
		Vector3 localPosition = scrollPanel.transform.localPosition;
		localPosition.y = 0f - button.transform.localPosition.y;
		SpringPanel.Begin(scrollPanel.gameObject, localPosition, (!instant) ? 10 : 1000);
	}

	private void UpdateBackgroundGeometry()
	{
		if (base.gameObject.activeInHierarchy && (!backgroundType.HasValue || backgroundType.Value != selectedType))
		{
			StopAllCoroutines();
			StartCoroutine(TransitionGeometry());
		}
	}

	private void SetBackgroundGeometry()
	{
		CInterfaceManager.instance.SetDiseaseGeometry(selectedType);
		CInterfaceManager.instance.SetDiseaseCreationProgress(0f);
		backgroundType = selectedType;
		diseaseRenderTarget.alpha = 1f;
		diseaseRenderTarget.gameObject.SetActive(value: true);
	}

	private IEnumerator TransitionGeometry()
	{
		float animTime = 0f;
		for (int j = 0; j < CInterfaceManager.instance.diseaseGeometryAnimations.Length; j++)
		{
			if ((bool)CInterfaceManager.instance.diseaseGeometryAnimations[j])
			{
				if (animTime == 0f)
				{
					animTime = CInterfaceManager.instance.diseaseGeometryAnimations[j].clip.length;
				}
				CInterfaceManager.instance.diseaseGeometryAnimations[j].Stop();
				CInterfaceManager.instance.diseaseGeometryAnimations[j].Rewind();
				CInterfaceManager.instance.diseaseGeometryAnimations[j].Play();
			}
		}
		for (int i = 0; i < diseaseGeometryUIAnimations.Length; i++)
		{
			if ((bool)diseaseGeometryUIAnimations[i] && !diseaseGeometryUIAnimations[i].GetComponent<Animation>().isPlaying)
			{
				diseaseGeometryUIAnimations[i].Stop();
				diseaseGeometryUIAnimations[i].Rewind();
				diseaseGeometryUIAnimations[i].Play();
			}
		}
		yield return new WaitForSeconds(animTime / 2f);
		CInterfaceManager.instance.SetDiseaseGeometry(selectedType);
		CInterfaceManager.instance.SetDiseaseCreationProgress(0f);
		backgroundType = selectedType;
	}

	public void SetDiseaseInfoPanels(Disease.EDiseaseType? diseaseType = null)
	{
		for (int i = 0; i < plagueInfoPanels.Count; i++)
		{
			plagueInfoPanels[i].SetActive(diseaseType.HasValue && diseaseType.GetValueOrDefault() == plagueInfoPanels[i].diseaseType && diseaseType.HasValue);
		}
	}
}
