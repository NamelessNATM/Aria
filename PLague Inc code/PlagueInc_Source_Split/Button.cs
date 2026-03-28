// Extracted from Monolith
	public class Button
	{
		[XmlElement("Description")]
		public string Description { get; set; }

		[XmlElement("ButtonType")]
		public ButtonType ButtonType { get; set; }
	}
