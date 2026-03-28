// Extracted from Monolith
	private class ParticleInfo
	{
		public Vector3 pos;

		public Color col;

		public int diseaseID;

		private static List<ParticleInfo> cache = new List<ParticleInfo>();

		public static ParticleInfo Create(Vector3 p, Color c, int id)
		{
			ParticleInfo particleInfo;
			if (cache.Count > 0)
			{
				particleInfo = cache[0];
				cache.RemoveAt(0);
			}
			else
			{
				particleInfo = new ParticleInfo();
			}
			particleInfo.pos = p;
			particleInfo.col = c;
			particleInfo.diseaseID = id;
			return particleInfo;
		}

		public void Recycle()
		{
			cache.Add(this);
		}
	}

	private const int DEAD_PEOPLE_PER_DOT_MULTIPLIER = 4;

	private const float CYCLE_DURATION = 10f;

	private const float CYCLE_GAP = 0f;

	private const float SPREAD_DISTANCE = 0.8f;

	private const int MAX_PARTICLES_PER_COUNTRY_PER_FRAME = 100;

	private const long MAX_TICKS_PER_FRAME = 25000L;

	private const int GLOBAL_PARTICLES_PER_FRAME = 500;

	public MeshFilter emitMesh;

	public DiseaseColourSet colourSet;

	private int colourRatioTotal;

	public float minSize;

	public float maxSize;

	private IDictionary<int, int> particleCounter = new Dictionary<int, int>();

	private IDictionary<int, int> deadParticleCounter = new Dictionary<int, int>();

	public List<SpreadWave> waves = new List<SpreadWave>();

	public List<SpreadWave> deadWaves = new List<SpreadWave>();

	public GameObject overlayPrefab;

	private GameObject[] overlays;

	private GameObject bloomOverlay;

	private GameObject deadOverlay;

	private GameObject mpStateOverlay;

	private Color32[] pixels;

	private int textureSize;

	private float textureScale = 1f;

	public Texture2D clearTexture;

	public Texture2D particleTexture;

	public Texture2D deadParticleTexture;

	public Color colorMultipleInfectedMPOverlay;

	public Color colorMineInfectedMPOverlay;

	public Color colorOtherInfectedMPOverlay;

	public Color colorDeadMPOverlay;

	private int particleWidth;

	private float particleScale;

	private int deadParticleWidth;

	private float deadParticleScale;

	public int resolution = 6;

	public int maxResolution = 11;

	private bool useDeadOverlay;

	private float boundSize;

	private Vector3 boundsOffset;

	private float spreadMult;

	public Material bloomMaterial;

	public Material deadMaterial;

	public Material mpStateMaterial;

	private float bloomSpeed = 1f;

	private float bloomTime;

	public float mpOverlayFadeOutSpeed = 1f;

	public float mpOverlayFadeInSpeed = 1f;

	private float overlayFade;

	private MPOverlayState targetMPOverlayState;

	private MPOverlayState lastMPOverlayState;

	private Color lastMPOverlayColor;

	private Color targetMPOverlayColor;

	private Vector3 targetMPOverlayPosition;

	public CountryView countryView;

	private long[] infectedChange;

	private long[] infectedAtLastUpdate;

	private long[] deadChange;

	private long[] deadAtLastUpdate;

	private HashSet<int> diseases = new HashSet<int>();

	public bool debugMe;

	private int colourDiseaseID = -1;

	private LocalDisease localDisease;

	private List<ParticleInfo> particleQueue = new List<ParticleInfo>();

	private List<ParticleInfo> deadParticleQueue = new List<ParticleInfo>();

	private float queueCount;

	private static float countryParticleBias = 1f;

	private static int globalParticlesThisFrame;

	private static int frameNumber = -1;

	private static long ticksThisFrame;

	private RenderTexture deadRenderTexture;

	private RenderTexture[] renderTextures;

	private float lastBufferTime;

	private Texture2D infectionTex;

	private Texture2D[] baseInfectionTextures;

	private Texture2D deadBuffer;

	private bool deadBufferActive;

	private Texture2D[] buffers;

	private bool[] bufferedRTs;

	private Texture2D tempBuffer;

	private bool reloading;

	public void Clear()
	{
		if (renderTextures != null)
		{
			for (int i = 0; i < renderTextures.Length; i++)
			{
				if (RenderTexture.active == renderTextures[i])
				{
					RenderTexture.active = null;
				}
				renderTextures[i].Release();
			}
		}
		if ((bool)deadRenderTexture)
		{
			if (RenderTexture.active == deadRenderTexture)
			{
				RenderTexture.active = null;
			}
			deadRenderTexture.Release();
		}
		if (buffers == null)
		{
			return;
		}
		for (int j = 0; j < buffers.Length; j++)
		{
			if (buffers[j] != null)
			{
				UnityEngine.Object.Destroy(buffers[j]);
			}
		}
		buffers = null;
	}

	public void Initialise()
	{
		Clear();
		Bounds bounds = countryView.countryMesh.GetComponent<Renderer>().bounds;
		boundSize = Mathf.Max(bounds.size.x, bounds.size.y);
		boundsOffset = new Vector3((bounds.size.x - boundSize) / 2f + boundSize / 2f, (bounds.size.y - boundSize) / 2f + boundSize / 2f, 0f);
		textureSize = (int)Mathf.Pow(2f, Mathf.Min(maxResolution, Mathf.Round(Mathf.Log(boundSize, 2f)) + (float)resolution));
		textureScale = (float)textureSize / boundSize;
		if (overlays == null || overlays.Length != World.instance.diseases.Count)
		{
			overlays = new GameObject[World.instance.diseases.Count];
		}
		if (infectedChange == null || infectedChange.Length != World.instance.diseases.Count)
		{
			infectedChange = new long[World.instance.diseases.Count];
		}
		if (infectedAtLastUpdate == null || infectedAtLastUpdate.Length != World.instance.diseases.Count)
		{
			infectedAtLastUpdate = new long[World.instance.diseases.Count];
		}
		if (deadChange == null || deadChange.Length != World.instance.diseases.Count)
		{
			deadChange = new long[World.instance.diseases.Count];
		}
		if (deadAtLastUpdate == null || deadAtLastUpdate.Length != World.instance.diseases.Count)
		{
			deadAtLastUpdate = new long[World.instance.diseases.Count];
		}
		if (renderTextures == null || renderTextures.Length != overlays.Length)
		{
			renderTextures = new RenderTexture[overlays.Length];
		}
		waves.Clear();
		particleWidth = particleTexture.width;
		particleScale = (float)particleWidth / textureScale;
		deadParticleWidth = deadParticleTexture.width;
		deadParticleScale = (float)deadParticleWidth / textureScale;
		spreadMult = Mathf.Clamp(countryView.area / 5000f, 1f, 2f);
		GameObject gameObject = InfectionPlaneContainer.instance.GetPlane(countryView.name).gameObject;
		base.transform.position = gameObject.transform.position;
		base.transform.rotation = gameObject.transform.rotation;
		for (int i = 0; i < overlays.Length; i++)
		{
			GameObject gameObject2 = overlays[i];
			if (!gameObject2)
			{
				gameObject2 = (overlays[i] = UnityEngine.Object.Instantiate(gameObject));
				gameObject2.transform.localPosition = new Vector3(0f, 0.01f, 0f);
				gameObject2.name = "infection overlay " + countryView.name + " Disease " + i;
			}
			gameObject2.SetActive(value: true);
			RenderTexture renderTexture = renderTextures[i];
			if (!renderTexture)
			{
				renderTexture = (renderTextures[i] = new RenderTexture(textureSize, textureSize, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB));
				renderTexture.useMipMap = false;
			}
			if (baseInfectionTextures != null && baseInfectionTextures.Length > i)
			{
				Graphics.Blit(baseInfectionTextures[i], renderTexture);
			}
			else
			{
				Graphics.Blit(clearTexture, renderTexture);
			}
			gameObject2.GetComponent<Renderer>().material.mainTexture = renderTexture;
			gameObject2.transform.parent = base.transform;
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.identity;
		}
		useDeadOverlay = CGameManager.IsMultiplayerGame;
		if (useDeadOverlay)
		{
			if (!deadOverlay)
			{
				deadOverlay = UnityEngine.Object.Instantiate(gameObject);
				deadOverlay.name = "dead overlay " + countryView.name;
				RenderTexture renderTexture2 = deadRenderTexture;
				if (!renderTexture2)
				{
					renderTexture2 = (deadRenderTexture = new RenderTexture(textureSize, textureSize, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB));
					renderTexture2.useMipMap = false;
					Graphics.Blit(clearTexture, renderTexture2);
				}
				deadOverlay.GetComponent<Renderer>().material = deadMaterial;
				deadOverlay.GetComponent<Renderer>().material.mainTexture = renderTexture2;
				deadOverlay.transform.parent = base.transform;
				deadOverlay.transform.localPosition = new Vector3(0f, 0.05f, 0f);
				deadOverlay.transform.localRotation = Quaternion.identity;
			}
			if (!mpStateOverlay && overlays.Length > 0 && (bool)overlays[0])
			{
				mpStateOverlay = UnityEngine.Object.Instantiate(gameObject);
				mpStateOverlay.name = "mp state overlay " + countryView.name;
				mpStateOverlay.GetComponent<Renderer>().material = mpStateMaterial;
				mpStateOverlay.transform.parent = base.transform;
				mpStateOverlay.transform.localPosition = new Vector3(0f, 0f, 0f);
				mpStateOverlay.transform.localRotation = Quaternion.identity;
			}
			mpStateOverlay.SetActive(value: false);
		}
		if (!bloomOverlay && overlays.Length > 0 && (bool)overlays[0])
		{
			bloomOverlay = UnityEngine.Object.Instantiate(gameObject);
			bloomOverlay.name = "infection overlay " + countryView.name + " bloom";
			bloomOverlay.GetComponent<Renderer>().material = bloomMaterial;
			bloomOverlay.GetComponent<Renderer>().material.mainTexture = overlays[0].GetComponent<Renderer>().material.mainTexture;
			bloomOverlay.transform.parent = base.transform;
			bloomOverlay.transform.localPosition = new Vector3(0f, 0.03f, 0f);
			bloomOverlay.transform.localRotation = Quaternion.identity;
		}
		bloomOverlay.SetActive(value: false);
		StartCoroutine(SystemBloomUpdate());
	}

	public void Bloom(LocalDisease ld, float duration, float speed, bool continuous)
	{
		IGame game = CGameManager.game;
		if (!(game == null))
		{
			float num = 1f;
			if (CGameManager.IsMultiplayerGame)
			{
				bloomOverlay.GetComponent<Renderer>().material.SetFloat("_Scale", 4f);
				num = GetAlpha(ld);
			}
			else
			{
				bloomOverlay.GetComponent<Renderer>().material.SetFloat("_Scale", 2f);
			}
			bloomOverlay.GetComponent<Renderer>().material.mainTexture = overlays[ld.disease.id].GetComponent<Renderer>().material.mainTexture;
			bloomOverlay.GetComponent<Renderer>().material.SetFloat("_Duration", duration);
			if (!continuous)
			{
				bloomTime = 0f;
				bloomOverlay.GetComponent<Renderer>().material.SetFloat("_BloomTime", 0f);
			}
			bloomSpeed = speed;
			bloomOverlay.GetComponent<Renderer>().material.SetInt("_Continuous", continuous ? 1 : 0);
			DiseaseColourSet diseaseColourSet = game.GetColourSet(ld.disease);
			Color color = Color.Lerp(Color.white, diseaseColourSet.deadColour, ld.deadPercent * 0.5f);
			if (ld.deadPercent >= 1f && CGameManager.IsMultiplayerGame)
			{
				color = diseaseColourSet.deadColour;
			}
			color.a *= num;
			bloomOverlay.GetComponent<Renderer>().material.color = color;
			bloomOverlay.SetActive(value: true);
		}
	}

	public void MultiPlayerToSinglePlayer()
	{
		bloomOverlay.SetActive(value: false);
		int id = CGameManager.localPlayerInfo.disease.id;
		bool flag = false;
		int num;
		for (num = 0; num < waves.Count; num++)
		{
			SpreadWave spreadWave = waves[num];
			if (spreadWave.diseaseID == id)
			{
				flag = true;
				break;
			}
			waves.Remove(spreadWave);
			spreadWave.Destroy();
			num--;
		}
		if (flag)
		{
			return;
		}
		Country country = countryView.GetCountry();
		long num2 = 0L;
		for (int i = 0; i < country.localDiseases.Count; i++)
		{
			if (country.localDiseases[i].diseaseID != id)
			{
				num2 = country.localDiseases[i].infectedPopulation;
			}
		}
		if (num2 > 0)
		{
			AddWave(countryView.GetRandomPositionInsideCountry(), id);
		}
	}

	private IEnumerator SystemBloomUpdate()
	{
		while (!(CGameManager.game == null))
		{
			while (countryView == null)
			{
				yield return new WaitForSeconds(1f);
			}
			Country c;
			for (c = countryView.GetCountry(); c == null; c = countryView.GetCountry())
			{
				yield return new WaitForSeconds(1f);
			}
			if ((CGameManager.gameType == IGame.GameType.VersusMP && ((MultiplayerGame)CGameManager.game).IsSPContinue) || (CGameManager.gameType == IGame.GameType.CoopMP && ((CooperativeGame)CGameManager.game).IsSPContinue))
			{
				bloomOverlay.SetActive(value: false);
				yield return new WaitForSeconds(1f);
				continue;
			}
			if (c.totalInfected + c.totalZombie > 0)
			{
				bool blooming2 = false;
				if (CanSeeDots(c))
				{
					for (int k = 0; k < c.localDiseases.Count; k++)
					{
						LocalDisease ld = c.localDiseases[k];
						if ((!CGameManager.IsMultiplayerGame || CGameManager.localPlayerInfo.disease.id != ld.diseaseID) && (ld.infectedPopulation + ld.zombie > 0 || CGameManager.IsMultiplayerGame))
						{
							blooming2 = true;
							float speed = 1f - c.deadPercent;
							if (ld.disease.cureFlag)
							{
								speed -= c.healthyPercent;
							}
							long totalIZ = c.totalInfected + c.totalZombie;
							float time = 10f;
							if (totalIZ > 0)
							{
								time = 10f * Mathf.Max(0.1f, 1f * (float)(ld.controlledInfected + ld.zombie) / (float)totalIZ);
							}
							Bloom(speed: Mathf.Max(0.1f, speed), ld: c.localDiseases[k], duration: time, continuous: true);
							float endTime = CInterfaceManager.instance.gameTime + 10f;
							while (CGameManager.game != null && CGameManager.game.ActualSpeed == 0)
							{
								yield return null;
							}
							while (CInterfaceManager.instance.gameTime < endTime)
							{
								yield return null;
							}
						}
					}
				}
				if (!blooming2)
				{
					if (CGameManager.IsMultiplayerGame)
					{
						for (int j = 0; j < c.localDiseases.Count; j++)
						{
							if (CGameManager.localPlayerInfo.disease.id != c.localDiseases[j].diseaseID && CanSeeDots(c))
							{
								Bloom(c.localDiseases[j], 10f, 0.0001f, continuous: true);
								blooming2 = true;
								break;
							}
						}
						if (!blooming2)
						{
							bloomOverlay.SetActive(value: false);
						}
					}
					else
					{
						Bloom(c.localDiseases[0], 10f, 0.0001f, continuous: true);
					}
				}
				yield return null;
				continue;
			}
			if (CGameManager.IsMultiplayerGame)
			{
				bool blooming = false;
				for (int i = 0; i < c.localDiseases.Count; i++)
				{
					if (CGameManager.localPlayerInfo.disease.id != c.localDiseases[i].diseaseID && CanSeeDots(c))
					{
						Bloom(c.localDiseases[i], 10f, 0.0001f, continuous: true);
						blooming = true;
						break;
					}
				}
				if (!blooming)
				{
					bloomOverlay.SetActive(value: false);
				}
			}
			else
			{
				Bloom(c.localDiseases[0], 10f, 0.0001f, continuous: true);
			}
			yield return new WaitForSeconds(1f);
		}
	}

	public void UpdateDiseaseOverlays(List<LocalDisease> sorted, float deadPercent)
	{
		for (int i = 0; i < sorted.Count; i++)
		{
			bool flag = false;
			if (sorted[i].disease == CGameManager.localPlayerInfo.disease)
			{
				flag = true;
			}
			if (flag)
			{
				Vector3 localPosition = overlays[sorted[i].disease.id].transform.localPosition;
				overlays[sorted[i].disease.id].transform.localPosition = localPosition;
				DiseaseColourSet diseaseColourSet = CGameManager.game.GetColourSet(sorted[i].disease);
				Color color = Color.Lerp(Color.white, diseaseColourSet.deadColour, deadPercent * 0.75f);
				color.a = 0.7f;
				if (CGameManager.IsMultiplayerGame)
				{
					color.a = GetAlpha(sorted[i]);
				}
				overlays[sorted[i].disease.id].GetComponent<Renderer>().material.color = color;
				overlays[sorted[i].disease.id].GetComponent<Renderer>().enabled = true;
			}
			else
			{
				overlays[sorted[i].disease.id].GetComponent<Renderer>().enabled = false;
			}
		}
		if (!CGameManager.IsMultiplayerGame)
		{
			return;
		}
		for (int j = 0; j < sorted.Count; j++)
		{
			LocalDisease localDisease = sorted[j];
			if (localDisease.disease != CGameManager.localPlayerInfo.disease)
			{
				DiseaseColourSet diseaseColourSet2 = CGameManager.game.GetColourSet(localDisease.disease);
				Color color2 = Color.Lerp(Color.white, diseaseColourSet2.deadColour, localDisease.deadPercent * 0.5f);
				if (localDisease.deadPercent >= 1f)
				{
					color2 = diseaseColourSet2.deadColour;
				}
				color2.a *= GetAlpha(localDisease);
				bloomOverlay.GetComponent<Renderer>().material.color = color2;
			}
		}
		Country country = countryView.GetCountry();
		if (CGameManager.game.CanSeeDots(country))
		{
			int num = 0;
			bool flag2 = false;
			bool flag3 = false;
			for (int k = 0; k < sorted.Count; k++)
			{
				if (deadPercent >= 0.999f)
				{
					flag2 = true;
					break;
				}
				if (sorted[k].infectedPercent > 0f && sorted[k].infectedPercent >= 1f - deadPercent - 0.001f)
				{
					if (sorted[k].diseaseID == CGameManager.localPlayerInfo.disease.id)
					{
						flag3 = true;
					}
					num++;
				}
			}
			targetMPOverlayColor = Color.clear;
			targetMPOverlayPosition = Vector3.zero;
			if (flag2)
			{
				targetMPOverlayState = MPOverlayState.Dead;
				targetMPOverlayColor = colorDeadMPOverlay;
				targetMPOverlayPosition = new Vector3(0f, 0.06f, 0f);
			}
			else if (num > 1)
			{
				targetMPOverlayState = MPOverlayState.Both;
				targetMPOverlayColor = colorMultipleInfectedMPOverlay;
				targetMPOverlayPosition = new Vector3(0f, 0.04f, 0f);
			}
			else if (num == 1)
			{
				targetMPOverlayState = MPOverlayState.Mine;
				targetMPOverlayColor = colorMineInfectedMPOverlay;
				targetMPOverlayPosition = new Vector3(0f, 0.02f, 0f);
				if (!flag3)
				{
					targetMPOverlayColor = colorOtherInfectedMPOverlay;
					targetMPOverlayPosition = Vector3.zero;
					targetMPOverlayState = MPOverlayState.Theirs;
				}
			}
			else
			{
				targetMPOverlayState = MPOverlayState.None;
			}
		}
		else
		{
			mpStateOverlay.SetActive(value: false);
		}
	}

	public bool CanSeeDots(Country c)
	{
		return CGameManager.game != null && CGameManager.game.CanSeeDots(c);
	}

	private IEnumerator DoForceBloom(LocalDisease ld)
	{
		if (ld.zombie + ld.infectedPopulation > 0)
		{
			float speed2 = 1f - ld.country.deadPercent;
			if (ld.disease.cureFlag)
			{
				speed2 -= ld.country.healthyPercent;
			}
			speed2 = Mathf.Max(0.1f, speed2);
			Bloom(ld, 10f, speed2, continuous: false);
			yield return new WaitForSeconds(10f);
			StartCoroutine(SystemBloomUpdate());
		}
	}

	public void ForceBloom(LocalDisease ld)
	{
		if (ld.infectedPopulation > 0)
		{
			StopAllCoroutines();
			StartCoroutine(DoForceBloom(ld));
		}
	}

	public float GetAlpha(LocalDisease ld)
	{
		int num = 0;
		if (particleCounter.ContainsKey(ld.disease.id))
		{
			num = particleCounter[ld.disease.id];
		}
		int num2 = (int)(ld.infectedPopulation / countryView.peoplePerDot);
		if (ld.infectedPopulation > 0)
		{
			num2 += (ld.disease.cureFlag ? 1 : 10);
		}
		if (num > 0 && num > num2)
		{
			float f = Mathf.Clamp01((float)num2 * 1f / (float)num);
			return Mathf.Clamp(Mathf.Pow(f, 0.5f), 0f, 0.7f);
		}
		return 0.7f;
	}

	public bool HasWaves(int id)
	{
		return diseases.Contains(id);
	}

	private bool ComputeNewWavePosition(SpreadWave wave, bool forSpreadWave, bool forDeadWave = false)
	{
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		Vector3 position = wave.position;
		do
		{
			num++;
			if (num > ((!forSpreadWave) ? 2 : 4))
			{
				return false;
			}
			Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			position = wave.position + new Vector3(insideUnitCircle.x, insideUnitCircle.y, 0f) * 0.8f * spreadMult;
			CountryView countryView;
			if (forDeadWave || CUtils.IntRand(0, 20) < 9)
			{
				countryView = CountryView.GetCountryAt(position);
				if (countryView != this.countryView)
				{
					countryView = null;
				}
			}
			else
			{
				flag2 = true;
				countryView = CountryView.GetCountryAt(position);
			}
			if (!(countryView == null))
			{
				flag = countryView == this.countryView;
				if (flag2)
				{
					countryView.AddSpreadWave(position, wave.diseaseID);
					flag2 = false;
				}
			}
		}
		while (!flag);
		wave.position = position;
		return true;
	}

	public void AddWave(Vector3 position, int diseaseID)
	{
		diseases.Add(diseaseID);
		SpreadWave spreadWave = SpreadWave.Create();
		spreadWave.position = position;
		spreadWave.diseaseID = diseaseID;
		waves.Add(spreadWave);
	}

	public void AddWave(SpreadWave sw)
	{
		waves.Add(sw);
	}

	public void UpdateSystem(LocalDisease ld)
	{
		UpdateSystem(ld, 5);
	}

	public void UpdateSystem(LocalDisease ld, int maxIterations)
	{
		long num = ld.infectedPopulation + ld.zombie;
		infectedChange[ld.diseaseID] += num - infectedAtLastUpdate[ld.diseaseID];
		infectedAtLastUpdate[ld.diseaseID] = num;
		if (num > 0 && (!particleCounter.ContainsKey(ld.disease.id) || particleCounter[ld.disease.id] < 10) && infectedChange[ld.diseaseID] < countryView.peoplePerDot)
		{
			infectedChange[ld.diseaseID] += (long)(Mathf.Min(num, 10f) * (float)countryView.peoplePerDot / 10f);
		}
		int num2 = 0;
		if (CGameManager.game.IsReplayActive)
		{
			maxIterations *= 4;
		}
		while (infectedChange[ld.diseaseID] > countryView.peoplePerDot && num2 < maxIterations)
		{
			num2++;
			for (int i = 0; i < waves.Count; i++)
			{
				SpreadWave spreadWave = waves[i];
				if (!UpdateSpreadWave(spreadWave))
				{
					waves.Remove(spreadWave);
					spreadWave.Destroy();
					i--;
				}
			}
		}
		if (!useDeadOverlay)
		{
			return;
		}
		long killedPopulation = ld.killedPopulation;
		deadChange[ld.diseaseID] += killedPopulation - deadAtLastUpdate[ld.diseaseID];
		if (killedPopulation > 100 && (!deadParticleCounter.ContainsKey(ld.disease.id) || deadParticleCounter[ld.disease.id] < 2))
		{
			deadChange[ld.diseaseID] += (long)(Mathf.Min(10f, killedPopulation) * (float)countryView.peoplePerDot * 4f / 10f);
		}
		if (deadAtLastUpdate[ld.diseaseID] == 0L)
		{
			SpreadWave spreadWave2 = SpreadWave.Create();
			spreadWave2.position = countryView.GetRandomPositionInsideCountry();
			spreadWave2.diseaseID = ld.diseaseID;
			deadWaves.Add(spreadWave2);
		}
		deadAtLastUpdate[ld.diseaseID] = killedPopulation;
		num2 = 0;
		if (CGameManager.game.IsReplayActive)
		{
			maxIterations *= 4;
		}
		while (deadChange[ld.diseaseID] > countryView.peoplePerDot * 4 && num2 < maxIterations)
		{
			num2++;
			for (int j = 0; j < deadWaves.Count; j++)
			{
				SpreadWave spreadWave3 = deadWaves[j];
				if (!UpdateDeadSpreadWave(spreadWave3))
				{
					deadWaves.Remove(spreadWave3);
					spreadWave3.Destroy();
					j--;
				}
			}
		}
		deadOverlay.SetActive(value: true);
	}

	private bool UpdateSpreadWave(SpreadWave wave)
	{
		if (colourDiseaseID != wave.diseaseID)
		{
			colourDiseaseID = wave.diseaseID;
			Disease disease = World.instance.GetDisease(wave.diseaseID);
			localDisease = disease.GetLocalDisease(countryView.GetCountry());
			colourSet = CGameManager.game.GetColourSet(disease);
			colourRatioTotal = 0;
			for (int i = 0; i < colourSet.ratios.Length; i++)
			{
				colourRatioTotal += colourSet.ratios[i];
			}
		}
		bool flag = false;
		if (!particleCounter.ContainsKey(wave.diseaseID))
		{
			particleCounter[wave.diseaseID] = 0;
		}
		if (particleCounter[wave.diseaseID] < 2 && countryView.GetCountry().diseaseNexus != null && countryView.GetCountry().diseaseNexus.id == wave.diseaseID)
		{
			flag = true;
		}
		if ((float)particleCounter[wave.diseaseID] > countryView.area / 2.7f)
		{
			infectedChange[wave.diseaseID] = 0L;
			return false;
		}
		if (infectedChange[wave.diseaseID] <= countryView.peoplePerDot)
		{
			return true;
		}
		if (localDisease.applyDotLimiter)
		{
			long num = localDisease.infectedPopulation + localDisease.zombie;
			if (num > 500)
			{
				localDisease.applyDotLimiter = false;
			}
			if (particleCounter[wave.diseaseID] > num)
			{
				return true;
			}
		}
		if (!ComputeNewWavePosition(wave, forSpreadWave: false))
		{
			return true;
		}
		IDictionary<int, int> dictionary;
		IDictionary<int, int> dictionary2 = (dictionary = particleCounter);
		int diseaseID;
		int key = (diseaseID = wave.diseaseID);
		diseaseID = dictionary[diseaseID];
		dictionary2[key] = diseaseID + 1;
		infectedChange[wave.diseaseID] = infectedChange[wave.diseaseID] - countryView.peoplePerDot;
		wave.dots++;
		int num2 = CUtils.IntRand(0, colourRatioTotal - 1);
		Color c = Color.magenta;
		for (int j = 0; j < colourSet.ratios.Length; j++)
		{
			num2 -= colourSet.ratios[j];
			if (num2 <= 0)
			{
				c = colourSet.colours[j];
				break;
			}
		}
		particleQueue.Add(ParticleInfo.Create(wave.position, c, wave.diseaseID));
		if (wave.dots % 10 == 0)
		{
			SpreadWave spreadWave = SpreadWave.Create();
			spreadWave.Clone(wave);
			if (!ComputeNewWavePosition(spreadWave, forSpreadWave: true))
			{
				if (flag)
				{
					wave.dots = 0;
					return true;
				}
				return false;
			}
			countryView.AddSpreadWave(spreadWave.position, spreadWave.diseaseID);
		}
		if (flag)
		{
			wave.dots = 0;
			return true;
		}
		if (wave.dots >= 15)
		{
			return false;
		}
		return true;
	}

	private bool UpdateDeadSpreadWave(SpreadWave wave)
	{
		if (colourDiseaseID != wave.diseaseID)
		{
			colourDiseaseID = wave.diseaseID;
			Disease disease = World.instance.GetDisease(wave.diseaseID);
			localDisease = disease.GetLocalDisease(countryView.GetCountry());
			colourSet = CGameManager.game.GetColourSet(disease);
			colourRatioTotal = 0;
			for (int i = 0; i < colourSet.ratios.Length; i++)
			{
				colourRatioTotal += colourSet.ratios[i];
			}
		}
		bool flag = true;
		if (!deadParticleCounter.ContainsKey(wave.diseaseID))
		{
			deadParticleCounter[wave.diseaseID] = 0;
		}
		if ((float)deadParticleCounter[wave.diseaseID] > countryView.area / 2.7f)
		{
			deadChange[wave.diseaseID] = 0L;
			return false;
		}
		if (deadChange[wave.diseaseID] <= countryView.peoplePerDot * 4)
		{
			return true;
		}
		long killedPopulation = localDisease.killedPopulation;
		if (killedPopulation <= 500 && deadParticleCounter[wave.diseaseID] > killedPopulation)
		{
			return true;
		}
		if (!ComputeNewWavePosition(wave, forSpreadWave: false))
		{
			return true;
		}
		IDictionary<int, int> dictionary;
		IDictionary<int, int> dictionary2 = (dictionary = deadParticleCounter);
		int diseaseID;
		int key = (diseaseID = wave.diseaseID);
		diseaseID = dictionary[diseaseID];
		dictionary2[key] = diseaseID + 1;
		deadChange[wave.diseaseID] = deadChange[wave.diseaseID] - countryView.peoplePerDot * 4;
		wave.dots++;
		Color deadParticleColour = colourSet.deadParticleColour;
		deadParticleQueue.Add(ParticleInfo.Create(wave.position, deadParticleColour, wave.diseaseID));
		if (wave.dots % 10 == 0)
		{
			SpreadWave spreadWave = SpreadWave.Create();
			spreadWave.Clone(wave);
			if (!ComputeNewWavePosition(spreadWave, forSpreadWave: true, forDeadWave: true))
			{
				if (flag)
				{
					wave.dots = 0;
					return true;
				}
				return false;
			}
			deadWaves.Add(spreadWave);
		}
		if (flag)
		{
			wave.dots = 0;
			return true;
		}
		if (wave.dots >= 15)
		{
			return false;
		}
		return true;
	}

	public void Update()
	{
		if (!(CGameManager.game != null))
		{
			return;
		}
		if (CGameManager.game.ActualSpeed > 0)
		{
			if (particleQueue.Count > 0 || deadParticleQueue.Count > 0)
			{
				int num = 500;
				if (CGameManager.game.IsReplayActive)
				{
					num *= 4;
				}
				if (renderTextures != null && !renderTextures[0].IsCreated())
				{
					if (!reloading)
					{
						ReloadRenderTextures();
					}
					return;
				}
				if (Time.frameCount != frameNumber)
				{
					if (globalParticlesThisFrame == num || ticksThisFrame >= 25000)
					{
						countryParticleBias *= 0.5f;
					}
					else if (globalParticlesThisFrame < num)
					{
						countryParticleBias = Mathf.Min(countryParticleBias * 1.5f, 1f);
					}
					globalParticlesThisFrame = 0;
					frameNumber = Time.frameCount;
					ticksThisFrame = 0L;
				}
				queueCount += Time.deltaTime * (float)particleQueue.Count * (float)CGameManager.game.ActualSpeed;
				queueCount += Time.deltaTime * (float)deadParticleQueue.Count * (float)CGameManager.game.ActualSpeed;
				int num2 = Mathf.Min(Mathf.FloorToInt(queueCount), Mathf.Max(1, Mathf.FloorToInt(100f * countryParticleBias)), num - globalParticlesThisFrame);
				queueCount -= num2;
				long num3 = 0L;
				long ticks = DateTime.Now.Ticks;
				int num4 = 0;
				for (int i = 0; i < num2; i++)
				{
					if (particleQueue.Count <= 0)
					{
						break;
					}
					num4++;
					ParticleInfo particleInfo = particleQueue[0];
					particleQueue.RemoveAt(0);
					CreateParticle(particleInfo.pos, particleInfo.col, particleInfo.diseaseID);
					particleInfo.Recycle();
					globalParticlesThisFrame++;
					num3 = DateTime.Now.Ticks - ticks;
					if (ticksThisFrame + num3 >= 25000)
					{
						break;
					}
				}
				if (useDeadOverlay)
				{
					for (int j = num4; j < num2; j++)
					{
						if (deadParticleQueue.Count <= 0)
						{
							break;
						}
						ParticleInfo particleInfo2 = deadParticleQueue[0];
						deadParticleQueue.RemoveAt(0);
						CreateParticle(particleInfo2.pos, particleInfo2.col, particleInfo2.diseaseID, deadParticle: true);
						particleInfo2.Recycle();
						globalParticlesThisFrame++;
						num3 = DateTime.Now.Ticks - ticks;
						if (ticksThisFrame + num3 >= 25000)
						{
							break;
						}
					}
				}
				ticksThisFrame += num3;
			}
			else
			{
				queueCount = 0f;
			}
		}
		if (bloomOverlay != null || mpStateOverlay != null)
		{
			float num5 = Time.deltaTime * (float)CGameManager.game.ActualSpeed * bloomSpeed;
			bloomTime += num5;
			if (num5 > 0f && bloomOverlay != null)
			{
				bloomOverlay.GetComponent<Renderer>().material.SetFloat("_BloomTime", bloomTime);
			}
		}
		if (!CGameManager.IsMultiplayerGame)
		{
			return;
		}
		if (targetMPOverlayState != lastMPOverlayState)
		{
			overlayFade -= Time.deltaTime * mpOverlayFadeOutSpeed;
			if (overlayFade <= 0f)
			{
				overlayFade = 0f;
				mpStateOverlay.SetActive(value: false);
				lastMPOverlayState = targetMPOverlayState;
			}
			else
			{
				Color color = lastMPOverlayColor;
				color.a *= overlayFade;
				mpStateOverlay.GetComponent<Renderer>().material.color = color;
			}
		}
		else if (targetMPOverlayState == MPOverlayState.None)
		{
			mpStateOverlay.SetActive(value: false);
		}
		else if (overlayFade < 1f)
		{
			overlayFade += Time.deltaTime * mpOverlayFadeInSpeed;
			if (overlayFade > 1f)
			{
				overlayFade = 1f;
			}
			Color color2 = targetMPOverlayColor;
			lastMPOverlayColor = targetMPOverlayColor;
			color2.a *= overlayFade;
			mpStateOverlay.SetActive(value: true);
			mpStateOverlay.GetComponent<Renderer>().material.color = color2;
			mpStateOverlay.transform.localPosition = targetMPOverlayPosition;
			if (targetMPOverlayState == MPOverlayState.Theirs)
			{
				overlays[CGameManager.localPlayerInfo.disease.id].transform.localPosition = new Vector3(0f, 0.025f, 0f);
			}
			else
			{
				overlays[CGameManager.localPlayerInfo.disease.id].transform.localPosition = new Vector3(0f, 0.01f, 0f);
			}
		}
	}

	private void CreateParticle(Vector3 pos, Color col, int diseaseID, bool deadParticle = false)
	{
		GameObject gameObject = overlays[diseaseID];
		if (deadParticle)
		{
			gameObject = deadOverlay;
		}
		Texture2D texture = particleTexture;
		int num = particleWidth;
		float num2 = particleScale;
		if (deadParticle)
		{
			texture = deadParticleTexture;
			num = deadParticleWidth;
			num2 = deadParticleScale;
		}
		Vector3 vector = pos - gameObject.transform.position + boundsOffset;
		vector *= textureScale;
		float num3 = Mathf.Lerp(minSize, maxSize, UnityEngine.Random.value);
		int num4 = Mathf.Max(1, Mathf.FloorToInt(num2 / num3));
		int num5 = num / num4;
		if (num5 > textureSize / 2)
		{
			num5 = textureSize / 2;
		}
		int num6 = Mathf.FloorToInt(vector.x) - num5 / 2;
		int num7 = Mathf.FloorToInt(vector.y) - num5 / 2;
		num7 = textureSize - num7 - num5;
		if (num6 < 0)
		{
			num6 = 0;
		}
		if (num6 >= textureSize - num5 - 1)
		{
			num6 = textureSize - num5 - 1;
		}
		if (num7 < 0)
		{
			num7 = 0;
		}
		if (num7 >= textureSize - num5 - 1)
		{
			num7 = textureSize - num5 - 1;
		}
		RenderTexture active = renderTextures[diseaseID];
		if (deadParticle)
		{
			active = deadRenderTexture;
		}
		RenderTexture.active = active;
		GL.PushMatrix();
		GL.LoadPixelMatrix(0f, textureSize, textureSize, 0f);
		col.a *= 0.5f;
		Graphics.DrawTexture(new Rect(num6, num7, num5, num5), texture, new Rect(0f, 0f, 1f, 1f), 0, 0, 0, 0, col);
		GL.PopMatrix();
		RenderTexture.active = null;
	}

	public byte[][] SerializeInfectionTexture()
	{
		infectionTex = new Texture2D(textureSize, textureSize, TextureFormat.ARGB32, mipmap: false, linear: false);
		byte[][] array = new byte[renderTextures.Length][];
		for (int i = 0; i < renderTextures.Length; i++)
		{
			RenderTexture renderTexture2 = (RenderTexture.active = renderTextures[i]);
			infectionTex.ReadPixels(new Rect(0f, 0f, renderTexture2.width, renderTexture2.height), 0, 0);
			infectionTex.Apply();
			RenderTexture.active = null;
			array[i] = infectionTex.EncodeToPNG();
		}
		UnityEngine.Object.Destroy(infectionTex);
		infectionTex = null;
		return array;
	}

	public void UnserializeInfectionTexture(byte[][] textures)
	{
		if (baseInfectionTextures == null || baseInfectionTextures.Length != textures.Length)
		{
			baseInfectionTextures = new Texture2D[textures.Length];
		}
		infectionTex = new Texture2D(1, 1);
		for (int i = 0; i < textures.Length; i++)
		{
			if (textures[i] != null)
			{
				infectionTex.LoadImage(textures[i]);
				baseInfectionTextures[i] = infectionTex;
				if (renderTextures != null && renderTextures.Length > i)
				{
					Graphics.Blit(baseInfectionTextures[i], renderTextures[i]);
				}
			}
		}
		UnityEngine.Object.Destroy(infectionTex);
		infectionTex = null;
	}

	public void OnApplicationFocus(bool showing)
	{
		if (Application.isPlaying)
		{
			if (!showing)
			{
				BufferRenderTextures();
			}
			else
			{
				ReloadRenderTextures();
			}
		}
	}

	public void BufferRenderTextures(bool force = false)
	{
		if (renderTextures == null || renderTextures.Length <= 0)
		{
			return;
		}
		reloading = false;
		StopCoroutine("DoReloadRenderTextures");
		if (buffers == null || buffers.Length != renderTextures.Length)
		{
			buffers = new Texture2D[renderTextures.Length];
		}
		if (bufferedRTs == null || bufferedRTs.Length != renderTextures.Length)
		{
			bufferedRTs = new bool[renderTextures.Length];
		}
		RenderTexture active = RenderTexture.active;
		for (int i = 0; i < renderTextures.Length; i++)
		{
			RenderTexture renderTexture = renderTextures[i];
			if (!renderTexture.IsCreated() || (!force && bufferedRTs[i]))
			{
				continue;
			}
			RenderTexture.active = renderTexture;
			tempBuffer = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.ARGB32, mipmap: false, linear: false);
			tempBuffer.anisoLevel = 0;
			tempBuffer.filterMode = FilterMode.Point;
			tempBuffer.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0, recalculateMipMaps: false);
			tempBuffer.Apply();
			if (!force)
			{
				Color pixel = tempBuffer.GetPixel(0, 0);
				if (pixel.r == pixel.g && pixel.r == pixel.b && pixel.r == pixel.a && pixel.a > 0f)
				{
					RenderTexture.active = null;
					continue;
				}
			}
			if (buffers[i] != null)
			{
				UnityEngine.Object.Destroy(buffers[i]);
			}
			buffers[i] = tempBuffer;
			RenderTexture.active = null;
			if (!force)
			{
				overlays[i].GetComponent<Renderer>().material.mainTexture = buffers[i];
				bufferedRTs[i] = true;
			}
		}
		if (useDeadOverlay && deadRenderTexture != null && deadRenderTexture.IsCreated() && (force || !deadBufferActive))
		{
			bool flag = true;
			RenderTexture.active = deadRenderTexture;
			tempBuffer = new Texture2D(deadRenderTexture.width, deadRenderTexture.height, TextureFormat.ARGB32, mipmap: false, linear: false);
			tempBuffer.anisoLevel = 0;
			tempBuffer.filterMode = FilterMode.Point;
			tempBuffer.ReadPixels(new Rect(0f, 0f, deadRenderTexture.width, deadRenderTexture.height), 0, 0, recalculateMipMaps: false);
			tempBuffer.Apply();
			if (!force)
			{
				Color pixel2 = tempBuffer.GetPixel(0, 0);
				if (pixel2.r == pixel2.g && pixel2.r == pixel2.b && pixel2.r == pixel2.a && pixel2.a > 0f)
				{
					RenderTexture.active = null;
					flag = false;
				}
			}
			if (flag)
			{
				if (deadBuffer != null)
				{
					UnityEngine.Object.Destroy(deadBuffer);
				}
				deadBuffer = tempBuffer;
				RenderTexture.active = null;
				if (!force)
				{
					deadOverlay.GetComponent<Renderer>().material.mainTexture = deadBuffer;
					deadBufferActive = true;
				}
			}
		}
		if (active != null && active.IsCreated())
		{
			RenderTexture.active = active;
		}
	}

	public void ReloadRenderTextures()
	{
		reloading = true;
		StartCoroutine("DoReloadRenderTextures");
	}

	private IEnumerator DoReloadRenderTextures()
	{
		yield return new WaitForEndOfFrame();
		if (!reloading)
		{
			yield break;
		}
		if (renderTextures != null && renderTextures.Length > 0)
		{
			for (int j = 0; j < renderTextures.Length; j++)
			{
				if (!renderTextures[j].IsCreated())
				{
					renderTextures[j].Create();
					if (buffers != null && buffers.Length > j && buffers[j] != null)
					{
						Graphics.Blit(buffers[j], renderTextures[j]);
					}
					else
					{
						Graphics.Blit(clearTexture, renderTextures[j]);
					}
				}
				overlays[j].GetComponent<Renderer>().material.mainTexture = renderTextures[j];
			}
		}
		if (deadRenderTexture != null)
		{
			if (!deadRenderTexture.IsCreated())
			{
				deadRenderTexture.Create();
				if (deadBuffer != null)
				{
					Graphics.Blit(deadBuffer, deadRenderTexture);
				}
				else
				{
					Graphics.Blit(clearTexture, deadRenderTexture);
				}
			}
			deadOverlay.GetComponent<Renderer>().material.mainTexture = deadRenderTexture;
		}
		yield return new WaitForSeconds(1f);
		if (!reloading)
		{
			yield break;
		}
		if (bufferedRTs != null)
		{
			for (int i = 0; i < bufferedRTs.Length; i++)
			{
				bufferedRTs[i] = false;
			}
		}
		deadBufferActive = false;
	}

	private void OnDestroy()
	{
		if (!Application.isPlaying || renderTextures == null)
		{
			return;
		}
		for (int i = 0; i < renderTextures.Length; i++)
		{
			if (renderTextures[i] != null)
			{
				renderTextures[i].Release();
			}
		}
	}
}
[ExecuteInEditMode]
