// Extracted from Monolith
public class RandomVal : BaseArgument
{
	[XmlAttribute("IsFloat")]
	public bool isFloat { get; set; }

	[XmlAttribute("Min")]
	public float min { get; set; }

	[XmlAttribute("Max")]
	public float max { get; set; }
}
