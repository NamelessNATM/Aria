// Extracted from Monolith
		public class Option
		{
			[XmlAttribute("text")]
			public string text;
		}

		[XmlAttribute("name")]
		public string name;

		public List<Option> Options = new List<Option>();
	}

