// Extracted from Monolith
public class CWorldScreenMP : CWorldScreen
{
	[Header("MP Stats")]
	public UILabel statsInfectedValueP1;

	public UILabel statsDeadValueP1;

	public UILabel statsInfectedValueP2;

	public UILabel statsDeadValueP2;

	public new static CWorldScreenMP instance;

	[Header("Other")]
	public UIButton minimapStateToggle;

	public UIButton stateToggle;

	public GameObject stateToggleP1;

	public GameObject stateToggleP2;

	public GameObject stateToggleBoth;

	public GameObject minimapStateToggleP1;

	public GameObject minimapStateToggleP2;

	public GameObject minimapStateToggleBoth;

	private int stateToggleState = -1;

	private bool isIgnoreToggling;

	[Header("Testing")]
	public bool testMode;

	public float debugHealthy;

	public float debugUnknown;

	public float debugD1Infected;

	public float debugD2Infected;

	public float debugSharedInfected;

	public float debugDead;

	protected override void Awake()
	{
		instance = this;
	}

	public override void Initialise()
	{
		base.Initialise();
		CActionManager.instance.AddListener("INPUT_MINIMAP_SWITCH", HotkeyToggleEnemy, base.gameObject);
		CActionManager.instance.AddListener("SC_INPUT_TAB_LEFT", ToggleCountryListLeftAction, base.gameObject);
		CActionManager.instance.AddListener("SC_INPUT_TAB_RIGHT", ToggleCountryListRightAction, base.gameObject);
		EventDelegate.Add(stateToggle.onClick, ToggleCountryListRight);
		EventDelegate.Add(minimapStateToggle.onClick, ToggleCountryListRight);
		stateToggle.gameObject.SetActive(value: true);
		minimapStateToggle.gameObject.SetActive(value: true);
	}

	private void HotkeyToggleEnemy(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			ToggleCountryListRight();
		}
	}

	private void ToggleCountryListRightAction(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			ToggleCountryListRight();
		}
	}

	private void ToggleCountryListLeftAction(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			ToggleCountryListLeft();
		}
	}

	private void ToggleCountryListRight()
	{
		stateToggleState++;
		if (stateToggleState > ((!CGameManager.IsCoopMPGame) ? 2 : 3))
		{
			stateToggleState = 1;
		}
		SetCountryList();
	}

	private void ToggleCountryListLeft()
	{
		stateToggleState--;
		if (stateToggleState < 1)
		{
			stateToggleState = ((!CGameManager.IsCoopMPGame) ? 2 : 3);
		}
		SetCountryList();
	}

	public override void OnGameStarted()
	{
		UnityEngine.Debug.Log("CWorldScreenMP_____________________________________  OnGameStarted:");
		base.OnGameStarted();
		stateToggle.gameObject.SetActive(value: true);
		minimapStateToggle.gameObject.SetActive(value: true);
		stateToggleState = ((!CGameManager.IsCoopMPGame) ? 1 : 3);
		SetCountryList();
	}

	public override void SetCountryList()
	{
		UnityEngine.Debug.Log("CWorldScreenMP_____________________________________  SetCountryList: - stateToggleState:" + stateToggleState);
		IPlayerInfo localPlayerInfo = CNetworkManager.network.LocalPlayerInfo;
		if (localPlayerInfo == null)
		{
			return;
		}
		Disease disease = null;
		bool isCoopMPGame = CGameManager.IsCoopMPGame;
		if (stateToggleState <= 0 || stateToggleState > 3)
		{
			stateToggleState = ((!CGameManager.IsCoopMPGame) ? 1 : 3);
		}
		if (stateToggleState == 1)
		{
			disease = localPlayerInfo.disease;
			StatusInfectedSprite.spriteName = "Hex_Infected";
		}
		else if (stateToggleState == 2)
		{
			disease = ((localPlayerInfo.disease != World.instance.diseases[0]) ? World.instance.diseases[0] : World.instance.diseases[1]);
			StatusInfectedSprite.spriteName = "Hex_Infected_Yellow";
		}
		else if (stateToggleState == 3)
		{
			StatusInfectedSprite.spriteName = "Hex_Infected_Both";
		}
		stateToggleP1.SetActive(stateToggleState == 1);
		stateToggleP2.SetActive(stateToggleState == 2);
		stateToggleBoth.SetActive(stateToggleState == 3);
		minimapStateToggleP1.SetActive(stateToggleState == 1);
		minimapStateToggleP2.SetActive(stateToggleState == 2);
		minimapStateToggleBoth.SetActive(stateToggleState == 3);
		MiniMapController.instance.SetViewState(stateToggleState);
		List<Country> list = new List<Country>();
		List<Country> list2 = new List<Country>();
		List<Country> list3 = new List<Country>();
		for (int i = 0; i < World.instance.countries.Count; i++)
		{
			Country country = World.instance.countries[i];
			if (disease != null)
			{
				LocalDisease localDisease = country.GetLocalDisease(disease);
				if (localDisease != null)
				{
					bool flag = CGameManager.IsVersusMPGame && disease != localPlayerInfo.disease && country.totalInfected > 0 && country.GetLocalDisease(localPlayerInfo.disease).infectedPopulation <= 0 && !CGameManager.game.CanSeeDots(country);
					if ((localDisease.infectedPopulation <= 0 && localDisease.uninfectedPopulation > 0) || flag)
					{
						list.Add(country);
					}
					else if (localDisease.infectedPopulation > 0)
					{
						list2.Add(country);
					}
					else if (localDisease.infectedPopulation <= 0 && localDisease.uninfectedPopulation <= 0)
					{
						list3.Add(country);
					}
				}
			}
			else if (country.totalInfected <= 0 && country.totalHealthy > 0)
			{
				list.Add(country);
			}
			else if (country.totalInfected > 0)
			{
				list2.Add(country);
			}
			else if (country.totalInfected <= 0 && country.totalHealthy <= 0)
			{
				list3.Add(country);
			}
		}
		if (stateToggleState == 1)
		{
			list2.Sort((Country c1, Country c2) => c2.myUninfectedPercentage.CompareTo(c1.myUninfectedPercentage));
		}
		else if (stateToggleState == 2)
		{
			list2.Sort((Country c1, Country c2) => c2.theirUninfectedPercentage.CompareTo(c1.theirUninfectedPercentage));
		}
		else if (stateToggleState == 3)
		{
			list2.Sort((Country c1, Country c2) => c2.healthyPercent.CompareTo(c1.healthyPercent));
		}
		SetWorldStatus(list, list2, list3, stateToggleState);
	}

	public override void SetChart(Disease disease)
	{
		Disease disease2 = CGameManager.localPlayerInfo.disease;
		Disease disease3 = null;
		foreach (Disease disease4 in World.instance.diseases)
		{
			if (disease2 != disease4)
			{
				disease3 = disease4;
				break;
			}
		}
		float[] array = new float[6]
		{
			World.instance.GetTotalHealthy(),
			0f,
			disease3.GetCurrentTotalControlledInfected() - disease2.GetCurrentTotalUncontrolledInfected(),
			disease2.GetCurrentTotalUncontrolledInfected() + disease3.GetCurrentTotalUncontrolledInfected(),
			disease2.GetCurrentTotalControlledInfected() - disease3.GetCurrentTotalUncontrolledInfected(),
			disease2.GetCurrentTotalKilled() + disease3.GetCurrentTotalKilled()
		};
		if (testMode)
		{
			array[0] = debugHealthy;
			array[1] = debugUnknown;
			array[2] = debugD1Infected;
			array[3] = debugSharedInfected;
			array[4] = debugD2Infected;
			array[5] = debugDead;
		}
		if (Chart is PieChartMP)
		{
			(Chart as PieChartMP).p1Killed = disease2.GetCurrentTotalKilled();
			(Chart as PieChartMP).p2Killed = disease3.GetCurrentTotalKilled();
		}
		Chart.SetFactors(array);
		ChartTotal.text = World.instance.totalPopulation.ToString();
		statsInfectedValueP1.text = FormatPopulation(disease2.GetCurrentTotalInfected());
		statsDeadValueP1.text = FormatPopulation(disease2.GetCurrentTotalKilled());
		statsInfectedValueP2.text = FormatPopulation(disease3.GetCurrentTotalInfected());
		statsDeadValueP2.text = FormatPopulation(disease3.GetCurrentTotalKilled());
	}
}
