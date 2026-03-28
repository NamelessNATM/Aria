// Extracted from Monolith
	public class Module
	{
		[XmlElement("SectionName")]
		public string SectionName { get; set; }

		[XmlElement("Name")]
		public string Name { get; set; }

		[XmlElement("ModuleOrder")]
		public ModuleOrder Order { get; set; }

		[XmlElement("Link")]
		public LinkType LinkType { get; set; }

		[XmlElement("ModuleType")]
		public ModuleType Type { get; set; }

		[XmlElement("Popup")]
		public List<Popup> Popup { get; set; }

		[XmlElement("Achievement")]
		public EAchievement? Achievement { get; set; }

		[XmlIgnore]
		public int Complete { get; set; }

		[XmlIgnore]
		public Dictionary<string, string> LocalisedDictionary { get; set; }
	}
