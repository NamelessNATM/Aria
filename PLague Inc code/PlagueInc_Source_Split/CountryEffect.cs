// Extracted from Monolith
public class CountryEffect
{
	[XmlArray("Effects")]
	[XmlArrayItem("Effect")]
	public ParameterEffect[] parameterEffects { get; set; }

	[XmlElement("ChangeApeLabState")]
	public EApeLabState? apeLabStatus { get; set; }
}
