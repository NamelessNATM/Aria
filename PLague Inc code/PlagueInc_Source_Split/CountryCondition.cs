// Extracted from Monolith
public class CountryCondition
{
	[XmlArrayItem("Cond")]
	[XmlArray("Conditions")]
	public ParameterCondition[] parameterConditions { get; set; }
}
