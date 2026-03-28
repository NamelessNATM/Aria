// Extracted from Monolith
public class CEvolutionHistorySubScreen : IGameSubScreen
{
	public EvolutionHistory contentPrefab;

	public UIDraggablePanel dragPanel;

	public UIGrid contentGrid;

	public UIToggle p2Toggle;

	public List<EvolutionHistory> panelList = new List<EvolutionHistory>();

	private float height = 30f;

	private int currentHistories;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Add(p2Toggle.onChange, TogglePlayer);
	}

	public void OnGameStarted()
	{
		p2Toggle.value = false;
	}

	private void TogglePlayer()
	{
		dragPanel.ResetPosition();
		currentHistories = -1;
		Refresh();
	}

	private void KeyTogglePlayer(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			p2Toggle.value = !p2Toggle.value;
		}
	}

	public override void Setup()
	{
		base.Setup();
		for (int i = 0; i < panelList.Count; i++)
		{
			UnityEngine.Object.Destroy(panelList[i].gameObject);
		}
		panelList.Clear();
		for (int j = 0; j < 5; j++)
		{
			GameObject gameObject = NGUITools.AddChild(contentGrid.gameObject, contentPrefab.gameObject);
			EvolutionHistory component = gameObject.GetComponent<EvolutionHistory>();
			component.name = j.ToString("D6") + ".Line";
			panelList.Add(component);
		}
		dragPanel.ResetPosition();
		currentHistories = -1;
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			p2Toggle.gameObject.SetActive(CGameManager.gameType == IGame.GameType.CoopMP);
			contentGrid.Reposition();
			CActionManager.instance.AddListener("INPUT_MINIMAP_SWITCH", KeyTogglePlayer, base.gameObject);
		}
		else
		{
			CActionManager.instance.RemoveListener("INPUT_MINIMAP_SWITCH", KeyTogglePlayer, base.gameObject);
		}
	}

	public override void Refresh()
	{
		base.Refresh();
		Disease disease = null;
		if (CGameManager.gameType == IGame.GameType.CoopMP)
		{
			disease = ((!p2Toggle.value) ? (CGameManager.game as CooperativeGame).GetMyDisease() : (CGameManager.game as CooperativeGame).GetTheirDisease());
		}
		else if (CGameManager.localPlayerInfo != null)
		{
			disease = CGameManager.localPlayerInfo.disease;
		}
		if (disease == null || currentHistories == disease.techEvolved.Count)
		{
			return;
		}
		bool flag = false;
		int num = 0;
		List<string> list = new List<string>(disease.techEvolved);
		for (int i = 0; i < list.Count; i++)
		{
			EvolutionHistory evolutionHistory;
			if (i >= panelList.Count)
			{
				GameObject gameObject = NGUITools.AddChild(contentGrid.gameObject, contentPrefab.gameObject);
				evolutionHistory = gameObject.GetComponent<EvolutionHistory>();
				evolutionHistory.transform.localPosition += Vector3.up * i * height;
				evolutionHistory.name = i.ToString("D6") + ".Line";
				panelList.Add(evolutionHistory);
				flag = true;
			}
			else
			{
				evolutionHistory = panelList[i];
				if (!evolutionHistory.gameObject.activeSelf)
				{
					evolutionHistory.gameObject.SetActive(value: true);
					flag = true;
				}
			}
			string techName = list[num++];
			if (disease.history.Find((History a) => a is TechHistory techHistory && techHistory.id == techName) is TechHistory techEvent)
			{
				evolutionHistory.SetTech(disease, techEvent, canAfford: true);
			}
		}
		for (int j = list.Count; j < 5; j++)
		{
			if (j >= panelList.Count)
			{
				GameObject gameObject2 = NGUITools.AddChild(contentGrid.gameObject, contentPrefab.gameObject);
				EvolutionHistory component = gameObject2.GetComponent<EvolutionHistory>();
				component.transform.localPosition += Vector3.up * j * height;
				component.name = j.ToString("D6") + ".Line";
				panelList.Add(component);
				component.SetEmpty(disease);
				flag = true;
			}
			else
			{
				EvolutionHistory component = panelList[j];
				if (!component.gameObject.activeSelf)
				{
					component.gameObject.SetActive(value: true);
					flag = true;
				}
				component.SetEmpty(disease);
			}
		}
		for (int k = Mathf.Max(5, list.Count); k < panelList.Count; k++)
		{
			panelList[k].gameObject.SetActive(value: false);
		}
		if (flag)
		{
			contentGrid.Reposition();
			dragPanel.ResetPosition();
		}
		currentHistories = disease.techEvolved.Count;
	}
}
