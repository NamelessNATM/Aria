// Extracted from Monolith
	public enum EBonusIconType
	{
		DNA,
		CURE,
		INFECT,
		DEATH,
		NEURAX,
		COUNTRY_SELECT,
		COUNTRY_SELECT_P2_INTENTION,
		COUNTRY_SELECT_P2_SELECTED,
		NECROA,
		APE_COLONY,
		NEXUS_FOUND,
		NEXUS_DNA,
		DOUBLE_INFECTED_DNA,
		NUKE,
		CASTLE
	}

	private static int idCounter;

	public float showStart;

	public int id;

	public Vector3 position;

	public Vector3 spawnPosition;

	public Disease disease;

	public Country country;

	public EBonusIconType type;

	public float delay;

	public bool disableAutoHide;

	public int bornTurn;

	public float showTime;

	public BonusIcon()
	{
		id = ++idCounter;
	}

	public BonusIcon(Disease disease, Country country, EBonusIconType bonusIconType)
	{
		this.disease = disease;
		this.country = country;
		type = bonusIconType;
		id = ++idCounter;
		if (bonusIconType == EBonusIconType.INFECT)
		{
			delay = ModelUtils.FloatRand(0f, 1.5f);
		}
		else
		{
			delay = 0f;
		}
		showTime = GetBubbleShowTime(disease);
		CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.LOG_MESSAGE, World.instance.DiseaseTurn, World.instance.eventTurn, disease, "----" + World.instance.DiseaseTurn + "/" + World.instance.eventTurn + " - CREATED: " + this);
	}

	public static int GetCounter()
	{
		return idCounter;
	}

	public static void ResetCounter(int to = 0)
	{
		idCounter = to;
	}

	private float GetBubbleShowTime(Disease d)
	{
		return (!d.isVampire) ? 5f : Mathf.Clamp(13f + 6f * (float)d.totalZombie, 10f, 30f);
	}

	public override string ToString()
	{
		return string.Concat("BonusIcon(", type, ",", id, ", ", (disease != null) ? disease.name : "null", "/", (country != null) ? country.name : "null", ")");
	}
}
