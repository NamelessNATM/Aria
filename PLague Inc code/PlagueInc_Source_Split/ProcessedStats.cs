// Extracted from Monolith
	protected class ProcessedStats
	{
		public List<float> scale = new List<float>();

		public List<float> healthy = new List<float>();

		public List<float> infected = new List<float>();

		public List<float> zombie = new List<float>();

		public List<float> dead = new List<float>();

		public List<float> shared = new List<float>();

		public List<float> infectivity = new List<float>();

		public List<float> severity = new List<float>();

		public List<float> lethality = new List<float>();

		public List<float> geneticDomination = new List<float>();

		public List<float> cureProgressValues = new List<float>();

		public List<float> cureRequirements = new List<float>();

		public List<float> cureProgressFullValues = new List<float>();

		public List<float> cureRequirementsFullValues = new List<float>();
	}

	[SerializeField]
	[Header("Toggle Buttons")]
	protected UIToggle[] toggleButtons;

	[SerializeField]
	protected UIToggle[] populationToggles;

	[SerializeField]
	protected UIToggle[] diseaseToggles;

	[SerializeField]
	protected UIToggle[] cureToggles;

	[Header("Contextual Toggle Buttons")]
	[SerializeField]
	protected GameObject zombieToggleContainer;

	[Header("Toggle Button Groups")]
	[SerializeField]
	protected PanelSizeToggle cureToggle;

	[SerializeField]
	protected PanelSizeToggle diseaseToggle;

	[SerializeField]
	protected PanelSizeToggle populationToggle;

	[Header("side-panel root elements (top-level elements)")]
	[SerializeField]
	protected GameObject[] rootElements;

	[SerializeField]
	protected GraphRenderer graphRenderer;

	[Header("Graph Data Colours")]
	public Color P1cureProgressColor = Color.cyan;

	public Color P2cureProgressColor = Color.cyan;

	public Color P1cureRequirementColor = Color.blue;

	public Color P2cureRequirementColor = Color.blue;

	public Color infectivityColor = Color.magenta;

	public Color severityColor = Color.yellow;

	public Color lethalityColor = Color.red;

	public Color p2infectivityColor = Color.magenta;

	public Color p2severityColor = Color.yellow;

	public Color p2lethalityColor = Color.red;

	public Color healthyColor = Color.green;

	public Color infectedColor = new Color(1f, 0.5f, 0f);

	public Color p1InfectedColor = Color.red;

	public Color p2InfectedColor = Color.yellow;

	public Color jointInfectedColor = new Color(1f, 0.7f, 0f);

	public Color deadColor = Color.black;

	public Color p1DeadColor = Color.black;

	public Color p2DeadColor = Color.grey;

	public Color zombieColor = Color.green;

	public Color healthyApeColor = Color.green;

	public Color infectedApeColor = Color.grey;

	public Color deadApeColor = Color.black;

	private bool suppressPopulationToggle;

	protected Dictionary<string, UIToggle[]> GraphToggles { get; set; }

	protected virtual void ResetGraphs()
	{
	}

	protected void SetDatasetHidden(string graph, string dataset, bool hidden)
	{
		if (graphRenderer.Graphs.ContainsKey(graph))
		{
			graphRenderer.Graphs[graph].SetDatasetHidden(dataset, hidden);
		}
	}

	protected void SetWholeGraphVisible(string graphName, bool visible, UIToggle[] toggles)
	{
		if (suppressPopulationToggle)
		{
			return;
		}
		suppressPopulationToggle = true;
		foreach (UIToggle uIToggle in toggles)
		{
			if (uIToggle.gameObject.activeSelf)
			{
				uIToggle.value = visible;
			}
		}
		graphRenderer.SetGraphVisible(graphName, visible);
		suppressPopulationToggle = false;
	}
}
