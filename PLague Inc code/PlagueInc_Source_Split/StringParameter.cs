// Extracted from Monolith
public class StringParameter
{
	[XmlAttribute("Field")]
	public string field;

	public string literal;

	[XmlAttribute("Reference")]
	public string reference;

	public StringParameter()
	{
	}

	public StringParameter(string str = null, string literal = null)
	{
		field = str;
		this.literal = literal;
	}
}
