// Extracted from Monolith
public class DiseaseEffect
{
	[XmlArray("Effects")]
	[XmlArrayItem("Effect")]
	public ParameterEffect[] parameterEffects { get; set; }

	[XmlElement("EvolveRandomTech")]
	public bool evolveRandomTech { get; set; }

	[XmlElement("DeEvolveRandomTech")]
	public bool deEvolveRandomTech { get; set; }

	[XmlElement("RandomTech")]
	public string[] randomTech { get; set; }

	[XmlElement("Function")]
	public string function { get; set; }
}
