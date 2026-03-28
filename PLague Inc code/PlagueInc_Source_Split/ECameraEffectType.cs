// Extracted from Monolith
	public enum ECameraEffectType
	{
		NONE,
		RED,
		BLUE,
		MAINMENU
	}

	public ECameraEffectType type;

	public float duration = 0.5f;

	public Bloom bloom;

	public Blur blur;

	public ColorCorrectionCurves curves;

	private float status;

	private bool on;

	private float maxPower;

	private float maxBlurSize;

	private float maxBlurIterations;

	private float bloomIntensity;

	private void Awake()
	{
		if ((bool)bloom)
		{
			bloom.enabled = false;
			bloomIntensity = bloom.bloomIntensity;
		}
		if ((bool)curves)
		{
			curves.enabled = false;
			maxPower = curves.power;
		}
		if ((bool)blur)
		{
			blur.enabled = false;
			maxBlurSize = blur.blurSize;
			maxBlurIterations = blur.blurIterations;
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
		UpdateState();
	}

	private void UpdateState(bool change = false)
	{
		if (on)
		{
			if (status < 1f)
			{
				if ((bool)bloom)
				{
					bloom.enabled = true;
				}
				if ((bool)blur)
				{
					blur.enabled = true;
				}
				if ((bool)curves)
				{
					curves.enabled = true;
				}
				change = true;
				if (duration > 0f)
				{
					status += Time.deltaTime / duration;
				}
				else
				{
					status = 1f;
				}
				if (status >= 1f)
				{
					status = 1f;
				}
			}
		}
		else if (status > 0f)
		{
			change = true;
			if (duration > 0f)
			{
				status -= Time.deltaTime / duration;
			}
			else
			{
				status = 0f;
			}
			if (status <= 0f)
			{
				status = 0f;
				if ((bool)bloom)
				{
					bloom.enabled = false;
				}
				if ((bool)blur)
				{
					blur.enabled = false;
				}
				if ((bool)curves)
				{
					curves.enabled = false;
				}
			}
		}
		if (change)
		{
			if ((bool)blur)
			{
				blur.blurSize = Mathf.Lerp(0f, maxBlurSize, status);
				blur.blurIterations = Mathf.RoundToInt(Mathf.Lerp(0f, maxBlurIterations, status));
			}
			if ((bool)bloom)
			{
				bloom.bloomIntensity = Mathf.Lerp(0f, bloomIntensity, status);
			}
			if ((bool)curves)
			{
				curves.power = status * maxPower;
			}
		}
	}

	public void SetActive(bool b)
	{
		on = b;
		if (duration == 0f)
		{
			UpdateState(change: true);
		}
	}
}
