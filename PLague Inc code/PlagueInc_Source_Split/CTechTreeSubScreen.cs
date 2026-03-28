// Extracted from Monolith
public class CTechTreeSubScreen : IGameSubScreen
{
	public Technology.ETechType techType;

	private Technology lastTech;

	private bool hasClicked;

	public TechHex techHexPrefab;

	private CDiseaseScreen diseaseScreen;

	private CDiseaseTechOverviewSubScreen overviewSubScreen;

	private CUpgradeSubScreen upgradeSubScreen;

	public Transform techTreeContainer;

	private IDictionary<int, TechHex> hexes = new Dictionary<int, TechHex>();

	public override void Initialise()
	{
		base.Initialise();
		diseaseScreen = gameScreen as CDiseaseScreen;
		int num = 163;
		int num2 = 94;
		for (int i = 1; i <= 55; i++)
		{
			int num3 = i - 1;
			num3 += num3 / 11;
			float x = 0.5f * (float)num * (float)(num3 / 6);
			float num4 = num3 % 6 * num2 + num3 / 6 % 2 * num2 / 2;
			TechHex techHex = UnityEngine.Object.Instantiate(techHexPrefab, techTreeContainer.position, techTreeContainer.rotation) as TechHex;
			techHex.transform.parent = techTreeContainer;
			techHex.transform.localPosition = new Vector3(x, 0f - num4, 0f);
			techHex.transform.localScale = techHexPrefab.transform.localScale;
			techHex.techScreen = this;
			techHex.name = "TechHex: " + num3;
			techHex.SetSelected(b: false);
			techHex.SetVisibility(isVisible: false);
			hexes[i] = techHex;
		}
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (overviewSubScreen == null)
		{
			overviewSubScreen = diseaseScreen.subScreens.Find((IGameSubScreen a) => a is CDiseaseTechOverviewSubScreen) as CDiseaseTechOverviewSubScreen;
		}
		if (upgradeSubScreen == null)
		{
			upgradeSubScreen = diseaseScreen.subScreens.Find((IGameSubScreen a) => a is CUpgradeSubScreen) as CUpgradeSubScreen;
		}
		diseaseScreen.PreviewTech(null);
		if (!b)
		{
			return;
		}
		overviewSubScreen.SetTechType(techType);
		foreach (TechHex value in hexes.Values)
		{
			value.SetSelected(b: false);
		}
		Refresh();
		if (CGameManager.gameType == IGame.GameType.Tutorial && TutorialSystem.IsModuleActive("12B"))
		{
			PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
			pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
		}
	}

	public override void Refresh()
	{
		base.Refresh();
		List<TechHex> list = new List<TechHex>(hexes.Values);
		foreach (TechHex item in list)
		{
			item.SetVisibility(isVisible: false);
		}
		Disease disease = diseaseScreen.disease;
		Disease disease2 = null;
		if (CGameManager.gameType == IGame.GameType.CoopMP)
		{
			disease2 = (CGameManager.game as CooperativeGame).GetTheirDisease();
		}
		for (int i = 0; i < disease.technologies.Count; i++)
		{
			Technology technology = disease.technologies[i];
			if (technology.gridType != techType || (!disease.IsTechEvolved(technology) && !disease.CanEvolve(technology)))
			{
				continue;
			}
			if (!hexes.ContainsKey(technology.gridPosition))
			{
				UnityEngine.Debug.Log("NO HEX FOR: " + technology.gridPosition + " for tech: " + technology.name);
			}
			else
			{
				if (CGameManager.gameType == IGame.GameType.CoopMP)
				{
					hexes[technology.gridPosition].SetTechCoop(disease, technology, disease.IsTechEvolved(technology), disease2.IsTechEvolved(technology), disease.GetEvolveCost(technology) <= disease.evoPoints);
				}
				else
				{
					hexes[technology.gridPosition].SetTech(disease, technology, disease.IsTechEvolved(technology), disease.GetEvolveCost(technology) <= disease.evoPoints);
				}
				list.Remove(hexes[technology.gridPosition]);
			}
		}
		for (int j = 0; j < disease.technologies.Count; j++)
		{
			Technology technology2 = disease.technologies[j];
			if (technology2.gridType != techType || !hexes.ContainsKey(technology2.gridPosition) || hexes[technology2.gridPosition].visible)
			{
				continue;
			}
			int[] array = new int[6] { -1, 1, -6, -5, 5, 6 };
			int num = technology2.gridPosition - 1;
			num += num / 11;
			if (num % 12 >= 6)
			{
				if (num % 6 == 0)
				{
					array[0] = 0;
				}
				else if (num % 6 == 4)
				{
					array[1] = 0;
				}
			}
			else if (num % 6 == 0)
			{
				array[0] = 0;
				array[2] = 0;
				array[4] = 0;
			}
			else if (num % 6 == 5)
			{
				array[1] = 0;
				array[3] = 0;
				array[5] = 0;
			}
			int[] array2 = array;
			foreach (int num2 in array2)
			{
				if (num2 == 0)
				{
					continue;
				}
				int num3 = technology2.gridPosition + num2;
				if (num3 >= 0 && hexes.ContainsKey(num3) && hexes[num3].visible)
				{
					if (list.Contains(hexes[technology2.gridPosition]))
					{
						hexes[technology2.gridPosition].SetAlmostAvailable();
						list.Remove(hexes[technology2.gridPosition]);
					}
					break;
				}
			}
		}
	}

	public void TechSelected(Technology tech, TechHex hex = null)
	{
		if (CGameManager.gameType == IGame.GameType.Tutorial)
		{
			if (TutorialSystem.IsModuleActive("13A") || TutorialSystem.IsModuleActive("14A") || TutorialSystem.IsModuleActive("14B"))
			{
				return;
			}
			if (TutorialSystem.IsModuleActive("13B") && tech != null && tech.name == "Livestock 1")
			{
				PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
				pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
			}
			else if ((TutorialSystem.IsModuleActive("13B") || TutorialSystem.IsModuleActive("13C")) && (tech == null || tech.name != "Livestock 1"))
			{
				return;
			}
		}
		if (lastTech != null)
		{
			hexes[lastTech.gridPosition].SetSelected(b: false);
		}
		if (tech != null)
		{
			hasClicked = true;
			hexes[tech.gridPosition].SetSelected(b: true);
		}
		if (lastTech != tech)
		{
			CSoundManager.instance.PlaySFX("buttonclick");
		}
		lastTech = tech;
		diseaseScreen.PreviewTech(tech);
		upgradeSubScreen.SetUpgrade(hex, lastTech, diseaseScreen.disease);
		diseaseScreen.SetActiveSubScreen((tech != null) ? diseaseScreen.diseaseUpgradeScreen : diseaseScreen.diseaseUpgradeDefault);
	}

	private void LateUpdate()
	{
		if (!hasClicked && (Input.GetMouseButtonUp(0) || CSteamControllerManager.instance.GetActionUp(ESteamControllerDigitalAction.disease_select)))
		{
			if (!CUIManager.instance.IsHovering())
			{
				TechSelected(null);
			}
		}
		else if (Input.GetMouseButtonDown(1))
		{
			TechSelected(null);
		}
		hasClicked = false;
	}
}
