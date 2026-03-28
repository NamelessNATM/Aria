// Extracted from Monolith
public class GeneticDominanceBar : MonoBehaviour
{
	public float Size;

	public int pointCapacity = 1000;

	public UISlider left;

	public UISlider right;

	public GameObject upArrowLeft;

	public GameObject upArrowRight;

	public GameObject downArrowLeft;

	public GameObject downArrowRight;

	public GameObject leftMarker;

	public GameObject rightMarker;

	public UISprite leftArrow;

	public UISprite rightArrow;

	public UILabel leftScoreText;

	public UILabel rightScoreText;

	public CureFlash leftCureFlash;

	public CureFlash rightCureFlash;

	public UILabel leftDeadText;

	public UILabel rightDeadText;

	public UILabel leftDiseaseName;

	public UILabel rightDiseaseName;

	public Transform[] LeftScores;

	public Transform[] RightScores;

	public UILabel[] LeftLabelsA;

	public UILabel[] LeftLabelsB;

	public UILabel[] RightLabelsA;

	public UILabel[] RightLabelsB;

	public Animator StatsPopupTransition;

	private bool m_StatsHidden;

	private bool m_statsInit;

	private Coroutine m_initRoutine;

	[Header("Victory Bar")]
	public Animator victoryBarHighlight;

	[Header("Buffs")]
	public UIGrid controlBuffGrid;

	public MPBuffIcon controlInfectivityBuff;

	public MPBuffIcon controlLethalityBuff;

	public MPBuffIcon controlCureBuff;

	public MPBuffIcon controlNexusBuff;

	public MPBuffIcon controlCorpseBuff;

	public MPBuffIcon controlParasiteCorpseBuff;

	public MPBuffIcon controlFungusBuff;

	public MPBuffIcon controlResearchFocusBuff;

	public UIGrid enemyBuffGrid;

	public MPBuffIcon enemyInfectivityBuff;

	public MPBuffIcon enemyLethalityBuff;

	public MPBuffIcon enemyCureBuff;

	public MPBuffIcon enemyNexusBuff;

	public MPBuffIcon enemyCorpseBuff;

	public MPBuffIcon enemyParasiteCorpseBuff;

	public MPBuffIcon enemyFungusBuff;

	public MPBuffIcon enemyResearchFocusBuff;

	[Header("Debug")]
	public float leftValDebug = -1f;

	public float rightValDebug = -1f;

	private float lastLeftVal;

	private float lastRightVal;

	private long lastLeftScore;

	private long lastRightScore;

	private float currentControlInfection;

	private float currentControlLethality;

	private float currentInefficiencyMultiplier = 1f;

	private float currentNexusSmahshed;

	private float currentCorpseTransmission;

	private float currentParasiteCorpseDNA;

	private int currentParasiteSeverityIncrease;

	private bool currentFungusBuffState;

	private float currentResearchFocusMod;

	private float enemyControlInfection;

	private float enemyControlLethality;

	private float enemyInefficiencyMultiplier = 1f;

	private float enemyNexusSmahshed;

	private float enemyCorpseTransmission;

	private float enemyParasiteCorpseDNA;

	private int enemyParasiteSeverityIncrease;

	private bool enemyFungusBuffState;

	private float enemyResearchFocusMod;

	private int prevPlayerCurePercentage;

	private int prevEnemyCurePercentage;

	private static float BASE_THRESHOLD = 0.2f;

	private static float MIN_THRESHOLD = 0.02f;

	private float researchFocusModPositiveMin = 0.2f;

	private float researchFocusModPositiveMax = 0.95f;

	private void OnValidate()
	{
		leftValDebug = Mathf.Clamp(leftValDebug, -1f, 1f);
		rightValDebug = Mathf.Clamp(rightValDebug, -1f, 1f);
	}

	private void OnEnable()
	{
		leftValDebug = -1f;
		rightValDebug = -1f;
		if (!m_statsInit)
		{
			left.value = 0f;
			right.value = 0f;
			if (m_initRoutine != null)
			{
				StopCoroutine(m_initRoutine);
			}
			m_initRoutine = StartCoroutine(InitialiseHandlers());
		}
		else
		{
			StatsPopupTransition.SetBool("popupIsOut", m_StatsHidden);
			if (m_StatsHidden)
			{
				StatsPopupTransition.SetTrigger("init");
			}
			else
			{
				StatsPopupTransition.SetTrigger("initinstant");
			}
		}
		Refresh();
	}

	private IEnumerator InitialiseHandlers()
	{
		while (!m_statsInit)
		{
			yield return false;
		}
		m_StatsHidden = false;
		StatsPopupTransition.SetBool("popupIsOut", m_StatsHidden);
		StatsPopupTransition.SetTrigger("init");
		GetComponent<UIButton>().onClick.Add(new EventDelegate(delegate
		{
			StopAllCoroutines();
			m_StatsHidden = !m_StatsHidden;
			UnityEngine.Debug.Log("hidden: " + m_StatsHidden);
			StatsPopupTransition.SetBool("popupIsOut", m_StatsHidden);
		}));
		yield return new WaitForSeconds(5f);
		m_StatsHidden = true;
		StatsPopupTransition.SetBool("popupIsOut", m_StatsHidden);
	}

	public void Refresh()
	{
		SetBuffs();
		if (CGameManager.localPlayerInfo != null)
		{
			IGame game = CGameManager.game;
			Disease disease = CGameManager.localPlayerInfo.disease;
			Disease enemy = ((World.instance.diseases[0] != disease) ? World.instance.diseases[0] : World.instance.diseases[1]);
			SetUI(disease, enemy);
		}
	}

	public void SetNames(string leftName, string rightName)
	{
		leftDiseaseName.text = leftName;
		rightDiseaseName.text = rightName;
	}

	public void SetUI(Disease player, Disease enemy)
	{
		if (!(CHUDScreen.instance == null))
		{
			IGame game = CGameManager.game;
			float num = 1f * (float)World.instance.GetTotalHealthy() / (float)World.instance.totalPopulation;
			long num2 = MPPlayerData.GetPlayerSingleInfected(player, PlayerDataContext.World) + 1;
			long num3 = MPPlayerData.GetPlayerSingleInfected(enemy, PlayerDataContext.World) + 1;
			long infectedThisTurn = player.infectedThisTurn;
			long infectedThisTurn2 = enemy.infectedThisTurn;
			float num4 = BASE_THRESHOLD * Mathf.Min(num, 1f - player.cureCompletePercent, (1 + player.totalInfected) / (1 + player.totalKilled));
			float num5 = BASE_THRESHOLD * Mathf.Min(num, 1f - enemy.cureCompletePercent, (1 + enemy.totalInfected) / (1 + enemy.totalKilled));
			if (!World.instance.gameWon)
			{
				num4 = Mathf.Max(MIN_THRESHOLD, num4);
				num5 = Mathf.Max(MIN_THRESHOLD, num5);
			}
			float num6 = num2 + num3;
			float num7 = (float)num2 / num6;
			if (num7 < num4)
			{
				num7 = num4;
			}
			float num8 = 1f - num7;
			if (num8 < num5)
			{
				num8 = num5;
				num7 = 1f - num8;
			}
			float num9 = 0.9f;
			float num10 = 0.95f;
			float num11 = 0.98f;
			if (num7 >= num11)
			{
				victoryBarHighlight.SetTrigger("Victory_Player_1_Max");
			}
			else if ((num7 >= num9 && lastLeftVal < num9) || (num7 >= num10 && lastLeftVal < num10))
			{
				victoryBarHighlight.SetTrigger("Victory_Player_1_Low");
			}
			if (num8 >= num11)
			{
				victoryBarHighlight.SetTrigger("Victory_Player_2_Max");
			}
			else if ((num8 >= num9 && lastRightVal < num9) || (num8 >= num10 && lastRightVal < num10))
			{
				victoryBarHighlight.SetTrigger("Victory_Player_2_Low");
			}
			if (leftValDebug >= 0f)
			{
				num7 = leftValDebug;
			}
			if (rightValDebug >= 0f)
			{
				num8 = rightValDebug;
			}
			left.value = num7;
			right.value = num8;
			lastLeftVal = num7;
			lastRightVal = num8;
			if (num2 < lastLeftScore)
			{
				upArrowLeft.SetActive(value: false);
				downArrowLeft.SetActive(value: true);
			}
			else
			{
				upArrowLeft.SetActive(value: true);
				downArrowLeft.SetActive(value: false);
			}
			if (num3 < lastRightScore)
			{
				upArrowRight.SetActive(value: false);
				downArrowRight.SetActive(value: true);
			}
			else
			{
				upArrowRight.SetActive(value: true);
				downArrowRight.SetActive(value: false);
			}
			if (infectedThisTurn > infectedThisTurn2)
			{
				leftArrow.gameObject.SetActive(value: true);
				rightArrow.gameObject.SetActive(value: false);
			}
			else if (infectedThisTurn < infectedThisTurn2)
			{
				leftArrow.gameObject.SetActive(value: false);
				rightArrow.gameObject.SetActive(value: true);
			}
			else
			{
				leftArrow.gameObject.SetActive(value: false);
				rightArrow.gameObject.SetActive(value: false);
			}
			leftMarker.transform.localPosition = new Vector2(Mathf.Round(leftMarker.transform.localPosition.x), Mathf.Round(leftMarker.transform.localPosition.y));
			rightMarker.transform.localPosition = new Vector2(Mathf.Round(rightMarker.transform.localPosition.x), Mathf.Round(rightMarker.transform.localPosition.y));
			float x = ((!(left.fullSize.x * num7 < (float)leftArrow.height)) ? 0f : ((float)(-leftArrow.height)));
			leftArrow.transform.localPosition = new Vector2(x, leftArrow.transform.localPosition.y);
			x = ((!(right.fullSize.x * num8 < (float)rightArrow.height)) ? 0f : ((float)(-rightArrow.height)));
			rightArrow.transform.localPosition = new Vector2(x, rightArrow.transform.localPosition.y);
			leftScoreText.text = MPPlayerData.GetPlayerTotalInfected(player, PlayerDataContext.World).ToString("N0");
			rightScoreText.text = MPPlayerData.GetPlayerTotalInfected(enemy, PlayerDataContext.World).ToString("N0");
			int num12 = Mathf.FloorToInt(MPPlayerData.GetPlayerCurePercentage(player, PlayerDataContext.World));
			if (num12 != prevPlayerCurePercentage)
			{
				leftCureFlash.Flash();
				leftCureFlash.SetPercent(num12);
				prevPlayerCurePercentage = num12;
			}
			int num13 = Mathf.FloorToInt(MPPlayerData.GetPlayerCurePercentage(enemy, PlayerDataContext.World));
			if (num13 != prevEnemyCurePercentage)
			{
				rightCureFlash.Flash();
				rightCureFlash.SetPercent(num13);
				prevEnemyCurePercentage = num13;
			}
			leftDeadText.text = Mathf.FloorToInt(MPPlayerData.GetPlayerDeadPercentage(player, PlayerDataContext.World)) + "%";
			rightDeadText.text = Mathf.FloorToInt(MPPlayerData.GetPlayerDeadPercentage(enemy, PlayerDataContext.World)) + "%";
			lastLeftScore = num2;
			lastRightScore = num3;
		}
	}

	public void SetStats(string[] leftTitles, string[] leftValues, string[] rightTitles, string[] rightValues)
	{
		int num = LeftScores.Length;
		int num2 = leftTitles.Length;
		for (int i = 0; i < num; i++)
		{
			bool flag = i < num2;
			LeftScores[i].gameObject.SetActive(flag);
			if (flag)
			{
				LeftLabelsA[i].SetText(leftTitles[i]);
				LeftLabelsB[i].SetText(leftValues[i]);
			}
			RightScores[i].gameObject.SetActive(flag);
			if (flag)
			{
				RightLabelsA[i].SetText(rightTitles[i]);
				RightLabelsB[i].SetText(rightValues[i]);
			}
		}
		m_statsInit = true;
	}

	public void SetBuffs()
	{
		if (CGameManager.gameType != IGame.GameType.VersusMP)
		{
			return;
		}
		MultiplayerGame multiplayerGame = (MultiplayerGame)CGameManager.game;
		MPDisease mPDisease = (MPDisease)multiplayerGame.GetMyDisease();
		MPDisease mPDisease2 = (MPDisease)multiplayerGame.GetTheirDisease();
		bool flag = false;
		bool flag2 = false;
		if (mPDisease.relativeInfection != currentControlInfection)
		{
			flag = true;
			currentControlInfection = mPDisease.relativeInfection;
			controlInfectivityBuff.SetFromValue(currentControlInfection, Mathf.Ceil(Mathf.Abs(currentControlInfection) * 100f).ToString());
		}
		if (mPDisease2.relativeInfection != enemyControlInfection)
		{
			flag2 = true;
			enemyControlInfection = mPDisease2.relativeInfection;
			enemyInfectivityBuff.SetFromValue(enemyControlInfection, Mathf.Ceil(Mathf.Abs(enemyControlInfection) * 100f).ToString());
		}
		if (mPDisease.relativeLethality != currentControlLethality)
		{
			flag = true;
			currentControlLethality = mPDisease.relativeLethality;
			controlLethalityBuff.SetFromValue(currentControlLethality, Mathf.Ceil(Mathf.Abs(currentControlLethality) * 100f).ToString());
		}
		if (mPDisease2.relativeLethality != enemyControlLethality)
		{
			flag2 = true;
			enemyControlLethality = mPDisease2.relativeLethality;
			enemyLethalityBuff.SetFromValue(enemyControlLethality, Mathf.Ceil(Mathf.Abs(enemyControlLethality) * 100f).ToString());
		}
		if (mPDisease.researchInefficiencyMultiplier != currentInefficiencyMultiplier)
		{
			flag = true;
			currentInefficiencyMultiplier = mPDisease.researchInefficiencyMultiplier;
			controlCureBuff.SetFromValue(currentInefficiencyMultiplier, Mathf.Ceil(Mathf.Abs(currentInefficiencyMultiplier) * 100f).ToString());
		}
		if (mPDisease2.researchInefficiencyMultiplier != enemyInefficiencyMultiplier)
		{
			flag2 = true;
			enemyInefficiencyMultiplier = mPDisease2.researchInefficiencyMultiplier;
			enemyCureBuff.SetFromValue(enemyInefficiencyMultiplier, Mathf.Ceil(Mathf.Abs(enemyInefficiencyMultiplier) * 100f).ToString());
		}
		if (mPDisease.NexusSmashedFlag != currentNexusSmahshed)
		{
			flag = true;
			currentNexusSmahshed = mPDisease.NexusSmashedFlag;
			controlNexusBuff.SetFromValue(currentNexusSmahshed);
		}
		if (mPDisease2.NexusSmashedFlag != enemyNexusSmahshed)
		{
			flag2 = true;
			enemyNexusSmahshed = mPDisease2.NexusSmashedFlag;
			enemyNexusBuff.SetFromValue(enemyNexusSmahshed);
		}
		if (mPDisease.corpseIncomeTurnDNA > 0f)
		{
			if (mPDisease.corpseIncomeMultiplier != currentCorpseTransmission)
			{
				flag = true;
				currentCorpseTransmission = mPDisease.corpseIncomeMultiplier;
				controlCorpseBuff.SetFromValue(currentCorpseTransmission, mPDisease.corpseIncomeTurnDNA.ToString("0.00"));
			}
			else
			{
				controlCorpseBuff.ForceValue(currentCorpseTransmission, mPDisease.corpseIncomeTurnDNA.ToString("0.00"));
			}
		}
		if (mPDisease2.corpseIncomeTurnDNA > 0f)
		{
			if (mPDisease2.corpseIncomeMultiplier != enemyCorpseTransmission)
			{
				flag2 = true;
				enemyCorpseTransmission = mPDisease2.corpseIncomeMultiplier;
				enemyCorpseBuff.SetFromValue(enemyCorpseTransmission, mPDisease2.corpseIncomeTurnDNA.ToString("0.00"));
			}
			else
			{
				enemyCorpseBuff.ForceValue(enemyCorpseTransmission, mPDisease2.corpseIncomeTurnDNA.ToString("0.00"));
			}
		}
		if (currentParasiteCorpseDNA != mPDisease.parasiteCorpseIncomeTurnDNA || currentParasiteSeverityIncrease != mPDisease.parasiteTotalSeverityFromOther)
		{
			flag = true;
			currentParasiteCorpseDNA = mPDisease.parasiteCorpseIncomeTurnDNA;
			currentParasiteSeverityIncrease = mPDisease.parasiteTotalSeverityFromOther;
			controlParasiteCorpseBuff.SetFromValue(0.5f, new string[2]
			{
				currentParasiteCorpseDNA.ToString("0.00"),
				currentParasiteSeverityIncrease.ToString()
			}, allowPulseOnChange: false);
		}
		if (enemyParasiteCorpseDNA != mPDisease2.parasiteCorpseIncomeTurnDNA || enemyParasiteSeverityIncrease != mPDisease2.parasiteTotalSeverityFromOther)
		{
			flag2 = true;
			enemyParasiteCorpseDNA = mPDisease2.parasiteCorpseIncomeTurnDNA;
			enemyParasiteSeverityIncrease = mPDisease2.parasiteTotalSeverityFromOther;
			enemyParasiteCorpseBuff.SetFromValue(0.5f, new string[2]
			{
				enemyParasiteCorpseDNA.ToString("0.00"),
				enemyParasiteSeverityIncrease.ToString()
			}, allowPulseOnChange: false);
		}
		bool flag3 = mPDisease.turnsSinceFungusSporeReleased < 8;
		if (currentFungusBuffState != flag3)
		{
			flag = true;
			currentFungusBuffState = flag3;
			controlFungusBuff.SetFromValue(Convert.ToInt32(currentFungusBuffState));
		}
		bool flag4 = mPDisease2.turnsSinceFungusSporeReleased < 8;
		if (enemyFungusBuffState != flag4)
		{
			flag2 = true;
			enemyFungusBuffState = flag4;
			enemyFungusBuff.SetFromValue(Convert.ToInt32(enemyFungusBuffState));
		}
		if (mPDisease.researchFocusMod != currentResearchFocusMod)
		{
			flag = true;
			currentResearchFocusMod = mPDisease.researchFocusMod;
			controlResearchFocusBuff.SetFromValue(CalculateResearchFocusBuffIconValue(currentResearchFocusMod), Mathf.RoundToInt(currentResearchFocusMod * 100f).ToString());
		}
		if (mPDisease2.researchFocusMod != enemyResearchFocusMod)
		{
			flag2 = true;
			enemyResearchFocusMod = mPDisease2.researchFocusMod;
			enemyResearchFocusBuff.SetFromValue(CalculateResearchFocusBuffIconValue(enemyResearchFocusMod), Mathf.RoundToInt(enemyResearchFocusMod * 100f).ToString());
		}
		if (flag)
		{
			controlBuffGrid.Reposition();
		}
		if (flag2)
		{
			enemyBuffGrid.Reposition();
		}
	}

	private float CalculateResearchFocusBuffIconValue(float researchFocusMod)
	{
		if (researchFocusMod < researchFocusModPositiveMin)
		{
			return -1f;
		}
		return Mathf.Max(0.001f, (Mathf.Min(researchFocusMod, researchFocusModPositiveMax) - researchFocusModPositiveMin) * (1f / (researchFocusModPositiveMax - researchFocusModPositiveMin)));
	}

	public void ResetBuffs()
	{
		MultiplayerGame multiplayerGame = (MultiplayerGame)CGameManager.game;
		MPDisease mPDisease = (MPDisease)multiplayerGame.GetMyDisease();
		MPDisease mPDisease2 = (MPDisease)multiplayerGame.GetTheirDisease();
		currentControlInfection = 0f;
		currentControlLethality = 0f;
		currentInefficiencyMultiplier = 1f;
		currentNexusSmahshed = 0f;
		currentCorpseTransmission = 0f;
		currentParasiteCorpseDNA = 0f;
		currentParasiteSeverityIncrease = 0;
		currentFungusBuffState = false;
		currentResearchFocusMod = 0f;
		enemyControlInfection = 0f;
		enemyControlLethality = 0f;
		enemyInefficiencyMultiplier = 1f;
		enemyNexusSmahshed = 0f;
		enemyCorpseTransmission = 0f;
		enemyParasiteCorpseDNA = 0f;
		enemyParasiteSeverityIncrease = 0;
		enemyFungusBuffState = false;
		enemyResearchFocusMod = 0f;
		prevPlayerCurePercentage = -1;
		prevEnemyCurePercentage = -1;
		controlInfectivityBuff.ForceValue(currentControlInfection, Mathf.Ceil(Mathf.Abs(currentControlInfection) * 100f).ToString());
		enemyInfectivityBuff.ForceValue(enemyControlInfection, Mathf.Ceil(Mathf.Abs(enemyControlInfection) * 100f).ToString());
		controlLethalityBuff.ForceValue(currentControlLethality, Mathf.Ceil(Mathf.Abs(currentControlLethality) * 100f).ToString());
		enemyLethalityBuff.ForceValue(enemyControlLethality, Mathf.Ceil(Mathf.Abs(enemyControlLethality) * 100f).ToString());
		controlCureBuff.ForceValue(currentInefficiencyMultiplier, Mathf.Ceil(Mathf.Abs(currentInefficiencyMultiplier) * 100f).ToString());
		enemyCureBuff.ForceValue(enemyInefficiencyMultiplier, Mathf.Ceil(Mathf.Abs(enemyInefficiencyMultiplier) * 100f).ToString());
		controlNexusBuff.ForceValue(currentNexusSmahshed);
		enemyNexusBuff.ForceValue(enemyNexusSmahshed);
		controlCorpseBuff.ForceValue(currentCorpseTransmission, mPDisease.corpseIncomeTurnDNA.ToString());
		enemyCorpseBuff.ForceValue(enemyCorpseTransmission, mPDisease2.corpseIncomeTurnDNA.ToString());
		controlParasiteCorpseBuff.ForceValue(0f);
		enemyParasiteCorpseBuff.ForceValue(0f);
		controlFungusBuff.SetFromValue(0f);
		enemyFungusBuff.SetFromValue(0f);
		controlResearchFocusBuff.ForceValue(CalculateResearchFocusBuffIconValue(currentResearchFocusMod), Mathf.RoundToInt(currentResearchFocusMod * 100f).ToString());
		enemyResearchFocusBuff.ForceValue(CalculateResearchFocusBuffIconValue(enemyResearchFocusMod), Mathf.RoundToInt(enemyResearchFocusMod * 100f).ToString());
		prevPlayerCurePercentage = Mathf.FloorToInt(MPPlayerData.GetPlayerCurePercentage(mPDisease, PlayerDataContext.World));
		leftCureFlash.SetPercent(prevPlayerCurePercentage);
		prevEnemyCurePercentage = Mathf.FloorToInt(MPPlayerData.GetPlayerCurePercentage(mPDisease2, PlayerDataContext.World));
		rightCureFlash.SetPercent(prevEnemyCurePercentage);
		controlBuffGrid.Reposition();
		enemyBuffGrid.Reposition();
	}
}
