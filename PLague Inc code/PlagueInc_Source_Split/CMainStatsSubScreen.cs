// Extracted from Monolith
public class CMainStatsSubScreen : CMainSubScreen
{
	[Header("Toggles")]
	public UIToggle toggleSP;

	public UIToggle toggleVS;

	public UIToggle toggleCoop;

	public UIToggle toggleGlobal;

	[Header("Stats Objects")]
	public CStatsObject statsTemplate;

	public UITable statsTable;

	public int maxStatsObjects = 20;

	public UIScrollBar scrollBar;

	private CStatsObject[] statsObjects;

	private string[] countryTxtLines;

	private string[] geneTxtLinesSP;

	private string[] geneTxtLinesVS;

	private string[] geneTxtLinesCoop;

	private IPlayerInfo player;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(toggleSP.onChange, SetCategory);
		EventDelegate.Set(toggleVS.onChange, SetCategory);
		EventDelegate.Set(toggleCoop.onChange, SetCategory);
		EventDelegate.Set(toggleGlobal.onChange, SetCategory);
		statsObjects = new CStatsObject[maxStatsObjects];
		for (int i = 0; i < maxStatsObjects; i++)
		{
			statsObjects[i] = NGUITools.AddChild(statsTable.gameObject, statsTemplate.gameObject).GetComponent<CStatsObject>();
		}
		countryTxtLines = EncodedResources.Load("Data/World/countries").text.Replace("\r\n", "\n").Split('\n');
		geneTxtLinesSP = EncodedResources.Load("Data/Genes/genes").text.Replace("\r\n", "\n").Split('\n');
		geneTxtLinesVS = EncodedResources.Load("Data/Multiplayer/Genes/genes").text.Replace("\r\n", "\n").Split('\n');
		geneTxtLinesCoop = EncodedResources.Load("Data/Cooperative/Genes/genes").text.Replace("\r\n", "\n").Split('\n');
		CActionManager.instance.AddListener("SC_INPUT_TAB_LEFT", TabLeft, base.gameObject, -1);
		CActionManager.instance.AddListener("SC_INPUT_TAB_RIGHT", TabRight, base.gameObject, -1);
	}

	private void OnEnable()
	{
		SetCategory();
	}

	private void TabLeft(CActionManager.ActionType actionType)
	{
		if (actionType == CActionManager.ActionType.START)
		{
			if (toggleSP.value)
			{
				toggleSP.value = false;
				toggleCoop.value = true;
			}
			else if (toggleVS.value)
			{
				toggleVS.value = false;
				toggleSP.value = true;
			}
			else if (toggleCoop.value)
			{
				toggleCoop.value = false;
				toggleVS.value = true;
			}
			UIToggle.current = null;
			SetCategory();
		}
	}

	private void TabRight(CActionManager.ActionType actionType)
	{
		if (actionType == CActionManager.ActionType.START)
		{
			if (toggleSP.value)
			{
				toggleSP.value = false;
				toggleVS.value = true;
			}
			else if (toggleVS.value)
			{
				toggleVS.value = false;
				toggleCoop.value = true;
			}
			else if (toggleCoop.value)
			{
				toggleCoop.value = false;
				toggleSP.value = true;
			}
			UIToggle.current = null;
			SetCategory();
		}
	}

	public void SetCategory()
	{
		string text = "Toggle_Stats_SP";
		if (UIToggle.current != null && UIToggle.current.value)
		{
			text = UIToggle.current.name;
		}
		else if (UIToggle.current == null)
		{
			if (toggleSP.value)
			{
				text = toggleSP.name;
			}
			else if (toggleVS.value)
			{
				text = toggleVS.name;
			}
			else if (toggleCoop.value)
			{
				text = toggleCoop.name;
			}
		}
		player = player ?? CNetworkManager.network.LocalPlayerInfo;
		switch (text)
		{
		case "Toggle_Stats_SP":
			ShowSPStats();
			break;
		case "Toggle_Stats_VS":
			ShowVSStats();
			break;
		case "Toggle_Stats_Coop":
			ShowCoopStats();
			break;
		case "Toggle_Stats_Global":
			ShowGlobalStats();
			break;
		}
		statsTable.ForceRefresh(delegate
		{
			scrollBar.value = 0f;
		});
	}

	protected void ShowSPStats()
	{
		int num = 0;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Total_Infected");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.SP_Lifetime_Infected);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Total_Killed");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.SP_Lifetime_Killed);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Total_Cured");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.SP_Lifetime_Cured);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Total_Zombies");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.SP_Lifetime_Zombies);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Total_Apes");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.SP_Lifetime_Apes);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Games_Won");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.SP_Lifetime_Games_Won);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_DNA_Spent");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.SP_Lifetime_DNA_Spent);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Bubbles_Popped");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.SP_Lifetime_Bubbles_Popped);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Quickest_Win");
		statsObjects[num].value.text = GetTimeString(player.playerStats.SP_Quickest_Win);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Quickest_Loss");
		statsObjects[num].value.text = GetTimeString(player.playerStats.SP_Quickest_Loss);
		num++;
		string text = "SP_Start_Country_";
		int num2 = 0;
		string empty = string.Empty;
		string text2 = "SP_GENE_";
		int num3 = 0;
		string empty2 = string.Empty;
		int num4 = 0;
		int num5 = 0;
		string text3 = "SP_Scenario_";
		int num6 = 0;
		string empty3 = string.Empty;
		int num7 = 0;
		int num8 = 0;
		string text4 = "SP_DISEASE_";
		int num9 = 0;
		string text5 = string.Empty;
		int num10 = 2;
		FieldInfo[] fields = typeof(PlayerStats).GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (fieldInfo.FieldType != typeof(int))
			{
				continue;
			}
			int num11 = (int)fieldInfo.GetValue(player.playerStats);
			if (fieldInfo.Name.Contains(text) && num11 > num2)
			{
				empty = fieldInfo.Name;
				num2 = num11;
			}
			else if (fieldInfo.Name.Contains(text2))
			{
				num4++;
				if (player.GetIntStat("GENE_" + fieldInfo.Name.Substring(text2.Length)) == 1)
				{
					num5++;
				}
				if (num11 > num3)
				{
					empty2 = fieldInfo.Name;
					num3 = num11;
				}
			}
			else if (fieldInfo.Name.Contains(text4))
			{
				string text6 = fieldInfo.Name.Substring(text4.Length);
				if (text6 != "BACTERIA" && text6 != "SIMIAN_FLU" && player.GetIntStat("UNLOCK_" + text6) == 1)
				{
					num10++;
				}
				if (num11 > num9)
				{
					text5 = text6;
					num9 = num11;
				}
			}
			else if (fieldInfo.Name.Contains(text3))
			{
				num7++;
				if (player.GetScenarioComplete(CGameManager.GetOfficialScenario(fieldInfo.Name.Substring(text3.Length)).scenTitle))
				{
					num8++;
				}
				if (num11 > num6)
				{
					empty3 = fieldInfo.Name;
					num6 = num11;
				}
			}
		}
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Fave_Start_Country");
		statsObjects[num].value.text = ((!string.IsNullOrEmpty(empty)) ? GetStringFromTxtFile(countryTxtLines, empty.Substring(text.Length)) : "-");
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Fave_Gene");
		statsObjects[num].value.text = ((!string.IsNullOrEmpty(empty2)) ? GetStringFromTxtFile(geneTxtLinesSP, empty2.Substring(text2.Length)) : "-");
		num++;
		string text7 = "-";
		if (!string.IsNullOrEmpty(text5))
		{
			foreach (int value in Enum.GetValues(typeof(Disease.EDiseaseType)))
			{
				if (value == 10 || !(((Disease.EDiseaseType)value).ToString() == text5))
				{
					continue;
				}
				text7 = CGameManager.GetDiseaseName((Disease.EDiseaseType)value);
				break;
			}
		}
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Fave_Disease");
		statsObjects[num].value.text = text7;
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Fave_Scenario");
		if (string.IsNullOrEmpty(empty3))
		{
			statsObjects[num].value.text = "-";
		}
		else
		{
			string text8 = empty3.Substring(text3.Length).ToLower();
			string text9 = EncodedResources.Load("Data/OfficialScenarios/" + text8 + ".scenario/scenario").text.Replace("\r\n", "\n");
			statsObjects[num].value.text = GetStringFromTxtFile(text9.Split('\n'), text8);
		}
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Perc_Diseases_Unlocked");
		statsObjects[num].value.text = Mathf.Clamp(100f * (float)num10 / (float)(Enum.GetNames(typeof(Disease.EDiseaseType)).Length - 1), 0f, 100f).ToString("##0") + "%";
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Perc_Genes_Unlocked");
		statsObjects[num].value.text = Mathf.Clamp(100f * (float)num5 / (float)num4, 0f, 100f).ToString("##0") + "%";
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Perc_Scenarios_Completed");
		statsObjects[num].value.text = Mathf.Clamp(100f * (float)num8 / (float)num7, 0f, 100f).ToString("##0") + "%";
		num++;
		for (int j = 0; j < statsObjects.Length; j++)
		{
			statsObjects[j].highlight.SetActive(j % 2 == 0);
			statsObjects[j].gameObject.SetActive(j < num);
		}
	}

	protected void ShowVSStats()
	{
		int num = 0;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Total_Infected");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.MP_VS_Lifetime_Infected);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Total_Killed");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.MP_VS_Lifetime_Killed);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Total_Cured");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.MP_VS_Lifetime_Cured);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Games_Won");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.MP_VS_Lifetime_Games_Won);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_DNA_Spent");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.MP_VS_Lifetime_DNA_Spent);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Bubbles_Popped");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.MP_VS_Lifetime_Bubbles_Popped);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Quickest_Win");
		statsObjects[num].value.text = GetTimeString(player.playerStats.MP_VS_Quickest_Win);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Quickest_Loss");
		statsObjects[num].value.text = GetTimeString(player.playerStats.MP_VS_Quickest_Loss);
		num++;
		string text = "MP_VS_Start_Country_";
		int num2 = 0;
		string empty = string.Empty;
		string text2 = "MP_VS_GENE_";
		int num3 = 0;
		string empty2 = string.Empty;
		int num4 = 0;
		string text3 = "MP_VS_DISEASE_";
		int num5 = 0;
		string text4 = string.Empty;
		int num6 = 1;
		FieldInfo[] fields = typeof(PlayerStats).GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (fieldInfo.FieldType != typeof(int))
			{
				continue;
			}
			int num7 = (int)fieldInfo.GetValue(player.playerStats);
			if (fieldInfo.Name.Contains(text) && num7 > num2)
			{
				empty = fieldInfo.Name;
				num2 = num7;
			}
			else if (fieldInfo.Name.Contains(text2))
			{
				if (player.GetIntStat("GENE_" + fieldInfo.Name.Substring(text2.Length)) == 1)
				{
					num4++;
				}
				if (num7 > num3)
				{
					empty2 = fieldInfo.Name;
					num3 = num7;
				}
			}
			else if (fieldInfo.Name.Contains(text3))
			{
				string text5 = fieldInfo.Name.Substring(text3.Length);
				if (text5 != "BACTERIA" && player.GetIntStat("UNLOCK_MP_" + text5) == 1)
				{
					num6++;
				}
				if (num7 > num5)
				{
					text4 = text5;
					num5 = num7;
				}
			}
		}
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Fave_Start_Country");
		statsObjects[num].value.text = ((!string.IsNullOrEmpty(empty)) ? GetStringFromTxtFile(countryTxtLines, empty.Substring(text.Length)) : "-");
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Fave_Gene");
		statsObjects[num].value.text = ((!string.IsNullOrEmpty(empty2)) ? GetStringFromTxtFile(geneTxtLinesSP, empty2.Substring(text2.Length)) : "-");
		num++;
		string text6 = "-";
		if (!string.IsNullOrEmpty(text4))
		{
			foreach (int value in Enum.GetValues(typeof(Disease.EDiseaseType)))
			{
				if (value == 10 || !(((Disease.EDiseaseType)value).ToString() == text4))
				{
					continue;
				}
				text6 = CGameManager.GetDiseaseName((Disease.EDiseaseType)value);
				break;
			}
		}
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Fave_Disease");
		statsObjects[num].value.text = text6;
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Num_Diseases_Unlocked");
		statsObjects[num].value.text = num6.ToString();
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Num_Genes_Unlocked");
		statsObjects[num].value.text = num4.ToString();
		num++;
		for (int j = 0; j < statsObjects.Length; j++)
		{
			statsObjects[j].highlight.SetActive(j % 2 == 0);
			statsObjects[j].gameObject.SetActive(j < num);
		}
	}

	protected void ShowCoopStats()
	{
		int num = 0;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Total_Infected");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.MP_Coop_Lifetime_Infected);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Total_Killed");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.MP_Coop_Lifetime_Killed);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Total_Cured");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.MP_Coop_Lifetime_Cured);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Games_Won");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.MP_Coop_Lifetime_Games_Won);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_DNA_Spent");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.MP_Coop_Lifetime_DNA_Spent);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Bubbles_Popped");
		statsObjects[num].value.text = GetLargeNumberString(player.playerStats.MP_Coop_Lifetime_Bubbles_Popped);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Quickest_Win");
		statsObjects[num].value.text = GetTimeString(player.playerStats.MP_Coop_Quickest_Win);
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Quickest_Loss");
		statsObjects[num].value.text = GetTimeString(player.playerStats.MP_Coop_Quickest_Loss);
		num++;
		string text = "MP_Coop_Start_Country_";
		int num2 = 0;
		string empty = string.Empty;
		string text2 = "MP_Coop_GENE_";
		int num3 = 0;
		string empty2 = string.Empty;
		int num4 = 0;
		string text3 = "MP_Coop_DISEASE_";
		int num5 = 0;
		string text4 = string.Empty;
		int num6 = 1;
		FieldInfo[] fields = typeof(PlayerStats).GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (fieldInfo.FieldType != typeof(int))
			{
				continue;
			}
			int num7 = (int)fieldInfo.GetValue(player.playerStats);
			if (fieldInfo.Name.Contains(text) && num7 > num2)
			{
				empty = fieldInfo.Name;
				num2 = num7;
			}
			else if (fieldInfo.Name.Contains(text2))
			{
				if (player.GetIntStat("GENE_Coop_" + fieldInfo.Name.Substring(text2.Length)) == 1)
				{
					num4++;
				}
				if (num7 > num3)
				{
					empty2 = fieldInfo.Name;
					num3 = num7;
				}
			}
			else if (fieldInfo.Name.Contains(text3))
			{
				string text5 = fieldInfo.Name.Substring(text3.Length);
				if (text5 != "BACTERIA" && player.GetIntStat("UNLOCK_MP_Coop_" + text5) == 1)
				{
					num6++;
				}
				if (num7 > num5)
				{
					text4 = text5;
					num5 = num7;
				}
			}
		}
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Fave_Start_Country");
		statsObjects[num].value.text = ((!string.IsNullOrEmpty(empty)) ? GetStringFromTxtFile(countryTxtLines, empty.Substring(text.Length)) : "-");
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Fave_Gene");
		statsObjects[num].value.text = ((!string.IsNullOrEmpty(empty2)) ? GetStringFromTxtFile(geneTxtLinesSP, empty2.Substring(text2.Length)) : "-");
		num++;
		string text6 = "-";
		if (!string.IsNullOrEmpty(text4))
		{
			foreach (int value in Enum.GetValues(typeof(Disease.EDiseaseType)))
			{
				if (value == 10 || !(((Disease.EDiseaseType)value).ToString() == text4))
				{
					continue;
				}
				text6 = CGameManager.GetDiseaseName((Disease.EDiseaseType)value);
				break;
			}
		}
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Fave_Disease");
		statsObjects[num].value.text = text6;
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Num_Diseases_Unlocked");
		statsObjects[num].value.text = num6.ToString();
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Num_Genes_Unlocked");
		statsObjects[num].value.text = num4.ToString();
		num++;
		for (int j = 0; j < statsObjects.Length; j++)
		{
			statsObjects[j].highlight.SetActive(j % 2 == 0);
			statsObjects[j].gameObject.SetActive(j < num);
		}
	}

	protected void ShowGlobalStats()
	{
		player.RequestGlobalStats();
		int num = 0;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Total_Infected");
		statsObjects[num].value.text = GetLargeNumberString(player.GetGlobalFloatStat("SP_Lifetime_Infected") + player.GetGlobalFloatStat("MP_VS_Lifetime_Infected") + player.GetGlobalFloatStat("MP_Coop_Lifetime_Infected"));
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Total_Killed");
		statsObjects[num].value.text = GetLargeNumberString(player.GetGlobalFloatStat("SP_Lifetime_Killed") + player.GetGlobalFloatStat("MP_VS_Lifetime_Killed") + player.GetGlobalFloatStat("MP_Coop_Lifetime_Killed"));
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Total_Cured");
		statsObjects[num].value.text = GetLargeNumberString(player.GetGlobalFloatStat("SP_Lifetime_Cured") + player.GetGlobalFloatStat("MP_VS_Lifetime_Cured") + player.GetGlobalFloatStat("MP_Coop_Lifetime_Cured"));
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Games_Won");
		statsObjects[num].value.text = GetLargeNumberString(player.GetGlobalFloatStat("SP_Lifetime_Games_Won") + player.GetGlobalFloatStat("MP_VS_Lifetime_Games_Won") + player.GetGlobalFloatStat("MP_Coop_Lifetime_Games_Won"));
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_DNA_Spent");
		statsObjects[num].value.text = GetLargeNumberString(player.GetGlobalFloatStat("SP_Lifetime_DNA_Spent") + player.GetGlobalFloatStat("MP_VS_Lifetime_DNA_Spent") + player.GetGlobalFloatStat("MP_Coop_Lifetime_DNA_Spent"));
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Bubbles_Popped");
		statsObjects[num].value.text = GetLargeNumberString(player.GetGlobalFloatStat("SP_Lifetime_Bubbles_Popped") + player.GetGlobalFloatStat("MP_VS_Lifetime_Bubbles_Popped") + player.GetGlobalFloatStat("MP_Coop_Lifetime_Bubbles_Popped"));
		num++;
		string[] array = new string[3] { "SP_Start_Country_", "MP_VS_Start_Country_", "MP_Coop_Start_Country_" };
		int num2 = 0;
		string text = string.Empty;
		string[] array2 = new string[3] { "SP_GENE_", "MP_VS_GENE_", "MP_Coop_GENE_" };
		int num3 = 0;
		string text2 = string.Empty;
		string text3 = "SP_Scenario_";
		int num4 = 0;
		string empty = string.Empty;
		string[] array3 = new string[3] { "SP_DISEASE_", "MP_VS_DISEASE_", "MP_Coop_DISEASE_" };
		int num5 = 0;
		string text4 = string.Empty;
		FieldInfo[] fields = typeof(PlayerStats).GetFields();
		FieldInfo[] array4 = fields;
		foreach (FieldInfo fieldInfo in array4)
		{
			if (fieldInfo.FieldType != typeof(int))
			{
				continue;
			}
			int globalIntStat = player.GetGlobalIntStat(fieldInfo.Name);
			bool flag = false;
			for (int j = 0; j < array.Length; j++)
			{
				if (fieldInfo.Name.Contains(array[j]) && globalIntStat > num2)
				{
					text = fieldInfo.Name.Substring(array[j].Length);
					num2 = globalIntStat;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			for (int j = 0; j < array2.Length; j++)
			{
				if (fieldInfo.Name.Contains(array2[j]) && globalIntStat > num3)
				{
					text2 = fieldInfo.Name.Substring(array2[j].Length);
					num3 = globalIntStat;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			for (int j = 0; j < array3.Length; j++)
			{
				if (fieldInfo.Name.Contains(array3[j]) && globalIntStat > num5)
				{
					text4 = fieldInfo.Name.Substring(array3[j].Length);
					num5 = globalIntStat;
					flag = true;
					break;
				}
			}
			if (!flag && fieldInfo.Name.Contains(text3) && globalIntStat > num4)
			{
				empty = fieldInfo.Name;
				num4 = globalIntStat;
			}
		}
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Fave_Start_Country");
		statsObjects[num].value.text = ((!string.IsNullOrEmpty(text)) ? GetStringFromTxtFile(countryTxtLines, text) : "-");
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Fave_Gene");
		statsObjects[num].value.text = ((!string.IsNullOrEmpty(text2)) ? GetStringFromTxtFile(geneTxtLinesSP, text2) : "-");
		num++;
		string text5 = "-";
		if (!string.IsNullOrEmpty(text4))
		{
			foreach (int value in Enum.GetValues(typeof(Disease.EDiseaseType)))
			{
				if (value == 10 || !(((Disease.EDiseaseType)value).ToString() == text4))
				{
					continue;
				}
				text5 = CGameManager.GetDiseaseName((Disease.EDiseaseType)value);
				break;
			}
		}
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Fave_Disease");
		statsObjects[num].value.text = text5;
		num++;
		statsObjects[num].stat.text = CLocalisationManager.GetText("FE_Stats_Fave_Scenario");
		if (string.IsNullOrEmpty(empty))
		{
			statsObjects[num].value.text = "-";
		}
		else
		{
			string text6 = empty.Substring(text3.Length).ToLower();
			string text7 = EncodedResources.Load("Data/OfficialScenarios/" + text6 + ".scenario/scenario").text.Replace("\r\n", "\n");
			statsObjects[num].value.text = GetStringFromTxtFile(text7.Split('\n'), text6);
		}
		num++;
		for (int k = 0; k < statsObjects.Length; k++)
		{
			statsObjects[k].highlight.SetActive(k % 2 == 0);
			statsObjects[k].gameObject.SetActive(k < num);
		}
	}

	private string GetLargeNumberString(float number)
	{
		string empty = string.Empty;
		if (number <= 0f)
		{
			return "0";
		}
		if (number < 1000000f)
		{
			return number.ToString("#,##0");
		}
		if (number < 100000000f)
		{
			return (number / 1000000f).ToString("0.#") + "m";
		}
		if (number < 1E+09f)
		{
			return (number / 1000000f).ToString("0") + "m";
		}
		if (number < 1E+11f)
		{
			return (number / 1E+09f).ToString("0.#") + "bn";
		}
		if (number < 1E+12f)
		{
			return (number / 1E+09f).ToString("0") + "bn";
		}
		if (number < 1E+14f)
		{
			return (number / 1E+12f).ToString("0.#") + "tn";
		}
		return (number / 1E+12f).ToString("#,##0") + "tn";
	}

	private string GetTimeString(int seconds)
	{
		if (seconds <= 0)
		{
			return "-";
		}
		int num = seconds % 60;
		int num2 = (int)((float)seconds / 60f % 60f);
		int num3 = (int)((float)seconds / 3600f % 60f);
		return num3 + ":" + num2.ToString("00") + ":" + num.ToString("00");
	}

	private string GetStringFromTxtFile(string[] txtLines, string id)
	{
		if (string.IsNullOrEmpty(id) || txtLines == null)
		{
			return "-";
		}
		bool flag = false;
		for (int i = 0; i < txtLines.Length; i++)
		{
			if (flag)
			{
				return txtLines[i].Split(":".ToCharArray(), 2)[1];
			}
			if (txtLines[i].Trim() == id + ":")
			{
				flag = true;
			}
		}
		return "-";
	}
}
