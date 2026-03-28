// Extracted from Monolith
public class CGraphScreen : SinglePlayerGraphScreen
{
	[Header("UI Elements")]
	public UILabel mainTitle;

	public UIButton buttonExit;

	[Header("Multiplayer Toggle Buttons")]
	[SerializeField]
	protected UIToggle[] mpToggleButtons;

	[SerializeField]
	protected UIToggle[] mpPopulationToggles;

	[SerializeField]
	protected UIToggle[] mpP1DiseaseToggles;

	[SerializeField]
	protected UIToggle[] mpP2DiseaseToggles;

	[SerializeField]
	protected UIToggle[] mpCureToggles;

	[SerializeField]
	protected UIToggle[] mpP2CureToggles;

	[SerializeField]
	[Header("Multiplayer Toggle Button Groups")]
	protected PanelSizeToggle mpPopulationToggle;

	[SerializeField]
	protected PanelSizeToggle mpP1DiseaseToggle;

	[SerializeField]
	protected PanelSizeToggle mpP2DiseaseToggle;

	[SerializeField]
	protected PanelSizeToggle mpCureToggle;

	[SerializeField]
	protected PanelSizeToggle mpP2CureToggle;

	[SerializeField]
	[Header("Multiplayer side panel Items (top level elements)")]
	protected GameObject[] MultiPlayerRootElements;

	private ProcessedStats p1Processed;

	private ProcessedStats p2Processed;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(buttonExit.onClick, ExitScreen);
		CActionManager.instance.AddListener("INPUT_EXIT", DoExit, base.gameObject);
		CActionManager.instance.AddListener("INPUT_GOBACK", DoExit, base.gameObject);
		UIToggle[] array = mpToggleButtons;
		foreach (UIToggle uIToggle in array)
		{
			uIToggle.onChange.Clear();
			EventDelegate.Add(uIToggle.onChange, HandleMPSeriesToggleChange);
		}
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b && CGameManager.IsMultiplayerGame)
		{
			SetTogglesState(mpToggleButtons);
			RefreshData();
		}
	}

	protected override void ResetGraphs()
	{
		base.ResetGraphs();
		p1Processed = null;
		p2Processed = null;
	}

	public override void SetGraphExclusive(string graph)
	{
		DoLazyGraphInit();
		SetTogglesState(mpToggleButtons, state: false);
		SetTogglesState(toggleButtons, state: false);
		string text = graph;
		if (graph == "Population" && CGameManager.IsMultiplayerGame)
		{
			text = "MP_Population";
		}
		else if (graph == "Disease" && CGameManager.IsMultiplayerGame)
		{
			text = "MP_P1_Disease";
		}
		else if (graph == "Cure" && CGameManager.IsMultiplayerGame)
		{
			text = "MP_Cure";
		}
		UIToggle[] toggles = base.GraphToggles[text];
		SetWholeGraphVisible(text, visible: true, toggles);
		if (text == "MP_P1_Disease")
		{
			SetWholeGraphVisible("MP_P2_Disease", visible: true, base.GraphToggles["MP_P2_Disease"]);
		}
		if (CGameManager.IsMultiplayerGame)
		{
			mpPopulationToggle.SetOpen(b: true);
			mpP1DiseaseToggle.SetOpen(b: true);
			mpP2DiseaseToggle.SetOpen(b: true);
			mpCureToggle.SetOpen(b: true);
			mpP2CureToggle.SetOpen(b: true);
		}
		else
		{
			apePopulationToggle.SetOpen(b: true);
			populationToggle.SetOpen(b: true);
			diseaseToggle.SetOpen(b: true);
			cureToggle.SetOpen(b: true);
		}
		RefreshData();
	}

	protected override void DoLazyGraphInit()
	{
		if (!graphsInitialised)
		{
			if (CGameManager.IsMultiplayerGame)
			{
				InitMultiPlayerGraphs();
			}
			else
			{
				InitSinglePlayerGraphs();
			}
			GameObject[] array = rootElements;
			foreach (GameObject gameObject in array)
			{
				gameObject.SetActive(!CGameManager.IsMultiplayerGame);
			}
			GameObject[] multiPlayerRootElements = MultiPlayerRootElements;
			foreach (GameObject gameObject2 in multiPlayerRootElements)
			{
				gameObject2.SetActive(CGameManager.IsMultiplayerGame);
			}
			graphsInitialised = true;
		}
	}

	protected override void RefreshData()
	{
		Disease disease = null;
		Disease item = null;
		if (CGameManager.IsVersusMPGame)
		{
			MultiplayerGame multiplayerGame = (MultiplayerGame)CGameManager.game;
			disease = (MPDisease)multiplayerGame.GetMyDisease();
			item = (MPDisease)multiplayerGame.GetTheirDisease();
		}
		else if (CGameManager.IsCoopMPGame)
		{
			CooperativeGame cooperativeGame = (CooperativeGame)CGameManager.game;
			disease = (CoopDisease)cooperativeGame.GetMyDisease();
			item = (CoopDisease)cooperativeGame.GetTheirDisease();
		}
		else
		{
			disease = CGameManager.localPlayerInfo.disease;
		}
		bool flag = disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU;
		bool active = disease.diseaseType == Disease.EDiseaseType.NECROA;
		zombieToggleContainer.SetActive(active);
		apeToggleContainer.SetActive(flag);
		apePopulationToggle.gameObject.SetActive(flag);
		apePopulationToggle.SetOpen(flag);
		if (CGameManager.IsMultiplayerGame)
		{
			graphRenderer.RefreshData(new List<Disease> { disease, item }, MultiPlayerGraphUpdate);
		}
		else
		{
			graphRenderer.RefreshData(new List<Disease> { disease }, base.SinglePlayerGraphUpdate);
		}
		if (populationToggle.IsOpen)
		{
			populationToggle.SetOpen(b: true);
		}
	}

	private void ExitScreen()
	{
		CUIManager.instance.GoBack();
	}

	private void DoExit(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			CUIManager.instance.GoBack();
		}
	}

	protected void InitMultiPlayerGraphs()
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
		UIToggle[] array = new UIToggle[populationToggles.Length + mpPopulationToggles.Length];
		populationToggles.CopyTo(array, 0);
		mpPopulationToggles.CopyTo(array, populationToggles.Length);
		base.GraphToggles["MP_Population"] = array;
		graphRenderer.AddGraph("MP_P1_Disease", graphRenderer.lineGraphPrefab, new Dictionary<string, Color>
		{
			{ "Infectivity", infectivityColor },
			{ "Severity", severityColor },
			{ "Lethality", lethalityColor }
		});
		base.GraphToggles["MP_P1_Disease"] = mpP1DiseaseToggles;
		graphRenderer.AddGraph("MP_P2_Disease", graphRenderer.lineGraphPrefab, new Dictionary<string, Color>
		{
			{ "P2Infectivity", p2infectivityColor },
			{ "P2Severity", p2severityColor },
			{ "P2Lethality", p2lethalityColor }
		});
		base.GraphToggles["MP_P2_Disease"] = mpP2DiseaseToggles;
		graphRenderer.AddGraph("MP_GeneticDominance", graphRenderer.lineGraphPrefab, new Dictionary<string, Color>
		{
			{ "Player", infectivityColor },
			{ "Enemy", severityColor }
		});
		base.GraphToggles["MP_GeneticDominance"] = diseaseToggles;
		graphRenderer.AddGraph("MP_Cure", graphRenderer.lineGraphPrefab, new Dictionary<string, Color>
		{
			{ "P1_Cure_Progress", P1cureProgressColor },
			{ "P1_Cure_Requirements", P1cureRequirementColor }
		});
		base.GraphToggles["MP_Cure"] = mpCureToggles;
		graphRenderer.AddGraph("MP_P2_Cure", graphRenderer.lineGraphPrefab, new Dictionary<string, Color>
		{
			{ "P2_Cure_Progress", P2cureProgressColor },
			{ "P2_Cure_Requirements", P2cureRequirementColor }
		});
		base.GraphToggles["MP_P2_Cure"] = mpP2CureToggles;
	}

	private void HandleMPSeriesToggleChange()
	{
		string text = UIToggle.current.name;
		string text2 = UIToggle.current.transform.parent.name;
		string text3 = UIToggle.current.transform.parent.parent.parent.name;
		bool value = UIToggle.current.value;
		if (text == "Toggle_Graph_Population_Healthy" || (text == "Toggle_Graph_Population_Infected" && text2 == "01 Graph_Data_P1_Population_Infected") || (text == "Toggle_Graph_Population_Infected" && text2 == "02 Graph_Data_P2_Population_Infected") || (text == "Toggle_Graph_Population_Infected" && text2 == "03 Graph_Data_Joint_Infected") || (text == "Toggle_Graph_Population_Dead" && text2 == "04 Graph_Data_P1_Disease_Dead") || (text == "Toggle_Graph_Population_Dead" && text2 == "05 Graph_Data_P2_Disease_Dead") || text == "Toggle_Graph_Population_Zombie")
		{
			SetWholeGraphVisible("MP_Population", value, mpPopulationToggles);
		}
		else if (text3 == "2MP_Graph_P1_Disease_Data")
		{
			SetWholeGraphVisible("MP_P1_Disease", value, mpP1DiseaseToggles);
		}
		else if (text3 == "3MP_Graph_P2_Disease_Data")
		{
			SetWholeGraphVisible("MP_P2_Disease", value, mpP2DiseaseToggles);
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
			SetWholeGraphVisible("MP_Cure", value, mpCureToggles);
		}
		else if (text3 == "6MP_Graph_P2_Cure_Data")
		{
			SetWholeGraphVisible("MP_P2_Cure", value, mpP2CureToggles);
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

	private void MultiPlayerGraphUpdate(List<Disease> diseases, GameObject insufficientData, List<UILabel> xAxisLabels, List<UILabel> fixedXAxisLabels, GraphRenderer context)
	{
		bool flag = true;
		flag = CGameManager.game == null || diseases.Count < 2 || diseases[0] == null || diseases[1] == null;
		insufficientData.SetActive(flag);
		if (flag)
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
		ProcessStats(ref p1Processed, history, num, Population.Type.Multiplayer);
		RecycleStatsContainer(ref p2Processed, history2.Count);
		ProcessStats(ref p2Processed, history2, num, Population.Type.Multiplayer);
		float[] yData = p1Processed.infected.ToArray();
		float[] yData2 = p2Processed.infected.ToArray();
		float[] yData3 = p1Processed.shared.ToArray();
		List<float> list = new List<float>();
		for (int k = 0; k < p1Processed.dead.Count; k++)
		{
			list.Add(p1Processed.dead[k] + p2Processed.dead[k]);
		}
		Graph graph = graphRenderer.Graphs["MP_Population"];
		graph.Datasets["Healthy"].XData = p1Processed.scale.ToArray();
		graph.Datasets["Healthy"].YData = p1Processed.healthy.ToArray();
		graph.Datasets["P1_Dead"].XData = p1Processed.scale.ToArray();
		graph.Datasets["P1_Dead"].YData = list.ToArray();
		graph.Datasets["P1_Infected"].XData = p1Processed.scale.ToArray();
		graph.Datasets["P1_Infected"].YData = yData;
		graph.Datasets["P2_Infected"].XData = p2Processed.scale.ToArray();
		graph.Datasets["P2_Infected"].YData = yData2;
		graph.Datasets["Joint_Infected"].XData = p1Processed.scale.ToArray();
		graph.Datasets["Joint_Infected"].YData = yData3;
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
		bool flag2 = false;
		foreach (Graph value in context.Graphs.Values)
		{
			flag2 = flag2 || value.Valid;
		}
		insufficientData.SetActive(!flag2);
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
			result.shared.Add(0f);
			result.geneticDomination.Add(0f);
		}
	}

	private void ProcessStats(ref ProcessedStats result, List<GameStats> stats, float maxRequirements, Population.Type type)
	{
		if (stats.Count == 0)
		{
			return;
		}
		for (int i = 0; i < stats.Count; i++)
		{
			GameStats gameStats = stats[i];
			result.scale[i] = gameStats.turn;
			result.infectivity[i] = Mathf.Clamp(gameStats.infectiousness, 0, 200);
			result.severity[i] = Mathf.Clamp(gameStats.severity, 0, 200);
			result.lethality[i] = Mathf.Clamp(gameStats.lethality, 0, 200);
			result.cureProgressValues[i] = Mathf.FloorToInt(100f * gameStats.cureProgress / maxRequirements);
			result.cureProgressFullValues[i] = Mathf.FloorToInt(gameStats.cureProgress);
			result.cureRequirements[i] = Mathf.Floor(100f * gameStats.cureRequirements / maxRequirements);
			result.cureRequirementsFullValues[i] = Mathf.Floor(gameStats.cureRequirements);
			result.geneticDomination[i] = gameStats.geneticDomination;
			switch (type)
			{
			case Population.Type.Standard:
			case Population.Type.Necroa:
			{
				Population population2 = new Population(gameStats, type);
				result.healthy[i] = population2.Fudged[Population.Demographic.Healthy];
				result.infected[i] = population2.Fudged[Population.Demographic.Infected];
				result.zombie[i] = population2.Fudged[Population.Demographic.Zombie];
				result.dead[i] = population2.Fudged[Population.Demographic.Dead];
				break;
			}
			case Population.Type.Multiplayer:
			{
				Population population = new Population(gameStats, type);
				result.healthy[i] = population.Fudged[Population.Demographic.Healthy];
				result.infected[i] = population.Fudged[Population.Demographic.Infected];
				result.dead[i] = population.Fudged[Population.Demographic.Dead];
				result.shared[i] = population.Fudged[Population.Demographic.Shared];
				break;
			}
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
