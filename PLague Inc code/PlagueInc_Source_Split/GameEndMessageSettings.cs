// Extracted from Monolith
public class GameEndMessageSettings
{
	[XmlElement("Icon")]
	public string icon { get; set; }

	[XmlElement("Title")]
	public ParameterisedString title { get; set; }

	[XmlElement("Text")]
	public ParameterisedString text { get; set; }
}
