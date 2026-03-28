// Extracted from Monolith
	public class ReplayEvent
	{
		public ReplayEventType type;

		public int turn;

		public int eventTurn;

		public int id;

		public string param = string.Empty;

		public int diseaseID;

		public ReplayEvent(ReplayEventType type, int turn, int eventTurn, Disease d, int id)
		{
			this.type = type;
			this.turn = turn;
			this.eventTurn = eventTurn;
			this.id = id;
			if (d != null)
			{
				diseaseID = d.id;
			}
		}

		public ReplayEvent(ReplayEventType type, int turn, int eventTurn, Disease d, string param)
		{
			this.type = type;
			this.turn = turn;
			this.eventTurn = eventTurn;
			this.param = param;
			if (d != null)
			{
				diseaseID = d.id;
			}
		}

		public ReplayEvent()
		{
		}
	}

	public int initialSeed;

	public int initialBonusIcon;

	public long startDate;

	public bool showExtraPopups;

	public List<DiseaseParameters> diseases = new List<DiseaseParameters>();

	public string[] genes = new string[0];

	public IDictionary<int, string[]> geneStore;

	public int cheatFlags;

	public List<ReplayEvent> replayEvents = new List<ReplayEvent>();

	public List<int> gameSeeds = new List<int>();

	public List<int> eventSeeds = new List<int>();

	public List<int> turnOrder = new List<int>();

	private int lastEvent;

	public bool hasData => diseases.Count > 0;

	public int maxEventTurn => eventSeeds.Count - 1;

	public int maxGameTurn => gameSeeds.Count - 1;

	public void EventTurn(int seed)
	{
		if (hasData)
		{
			eventSeeds.Add(seed);
			if (turnOrder != null)
			{
				turnOrder.Add(-1);
			}
		}
	}

	public void GameTurn(int seed)
	{
		if (hasData)
		{
			gameSeeds.Add(seed);
			if (turnOrder != null)
			{
				turnOrder.Add(1);
			}
		}
	}

	public int GetEventSeed(int turn)
	{
		return eventSeeds[turn - 1];
	}

	public int GetGameSeed(int turn)
	{
		return gameSeeds[turn - 1];
	}

	public void SetGenes(Gene[] genes)
	{
		string[] array = new string[genes.Length];
		for (int i = 0; i < genes.Length; i++)
		{
			array[i] = genes[i].id;
		}
		this.genes = array;
	}

	public void SetGeneStore(IDictionary<IPlayerInfo, string[]> geneStore)
	{
		Dictionary<int, string[]> dictionary = new Dictionary<int, string[]>();
		foreach (KeyValuePair<IPlayerInfo, string[]> item in geneStore)
		{
			UnityEngine.Debug.Log("FOR " + item.Key.name + " - STORING GENE:" + item.Value);
			dictionary.Add(item.Key.disease.id, item.Value);
		}
		this.geneStore = dictionary;
	}

	public void SetCheatFlags(int flags)
	{
		cheatFlags = flags;
	}

	public void AddDisease(Disease d)
	{
		DiseaseParameters diseaseParameters = new DiseaseParameters();
		diseaseParameters.name = d.name;
		diseaseParameters.type = d.diseaseType;
		diseaseParameters.difficulty = d.difficulty;
		diseaseParameters.nexus = d.nexus.id;
		if (d.nexus.initialSpawnPosition.HasValue)
		{
			diseaseParameters.initialSpawnPosition = d.nexus.initialSpawnPosition.Value;
		}
		else
		{
			diseaseParameters.initialSpawnPosition = Vector3.zero;
		}
		if (d.superCureCountry != null)
		{
			diseaseParameters.superCure = d.superCureCountry.id;
		}
		diseaseParameters.shuffleMap = d.shuffleMap;
		diseaseParameters.shuffleStartMap = d.shuffleStartMap;
		diseases.Add(diseaseParameters);
	}

	public void AddEvent(ReplayEventType type, int turn, int eventTurn, Disease d, int id)
	{
		if (hasData)
		{
			replayEvents.Add(new ReplayEvent(type, turn, eventTurn, d, id));
		}
	}

	public void AddEvent(ReplayEventType type, int turn, int eventTurn, Disease d, string param)
	{
		if (hasData)
		{
			replayEvents.Add(new ReplayEvent(type, turn, eventTurn, d, param));
		}
	}

	public void Rewind()
	{
		lastEvent = 0;
	}

	public List<ReplayEvent> GetEvents(int gameTurn, int eventTurn)
	{
		List<ReplayEvent> list = null;
		for (int i = lastEvent; i < replayEvents.Count && replayEvents[i].turn <= gameTurn && replayEvents[i].eventTurn <= eventTurn; i++)
		{
			lastEvent = i;
			if (replayEvents[i].turn == gameTurn && replayEvents[i].eventTurn == eventTurn)
			{
				if (list == null)
				{
					list = new List<ReplayEvent>();
				}
				list.Add(replayEvents[i]);
			}
		}
		return list;
	}
}
