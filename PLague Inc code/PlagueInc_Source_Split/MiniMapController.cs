// Extracted from Monolith
public class MiniMapController : MonoBehaviour
{
	public Camera camera;

	public LayerMask countryLayer;

	public Transform countriesContainer;

	public int viewState;

	[Header("Colours")]
	public Color filtersHealthyColor = Color.blue;

	public Color filtersInfectedColor = Color.red;

	public Color filtersFullyInfectedColor = new Color(0.6f, 0f, 0f);

	public Color filtersOtherInfectedColor = Color.yellow;

	public Color filtersOtherFullyInfectedColor = new Color(0.6f, 0.6f, 0f);

	public Color filtersJointInfectedColor = new Color(0.5f, 0.3f, 0f);

	public Color filtersJointFullyInfectedColor = new Color(1f, 0.6f, 0f);

	public Color filtersUnknownColor = Color.gray;

	public Color filtersDeadColor = Color.black;

	public Color filtersZombieColor = Color.white;

	public Color filtersInactiveColor = Color.cyan;

	public Color filtersSimianInfectedColor = Color.yellow;

	public Color filtersSimianFullyInfectedColor = Color.white;

	public Color filtersSimianApeHealthyColor = Color.grey;

	public Color filtersSimianApeIntelligentColor = Color.green;

	public Color filtersSimianApeFullyIntelligentColor = Color.white;

	public Color filtersSimianApeDeadColor = Color.black;

	public static MiniMapController instance;

	private CWorldScreenApe worldScreenApe;

	private HashSet<Country.Trait> filtering = new HashSet<Country.Trait>();

	private Dictionary<GameObject, Country> countries = new Dictionary<GameObject, Country>();

	private Dictionary<Country, GameObject> objects = new Dictionary<Country, GameObject>();

	private Dictionary<Country, bool> countryActiveStates = new Dictionary<Country, bool>();

	public bool apeMode => worldScreenApe != null && worldScreenApe.currentTab == 1;

	private void Awake()
	{
		instance = this;
		filtering.Clear();
		CWorldScreenApe[] array = UnityEngine.Object.FindObjectsOfType(typeof(CWorldScreenApe)) as CWorldScreenApe[];
		worldScreenApe = ((array.Length <= 0) ? null : array[0]);
	}

	public void Initialise()
	{
		foreach (Transform item in countriesContainer)
		{
			GameObject gameObject = item.gameObject;
			Country country = World.instance.GetCountry(gameObject.name);
			MeshFilter component = gameObject.GetComponent<MeshFilter>();
			MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
			meshCollider.sharedMesh = component.mesh;
			countries[gameObject] = country;
			objects[country] = gameObject;
		}
	}

	private void OnEnable()
	{
		if (CGameManager.game != null)
		{
			RefreshFilters();
		}
	}

	private void OnDisable()
	{
		if (CGameManager.game != null)
		{
			RefreshFilters();
		}
	}

	public bool CountryUnderPoint(Vector3 point, out Country country)
	{
		Ray ray = camera.ScreenPointToRay(point);
		country = null;
		if (Physics.Raycast(ray, out var hitInfo, float.PositiveInfinity, countryLayer))
		{
			GameObject gameObject = hitInfo.collider.gameObject;
			if (gameObject.name != "Background")
			{
				country = countries[hitInfo.collider.gameObject];
			}
		}
		return country != null;
	}

	public void SetMiniMapActive(bool active)
	{
		if (active)
		{
			Disease disease = CNetworkManager.network.LocalPlayerInfo.disease;
			if (disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
			{
				CWorldScreenApe[] array = UnityEngine.Object.FindObjectsOfType(typeof(CWorldScreenApe)) as CWorldScreenApe[];
				worldScreenApe = ((array.Length <= 0) ? null : array[0]);
			}
			else
			{
				worldScreenApe = null;
			}
			StartCoroutine("FlashZombie");
		}
		else
		{
			StopCoroutine("FlashZombie");
		}
	}

	public void RefreshFilters()
	{
		foreach (KeyValuePair<GameObject, Country> country in countries)
		{
			MeshRenderer component = country.Key.GetComponent<MeshRenderer>();
			bool flag = true;
			foreach (Country.Trait item in filtering)
			{
				flag = flag && country.Value.hasTrait(item);
			}
			countryActiveStates[country.Value] = flag;
			Color countryColour;
			if (flag)
			{
				countryColour = GetCountryColour(country.Value);
			}
			else
			{
				GameObject gameObject = objects[country.Value];
				UnityEngine.Object.Destroy(gameObject.GetComponent<FlashCountry>());
				countryColour = filtersInactiveColor;
			}
			component.material.SetColor("_Color", countryColour);
		}
	}

	public void SetViewState(int viewState)
	{
		this.viewState = viewState;
		RefreshFilters();
	}

	public void SetTraitFiltered(Country.Trait trait, bool filtered)
	{
		if (filtered)
		{
			filtering.Add(trait);
		}
		else if (!filtered)
		{
			filtering.Remove(trait);
		}
		RefreshFilters();
	}

	public Color GetCountryColour(Country country)
	{
		if (CGameManager.localPlayerInfo == null || CGameManager.localPlayerInfo.disease == null)
		{
			return default(Color);
		}
		LocalDisease localDisease = country.GetLocalDisease(CGameManager.localPlayerInfo.disease);
		Disease disease = ((World.instance.diseases.Count <= 1) ? null : World.instance.diseases.Find((Disease x) => x != CGameManager.localPlayerInfo.disease));
		LocalDisease localDisease2 = ((disease == null) ? null : country.GetLocalDisease(disease));
		Disease.EDiseaseType diseaseType = CGameManager.localPlayerInfo.disease.diseaseType;
		if (diseaseType == Disease.EDiseaseType.SIMIAN_FLU && !apeMode)
		{
			if (localDisease != null && localDisease.infectedPopulation == 0L && country.healthyPopulation == 0L && localDisease.uninfectedPopulation == 0L)
			{
				return filtersDeadColor;
			}
			if (localDisease != null && (localDisease.infectedPopulation > 0 || localDisease.zombie > 0))
			{
				return (localDisease.uninfectedPopulation != 0L) ? filtersSimianInfectedColor : filtersSimianFullyInfectedColor;
			}
			return filtersHealthyColor;
		}
		if (diseaseType == Disease.EDiseaseType.SIMIAN_FLU && apeMode)
		{
			if (localDisease != null && localDisease.apeInfectedPopulation > 0)
			{
				return (!(localDisease.apeInfectedPercent >= 1f)) ? filtersSimianApeIntelligentColor : filtersSimianApeFullyIntelligentColor;
			}
			if (localDisease.apeHealthyPopulation > 0)
			{
				return filtersSimianApeHealthyColor;
			}
			return filtersSimianApeDeadColor;
		}
		if (CGameManager.IsMultiplayerGame)
		{
			if (viewState == 3)
			{
				if (CGameManager.game.CanSeeDots(country))
				{
					long num = country.originalPopulation - country.totalDead;
					if (country.doubleInfected)
					{
						return filtersJointFullyInfectedColor;
					}
					if (num > 0 && localDisease.allInfected >= num)
					{
						return filtersFullyInfectedColor;
					}
					if (num > 0 && localDisease2.allInfected >= num)
					{
						return filtersOtherFullyInfectedColor;
					}
					if (localDisease.allInfected > 0 && localDisease2.allInfected > 0)
					{
						return filtersJointInfectedColor;
					}
					if (localDisease.allInfected > 0)
					{
						return filtersInfectedColor;
					}
					if (localDisease2.allInfected > 0)
					{
						return filtersOtherInfectedColor;
					}
					if (country.totalHealthy <= 0)
					{
						return filtersDeadColor;
					}
				}
				return filtersUnknownColor;
			}
			LocalDisease localDisease3 = ((viewState != 1) ? localDisease2 : localDisease);
			if (localDisease3 != null && localDisease3.infectedPopulation == 0L && localDisease3.uninfectedPopulation > 0)
			{
				return filtersUnknownColor;
			}
			if (localDisease3.infectedPopulation == 0L && localDisease3.uninfectedPopulation == 0L)
			{
				return filtersDeadColor;
			}
			if ((localDisease.infectedPopulation > 0 && localDisease3.infectedPopulation > 0) || CGameManager.game.CanSeeDots(country))
			{
				if (localDisease3.uninfectedPopulation == 0L)
				{
					return (localDisease3 != localDisease) ? filtersOtherFullyInfectedColor : filtersFullyInfectedColor;
				}
				return (localDisease3 != localDisease) ? filtersOtherInfectedColor : filtersInfectedColor;
			}
			return filtersUnknownColor;
		}
		if (localDisease != null && localDisease.infectedPopulation > 0)
		{
			return (localDisease.uninfectedPopulation != 0L) ? filtersInfectedColor : filtersFullyInfectedColor;
		}
		if (country.healthyPopulation > 0)
		{
			return filtersHealthyColor;
		}
		return filtersDeadColor;
	}

	public IEnumerator FlashZombie()
	{
		Disease disease = CNetworkManager.network.LocalPlayerInfo.disease;
		while (true)
		{
			foreach (Country country in countries.Values)
			{
				LocalDisease ld = country.GetLocalDisease(disease);
				if (ld.zombie > 0)
				{
					FlashCountryColour(country, GetCountryColour(country), filtersZombieColor, 1.5f);
				}
			}
			yield return new WaitForSeconds(1.7f);
		}
	}

	public void FlashSelectedCountry(Country country)
	{
		Color col = ((!countryActiveStates[country]) ? filtersInactiveColor : GetCountryColour(country));
		FlashCountryColour(country, col, Color.white, 0.6f);
	}

	public void FlashCountryColour(Country country, Color col1, Color col2, float time)
	{
		GameObject gameObject = objects[country];
		MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
		FlashCountry flashCountry = gameObject.AddComponent<FlashCountry>();
		flashCountry.Initialise(component.material, col1, col2, time);
	}
}
