// Extracted from Monolith
public class PieChart : MonoBehaviour
{
	public List<Renderer> ChartSegments;

	public List<ChartLabel> ChartLabels;

	public float minDegrees = 0.02f;

	public float Distance = 220f;

	public float Step = 50f;

	public float ZOffset = -51f;

	public virtual void SetFactors(float[] factors)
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
		int num4 = 0;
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
		float num5 = 0f;
		float num6 = 0f;
		float num7 = 0f;
		float num8 = 0f;
		float num9 = (float)Math.PI * 2f * (1f / num3);
		float num10 = Distance;
		for (int k = 0; k < ChartSegments.Count; k++)
		{
			Renderer renderer = ChartSegments[k];
			if (k < num && factors[k] > 0f)
			{
				num6 = factors[k] * num9;
				num7 = num5 + num6;
				num8 = (num5 + num7) * 0.5f;
				if (factors[k] < 0.1f)
				{
					num4++;
					if (num4 > 1)
					{
						num10 -= Step;
					}
				}
				if (array[k] > 0.05f)
				{
					ChartLabels[k].transform.localPosition = new Vector3(Mathf.Sin(num8) * num10, Mathf.Cos(num8) * num10, ZOffset);
					ChartLabels[k].SetPercent(Mathf.RoundToInt(array[k] * 100f));
					ChartLabels[k].gameObject.SetActive(value: true);
				}
				else
				{
					ChartLabels[k].gameObject.SetActive(value: false);
				}
				renderer.material.SetFloat("_MinAngle", num5);
				renderer.material.SetFloat("_MaxAngle", num7);
				renderer.gameObject.SetActive(value: true);
				num5 += num6;
			}
			else
			{
				ChartLabels[k].gameObject.SetActive(value: false);
				renderer.gameObject.SetActive(value: false);
			}
		}
	}
}
