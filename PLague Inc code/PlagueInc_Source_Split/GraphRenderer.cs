// Extracted from Monolith
public class GraphRenderer : MonoBehaviour
{
	public delegate void UpdateGraphRenderer(List<Disease> disease, GameObject insufficientData, List<UILabel> xAxisLabels, List<UILabel> fixedXAxisLabels, GraphRenderer context);

	[Tooltip("If a population is non-zero, the graph will show at least this percent so that they are visible.")]
	[Range(0f, 1f)]
	[SerializeField]
	protected float minimumNonzeroPercent = 0.5f;

	[SerializeField]
	[Header("UI Elements")]
	protected UILabel xLabel;

	[SerializeField]
	protected UILabel yLabel;

	[Tooltip("GameObject positioned at the bottom left of the graph draw area with scale equal to the graph draw size.")]
	[SerializeField]
	protected Transform graphAnchor;

	[SerializeField]
	protected UIDraggablePanel togglesPanel;

	[Tooltip("GameObject to show if there isn't enough data to draw any graphs.")]
	[SerializeField]
	protected GameObject insufficientData;

	[SerializeField]
	[Header("Axis Labels")]
	protected List<UILabel> fixedXAxisLabels;

	[Header("Graph Prefabs")]
	public AreaGraph areaGraphPrefab;

	public LineGraph lineGraphPrefab;

	public GraphToggleSet togglesetPrefab;

	public GraphToggle togglePrefab;

	private List<UILabel> xAxisLabels = new List<UILabel>();

	public Dictionary<string, Graph> Graphs { get; private set; }

	public GraphRenderer()
	{
		Graphs = new Dictionary<string, Graph>();
	}

	public void ResetGraphs()
	{
		foreach (KeyValuePair<string, Graph> graph in Graphs)
		{
			UnityEngine.Object.Destroy(graph.Value.gameObject);
		}
		Graphs.Clear();
	}

	public void Start()
	{
		Camera nGUICamera = CUIManager.instance.NGUICamera;
		VectorLine.SetCamera3D(nGUICamera);
	}

	public void SetGraphVisible(string name, bool active)
	{
		if (Graphs.ContainsKey(name))
		{
			Graphs[name].gameObject.SetActive(active);
		}
	}

	public Graph AddGraph(string name, Graph prefab)
	{
		Graph graph = UnityEngine.Object.Instantiate(prefab);
		graph.gameObject.name = name;
		graph.gameObject.layer = base.gameObject.layer;
		graph.transform.parent = graphAnchor.parent;
		float num = Graphs.Count + 10;
		if (graph is AreaGraph)
		{
			num = 0.5f;
		}
		graph.transform.localPosition = new Vector3(graphAnchor.localPosition.x, graphAnchor.localPosition.y, graphAnchor.localRotation.z - num);
		graph.transform.localScale = Vector3.one;
		graph.Scale = graphAnchor.localScale;
		if (graph is LineGraph)
		{
			graph.transform.localScale = new Vector3(1f, 0.997f, 1f);
		}
		Graphs[name] = graph;
		return graph;
	}

	public Graph AddGraph(string name, Graph prefab, Dictionary<string, Color> datasets)
	{
		Graph graph = AddGraph(name, prefab);
		foreach (KeyValuePair<string, Color> dataset in datasets)
		{
			graph.AddDataset(dataset.Key, dataset.Value);
		}
		return graph;
	}

	public void UpdateGraph(string name, float[] scale, Dictionary<string, float[]> data)
	{
		Graphs[name].UpdateDatasets(scale, data);
	}

	public void RefreshData(List<Disease> disease, UpdateGraphRenderer module)
	{
		module(disease, insufficientData, xAxisLabels, fixedXAxisLabels, this);
	}

	public void SetLabels(string xstr, string ystr)
	{
		xLabel.text = xstr;
		yLabel.text = ystr;
	}
}
