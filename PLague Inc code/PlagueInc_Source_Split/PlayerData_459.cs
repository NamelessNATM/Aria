// Extracted from Monolith
	public class PlayerData
	{
		public Disease disease;

		public string name = string.Empty;

		public long dead;

		public long deadTotal;

		public long healthy;

		public long controlInfected;

		public long uncontrolInfected;

		public long totalInfected;

		public PlayerData(Disease disease)
		{
			this.disease = disease;
			name = disease.name;
			dead = 0L;
			deadTotal = 0L;
			healthy = 0L;
			controlInfected = 0L;
			uncontrolInfected = 0L;
			totalInfected = 0L;
		}

		public bool Update(PlayerDataContext context)
		{
			CountryView selectedCountryView = CInterfaceManager.instance.SelectedCountryView;
			if (disease == null)
			{
				return false;
			}
			if (CInterfaceManager.instance.SelectedCountryView != null && context != PlayerDataContext.World)
			{
				Country country = selectedCountryView.GetCountry();
				LocalDisease localDisease = country.localDiseases.Find((LocalDisease x) => x.disease == disease);
				if (localDisease == null)
				{
					return false;
				}
				dead = localDisease.killedPopulation;
				deadTotal = country.totalDead;
				healthy = country.totalHealthy;
				controlInfected = localDisease.controlledInfected;
				uncontrolInfected = localDisease.uncontrolledInfected;
				totalInfected = localDisease.infectedPopulation;
			}
			else
			{
				dead = disease.GetCurrentTotalKilled();
				deadTotal = World.instance.GetTotalDead();
				healthy = World.instance.GetTotalHealthy();
				controlInfected = disease.GetCurrentTotalControlledInfected();
				uncontrolInfected = disease.GetCurrentTotalUncontrolledInfected();
				totalInfected = disease.GetCurrentTotalInfected();
			}
			return true;
		}
	}

	private static IDictionary<Disease, PlayerData> mpPlayerData;

	private static long total;

	private static long healthy;

	private static long deadTotal;

	private static PlayerDataContext lastContext;

	private static float lastUpdated;

	public static void Clear()
	{
		if (mpPlayerData != null)
		{
			mpPlayerData.Clear();
		}
	}

	public static PlayerData GetPlayerData(Disease disease, PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return (mpPlayerData == null || !mpPlayerData.ContainsKey(disease)) ? null : mpPlayerData[disease];
	}

	public static float GetTotal(PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return total;
	}

	public static float GetHealthy(PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return healthy;
	}

	public static float GetHealthyPercentage(PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return Mathf.Clamp((float)healthy / (float)total * 100f, 0f, 100f);
	}

	public static float GetDeadTotal(PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return deadTotal;
	}

	public static float GetDeadTotalPercentage(PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return Mathf.Clamp((float)deadTotal / (float)total * 100f, 0f, 100f);
	}

	public static string GetPlayerDiseaseName(Disease disease, PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return (mpPlayerData == null || !mpPlayerData.ContainsKey(disease)) ? string.Empty : mpPlayerData[disease].name;
	}

	public static float GetPlayerTotalInfectedPercentage(Disease disease, PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return (mpPlayerData == null || !mpPlayerData.ContainsKey(disease)) ? 0f : Mathf.Clamp((float)mpPlayerData[disease].totalInfected / (float)total * 100f, 0f, 100f);
	}

	public static float GetPlayerCurePercentage(Disease disease, PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return Mathf.Clamp01(disease.cureCompletePercent) * 100f;
	}

	public static long GetPlayerSingleInfected(Disease disease, PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		long num = 0L;
		long num2 = 0L;
		if (mpPlayerData != null)
		{
			foreach (KeyValuePair<Disease, PlayerData> mpPlayerDatum in mpPlayerData)
			{
				if (mpPlayerDatum.Key == disease)
				{
					num2 = mpPlayerDatum.Value.controlInfected;
				}
				else
				{
					num += mpPlayerDatum.Value.uncontrolInfected;
				}
			}
		}
		return num2 - num;
	}

	public static float GetPlayerSingleInfectedPercentage(Disease disease, PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return Mathf.Clamp((float)GetPlayerSingleInfected(disease, context) / (float)total * 100f, 0f, 100f);
	}

	public static float GetPlayerDead(Disease disease, PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return (mpPlayerData == null || !mpPlayerData.ContainsKey(disease)) ? 0 : mpPlayerData[disease].dead;
	}

	public static float GetPlayerDeadPercentage(Disease disease, PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return Mathf.Clamp(GetPlayerDead(disease, context) / (float)total * 100f, 0f, 100f);
	}

	public static long GetPlayerTotalInfected(Disease disease, PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return (mpPlayerData == null || !mpPlayerData.ContainsKey(disease)) ? 0 : mpPlayerData[disease].totalInfected;
	}

	public static long GetJointInfected(PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		long num = 0L;
		if (mpPlayerData != null)
		{
			foreach (KeyValuePair<Disease, PlayerData> mpPlayerDatum in mpPlayerData)
			{
				num += mpPlayerDatum.Value.uncontrolInfected;
			}
			return num;
		}
		return num;
	}

	public static float GetJointInfectedPercentage(PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return Mathf.Clamp((float)GetJointInfected(context) / (float)total * 100f, 0f, 100f);
	}

	private static void Initialse()
	{
		mpPlayerData = new Dictionary<Disease, PlayerData>();
		foreach (Disease disease in World.instance.diseases)
		{
			mpPlayerData[disease] = new PlayerData(disease);
		}
	}

	private static void Update(PlayerDataContext context)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (World.instance == null || CInterfaceManager.instance == null || (realtimeSinceStartup - lastUpdated < 0.02f && context == lastContext))
		{
			return;
		}
		lastContext = context;
		lastUpdated = realtimeSinceStartup;
		total = 0L;
		healthy = 0L;
		deadTotal = 0L;
		if (mpPlayerData == null || mpPlayerData.Count != World.instance.diseases.Count)
		{
			Initialse();
		}
		int num = 0;
		foreach (KeyValuePair<Disease, PlayerData> mpPlayerDatum in mpPlayerData)
		{
			PlayerData value = mpPlayerDatum.Value;
			if (value == null)
			{
				mpPlayerData = null;
				Update(context);
				return;
			}
			if (!value.Update(context))
			{
				mpPlayerData = null;
				Update(context);
				return;
			}
			if (num == 0)
			{
				healthy = mpPlayerDatum.Value.healthy;
				deadTotal = mpPlayerDatum.Value.deadTotal;
			}
			total += mpPlayerDatum.Value.dead + mpPlayerDatum.Value.controlInfected;
			num++;
		}
		total += healthy;
	}
}
