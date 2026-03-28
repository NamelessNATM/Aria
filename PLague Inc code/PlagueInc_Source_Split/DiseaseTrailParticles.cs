// Extracted from Monolith
public class DiseaseTrailParticles : MonoBehaviour
{
	public static DiseaseTrailParticles instance;

	public Texture2D clearTexture;

	public int textureSize = 2048;

	public float worldSize = 50f;

	private float textureScale = 1f;

	private GameObject[] overlays;

	private RenderTexture[] renderTextures;

	public GameObject squareOverlayPrefab;

	public float minSize = 0.1f;

	public float maxSize = 0.25f;

	private Texture2D[] loadBuffers;

	private Texture2D[] buffers;

	private bool[] bufferedRTs;

	private int particleWidth;

	private float particleScale;

	public Texture2D particleTexture;

	public MPVehicleDiseaseTrail airDiseaseTrailPrefab;

	public IDictionary<int, MPVehicleDiseaseTrail> airDiseaseTrails = new Dictionary<int, MPVehicleDiseaseTrail>();

	public IDictionary<int, bool> routeDiseaseIndicators = new Dictionary<int, bool>();

	private Texture2D infectionTex;

	private Texture2D tempBuffer;

	private bool reloading;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (overlays == null)
		{
			return;
		}
		for (int i = 0; i < overlays.Length; i++)
		{
			if (!(overlays[i] != null))
			{
				continue;
			}
			if (renderTextures != null && renderTextures.Length > i && renderTextures[i] != null && renderTextures[i].IsCreated())
			{
				if (!overlays[i].activeSelf)
				{
					UnityEngine.Debug.LogWarning("OVERLAY " + i + " VALID AGAIN - enabling");
					overlays[i].SetActive(value: true);
				}
			}
			else if (overlays[i].activeSelf)
			{
				UnityEngine.Debug.LogWarning("OVERLAY " + i + " INVALID - disabling");
				overlays[i].SetActive(value: false);
			}
		}
	}

	public void SetDiseaseTransferRoute(int diseaseID, Country source, Country destination, Vehicle.EVehicleType type)
	{
		if (CGameManager.game.CanSeeDots(destination))
		{
			bool flag = false;
			int key = diseaseID * 100 * 100 * 2 + source.countryNumber * 100 * 2 + destination.countryNumber * 2 + ((type == Vehicle.EVehicleType.Airplane) ? 1 : 0);
			if (airDiseaseTrails.ContainsKey(key))
			{
				flag = true;
			}
			routeDiseaseIndicators[key] = true;
			key = diseaseID * 100 * 100 * 2 + destination.countryNumber * 100 * 2 + source.countryNumber * 2 + ((type == Vehicle.EVehicleType.Airplane) ? 1 : 0);
			routeDiseaseIndicators[key] = true;
			if (airDiseaseTrails.ContainsKey(key))
			{
				flag = true;
			}
			if (!flag && type == Vehicle.EVehicleType.Airplane && CGameManager.IsMultiplayerGame && diseaseID != CGameManager.localPlayerInfo.disease.id)
			{
				airDiseaseTrails[key] = UnityEngine.Object.Instantiate(airDiseaseTrailPrefab);
				airDiseaseTrails[key].name = source.id + "-" + destination.id + "-plane";
				airDiseaseTrails[key].SetupStraightLine(source, destination, type);
				airDiseaseTrails[key].transform.parent = base.transform;
			}
		}
	}

	public bool HasDiseaseOnRoute(int diseaseID, Country source, Country destination, Vehicle.EVehicleType type)
	{
		if (destination == null || source == null)
		{
			return false;
		}
		int key = diseaseID * 100 * 100 * 2 + source.countryNumber * 100 * 2 + destination.countryNumber * 2 + ((type == Vehicle.EVehicleType.Airplane) ? 1 : 0);
		return routeDiseaseIndicators.ContainsKey(key);
	}

	public void Cleanup()
	{
		if (overlays != null)
		{
			for (int i = 0; i < overlays.Length; i++)
			{
				UnityEngine.Object.Destroy(overlays[i]);
			}
			overlays = null;
		}
		if (renderTextures != null)
		{
			for (int j = 0; j < renderTextures.Length; j++)
			{
				if ((bool)renderTextures[j])
				{
					renderTextures[j].Release();
				}
			}
			renderTextures = null;
		}
		if (buffers != null)
		{
			for (int k = 0; k < buffers.Length; k++)
			{
				if (buffers[k] != null)
				{
					UnityEngine.Object.Destroy(buffers[k]);
				}
			}
			buffers = null;
		}
		routeDiseaseIndicators.Clear();
	}

	public void Initialise()
	{
		UnityEngine.Debug.Log("TRAIL PARTICLES INITIALISE");
		int num = CGameManager.game.NumberOfPlayers;
		if (CGameManager.IsMultiplayerGame && num < 2)
		{
			num = 2;
		}
		Cleanup();
		overlays = new GameObject[num];
		renderTextures = new RenderTexture[overlays.Length];
		textureScale = (float)textureSize / worldSize;
		for (int i = 0; i < overlays.Length; i++)
		{
			if (overlays[i] == null)
			{
				Vector3 position = new Vector3(0f, 0f, -0.01f);
				overlays[i] = UnityEngine.Object.Instantiate(squareOverlayPrefab, position, Quaternion.identity) as GameObject;
				overlays[i].name = "Disease Trail Overlay " + i;
				overlays[i].transform.localScale = worldSize * Vector3.one;
			}
			RenderTexture renderTexture = renderTextures[i];
			if (renderTexture == null || !renderTexture.IsCreated())
			{
				renderTexture = (renderTextures[i] = new RenderTexture(textureSize, textureSize, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB));
				renderTexture.Create();
			}
			overlays[i].GetComponent<Renderer>().material.mainTexture = renderTexture;
			if (loadBuffers != null && loadBuffers.Length > 0 && loadBuffers[i] != null)
			{
				Graphics.Blit(loadBuffers[i], renderTexture);
			}
			else
			{
				Graphics.Blit(clearTexture, renderTexture);
			}
		}
		loadBuffers = null;
		particleWidth = particleTexture.width;
		particleScale = (float)particleWidth / textureScale;
	}

	public void UpdateVisibility()
	{
		for (int i = 0; i < CGameManager.game.NumberOfPlayers; i++)
		{
			if (overlays[i] != null)
			{
				bool flag = true;
				if (i == CGameManager.localPlayerInfo.disease.id)
				{
					flag = true;
				}
				overlays[i].GetComponent<Renderer>().enabled = flag;
			}
		}
	}

	public void AddParticle(Vector3 pos, Color c, int diseaseID)
	{
		CreateParticle(pos, c, diseaseID);
	}

	private void CreateParticle(Vector3 pos, Color col, int diseaseID)
	{
		col.a = 1f;
		GameObject gameObject = overlays[diseaseID];
		Vector3 vector = pos - gameObject.transform.position;
		vector *= textureScale;
		vector.x += textureSize / 2;
		vector.y += textureSize / 2;
		float num = Mathf.Lerp(minSize, maxSize, UnityEngine.Random.value);
		int num2 = Mathf.Max(1, Mathf.FloorToInt(particleScale / num));
		int num3 = particleWidth / num2;
		if (num3 > textureSize / 2)
		{
			num3 = textureSize / 2;
		}
		int num4 = Mathf.FloorToInt(vector.x) - num3 / 2;
		int num5 = Mathf.FloorToInt(vector.y) - num3 / 2;
		num5 = textureSize - num5 - num3;
		if (num4 < 0)
		{
			num4 = 0;
		}
		if (num4 >= textureSize - num3 - 1)
		{
			num4 = textureSize - num3 - 1;
		}
		if (num5 < 0)
		{
			num5 = 0;
		}
		if (num5 >= textureSize - num3 - 1)
		{
			num5 = textureSize - num3 - 1;
		}
		RenderTexture renderTexture2 = (RenderTexture.active = renderTextures[diseaseID]);
		GL.PushMatrix();
		GL.LoadPixelMatrix(0f, textureSize, textureSize, 0f);
		col.a *= 0.5f;
		Graphics.DrawTexture(new Rect(num4, num5, num3, num3), particleTexture, new Rect(0f, 0f, 1f, 1f), 0, 0, 0, 0, col);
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
		if (renderTextures == null || renderTextures.Length < textures.Length)
		{
			loadBuffers = new Texture2D[textures.Length];
		}
		infectionTex = new Texture2D(1, 1);
		for (int i = 0; i < textures.Length; i++)
		{
			if (textures[i] != null)
			{
				infectionTex.LoadImage(textures[i]);
				if (renderTextures != null && renderTextures.Length > i)
				{
					Graphics.Blit(infectionTex, renderTextures[i]);
				}
				else
				{
					loadBuffers[i] = infectionTex;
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
		if (bufferedRTs == null)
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
		if (!reloading || renderTextures == null || renderTextures.Length <= 0)
		{
			yield break;
		}
		for (int j = 0; j < renderTextures.Length; j++)
		{
			if (!renderTextures[j].IsCreated())
			{
				renderTextures[j].Create();
				if (buffers.Length > j && buffers[j] != null)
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
		yield return new WaitForSeconds(1f);
		if (renderTextures != null && reloading)
		{
			for (int i = 0; i < renderTextures.Length; i++)
			{
				bufferedRTs[i] = false;
			}
		}
	}
}
