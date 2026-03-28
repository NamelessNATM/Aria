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

	private static IDictionary<Disease, PlayerData> coopPlayerData;

	private static long total;

	private static long healthy;

	private static long deadTotal;

	private static PlayerDataContext lastContext;

	private static float lastUpdated;

	public static PlayerData GetPlayerData(Disease disease, PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return (coopPlayerData == null || !coopPlayerData.ContainsKey(disease)) ? null : coopPlayerData[disease];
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
		return (coopPlayerData == null || !coopPlayerData.ContainsKey(disease)) ? string.Empty : coopPlayerData[disease].name;
	}

	public static float GetPlayerTotalInfectedPercentage(Disease disease, PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return (coopPlayerData == null || !coopPlayerData.ContainsKey(disease)) ? 0f : Mathf.Clamp((float)coopPlayerData[disease].totalInfected / (float)total * 100f, 0f, 100f);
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
		if (coopPlayerData != null)
		{
			foreach (KeyValuePair<Disease, PlayerData> coopPlayerDatum in coopPlayerData)
			{
				if (coopPlayerDatum.Key == disease)
				{
					num2 = coopPlayerDatum.Value.controlInfected;
				}
				else
				{
					num += coopPlayerDatum.Value.uncontrolInfected;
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
		return (coopPlayerData == null || !coopPlayerData.ContainsKey(disease)) ? 0 : coopPlayerData[disease].dead;
	}

	public static float GetPlayerDeadPercentage(Disease disease, PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return Mathf.Clamp(GetPlayerDead(disease, context) / (float)total * 100f, 0f, 100f);
	}

	public static long GetPlayerTotalInfected(Disease disease, PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		return (coopPlayerData == null || !coopPlayerData.ContainsKey(disease)) ? 0 : coopPlayerData[disease].totalInfected;
	}

	public static long GetJointInfected(PlayerDataContext context = PlayerDataContext.Auto)
	{
		Update(context);
		long num = 0L;
		if (coopPlayerData != null)
		{
			foreach (KeyValuePair<Disease, PlayerData> coopPlayerDatum in coopPlayerData)
			{
				num += coopPlayerDatum.Value.uncontrolInfected;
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
		coopPlayerData = new Dictionary<Disease, PlayerData>();
		foreach (Disease disease in World.instance.diseases)
		{
			coopPlayerData[disease] = new PlayerData(disease);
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
		if (coopPlayerData == null || coopPlayerData.Count != World.instance.diseases.Count)
		{
			Initialse();
		}
		int num = 0;
		foreach (KeyValuePair<Disease, PlayerData> coopPlayerDatum in coopPlayerData)
		{
			PlayerData value = coopPlayerDatum.Value;
			if (value == null)
			{
				coopPlayerData = null;
				Update(context);
				return;
			}
			if (!value.Update(context))
			{
				coopPlayerData = null;
				Update(context);
				return;
			}
			if (num == 0)
			{
				healthy = coopPlayerDatum.Value.healthy;
				deadTotal = coopPlayerDatum.Value.deadTotal;
			}
			total += coopPlayerDatum.Value.dead + coopPlayerDatum.Value.controlInfected;
			num++;
		}
		total += healthy;
	}
}
