// Extracted from Monolith
public class CCountryScreenMP : CCountryScreen
{
	public UILabel statsInfectedValueP1;

	public UILabel statsDeadValueP1;

	public UILabel statsInfectedValueP2;

	public UILabel statsDeadValueP2;

	public GameObject statsDefaultObj;

	public GameObject statsUnkownObj;

	public UILabel statsUnknown;

	public UILabel statsUnknownDead;

	[Header("Testing")]
	public bool testMode;

	public float[] testingFactors;

	public override void Initialise()
	{
		base.Initialise();
	}

	public override void Setup()
	{
		base.Setup();
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
	}

	public override void Refresh()
	{
		base.Refresh();
	}

	public override void SetStats()
	{
		statsHealthyValue.text = FormatPopulation(mpCountry.totalHealthy);
		statsInfectedValue.text = FormatPopulation(mpCountry.totalInfected);
		statsDeadValue.text = FormatPopulation(mpCountry.deadPopulation);
		LocalDisease localDisease = mpCountry.GetLocalDisease(CGameManager.game.GetMyDisease());
		LocalDisease localDisease2 = mpCountry.GetLocalDisease(CGameManager.game.GetTheirDisease());
		if (CGameManager.game.CanSeeDots(mpCountry))
		{
			statsDefaultObj.SetActive(value: true);
			statsUnkownObj.SetActive(value: false);
			statsInfectedValueP1.text = FormatPopulation(localDisease.infectedPopulation);
			statsDeadValueP1.text = FormatPopulation(localDisease.killedPopulation);
			statsInfectedValueP2.text = FormatPopulation(localDisease2.infectedPopulation);
			statsDeadValueP2.text = FormatPopulation(localDisease2.killedPopulation);
		}
		else
		{
			statsDefaultObj.SetActive(value: false);
			statsUnkownObj.SetActive(value: true);
			statsUnknown.text = FormatPopulation(mpCountry.totalHealthy + localDisease2.infectedPopulation);
			statsUnknownDead.text = FormatPopulation(localDisease.killedPopulation + localDisease2.killedPopulation);
		}
	}

	public override void SetChart()
	{
		Disease disease = CGameManager.localPlayerInfo.disease;
		Disease disease2 = null;
		foreach (Disease disease3 in World.instance.diseases)
		{
			if (disease != disease3)
			{
				disease2 = disease3;
				break;
			}
		}
		LocalDisease localDisease = mpCountry.GetLocalDisease(CGameManager.game.GetMyDisease());
		LocalDisease localDisease2 = mpCountry.GetLocalDisease(CGameManager.game.GetTheirDisease());
		float[] array = new float[6];
		if (CGameManager.game.CanSeeDots(mpCountry))
		{
			array[0] = mpCountry.totalHealthy;
			array[1] = 0f;
			array[2] = localDisease2.controlledInfected - localDisease.uncontrolledInfected;
			array[3] = localDisease.uncontrolledInfected + localDisease2.uncontrolledInfected;
			array[4] = localDisease.controlledInfected - localDisease2.uncontrolledInfected;
			array[5] = localDisease.killedPopulation + localDisease2.killedPopulation;
		}
		else
		{
			array[0] = 0f;
			array[1] = mpCountry.totalHealthy + localDisease2.infectedPopulation;
			array[2] = 0f;
			array[3] = 0f;
			array[4] = 0f;
			array[5] = localDisease.killedPopulation + localDisease2.killedPopulation;
		}
		if (testMode)
		{
			array[0] = (float)mpCountry.originalPopulation * testingFactors[0];
			array[1] = (float)mpCountry.originalPopulation * testingFactors[1];
			array[2] = (float)mpCountry.originalPopulation * testingFactors[2];
			array[3] = (float)mpCountry.originalPopulation * testingFactors[3];
			array[4] = (float)mpCountry.originalPopulation * testingFactors[4];
			array[5] = (float)mpCountry.originalPopulation * testingFactors[5];
		}
		if (Chart is PieChartMP)
		{
			(Chart as PieChartMP).p1Killed = localDisease.killedPopulation;
			(Chart as PieChartMP).p2Killed = localDisease2.killedPopulation;
		}
		Chart.SetFactors(array);
		chartPopulation.text = mpCountry.originalPopulation.ToString();
	}
}
