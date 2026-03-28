// Extracted from Monolith
public class GraphToggle : MonoBehaviour
{
	public UIToggle toggle;

	public TooltipObject tooltip;

	private Graph Graph { get; set; }

	private Dataseries Dataseries { get; set; }

	public GraphRenderer Renderer { get; set; }

	public void SetData(Graph graph, Dataseries data)
	{
		Graph = graph;
		Dataseries = data;
	}
}
