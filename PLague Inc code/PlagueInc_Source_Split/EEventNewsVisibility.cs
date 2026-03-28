// Extracted from Monolith
	public enum EEventNewsVisibility
	{
		Public,
		Private,
		Other
	}

	[XmlAttribute("Chance")]
	public int chance = 1;

	[XmlElement("PopupType")]
	public PopupMessage.PopupType? popupType;

	[XmlElement("Achievement")]
	public EAchievement? achievement;

	[XmlElement("NewsVisibility")]
	public EEventNewsVisibility? visibility;

	[XmlAttribute("LogicalOp")]
	public ELogicalOp logicalOp { get; set; }

	[XmlElement("DiseaseEffect")]
	public DiseaseEffect diseaseEffect { get; set; }

	[XmlElement("CountryEffect")]
	public CountryEffect countryEffect { get; set; }

	[XmlElement("LocalEffect")]
	public LocalEffect localEffect { get; set; }

	[XmlElement("PopupIcon")]
	public string popupIcon { get; set; }

	[XmlElement("PopupTitle")]
	public ParameterisedString popupTitle { get; set; }

	[XmlElement("PopupMessage")]
	public ParameterisedString popupMessage { get; set; }

	[XmlElement("DebugOut")]
	public string debugMessage { get; set; }

	[XmlElement("NewsMessage")]
	public List<ParameterisedString> newsMessages { get; set; }

	[XmlIgnore]
	public ParameterisedString newsMessage
	{
		get
		{
			if (newsMessages.Count > 0)
			{
				return newsMessages[0];
			}
			return null;
		}
		set
		{
			if (newsMessages.Count > 0)
			{
				newsMessages[0] = value;
			}
			else
			{
				newsMessages.Add(value);
			}
		}
	}

	[XmlElement("DynamicNewsItem")]
	public bool dynamicNewsItem { get; set; }

	[XmlElement("NewsPriority")]
	public List<int> newsPriorities { get; set; }

	[XmlIgnore]
	public int newsPriority
	{
		get
		{
			if (newsPriorities.Count > 0)
			{
				return newsPriorities[0];
			}
			return 0;
		}
		set
		{
			if (newsPriorities.Count > 0)
			{
				newsPriorities[0] = value;
			}
			else
			{
				newsPriorities.Add(value);
			}
		}
	}

	[XmlElement("DiseaseCondition")]
	public DiseaseCondition diseaseCondition { get; set; }

	[XmlElement("CountryCondition")]
	public CountryCondition countryCondition { get; set; }

	[XmlElement("LocalCondition")]
	public LocalCondition localCondition { get; set; }

	[XmlElement("GameEndMessage")]
	public GameEndMessageSettings gameEndMessage { get; set; }
}
