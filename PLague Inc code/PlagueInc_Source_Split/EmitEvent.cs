// Extracted from Monolith
	public class EmitEvent
	{
		public float time;

		public int amount;
	}

	public ParticleSystem mainSystem;

	private float baseSpeed;

	public ParticleSystem smokeSystem;

	private float baseSmokeSpeed;

	private float timer;

	private float duration = 5f;

	private int totalEmit;

	public EmitEvent[] smokeEmit;

	public EmitEvent[] mainEmit;

	private int mainEmitCounter;

	private int smokeEmitCounter;

	private float emitRateModifier = 1f;

	private void Awake()
	{
		if ((bool)smokeSystem)
		{
			baseSmokeSpeed = smokeSystem.playbackSpeed;
		}
		baseSpeed = mainSystem.playbackSpeed;
		base.gameObject.SetActive(value: false);
		for (int i = 0; i < mainEmit.Length; i++)
		{
			totalEmit += mainEmit[i].amount;
		}
	}

	private void Update()
	{
		if (!CGameManager.game)
		{
			return;
		}
		timer += CGameManager.game.DeltaGameTime;
		if (mainEmitCounter < mainEmit.Length && timer >= mainEmit[mainEmitCounter].time)
		{
			float f = (float)mainEmit[mainEmitCounter].amount * emitRateModifier;
			if (mainEmitCounter == 0)
			{
				mainSystem.Emit(Mathf.CeilToInt(f));
			}
			else
			{
				mainSystem.Emit(Mathf.FloorToInt(f));
			}
			mainEmitCounter++;
		}
		if ((bool)smokeSystem && smokeEmitCounter < smokeEmit.Length && timer >= smokeEmit[smokeEmitCounter].time)
		{
			float f2 = (float)smokeEmit[smokeEmitCounter].amount * emitRateModifier;
			if (smokeEmitCounter == 0)
			{
				smokeSystem.Emit(Mathf.CeilToInt(f2));
			}
			else
			{
				smokeSystem.Emit(Mathf.FloorToInt(f2));
			}
			smokeEmitCounter++;
		}
		if (timer > duration)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		mainSystem.playbackSpeed = baseSpeed * (float)((!(CGameManager.game != null)) ? 1 : CGameManager.game.ActualSpeed);
		if ((bool)smokeSystem)
		{
			smokeSystem.playbackSpeed = baseSmokeSpeed * (float)((!(CGameManager.game != null)) ? 1 : CGameManager.game.ActualSpeed);
		}
	}

	public void StartEffect(long amount, float area)
	{
		timer = 0f;
		base.gameObject.SetActive(value: true);
		int num = (int)Mathf.Clamp(Mathf.Log10(amount) / 5f, 1f, 20f);
		mainSystem.Emit(num);
		emitRateModifier = Mathf.Log10(amount - num) / 5f * area / 5000f;
		if (emitRateModifier * (float)totalEmit > (float)amount || emitRateModifier < 0.001f)
		{
			emitRateModifier = (float)amount * 1f / (float)totalEmit;
		}
		mainEmitCounter = 0;
		smokeEmitCounter = 0;
		float startLifetime = 1.5f * (float)CGameManager.game.ActualSpeed;
		GetComponent<ParticleSystem>().startLifetime = startLifetime;
		if ((bool)smokeSystem)
		{
			smokeSystem.startLifetime = startLifetime;
		}
	}
}
