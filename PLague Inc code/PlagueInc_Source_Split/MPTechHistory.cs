// Extracted from Monolith
	private struct MPTechHistory
	{
		public int playerId;

		public TechHistory tech;
	}

	public MPEvolutionHistory contentPrefab;

	public UIDraggablePanel dragPanel;

	public UIGrid contentGrid;

	public List<MPEvolutionHistory> panelList = new List<MPEvolutionHistory>();

	private float height = 30f;

	private int currentHistories;

	private int currentHistories_P1;

	private int currentHistories_P2;

	public override void Setup()
	{
		UnityEngine.Debug.Log("MP_EVo - Setup");
		base.Setup();
		for (int i = 0; i < panelList.Count; i++)
		{
			UnityEngine.Object.Destroy(panelList[i].gameObject);
		}
		panelList.Clear();
		for (int j = 0; j < 5; j++)
		{
			GameObject gameObject = NGUITools.AddChild(contentGrid.gameObject, contentPrefab.gameObject);
			MPEvolutionHistory component = gameObject.GetComponent<MPEvolutionHistory>();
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
			contentGrid.Reposition();
		}
	}

	public override void Refresh()
	{
		UnityEngine.Debug.Log("MP_EVo - Refresh");
		base.Refresh();
		Disease disease = null;
		if (CGameManager.localPlayerInfo != null)
		{
			disease = CGameManager.localPlayerInfo.disease;
		}
		List<MPTechHistory> list = new List<MPTechHistory>();
		for (int i = 0; i < World.instance.diseases.Count; i++)
		{
			UnityEngine.Debug.Log("----World.instance.diseases[" + i + "].techHistory.Count:" + World.instance.diseases[i].history.Count);
			for (int j = 0; j < World.instance.diseases[i].history.Count; j++)
			{
				if (World.instance.diseases[i].history[j] is TechHistory tech)
				{
					list.Add(new MPTechHistory
					{
						playerId = i,
						tech = tech
					});
				}
			}
		}
		UnityEngine.Debug.Log("------allTechEvolved.Count:" + list.Count);
		list.Sort((MPTechHistory a, MPTechHistory b) => a.tech.turn.CompareTo(b.tech.turn));
		if (disease == null || currentHistories == list.Count)
		{
			return;
		}
		bool flag = false;
		int num = 0;
		for (int k = 0; k < list.Count; k++)
		{
			MPEvolutionHistory mPEvolutionHistory;
			if (k >= panelList.Count)
			{
				GameObject gameObject = NGUITools.AddChild(contentGrid.gameObject, contentPrefab.gameObject);
				mPEvolutionHistory = gameObject.GetComponent<MPEvolutionHistory>();
				mPEvolutionHistory.transform.localPosition += Vector3.up * k * height;
				mPEvolutionHistory.name = k.ToString("D6") + ".Line";
				panelList.Add(mPEvolutionHistory);
				flag = true;
			}
			else
			{
				mPEvolutionHistory = panelList[k];
				if (!mPEvolutionHistory.gameObject.activeSelf)
				{
					mPEvolutionHistory.gameObject.SetActive(value: true);
					flag = true;
				}
			}
			mPEvolutionHistory.SetTech(disease, list[k].playerId, list[k].tech, canAfford: true);
		}
		for (int l = list.Count; l < 5; l++)
		{
			if (l >= panelList.Count)
			{
				GameObject gameObject2 = NGUITools.AddChild(contentGrid.gameObject, contentPrefab.gameObject);
				MPEvolutionHistory component = gameObject2.GetComponent<MPEvolutionHistory>();
				component.transform.localPosition += Vector3.up * l * height;
				component.name = l.ToString("D6") + ".Line";
				panelList.Add(component);
				component.SetEmpty(disease);
				flag = true;
			}
			else
			{
				MPEvolutionHistory component = panelList[l];
				if (!component.gameObject.activeSelf)
				{
					component.gameObject.SetActive(value: true);
					flag = true;
				}
				component.SetEmpty(disease);
			}
		}
		for (int m = Mathf.Max(5, list.Count); m < panelList.Count; m++)
		{
			panelList[m].gameObject.SetActive(value: false);
		}
		if (flag)
		{
			contentGrid.Reposition();
			dragPanel.ResetPosition();
		}
		currentHistories = disease.techEvolved.Count;
	}
}
