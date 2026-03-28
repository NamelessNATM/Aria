// Extracted from Monolith
public class LiteralVal : BaseArgument
{
	[XmlAttribute("DataType")]
	public string dataType { get; set; }

	[XmlAttribute("Val")]
	public string val { get; set; }
}
