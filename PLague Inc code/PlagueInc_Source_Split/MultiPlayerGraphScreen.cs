// Extracted from Monolith
public class MultiPlayerGraphScreen : BaseGraphScreen
{
	[Header("Additional toggles for Multiplayer")]
	[SerializeField]
	protected UIToggle[] p2DiseaseToggles;

	[SerializeField]
	protected UIToggle[] geneticDominationToggles;

	[SerializeField]
	protected UIToggle[] cureP2Toggles;

	[SerializeField]
	protected PanelSizeToggle p2DiseaseToggle;

	[SerializeField]
	protected PanelSizeToggle geneticDominationToggle;

	[SerializeField]
	protected PanelSizeToggle cureP2Toggle;

	private ProcessedStats p1Processed;

	private ProcessedStats p2Processed;

	private bool graphsInitialised;

	public override void Setup()
	{
		graphsInitialised = false;
		ResetGraphs();
	}

	public override void Initialise()
	{
		base.Initialise();
		UIToggle[] array = toggleButtons;
		foreach (UIToggle uIToggle in array)
		{
			uIToggle.onChange.Clear();
			EventDelegate.Add(uIToggle.onChange, HandleMPSeriesToggleChange);
		}
	}

	public override void SetActive(bool active)
	{
		base.SetActive(active);
		if (active)
		{
			DoLazyGraphInit();
			SetTogglesState(toggleButtons);
			RefreshData();
		}
	}

	protected override void ResetGraphs()
	{
		graphRenderer.ResetGraphs();
		p1Processed = null;
		p2Processed = null;
	}

	public void SetGraphExclusive(string graph)
	{
		DoLazyGraphInit();
		SetTogglesState(toggleButtons, state: false);
		string key = graph;
		if (graph == "Population")
		{
			key = "MP_Population";
		}
		else if (graph == "Disease")
		{
			key = "MP_P1_Disease";
		}
		else if (graph == "Cure")
		{
			key = "MP_Cure";
		}
		UIToggle[] group = base.GraphToggles[key];
		SetTogglesState(group, state: true);
		OpenAllAccordianGroups(b: true);
		RefreshData();
	}

	protected void OpenAllAccordianGroups(bool b)
	{
		populationToggle.SetOpen(b);
		diseaseToggle.SetOpen(b);
		p2DiseaseToggle.SetOpen(b);
		cureToggle.SetOpen(b);
		cureP2Toggle.SetOpen(b);
	}

	protected void DoLazyGraphInit()
	{
		if (!graphsInitialised)
		{
			InitMultiPlayerGraph();
			GameObject[] array = rootElements;
			foreach (GameObject gameObject in array)
			{
				gameObject.SetActive(value: true);
			}
			graphsInitialised = true;
		}
	}

	protected void RefreshData()
	{
		List<Disease> playerDiseases = GetPlayerDiseases();
		bool active = playerDiseases[0].diseaseType == Disease.EDiseaseType.NECROA;
		zombieToggleContainer.SetActive(active);
		graphRenderer.RefreshData(playerDiseases, MultiPlayerGraphUpdate);
	}

	protected List<Disease> GetPlayerDiseases()
	{
		List<Disease> list = new List<Disease>();
		list.Add(CGameManager.game.GetMyDisease());
		list.Add(CGameManager.game.GetTheirDisease());
		return list;
	}

	protected void InitMultiPlayerGraph()
	{
		base.GraphToggles = new Dictionary<string, UIToggle[]>();
		graphRenderer.SetLabels("Time", string.Empty);
		graphRenderer.AddGraph("MP_Population", graphRenderer.areaGraphPrefab, new Dictionary<string, Color>
		{
			{ "P1_Dead", p1DeadColor },
			{ "P1_Infected", p1InfectedColor },
			{ "Joint_Infected", jointInfectedColor },
			{ "P2_Infected", p2InfectedColor },
			{ "Healthy", healthyColor }
		});
		base.GraphToggles["MP_Population"] = populationToggles;
		graphRenderer.AddGraph("MP_P1_Disease", graphRenderer.lineGraphPrefab, new Dictionary<string, Color>
		{
			{ "Infectivity", infectivityColor },
			{ "Severity", severityColor },
			{ "Lethality", lethalityColor }
		});
		base.GraphToggles["MP_P1_Disease"] = diseaseToggles;
		graphRenderer.AddGraph("MP_P2_Disease", graphRenderer.lineGraphPrefab, new Dictionary<string, Color>
		{
			{ "P2Infectivity", p2infectivityColor },
			{ "P2Severity", p2severityColor },
			{ "P2Lethality", p2lethalityColor }
		});
		base.GraphToggles["MP_P2_Disease"] = p2DiseaseToggles;
		graphRenderer.AddGraph("MP_GeneticDominance", graphRenderer.lineGraphPrefab, new Dictionary<string, Color>
		{
			{ "Player", infectivityColor },
			{ "Enemy", severityColor }
		});
		base.GraphToggles["MP_GeneticDominance"] = geneticDominationToggles;
		graphRenderer.AddGraph("MP_Cure", graphRenderer.lineGraphPrefab, new Dictionary<string, Color>
		{
			{ "P1_Cure_Progress", P1cureProgressColor },
			{ "P1_Cure_Requirements", P1cureRequirementColor }
		});
		base.GraphToggles["MP_Cure"] = cureToggles;
		graphRenderer.AddGraph("MP_P2_Cure", graphRenderer.lineGraphPrefab, new Dictionary<string, Color>
		{
			{ "P2_Cure_Progress", P2cureProgressColor },
			{ "P2_Cure_Requirements", P2cureRequirementColor }
		});
		base.GraphToggles["MP_P2_Cure"] = cureP2Toggles;
	}

	private void HandleMPSeriesToggleChange()
	{
		string text = UIToggle.current.name;
		string text2 = UIToggle.current.transform.parent.name;
		string text3 = UIToggle.current.transform.parent.parent.parent.name;
		bool value = UIToggle.current.value;
		if (text == "Toggle_Graph_Population_Healthy" || (text == "Toggle_Graph_Population_Infected" && text2 == "01 Graph_Data_P1_Population_Infected") || (text == "Toggle_Graph_Population_Infected" && text2 == "02 Graph_Data_P2_Population_Infected") || (text == "Toggle_Graph_Population_Infected" && text2 == "03 Graph_Data_Joint_Infected") || (text == "Toggle_Graph_Population_Dead" && text2 == "04 Graph_Data_P1_Disease_Dead") || (text == "Toggle_Graph_Population_Dead" && text2 == "05 Graph_Data_P2_Disease_Dead") || text == "Toggle_Graph_Population_Zombie")
		{
			SetWholeGraphVisible("MP_Population", value, populationToggles);
		}
		else if (text3 == "2MP_Graph_P1_Disease_Data")
		{
			SetWholeGraphVisible("MP_P1_Disease", value, diseaseToggles);
		}
		else if (text3 == "3MP_Graph_P2_Disease_Data")
		{
			SetWholeGraphVisible("MP_P2_Disease", value, p2DiseaseToggles);
		}
		else if (text == "Toggle_Graph_GenDom_Player")
		{
			SetDatasetHidden("MP_GeneticDomination", "Player", !value);
		}
		else if (text == "Toggle_Graph_GenDom_Enemy")
		{
			SetDatasetHidden("MP_GeneticDomination", "Enemy", !value);
		}
		else if (text3 == "5MP_Graph_P1_Cure_Data")
		{
			SetWholeGraphVisible("MP_Cure", value, cureToggles);
		}
		else if (text3 == "6MP_Graph_P2_Cure_Data")
		{
			SetWholeGraphVisible("MP_P2_Cure", value, cureToggles);
		}
	}

	private void SetTogglesState(UIToggle[] group)
	{
		foreach (UIToggle uIToggle in group)
		{
			if (uIToggle.gameObject.activeSelf)
			{
				UIToggle.current = uIToggle;
				HandleMPSeriesToggleChange();
				UIToggle.current = null;
			}
		}
	}

	protected void SetTogglesState(UIToggle[] group, bool state)
	{
		foreach (UIToggle uIToggle in group)
		{
			if (uIToggle.gameObject.activeSelf)
			{
				uIToggle.value = state;
				ToggleDataset(uIToggle.name, !state);
			}
		}
	}

	protected void ToggleDataset(string name, bool hidden)
	{
		switch (name)
		{
		case "Toggle_Graph_Cure_Requirement":
			SetDatasetHidden("Cure", "Cure Requirements", hidden);
			break;
		case "Toggle_Graph_Cure_Research":
			SetDatasetHidden("Cure", "Cure Progress", hidden);
			break;
		case "Toggle_Graph_Infectivity":
			SetDatasetHidden("Disease", "Infectivity", hidden);
			break;
		case "Toggle_Graph_Severity":
			SetDatasetHidden("Disease", "Severity", hidden);
			break;
		case "Toggle_Graph_Lethality":
			SetDatasetHidden("Disease", "Lethality", hidden);
			break;
		}
	}

	private void MultiPlayerGraphUpdate(List<Disease> diseases, GameObject insufficientData, List<UILabel> xAxisLabels, List<UILabel> fixedXAxisLabels, GraphRenderer context)
	{
		bool flag = true;
		flag = !(null == CGameManager.game) && diseases.Count >= 2 && diseases[0] != null && null != diseases[1];
		insufficientData.SetActive(!flag);
		if (!flag)
		{
			return;
		}
		Disease forDisease = diseases[0];
		Disease forDisease2 = diseases[1];
		List<GameStats> history = CGameManager.game.GetHistory(forDisease);
		List<GameStats> history2 = CGameManager.game.GetHistory(forDisease2);
		float num = 0f;
		for (int i = 0; i < history.Count; i++)
		{
			if (i == 0 || history[i].cureRequirements > num)
			{
				num = history[i].cureRequirements;
			}
			if (history[i].cureProgress > num)
			{
				num = history[i].cureProgress;
			}
		}
		for (int j = 0; j < history2.Count; j++)
		{
			if (history2[j].cureRequirements > num)
			{
				num = history2[j].cureRequirements;
			}
			if (history2[j].cureProgress > num)
			{
				num = history2[j].cureProgress;
			}
		}
		num = Mathf.Max(num, 1f);
		RecycleStatsContainer(ref p1Processed, history.Count);
		ProcessStats(ref p1Processed, history, num);
		RecycleStatsContainer(ref p2Processed, history2.Count);
		ProcessStats(ref p2Processed, history2, num);
		float[] yData = p1Processed.infected.ToArray();
		float[] yData2 = p2Processed.infected.ToArray();
		float[] yData3 = p1Processed.shared.ToArray();
		float[] yData4 = p1Processed.dead.ToArray();
		Graph graph = graphRenderer.Graphs["MP_Population"];
		graph.Datasets["Healthy"].XData = p1Processed.scale.ToArray();
		graph.Datasets["Healthy"].YData = p1Processed.healthy.ToArray();
		graph.Datasets["P2_Infected"].XData = p2Processed.scale.ToArray();
		graph.Datasets["P2_Infected"].YData = yData2;
		graph.Datasets["Joint_Infected"].XData = p1Processed.scale.ToArray();
		graph.Datasets["Joint_Infected"].YData = yData3;
		graph.Datasets["P1_Infected"].XData = p1Processed.scale.ToArray();
		graph.Datasets["P1_Infected"].YData = yData;
		graph.Datasets["P1_Dead"].XData = p1Processed.scale.ToArray();
		graph.Datasets["P1_Dead"].YData = yData4;
		graph.Valid = graph.Refresh();
		Graph graph2 = graphRenderer.Graphs["MP_P1_Disease"];
		graph2.Datasets["Infectivity"].XData = p1Processed.scale.ToArray();
		graph2.Datasets["Infectivity"].YData = p1Processed.infectivity.ToArray();
		graph2.Datasets["Severity"].XData = p1Processed.scale.ToArray();
		graph2.Datasets["Severity"].YData = p1Processed.severity.ToArray();
		graph2.Datasets["Lethality"].XData = p1Processed.scale.ToArray();
		graph2.Datasets["Lethality"].YData = p1Processed.lethality.ToArray();
		Graph graph3 = graphRenderer.Graphs["MP_P2_Disease"];
		graph3.Datasets["P2Infectivity"].XData = p2Processed.scale.ToArray();
		graph3.Datasets["P2Infectivity"].YData = p2Processed.infectivity.ToArray();
		graph3.Datasets["P2Severity"].XData = p2Processed.scale.ToArray();
		graph3.Datasets["P2Severity"].YData = p2Processed.severity.ToArray();
		graph3.Datasets["P2Lethality"].XData = p2Processed.scale.ToArray();
		graph3.Datasets["P2Lethality"].YData = p2Processed.lethality.ToArray();
		Dataseries.DataRange dataRange = new Dataseries.DataRange();
		foreach (KeyValuePair<string, Dataseries> dataset in graph2.Datasets)
		{
			dataRange.Include(dataset.Value.YRange);
		}
		foreach (KeyValuePair<string, Dataseries> dataset2 in graph3.Datasets)
		{
			dataRange.Include(dataset2.Value.YRange);
		}
		((LineGraph)graph2).yRange = dataRange;
		((LineGraph)graph3).yRange = dataRange;
		graph2.Valid = graph2.Refresh();
		graph3.Valid = graph3.Refresh();
		Graph graph4 = graphRenderer.Graphs["MP_GeneticDominance"];
		graph4.Datasets["Player"].XData = p1Processed.scale.ToArray();
		graph4.Datasets["Player"].YData = p1Processed.geneticDomination.ToArray();
		graph4.Datasets["Enemy"].XData = p2Processed.scale.ToArray();
		graph4.Datasets["Enemy"].YData = p2Processed.geneticDomination.ToArray();
		Graph graph5 = graphRenderer.Graphs["MP_Cure"];
		graph5.Datasets["P1_Cure_Progress"].XData = p1Processed.scale.ToArray();
		graph5.Datasets["P1_Cure_Progress"].YData = p1Processed.cureProgressValues.ToArray();
		graph5.Datasets["P1_Cure_Requirements"].XData = p1Processed.scale.ToArray();
		graph5.Datasets["P1_Cure_Requirements"].YData = p1Processed.cureRequirements.ToArray();
		Graph graph6 = graphRenderer.Graphs["MP_P2_Cure"];
		graph6.Datasets["P2_Cure_Progress"].XData = p2Processed.scale.ToArray();
		graph6.Datasets["P2_Cure_Progress"].YData = p2Processed.cureProgressValues.ToArray();
		graph6.Datasets["P2_Cure_Requirements"].XData = p2Processed.scale.ToArray();
		graph6.Datasets["P2_Cure_Requirements"].YData = p2Processed.cureRequirements.ToArray();
		Dataseries.DataRange dataRange2 = new Dataseries.DataRange();
		foreach (KeyValuePair<string, Dataseries> dataset3 in graph5.Datasets)
		{
			dataRange2.Include(dataset3.Value.YRange);
		}
		foreach (KeyValuePair<string, Dataseries> dataset4 in graph6.Datasets)
		{
			dataRange2.Include(dataset4.Value.YRange);
		}
		((LineGraph)graph5).yRange = dataRange2;
		((LineGraph)graph6).yRange = dataRange2;
		graph5.Valid = graph5.Refresh();
		graph6.Valid = graph6.Refresh();
		int turn = history[history.Count - 1].turn;
		int turn2 = history[0].turn;
		UpdateAxisLabels(turn, turn2, xAxisLabels, fixedXAxisLabels);
	}

	private void RecycleStatsContainer(ref ProcessedStats result, int toSize)
	{
		if (result == null)
		{
			result = new ProcessedStats();
		}
		while (result.scale.Count < toSize)
		{
			result.scale.Add(0f);
			result.cureProgressFullValues.Add(0f);
			result.cureProgressValues.Add(0f);
			result.cureRequirements.Add(0f);
			result.cureRequirementsFullValues.Add(0f);
			result.dead.Add(0f);
			result.healthy.Add(0f);
			result.infected.Add(0f);
			result.infectivity.Add(0f);
			result.lethality.Add(0f);
			result.severity.Add(0f);
			result.zombie.Add(0f);
			result.geneticDomination.Add(0f);
			result.shared.Add(0f);
		}
	}

	private void ProcessStats(ref ProcessedStats result, List<GameStats> stats, float maxRequirements)
	{
		if (stats.Count != 0)
		{
			for (int i = 0; i < stats.Count; i++)
			{
				MPGameStats mPGameStats = (MPGameStats)stats[i];
				result.scale[i] = mPGameStats.turn;
				result.infectivity[i] = Mathf.Clamp(mPGameStats.infectiousness, 0, 200);
				result.severity[i] = Mathf.Clamp(mPGameStats.severity, 0, 200);
				result.lethality[i] = Mathf.Clamp(mPGameStats.lethality, 0, 200);
				result.cureProgressValues[i] = Mathf.FloorToInt(100f * mPGameStats.cureProgress / maxRequirements);
				result.cureProgressFullValues[i] = Mathf.FloorToInt(mPGameStats.cureProgress);
				result.cureRequirements[i] = Mathf.Floor(100f * mPGameStats.cureRequirements / maxRequirements);
				result.cureRequirementsFullValues[i] = Mathf.Floor(mPGameStats.cureRequirements);
				result.geneticDomination[i] = mPGameStats.geneticDomination;
				Population population = new Population(mPGameStats, Population.Type.Multiplayer);
				result.healthy[i] = population.Fudged[Population.Demographic.Healthy];
				result.infected[i] = population.Fudged[Population.Demographic.Infected];
				result.dead[i] = population.Fudged[Population.Demographic.Dead];
				result.shared[i] = population.Fudged[Population.Demographic.Shared];
			}
		}
	}

	private void UpdateAxisLabels(int rangeStart, int rangeEnd, List<UILabel> xAxisLabels, List<UILabel> fixedXAxisLabels)
	{
		foreach (UILabel xAxisLabel in xAxisLabels)
		{
			UnityEngine.Object.Destroy(xAxisLabel);
		}
		float num = 1f / (float)(fixedXAxisLabels.Count - 1);
		int num2 = rangeEnd - rangeStart;
		fixedXAxisLabels[0].gameObject.SetActive(num2 > 1);
		fixedXAxisLabels[fixedXAxisLabels.Count - 1].gameObject.SetActive(num2 > 1);
		for (int i = 1; i < fixedXAxisLabels.Count - 1; i++)
		{
			fixedXAxisLabels[i].gameObject.SetActive(num2 + 1 >= fixedXAxisLabels.Count);
		}
		for (int j = 0; j < fixedXAxisLabels.Count; j++)
		{
			UILabel uILabel = fixedXAxisLabels[j];
			uILabel.text = Mathf.FloorToInt((float)j * num * (float)num2 + 1f).ToString();
		}
	}
}
