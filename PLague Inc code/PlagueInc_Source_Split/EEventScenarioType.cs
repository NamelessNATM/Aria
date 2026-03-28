// Extracted from Monolith
	public enum EEventScenarioType
	{
		ALL,
		Empty,
		RESTRICTED
	}

	[XmlAttribute("Tutorial")]
	public bool tutorial;

	[XmlAttribute("Debug")]
	public bool debug;

	[NonSerialized]
	[XmlIgnore]
	public bool finished;

	[NonSerialized]
	[XmlIgnore]
	public bool advancedEvent;

	[XmlAttribute("RecentEventCounter")]
	public int recentEventCounter;

	[XmlAttribute("ResetRecentEventCounter")]
	public bool resetRecentEventCounter = true;

	[XmlAttribute("Name")]
	public string name { get; set; }

	[XmlAttribute("Editable")]
	public EEventEditType editable { get; set; }

	[XmlAttribute("Scenarios")]
	public EEventScenarioType scenarios { get; set; }

	[XmlAttribute("RequireScenario")]
	public string requireScenario { get; set; }

	[XmlAttribute("TutorialComplete")]
	public string tutorialComplete { get; set; }

	[XmlAttribute("Limit")]
	public int limit { get; set; }

	[XmlElement("TypeCondition")]
	public TypeCondition typeCondition { get; set; }

	[XmlElement("DiseaseCondition")]
	public DiseaseCondition diseaseCondition { get; set; }

	[XmlElement("CountryCondition")]
	public CountryCondition countryCondition { get; set; }

	[XmlElement("LocalCondition")]
	public LocalCondition localCondition { get; set; }

	[XmlArray("Outcomes")]
	[XmlArrayItem("Outcome")]
	public EventOutcome[] eventOutcomes { get; set; }

	public GameEvent Clone()
	{
		MemoryStream memoryStream = new MemoryStream();
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(GameEvent));
		xmlSerializer.Serialize(memoryStream, this);
		memoryStream.Position = 0L;
		return xmlSerializer.Deserialize(memoryStream) as GameEvent;
	}
}
