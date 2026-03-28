// Extracted from Monolith
public class EventVal : BaseArgument
{
	[XmlAttribute("isTriggered")]
	public bool triggered { get; set; }

	[XmlAttribute("event")]
	public string eventID { get; set; }
}
