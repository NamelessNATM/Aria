// Extracted from Monolith
	public class Popup
	{
		[XmlElement("PopupType")]
		public PopupType PopupType { get; set; }

		[XmlElement("Description")]
		public string Description { get; set; }

		[XmlElement("SCDescription")]
		public string SCDescription { get; set; }

		[XmlElement("ControllerDigitalAction1")]
		public string ControllerDigitalAction1 { get; set; }

		[XmlElement("ControllerDigitalAction2")]
		public string ControllerDigitalAction2 { get; set; }

		[XmlElement("ControllerDigitalAction3")]
		public string ControllerDigitalAction3 { get; set; }

		[XmlElement("ControllerDigitalAction4")]
		public string ControllerDigitalAction4 { get; set; }

		[XmlElement("ControllerAnalogAction")]
		public string ControllerAnalogAction { get; set; }

		[XmlElement("Title")]
		public string Title { get; set; }

		[XmlElement("Button")]
		public List<Button> Buttons { get; set; }

		[XmlElement("DismissTimeout")]
		public int DismissTimeout { get; set; }
	}
