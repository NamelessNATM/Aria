// Extracted from Monolith
public class SinglePlayerGraphScreen : BaseGraphScreen
{
	[SerializeField]
	[Header("Ape-specific Toggles")]
	protected UIToggle[] apePopulationToggles;

	[SerializeField]
	protected GameObject apeToggleContainer;

	[SerializeField]
	protected PanelSizeToggle apePopulationToggle;

	protected bool showPopulation;

	protected bool showApePopulation;

	protected bool graphsInitialised;

	public override void Setup()
	{
		graphsInitialised = false;
		ResetGraphs();
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			DoLazyGraphInit();
			RefreshData();
		}
	}

	protected override void ResetGraphs()
	{
		graphRenderer.ResetGraphs();
	}

	public virtual void SetGraphExclusive(string graph)
	{
		DoLazyGraphInit();
		SetTogglesState(toggleButtons, state: false);
		SetTogglesState(base.GraphToggles[graph], state: true);
		apePopulationToggle.SetOpen(b: true);
		populationToggle.SetOpen(b: true);
		diseaseToggle.SetOpen(b: true);
		cureToggle.SetOpen(b: true);
		RefreshData();
	}

	public void OnGraphToggle()
	{
		ToggleDataset(UIToggle.current.name, !UIToggle.current.value);
	}

	public void TogglePopulation()
	{
		bool value = UIToggle.current.value;
		SetWholeGraphVisible("Population", value, populationToggles);
		SetWholeGraphVisible("Ape Population", !value, apePopulationToggles);
	}

	public void ToggleApePopulation()
	{
		bool value = UIToggle.current.value;
		SetWholeGraphVisible("Ape Population", value, apePopulationToggles);
		SetWholeGraphVisible("Population", !value, populationToggles);
	}

	public void ToggleDisease()
	{
		SetTogglesState(diseaseToggles, UIToggle.current.value);
	}

	public void ToggleCure()
	{
		SetTogglesState(cureToggles, UIToggle.current.value);
	}

	protected virtual void DoLazyGraphInit()
	{
		if (!graphsInitialised)
		{
			InitSinglePlayerGraphs();
			GameObject[] array = rootElements;
			foreach (GameObject gameObject in array)
			{
				gameObject.SetActive(!CGameManager.IsMultiplayerGame);
			}
			graphsInitialised = true;
		}
	}

	protected virtual void RefreshData()
	{
		Disease disease = CGameManager.localPlayerInfo.disease;
		bool flag = disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU;
		bool active = disease.diseaseType == Disease.EDiseaseType.NECROA;
		zombieToggleContainer.SetActive(active);
		apeToggleContainer.SetActive(flag);
		apePopulationToggle.gameObject.SetActive(flag);
		apePopulationToggle.SetOpen(flag);
		graphRenderer.RefreshData(new List<Disease> { disease }, SinglePlayerGraphUpdate);
	}

	protected void InitSinglePlayerGraphs()
	{
		base.GraphToggles = new Dictionary<string, UIToggle[]>();
		graphRenderer.SetLabels("Time", string.Empty);
		graphRenderer.AddGraph("Population", graphRenderer.areaGraphPrefab, new Dictionary<string, Color>
		{
			{ "Dead", deadColor },
			{ "Zombies", zombieColor },
			{ "Infected", infectedColor },
			{ "Healthy", healthyColor }
		});
		base.GraphToggles["Population"] = populationToggles;
		graphRenderer.AddGraph("Ape Population", graphRenderer.areaGraphPrefab, new Dictionary<string, Color>
		{
			{ "Dead", deadApeColor },
			{ "Intelligent", infectedApeColor },
			{ "Wild", healthyApeColor }
		});
		base.GraphToggles["Ape Population"] = apePopulationToggles;
		graphRenderer.AddGraph("Cure", graphRenderer.lineGraphPrefab, new Dictionary<string, Color>
		{
			{ "Cure Progress", P1cureProgressColor },
			{ "Cure Requirements", P1cureRequirementColor }
		});
		base.GraphToggles["Cure"] = cureToggles;
		graphRenderer.AddGraph("Disease", graphRenderer.lineGraphPrefab, new Dictionary<string, Color>
		{
			{ "Lethality", lethalityColor },
			{ "Severity", severityColor },
			{ "Infectivity", infectivityColor }
		});
		base.GraphToggles["Disease"] = diseaseToggles;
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

	protected void SinglePlayerGraphUpdate(List<Disease> diseases, GameObject insufficientData, List<UILabel> xAxisLabels, List<UILabel> fixedXAxisLabels, GraphRenderer context)
	{
		Disease disease = diseases[0];
		if (CGameManager.game == null || disease == null)
		{
			insufficientData.SetActive(value: true);
			return;
		}
		List<GameStats> history = CGameManager.game.GetHistory(disease);
		if (history.Count == 0)
		{
			return;
		}
		float[] array = new float[history.Count];
		float[] array2 = new float[history.Count];
		float[] array3 = new float[history.Count];
		float[] array4 = new float[history.Count];
		float[] array5 = new float[history.Count];
		float[] array6 = new float[history.Count];
		float[] array7 = new float[history.Count];
		float[] array8 = new float[history.Count];
		float[][] array9 = new float[4][];
		float[][] array10 = new float[3][];
		for (int i = 0; i < array9.Length; i++)
		{
			array9[i] = new float[history.Count];
		}
		for (int j = 0; j < array10.Length; j++)
		{
			array10[j] = new float[history.Count];
		}
		float num = 0f;
		for (int k = 0; k < history.Count; k++)
		{
			if (k == 0 || history[k].cureRequirements > num)
			{
				num = history[k].cureRequirements;
			}
			if (history[k].cureProgress > num)
			{
				num = history[k].cureProgress;
			}
		}
		num = Mathf.Max(num, 1f);
		foreach (UILabel xAxisLabel in xAxisLabels)
		{
			UnityEngine.Object.Destroy(xAxisLabel);
		}
		float num2 = 1f / (float)(fixedXAxisLabels.Count - 1);
		int num3 = history[history.Count - 1].turn - history[0].turn;
		fixedXAxisLabels[0].gameObject.SetActive(num3 > 1);
		fixedXAxisLabels[fixedXAxisLabels.Count - 1].gameObject.SetActive(num3 > 1);
		for (int l = 1; l < fixedXAxisLabels.Count - 1; l++)
		{
			fixedXAxisLabels[l].gameObject.SetActive(num3 + 1 >= fixedXAxisLabels.Count);
		}
		for (int m = 0; m < fixedXAxisLabels.Count; m++)
		{
			UILabel uILabel = fixedXAxisLabels[m];
			uILabel.text = Mathf.FloorToInt((float)m * num2 * (float)num3 + 1f).ToString();
		}
		for (int n = 0; n < history.Count; n++)
		{
			GameStats gameStats = history[n];
			array[n] = gameStats.turn;
			array2[n] = Mathf.Clamp(gameStats.infectiousness, 0, 200);
			array3[n] = Mathf.Clamp(gameStats.severity, 0, 200);
			array4[n] = Mathf.Clamp(gameStats.lethality, 0, 200);
			array5[n] = Mathf.FloorToInt(100f * gameStats.cureProgress / num);
			array7[n] = Mathf.FloorToInt(gameStats.cureProgress);
			array6[n] = Mathf.Floor(100f * gameStats.cureRequirements / num);
			array8[n] = Mathf.Floor(gameStats.cureRequirements);
			Population population = new Population(gameStats, Population.Type.Necroa);
			Population population2 = new Population(gameStats, Population.Type.Simian);
			array9[0][n] = population.Fudged[Population.Demographic.Healthy];
			array9[1][n] = population.Fudged[Population.Demographic.Infected];
			array9[2][n] = population.Fudged[Population.Demographic.Zombie];
			array9[3][n] = population.Fudged[Population.Demographic.Dead];
			array10[0][n] = population2.Fudged[Population.Demographic.ApeWild];
			array10[1][n] = population2.Fudged[Population.Demographic.ApeIntelligent];
			array10[2][n] = population2.Fudged[Population.Demographic.ApeDead];
		}
		bool flag = disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU;
		context.UpdateGraph("Population", array, new Dictionary<string, float[]>
		{
			{
				"Healthy",
				array9[0]
			},
			{
				"Infected",
				array9[1]
			},
			{
				"Zombies",
				array9[2]
			},
			{
				"Dead",
				array9[3]
			}
		});
		if (flag)
		{
			context.UpdateGraph("Ape Population", array, new Dictionary<string, float[]>
			{
				{
					"Wild",
					array10[0]
				},
				{
					"Intelligent",
					array10[1]
				},
				{
					"Dead",
					array10[2]
				}
			});
		}
		context.UpdateGraph("Cure", array, new Dictionary<string, float[]>
		{
			{ "Cure Progress", array5 },
			{ "Cure Requirements", array6 }
		});
		context.UpdateGraph("Disease", array, new Dictionary<string, float[]>
		{
			{ "Severity", array3 },
			{ "Lethality", array4 },
			{ "Infectivity", array2 }
		});
		bool flag2 = false;
		foreach (Graph value in context.Graphs.Values)
		{
			flag2 = flag2 || value.Valid;
		}
		insufficientData.SetActive(!flag2);
	}
}
