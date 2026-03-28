// Extracted from Monolith
public class DiseaseCondition
{
	[XmlElement("AnyTechResearched")]
	public bool anyTechResearched;

	[XmlElement("AnyEventFired")]
	public bool anyEventFired;

	[XmlAttribute("RandomChance")]
	public int randomChance;

	[XmlAttribute("RandomRoll")]
	public int randomRoll;

	[XmlArrayItem("Cond")]
	[XmlArray("Conditions")]
	public ParameterCondition[] parameterConditions { get; set; }

	[XmlArray("TechNotResearched")]
	[XmlArrayItem("Tech")]
	public string[] techNotResearched { get; set; }

	[XmlArray("TechResearched")]
	[XmlArrayItem("Tech")]
	public string[] techResearched { get; set; }

	[XmlArray("SelectPreemptiveTech")]
	[XmlArrayItem("Tech")]
	public string[] preemptiveTech { get; set; }

	[XmlArrayItem("Event")]
	[XmlArray("EventsNotFired")]
	public string[] eventsNotFired { get; set; }

	[XmlArrayItem("Event")]
	[XmlArray("EventsFired")]
	public string[] eventsFired { get; set; }
}
