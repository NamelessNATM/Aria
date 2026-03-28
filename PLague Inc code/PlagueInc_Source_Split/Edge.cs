// Extracted from Monolith
		public struct Edge
		{
			public int v1;

			public int v2;

			public int triangleIndex;

			public Edge(int aV1, int aV2, int aIndex)
			{
				v1 = aV1;
				v2 = aV2;
				triangleIndex = aIndex;
			}
		}

		public static List<Edge> GetEdges(int[] aIndices)
		{
			List<Edge> list = new List<Edge>();
			for (int i = 0; i < aIndices.Length; i += 3)
			{
				int num = aIndices[i];
				int num2 = aIndices[i + 1];
				int num3 = aIndices[i + 2];
				list.Add(new Edge(num, num2, i));
				list.Add(new Edge(num2, num3, i));
				list.Add(new Edge(num3, num, i));
			}
			return list;
		}

		public static List<Edge> FindBoundary(List<Edge> aEdges)
		{
			List<Edge> list = new List<Edge>(aEdges);
			for (int num = list.Count - 1; num > 0; num--)
			{
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					if (list[num].v1 == list[num2].v2 && list[num].v2 == list[num2].v1)
					{
						list.RemoveAt(num);
						list.RemoveAt(num2);
						num--;
						break;
					}
				}
			}
			return list;
		}
	}

	public static CInterfaceManager instance;

	[Header("Bonus Bubbles")]
	public BonusObject templateCountrySelect;

	public BonusObject templateInfect;

	public BonusObject templateDNA;

	public BonusObject templateCure;

	public BonusObject templateNeurax;

	public BonusObject templateDeath;

	public BonusObject templateNecroa;

	public BonusObject templateApeColony;

	public BonusObject templateVampireLair;

	public BonusObject templateInfectOther;

	public BonusObject templateDNAOther;

	public BonusObject templateCureOther;

	public BonusObject templateNeuraxOther;

	public BonusObject templateDeathOther;

	public BonusObject templateNexusFound;

	public BonusObject templateNexusDNA;

	public BonusObject templateDoubleInfectedDNA;

	public BonusObject templateNuke;

	public BonusObject templateCountrySelectP2Intention;

	public BonusObject templateCountrySelectP2Selected;

	public TimedObject templateMyImmuneShockObject;

	public TimedObject templateTheirImmuneShockObject;

	public TimedObject templateMyBenignMimicObject;

	public TimedObject templateTheirBenignMimicObject;

	public TimedObject templateMyInfectBoostObject;

	public TimedObject templateTheirInfectBoostObject;

	public TimedObject templateMyLethalBoostObject;

	public TimedObject templateTheirLethalBoostObject;

	public GameObject templateNukeExplosion;

	public float minBonusScale;

	public float maxBonusScale;

	[Header("Necroa")]
	public NecroaReanimateDisplay templateNecroaDisplay;

	public GameObject parentNecroaDisplay;

	[Header("Vehicles")]
	public BoatObject[] boatPrefab;

	public PlaneObject[] planePrefab;

	public PlaneObject zcomPlanePrefab;

	public HordeObject hordePrefab;

	public HordeObject apeHordePrefab;

	public VampireTravelObject vampireHordePrefab;

	public DroneObject dronePrefab;

	public TargetingDroneObject targetingDronePrefab;

	public MissileObject missilePrefab;

	[Header("Other Prefabs")]
	public NexusObject nexusPrefab;

	public NexusObject otherNexusPrefab;

	public FortObject zcomPrefab;

	public ApeLabObject labPrefab;

	public ApeLabObject vampLabPrefab;

	public ApeColonyObject colonyPrefab;

	public CoopLabObject coopLabPrefab;

	public CastleObject castlePrefab;

	public VampireObject vampirePrefab;

	public FortObject templarFortPrefab;

	[Header("Cameras")]
	public Camera geometryCamera;

	public Camera_Zoom mpWorldCamera;

	[Header("Layers")]
	public LayerMask countryLayer;

	public LayerMask bubbleLayer;

	[Header("Colours")]
	public Color colorNormal = Color.white;

	public Color colorCure = new Color(0.215f, 0.576f, 0.917f);

	public Color colorNeurax = new Color(0.77f, 0.3f, 0f);

	public Color colorFort = new Color(0.115f, 0.376f, 0.917f);

	public Color colorInfected = new Color(0.115f, 0.376f, 0.917f);

	public Color colorNormalRef = Color.white;

	public Color colorCureRef = new Color(0.215f, 0.576f, 0.917f);

	public Color colorNeuraxRef = new Color(0.77f, 0.3f, 0f);

	public Color colorFortRef = new Color(0.115f, 0.376f, 0.917f);

	public Color colorInfectedRef = new Color(0.115f, 0.376f, 0.917f);

	public Color colorLineDisabled = new Color(0.5f, 0.5f, 0.5f);

	public HighlightColourSet defaultAAHighlightSet;

	public List<HighlightColourSet> AAHighlightSets = new List<HighlightColourSet>();

	public HighlightColourSet currentAAHighlightSet;

	[Header("Cursors")]
	public Texture2D[] cursorNormal;

	public Texture2D[] cursorNeurax;

	public Texture2D[] cursorHorde;

	public Texture2D[] cursorReanimate;

	public Texture2D[] cursorApeHorde;

	public Texture2D[] cursorApeColonyHorde;

	public Texture2D[] cursorApeCreateColony;

	public Texture2D[] cursorApeRampage;

	public Texture2D[] cursorUnscheduledFlight;

	public Texture2D[] cursorNuclearStrike;

	public Texture2D[] cursorImmuneShock;

	public Texture2D[] cursorBenignMimic;

	public Texture2D[] cursorInfectBoost;

	public Texture2D[] cursorLethalBoost;

	public Texture2D[] cursorBloodRage;

	public Texture2D[] cursorVampTravel;

	public Texture2D[] cursorVampLair;

	public ECursorMode cursorMode;

	[Header("Disease")]
	public MonoBehaviour[] diseaseCameraEffects;

	[Header("Geometry")]
	public Animation[] diseaseGeometryAnimations;

	public GameObject diseaseGeometryContainer;

	private DiseaseGeometry3D[] diseaseGeometry;

	public GameObject[] cureGeometry;

	private DiseaseGeometryLayer[] cureGeometryLayers;

	[Header("Misc")]
	public int countryStateRandomChangeTurns = 5;

	public SplineLineApproximater splineRenderer;

	public PortObject[] mpPortObjects;

	public Color zComBorderColor = new Color32(4, 73, 198, 200);

	public float zComBorderPulseSpeed = 1f;

	public Color apeRampageBorderColor = new Color32(200, 0, 0, 200);

	private Dictionary<string, Dictionary<string, RouteBoat>> mpRoutes = new Dictionary<string, Dictionary<string, RouteBoat>>();

	private List<ForcedBubble> forcedBubbles = new List<ForcedBubble>();

	[HideInInspector]
	public CountryView mpTargetBubbleStart;

	[HideInInspector]
	public BonusObject splineBubble;

	[HideInInspector]
	public GemObject movingGem;

	[HideInInspector]
	public Vector3 splineEndPosition;

	[HideInInspector]
	public Vector3 splineStartPosition;

	[HideInInspector]
	public NexusObject nexusObject;

	[HideInInspector]
	public NexusObject otherNexusObject;

	[HideInInspector]
	public BonusObject nukeBubble;

	internal Disease localPlayerDisease;

	private IGame mpGame;

	[NonSerialized]
	public List<BonusObject> mpBonuses = new List<BonusObject>();

	internal List<ScaleObject> mpScaleObjects = new List<ScaleObject>();

	[NonSerialized]
	public Dictionary<string, NexusObject> nexusMap = new Dictionary<string, NexusObject>();

	private Dictionary<string, FortObject> fortsMap = new Dictionary<string, FortObject>();

	private Dictionary<string, ApeLabObject> labMap = new Dictionary<string, ApeLabObject>();

	private Dictionary<string, ApeColonyObject> colonyMap = new Dictionary<string, ApeColonyObject>();

	private Dictionary<string, CoopLabObject> coopLabMap = new Dictionary<string, CoopLabObject>();

	private Dictionary<string, CastleObject> castleMap = new Dictionary<string, CastleObject>();

	private Dictionary<int, VampireObject> vampireMap = new Dictionary<int, VampireObject>();

	private BonusObject mpLastObjectClicked;

	private Texture2D[] cursorCurrent;

	private BonusObject mpUserBubble;

	private BonusObject mpP2UserBubble;

	private Country countryStateShowing;

	private int countryStateChangeCounter;

	private List<Country> countryStateChanged = new List<Country>();

	private int lastTechTotal;

	private DiseaseGeometry3D selectedDiseaseGeometry;

	public Vector3 mapHoverPoint;

	internal CountryView currentCountry;

	private List<ParticleSystem> activeParticleSystems = new List<ParticleSystem>();

	public float borderDistForCountrySelect = 0.285f;

	public float closedDestroyedFadedDelay = 5f;

	[Header("Gems")]
	public GemObject gemTemplate;

	private List<GemObject> gemObjects = new List<GemObject>();

	private Dictionary<GemEffect, GemObject> activeGemObjects = new Dictionary<GemEffect, GemObject>();

	[NonSerialized]
	public List<TimedObject> aaObjects = new List<TimedObject>();

	public bool mbBubbleClick;

	internal float gameTime;

	private List<UIDraggablePanel> dragPanels = new List<UIDraggablePanel>();

	public float dragSpeed = 1f;

	internal IDictionary<string, CountryView> countryMap = new Dictionary<string, CountryView>();

	internal IDictionary<CountryView, List<EdgeHelpers.Edge>> countryBoundaries = new Dictionary<CountryView, List<EdgeHelpers.Edge>>();

	private CountryView selectedCountryView;

	private CountryView p2SelectedCountryView;

	private CountryView p2IntentSelectedCountryView;

	private CountryView mouseDownCountryView;

	private BaseMapScreen mapScreen;

	public MultiplayerResultOverlay resultOverlay;

	private Texture2D currentCursorTexture;

	public CountryView SelectedCountryView
	{
		get
		{
			return selectedCountryView;
		}
		set
		{
			selectedCountryView = value;
			if (CHUDScreen.instance.gameObject.activeSelf)
			{
				CHUDScreen.instance.DisplayCurrentContext();
			}
		}
	}

	public CountryView P2SelectedCountryView
	{
		get
		{
			return p2SelectedCountryView;
		}
		set
		{
			p2SelectedCountryView = value;
		}
	}

	public CountryView P2IntentSelectedCountryView
	{
		get
		{
			return p2IntentSelectedCountryView;
		}
		set
		{
			p2IntentSelectedCountryView = value;
		}
	}

	public CountryView HoverCountry { get; set; }

	public static bool ZombiesActive
	{
		get
		{
			Disease disease = instance.localPlayerDisease;
			return disease.diseaseType == Disease.EDiseaseType.NECROA && (disease.zday || disease.zdayDone);
		}
	}

	public EHudTabMode TabMode { get; set; }

	private void Awake()
	{
		instance = this;
		base.enabled = false;
		diseaseGeometry = diseaseGeometryContainer.GetComponentsInChildren<DiseaseGeometry3D>();
		cureGeometryLayers = new DiseaseGeometryLayer[cureGeometry.Length];
	}

	public void Initialise()
	{
		cursorMode = ECursorMode.NORMAL;
		base.enabled = true;
		mpWorldCamera.enabled = true;
		for (int i = 0; i < cureGeometryLayers.Length; i++)
		{
			cureGeometryLayers[i] = cureGeometry[i].GetComponent<DiseaseGeometryLayer>();
			cureGeometryLayers[i].Hide();
		}
		countryStateChanged.Clear();
		CountryStateCamera.instance.UpdateCountryState(null);
		SetScaleFactor(1f);
		TabMode = EHudTabMode.NORMAL;
		TutorialSystem.RegisterInterface(this);
		foreach (KeyValuePair<string, CountryView> item in countryMap)
		{
			countryBoundaries[item.Value] = EdgeHelpers.FindBoundary(EdgeHelpers.GetEdges(item.Value.colliderMesh.mesh.triangles));
		}
	}

	public void Cleanup()
	{
		CHUDScreen.instance.StopLoopingCureSound();
		StopAllCoroutines();
		VehicleObject[] array = UnityEngine.Object.FindObjectsOfType(typeof(VehicleObject)) as VehicleObject[];
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Recycle();
			array[i].gameObject.SetActive(value: false);
		}
		ApeColonyObject[] array2 = UnityEngine.Object.FindObjectsOfType(typeof(ApeColonyObject)) as ApeColonyObject[];
		for (int j = 0; j < array2.Length; j++)
		{
			mpScaleObjects.Remove(array2[j]);
			array2[j].Remove();
		}
		ApeLabObject[] array3 = UnityEngine.Object.FindObjectsOfType(typeof(ApeLabObject)) as ApeLabObject[];
		for (int k = 0; k < array3.Length; k++)
		{
			mpScaleObjects.Remove(array3[k]);
			array3[k].Remove();
		}
		CoopLabObject[] array4 = UnityEngine.Object.FindObjectsOfType(typeof(CoopLabObject)) as CoopLabObject[];
		for (int l = 0; l < array4.Length; l++)
		{
			mpScaleObjects.Remove(array4[l]);
			array4[l].Remove();
		}
		CastleObject[] array5 = UnityEngine.Object.FindObjectsOfType(typeof(CastleObject)) as CastleObject[];
		for (int m = 0; m < array5.Length; m++)
		{
			mpScaleObjects.Remove(array5[m]);
			array5[m].Remove();
		}
		VampireObject[] array6 = UnityEngine.Object.FindObjectsOfType(typeof(VampireObject)) as VampireObject[];
		for (int n = 0; n < array6.Length; n++)
		{
			mpScaleObjects.Remove(array6[n]);
			array6[n].Remove();
		}
		foreach (CountryView value in countryMap.Values)
		{
			value.SetSelected(CountryView.EOverlayState.OFF);
			value.Cleanup();
		}
		HoverCountry = null;
		SelectedCountryView = null;
		fortsMap.Clear();
		for (int num = 0; num < mpBonuses.Count; num++)
		{
			mpScaleObjects.Remove(mpBonuses[num]);
			UnityEngine.Object.Destroy(mpBonuses[num].gameObject);
		}
		mpBonuses.Clear();
		for (int num2 = 0; num2 < cureGeometryLayers.Length; num2++)
		{
			cureGeometryLayers[num2] = cureGeometry[num2].GetComponent<DiseaseGeometryLayer>();
			cureGeometryLayers[num2].HideNow();
		}
		selectedDiseaseGeometry = null;
		for (int num3 = 0; num3 < diseaseGeometry.Length; num3++)
		{
			diseaseGeometry[num3].Cleanup();
		}
		for (int num4 = 0; num4 < gemObjects.Count; num4++)
		{
			GemObject gemObject = gemObjects[num4];
			mpScaleObjects.Remove(gemObject);
			UnityEngine.Object.Destroy(gemObject.gameObject);
		}
		gemObjects.Clear();
		activeGemObjects.Clear();
		for (int num5 = 0; num5 < aaObjects.Count; num5++)
		{
			TimedObject timedObject = aaObjects[num5];
			if (timedObject != null)
			{
				mpScaleObjects.Remove(timedObject);
				if (timedObject.gameObject != null)
				{
					UnityEngine.Object.Destroy(timedObject.gameObject);
				}
			}
		}
		aaObjects.Clear();
		CHUDScreen.instance.CleanUp();
		countryStateChanged = new List<Country>();
		CountryStateCamera.instance.UpdateCountryState(null);
		DiseaseTrailParticles.instance.Cleanup();
		SetCursorSelection(EHudMode.Normal);
		SetCursorMode(ECursorMode.NORMAL);
		colonyMap.Clear();
		labMap.Clear();
		coopLabMap.Clear();
		nexusMap.Clear();
		castleMap.Clear();
		vampireMap.Clear();
		localPlayerDisease = null;
		SetHighlightMode(null);
		if (CGameManager.game != null)
		{
			CGameManager.game.OnWorldUpdate -= UpdateInterface;
		}
	}

	public void SetupOnlineGame()
	{
		gameTime = 0f;
		mpGame = CGameManager.game;
		if (!base.enabled)
		{
			Initialise();
		}
		CGSScreen cGSScreen = CUIManager.instance.GetScreen("GameSetupScreen") as CGSScreen;
		cGSScreen.DiseaseTypesUnlocked = CGameManager.localPlayerInfo.GetUnlockedDiseases();
		cGSScreen.AllGenes = mpGame.AvailableGenes;
		List<Gene> list = new List<Gene>();
		foreach (Gene availableGene in mpGame.AvailableGenes)
		{
			list.Add(availableGene);
		}
		cGSScreen.UnlockedGenes = list;
	}

	public void SetupOfflineGame()
	{
		gameTime = 0f;
		mpGame = CGameManager.game;
		if (!base.enabled)
		{
			Initialise();
		}
		CGSScreen cGSScreen = CUIManager.instance.GetScreen("GameSetupScreen") as CGSScreen;
		cGSScreen.DiseaseTypesUnlocked = CGameManager.localPlayerInfo.GetUnlockedDiseases();
		cGSScreen.AllGenes = mpGame.AvailableGenes;
		List<Gene> list = new List<Gene>();
		foreach (Gene allGene in cGSScreen.AllGenes)
		{
			if (CGameManager.localPlayerInfo.GetGeneUnlocked(allGene))
			{
				list.Add(allGene);
			}
		}
		cGSScreen.UnlockedGenes = list;
		CUIManager.instance.ClearHistory();
		IGameScreen screen = CUIManager.instance.GetScreen("MainMenuScreen");
		List<IGameSubScreen> list2 = new List<IGameSubScreen>();
		list2.Add(screen.GetSubScreen("Main_Sub_Main"));
		CUIManager.instance.SaveBreadcrumb(screen, list2);
		list2.Clear();
		list2.Add(screen.GetSubScreen("Main_Sub_NewGame"));
		CUIManager.instance.SaveBreadcrumb(screen, list2);
		if (CGameManager.gameType == IGame.GameType.Custom)
		{
			list2.Clear();
			list2.Add(screen.GetSubScreen("Menu_Sub_Custom"));
			CUIManager.instance.SaveBreadcrumb(screen, list2);
		}
		else if (CGameManager.gameType == IGame.GameType.Official)
		{
			list2.Clear();
			list2.Add(screen.GetSubScreen("Menu_Sub_Official"));
			CUIManager.instance.SaveBreadcrumb(screen, list2);
		}
		CUIManager.instance.SetupScreens();
		CUIManager.instance.SetActiveScreen(cGSScreen, 0f, 0f);
	}

	public void InitialiseCountryViews()
	{
		foreach (KeyValuePair<string, CountryView> item in countryMap)
		{
			CountryView value = item.Value;
			value.Initialise();
			Country country = value.GetCountry();
			value.mpAirport.gameObject.SetActive(country.hasAirport);
			for (int i = 0; i < value.mpSeaport.Count; i++)
			{
				value.mpSeaport[i].gameObject.SetActive(country.hasPorts);
			}
			if (country.fortState != 0)
			{
				SpawnFort(value);
				if (country.fortState == EFortState.FORT_DESTROYED)
				{
					DestroyFort(country);
				}
			}
			if (country.apeLabStatus != 0)
			{
				UpdateApeLab(value, country.apeLabStatus);
			}
			if (country.apeColonyStatus != 0)
			{
				UpdateApeColony(value, country.apeColonyStatus);
			}
			for (int j = 0; j < World.instance.diseases.Count; j++)
			{
				LocalDisease localDisease = country.GetLocalDisease(World.instance.diseases[j]);
				if (localDisease.castleState != 0)
				{
					UpdateCastle(value, localDisease.castleState);
				}
			}
		}
		DiseaseTrailParticles.instance.Initialise();
		TabMode = EHudTabMode.NORMAL;
		SetHighlightMode(null);
		SetCountryHighlights();
		SelectedCountryView = null;
		HoverCountry = null;
	}

	public void MultiPlayerToSinglePlayer()
	{
		foreach (KeyValuePair<string, CountryView> item in countryMap)
		{
			CountryView value = item.Value;
			InfectionParticleSystem infectionSystem = value.GetInfectionSystem(create: false);
			if ((bool)infectionSystem)
			{
				infectionSystem.MultiPlayerToSinglePlayer();
			}
		}
	}

	public void PulseDiseaseSpreadWaves(Disease d)
	{
		foreach (KeyValuePair<string, CountryView> item in countryMap)
		{
			item.Value.PulseDiseaseSpreadWaves(d);
		}
	}

	public void SetCountryHighlights()
	{
		foreach (KeyValuePair<string, CountryView> item in countryMap)
		{
			SetCountryHighlight(item.Value, CountryView.EOverlayState.SELECTED);
		}
	}

	public void SetCountryHighlight(CountryView cv)
	{
		SetCountryHighlight(cv, CountryView.EOverlayState.SELECTED);
	}

	public void SetCountryHighlight(CountryView cv, CountryView.EOverlayState overlayState)
	{
		if (cv == SelectedCountryView || cv == P2SelectedCountryView || cv == P2IntentSelectedCountryView)
		{
			cv.SetSelected(overlayState);
			return;
		}
		CountryView.EOverlayState selected = CountryView.EOverlayState.OFF;
		if (CHUDScreen.instance.HudInterfaceMode == EHudMode.Normal)
		{
			if (TabMode == EHudTabMode.APES && IsValidApeState(cv))
			{
				selected = CountryView.EOverlayState.VALID;
			}
		}
		else if (IsValidHoverState(CHUDScreen.instance.HudInterfaceMode, cv))
		{
			selected = ((!(cv == HoverCountry)) ? CountryView.EOverlayState.VALID : overlayState);
		}
		cv.SetSelected(selected);
	}

	public bool IsValidApeState(CountryView cv)
	{
		Country country = cv.GetCountry();
		Disease disease = CGameManager.localPlayerInfo.disease;
		if (country != null && disease != null)
		{
			LocalDisease localDisease = country.GetLocalDisease(disease);
			return localDisease.apeInfectedPopulation > 0;
		}
		return false;
	}

	public bool IsValidHoverState(EHudMode hud, CountryView cvFrom, CountryView cvTo = null)
	{
		if (cvFrom != null)
		{
			Country country = cvFrom.GetCountry();
			Disease disease = CGameManager.localPlayerInfo.disease;
			if (country != null && disease != null)
			{
				LocalDisease localDisease = country.GetLocalDisease(disease);
				LocalDisease localDisease2 = null;
				if (World.instance.diseases.Count == 2)
				{
					localDisease2 = country.GetLocalDisease(World.instance.diseases[(World.instance.diseases[0] == disease) ? 1 : 0]);
				}
				switch (hud)
				{
				case EHudMode.Reanimate:
					return localDisease.GetReanimateValue() > 0;
				case EHudMode.SelectHorde:
					return localDisease.zombie > 0;
				case EHudMode.SelectApeHorde:
					return localDisease.apeInfectedPopulation > 0;
				case EHudMode.ApeRampage:
					return localDisease.apeInfectedPopulation > 0;
				case EHudMode.ApeCreateColony:
					return localDisease.apeInfectedPopulation > 0 && !country.hasApeColony;
				case EHudMode.Neurax:
				case EHudMode.SendHorde:
				case EHudMode.SendApeHorde:
				case EHudMode.SendApeColony:
					return cvTo != null;
				case EHudMode.PlaceGem:
				case EHudMode.MoveGem:
					return cvTo != null;
				case EHudMode.SelectUnscheduledFlight:
					if (CGameManager.IsCoopMPGame)
					{
						return country.localDiseases.Where((LocalDisease ld) => ld.infectedPopulation > 1000).Count() > 0;
					}
					return localDisease.infectedPopulation > 1000;
				case EHudMode.SendUnscheduledFlight:
					return cvTo != null;
				case EHudMode.NukeStrike:
					return cvTo != null && cvTo != cvFrom;
				case EHudMode.ImmuneShock:
					return CGameManager.IsVersusMPGame && localDisease.uncontrolledInfected + localDisease.controlledInfected > 0 && ((MPLocalDisease)localDisease).immuneShockCounter <= 0;
				case EHudMode.BenignMimic:
					return CGameManager.IsVersusMPGame && localDisease.allInfected > 0 && localDisease.allInfected + country.deadPopulation >= country.originalPopulation && ((MPLocalDisease)localDisease).benignMimicCounter <= 0 && localDisease2 != null && ((MPLocalDisease)localDisease2).benignMimicCounter <= 0;
				case EHudMode.InfectBoost:
					return CGameManager.IsCoopMPGame && country.totalInfected > 0 && ((CoopLocalDisease)localDisease).infectBoostCounter <= 0;
				case EHudMode.LethalBoost:
					return CGameManager.IsCoopMPGame && country.totalInfected > 0 && ((CoopLocalDisease)localDisease).lethalBoostCounter <= 0;
				case EHudMode.BloodRage:
					return localDisease.zombie > 0;
				case EHudMode.SelectVampire:
					return localDisease.zombie > 0;
				case EHudMode.SendVampire:
					if (cvTo != null)
					{
						return true;
					}
					return false;
				case EHudMode.CreateCastle:
					return localDisease.zombie > 0 && localDisease.castleState == ECastleState.CASTLE_NONE;
				}
			}
		}
		return false;
	}

	public void DroneAttackEffect(bool success, Vehicle drone)
	{
	}

	public void SetupGameHUD(bool isReplay = false)
	{
		CUIManager.instance.ClearScreenSubstitutions();
		if (CGameManager.IsMultiplayerGame)
		{
			CUIManager.instance.AddScreenSubstitution("HUDScreen", "HUDScreenMP");
			CUIManager.instance.AddScreenSubstitution("CountryScreen", "CountryScreenMP");
			CUIManager.instance.AddScreenSubstitution("WorldScreen", "WorldScreenMP");
		}
		localPlayerDisease = CNetworkManager.network.LocalPlayerInfo.disease;
		if (localPlayerDisease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
		{
			CUIManager.instance.AddScreenSubstitution("WorldScreen", "WorldScreenApe");
			CUIManager.instance.AddScreenSubstitution("CountryScreen", "CountryScreenApe");
		}
		if (localPlayerDisease.diseaseType == Disease.EDiseaseType.VAMPIRE)
		{
			CUIManager.instance.AddScreenSubstitution("WorldScreen", "WorldScreenVampire");
			CUIManager.instance.AddScreenSubstitution("CountryScreen", "CountryScreenVampire");
		}
		CHUDScreen.SetInstance();
		CHUDScreen.instance.Setup();
		CHUDScreen.instance.SetContextType();
		SetHighlightMode(null);
		if (!isReplay)
		{
			CUIManager.instance.SetActiveScreen("HUDScreen", 0f, 0f);
		}
		UnityEngine.Debug.Log("SETTING INITIAL SPREADWAVES: " + World.instance.diseases.Count);
		for (int i = 0; i < World.instance.diseases.Count; i++)
		{
			Disease disease = World.instance.diseases[i];
			CountryView countryView = countryMap[disease.nexus.id];
			countryView.AddSpreadWave(countryView.GetRandomPositionInsideCountry(), disease.id);
		}
		for (int j = 0; j < World.instance.countries.Count; j++)
		{
			Country country = World.instance.countries[j];
			if (countryMap.ContainsKey(country.id))
			{
				GameObject gameObject = countryMap[country.id].gameObject;
				CountryView component = gameObject.GetComponent<CountryView>();
				component.SetAirportState(isOpen: true);
				component.SetSeaportState(isOpen: true);
			}
		}
		UpdateDiseaseGeometry();
		selectedDiseaseGeometry.SetDiseaseCreationProgress(1f);
		CHUDScreen.instance.SetStartDate(new DateTime(World.instance.startDate));
		if (World.instance.DiseaseTurn > 0)
		{
			CHUDScreen.instance.SetDay(World.instance.DiseaseTurn);
		}
		CGameManager.game.OnWorldUpdate += UpdateInterface;
	}

	public void SetHighlightMode(Disease.EDiseaseType? type)
	{
		if (type.HasValue)
		{
			for (int i = 0; i < AAHighlightSets.Count; i++)
			{
				if (type.GetValueOrDefault() == AAHighlightSets[i].diseaseType && type.HasValue)
				{
					currentAAHighlightSet = AAHighlightSets[i];
					break;
				}
			}
		}
		else
		{
			currentAAHighlightSet = null;
		}
		if (currentAAHighlightSet == null)
		{
			currentAAHighlightSet = defaultAAHighlightSet;
		}
	}

	private void UpdateDiseaseGeometry()
	{
		if (localPlayerDisease == null)
		{
			return;
		}
		SetDiseaseGeometry(localPlayerDisease.diseaseType);
		if (selectedDiseaseGeometry == null)
		{
			UnityEngine.Debug.LogError("Disease Geometry is null!");
			return;
		}
		if (selectedDiseaseGeometry != null && localPlayerDisease.techEvolved.Count != lastTechTotal)
		{
			if (lastTechTotal < localPlayerDisease.techEvolved.Count)
			{
				selectedDiseaseGeometry.PlayAnimation("Evolution");
			}
			else
			{
				selectedDiseaseGeometry.PlayAnimation("Devolution");
			}
			lastTechTotal = localPlayerDisease.techEvolved.Count;
		}
		selectedDiseaseGeometry.SetLethality(localPlayerDisease.globalLethalityMax / 100f);
		selectedDiseaseGeometry.SetInfectivity(localPlayerDisease.globalInfectiousnessMax / 100f);
		selectedDiseaseGeometry.SetSeverity(localPlayerDisease.globalSeverityMax / 100f);
		selectedDiseaseGeometry.SetMeshMorph(Mathf.Clamp01((float)localPlayerDisease.evoPointsSpent / 360f));
		for (int i = 0; i < cureGeometry.Length; i++)
		{
			if (localPlayerDisease.cureFlag)
			{
				cureGeometryLayers[i].Show();
			}
			else
			{
				cureGeometryLayers[i].Hide();
			}
		}
	}

	public void SetDiseaseGeometry(Disease.EDiseaseType type)
	{
		selectedDiseaseGeometry = null;
		for (int i = 0; i < diseaseGeometry.Length; i++)
		{
			if (diseaseGeometry[i].type == type)
			{
				selectedDiseaseGeometry = diseaseGeometry[i];
				selectedDiseaseGeometry.gameObject.SetActive(value: true);
			}
			else
			{
				diseaseGeometry[i].gameObject.SetActive(value: false);
			}
		}
	}

	public void SetDiseaseCreationProgress(float f)
	{
		if (selectedDiseaseGeometry != null)
		{
			selectedDiseaseGeometry.SetDiseaseCreationProgress(f);
		}
	}

	public void CountryStateChanged(Country c)
	{
		if (!countryStateChanged.Contains(c))
		{
			countryStateChanged.Add(c);
		}
	}

	public void UpdateCountryState()
	{
		World world = World.instance;
		if (world == null)
		{
			return;
		}
		if (SelectedCountryView != null)
		{
			countryStateShowing = SelectedCountryView.GetCountry();
		}
		else if (countryStateChangeCounter <= 0)
		{
			countryStateChangeCounter = countryStateRandomChangeTurns;
			if (countryStateChanged.Count > 0)
			{
				countryStateShowing = countryStateChanged[0];
				countryStateChanged.Remove(countryStateShowing);
			}
			else if (world.countries.Count > 0)
			{
				countryStateShowing = world.countries[CUtils.IntRand(0, world.countries.Count - 1)];
			}
		}
		else
		{
			countryStateChangeCounter--;
		}
		if (countryStateShowing == null && world.countries.Count > 0)
		{
			countryStateShowing = world.countries[CUtils.IntRand(0, world.countries.Count - 1)];
		}
		CountryStateCamera.instance.UpdateCountryState(countryStateShowing);
	}

	public void Update()
	{
		if (mpGame == null)
		{
			return;
		}
		gameTime += Time.deltaTime * (float)mpGame.ActualSpeed;
		Shader.SetGlobalFloat("_GameTime", gameTime);
		CSteamControllerManager cSteamControllerManager = CSteamControllerManager.instance;
		if (CHUDScreen.instance != null && CHUDScreen.instance.HudInterfaceMode == EHudMode.Normal)
		{
			if (Input.GetMouseButton(0) || cSteamControllerManager.GetAction(cSteamControllerManager.currentSelectAction))
			{
				instance.SetCursorMode(ECursorMode.CLICK);
			}
			else if (CUIManager.instance.IsHovering())
			{
				instance.SetCursorMode(ECursorMode.HOVER);
			}
			else
			{
				instance.SetCursorMode(ECursorMode.NORMAL);
			}
		}
		bool actionDown = cSteamControllerManager.GetActionDown(cSteamControllerManager.currentSelectAction);
		if (actionDown)
		{
			if (mpUserBubble != null && mpUserBubble.hovered)
			{
				mpUserBubble.OnMouseDown();
			}
			else
			{
				for (int i = 0; i < mpBonuses.Count; i++)
				{
					if (mpBonuses[i].hovered)
					{
						mpBonuses[i].OnMouseDown();
						break;
					}
				}
			}
		}
		if (CUIManager.instance.IsHovering())
		{
			StopSpline();
			return;
		}
		GetHoverCountry();
		if (currentCountry == null)
		{
			mouseDownCountryView = null;
		}
		if (CUIManager.instance.GetCurrentScreen() != null && !DevCheats.cheatsEnabled)
		{
			if (CGameManager.gameType == IGame.GameType.Tutorial && !TutorialSystem.IsModuleComplete("3B") && (currentCountry == null || currentCountry.name != "china"))
			{
				return;
			}
			mapScreen = CUIManager.instance.GetCurrentScreen() as BaseMapScreen;
			if (mapScreen != null)
			{
				mapScreen.OnCountryHover(currentCountry, mapHoverPoint);
				if (Input.GetMouseButtonDown(0) || actionDown)
				{
					if (currentCountry == null)
					{
						Vector3 closestHitPoint = Vector3.zero;
						currentCountry = GetNearestCountryViewToPoint(mapHoverPoint, borderDistForCountrySelect, ref closestHitPoint);
					}
					mouseDownCountryView = currentCountry;
				}
				if (!mbBubbleClick && (Input.GetMouseButtonUp(0) || cSteamControllerManager.GetActionUp(cSteamControllerManager.currentSelectAction)))
				{
					Vector3 closestHitPoint2 = mapHoverPoint;
					if (currentCountry == null)
					{
						currentCountry = GetNearestCountryViewToPoint(mapHoverPoint, borderDistForCountrySelect, ref closestHitPoint2);
					}
					mapScreen.OnCountryClick(currentCountry, closestHitPoint2, mouseDownCountryView == currentCountry);
					mouseDownCountryView = null;
				}
			}
		}
		if (Input.GetMouseButtonUp(0) || cSteamControllerManager.GetActionUp(cSteamControllerManager.currentSelectAction))
		{
			mbBubbleClick = false;
		}
	}

	public CountryView GetNearestCountryViewToPoint(Vector3 point, float searchRadius, ref Vector3 closestHitPoint)
	{
		point.z = 0f;
		CountryView result = null;
		float num = float.MaxValue;
		float num2 = searchRadius * searchRadius;
		foreach (KeyValuePair<CountryView, List<EdgeHelpers.Edge>> countryBoundary in countryBoundaries)
		{
			CountryView key = countryBoundary.Key;
			Mesh mesh = key.colliderMesh.mesh;
			if (mesh.bounds.SqrDistance(key.transform.InverseTransformPoint(point)) > num2)
			{
				continue;
			}
			foreach (EdgeHelpers.Edge item in countryBoundary.Value)
			{
				Vector3 vector = key.transform.TransformPoint(mesh.vertices[item.v1]);
				float sqrMagnitude = (vector - point).sqrMagnitude;
				if (sqrMagnitude <= num2 && sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = key;
					closestHitPoint = vector;
				}
			}
		}
		return result;
	}

	public CountryView GetCountryView(string id)
	{
		if (countryMap.ContainsKey(id))
		{
			return countryMap[id];
		}
		return null;
	}

	public void AddDragablePanel(UIDraggablePanel drag)
	{
		drag.scrollWheelFactor = dragSpeed;
		dragPanels.Add(drag);
	}

	public void AddCountryLink(string name, CountryView view)
	{
		if (view == null)
		{
			UnityEngine.Debug.Log(name + " is null");
		}
		countryMap[name] = view;
		for (int i = 0; i < view.mpSeaport.Count; i++)
		{
			mpScaleObjects.Add(view.mpSeaport[i].GetComponent<ScaleObject>());
		}
		mpScaleObjects.Add(view.mpAirport.GetComponent<ScaleObject>());
	}

	public void AddRoute(string source, string dest, RouteBoat pRoute)
	{
		if (!string.IsNullOrEmpty(source) && !string.IsNullOrEmpty(dest))
		{
			if (!mpRoutes.ContainsKey(source))
			{
				mpRoutes[source] = new Dictionary<string, RouteBoat>();
			}
			mpRoutes[source][dest] = pRoute;
		}
	}

	public RouteBoat GetRoute(string source, string dest)
	{
		if (mpRoutes.ContainsKey(source) && mpRoutes[source].ContainsKey(dest))
		{
			return mpRoutes[source][dest];
		}
		return null;
	}

	public void UpdateInterface()
	{
		if ((bool)CUIManager.instance)
		{
			UpdateDiseaseGeometry();
			UpdateCountryState();
			IGameScreen currentScreen = CUIManager.instance.GetCurrentScreen();
			if ((bool)currentScreen)
			{
				currentScreen.Refresh();
			}
		}
	}

	public void PostEventUpdate()
	{
		if (localPlayerDisease == null || !localPlayerDisease.mutatedThisTurn)
		{
			return;
		}
		localPlayerDisease.mutatedThisTurn = false;
		if (!CGameManager.game.IsReplayActive)
		{
			CSoundManager.instance.PlaySFX("autoevolve");
			CDiseaseScreen cDiseaseScreen = CUIManager.instance.GetScreen("DiseaseScreen") as CDiseaseScreen;
			if (cDiseaseScreen.bodySubScreen != null)
			{
				cDiseaseScreen.bodySubScreen.ForceRefresh();
			}
		}
	}

	public Texture2D GetWorldScreenshot()
	{
		Camera component = mpWorldCamera.GetComponent<Camera>();
		int num = 338;
		int num2 = 170;
		Texture2D texture2D = new Texture2D(num, num2, TextureFormat.RGB24, mipmap: false);
		RenderTexture temporary = RenderTexture.GetTemporary(num, num2, 24);
		float fieldOfView = component.fieldOfView;
		float aspect = component.aspect;
		component.targetTexture = temporary;
		component.aspect = 1.9882352f;
		component.Render();
		component.targetTexture = null;
		component.aspect = aspect;
		component.fieldOfView = fieldOfView;
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = temporary;
		texture2D.ReadPixels(new Rect(0f, 0f, num, num2), 0, 0);
		texture2D.Apply();
		RenderTexture.active = active;
		return texture2D;
	}

	public void AddNews(List<IGame.NewsItem> news)
	{
		if (news.Count > 0)
		{
			CHUDScreen.instance.AddNews(news);
		}
	}

	public void QueuePopups(List<PopupMessage> messages)
	{
		bool isMultiplayerGame = CGameManager.IsMultiplayerGame;
		foreach (PopupMessage message in messages)
		{
			if (!isMultiplayerGame)
			{
				CGameManager.pausePopup = true;
				CGameManager.SetPaused(state: true);
			}
			CHUDScreen.instance.ShowPopup(message);
		}
	}

	public void SpawnVehicle(Vehicle vehicle)
	{
		if (!mpGame)
		{
			UnityEngine.Debug.LogWarning("Trying to spawn when game is invalid");
			return;
		}
		CountryView countryView = null;
		CountryView countryView2 = null;
		if (countryMap.ContainsKey(vehicle.source.id))
		{
			countryView = countryMap[vehicle.source.id];
		}
		if (countryMap.ContainsKey(vehicle.destination.id))
		{
			countryView2 = countryMap[vehicle.destination.id];
		}
		if (vehicle.type == Vehicle.EVehicleType.Airplane && vehicle.subType == Vehicle.EVehicleSubType.Neurax)
		{
			CSoundManager.instance.PlaySFX("neuraxrelease");
		}
		if (vehicle.subType == Vehicle.EVehicleSubType.Neurax || vehicle.type == Vehicle.EVehicleType.ZombieHorde)
		{
			VehicleObject vehicleObject = VehicleObject.CreateVehicle(vehicle);
			vehicleObject.transform.parent = base.transform;
			if (vehicle.subType == Vehicle.EVehicleSubType.VampireHordeFast || vehicle.subType == Vehicle.EVehicleSubType.VampireHordeSlow)
			{
				vehicleObject.InitialiseTargeted(vehicle, countryView, countryView2, GetVehicleColor(vehicle), GetVehicleColorRef(vehicle), vehicle.sourcePosition.Value, vehicle.destinationPosition.Value);
			}
			else if (vehicle.subType == Vehicle.EVehicleSubType.ApeHorde || vehicle.subType == Vehicle.EVehicleSubType.ApeHordeNoColony)
			{
				vehicleObject.InitialiseTargeted(vehicle, countryView, countryView2, GetVehicleColor(vehicle), GetVehicleColorRef(vehicle), vehicle.sourcePosition.Value, vehicle.destinationPosition.Value);
			}
			else if (mpGame.IsReplayActive)
			{
				vehicleObject.Initialise(vehicle, countryView, countryView2, GetVehicleColor(vehicle), GetVehicleColorRef(vehicle));
			}
			else
			{
				vehicleObject.InitialiseTargeted(vehicle, countryView, countryView2, GetVehicleColor(vehicle), GetVehicleColorRef(vehicle), vehicle.sourcePosition.Value, vehicle.destinationPosition.Value);
			}
			vehicleObject.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
			mpScaleObjects.Add(vehicleObject);
		}
		else if (vehicle.subType == Vehicle.EVehicleSubType.Fort || vehicle.subType == Vehicle.EVehicleSubType.FortEscapees || vehicle.subType == Vehicle.EVehicleSubType.MiniFort)
		{
			VehicleObject vehicleObject2 = VehicleObject.CreateVehicle(vehicle);
			vehicleObject2.transform.parent = base.transform;
			Vector3 value = ((!(countryView.mpFortLocation == null)) ? countryView.mpFortLocation.transform.position : countryView.transform.position);
			Vector3 value2 = ((!(countryView2.mpFortLocation == null)) ? countryView2.mpFortLocation.transform.position : countryView2.transform.position);
			vehicleObject2.InitialiseTargeted(vehicle, countryView, countryView2, GetVehicleColor(vehicle), GetVehicleColorRef(vehicle), value, value2);
			vehicleObject2.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
			mpScaleObjects.Add(vehicleObject2);
		}
		else if (vehicle.type == Vehicle.EVehicleType.TargetingDrone)
		{
			VehicleObject vehicleObject3 = VehicleObject.CreateVehicle(vehicle);
			vehicleObject3.transform.parent = base.transform;
			vehicleObject3.Initialise(vehicle, countryView, countryView2, GetVehicleColor(vehicle), GetVehicleColorRef(vehicle));
			vehicleObject3.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
			mpScaleObjects.Add(vehicleObject3);
			mpGame.DroneSetSpawnPosition(vehicle);
		}
		else if (vehicle.type == Vehicle.EVehicleType.Drone)
		{
			VehicleObject vehicleObject4 = VehicleObject.CreateVehicle(vehicle);
			vehicleObject4.transform.parent = base.transform;
			vehicleObject4.Initialise(vehicle, countryView, countryView2, GetVehicleColor(vehicle), GetVehicleColorRef(vehicle));
			vehicleObject4.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
			mpScaleObjects.Add(vehicleObject4);
			mpGame.DroneSetSpawnPosition(vehicle);
		}
		else if (vehicle.type == Vehicle.EVehicleType.Missile && vehicle.subType == Vehicle.EVehicleSubType.Nuke)
		{
			VehicleObject vehicleObject5 = VehicleObject.CreateVehicle(vehicle);
			vehicleObject5.transform.parent = base.transform;
			vehicleObject5.InitialiseTargeted(vehicle, countryView, countryView2, GetVehicleColor(vehicle), GetVehicleColorRef(vehicle), vehicle.sourcePosition, vehicle.destinationPosition);
			vehicleObject5.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
			mpScaleObjects.Add(vehicleObject5);
		}
		else if (countryView != null && countryView2 != null)
		{
			VehicleObject vehicleObject6 = VehicleObject.CreateVehicle(vehicle);
			vehicleObject6.transform.parent = base.transform;
			vehicleObject6.Initialise(vehicle, countryView, countryView2, GetVehicleColor(vehicle), GetVehicleColorRef(vehicle));
			vehicleObject6.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
			mpScaleObjects.Add(vehicleObject6);
		}
		else
		{
			UnityEngine.Debug.Log(string.Concat("Vehicle route failed - Source: ", countryView, " (", vehicle.source.id, ") Dest: ", countryView2, " (", vehicle.destination.id, ")"));
		}
	}

	public VehicleObject GetVehiclePrefab(Vehicle v)
	{
		switch (v.type)
		{
		case Vehicle.EVehicleType.TargetingDrone:
			return targetingDronePrefab;
		case Vehicle.EVehicleType.Drone:
			return dronePrefab;
		case Vehicle.EVehicleType.Airplane:
		{
			Vehicle.EVehicleSubType subType = v.subType;
			if (subType == Vehicle.EVehicleSubType.Fort || subType == Vehicle.EVehicleSubType.MiniFort || subType == Vehicle.EVehicleSubType.FortEscapees)
			{
				return zcomPlanePrefab;
			}
			return planePrefab[UnityEngine.Random.Range(0, planePrefab.Length)];
		}
		case Vehicle.EVehicleType.Boat:
			return boatPrefab[UnityEngine.Random.Range(0, boatPrefab.Length)];
		case Vehicle.EVehicleType.ZombieHorde:
			switch (v.subType)
			{
			case Vehicle.EVehicleSubType.VampireHordeFast:
			case Vehicle.EVehicleSubType.VampireHordeSlow:
				return vampireHordePrefab;
			case Vehicle.EVehicleSubType.ApeHorde:
			case Vehicle.EVehicleSubType.ApeHordeNoColony:
				return apeHordePrefab;
			default:
				return hordePrefab;
			}
		case Vehicle.EVehicleType.Missile:
			return missilePrefab;
		default:
			return null;
		}
	}

	public void RemoveVehicle(Vehicle vehicle)
	{
		for (int i = 0; i < mpScaleObjects.Count; i++)
		{
			if (mpScaleObjects[i] is VehicleObject)
			{
				VehicleObject vehicleObject = mpScaleObjects[i] as VehicleObject;
				if (vehicleObject.mpVehicle == vehicle)
				{
					vehicleObject.Recycle();
					break;
				}
			}
		}
	}

	public void ForceSpawnVehicles(List<Vehicle> vehicles)
	{
		for (int i = 0; i < vehicles.Count; i++)
		{
			SpawnVehicle(vehicles[i]);
		}
	}

	public void SpawnVehicles(List<Vehicle> vehicles)
	{
		StartCoroutine(DoSpawnVehicles(vehicles));
	}

	private IEnumerator DoSpawnVehicles(List<Vehicle> vehicles)
	{
		while (vehicles.Count > 0)
		{
			if (mpGame != null && mpGame.ActualSpeed > 0)
			{
				for (int i = 0; i < vehicles.Count; i++)
				{
					if (vehicles[i].subType == Vehicle.EVehicleSubType.Cure || vehicles[i].subType == Vehicle.EVehicleSubType.Fort || vehicles[i].subType == Vehicle.EVehicleSubType.MiniFort || vehicles[i].type == Vehicle.EVehicleType.ZombieHorde)
					{
						vehicles[i].delay = 0f;
					}
					else
					{
						vehicles[i].delay -= mpGame.DeltaGameTime;
					}
					if (vehicles[i].delay <= 0f)
					{
						vehicles[i].delay = 0f;
						SpawnVehicle(vehicles[i]);
					}
				}
				vehicles.RemoveAll((Vehicle a) => a.delay <= 0f);
			}
			else if (mpGame == null)
			{
				break;
			}
			yield return null;
		}
	}

	public void RemoveScaleObject(ScaleObject so)
	{
		mpScaleObjects.Remove(so);
	}

	public void UpdateApeLabs(List<Country> countries)
	{
		for (int i = 0; i < countries.Count; i++)
		{
			UpdateApeLab(GetCountryView(countries[i].id), countries[i].apeLabStatus);
		}
	}

	public void UpdateCoopLabs(List<Country> countries)
	{
		for (int i = 0; i < countries.Count; i++)
		{
			UpdateCoopLab(GetCountryView(countries[i].id), countries[i].coopLabStatus, countries[i].coopLabDiseaseId);
		}
	}

	private void UpdateApeLab(CountryView cv, EApeLabState state)
	{
		bool flag = CGameManager.localPlayerInfo.disease.diseaseType == Disease.EDiseaseType.VAMPIRE;
		if (labMap.ContainsKey(cv.countryID) && labMap[cv.countryID] != null)
		{
			labMap[cv.countryID].SetState(state);
			if (state == EApeLabState.APE_LAB_DESTROYED)
			{
				CSoundManager.instance.PlaySFX((!flag) ? "lab_destroyed" : "vampires_lab_destroyed");
			}
		}
		else if (state != 0)
		{
			ApeLabObject apeLabObject = UnityEngine.Object.Instantiate((!flag) ? labPrefab : vampLabPrefab);
			apeLabObject.InitialiseLab(state, cv);
			labMap[cv.countryID] = apeLabObject;
			mpScaleObjects.Add(apeLabObject);
			apeLabObject.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
			if (state == EApeLabState.APE_LAB_DESTROYED)
			{
				CSoundManager.instance.PlaySFX((!flag) ? "lab_destroyed" : "vampires_lab_destroyed");
			}
			else
			{
				CSoundManager.instance.PlaySFX("lab_created");
			}
		}
	}

	private void UpdateCoopLab(CountryView cv, ECoopLabState state, int diseaseId)
	{
		if (coopLabMap.ContainsKey(cv.countryID) && coopLabMap[cv.countryID] != null)
		{
			coopLabMap[cv.countryID].SetState(state);
			if (state == ECoopLabState.COOP_LAB_DESTROYED)
			{
				CSoundManager.instance.PlaySFX("vampires_lab_destroyed");
			}
		}
		else if (state != 0)
		{
			CoopLabObject coopLabObject = UnityEngine.Object.Instantiate(coopLabPrefab);
			coopLabObject.InitialiseLab(diseaseId, state, cv);
			coopLabMap[cv.countryID] = coopLabObject;
			mpScaleObjects.Add(coopLabObject);
			coopLabObject.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
			if (state == ECoopLabState.COOP_LAB_DESTROYED)
			{
				CSoundManager.instance.PlaySFX("vampires_lab_destroyed");
			}
			else
			{
				CSoundManager.instance.PlaySFX("lab_created");
			}
		}
	}

	public void UpdateVampires()
	{
		for (int i = 0; i < World.instance.diseases.Count; i++)
		{
			Disease disease = World.instance.diseases[i];
			for (int j = 0; j < disease.vampires.Count; j++)
			{
				UpdateVampire(disease.vampires[j]);
			}
		}
		for (int k = 0; k < World.instance.destroyedVampires.Count; k++)
		{
			UpdateVampire(World.instance.destroyedVampires[k]);
		}
		World.instance.destroyedVampires.Clear();
	}

	private void UpdateVampire(Vampire v)
	{
		if (vampireMap.ContainsKey(v.id) && vampireMap[v.id] != null)
		{
			vampireMap[v.id].UpdateVampire();
			return;
		}
		VampireObject vampireObject = UnityEngine.Object.Instantiate(vampirePrefab);
		vampireObject.Initialise(v);
		vampireMap[v.id] = vampireObject;
		mpScaleObjects.Add(vampireObject);
		vampireObject.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
	}

	public void UpdateApeColonies(List<Country> countries)
	{
		for (int i = 0; i < countries.Count; i++)
		{
			UpdateApeColony(GetCountryView(countries[i].id), countries[i].apeColonyStatus);
		}
	}

	private void UpdateApeColony(CountryView cv, EApeColonyState state)
	{
		if (state == EApeColonyState.APE_COLONY_ALIVE)
		{
			CSoundManager.instance.PlaySFX("ape_colony_created");
		}
		if (colonyMap.ContainsKey(cv.countryID) && colonyMap[cv.countryID] != null)
		{
			colonyMap[cv.countryID].SetState(state);
			cv.UpdateColonyPosition(colonyMap[cv.countryID]);
		}
		else if (state != 0)
		{
			ApeColonyObject apeColonyObject = UnityEngine.Object.Instantiate(colonyPrefab);
			apeColonyObject.Initialise(state, cv);
			colonyMap[cv.countryID] = apeColonyObject;
			mpScaleObjects.Add(apeColonyObject);
			apeColonyObject.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
		}
	}

	public void UpdateCastles(List<LocalDisease> localDiseases)
	{
		for (int i = 0; i < localDiseases.Count; i++)
		{
			UpdateCastle(GetCountryView(localDiseases[i].country.id), localDiseases[i].castleState);
		}
	}

	private void UpdateCastle(CountryView cv, ECastleState state)
	{
		if (castleMap.ContainsKey(cv.countryID) && castleMap[cv.countryID] != null)
		{
			castleMap[cv.countryID].SetState(state);
			cv.UpdateCastlePosition(castleMap[cv.countryID]);
		}
		else if (state != 0)
		{
			CastleObject castleObject = UnityEngine.Object.Instantiate(castlePrefab);
			castleObject.Initialise(state, cv);
			castleMap[cv.countryID] = castleObject;
			mpScaleObjects.Add(castleObject);
			castleObject.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
		}
	}

	public void SpawnAndUpdateNexus(Disease disease, Country country)
	{
		CountryView countryView = GetCountryView(country.id);
		if (nexusMap != null && !nexusMap.ContainsKey(countryView.countryID))
		{
			NexusObject nexusObject;
			if (disease == CGameManager.localPlayerInfo.disease)
			{
				this.nexusObject = UnityEngine.Object.Instantiate(nexusPrefab);
				nexusObject = this.nexusObject;
			}
			else
			{
				otherNexusObject = UnityEngine.Object.Instantiate(otherNexusPrefab);
				nexusObject = otherNexusObject;
			}
			nexusObject.Initialise(disease, countryView, disease == CGameManager.localPlayerInfo.disease || CGameManager.game.IsReplayActive || CGameManager.gameType == IGame.GameType.CoopMP);
			nexusMap[countryView.countryID] = nexusObject;
			mpScaleObjects.Add(nexusObject);
			nexusObject.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
		}
		else
		{
			NexusObject nexusObject = nexusMap[countryView.countryID];
			if (nexusObject.disease != disease && CGameManager.gameType == IGame.GameType.VersusMP)
			{
				SpawnNexusFoundBubble(disease, country);
			}
		}
	}

	public void SetNexusFound(Country country)
	{
		NexusObject nexusObject = nexusMap[country.id];
		nexusObject.SetFound();
	}

	public void SpawnNexusFoundBubble(Disease disease, Country country)
	{
		if (nexusMap.ContainsKey(country.id))
		{
			CountryView countryView = GetCountryView(country.id);
			BonusIcon bonusIcon = new BonusIcon(disease, country, BonusIcon.EBonusIconType.NEXUS_FOUND);
			bonusIcon.disableAutoHide = true;
			bonusIcon.position = countryView.mpNexusLocation.transform.position;
			World.instance.AddBonusIcon(bonusIcon);
		}
	}

	public void SpawnNexusDNABubble(Disease disease, Country country)
	{
		if (!nexusMap.ContainsKey(country.id))
		{
			return;
		}
		NexusObject nexusObject = nexusMap[country.id];
		CountryView countryView = GetCountryView(country.id);
		if (nexusObject.nexusStatus == NexusStatus.Hidden)
		{
			BonusIcon bonusIcon = new BonusIcon(disease, country, BonusIcon.EBonusIconType.NEXUS_DNA);
			AddForcedPositionBubble(country, countryView.transform.position, BonusIcon.EBonusIconType.NEXUS_DNA);
			World.instance.AddBonusIcon(bonusIcon);
			if (disease == CGameManager.localPlayerInfo.disease)
			{
				this.nexusObject.animator.SetTrigger("spawn");
			}
		}
	}

	public void DestroyNexus(Country country)
	{
		if (nexusMap.ContainsKey(country.id))
		{
			nexusMap[country.id].DestroyNexus(0f);
		}
	}

	public void SpawnForts(Country[] countries)
	{
		for (int i = 0; i < countries.Length; i++)
		{
			SpawnFort(GetCountryView(countries[i].id));
		}
		if (countries.Length > 0 && World.instance.diseases[0].diseaseType == Disease.EDiseaseType.VAMPIRE && (bool)CSoundManager.instance)
		{
			CSoundManager.instance.PlaySFX("vampire_fort_create");
		}
	}

	private void SpawnFort(CountryView cv)
	{
		UnityEngine.Debug.Log("[" + World.instance.DiseaseTurn + "] - Spawning Fort: " + cv.name);
		if (World.instance.diseases[0].diseaseType == Disease.EDiseaseType.VAMPIRE)
		{
			FortObject fortObject = UnityEngine.Object.Instantiate(templarFortPrefab);
			fortObject.Initialise(initialState: true, cv);
			fortsMap.Add(cv.countryID, fortObject);
			mpScaleObjects.Add(fortObject);
			fortObject.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
		}
		else
		{
			FortObject fortObject2 = UnityEngine.Object.Instantiate(zcomPrefab);
			fortObject2.Initialise(initialState: true, cv);
			fortsMap.Add(cv.countryID, fortObject2);
			mpScaleObjects.Add(fortObject2);
			fortObject2.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
		}
	}

	public void DestroyForts(Country[] countries)
	{
		for (int i = 0; i < countries.Length; i++)
		{
			DestroyFort(countries[i]);
		}
		if (countries.Length > 0 && World.instance.diseases[0].diseaseType == Disease.EDiseaseType.VAMPIRE && (bool)CSoundManager.instance)
		{
			CSoundManager.instance.PlaySFX("vampire_fort_destroyed");
		}
	}

	private void DestroyFort(Country inCountry)
	{
		if (fortsMap.ContainsKey(inCountry.id))
		{
			UnityEngine.Debug.Log("Destroying Fort: " + inCountry.id);
			fortsMap[inCountry.id].SetState(state: false);
		}
	}

	public void SpawnBonuses(List<BonusIcon> bonuses)
	{
		for (int i = 0; i < bonuses.Count; i++)
		{
			BonusIcon bonusIcon = bonuses[i];
			if (!CGameManager.IsMultiplayerGame || !CGameManager.IsAIGame || bonusIcon.disease == CGameManager.game.GetMyDisease())
			{
				if (!countryMap.ContainsKey(bonusIcon.country.id))
				{
					UnityEngine.Debug.Log(bonusIcon.country.id + "not found");
					break;
				}
				StartCoroutine(SpawnBonus(bonuses[i]));
			}
		}
	}

	public void AddForcedPositionBubble(Country country, Vector3 position, BonusIcon.EBonusIconType bonusIconType)
	{
		if (bonusIconType != BonusIcon.EBonusIconType.INFECT || country.totalInfected <= 0)
		{
			ForcedBubble forcedBubble = new ForcedBubble();
			forcedBubble.type = bonusIconType;
			forcedBubble.country = country;
			forcedBubble.position = position;
			forcedBubbles.Add(forcedBubble);
		}
	}

	public void SetUserBubble(BonusObject bonusObject)
	{
		UnityEngine.Debug.Log("SetUserBubble - bonusObject:" + bonusObject);
		if (mpUserBubble != null)
		{
			UnityEngine.Object.Destroy(mpUserBubble.gameObject);
		}
		mpUserBubble = bonusObject;
	}

	public void SetP2UserBubble(BonusObject bonusObject)
	{
		UnityEngine.Debug.Log("SetP2UserBubble - bonusObject:" + bonusObject);
		if (mpP2UserBubble != null)
		{
			UnityEngine.Object.Destroy(mpP2UserBubble.gameObject);
		}
		mpP2UserBubble = bonusObject;
	}

	public void CreateImmuneShockObject(Vector3 pos, bool myShock, CountryView cv, float life)
	{
		TimedObject timedObject = UnityEngine.Object.Instantiate((!myShock) ? templateTheirImmuneShockObject : templateMyImmuneShockObject);
		timedObject.transform.parent = base.transform;
		timedObject.transform.position = pos;
		timedObject.SetTime(life, RecycleTimedObject);
		timedObject.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
		timedObject.countryView = cv;
		timedObject.abiltyType = EAbilityType.immune_shock;
		mpScaleObjects.Add(timedObject);
		aaObjects.Add(timedObject);
		CSoundManager.instance.PlaySFX("immune_shock");
	}

	public void CreateNukeExplosion(Vector3 pos, bool myShock, CountryView cv, float life)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(templateNukeExplosion);
		gameObject.transform.parent = base.transform;
		gameObject.transform.position = pos;
		UnityEngine.Object.Destroy(gameObject, life);
		CSoundManager.instance.PlaySFX("nuke_explosion");
	}

	public void CreateBenignMimicObject(Vector3 pos, bool myShock, CountryView cv, float life)
	{
		TimedObject timedObject = UnityEngine.Object.Instantiate((!myShock) ? templateTheirBenignMimicObject : templateMyBenignMimicObject);
		timedObject.transform.parent = base.transform;
		timedObject.transform.position = pos;
		timedObject.SetTime(life, RecycleTimedObject);
		timedObject.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
		timedObject.countryView = cv;
		timedObject.abiltyType = EAbilityType.benign_mimic;
		mpScaleObjects.Add(timedObject);
		aaObjects.Add(timedObject);
		CSoundManager.instance.PlaySFX("benign_mimic");
	}

	public void CreateInfectBoostObject(Vector3 pos, bool myShock, CountryView cv, float life)
	{
		TimedObject timedObject = UnityEngine.Object.Instantiate((!myShock) ? templateTheirInfectBoostObject : templateMyInfectBoostObject);
		timedObject.transform.parent = base.transform;
		timedObject.transform.position = pos;
		timedObject.SetTime(life, RecycleTimedObject);
		timedObject.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
		mpScaleObjects.Add(timedObject);
		aaObjects.Add(timedObject);
		CSoundManager.instance.PlaySFX("infect_boost");
	}

	public void CreateLethalBoostObject(Vector3 pos, bool myShock, CountryView cv, float life)
	{
		TimedObject timedObject = UnityEngine.Object.Instantiate((!myShock) ? templateTheirLethalBoostObject : templateMyLethalBoostObject);
		timedObject.transform.parent = base.transform;
		timedObject.transform.position = pos;
		timedObject.SetTime(life, RecycleTimedObject);
		timedObject.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
		mpScaleObjects.Add(timedObject);
		aaObjects.Add(timedObject);
		CSoundManager.instance.PlaySFX("lethal_boost");
	}

	private void RecycleTimedObject(TimedObject to)
	{
		to.CleanUp();
		RecycleObject(to.gameObject);
	}

	private IEnumerator SpawnBonus(BonusIcon bonusIcon)
	{
		if (!mpGame)
		{
			yield break;
		}
		BonusObject bonusObject = BonusObject.CreateBonus(bonusIcon.type, bonusIcon.disease);
		bonusObject.bonusID = bonusIcon.id;
		mpBonuses.Add(bonusObject);
		mpScaleObjects.Add(bonusObject);
		bonusObject.gameObject.SetActive(value: false);
		while (mpGame != null && bonusIcon.delay > 0f)
		{
			bonusIcon.delay -= mpGame.DeltaGameTime;
			yield return null;
		}
		Vector3? forcedPos = null;
		BonusIcon bonusIcon2 = default(BonusIcon);
		int index = forcedBubbles.FindIndex((ForcedBubble b) => b.country.id == bonusIcon2.country.id && b.type == bonusIcon2.type);
		if (index >= 0)
		{
			forcedPos = forcedBubbles[index].position;
			forcedBubbles.RemoveAt(index);
		}
		if (bonusIcon.type == BonusIcon.EBonusIconType.APE_COLONY && (bool)countryMap[bonusIcon.country.id].mpColonyLocation)
		{
			forcedPos = countryMap[bonusIcon.country.id].mpColonyLocation.transform.position;
		}
		if (bonusIcon.type == BonusIcon.EBonusIconType.CASTLE && (bool)countryMap[bonusIcon.country.id].mpCastleLocation)
		{
			forcedPos = countryMap[bonusIcon.country.id].mpCastleLocation.transform.position;
		}
		if (bonusIcon.type == BonusIcon.EBonusIconType.NEXUS_FOUND)
		{
			forcedPos = bonusIcon.position;
		}
		if (bonusIcon.type == BonusIcon.EBonusIconType.NUKE)
		{
			forcedPos = instance.GetCountryView(bonusIcon.country.id).GetRandomPositionInsideCountry();
		}
		if (forcedPos.HasValue)
		{
			bonusIcon.spawnPosition = forcedPos.Value;
		}
		bonusObject.Initialise(bonusIcon, countryMap[bonusIcon.country.id], forcedPos);
		if (localPlayerDisease.bubbleAutopress && bonusIcon.disease == localPlayerDisease && (bonusIcon.type == BonusIcon.EBonusIconType.DNA || bonusIcon.type == BonusIcon.EBonusIconType.INFECT || bonusIcon.type == BonusIcon.EBonusIconType.DEATH || bonusIcon.type == BonusIcon.EBonusIconType.CASTLE || bonusIcon.type == BonusIcon.EBonusIconType.APE_COLONY))
		{
			bonusObject.autoPop = true;
		}
		bonusObject.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
		bonusObject.SetVisible(localPlayerDisease == bonusIcon.disease || (CGameManager.IsCoopMPGame && ((CoopDisease)localPlayerDisease).isDefeated && bonusIcon.type != BonusIcon.EBonusIconType.NUKE));
		if (CGameManager.gameType == IGame.GameType.Tutorial && bonusIcon.type == BonusIcon.EBonusIconType.INFECT && TutorialSystem.IsModuleComplete("9A") && !TutorialSystem.IsModuleSectionActive(string.Empty) && !TutorialSystem.IsModuleComplete("15A"))
		{
			TutorialSystem.SetLocalisedDictionary(new string[2] { "15A", "17A" }, new Dictionary<string, string>
			{
				{
					"country",
					CLocalisationManager.GetText(bonusIcon.country.name)
				},
				{
					"s",
					bonusIcon.disease.name
				}
			});
			TutorialSystem.CheckModule(() => true, "15A", updateSection: true);
			bonusObject.lifeMax = 0f;
			CountryView infectedCountryView = instance.GetCountryView(bonusIcon.country.id);
			WorldMapController.instance.SetSelectedCountry(infectedCountryView, CountryView.EOverlayState.SELECTED);
			instance.UpdateCountryState();
		}
		if (bonusObject.hide)
		{
			bonusObject.DoHideImmediate();
		}
		else if (bonusObject.startHide)
		{
			bonusObject.DoHide();
		}
	}

	public void ClickBonus(BonusIcon bonusIcon)
	{
		BonusObject bonusObject;
		if (mpLastObjectClicked == null || mpLastObjectClicked.mpBonus != bonusIcon)
		{
			bonusObject = mpBonuses.Find((BonusObject a) => a.bonusID == bonusIcon.id);
		}
		else
		{
			bonusObject = mpLastObjectClicked;
			mpLastObjectClicked = null;
		}
		DoClickBonus(bonusObject, CNetworkManager.network.LocalPlayerInfo.disease);
	}

	public void SetBonusClickable(BonusIcon bi, bool clickable)
	{
		mpBonuses.Find((BonusObject a) => a.bonusID == bi.id).SetUnclickable(clickable);
	}

	public void ForceClickBonus(BonusIcon bonusIcon, Disease clicker)
	{
		DoClickBonus(mpBonuses.Find((BonusObject a) => a.bonusID == bonusIcon.id), clicker);
	}

	public void DoClickBonus(BonusObject bonusObject, Disease clicker)
	{
		if (!(bonusObject != null) || bonusObject.mpBonus == null)
		{
			return;
		}
		switch (bonusObject.mpBonus.type)
		{
		case BonusIcon.EBonusIconType.NEURAX:
			mpTargetBubbleStart = bonusObject.mpCountry;
			splineBubble = bonusObject;
			splineStartPosition = splineBubble.transform.position;
			CHUDScreen.instance.HudInterfaceMode = EHudMode.Neurax;
			return;
		case BonusIcon.EBonusIconType.NECROA:
			mpTargetBubbleStart = bonusObject.mpCountry;
			splineBubble = bonusObject;
			splineStartPosition = splineBubble.transform.position;
			CHUDScreen.instance.HudInterfaceMode = EHudMode.SendHorde;
			return;
		}
		if (bonusObject.mpBonus.type == BonusIcon.EBonusIconType.NEXUS_FOUND)
		{
			DestroyNexus(bonusObject.mpCountry.GetCountry());
		}
		if (bonusObject.mpBonus.type != BonusIcon.EBonusIconType.NUKE)
		{
			bonusObject.DoBubblePop(clicker, isPlaySound: false);
		}
		mpScaleObjects.Remove(bonusObject);
		mpBonuses.Remove(bonusObject);
		CHUDScreen.instance.SetDNAPoints(CGameManager.localPlayerInfo.disease.evoPoints);
		if ((CGameManager.gameType == IGame.GameType.Tutorial && TutorialSystem.IsModuleActive("5A")) || ((TutorialSystem.IsModuleActive("3B") || TutorialSystem.IsModuleActive("16A")) && bonusObject.mpBonus.type == BonusIcon.EBonusIconType.INFECT))
		{
			PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
			pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
		}
	}

	public bool CanClickBubble()
	{
		EHudMode hudInterfaceMode = CHUDScreen.instance.HudInterfaceMode;
		if (hudInterfaceMode == EHudMode.Disabled || hudInterfaceMode == EHudMode.Normal)
		{
			return true;
		}
		return false;
	}

	public void TargetBubbleCancel()
	{
		if (splineBubble != null)
		{
			splineBubble.ForgetBubbleClick();
			StopSpline();
		}
		if (CHUDScreen.instance.HudInterfaceMode == EHudMode.SelectHorde || CHUDScreen.instance.HudInterfaceMode == EHudMode.Reanimate || CHUDScreen.instance.HudInterfaceMode == EHudMode.ApeRampage || CHUDScreen.instance.HudInterfaceMode == EHudMode.ApeCreateColony || CHUDScreen.instance.HudInterfaceMode == EHudMode.SelectApeHorde)
		{
			CSoundManager.instance.PlaySFX("aafail");
		}
		StopSpline();
		CHUDScreen.instance.Default();
	}

	public void TargetBubbleSuccess(CountryView hitCountry, Vector3 hitpos)
	{
		AddForcedPositionBubble(hitCountry.GetCountry(), hitpos, BonusIcon.EBonusIconType.INFECT);
		splineEndPosition = hitpos;
		if (splineBubble != null)
		{
			BonusObject bonusObject = splineBubble;
			bool isPlaySound = splineBubble.type != BonusIcon.EBonusIconType.NEURAX;
			bonusObject.DoBubblePop(null, isPlaySound);
			UnityEngine.Debug.Log("SPLINE BUBBLE SUCCESS " + splineBubble.bonusID);
			mpScaleObjects.Remove(splineBubble);
			mpBonuses.Remove(splineBubble);
			splineBubble = null;
		}
		StopSpline();
		mpTargetBubbleStart = null;
		CHUDScreen.instance.Default();
		WorldMapController.instance.SetSelectedCountry(hitCountry, CountryView.EOverlayState.SELECTED);
	}

	public void DoGemClick(GemObject gemObject)
	{
		CHUDScreen cHUDScreen = CHUDScreen.instance;
		cHUDScreen.HudInterfaceMode = EHudMode.MoveGem;
		splineStartPosition = gemObject.transform.position;
		movingGem = gemObject;
	}

	public void DoGemPlace(CountryView countryView, Vector3 position)
	{
		if (countryView == movingGem.mpCountry)
		{
			CancelGem(position);
			return;
		}
		movingGem.Place(countryView, position);
		movingGem = null;
	}

	public void CancelGem(Vector3? position = null)
	{
		movingGem.CancelMove(position);
		movingGem = null;
	}

	public void RegisterBubbleClick(BonusObject bonusObject)
	{
		mpLastObjectClicked = bonusObject;
	}

	public void StartHideBonus(BonusIcon bonusIcon)
	{
		BonusObject bonusObject = mpBonuses.Find((BonusObject a) => a.bonusID == bonusIcon.id);
		if ((bool)bonusObject)
		{
			bonusObject.DoHide();
			return;
		}
		UnityEngine.Debug.LogError(string.Concat("UNABLE TO FIND BONUS TO START HIDE: ", bonusIcon.id, " ", bonusIcon.type, " object: ", bonusObject));
	}

	public void HideBonus(BonusIcon bonusIcon)
	{
		BonusObject bonusObject = mpBonuses.Find((BonusObject a) => a.bonusID == bonusIcon.id);
		if ((bool)bonusObject)
		{
			if (mpGame != null && mpGame.IsReplayActive)
			{
				UnityEngine.Debug.Log(string.Concat("HIDING A BONUS: ", bonusIcon.id, " ", bonusIcon.type, " object: ", bonusObject));
			}
			bonusObject.DoHideImmediate();
		}
	}

	public void PopBonus(BonusIcon bonusIcon, Disease clicker)
	{
		BonusObject bonusObject = mpBonuses.Find((BonusObject a) => a.bonusID == bonusIcon.id);
		if ((bool)bonusObject)
		{
			if (mpGame != null && mpGame.IsReplayActive)
			{
				UnityEngine.Debug.Log(string.Concat("POPPING A BONUS: ", bonusIcon.id, " ", bonusIcon.type, " object: ", bonusObject));
			}
			bonusObject.DoBubblePop(clicker);
		}
		else if (mpGame != null && !mpGame.IsReplayActive)
		{
			UnityEngine.Debug.LogError(string.Concat("UNABLE TO FIND BONUS TO POP: ", bonusIcon.id, " ", bonusIcon.type, " object: ", bonusObject));
		}
	}

	public void RecycleObject(GameObject go)
	{
		ScaleObject component = go.GetComponent<ScaleObject>();
		if (component != null)
		{
			mpScaleObjects.Remove(component);
		}
		if (component is BonusObject)
		{
			mpBonuses.Remove(component as BonusObject);
		}
		UnityEngine.Object.Destroy(go);
	}

	public void SetScaleFactor(float scaleFactor)
	{
		for (int i = 0; i < mpScaleObjects.Count; i++)
		{
			mpScaleObjects[i].SetScaleFactor(scaleFactor);
		}
	}

	public void SetGameSpeed(int speed)
	{
		if (!mpGame)
		{
			UnityEngine.Debug.LogWarning("Trying to set game speed when game is invalid");
		}
		else if (speed >= 0 && speed <= 3)
		{
			mpGame.SetSpeed(speed);
		}
	}

	public void SetSpeedState(int speed, int mySpeed = 0, int oppSpeed = 0)
	{
		for (int i = 0; i < mpBonuses.Count; i++)
		{
			float num = Mathf.Clamp01(speed);
			if (num != 0f || mpBonuses[i].IsEnding())
			{
				mpBonuses[i].bonusAnimator.speed = num;
			}
		}
		if (!CGameManager.game.IsReplayActive)
		{
			CHUDScreen.instance.SetButtonState(speed, mySpeed, oppSpeed);
		}
	}

	public CountryView GetHoverCountry(bool setVar = true)
	{
		CountryView countryView = null;
		if ((bool)Camera.main)
		{
			Vector3 mousePosition = Input.mousePosition;
			if (CheckColliderUnderPoint(mousePosition, out var hitpoint, out countryView))
			{
				mapHoverPoint = hitpoint;
			}
			if (CHUDScreen.instance.HudInterfaceMode == EHudMode.SendVampire)
			{
				Disease disease = CNetworkManager.network.LocalPlayerInfo.disease;
				Ray ray = Camera.main.ScreenPointToRay(mousePosition);
				Vector3 normalized = ray.direction.normalized;
				Vector3 vector = ray.origin;
				if (normalized.z != 0f)
				{
					vector = ray.origin + normalized.normalized * ((0f - ray.origin.z) / normalized.z);
				}
				if (countryView != null)
				{
					Vector3 vector2 = vector - splineStartPosition;
					vector2.z = 0f;
					float maxVampireFlightDistance = disease.GetMaxVampireFlightDistance();
					Color lineColour = CGameManager.game.GetColourSet(CGameManager.localPlayerInfo.disease.id).lineColour;
					float magnitude = vector2.magnitude;
					float num = 1f;
					if (magnitude > maxVampireFlightDistance)
					{
						if (disease.castleReturnSpeed > 0f && countryView.GetCountry().GetLocalDisease(disease).castleState == ECastleState.CASTLE_ALIVE)
						{
							CHUDScreen.instance.vampireFlightRadius.SetState(state: false);
						}
						else
						{
							Vector3 point = Camera.main.WorldToScreenPoint(splineStartPosition + vector2.normalized * maxVampireFlightDistance);
							point.z = mousePosition.z;
							if (magnitude < maxVampireFlightDistance + num && CheckColliderUnderPoint(point, out var hitpoint2, out var countryView2) && countryView2 == countryView)
							{
								mapHoverPoint = hitpoint2;
							}
							else
							{
								CHUDScreen.instance.vampireFlightRadius.SetState(state: false);
								countryView = null;
								lineColour = colorLineDisabled;
							}
						}
					}
					if (lineColour != splineRenderer.currentColor)
					{
						CHUDScreen.instance.vampireFlightRadius.SetState(state: true);
						splineRenderer.UpdateColour(lineColour);
					}
				}
			}
		}
		currentCountry = ((!setVar) ? currentCountry : countryView);
		return countryView;
	}

	public bool CheckColliderUnderPoint(Vector3 point, out Vector3 hitpoint, out CountryView countryView)
	{
		hitpoint = Vector3.zero;
		countryView = null;
		Ray ray = Camera.main.ScreenPointToRay(point);
		if (Physics.Raycast(ray, out var hitInfo, float.PositiveInfinity, ~((int)bubbleLayer | (int)UITooltip.instance.tooltipLayer)))
		{
			countryView = hitInfo.collider.GetComponent<CountryView>();
			hitpoint = hitInfo.point;
			return true;
		}
		return false;
	}

	public bool CountryUnderPoint(Vector3 point, out Country country)
	{
		country = null;
		if (CheckColliderUnderPoint(point, out var _, out var countryView))
		{
			return countryView != null;
		}
		return false;
	}

	public void ShowAchievement(EAchievement achievement)
	{
	}

	public void SetLineType(EHudMode hudMode)
	{
		splineRenderer.SetLineType(hudMode);
	}

	public void SetSplineRenderer(Vector3 positionTo, Color color, bool curvedLine)
	{
		Vector3 vector = new Vector3(0f, 0f, -0.1f);
		if (curvedLine)
		{
			splineRenderer.StartCurve(splineStartPosition + vector, positionTo + vector, color);
		}
		else
		{
			splineRenderer.StartLine(splineStartPosition + vector, positionTo + vector, color);
		}
	}

	public void StopSpline()
	{
		splineRenderer.gameObject.SetActive(value: false);
	}

	public void EndGame(IGame.GameType gameType, bool didWin, Disease diseaseWon, IGame.EndGameResult resultType, CUIManager.Unlock unlocked)
	{
		UnityEngine.Debug.Log(string.Concat("**EndGame** gameType:", gameType, " didWin:", didWin, " diseaseWon:", (diseaseWon == null) ? "null" : diseaseWon.name, " resultType:", resultType, " unlocked:", unlocked));
		if (!CGameManager.IsMultiplayerGame)
		{
			CEndGameScreen cEndGameScreen = CUIManager.instance.GetScreen("EndScreen") as CEndGameScreen;
			cEndGameScreen.Unlocked = unlocked;
			CResultScreen cResultScreen = ((!didWin) ? CUIManager.instance.GetScreen("LoseScreen").GetComponent<CResultScreen>() : CUIManager.instance.GetScreen("WinScreen").GetComponent<CResultScreen>());
			int endID = 0;
			if (CNetworkManager.network.LocalPlayerInfo.disease.cureFlag)
			{
				endID = 1;
			}
			cResultScreen.SetEnding(CNetworkManager.network.LocalPlayerInfo.disease, endID);
			CUIManager.instance.SetActiveScreen(cResultScreen, 0f, 0f);
			resultOverlay = null;
			Cleanup();
			return;
		}
		CUIManager.instance.HideAllOverlays();
		if (World.instance != null && World.instance.DiseaseTurn > 0)
		{
			CUIManager.instance.SetActiveScreen("HUDScreenMP", 0f, 0f);
			MultiplayerEndScreen multiplayerEndScreen = CUIManager.instance.GetScreen("MP_EndScreen") as MultiplayerEndScreen;
			multiplayerEndScreen.Unlocked = unlocked;
			MultiplayerResultOverlay.MultiplayerResult multiplayerResult = MultiplayerResultOverlay.MultiplayerResult.None;
			resultOverlay = null;
			UnityEngine.Debug.Log("DISEASE WON: " + diseaseWon);
			if (didWin)
			{
				multiplayerResult = MultiplayerResultOverlay.MultiplayerResult.Win;
				resultOverlay = CUIManager.instance.GetOverlay("MP_WinOverlay") as MultiplayerResultOverlay;
			}
			else if (diseaseWon == null && gameType != IGame.GameType.CoopMP)
			{
				multiplayerResult = MultiplayerResultOverlay.MultiplayerResult.Draw;
				resultOverlay = CUIManager.instance.GetOverlay("MP_DrawOverlay") as MultiplayerResultOverlay;
			}
			else
			{
				multiplayerResult = MultiplayerResultOverlay.MultiplayerResult.Lose;
				resultOverlay = CUIManager.instance.GetOverlay("MP_LoseOverlay") as MultiplayerResultOverlay;
			}
			resultOverlay.SetEnding(gameType, CNetworkManager.network.LocalPlayerInfo.disease, multiplayerResult, resultType);
			CHUDScreen cHUDScreen = CUIManager.instance.GetScreen("HUDScreen") as CHUDScreen;
			if (cHUDScreen != null)
			{
				cHUDScreen.SetEnable(enabled: false);
			}
			CUIManager.instance.ShowOverlay(resultOverlay, -1f);
		}
		else
		{
			CUIManager.instance.ClearHistory();
			CGameManager.ClearGame();
			DynamicMusic.instance.FadeOut();
			CUIManager.instance.SetupScreens();
			IGameScreen screen = CUIManager.instance.GetScreen("MainMenuScreen");
			List<IGameSubScreen> list = new List<IGameSubScreen>();
			list.Add(screen.GetSubScreen("Main_Sub_Main"));
			CUIManager.instance.SaveBreadcrumb(screen, list);
			list.Clear();
			list.Add(screen.GetSubScreen("MultiplayerLobby"));
			CUIManager.instance.SetActiveScreen(screen, 0f, 0f, list);
			CConfirmOverlay redSingleButtonConfirmOverlay = CUIManager.instance.redSingleButtonConfirmOverlay;
			CConfirmOverlay.PressDelegate pressA = delegate
			{
				ReenterLobby();
			};
			redSingleButtonConfirmOverlay.ShowLocalised("MP_Only_Player_Left_Title", "MP_Only_Player_Left_Text", "OK", null, pressA);
			CNetworkManager.network.TerminateAndReinitialise();
		}
	}

	private void ReenterLobby()
	{
		if (MultiplayerLobbyScreen.instance.lobbyParams.friendMode == INetwork.FriendMode.Public)
		{
			MultiplayerLobbyScreen.instance.PressQuickMatch();
		}
	}

	public BonusObject GetBonusTemplate(BonusIcon.EBonusIconType bonusIconType, bool isMine)
	{
		return bonusIconType switch
		{
			BonusIcon.EBonusIconType.DNA => (!isMine) ? templateDNAOther : templateDNA, 
			BonusIcon.EBonusIconType.INFECT => (!isMine) ? templateInfectOther : templateInfect, 
			BonusIcon.EBonusIconType.CURE => (!isMine) ? templateCureOther : templateCure, 
			BonusIcon.EBonusIconType.NEURAX => (!isMine) ? templateNeuraxOther : templateNeurax, 
			BonusIcon.EBonusIconType.DEATH => (!isMine) ? templateDeathOther : templateDeath, 
			BonusIcon.EBonusIconType.COUNTRY_SELECT => templateCountrySelect, 
			BonusIcon.EBonusIconType.NECROA => templateNecroa, 
			BonusIcon.EBonusIconType.APE_COLONY => templateApeColony, 
			BonusIcon.EBonusIconType.CASTLE => templateVampireLair, 
			BonusIcon.EBonusIconType.NEXUS_FOUND => templateNexusFound, 
			BonusIcon.EBonusIconType.NEXUS_DNA => templateNexusDNA, 
			BonusIcon.EBonusIconType.DOUBLE_INFECTED_DNA => templateDoubleInfectedDNA, 
			BonusIcon.EBonusIconType.COUNTRY_SELECT_P2_INTENTION => templateCountrySelectP2Intention, 
			BonusIcon.EBonusIconType.COUNTRY_SELECT_P2_SELECTED => templateCountrySelectP2Selected, 
			BonusIcon.EBonusIconType.NUKE => templateNuke, 
			_ => (!isMine) ? templateInfectOther : templateInfect, 
		};
	}

	public void SetPortRendererState(bool isActive)
	{
		for (int i = 0; i < mpPortObjects.Length; i++)
		{
			mpPortObjects[i].gameObject.SetActive(isActive);
		}
	}

	private Color GetVehicleColor(Vehicle vehicle)
	{
		switch (vehicle.subType)
		{
		case Vehicle.EVehicleSubType.Cure:
			return (vehicle.actingDisease != null && vehicle.actingDisease != CGameManager.localPlayerInfo.disease) ? colorNormal : colorCure;
		case Vehicle.EVehicleSubType.Neurax:
			return colorNeurax;
		case Vehicle.EVehicleSubType.Fort:
		case Vehicle.EVehicleSubType.MiniFort:
		case Vehicle.EVehicleSubType.FortEscapees:
			return colorFort;
		case Vehicle.EVehicleSubType.ApeLabPlane:
			return colorCure;
		case Vehicle.EVehicleSubType.Unscheduled:
			if (CGameManager.game.CanSeeDots(vehicle.source))
			{
				return CGameManager.game.GetColourSet(vehicle.actingDisease.id).infectedColour;
			}
			return colorNormal;
		default:
			if (instance.localPlayerDisease != null)
			{
				int id = instance.localPlayerDisease.id;
				if (vehicle.infectedTotal > 0 && vehicle.infected[id] > 0)
				{
					return colorInfected;
				}
			}
			return colorNormal;
		}
	}

	private Color GetVehicleColorRef(Vehicle forVehicle)
	{
		switch (forVehicle.subType)
		{
		case Vehicle.EVehicleSubType.Cure:
			return colorCureRef;
		case Vehicle.EVehicleSubType.Neurax:
			return colorNeuraxRef;
		case Vehicle.EVehicleSubType.Fort:
		case Vehicle.EVehicleSubType.MiniFort:
		case Vehicle.EVehicleSubType.FortEscapees:
			return colorFortRef;
		default:
			if (forVehicle.infectedTotal > 0)
			{
				return colorInfectedRef;
			}
			return colorNormalRef;
		}
	}

	private void OnDefault(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			Camera_Zoom.instance.DeltaCameraToDefault();
		}
	}

	public void SetCursorSelection(EHudMode state)
	{
		switch (state)
		{
		case EHudMode.SelectHorde:
		case EHudMode.SendHorde:
			cursorCurrent = cursorHorde;
			break;
		case EHudMode.Reanimate:
			cursorCurrent = cursorReanimate;
			break;
		case EHudMode.Neurax:
			cursorCurrent = cursorNeurax;
			break;
		case EHudMode.ApeRampage:
			cursorCurrent = cursorApeRampage;
			break;
		case EHudMode.ApeCreateColony:
			cursorCurrent = cursorApeCreateColony;
			break;
		case EHudMode.BloodRage:
			cursorCurrent = cursorBloodRage;
			break;
		case EHudMode.CreateCastle:
			cursorCurrent = cursorVampLair;
			break;
		case EHudMode.SelectVampire:
		case EHudMode.SendVampire:
			cursorCurrent = cursorVampTravel;
			break;
		case EHudMode.SelectApeHorde:
		case EHudMode.SendApeHorde:
		case EHudMode.SendApeColony:
			cursorCurrent = cursorApeHorde;
			break;
		case EHudMode.PlaceGem:
		case EHudMode.MoveGem:
			cursorCurrent = cursorNormal;
			break;
		case EHudMode.SelectUnscheduledFlight:
		case EHudMode.SendUnscheduledFlight:
			cursorCurrent = cursorUnscheduledFlight;
			break;
		case EHudMode.ImmuneShock:
			cursorCurrent = cursorImmuneShock;
			break;
		case EHudMode.BenignMimic:
			cursorCurrent = cursorBenignMimic;
			break;
		case EHudMode.InfectBoost:
			cursorCurrent = cursorInfectBoost;
			break;
		case EHudMode.LethalBoost:
			cursorCurrent = cursorLethalBoost;
			break;
		case EHudMode.NukeStrike:
			cursorCurrent = cursorNuclearStrike;
			break;
		default:
			cursorCurrent = cursorNormal;
			break;
		}
		SetCursorMode(cursorMode);
	}

	public void SetCursorMode(ECursorMode cursorMode)
	{
		this.cursorMode = cursorMode;
		Texture2D texture2D = cursorCurrent[0];
		switch (cursorMode)
		{
		case ECursorMode.CLICK:
			currentCursorTexture = cursorCurrent[2];
			break;
		case ECursorMode.HOVER:
			currentCursorTexture = cursorCurrent[1];
			break;
		}
		UITexture fakeCursor = CSteamControllerManager.instance.fakeCursor;
		if (currentCursorTexture == null || currentCursorTexture != texture2D)
		{
			fakeCursor.mainTexture = texture2D;
		}
		if (!fakeCursor.gameObject.activeInHierarchy)
		{
			Cursor.SetCursor(texture2D, Vector2.zero, CursorMode.Auto);
		}
		currentCursorTexture = texture2D;
	}

	public void BufferRenderTextures()
	{
		DiseaseTrailParticles.instance.BufferRenderTextures(force: true);
		foreach (KeyValuePair<string, CountryView> item in countryMap)
		{
			item.Value.BufferRenderTextures();
		}
	}

	public void RestoreRenderTextures()
	{
		DiseaseTrailParticles.instance.ReloadRenderTextures();
		foreach (KeyValuePair<string, CountryView> item in countryMap)
		{
			item.Value.RestoreRenderTextures();
		}
	}

	public void SetNecroaDisplay(long number, Vector3 position)
	{
		NecroaReanimateDisplay necroaReanimateDisplay = NecroaReanimateDisplay.CreateDisplay();
		if (necroaReanimateDisplay == null)
		{
			necroaReanimateDisplay = NGUITools.AddChild(parentNecroaDisplay, templateNecroaDisplay.gameObject).GetComponent<NecroaReanimateDisplay>();
			mpScaleObjects.Add(necroaReanimateDisplay);
			necroaReanimateDisplay.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
		}
		necroaReanimateDisplay.StartDisplay(number, position);
	}

	public void NecroaParticles(ParticleSystem particleSystem, bool canAdd)
	{
		if (canAdd)
		{
			activeParticleSystems.Add(particleSystem);
		}
		else
		{
			activeParticleSystems.Remove(particleSystem);
		}
	}

	public void DestroyDrone(Vehicle vehicle)
	{
		for (int i = 0; i < mpScaleObjects.Count; i++)
		{
			if (mpScaleObjects[i] is TargetingDroneObject)
			{
				TargetingDroneObject targetingDroneObject = mpScaleObjects[i] as TargetingDroneObject;
				if (targetingDroneObject.mpVehicle == vehicle)
				{
					targetingDroneObject.Explode();
				}
			}
		}
	}

	internal void SpawnAndUpdateGems(List<GemEffect> updatedGems)
	{
		foreach (GemEffect updatedGem in updatedGems)
		{
			if (updatedGem.lifeTime <= 0)
			{
				if (activeGemObjects.ContainsKey(updatedGem))
				{
					GemObject gemObject = activeGemObjects[updatedGem];
					gemObject.Expire();
					gemObjects.Remove(activeGemObjects[updatedGem]);
				}
				activeGemObjects.Remove(updatedGem);
				continue;
			}
			if (!countryMap.ContainsKey(updatedGem.country.id))
			{
				UnityEngine.Debug.Log("GEM: " + updatedGem.country.id + " not found");
				break;
			}
			GemObject gemObject2 = UnityEngine.Object.Instantiate(gemTemplate);
			gemObject2.name = "Gem+" + updatedGem.abilityName + "+" + updatedGem.id;
			gemObject2.transform.parent = base.transform;
			gemObject2.isMine = localPlayerDisease == updatedGem.disease;
			gemObjects.Add(gemObject2);
			activeGemObjects.Add(updatedGem, gemObject2);
			mpScaleObjects.Add(gemObject2);
			gemObject2.Initialise(updatedGem, countryMap[updatedGem.country.id], localPlayerDisease == updatedGem.disease, updatedGem.position);
			gemObject2.SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
			gemObject2.SetGemType(updatedGem.abilityName);
			gemObject2.SetVisible(localPlayerDisease == updatedGem.disease);
		}
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
		switch (withModule.Name)
		{
		case "15A":
			CGameManager.SetPaused(state: true, forced: true);
			break;
		}
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
		switch (completedModule.Name)
		{
		case "5A":
			TutorialSystem.CheckModule(() => true, "6A");
			break;
		}
	}

	public void OnTutorialModeExit(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialSkip(AurochDigital.Tutorial.Module skippedModule)
	{
	}

	public void OnTutorialSuspend(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialResume(AurochDigital.Tutorial.Module currentModule)
	{
	}
}
