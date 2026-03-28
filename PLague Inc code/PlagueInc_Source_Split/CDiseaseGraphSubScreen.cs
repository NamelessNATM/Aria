// Extracted from Monolith
public class CDiseaseGraphSubScreen : IGameSubScreen
{
	public GraphRenderer graphRenderer;

	[Header("UI Elements")]
	public GameObject graphParent;

	public GameObject bodyParent;

	public UIButton buttonGraph;

	[Header("Colours")]
	public Color infectColour;

	public Color severityColour;

	public Color lethalityColour;

	[Header("Graph Data Colours")]
	public Color infectGraphColour;

	public Color severityGraphColour;

	public Color lethalityGraphColour;

	private Graph diseaseGraph;

	public override void Initialise()
	{
		base.Initialise();
		diseaseGraph = graphRenderer.AddGraph("Disease", graphRenderer.lineGraphPrefab, new Dictionary<string, Color>
		{
			{ "Lethality", lethalityGraphColour },
			{ "Severity", severityGraphColour },
			{ "Infectivity", infectGraphColour }
		});
		graphRenderer.SetLabels(CLocalisationManager.GetText("DAYS"), CLocalisationManager.GetText("IG_Effect"));
	}

	public override void Refresh()
	{
		base.Refresh();
		Disease disease = (gameScreen as CDiseaseScreen).disease;
		if (disease != null)
		{
			List<GameStats> history = CGameManager.game.GetHistory(disease);
			float[] array = new float[history.Count];
			float[] array2 = new float[history.Count];
			float[] array3 = new float[history.Count];
			float[] array4 = new float[history.Count];
			for (int i = 0; i < history.Count; i++)
			{
				array[i] = history[i].turn;
				array2[i] = history[i].infectiousness;
				array3[i] = history[i].severity;
				array4[i] = history[i].lethality;
			}
			diseaseGraph.UpdateDatasets(array, new Dictionary<string, float[]>
			{
				{ "Infectivity", array2 },
				{ "Severity", array3 },
				{ "Lethality", array4 }
			});
		}
	}
}
