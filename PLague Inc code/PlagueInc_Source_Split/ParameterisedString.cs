// Extracted from Monolith
public class ParameterisedString
{
	[XmlText]
	public string text;

	[XmlElement("Parameter")]
	public List<StringParameter> parameters;

	[XmlAttribute("OnlyIfNotNoticed")]
	public bool onlyIfNotNoticed;

	public bool useLocalisation = true;

	public ParameterisedString()
	{
	}

	public ParameterisedString(string text)
	{
		this.text = text;
		parameters = new List<StringParameter>();
	}

	public ParameterisedString(string text, params string[] parameters)
		: this(text)
	{
		foreach (string str in parameters)
		{
			this.parameters.Add(new StringParameter(str));
		}
	}

	public ParameterisedString(string text, params StringParameter[] parameters)
		: this(text)
	{
		this.parameters.AddRange(parameters);
	}
}
