// Extracted from Monolith
		public class Element
		{
			[XmlAttribute("component")]
			public string component;
		}

		public List<Element> Elements = new List<Element>();
	}

	public List<Component> Components = new List<Component>();

	public List<Pattern> Patterns = new List<Pattern>();

	[XmlIgnore]
	public static VehicleNameGenerator Boat = Load("Data/VehicleNaming/Boat");

	[XmlIgnore]
	public static VehicleNameGenerator Plane = Load("Data/VehicleNaming/Plane");

	[XmlIgnore]
	public Dictionary<string, List<Component.Option>> ComponentNames { get; set; }

	public void Initialise()
	{
		ComponentNames = new Dictionary<string, List<Component.Option>>();
		foreach (Component component in Components)
		{
			ComponentNames[component.name] = component.Options;
		}
	}

	public string Generate()
	{
		StringBuilder stringBuilder = new StringBuilder();
		Pattern pattern = Patterns[UnityEngine.Random.Range(0, Patterns.Count)];
		foreach (Pattern.Element element in pattern.Elements)
		{
			List<Component.Option> list = ComponentNames[element.component];
			Component.Option option = list[UnityEngine.Random.Range(0, list.Count)];
			stringBuilder.Append($"{option.text} ");
		}
		return stringBuilder.ToString();
	}

	public static VehicleNameGenerator Load(string path)
	{
		//Discarded unreachable code: IL_005b
		TextAsset textAsset = Resources.Load(path) as TextAsset;
		if (textAsset == null)
		{
			UnityEngine.Debug.LogError("Failed to load name generation xml.");
			return null;
		}
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(VehicleNameGenerator));
		using StringReader textReader = new StringReader(textAsset.text);
		VehicleNameGenerator vehicleNameGenerator = xmlSerializer.Deserialize(textReader) as VehicleNameGenerator;
		vehicleNameGenerator.Initialise();
		return vehicleNameGenerator;
	}
}
