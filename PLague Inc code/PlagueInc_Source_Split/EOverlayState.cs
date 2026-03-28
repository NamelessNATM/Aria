// Extracted from Monolith
	public enum EOverlayState
	{
		OFF,
		SELECTED,
		VALID,
		P2_INTENT,
		P2,
		PORTAL_TARGET
	}

	private Country country;

	internal MeshFilter countryMesh;

	internal MeshFilter colliderMesh;

	private NexusObject mpNexus;

	private FortObject mpFort;

	private ApeLabObject mpLab;

	private CoopLabObject coopLab;

	public GameObject mpNexusLocation;

	public GameObject mpFortLocation;

	public GameObject mpLabLocation;

	public GameObject coopLabLocation;

	public GameObject mpColonyLocation;

	public GameObject mpCastleLocation;

	public GameObject mpVampireContainer;

	public PortObject mpAirport;

	public List<PortObject> mpSeaport;

	private bool mbSeaStatus = true;

	private bool mbAirStatus = true;

	internal CastleObject mpCastleObject;

	internal List<MPVehicleDiseaseTrail> mpVehicleDiseaseTrails = new List<MPVehicleDiseaseTrail>();

	private GameObject overlay;

	internal float area;

	private Color overlayColor;

	private bool isSelected;

	private bool apeInfectDisplayed;

	private bool bloodRageDisplayed;

	private Coroutine bloodRageCoroutine;

	private bool borderCloseDisplayed;

	private bool borderClosePulsing;

	private float zComBorder;

	private int borderFadeDirection = 1;

	private Color normalBorderColor = Color.clear;

	private float borderPulseSpeed = 1f;

	private bool isContinuousPulse;

	private InfectionParticleSystem system;

	private ParticleSystem[] bloodRageParticleEmitters;

	private float minOverlayAlpha = 0.01f;

	private float maxOverlayAlpha = 0.25f;

	private int lastDiseaseTurn;

	private int lastState;

	public CountryParticles reanimateParticles;

	public CountryParticles apeRampageParticles;

	public GameObject bloodRageParticles;

	private bool fortBorder;

	private bool hadApes;

	private int[] meshTriangles;

	private Vector3[] meshVertices;

	private bool restartingFromReconnect;

	public string countryID => base.name;

	internal int peoplePerDot => Mathf.RoundToInt((float)country.originalPopulation / (area / 3f));

	private void Start()
	{
		countryMesh = GetComponent<MeshFilter>();
		colliderMesh = countryMesh;
		overlay = new GameObject();
		BloodRageEffectEnd();
		overlay.AddComponent<MeshRenderer>();
		MeshFilter meshFilter = overlay.AddComponent<MeshFilter>();
		meshFilter.mesh = countryMesh.mesh;
		overlay.GetComponent<Renderer>().material = InfectionPlaneContainer.instance.overlayMaterial;
		overlay.GetComponent<Renderer>().material.mainTexture = GetComponent<Renderer>().material.mainTexture;
		overlay.transform.parent = base.transform;
		overlay.transform.localPosition = Vector3.zero;
		overlay.transform.localRotation = Quaternion.identity;
		overlay.name = base.name + " selected";
		overlay.layer = 26;
		overlay.SetActive(value: false);
		CInterfaceManager.instance.AddCountryLink(base.name, this);
		SetAirportState(isOpen: true);
		SetSeaportState(isOpen: true);
	}

	public void Initialise()
	{
		StopAllCoroutines();
		for (int i = 0; i < mpVehicleDiseaseTrails.Count; i++)
		{
			mpVehicleDiseaseTrails[i].Initialise();
		}
		GetComponent<Renderer>().material.SetFloat("_Glow", 0f);
		GetComponent<Renderer>().material.SetColor("_BorderColor", Color.clear);
		GetComponent<Renderer>().material.SetColor("_InfectColor", Color.clear);
		borderCloseDisplayed = false;
		overlay.SetActive(value: false);
		country = World.instance.GetCountry(base.name);
		if (country == null)
		{
			UnityEngine.Debug.LogError("NULL COUNTRY FOR: " + base.name);
		}
		else
		{
			Vector3 size = colliderMesh.GetComponent<Renderer>().bounds.size;
			area = size.x * size.y * 25f * 25f;
			StartCoroutine(CountryUpdate());
		}
		if ((bool)system)
		{
			system.Initialise();
		}
		SetAirportEnabled(country.hasAirport);
		SetAirportState(isOpen: true);
		SetSeaportState(isOpen: true);
		SetSelected(EOverlayState.OFF);
		lastState = 0;
		BloodRageEffectEnd(clear: true);
	}

	public void SetSelected(EOverlayState state = EOverlayState.SELECTED)
	{
		isSelected = state == EOverlayState.SELECTED;
		overlay.SetActive(state != EOverlayState.OFF);
		if (state != 0)
		{
			Color color = Color.white;
			switch (state)
			{
			case EOverlayState.SELECTED:
				color = CInterfaceManager.instance.currentAAHighlightSet.selected;
				break;
			case EOverlayState.VALID:
				color = CInterfaceManager.instance.currentAAHighlightSet.valid;
				break;
			case EOverlayState.P2_INTENT:
				color = CInterfaceManager.instance.currentAAHighlightSet.p2Intent;
				break;
			case EOverlayState.P2:
				color = CInterfaceManager.instance.currentAAHighlightSet.p2;
				break;
			case EOverlayState.PORTAL_TARGET:
				color = CInterfaceManager.instance.currentAAHighlightSet.portalTarget;
				break;
			}
			if (overlayColor != color)
			{
				overlay.GetComponent<Renderer>().material.SetColor("_GlowColor", color);
				overlayColor = color;
			}
		}
	}

	private void UpdateBorderColor()
	{
		if (country == null)
		{
			return;
		}
		if (!country.borderStatus && !borderCloseDisplayed)
		{
			borderCloseDisplayed = true;
			StartCoroutine(PulseBordersCo(new Color(1f, 0f, 0f, 1f)));
		}
		if (!apeInfectDisplayed && CGameManager.localPlayerInfo != null && CGameManager.localPlayerInfo.disease != null && CGameManager.localPlayerInfo.disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
		{
			LocalDisease localDisease = CGameManager.localPlayerInfo.disease.GetLocalDisease(country);
			if (localDisease != null && localDisease.apeInfectedPopulation > 1)
			{
				apeInfectDisplayed = true;
				StartCoroutine(PulseBordersCo(new Color(0f, 40f / 51f, 0f, 1f)));
			}
		}
		if (!bloodRageDisplayed)
		{
			if (CGameManager.localPlayerInfo != null && CGameManager.localPlayerInfo.disease != null && CGameManager.localPlayerInfo.disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
			{
				LocalDisease localDisease2 = CGameManager.localPlayerInfo.disease.GetLocalDisease(country);
				if (localDisease2 != null && localDisease2.consumeFlag > 0)
				{
					BloodRageEffect();
				}
			}
		}
		else if (bloodRageDisplayed && CGameManager.localPlayerInfo != null && CGameManager.localPlayerInfo.disease != null && CGameManager.localPlayerInfo.disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
		{
			LocalDisease localDisease3 = CGameManager.localPlayerInfo.disease.GetLocalDisease(country);
			if (localDisease3 != null && localDisease3.consumeFlag < 1)
			{
				BloodRageEffectEnd();
			}
		}
	}

	public void SetApeBorderState(bool state)
	{
		IPlayerInfo localPlayerInfo = CGameManager.localPlayerInfo;
		Disease disease = localPlayerInfo.disease;
		if (localPlayerInfo == null || disease == null || disease.diseaseType != Disease.EDiseaseType.SIMIAN_FLU)
		{
			return;
		}
		LocalDisease localDisease = disease.GetLocalDisease(country);
		if (localDisease != null)
		{
			UnityEngine.Debug.Log("Setting Border " + country.name + "  to :" + state);
			if (localDisease.apeInfectedPopulation > 1 && state)
			{
				normalBorderColor = new Color32(0, 200, 0, byte.MaxValue);
			}
			else
			{
				normalBorderColor = Color.clear;
			}
			if (!borderClosePulsing && !fortBorder)
			{
				GetComponent<Renderer>().material.SetColor("_BorderColor", normalBorderColor);
			}
		}
	}

	private IEnumerator RagePulseBorders(Color baseCol, float speed = 1f)
	{
		borderClosePulsing = true;
		borderPulseSpeed = speed;
		float a = 0f;
		Renderer r = GetComponent<Renderer>();
		Material i = r.material;
		while (bloodRageDisplayed)
		{
			while (a < 1f && bloodRageDisplayed)
			{
				a += Time.deltaTime * borderPulseSpeed;
				Color col2 = baseCol;
				col2.a = baseCol.a * a;
				i.SetColor("_BorderColor", col2);
				yield return null;
			}
			while (a > 0f && bloodRageDisplayed)
			{
				a -= Time.deltaTime * borderPulseSpeed;
				Color col = baseCol;
				col.a = baseCol.a * a;
				i.SetColor("_BorderColor", col);
				yield return null;
			}
		}
		i.SetColor("_BorderColor", normalBorderColor);
		borderClosePulsing = false;
	}

	public void BeginPulseBorders(Color baseCol, float speed = 1f)
	{
		isContinuousPulse = true;
		StartCoroutine(ContinuousPulseBorders(baseCol, speed));
	}

	public void StopPulseBorders()
	{
		isContinuousPulse = false;
	}

	private IEnumerator ContinuousPulseBorders(Color baseCol, float speed = 1f)
	{
		borderClosePulsing = true;
		borderPulseSpeed = speed;
		float a = 0f;
		Renderer r = GetComponent<Renderer>();
		Material i = r.material;
		while (isContinuousPulse)
		{
			while (a < 1f && isContinuousPulse)
			{
				a += Time.deltaTime * borderPulseSpeed;
				if (!isSelected)
				{
					Color col2 = baseCol;
					col2.a = baseCol.a * a;
					i.SetColor("_BorderColor", col2);
				}
				yield return null;
			}
			while (a > 0f && isContinuousPulse)
			{
				a -= Time.deltaTime * borderPulseSpeed;
				if (!isSelected)
				{
					Color col = baseCol;
					col.a = baseCol.a * a;
					i.SetColor("_BorderColor", col);
				}
				yield return null;
			}
		}
		i.SetColor("_BorderColor", normalBorderColor);
		borderClosePulsing = false;
	}

	private IEnumerator PulseBordersCo(Color baseCol, float speed = 1f)
	{
		borderClosePulsing = true;
		borderPulseSpeed = speed;
		float a = 0f;
		while (CUIManager.instance.GetCurrentScreen() != CHUDScreen.instance)
		{
			yield return null;
		}
		while (a < 1f)
		{
			a += Time.deltaTime * borderPulseSpeed;
			Color col = baseCol;
			col.a = baseCol.a * a;
			GetComponent<Renderer>().material.SetColor("_BorderColor", col);
			yield return null;
		}
		while (a > 0f)
		{
			a -= Time.deltaTime * borderPulseSpeed;
			GetComponent<Renderer>().material.SetColor("_BorderColor", baseCol);
			yield return null;
		}
		GetComponent<Renderer>().material.SetColor("_BorderColor", normalBorderColor);
		borderClosePulsing = false;
	}

	public Country GetCountry()
	{
		return country;
	}

	public static int GetCountryState(Country c)
	{
		int num = 0;
		if (c.deadPercent > 0.999f || c.isDestroyed)
		{
			num = 6;
		}
		else if (c.deadPercent > 0.7f)
		{
			num = 5;
		}
		else if (c.publicOrder < 0.3f)
		{
			num = 4;
		}
		else if (c.publicOrder < 0.6f)
		{
			num = 3;
		}
		else if (c.publicOrder < 0.9f)
		{
			num = 2;
		}
		else if (c.infectedPercent > 0.1f)
		{
			if (c is MPCountry)
			{
				LocalDisease localDisease = c.GetLocalDisease(CGameManager.localPlayerInfo.disease);
				if (localDisease.infectedPercent > 0.1f)
				{
					num = 1;
				}
			}
			else
			{
				num = 1;
			}
		}
		bool flag = false;
		for (int i = 0; i < World.instance.diseases.Count; i++)
		{
			if (World.instance.diseases[i].diseaseNoticed)
			{
				flag = true;
				break;
			}
		}
		if (!flag && num > 1)
		{
			num = 1;
		}
		return num;
	}

	public void AddSpreadWave(Vector3 position, int diseaseID)
	{
		InfectionParticleSystem infectionSystem = GetInfectionSystem();
		infectionSystem.AddWave(position, diseaseID);
	}

	public static CountryView GetCountryAt(Vector3 pos)
	{
		RaycastHit[] array = Physics.RaycastAll(new Ray(pos - Vector3.forward * 10f, Vector3.forward), 20f);
		for (int i = 0; i < array.Length; i++)
		{
			CountryView component = array[i].collider.GetComponent<CountryView>();
			if ((bool)component)
			{
				return component;
			}
		}
		return null;
	}

	public void BloodRageEffect()
	{
		bloodRageDisplayed = true;
		StartCoroutine(RagePulseBorders(new Color(40f / 51f, 0f, 0f, 1f), 1f));
		if (bloodRageParticleEmitters == null)
		{
			bloodRageParticleEmitters = bloodRageParticles.GetComponentsInChildren<ParticleSystem>();
		}
		for (int i = 0; i < bloodRageParticleEmitters.Length; i++)
		{
			bloodRageParticleEmitters[i].enableEmission = true;
		}
	}

	public void BloodRageEffectEnd(bool clear = false)
	{
		if (bloodRageParticleEmitters == null)
		{
			bloodRageParticleEmitters = bloodRageParticles.GetComponentsInChildren<ParticleSystem>();
		}
		for (int i = 0; i < bloodRageParticleEmitters.Length; i++)
		{
			bloodRageParticleEmitters[i].enableEmission = false;
			if (clear)
			{
				bloodRageParticleEmitters[i].Clear();
			}
		}
		bloodRageDisplayed = false;
	}

	public void ApeRampageEffect(long amount)
	{
		apeRampageParticles.StartEffect(100000L, area);
	}

	public void ApeStealthEffect(long amount)
	{
		reanimateParticles.StartEffect(1000L, area);
	}

	public void ReanimateEffect(long amount)
	{
		reanimateParticles.StartEffect(amount, area);
	}

	public void ImmuneShockEffect(Vector3 pos, bool isMine = true)
	{
		MultiplayerGame multiplayerGame = (MultiplayerGame)CGameManager.game;
		CInterfaceManager.instance.CreateImmuneShockObject(pos, isMine, this, ((MPDisease)multiplayerGame.GetMyDisease()).immuneShockCounterMax);
	}

	public void NukeStrikeEffect(Vector3 pos, bool isMine = true)
	{
		CInterfaceManager.instance.CreateNukeExplosion(pos, isMine, this, 10f);
	}

	public void BenignMimicEffect(Vector3 pos, bool isMine = true)
	{
		MultiplayerGame multiplayerGame = (MultiplayerGame)CGameManager.game;
		CInterfaceManager.instance.CreateBenignMimicObject(pos, isMine, this, ((MPDisease)multiplayerGame.GetMyDisease()).benignCounterMax);
	}

	public void InfectBoostEffect(Vector3 pos, bool isMine = true)
	{
		CooperativeGame cooperativeGame = (CooperativeGame)CGameManager.game;
		CInterfaceManager.instance.CreateInfectBoostObject(pos, isMine, this, ((CoopDisease)cooperativeGame.GetMyDisease()).infectBoostCounterMax);
	}

	public void LethalBoostEffect(Vector3 pos, bool isMine = true)
	{
		CooperativeGame cooperativeGame = (CooperativeGame)CGameManager.game;
		CInterfaceManager.instance.CreateLethalBoostObject(pos, isMine, this, ((CoopDisease)cooperativeGame.GetMyDisease()).lethalBoostCounterMax);
	}

	public void Cleanup()
	{
		if ((bool)system)
		{
			UnityEngine.Object.DestroyImmediate(system.gameObject);
			GetComponent<Renderer>().material.SetColor("_BorderColor", Color.clear);
			GetComponent<Renderer>().material.SetColor("_InfectColor", Color.clear);
			borderCloseDisplayed = false;
		}
		if (mpFort != null)
		{
			mpFort.Cleanup();
			UnityEngine.Object.Destroy(mpFort.gameObject);
		}
		if (mpNexus != null)
		{
			mpNexus.Cleanup();
			UnityEngine.Object.Destroy(mpNexus.gameObject);
		}
		country = null;
	}

	public InfectionParticleSystem GetInfectionSystem(bool create = true)
	{
		if (!system && create)
		{
			system = UnityEngine.Object.Instantiate(EffectsManager.instance.infectionSystemPrefab, colliderMesh.transform.position, base.transform.rotation) as InfectionParticleSystem;
			system.name = system.name.Replace("Clone", countryID);
			system.countryView = this;
			system.Initialise();
			system.transform.parent = base.transform;
			system.emitMesh = colliderMesh;
		}
		return system;
	}

	private IEnumerator CountryUpdate()
	{
		while (true)
		{
			if (country != null && World.instance != null)
			{
				if (restartingFromReconnect && country.diseaseNexus != null)
				{
					AddSpreadWave(GetRandomPositionInsideCountry(), country.diseaseNexus.id);
				}
				while (World.instance != null && lastDiseaseTurn == World.instance.DiseaseTurn)
				{
					yield return null;
				}
				if (World.instance != null && country != null)
				{
					lastDiseaseTurn = World.instance.DiseaseTurn;
					if (country.portStatus != mbSeaStatus)
					{
						SetSeaportState(country.portStatus);
					}
					if (country.airportStatus != mbAirStatus)
					{
						SetAirportState(country.airportStatus);
					}
					UpdateBorderColor();
					int state = GetCountryState(country);
					if (state != lastState)
					{
						lastState = state;
						CInterfaceManager.instance.CountryStateChanged(country);
					}
					bool consume2 = false;
					if (country.totalInfected > 0 || country.totalDead > 0 || country.totalZombie > 0)
					{
						Color col = Color.clear;
						float overlayMinPercent = 0.2f;
						foreach (Disease d in World.instance.diseases)
						{
							LocalDisease ld = d.GetLocalDisease(country);
							if (!system || !system.HasWaves(d.id))
							{
								if (ld.infectedPercent > 0.25f || (d.diseaseType == Disease.EDiseaseType.SIMIAN_FLU && ld.infectedPopulation > 10 && ld.apeInfectedPopulation > 1))
								{
									AddSpreadWave(GetRandomPositionInsideCountry(), ld.disease.id);
									GetInfectionSystem().UpdateSystem(ld);
								}
							}
							else
							{
								system.UpdateSystem(ld);
							}
							if (ld.consumeFlag > 0)
							{
								consume2 = true;
							}
						}
						List<LocalDisease> sorted = new List<LocalDisease>(country.localDiseases);
						sorted.Sort(InfectionControlSort);
						if (sorted.Count > 0)
						{
							LocalDisease winner = sorted[0];
							float totalPercent = winner.zombiePercent + winner.infectedPercent + winner.deadPercent / (float)World.instance.diseases.Count;
							if (totalPercent > overlayMinPercent)
							{
								DiseaseColourSet dcol = CGameManager.game.GetColourSet(winner.disease);
								Color c2 = Color.Lerp(dcol.infectedColour, dcol.deadColour, winner.zombiePercent + winner.deadPercent);
								c2.a = Mathf.Min(maxOverlayAlpha / (1f - overlayMinPercent) * (totalPercent - overlayMinPercent), maxOverlayAlpha);
								if (c2.a > minOverlayAlpha)
								{
									col = c2;
								}
							}
							if (system != null)
							{
								system.UpdateDiseaseOverlays(sorted, country.deadPercent);
							}
							GetComponent<Renderer>().material.SetColor("_InfectColor", col);
						}
					}
					if (CGameManager.IsMultiplayerGame)
					{
						for (int i = 0; i < mpVehicleDiseaseTrails.Count; i++)
						{
							mpVehicleDiseaseTrails[i].TrailUpdate();
						}
					}
				}
			}
			yield return null;
		}
	}

	private void Update()
	{
		if (country == null || CGameManager.localPlayerInfo.disease == null)
		{
			return;
		}
		LocalDisease localDisease = country.GetLocalDisease(CGameManager.localPlayerInfo.disease);
		if (mpLab != null)
		{
			mpLab.SetAttackedState(localDisease.apeStatusRampage == 1);
		}
		if (!borderClosePulsing)
		{
			bool flag = country.HasApeRampage();
			if (country.HasFort() || country.apeLabStatus == EApeLabState.APE_LAB_ACTIVE || flag)
			{
				zComBorder += (float)borderFadeDirection * Time.deltaTime * CInterfaceManager.instance.zComBorderPulseSpeed;
				if (zComBorder > 1f)
				{
					zComBorder = 1f;
					borderFadeDirection = -1;
				}
				if (zComBorder < 0f)
				{
					zComBorder = 0f;
					borderFadeDirection = 1;
				}
				Color color = CInterfaceManager.instance.zComBorderColor;
				if (flag)
				{
					color = CInterfaceManager.instance.apeRampageBorderColor;
				}
				color.a *= 0.75f + zComBorder / 4f;
				GetComponent<Renderer>().material.SetColor("_BorderColor", color);
				fortBorder = true;
			}
			else if (fortBorder)
			{
				GetComponent<Renderer>().material.SetColor("_BorderColor", normalBorderColor);
				fortBorder = false;
			}
		}
		bool flag2 = localDisease.apeInfectedPopulation > 0;
		if (flag2 != hadApes && CInterfaceManager.instance.SelectedCountryView != this)
		{
			CInterfaceManager.instance.SetCountryHighlight(this);
		}
		hadApes = flag2;
	}

	private int InfectionControlSort(LocalDisease a, LocalDisease b)
	{
		if (a == b)
		{
			return 0;
		}
		if (a == null)
		{
			return 1;
		}
		if (b == null)
		{
			return -1;
		}
		return a.controlledInfected.CompareTo(b.controlledInfected);
	}

	public Vector3 GetRandomPositionInsideCountry()
	{
		if (meshVertices == null)
		{
			meshVertices = colliderMesh.mesh.vertices;
		}
		if (meshTriangles == null)
		{
			meshTriangles = colliderMesh.mesh.triangles;
		}
		return colliderMesh.transform.TransformPoint(CUtils.GetRandomMeshPoint(meshTriangles, meshVertices));
	}

	public void SetSeaportState(bool isOpen)
	{
		mbSeaStatus = isOpen;
		if (mpSeaport != null)
		{
			for (int i = 0; i < mpSeaport.Count; i++)
			{
				mpSeaport[i].SetState(isOpen);
			}
		}
	}

	public void PulseDiseaseSpreadWaves(Disease d)
	{
		if (system != null)
		{
			system.ForceBloom(country.GetLocalDisease(d));
		}
	}

	public void SetAirportEnabled(bool isEnabled)
	{
		if (mpAirport == null)
		{
			UnityEngine.Debug.Log("Null airport");
		}
		else
		{
			mpAirport.gameObject.SetActive(isEnabled);
		}
	}

	public void SetAirportState(bool isOpen)
	{
		mbAirStatus = isOpen;
		if (mpAirport == null)
		{
			UnityEngine.Debug.Log("Null airport");
		}
		else
		{
			mpAirport.SetState(isOpen);
		}
	}

	public string Serialize(bool forNetworking)
	{
		if (system == null)
		{
			return string.Empty;
		}
		if (forNetworking)
		{
			return "recalculate";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (InfectionParticleSystem.SpreadWave wave in system.waves)
		{
			stringBuilder.Append(CUtils.SerializeVector3(wave.position)).Append(":").Append(wave.dots)
				.Append(":")
				.Append(wave.diseaseID)
				.Append("~");
		}
		return stringBuilder.ToString();
	}

	public void Unserialize(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return;
		}
		if (str == "recalculate")
		{
			UnityEngine.Debug.Log("REACALCULATING STUFF");
			restartingFromReconnect = true;
			return;
		}
		string[] array = str.Split('~');
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				string[] array2 = array[i].Split(':');
				InfectionParticleSystem.SpreadWave spreadWave = InfectionParticleSystem.SpreadWave.Create();
				spreadWave.diseaseID = int.Parse(array2[2]);
				spreadWave.dots = int.Parse(array2[1]);
				spreadWave.position = CUtils.UnserializeVector3(array2[0]);
			}
		}
	}

	public void BufferRenderTextures()
	{
		if ((bool)system)
		{
			system.BufferRenderTextures(force: true);
		}
	}

	public void RestoreRenderTextures()
	{
		if ((bool)system)
		{
			system.ReloadRenderTextures();
		}
	}

	public void AttachNexus(NexusObject nexus)
	{
		if (mpNexusLocation == null)
		{
			mpNexusLocation = new GameObject("NexusLocationCreated");
			mpNexusLocation.transform.parent = base.transform;
			mpNexusLocation.transform.localPosition = Vector3.zero;
			mpNexusLocation.transform.localScale = Vector3.one;
		}
		nexus.transform.parent = mpNexusLocation.transform;
		nexus.transform.localPosition = new Vector3(0f, 0f, -0.2f);
		nexus.transform.localScale = Vector3.one;
		mpNexus = nexus;
		Vector3 position = mpNexusLocation.transform.position;
		if (mpNexusLocation.transform.position.y > 6f && mpNexusLocation.transform.position.x > -8f && mpNexusLocation.transform.position.x < 8f)
		{
			position.y = 6f;
			position.x -= 0.25f;
		}
		mpNexusLocation.transform.position = position;
	}

	public void AttachFort(FortObject fort)
	{
		if (mpFortLocation == null)
		{
			mpFortLocation = new GameObject("FortLocationCreated");
			mpFortLocation.transform.parent = base.transform;
			mpFortLocation.transform.position = Vector3.zero;
			mpFortLocation.transform.localScale = Vector3.one;
		}
		fort.transform.parent = mpFortLocation.transform;
		fort.transform.localPosition = -0.1f * Vector3.forward;
		fort.transform.localScale = Vector3.one;
		mpFort = fort;
		country.fortPosition = fort.transform.position;
	}

	public void AttachLab(ApeLabObject lab)
	{
		if (mpLabLocation == null)
		{
			mpLabLocation = new GameObject("LabLocationCreated");
			mpLabLocation.transform.parent = base.transform;
			mpLabLocation.transform.localPosition = Vector3.zero;
			mpLabLocation.transform.localScale = Vector3.one;
		}
		lab.transform.parent = mpLabLocation.transform;
		lab.transform.localPosition = -0.1f * Vector3.forward;
		lab.transform.localScale = Vector3.one;
		mpLab = lab;
	}

	public void AttachColony(ApeColonyObject colony)
	{
		if (mpColonyLocation == null)
		{
			mpColonyLocation = new GameObject("ColonyLocationCreated");
			mpColonyLocation.transform.parent = base.transform;
			mpColonyLocation.transform.localPosition = Vector3.zero;
			mpColonyLocation.transform.localScale = Vector3.one;
		}
		colony.transform.parent = mpColonyLocation.transform;
		colony.transform.localPosition = -0.1f * Vector3.forward;
		colony.transform.localScale = Vector3.one;
		if (country.apeColonyPosition.HasValue)
		{
			mpColonyLocation.transform.position = country.apeColonyPosition.Value;
		}
		CGameManager.game.ResetApeColony(country, CGameManager.localPlayerInfo.disease);
	}

	public void AttachCastle(CastleObject castle)
	{
		if (mpCastleLocation == null)
		{
			mpCastleLocation = new GameObject("CastleLocationCreated");
			mpCastleLocation.transform.parent = base.transform;
			mpCastleLocation.transform.localPosition = Vector3.zero;
			mpCastleLocation.transform.localScale = Vector3.one;
		}
		mpCastleObject = castle;
		castle.transform.parent = mpCastleLocation.transform;
		castle.transform.localPosition = -0.1f * Vector3.forward;
		castle.transform.localScale = Vector3.one;
		if (country.localDiseases.Count > 0)
		{
			LocalDisease localDisease = country.localDiseases[0];
			if (localDisease.castlePosition.HasValue)
			{
				mpCastleLocation.transform.position = localDisease.castlePosition.Value;
			}
		}
	}

	public void AttachVampire(VampireObject vampireOb)
	{
		if (mpVampireContainer == null)
		{
			mpVampireContainer = new GameObject("VampireContainerCreated");
			mpVampireContainer.transform.parent = base.transform;
			mpVampireContainer.transform.localPosition = Vector3.zero;
			mpVampireContainer.transform.localScale = Vector3.one;
		}
		vampireOb.transform.parent = mpVampireContainer.transform;
		if (!vampireOb.vampire.currentPosition.HasValue)
		{
			vampireOb.vampire.currentPosition = GetRandomPositionInsideCountry();
		}
		vampireOb.transform.position = vampireOb.vampire.currentPosition.Value;
		Vector3 localPosition = vampireOb.transform.localPosition;
		localPosition.z = 0.1f;
		vampireOb.transform.localPosition = localPosition;
		vampireOb.transform.localScale = Vector3.one;
	}

	public void AttachCoopLab(CoopLabObject lab)
	{
		if (coopLabLocation == null)
		{
			coopLabLocation = new GameObject("LabLocationCreated");
			coopLabLocation.transform.parent = base.transform;
			coopLabLocation.transform.localPosition = Vector3.zero;
			coopLabLocation.transform.localScale = Vector3.one;
		}
		lab.transform.parent = coopLabLocation.transform;
		lab.transform.localPosition = -0.1f * Vector3.forward;
		lab.transform.localScale = Vector3.one;
		coopLab = lab;
		if (!(mpNexus != null))
		{
			return;
		}
		float num = 0.31f;
		float num2 = Vector3.Distance(coopLabLocation.transform.position, mpNexusLocation.transform.position);
		if (num2 < num)
		{
			Vector3 vector;
			if (base.transform.position == mpNexusLocation.transform.position)
			{
				Vector2 normalized = UnityEngine.Random.insideUnitCircle.normalized;
				vector = num * new Vector3(normalized.x, normalized.y, 0f);
			}
			else
			{
				vector = (num - num2) * (base.transform.position - mpNexusLocation.transform.position).normalized;
			}
			coopLabLocation.transform.position = mpNexusLocation.transform.position + vector;
		}
	}

	public void UpdateColonyPosition(ApeColonyObject colony)
	{
		if (country.apeColonyPosition.HasValue)
		{
			mpColonyLocation.transform.position = country.apeColonyPosition.Value;
		}
	}

	public void UpdateCastlePosition(CastleObject colony)
	{
		if (country.localDiseases.Count > 0)
		{
			LocalDisease localDisease = country.localDiseases[0];
			if (localDisease.castlePosition.HasValue)
			{
				mpCastleLocation.transform.position = localDisease.castlePosition.Value;
			}
		}
	}
}
