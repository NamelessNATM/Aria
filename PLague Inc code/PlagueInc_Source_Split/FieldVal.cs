// Extracted from Monolith
public class FieldVal : BaseArgument
{
	[XmlAttribute("Val")]
	public string val;

	[XmlElement("Random")]
	public List<RandomVal> randoms;

	[XmlElement("FieldVal")]
	public List<FieldVal> fields;

	[NonSerialized]
	public FieldInfo fieldInfo;

	[NonSerialized]
	public PropertyInfo propInfo;

	[XmlAttribute("Field")]
	public string fieldName { get; set; }

	[XmlAttribute("Op")]
	public ParameterEffect.EOperator op { get; set; }

	[XmlAttribute("Target")]
	public EReflectionTarget target { get; set; }

	[XmlAttribute("Reference")]
	public string reference { get; set; }
}
