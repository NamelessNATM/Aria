// Extracted from Monolith
public class LocalCondition
{
	[XmlAttribute("RandomChance")]
	public int randomChance;

	[XmlAttribute("RandomRoll")]
	public int randomRoll;

	[XmlArrayItem("Cond")]
	[XmlArray("Conditions")]
	public ParameterCondition[] parameterConditions { get; set; }
}
