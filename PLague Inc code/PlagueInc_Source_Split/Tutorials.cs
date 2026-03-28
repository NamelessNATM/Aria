// Extracted from Monolith
	public class Tutorials
	{
		[XmlElement("Module")]
		public List<Module> modules;
	}
}
namespace DigitalOpus.MB.Core
{
	public delegate void ProgressUpdateDelegate(string msg, float progress);
}
