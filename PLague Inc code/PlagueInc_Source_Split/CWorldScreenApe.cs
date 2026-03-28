// Extracted from Monolith
public class CWorldScreenApe : CWorldScreen
{
	public PieChart humanPieChart;

	public GameObject humanCountryContainer;

	public PieChart apePieChart;

	public UIToggle[] humanAndApeToggle;

	public int currentTab;

	public UILabel apeChartTotal;

	public GameObject apeCountryContainer;

	private List<StatusLabel> apeStatusBuffer;

	public GameObject apeStatusContents;

	public UIScrollBar apeStatusScroll;

	public UIGrid apeStatusGrid;

	public UILabel apeStatsDeadValue;

	public UILabel apeStatsInfectedValue;

	public UILabel apeStatsHealthyValue;

	public GameObject apeToggleParent;

	public GameObject[] humanAndApeStats;

	public GameObject[] humanAndApeCountryStateIcons;

	private bool apeUIVisible;

	public override void Initialise()
	{
		base.Initialise();
		for (int i = 0; i < humanAndApeToggle.Length; i++)
		{
			int a = i;
			EventDelegate.Set(humanAndApeToggle[i].onChange, delegate
			{
				ToggleTab(a);
			});
		}
		CActionManager cActionManager = CActionManager.instance;
		cActionManager.AddListener("INPUT_APE_TOGGLE", SetHumanApeToggle, base.gameObject);
	}

	public override void Setup()
	{
		base.Setup();
		SetApeUIVisible(b: false, force: true);
		ToggleTab(0);
	}

	public override void SetActive(bool b)
	{
		if (World.instance != null)
		{
			apeStatusScroll.value = 0f;
			if (apeStatusBuffer == null)
			{
				apeStatusBuffer = new List<StatusLabel>();
				Transform parent = apeStatusGrid.transform;
				int count = World.instance.countries.Count;
				UIPanel component = StatusContents.GetComponent<UIPanel>();
				for (int i = 0; i < count; i++)
				{
					StatusLabel statusLabel = UnityEngine.Object.Instantiate(statusTemplate);
					statusLabel.transform.parent = parent;
					statusLabel.transform.localScale = Vector3.one;
					statusLabel.transform.localPosition = Vector3.zero;
					for (int j = 0; j < statusLabel.cursorAnchors.Length; j++)
					{
						statusLabel.cursorAnchors[j].panel = component;
					}
					apeStatusBuffer.Add(statusLabel);
				}
			}
		}
		base.SetActive(b);
		if (b)
		{
			humanAndApeToggle[currentTab].value = true;
		}
	}

	private void SetHumanApeToggle(CActionManager.ActionType type)
	{
		Disease disease = CNetworkManager.network.LocalPlayerInfo.disease;
		if (type == CActionManager.ActionType.START && disease.apeEscapeFlag > 0)
		{
			currentTab++;
			if (currentTab >= humanAndApeToggle.Length)
			{
				currentTab = 0;
			}
			humanAndApeToggle[currentTab].value = true;
		}
	}

	public void ToggleTab(int id)
	{
		if (!(UIToggle.current != null) || UIToggle.current.value)
		{
			currentTab = id;
			switch (currentTab)
			{
			case 0:
				Chart = humanPieChart;
				apePieChart.gameObject.SetActive(value: false);
				humanPieChart.gameObject.SetActive(value: true);
				ChartTotal.gameObject.SetActive(value: true);
				apeChartTotal.gameObject.SetActive(value: false);
				humanCountryContainer.gameObject.SetActive(value: true);
				apeCountryContainer.gameObject.SetActive(value: false);
				humanAndApeStats[0].SetActive(value: true);
				humanAndApeStats[1].SetActive(value: false);
				humanAndApeCountryStateIcons[0].SetActive(value: true);
				humanAndApeCountryStateIcons[1].SetActive(value: false);
				StatusScroll.ForceUpdate();
				StatusGrid.Reposition();
				break;
			case 1:
				Chart = apePieChart;
				apePieChart.gameObject.SetActive(value: true);
				humanPieChart.gameObject.SetActive(value: false);
				ChartTotal.gameObject.SetActive(value: false);
				apeChartTotal.gameObject.SetActive(value: true);
				humanCountryContainer.gameObject.SetActive(value: false);
				apeCountryContainer.gameObject.SetActive(value: true);
				humanAndApeStats[0].SetActive(value: false);
				humanAndApeStats[1].SetActive(value: true);
				humanAndApeCountryStateIcons[0].SetActive(value: false);
				humanAndApeCountryStateIcons[1].SetActive(value: true);
				apeStatusScroll.ForceUpdate();
				apeStatusGrid.Reposition();
				break;
			}
			if (base.gameObject.activeSelf)
			{
				MiniMapController.instance.RefreshFilters();
			}
		}
	}

	public void SetApeUIVisible(bool b, bool force = false)
	{
		if (b != apeUIVisible || force)
		{
			apeUIVisible = b;
			if (!b)
			{
				apePieChart.gameObject.SetActive(value: false);
				apeChartTotal.gameObject.SetActive(value: false);
				humanPieChart.gameObject.SetActive(value: true);
				ChartTotal.gameObject.SetActive(value: true);
				NGUITools.SetActive(humanCountryContainer, state: true);
				NGUITools.SetActive(apeCountryContainer, state: false);
			}
			NGUITools.SetActive(apeToggleParent, b);
		}
	}

	public override void Refresh()
	{
		base.Refresh();
		Disease disease = CNetworkManager.network.LocalPlayerInfo.disease;
		SetApeUIVisible(disease.apeEscapeFlag > 0);
		long apeTotalPopulation = World.instance.apeTotalPopulation;
		long currentTotalInfectedApes = disease.GetCurrentTotalInfectedApes();
		long currentTotalDeadApes = disease.GetCurrentTotalDeadApes();
		apeTotalPopulation -= currentTotalInfectedApes + currentTotalDeadApes;
		SetApeStats(apeTotalPopulation, currentTotalInfectedApes, currentTotalDeadApes);
		List<Country> list = new List<Country>();
		List<Country> list2 = new List<Country>();
		List<Country> list3 = new List<Country>();
		List<Country> countries = World.instance.countries;
		int count = countries.Count;
		for (int i = 0; i < count; i++)
		{
			Country country = countries[i];
			LocalDisease localDisease = country.GetLocalDisease(disease);
			if (localDisease != null && localDisease.apeInfectedPopulation > 0)
			{
				list2.Add(countries[i]);
			}
			else if (localDisease.apeHealthyPopulation > 0)
			{
				list.Add(countries[i]);
			}
			else
			{
				list3.Add(countries[i]);
			}
		}
		SetWorldApeStatus(list, list2, list3);
	}

	public override void GraphExpandClick()
	{
		CUIManager.instance.OpenGraphScreen("Population");
	}

	public override void SetChart(Disease disease)
	{
		base.SetChart(disease);
		float[] factors = new float[3] { disease.apeTotalHealthy, disease.apeTotalInfected, disease.apeTotalDead };
		apePieChart.SetFactors(factors);
		apeChartTotal.text = World.instance.apeTotalPopulation.ToString();
	}

	public void SetApeStats(long wildApeGlobal, long intelligentApeGlobal, long deadApeGlobal)
	{
		apeStatsHealthyValue.text = wildApeGlobal.ToString();
		apeStatsInfectedValue.text = intelligentApeGlobal.ToString();
		apeStatsDeadValue.text = deadApeGlobal.ToString();
	}

	public void SetWorldApeStatus(List<Country> healthyCountries, List<Country> infectedCountries, List<Country> deadCountries)
	{
		int num = ((healthyCountries.Count <= infectedCountries.Count) ? infectedCountries.Count : healthyCountries.Count);
		if (deadCountries.Count > num)
		{
			num = deadCountries.Count;
		}
		int count = apeStatusBuffer.Count;
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < count; i++)
		{
			StatusLabel statusLabel = apeStatusBuffer[i];
			if (i >= num)
			{
				statusLabel.gameObject.SetActive(value: false);
				continue;
			}
			statusLabel.gameObject.SetActive(value: true);
			Country healthy = ((i >= healthyCountries.Count) ? null : healthyCountries[i]);
			Country infected = ((i >= infectedCountries.Count) ? null : infectedCountries[i]);
			Country dead = ((i >= deadCountries.Count) ? null : deadCountries[i]);
			statusLabel.SetCountries(healthy, infected, dead, i % 2 == 0, apes: true);
			zero.y = i * -34;
			statusLabel.transform.localPosition = zero;
		}
		apeStatusScroll.ForceUpdate();
		apeStatusGrid.Reposition();
	}
}
