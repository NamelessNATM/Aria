// Extracted from Monolith
public class CCountryScreenApe : CCountryScreen
{
	public PieChart apePieChart;

	public UILabel apeChartPopulation;

	public UILabel apeStatsDeadValue;

	public UILabel apeStatsInfectedValue;

	public UILabel apeStatsHealthyValue;

	public UIToggle[] humanAndApeToggle;

	private int currentTab;

	public GameObject apeStatsParent;

	protected bool apeUIVisible;

	public GameObject[] humanAndApeStats;

	public GameObject apeToggleParent;

	public override void Initialise()
	{
		base.Initialise();
		UIToggle[] array = humanAndApeToggle;
		foreach (UIToggle uIToggle in array)
		{
			EventDelegate.Set(uIToggle.onChange, ToggleTab);
		}
		CActionManager instance = CActionManager.instance;
		instance.AddListener("INPUT_APE_TOGGLE", SetHumanApeToggle, base.gameObject);
	}

	public override void Setup()
	{
		base.Setup();
		SetApeUIVisible(b: false, force: true);
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			humanAndApeToggle[currentTab].value = true;
			ToggleTab();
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
				apeChartPopulation.gameObject.SetActive(value: false);
				chartPopulation.gameObject.SetActive(value: true);
				Chart.gameObject.SetActive(value: true);
			}
			if (apeToggleParent != null)
			{
				NGUITools.SetActive(apeToggleParent, b);
			}
			apeStatsParent.gameObject.SetActive(b);
		}
	}

	public override void Refresh()
	{
		SetApeUIVisible(mpLocalDisease.disease.apeEscapeFlag > 0);
		base.Refresh();
	}

	public override void SetStats()
	{
		base.SetStats();
		apeStatsHealthyValue.text = FormatPopulation(mpLocalDisease.apeHealthyPopulation);
		apeStatsInfectedValue.text = FormatPopulation(mpLocalDisease.apeInfectedPopulation);
		apeStatsDeadValue.text = FormatPopulation(mpLocalDisease.apeDeadPopulation);
	}

	public override void SetChart()
	{
		base.SetChart();
		float[] factors = new float[4] { mpLocalDisease.apeHealthyPopulation, mpLocalDisease.apeInfectedPopulation, mpLocalDisease.apeDeadPopulation, 0f };
		apePieChart.SetFactors(factors);
		float num = mpLocalDisease.apeHealthyPopulation + mpLocalDisease.apeInfectedPopulation + mpLocalDisease.apeDeadPopulation;
		apeChartPopulation.text = num.ToString();
	}

	public void HumanTab()
	{
		humanAndApeToggle[0].value = true;
	}

	public void ApeTab()
	{
		humanAndApeToggle[1].value = true;
	}

	private void SetHumanApeToggle(CActionManager.ActionType type)
	{
		Disease disease = CNetworkManager.network.LocalPlayerInfo.disease;
		if (type == CActionManager.ActionType.START && disease.apeEscapeFlag > 0)
		{
			if (humanAndApeToggle[1].value)
			{
				HumanTab();
			}
			else
			{
				ApeTab();
			}
		}
	}

	public void PreviousTab(CActionManager.ActionType actionType)
	{
		if (actionType == CActionManager.ActionType.START)
		{
			currentTab--;
			if (currentTab < 0)
			{
				currentTab = humanAndApeToggle.Length - 1;
			}
			humanAndApeToggle[currentTab].value = true;
		}
	}

	public void NextTab(CActionManager.ActionType actionType)
	{
		if (actionType == CActionManager.ActionType.START)
		{
			currentTab++;
			if (currentTab >= humanAndApeToggle.Length)
			{
				currentTab = 0;
			}
			humanAndApeToggle[currentTab].value = true;
		}
	}

	public void ToggleTab()
	{
		if (UIToggle.current != null)
		{
			switch (UIToggle.current.name)
			{
			default:
			{
				int num;
				if (num == 1)
				{
					currentTab = 1;
				}
				else
				{
					currentTab = 0;
				}
				break;
			}
			case "Button_Graph_Toggle_Infected":
				currentTab = 0;
				break;
			}
		}
		switch (currentTab)
		{
		case 0:
			apePieChart.gameObject.SetActive(value: false);
			Chart.gameObject.SetActive(value: true);
			chartPopulation.gameObject.SetActive(value: true);
			apeChartPopulation.gameObject.SetActive(value: false);
			humanAndApeStats[0].SetActive(value: true);
			humanAndApeStats[1].SetActive(value: false);
			break;
		case 1:
			apePieChart.gameObject.SetActive(value: true);
			Chart.gameObject.SetActive(value: false);
			chartPopulation.gameObject.SetActive(value: false);
			apeChartPopulation.gameObject.SetActive(value: true);
			humanAndApeStats[0].SetActive(value: false);
			humanAndApeStats[1].SetActive(value: true);
			break;
		}
	}
}
