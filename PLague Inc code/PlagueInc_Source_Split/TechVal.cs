// Extracted from Monolith
public class TechVal : BaseArgument
{
	[XmlAttribute("isTriggered")]
	public bool triggered { get; set; }

	[XmlAttribute("tech")]
	public string techID { get; set; }
}
