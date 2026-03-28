// Extracted from Monolith
	public class DiseaseColourDefinition
	{
		public Disease.EDiseaseType diseaseType;

		public Texture2D healthyTexture;

		public Texture2D deadTexture;

		public Texture2D infectedTexture;
	}

	public static CountryStateCamera instance;

	public CountryImageDefinition[] countryImageDefinitions;

	public CountryImageDefinition defaultImageDefinition;

	public DiseaseColourDefinition[] diseaseColourDefinitions;

	public DiseaseColourDefinition defaultDiseaseDefinition;

	private IDictionary<string, CountryImageDefinition> mpLookup = new Dictionary<string, CountryImageDefinition>();

	private IDictionary<Disease.EDiseaseType, DiseaseColourDefinition> mpDiseaseLookup = new Dictionary<Disease.EDiseaseType, DiseaseColourDefinition>();

	private AmplifyColorEffect amplifyEffect;

	public string[] animations;

	public float[] fadeLevels;

	public Texture[] maskTexture;

	public float[] fadeAnimationAmount;

	public float fadeAnimationSpeed = 0.2f;

	public Renderer baseImage;

	public Renderer glassImage;

	public Renderer noiseImage;

	public Renderer scanImage;

	public Texture[] glassTextures;

	public Texture[] glassBumpMaps;

	private float minLevel;

	private float maxLevel;

	private float currentLevel;

	private int direction = 1;

	private Transform baseImageParent;

	[Header("Camera Controls")]
	public Vector2 hudScreenScale = Vector2.one;

	public Vector2 hudScreenOffset;

	public Vector2 countryScreenScale = Vector2.one;

	public Vector2 countryScreenOffset;

	public Vector3 animationSpeed;

	public Vector3 animationAmount;

	public bool animateImage { get; set; }

	public bool countryScreenIsActive { get; set; }

	public Vector2 currentHudScreenScale { get; set; }

	public Vector2 currentHudScreenOffset { get; set; }

	public Vector2 currentCountryScreenScale { get; set; }

	public Vector2 currentCountryScreenOffset { get; set; }

	public Vector3 currentAnimationSpeed { get; set; }

	public Vector3 currentAnimationAmount { get; set; }

	private void Awake()
	{
		if (Application.isPlaying)
		{
			instance = this;
			for (int i = 0; i < countryImageDefinitions.Length; i++)
			{
				mpLookup[countryImageDefinitions[i].countryID] = countryImageDefinitions[i];
			}
			for (int j = 0; j < diseaseColourDefinitions.Length; j++)
			{
				mpDiseaseLookup[diseaseColourDefinitions[j].diseaseType] = diseaseColourDefinitions[j];
			}
			amplifyEffect = GetComponent<AmplifyColorEffect>();
			UpdateCountryState(null);
			if (baseImage != null && baseImage.transform.parent != null)
			{
				baseImageParent = baseImage.transform.parent;
			}
		}
	}

	private void Update()
	{
		if (minLevel != maxLevel)
		{
			currentLevel += (float)direction * Time.deltaTime * fadeAnimationSpeed;
			if (currentLevel > maxLevel)
			{
				direction = -1;
				currentLevel = maxLevel;
			}
			if (currentLevel < minLevel)
			{
				currentLevel = minLevel;
				direction = 1;
			}
			amplifyEffect.BlendAmount = currentLevel;
		}
		if (animateImage && baseImageParent != null)
		{
			float x = currentCountryScreenOffset.x + Mathf.Sin(Time.time * currentAnimationSpeed.x) * currentAnimationAmount.x * 0.5f;
			float y = currentCountryScreenOffset.y + Mathf.Cos(Time.time * currentAnimationSpeed.y) * currentAnimationAmount.y * 0.5f;
			float num = Mathf.Sin(Time.time * currentAnimationSpeed.z) * currentAnimationAmount.z * 0.5f + currentAnimationAmount.z;
			Vector3 vector = new Vector3(currentCountryScreenScale.x, currentCountryScreenScale.y, 1f);
			baseImageParent.localScale = vector + new Vector3(num, num, 0f);
			baseImageParent.localPosition = new Vector2(x, y);
		}
	}

	public void UpdateCountryState(Country c)
	{
		int value = ((c != null) ? CountryView.GetCountryState(c) : 0);
		CountryImageDefinition countryImageDefinition = defaultImageDefinition;
		if (c != null && mpLookup.ContainsKey(c.id))
		{
			countryImageDefinition = mpLookup[c.id];
		}
		DiseaseColourDefinition diseaseColourDefinition = defaultDiseaseDefinition;
		if ((bool)CInterfaceManager.instance && CInterfaceManager.instance.localPlayerDisease != null && mpDiseaseLookup.ContainsKey(CInterfaceManager.instance.localPlayerDisease.diseaseType))
		{
			diseaseColourDefinition = mpDiseaseLookup[CInterfaceManager.instance.localPlayerDisease.diseaseType];
		}
		value = Mathf.Clamp(value, 0, countryImageDefinition.textures.Length - 1);
		baseImage.material.mainTexture = countryImageDefinition.textures[value];
		if (countryImageDefinition.useDefaultControls)
		{
			currentHudScreenScale = hudScreenScale;
			currentHudScreenOffset = hudScreenOffset;
			currentCountryScreenScale = countryScreenScale;
			currentCountryScreenOffset = countryScreenOffset;
			currentAnimationSpeed = animationSpeed;
			currentAnimationAmount = animationAmount;
		}
		else
		{
			currentHudScreenScale = countryImageDefinition.hudScreenScale;
			currentHudScreenOffset = countryImageDefinition.hudScreenOffset;
			currentCountryScreenScale = countryImageDefinition.countryScreenScale;
			currentCountryScreenOffset = countryImageDefinition.countryScreenOffset;
			currentAnimationSpeed = countryImageDefinition.animationSpeed;
			currentAnimationAmount = countryImageDefinition.animationAmount;
		}
		minLevel = fadeLevels[value];
		maxLevel = fadeLevels[value] + fadeAnimationAmount[value];
		if (maxLevel < minLevel)
		{
			minLevel = maxLevel;
			maxLevel = fadeLevels[value];
		}
		currentLevel = Mathf.Clamp(currentLevel, minLevel, maxLevel);
		amplifyEffect.BlendAmount = currentLevel;
		if (value < 6)
		{
			amplifyEffect.LutTexture = diseaseColourDefinition.healthyTexture;
		}
		else
		{
			amplifyEffect.LutTexture = diseaseColourDefinition.deadTexture;
		}
		amplifyEffect.LutBlendTexture = diseaseColourDefinition.infectedTexture;
		if (glassTextures[value] == null)
		{
			glassImage.gameObject.SetActive(value: false);
			return;
		}
		glassImage.material.mainTexture = glassTextures[value];
		glassImage.material.SetTexture("_BumpMap", glassBumpMaps[value]);
		glassImage.gameObject.SetActive(value: true);
	}
}
