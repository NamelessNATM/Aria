// Extracted from Monolith
public class PieChartMP : PieChart
{
	private const float minPercent = 0.05f;

	public Renderer CloneSource;

	public Renderer CloneTarget;

	public ChartLabel P1InfectedBig;

	public ChartLabel P2InfectedBig;

	public ChartLabel DeadBig;

	public ChartLabel P1InfectedSmall;

	public ChartLabel P2InfectedSmall;

	public ChartLabel DeadSmall;

	public float p1Killed;

	public float p2Killed;

	public float inDist = 160f;

	public float outDist = 240f;

	public override void SetFactors(float[] factors)
	{
		float[] array = new float[factors.Length];
		int num = ((factors.Length >= ChartSegments.Count) ? ChartSegments.Count : factors.Length);
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			num2 += factors[i];
		}
		if (num2 == 0f)
		{
			factors[0] = 1f;
			num2 = 1f;
		}
		float num3 = 0f;
		for (int j = 0; j < num; j++)
		{
			if (factors[j] > 0f)
			{
				array[j] = factors[j] / num2;
				factors[j] = array[j];
				if (factors[j] < minDegrees)
				{
					factors[j] = minDegrees;
				}
				num3 += factors[j];
			}
		}
		float num4 = 0f;
		float num5 = 0f;
		float num6 = 0f;
		float num7 = 0f;
		float num8 = (float)Math.PI * 2f * (1f / num3);
		float distance = Distance;
		for (int k = 0; k < ChartSegments.Count; k++)
		{
			Renderer renderer = ChartSegments[k];
			if (k < num && factors[k] > 0f)
			{
				num5 = factors[k] * num8;
				num6 = num4 + num5;
				num7 = (num4 + num6) * 0.5f;
				if (array[k] > 0.05f)
				{
					if (ChartLabels[k] != null)
					{
						ChartLabels[k].transform.localPosition = new Vector3(Mathf.Sin(num7) * distance, Mathf.Cos(num7) * distance, ZOffset);
						if (k == 3)
						{
							P2InfectedSmall.transform.localPosition = new Vector3(Mathf.Sin(num7) * inDist, Mathf.Cos(num7) * inDist, ZOffset);
							P1InfectedSmall.transform.localPosition = new Vector3(Mathf.Sin(num7) * outDist, Mathf.Cos(num7) * outDist, ZOffset);
						}
						float num9 = array[k];
						if (k == 2 || k == 4)
						{
							num9 += array[3];
						}
						ChartLabels[k].SetPercent(Mathf.RoundToInt(num9 * 100f));
						ChartLabels[k].gameObject.SetActive(value: true);
					}
				}
				else if (ChartLabels[k] != null)
				{
					ChartLabels[k].gameObject.SetActive(value: false);
				}
				renderer.material.SetFloat("_MinAngle", num4);
				renderer.material.SetFloat("_MaxAngle", num6);
				renderer.gameObject.SetActive(value: true);
				if (CloneSource == renderer)
				{
					CloneTarget.material.SetFloat("_MinAngle", num4);
					CloneTarget.material.SetFloat("_MaxAngle", num6);
					CloneTarget.gameObject.SetActive(value: true);
				}
				num4 += num5;
			}
			else
			{
				if (ChartLabels[k] != null)
				{
					ChartLabels[k].gameObject.SetActive(value: false);
					renderer.gameObject.SetActive(value: false);
				}
				if (CloneSource == renderer)
				{
					CloneTarget.gameObject.SetActive(value: false);
				}
			}
			if (array[1] > 0f)
			{
				P1InfectedSmall.gameObject.SetActive(value: false);
				P2InfectedSmall.gameObject.SetActive(value: false);
				DeadSmall.gameObject.SetActive(value: false);
			}
			else
			{
				P1InfectedSmall.gameObject.SetActive(value: false);
				P2InfectedSmall.gameObject.SetActive(value: false);
				if (array[2] > 0.05f && array[4] > 0.05f)
				{
					P1InfectedSmall.transform.localPosition = P1InfectedBig.transform.localPosition;
					P2InfectedSmall.transform.localPosition = P2InfectedBig.transform.localPosition;
					P1InfectedSmall.percent.text = P1InfectedBig.percent.text;
					P2InfectedSmall.percent.text = P2InfectedBig.percent.text;
					P1InfectedBig.gameObject.SetActive(array[4] >= array[2]);
					P1InfectedSmall.gameObject.SetActive(array[4] < array[2]);
					P2InfectedBig.gameObject.SetActive(array[2] >= array[4]);
					P2InfectedSmall.gameObject.SetActive(array[2] < array[4]);
				}
			}
			p1Killed /= num2;
			p2Killed /= num2;
			DeadSmall.gameObject.SetActive(value: false);
		}
	}
}
