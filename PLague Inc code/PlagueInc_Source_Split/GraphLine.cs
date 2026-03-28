// Extracted from Monolith
	public class GraphLine
	{
		public LineGraph Graph { get; set; }

		public Dataseries Dataset { get; set; }

		public VectorLine Line { get; set; }

		public bool Active
		{
			get
			{
				return Line.active;
			}
			set
			{
				Line.active = value;
			}
		}

		public GraphLine(LineGraph graph, string name, Dataseries dataset)
		{
			Graph = graph;
			List<Vector3> points = new List<Vector3>
			{
				Vector3.zero,
				Vector3.zero
			};
			Line = new VectorLine(name + "_Line", points, graph.lineWidth * (float)Screen.width * 0.5f, LineType.Continuous, Joins.Fill);
			Line.color = dataset.Colour;
			Line.material = graph.lineMaterial;
			Line.layer = graph.gameObject.layer;
			Line.active = true;
			UpdateParent();
			Dataset = dataset;
		}

		private void UpdateParent()
		{
			if (Line != null)
			{
				Line.rectTransform.parent = Graph.transform;
				Line.rectTransform.localPosition = Vector3.zero;
				Line.rectTransform.localScale = Vector3.one;
			}
		}

		public bool Redraw(Dataseries.DataRange yRange, int datapoints)
		{
			if (Line != null && Dataset.YData != null && Dataset.YData.Length >= 2)
			{
				Vector3[] array = new Vector3[Dataset.XData.Length];
				float num = 1f / (float)(Dataset.XData.Length - 1);
				for (int i = 0; i < Dataset.YData.Length; i++)
				{
					ref Vector3 reference = ref array[i];
					reference = new Vector3((float)i * num, Dataset.YData[i] / yRange.Range);
				}
				Vector3[] array2 = SmoothLine(array, datapoints);
				for (int j = 0; j < array2.Length; j++)
				{
					ref Vector3 reference2 = ref array2[j];
					reference2 = Vector3.Scale(array2[j], Graph.Scale);
				}
				Line.active = true;
				Line.points3 = array2.ToList();
				Line.Draw3D();
				UpdateParent();
				return true;
			}
			Line.points3 = new List<Vector3>
			{
				Vector3.zero,
				Vector3.zero
			};
			Line.Draw3D();
			UpdateParent();
			return false;
		}

		public static Vector3[] SmoothLine(Vector3[] points, int datapoints)
		{
			float[] array = new float[points.Length];
			float[] array2 = new float[points.Length];
			int num = 0;
			for (int i = 0; i < points.Length; i++)
			{
				Vector3 vector = points[i];
				array[num] = vector.x;
				array2[num] = vector.y;
				num++;
			}
			CubicSpline.FitGeometric(array, array2, datapoints, out var xs, out var ys);
			Vector3[] array3 = new Vector3[datapoints];
			float b = array3[0].x;
			for (int j = 0; j < array3.Length; j++)
			{
				b = (array3[j].x = Mathf.Max(xs[j], b));
				array3[j].y = Mathf.Clamp01(ys[j]);
			}
			return array3;
		}
	}

	public Material lineMaterial;

	public LineRenderer linePrefab;

	[Range(1f, 5f)]
	public float lineWidth;

	public LineType lineType;

	[Tooltip("The number of datapoints to use when drawing this line.")]
	public int datapoints = 64;

	private Dictionary<Dataseries, GraphLine> lines = new Dictionary<Dataseries, GraphLine>();

	public Dataseries.DataRange yRange;

	private void OnDestroy()
	{
	}

	public override Dataseries AddDataset(string name, Color color)
	{
		Dataseries dataseries = base.AddDataset(name, color);
		KeyValuePair<Dataseries, GraphLine> keyValuePair = lines.FirstOrDefault((KeyValuePair<Dataseries, GraphLine> x) => x.Key.Name == name && x.Key.Colour == color);
		lines[dataseries] = new GraphLine(this, name, dataseries);
		return dataseries;
	}

	public override bool Refresh()
	{
		bool flag = false;
		if (yRange == null)
		{
			yRange = new Dataseries.DataRange();
			foreach (KeyValuePair<Dataseries, GraphLine> line in lines)
			{
				line.Value.Active = !hidden.Contains(line.Key);
				if (line.Value.Active)
				{
					yRange.Include(line.Value.Dataset.YRange);
				}
			}
		}
		foreach (KeyValuePair<Dataseries, GraphLine> line2 in lines)
		{
			if (line2.Value.Active)
			{
				flag = line2.Value.Redraw(yRange, datapoints) || flag;
			}
		}
		yRange = null;
		return flag;
	}
}
