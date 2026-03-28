// Extracted from Monolith
public class CMainOfficialSubScreen : CMainSubScreen
{
	public UIPanel listPanel;

	public UILabel textTypeTitle;

	public UILabel textTypeDescription;

	public UISprite spriteTypeImage;

	public UIButton scenarioContinue;

	public UIButton moreInfoButton;

	public UISlider progressBar;

	public UILabel progressLabel;

	public GameObject dividerObject;

	public UIScrollBar scenarioScroll;

	public ScenarioButton scenarioTemplate;

	public UITable scenarioParent;

	public UITable scenarioUnlockedTable;

	public UITable scenarioLockedTable;

	private List<ScenarioInformation> mpScenariosLocked = new List<ScenarioInformation>();

	private List<ScenarioInformation> mpScenariosUnlocked = new List<ScenarioInformation>();

	private List<ScenarioButton> mpScenarios = new List<ScenarioButton>();

	private ScenarioButton mpCurrentScenario;

	private UIScrollBar m_scrollBarForScenarioList;

	private static string SCENARIO_DIRECTORY;

	public CConfirmOverlay mpConfirm;

	private float clickTime;

	public override void Initialise()
	{
		base.Initialise();
		InitialiseScrollBarForScenarioList();
		EventDelegate.Set(scenarioContinue.onClick, RunScenarioStartup);
		EventDelegate.Set(moreInfoButton.onClick, MoreInfo);
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			IPlayerInfo localPlayerInfo = CNetworkManager.network.LocalPlayerInfo;
			int num = 1;
			int num2 = 0;
			bool flag = false;
			foreach (string defaultScenario in CGameManager.DefaultScenarios)
			{
				ScenarioInformation officialScenario = CGameManager.GetOfficialScenario(defaultScenario);
				if (officialScenario != null && localPlayerInfo.GetScenarioStars(officialScenario)[0] > 0)
				{
					flag = true;
					CGameManager.UnlockAllScenariosForPlayer();
				}
			}
			if (!flag)
			{
				foreach (ScenarioInformation officialScenario2 in CGameManager.OfficialScenarios)
				{
					if (!CGameManager.DefaultScenarios.Contains(officialScenario2.id) && localPlayerInfo.HasUnlockedScenario(officialScenario2.id) && !CGameManager.DefaultScenarios.Contains(officialScenario2.id))
					{
						CGameManager.UnlockAllScenariosForPlayer();
						break;
					}
				}
			}
			if (mpScenarios.Count > 0)
			{
				foreach (ScenarioButton mpScenario in mpScenarios)
				{
					UnityEngine.Object.Destroy(mpScenario);
				}
				mpScenarios.Clear();
			}
			num = CGameManager.OfficialScenarios.Count * 3 * 4;
			mpScenariosUnlocked.Clear();
			mpScenariosLocked.Clear();
			foreach (ScenarioInformation officialScenario3 in CGameManager.OfficialScenarios)
			{
				if (localPlayerInfo.HasUnlockedScenario(officialScenario3.id))
				{
					mpScenariosUnlocked.Add(officialScenario3);
				}
				else
				{
					mpScenariosLocked.Add(officialScenario3);
				}
			}
			mpScenariosUnlocked.Sort(ScenarioSort);
			mpScenariosLocked.Sort(ScenarioSort);
			num2 += CreateButtons(0, mpScenariosUnlocked, null, isLocked: false);
			CreateButtons(mpScenariosUnlocked.Count + 1, mpScenariosLocked, dividerObject, isLocked: true);
			if (mpScenarios.Count > 0)
			{
				mpScenarios[0].GetComponent<UIToggle>().value = true;
				mpCurrentScenario = mpScenarios[0];
				SetCurrentScenario(mpCurrentScenario.scenario);
			}
			float num3 = (float)num2 / (float)num;
			progressBar.value = num3;
			progressLabel.text = (int)(100f * num3) + "%";
			StartCoroutine(SortTable());
			scenarioScroll.value = 0f;
			return;
		}
		foreach (ScenarioButton mpScenario2 in mpScenarios)
		{
			ScenarioButton.Recycle(mpScenario2, custom: false);
		}
		mpScenarios.Clear();
	}

	private void OnUpInput(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START && GetButtonAndToggleForSibling(-1, out var button, out var toggle))
		{
			FakeClickOn(button);
			FakeClickOn(toggle);
			FocusScrollbarOnSelected();
		}
	}

	private void OnDownInput(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			ScenarioButton scenarioButton = mpCurrentScenario;
			if (scenarioButton == null)
			{
				scenarioButton = mpScenarios[0];
			}
			if (GetButtonAndToggleForSibling(1, out var button, out var toggle))
			{
				FakeClickOn(button);
				FakeClickOn(toggle);
				FocusScrollbarOnSelected();
			}
		}
	}

	private void InitialiseScrollBarForScenarioList()
	{
		bool includeInactive = true;
		UIScrollBar[] componentsInChildren = GetComponentsInChildren<UIScrollBar>(includeInactive);
		UIScrollBar[] array = componentsInChildren;
		foreach (UIScrollBar uIScrollBar in array)
		{
			if (uIScrollBar.gameObject.name == "ScrollBar_ScenarioList")
			{
				m_scrollBarForScenarioList = uIScrollBar;
				break;
			}
		}
	}

	private int CreateButtons(int listPosition, List<ScenarioInformation> info, GameObject divider, bool isLocked)
	{
		int num = 0;
		IPlayerInfo localPlayerInfo = CNetworkManager.network.LocalPlayerInfo;
		CControllerCursorAnchor componentInChildren = buttonBack.gameObject.GetComponentInChildren<CControllerCursorAnchor>();
		for (int i = 0; i < info.Count; i++)
		{
			int num2 = listPosition + i;
			ScenarioInformation scenarioInformation = info[i];
			ScenarioButton scenarioButton = ScenarioButton.Create(scenarioTemplate, custom: false);
			scenarioButton.name = num2 + 1 + ".Scenario " + scenarioInformation.scenName;
			if (localPlayerInfo.HasUnlockedScenario(info[i].id))
			{
				scenarioButton.transform.parent = scenarioUnlockedTable.transform;
			}
			else
			{
				scenarioButton.transform.parent = scenarioLockedTable.transform;
			}
			scenarioButton.transform.localScale = Vector3.one;
			scenarioButton.transform.localPosition = Vector3.zero;
			scenarioButton.gameObject.SetActive(value: true);
			EventDelegate.Set(scenarioButton.GetComponent<UIButton>().onClick, OnScenarioClick);
			num += scenarioButton.SetScenario(scenarioInformation, scenarioInformation.scenName, isLocked, custom: false);
			if (scenarioButton.cursorAnchor != null)
			{
				scenarioButton.cursorAnchor.panel = listPanel;
				scenarioButton.cursorAnchor.left = componentInChildren;
			}
			mpScenarios.Add(scenarioButton);
		}
		return num;
	}

	private IEnumerator SortTable()
	{
		scenarioUnlockedTable.repositionNow = true;
		scenarioLockedTable.repositionNow = true;
		yield return new WaitForEndOfFrame();
		scenarioParent.repositionNow = true;
	}

	private int ScenarioSort(ScenarioInformation a, ScenarioInformation b)
	{
		if (int.TryParse(a.scenCreatedDate, out var result) && int.TryParse(b.scenCreatedDate, out var result2) && result != result2)
		{
			return result2 - result;
		}
		return CLocalisationManager.GetText(a.scenTitle).CompareTo(CLocalisationManager.GetText(b.scenTitle));
	}

	private void OnScenarioClick()
	{
		IPlayerInfo localPlayerInfo = CNetworkManager.network.LocalPlayerInfo;
		ScenarioButton component = UIButton.current.GetComponent<ScenarioButton>();
		if (mpCurrentScenario == component && Time.realtimeSinceStartup - clickTime < 0.3f)
		{
			SetCurrentScenario(mpCurrentScenario.scenario);
			RunScenarioStartup();
		}
		else
		{
			clickTime = Time.realtimeSinceStartup;
			mpCurrentScenario = component;
			SetCurrentScenario(mpCurrentScenario.scenario);
		}
		if (!localPlayerInfo.HasUnlockedScenario(mpCurrentScenario.scenario.id))
		{
			scenarioContinue.gameObject.SetActive(value: false);
		}
		else
		{
			scenarioContinue.gameObject.SetActive(value: true);
		}
	}

	private void SetCurrentScenario(ScenarioInformation scenario)
	{
		textTypeTitle.text = CLocalisationManager.GetText(scenario.scenTitle);
		textTypeDescription.text = CLocalisationManager.GetText(scenario.scenDescription);
		spriteTypeImage.spriteName = scenario.scenIcon;
		scenarioScroll.value = 0f;
		moreInfoButton.gameObject.SetActive(!string.IsNullOrEmpty(scenario.scenLink) && scenario.scenLink != "0");
	}

	private void MoreInfo()
	{
		string scenLink = mpCurrentScenario.scenario.scenLink;
		if (!string.IsNullOrEmpty(scenLink) && scenLink != "0")
		{
			NdemicAnalytics.OpenURL(scenLink);
		}
	}

	private void RunScenarioStartup()
	{
		if (!(mpCurrentScenario == null) && !mpCurrentScenario.IsLocked)
		{
			CUIManager.instance.SaveBreadcrumbCurrent();
			StartCoroutine(ScenarioStart(mpCurrentScenario.scenario));
		}
	}

	private IEnumerator ScenarioStart(ScenarioInformation si)
	{
		yield return null;
		Scenario scenarioData = Scenario.LoadScenario(si.filePath, isResources: true, isNdemic: false, string.Empty);
		scenarioData.scenarioInformation = si;
		scenarioData.isOfficial = true;
		CGameManager.CreateGame(scenarioData);
	}

	private bool GetButtonAndToggleForSibling(int position, out UIButton button, out UIToggle toggle)
	{
		ScenarioButton scenarioButton = mpCurrentScenario;
		if (scenarioButton == null)
		{
			scenarioButton = mpScenarios[0];
		}
		string id = scenarioButton.scenario.id;
		UIButton uIButton = TryGetComponentForScenarioNamed<UIButton>(id);
		bool result = true;
		int num = TryGetIndexForScenario(uIButton.transform);
		int num2 = GetTotalScenarioCount() - 1;
		int num3 = num + position;
		if (num3 < 0)
		{
			num3 = 0;
			result = false;
		}
		else if (num3 > num2)
		{
			num3 = num2;
			result = false;
		}
		Transform transform = TryGetScenarioForIndex(num3);
		button = transform.GetComponent<UIButton>();
		toggle = transform.GetComponent<UIToggle>();
		return result;
	}

	private Transform TryGetScenarioForIndex(int seekIndex)
	{
		Transform result = null;
		int num = 0;
		foreach (Transform child in scenarioParent.children)
		{
			List<Transform> children = child.GetComponent<UITable>().children;
			if (seekIndex >= num && seekIndex < num + children.Count)
			{
				return children[seekIndex - num];
			}
			num += children.Count;
		}
		return result;
	}

	private int TryGetIndexForScenario(Transform seekTransform)
	{
		int result = -1;
		int num = 0;
		foreach (Transform child in scenarioParent.children)
		{
			List<Transform> children = child.GetComponent<UITable>().children;
			if (children.Contains(seekTransform))
			{
				return children.IndexOf(seekTransform) + num;
			}
			num += children.Count;
		}
		return result;
	}

	private int GetTotalScenarioCount()
	{
		int num = 0;
		foreach (Transform child in scenarioParent.children)
		{
			List<Transform> children = child.GetComponent<UITable>().children;
			num += children.Count;
		}
		return num;
	}

	private void FakeClickOn(UIButton toSelectNext)
	{
		UIButton.current = toSelectNext;
		EventDelegate.Execute(toSelectNext.onClick);
		UIButton.current = null;
	}

	private void FakeClickOn(UIToggle toSelectNext)
	{
		toSelectNext.Set(state: true);
	}

	private void FocusScrollbarOnSelected()
	{
		bool considerInactive = true;
		float y = NGUIMath.CalculateRelativeWidgetBounds(scenarioTemplate.transform, considerInactive).size.y;
		float num = NGUIMath.CalculateRelativeWidgetBounds(scenarioParent.transform, considerInactive).size.y - y;
		string id = mpCurrentScenario.scenario.id;
		UIButton uIButton = TryGetComponentForScenarioNamed<UIButton>(id);
		float y2 = scenarioParent.transform.InverseTransformPoint(uIButton.transform.position).y;
		float value = 1f / num * (0f - (y2 + y * 0.5f));
		m_scrollBarForScenarioList.value = value;
	}

	private T TryGetComponentForScenarioNamed<T>(string name) where T : Component
	{
		T result = (T)null;
		foreach (ScenarioButton mpScenario in mpScenarios)
		{
			if (mpScenario.scenario.id == name)
			{
				result = mpScenario.gameObject.GetComponent<T>();
			}
		}
		return result;
	}
}
