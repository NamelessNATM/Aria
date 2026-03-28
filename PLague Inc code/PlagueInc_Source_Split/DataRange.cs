// Extracted from Monolith
	public class DataRange
	{
		public float minimum;

		public float maximum;

		public float Range => maximum - minimum;

		public DataRange()
		{
			minimum = float.PositiveInfinity;
			maximum = float.NegativeInfinity;
		}

		public DataRange(float[] data)
		{
			foreach (float value in data)
			{
				Include(value);
			}
		}

		public void Include(float value)
		{
			minimum = Mathf.Min(minimum, value);
			maximum = Mathf.Max(maximum, value);
		}

		public void Include(DataRange range)
		{
			minimum = Mathf.Min(minimum, range.minimum);
			maximum = Mathf.Max(maximum, range.maximum);
		}
	}

	private float[] yData;

	public string Name { get; set; }

	public Color Colour { get; set; }

	public float[] XData { get; set; }

	public float[] YData
	{
		get
		{
			return yData;
		}
		set
		{
			yData = value;
			YRange = new DataRange(yData);
		}
	}

	public DataRange YRange { get; set; }

	public Dataseries()
	{
		YRange = new DataRange();
	}

	public void Smooth(int datapoints)
	{
		float[] array = new float[YData.Length];
		float[] array2 = new float[YData.Length];
		float num = 1f / (float)(YData.Length - 1);
		for (int i = 0; i < YData.Length; i++)
		{
			array[i] = XData[i];
			array2[i] = YData[i];
		}
		CubicSpline.FitGeometric(array, array2, datapoints, out var xs, out var ys);
		float[] array3 = new float[ys.Length];
		float[] array4 = new float[xs.Length];
		float min = 0f;
		for (int j = 0; j < ys.Length; j++)
		{
			array4[j] = Mathf.Clamp(xs[j], min, 1f);
			array3[j] = Mathf.Clamp01(ys[j]);
			min = array3[j];
		}
		XData = array4;
		YData = array3;
	}
}
public abstract class Graph : MonoBehaviour
{
	protected List<Dataseries> datasets = new List<Dataseries>();

	protected HashSet<Dataseries> hidden = new HashSet<Dataseries>();

	public Dictionary<string, Dataseries> Datasets = new Dictionary<string, Dataseries>();

	public Vector3 Scale { get; set; }

	public bool Valid { get; set; }

	public virtual void Clear()
	{
		datasets.Clear();
	}

	public virtual Dataseries AddDataset(string name, Color colour)
	{
		Dataseries dataseries = new Dataseries();
		dataseries.Name = name;
		dataseries.Colour = colour;
		datasets.Add(dataseries);
		Datasets[name] = dataseries;
		return dataseries;
	}

	public virtual void UpdateDatasets(float[] scale, Dictionary<string, float[]> data)
	{
		foreach (KeyValuePair<string, float[]> datum in data)
		{
			Datasets[datum.Key].XData = scale;
			Datasets[datum.Key].YData = datum.Value;
		}
		Valid = Refresh();
	}

	public virtual void SetDatasetHidden(string name, bool hide)
	{
		Dataseries item = Datasets[name];
		if (hide)
		{
			hidden.Add(item);
		}
		else
		{
			hidden.Remove(item);
		}
		Valid = Refresh();
	}

	public abstract bool Refresh();
}
namespace GraphSpline
{
