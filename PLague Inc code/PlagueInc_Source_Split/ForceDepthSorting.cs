// Extracted from Monolith
public class ForceDepthSorting : MonoBehaviour
{
	public float depth;

	private Vector3 startingPosition;

	private void Awake()
	{
		startingPosition = base.transform.localPosition;
	}

	private void LateUpdate()
	{
		if ((bool)Camera.main)
		{
			Vector3 normalized = (Camera.main.transform.position - base.transform.TransformPoint(startingPosition)).normalized;
			base.transform.localPosition = startingPosition + normalized * depth;
			startingPosition = base.transform.localPosition - normalized * depth;
		}
	}
}
