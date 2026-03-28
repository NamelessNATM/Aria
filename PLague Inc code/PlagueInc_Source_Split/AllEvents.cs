// Extracted from Monolith
public class AllEvents
{
	[XmlArray("GameEvents")]
	[XmlArrayItem("GameEvent")]
	public GameEvent[] gameEvents { get; set; }
}
[Serializable]
