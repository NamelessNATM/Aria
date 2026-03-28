// Extracted from Monolith
public class CoopBar : MonoBehaviour
{
	public float Size;

	public int pointCapacity = 1000;

	public UISprite p1DeadBar;

	public UISprite p1SingleInfectedBar;

	public UISprite p1JointInfectedBar;

	public UISprite p2JointInfectedBar;

	public UISprite p2SingleInfectedBar;

	public UISprite p2DeadBar;

	public GameObject upArrowLeft;

	public GameObject upArrowRight;

	public GameObject downArrowLeft;

	public GameObject downArrowRight;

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
	public GameObject tempNextLabP1;

	public GameObject tempNextLabP2;

	public GameObject tempNextLabRnd;

	public float leftValDebug = -1f;

	public float rightValDebug = -1f;

	private float lastLeftVal;

	private float lastRightVal;

	private long lastLeftScore;

	private long lastRightScore;

	private float currentControlInfection;

	private float currentControlLethality;

	private float currentInefficiencyMultiplier = 1f;

	private float currentCorpseTransmission;

	private float currentParasiteCorpseDNA;

	private int currentParasiteSeverityIncrease;

	private bool currentFungusBuffState;

	private float currentResearchFocusMod;

	private float enemyControlInfection;

	private float enemyControlLethality;

	private float enemyInefficiencyMultiplier = 1f;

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
			p1DeadBar.width = 0;
			p1SingleInfectedBar.width = 0;
			p1JointInfectedBar.width = 0;
			p2JointInfectedBar.width = 0;
			p2SingleInfectedBar.width = 0;
			p2DeadBar.width = 0;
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
		if (CHUDScreen.instance == null)
		{
			return;
		}
		World instance = World.instance;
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
		if (leftValDebug >= 0f)
		{
			num7 = leftValDebug;
		}
		if (rightValDebug >= 0f)
		{
			num8 = rightValDebug;
		}
		double num9 = instance.totalPopulation;
		ulong totalHealthy = (ulong)instance.GetTotalHealthy();
		ulong currentTotalKilled = (ulong)player.GetCurrentTotalKilled();
		ulong currentTotalKilled2 = (ulong)enemy.GetCurrentTotalKilled();
		ulong currentTotalControlledInfected = (ulong)player.GetCurrentTotalControlledInfected();
		ulong currentTotalControlledInfected2 = (ulong)enemy.GetCurrentTotalControlledInfected();
		ulong currentTotalUncontrolledInfected = (ulong)player.GetCurrentTotalUncontrolledInfected();
		ulong currentTotalUncontrolledInfected2 = (ulong)enemy.GetCurrentTotalUncontrolledInfected();
		ulong num10 = currentTotalUncontrolledInfected + currentTotalUncontrolledInfected2;
		ulong item = currentTotalControlledInfected - currentTotalUncontrolledInfected2;
		ulong item2 = currentTotalControlledInfected2 - currentTotalUncontrolledInfected;
		float num11 = 430f;
		int num12 = 0;
		List<ulong> list = new List<ulong>();
		list.Add(currentTotalKilled);
		list.Add(item);
		list.Add(currentTotalUncontrolledInfected2);
		list.Add(currentTotalKilled2);
		list.Add(item2);
		list.Add(currentTotalUncontrolledInfected);
		List<ulong> list2 = list;
		List<UISprite> list3 = new List<UISprite>();
		list3.Add(p1DeadBar);
		list3.Add(p1SingleInfectedBar);
		list3.Add(p1JointInfectedBar);
		list3.Add(p2DeadBar);
		list3.Add(p2SingleInfectedBar);
		list3.Add(p2JointInfectedBar);
		List<UISprite> list4 = list3;
		for (int i = 0; i < list2.Count; i++)
		{
			if (i % 3 == 0)
			{
				num12 = 0;
			}
			if (list2[i] != 0)
			{
				int num13 = Mathf.RoundToInt((float)list2[i] / (float)num9 * num11);
				if (num13 < 4)
				{
					num13 = 4;
				}
				num12 += num13;
				list4[i].width = num12;
				list4[i].gameObject.SetActive(value: true);
			}
			else
			{
				list4[i].gameObject.SetActive(value: false);
			}
		}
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
		leftScoreText.text = MPPlayerData.GetPlayerTotalInfected(player, PlayerDataContext.World).ToString("N0");
		rightScoreText.text = MPPlayerData.GetPlayerTotalInfected(enemy, PlayerDataContext.World).ToString("N0");
		int num14 = Mathf.FloorToInt(MPPlayerData.GetPlayerCurePercentage(player, PlayerDataContext.World));
		if (num14 != prevPlayerCurePercentage)
		{
			leftCureFlash.Flash();
			leftCureFlash.SetPercent(num14);
			prevPlayerCurePercentage = num14;
		}
		int num15 = Mathf.FloorToInt(MPPlayerData.GetPlayerCurePercentage(enemy, PlayerDataContext.World));
		if (num15 != prevEnemyCurePercentage)
		{
			rightCureFlash.Flash();
			rightCureFlash.SetPercent(num15);
			prevEnemyCurePercentage = num15;
		}
		leftDeadText.text = Mathf.FloorToInt(MPPlayerData.GetPlayerDeadPercentage(player, PlayerDataContext.World)) + "%";
		rightDeadText.text = Mathf.FloorToInt(MPPlayerData.GetPlayerDeadPercentage(enemy, PlayerDataContext.World)) + "%";
		lastLeftScore = num2;
		lastRightScore = num3;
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
		if (CGameManager.IsVersusMPGame)
		{
			return;
		}
		CooperativeGame cooperativeGame = (CooperativeGame)CGameManager.game;
		if (cooperativeGame == null)
		{
			return;
		}
		CoopDisease coopDisease = (CoopDisease)cooperativeGame.GetMyDisease();
		CoopDisease coopDisease2 = (CoopDisease)cooperativeGame.GetTheirDisease();
		bool flag = false;
		bool flag2 = false;
		if (coopDisease.relativeInfection != currentControlInfection)
		{
			flag = true;
			currentControlInfection = coopDisease.relativeInfection;
			controlInfectivityBuff.SetFromValue(currentControlInfection, Mathf.Ceil(Mathf.Abs(currentControlInfection) * 100f).ToString());
		}
		if (coopDisease2.relativeInfection != enemyControlInfection)
		{
			flag2 = true;
			enemyControlInfection = coopDisease2.relativeInfection;
			enemyInfectivityBuff.SetFromValue(enemyControlInfection, Mathf.Ceil(Mathf.Abs(enemyControlInfection) * 100f).ToString());
		}
		if (coopDisease.relativeLethality != currentControlLethality)
		{
			flag = true;
			currentControlLethality = coopDisease.relativeLethality;
			controlLethalityBuff.SetFromValue(currentControlLethality, Mathf.Ceil(Mathf.Abs(currentControlLethality) * 100f).ToString());
		}
		if (coopDisease2.relativeLethality != enemyControlLethality)
		{
			flag2 = true;
			enemyControlLethality = coopDisease2.relativeLethality;
			enemyLethalityBuff.SetFromValue(enemyControlLethality, Mathf.Ceil(Mathf.Abs(enemyControlLethality) * 100f).ToString());
		}
		if (coopDisease.researchInefficiencyMultiplier != currentInefficiencyMultiplier)
		{
			flag = true;
			currentInefficiencyMultiplier = coopDisease.researchInefficiencyMultiplier;
			controlCureBuff.SetFromValue(currentInefficiencyMultiplier, Mathf.Ceil(Mathf.Abs(currentInefficiencyMultiplier) * 100f).ToString());
		}
		if (coopDisease2.researchInefficiencyMultiplier != enemyInefficiencyMultiplier)
		{
			flag2 = true;
			enemyInefficiencyMultiplier = coopDisease2.researchInefficiencyMultiplier;
			enemyCureBuff.SetFromValue(enemyInefficiencyMultiplier, Mathf.Ceil(Mathf.Abs(enemyInefficiencyMultiplier) * 100f).ToString());
		}
		if (coopDisease.corpseIncomeTurnDNA > 0f)
		{
			if (coopDisease.corpseIncomeMultiplier != currentCorpseTransmission)
			{
				flag = true;
				currentCorpseTransmission = coopDisease.corpseIncomeMultiplier;
				controlCorpseBuff.SetFromValue(currentCorpseTransmission, coopDisease.corpseIncomeTurnDNA.ToString("0.00"));
			}
			else
			{
				controlCorpseBuff.ForceValue(currentCorpseTransmission, coopDisease.corpseIncomeTurnDNA.ToString("0.00"));
			}
		}
		if (coopDisease2.corpseIncomeTurnDNA > 0f)
		{
			if (coopDisease2.corpseIncomeMultiplier != enemyCorpseTransmission)
			{
				flag2 = true;
				enemyCorpseTransmission = coopDisease2.corpseIncomeMultiplier;
				enemyCorpseBuff.SetFromValue(enemyCorpseTransmission, coopDisease2.corpseIncomeTurnDNA.ToString("0.00"));
			}
			else
			{
				enemyCorpseBuff.ForceValue(enemyCorpseTransmission, coopDisease2.corpseIncomeTurnDNA.ToString("0.00"));
			}
		}
		if (currentParasiteCorpseDNA != coopDisease.parasiteCorpseIncomeTurnDNA || currentParasiteSeverityIncrease != coopDisease.parasiteTotalSeverityFromOther)
		{
			flag = true;
			currentParasiteCorpseDNA = coopDisease.parasiteCorpseIncomeTurnDNA;
			currentParasiteSeverityIncrease = coopDisease.parasiteTotalSeverityFromOther;
			controlParasiteCorpseBuff.SetFromValue(0.5f, new string[2]
			{
				currentParasiteCorpseDNA.ToString("0.00"),
				currentParasiteSeverityIncrease.ToString()
			}, allowPulseOnChange: false);
		}
		if (enemyParasiteCorpseDNA != coopDisease2.parasiteCorpseIncomeTurnDNA || enemyParasiteSeverityIncrease != coopDisease2.parasiteTotalSeverityFromOther)
		{
			flag2 = true;
			enemyParasiteCorpseDNA = coopDisease2.parasiteCorpseIncomeTurnDNA;
			enemyParasiteSeverityIncrease = coopDisease2.parasiteTotalSeverityFromOther;
			enemyParasiteCorpseBuff.SetFromValue(0.5f, new string[2]
			{
				enemyParasiteCorpseDNA.ToString("0.00"),
				enemyParasiteSeverityIncrease.ToString()
			}, allowPulseOnChange: false);
		}
		bool flag3 = coopDisease.turnsSinceFungusSporeReleased < 8;
		if (currentFungusBuffState != flag3)
		{
			flag = true;
			currentFungusBuffState = flag3;
			controlFungusBuff.SetFromValue(Convert.ToInt32(currentFungusBuffState));
		}
		bool flag4 = coopDisease2.turnsSinceFungusSporeReleased < 8;
		if (enemyFungusBuffState != flag4)
		{
			flag2 = true;
			enemyFungusBuffState = flag4;
			enemyFungusBuff.SetFromValue(Convert.ToInt32(enemyFungusBuffState));
		}
		if (coopDisease.researchFocusMod != currentResearchFocusMod)
		{
			flag = true;
			currentResearchFocusMod = coopDisease.researchFocusMod;
			controlResearchFocusBuff.SetFromValue(CalculateResearchFocusBuffIconValue(currentResearchFocusMod), Mathf.RoundToInt(currentResearchFocusMod * 100f).ToString());
		}
		string empty = string.Empty;
		if (coopDisease.diseaseNoticed && coopDisease2.isDefeated)
		{
			empty = "MP_Tooltip_ResearchFocus_Dead";
			controlResearchFocusBuff.positiveLocalisationText = (controlResearchFocusBuff.negativeLocalisationText = empty);
			controlResearchFocusBuff.SetTooltip(empty, new Dictionary<string, string>
			{
				{
					controlResearchFocusBuff.tooltipReplacement,
					Mathf.RoundToInt(currentResearchFocusMod * 100f).ToString()
				},
				{ "name", coopDisease2.name }
			});
		}
		else if (coopDisease.diseaseNoticed && !coopDisease2.diseaseNoticed)
		{
			empty = "MP_Tooltip_ResearchFocus_Noticed_Positive";
			controlResearchFocusBuff.positiveLocalisationText = (controlResearchFocusBuff.negativeLocalisationText = empty);
			controlResearchFocusBuff.RefreshTooltip();
		}
		else
		{
			empty = "MP_Tooltip_ResearchFocus_Positive";
			controlResearchFocusBuff.positiveLocalisationText = (controlResearchFocusBuff.negativeLocalisationText = empty);
			controlResearchFocusBuff.RefreshTooltip();
		}
		if (coopDisease2.researchFocusMod != enemyResearchFocusMod)
		{
			flag2 = true;
			enemyResearchFocusMod = coopDisease2.researchFocusMod;
			enemyResearchFocusBuff.SetFromValue(CalculateResearchFocusBuffIconValue(enemyResearchFocusMod), Mathf.RoundToInt(enemyResearchFocusMod * 100f).ToString());
		}
		string empty2 = string.Empty;
		if (coopDisease2.diseaseNoticed && coopDisease.isDefeated)
		{
			empty2 = "MP_Tooltip_ResearchFocus_Dead";
			enemyResearchFocusBuff.positiveLocalisationText = (enemyResearchFocusBuff.negativeLocalisationText = empty2);
			enemyResearchFocusBuff.SetTooltip(empty2, new Dictionary<string, string>
			{
				{
					enemyResearchFocusBuff.tooltipReplacement,
					Mathf.RoundToInt(enemyResearchFocusMod * 100f).ToString()
				},
				{ "name", coopDisease.name }
			});
		}
		else if (coopDisease2.diseaseNoticed && !coopDisease.diseaseNoticed)
		{
			empty2 = "MP_Tooltip_ResearchFocus_Noticed_Positive";
			enemyResearchFocusBuff.positiveLocalisationText = (enemyResearchFocusBuff.negativeLocalisationText = empty2);
			enemyResearchFocusBuff.RefreshTooltip();
		}
		else
		{
			empty2 = "MP_Tooltip_ResearchFocus_Positive";
			enemyResearchFocusBuff.positiveLocalisationText = (enemyResearchFocusBuff.negativeLocalisationText = empty2);
			enemyResearchFocusBuff.RefreshTooltip();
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
		CooperativeGame cooperativeGame = (CooperativeGame)CGameManager.game;
		CoopDisease coopDisease = (CoopDisease)cooperativeGame.GetMyDisease();
		CoopDisease coopDisease2 = (CoopDisease)cooperativeGame.GetTheirDisease();
		currentControlInfection = 0f;
		currentControlLethality = 0f;
		currentInefficiencyMultiplier = 1f;
		currentCorpseTransmission = 0f;
		currentParasiteCorpseDNA = 0f;
		currentParasiteSeverityIncrease = 0;
		currentFungusBuffState = false;
		currentResearchFocusMod = 0f;
		enemyControlInfection = 0f;
		enemyControlLethality = 0f;
		enemyInefficiencyMultiplier = 1f;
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
		controlNexusBuff.ForceValue(1f);
		enemyNexusBuff.ForceValue(1f);
		controlCorpseBuff.ForceValue(currentCorpseTransmission, coopDisease.corpseIncomeTurnDNA.ToString());
		enemyCorpseBuff.ForceValue(enemyCorpseTransmission, coopDisease2.corpseIncomeTurnDNA.ToString());
		controlParasiteCorpseBuff.ForceValue(0f);
		enemyParasiteCorpseBuff.ForceValue(0f);
		controlFungusBuff.SetFromValue(0f);
		enemyFungusBuff.SetFromValue(0f);
		controlResearchFocusBuff.ForceValue(CalculateResearchFocusBuffIconValue(currentResearchFocusMod), Mathf.RoundToInt(currentResearchFocusMod * 100f).ToString());
		enemyResearchFocusBuff.ForceValue(CalculateResearchFocusBuffIconValue(enemyResearchFocusMod), Mathf.RoundToInt(enemyResearchFocusMod * 100f).ToString());
		prevPlayerCurePercentage = Mathf.FloorToInt(MPPlayerData.GetPlayerCurePercentage(coopDisease, PlayerDataContext.World));
		leftCureFlash.SetPercent(prevPlayerCurePercentage);
		prevEnemyCurePercentage = Mathf.FloorToInt(MPPlayerData.GetPlayerCurePercentage(coopDisease2, PlayerDataContext.World));
		rightCureFlash.SetPercent(prevEnemyCurePercentage);
		controlBuffGrid.Reposition();
		enemyBuffGrid.Reposition();
	}
}
