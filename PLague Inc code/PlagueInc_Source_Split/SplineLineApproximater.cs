// Extracted from Monolith
public class SplineLineApproximater : MonoBehaviour
{
	public float nodeDistance = 1f;

	public float arrowSize = 1f;

	public float arcHeight = 2f;

	internal Color currentColor;

	private LineRenderer lineRenderer;

	private Spline spline;

	private void Start()
	{
		lineRenderer = GetComponent<LineRenderer>();
		spline = GetComponent<Spline>();
		base.gameObject.SetActive(value: false);
	}

	public void StartCurve(Vector3 from, Vector3 to, Color lineColor)
	{
		float num = Vector3.Distance(from, to);
		spline.SegmentNodes[0].transform.position = from;
		spline.SegmentNodes[2].transform.position = to;
		spline.SegmentNodes[1].transform.position = (from + to) * 0.5f + Vector3.back * Mathf.Clamp(num * 0.1f, 0.2f, arcHeight);
		SetupLine(num, lineColor);
	}

	public void StartLine(Vector3 from, Vector3 to, Color lineColor)
	{
		float dist = Vector3.Distance(from, to);
		spline.SegmentNodes[0].transform.position = from;
		spline.SegmentNodes[2].transform.position = to;
		spline.SegmentNodes[1].transform.position = (from + to) * 0.5f;
		SetupLine(dist, lineColor);
	}

	private void SetupLine(float dist, Color lineColor)
	{
		int num = Mathf.CeilToInt(Mathf.Clamp(spline.Length / nodeDistance, 2f, 100f));
		float num2 = 1f / (float)(num - 1);
		float num3 = 0f;
		currentColor = lineColor;
		lineRenderer.SetColors(lineColor, lineColor);
		lineRenderer.SetVertexCount(num);
		for (int i = 0; i < num; i++)
		{
			lineRenderer.SetPosition(i, spline.GetPositionOnSpline(num3));
			num3 += num2;
		}
		Vector2 mainTextureScale = lineRenderer.material.mainTextureScale;
		mainTextureScale.x = (int)(dist / arrowSize);
		lineRenderer.material.mainTextureScale = mainTextureScale;
		base.gameObject.SetActive(value: true);
	}

	public void UpdateColour(Color c)
	{
		currentColor = c;
		lineRenderer.SetColors(c, c);
	}

	public void SetLineType(EHudMode mode)
	{
		switch (mode)
		{
		case EHudMode.Neurax:
			arcHeight = 2f;
			break;
		case EHudMode.SendHorde:
			arcHeight = 0.25f;
			break;
		case EHudMode.SendApeHorde:
		case EHudMode.SendApeColony:
			arcHeight = 0.25f;
			break;
		case EHudMode.Reanimate:
		case EHudMode.SelectHorde:
		case EHudMode.ApeRampage:
		case EHudMode.SelectApeHorde:
			break;
		}
	}
}
[Obsolete("This is now default behaviour for tooltips.")]
