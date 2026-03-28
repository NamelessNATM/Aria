// Extracted from Monolith
public class GeometryTransformScaler : MonoBehaviour
{
	public Transform[] scaleTargets;

	public Vector3[] scaleMin;

	public Vector3[] scaleMax;

	public void SetFactor(float f)
	{
		for (int i = 0; i < scaleTargets.Length; i++)
		{
			scaleTargets[i].localScale = Vector3.Lerp(scaleMin[i], scaleMax[i], f);
		}
	}
}
