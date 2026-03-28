// Extracted from Monolith
public class NodeCreator : MonoBehaviour
{
	public Spline spline;

	public SplineMesh splineMesh;

	private void Update()
	{
		Move();
		if (Input.GetKeyDown(KeyCode.Space))
		{
			GameObject gameObject = spline.AddSplineNode();
			gameObject.transform.position = base.transform.position;
			splineMesh.segmentCount += 3;
		}
		if (Input.GetKeyDown(KeyCode.X))
		{
			SplineNode[] splineNodes = spline.SplineNodes;
			if (splineNodes.Length >= 1)
			{
				SplineNode splineNode = splineNodes[0];
				spline.RemoveSplineNode(splineNode);
				splineMesh.segmentCount -= 3;
			}
		}
	}

	private void Move()
	{
		if (Input.GetKey(KeyCode.W))
		{
			base.transform.position = base.transform.position + Vector3.forward * Time.deltaTime * 4f;
		}
		if (Input.GetKey(KeyCode.S))
		{
			base.transform.position = base.transform.position + Vector3.back * Time.deltaTime * 4f;
		}
		if (Input.GetKey(KeyCode.A))
		{
			base.transform.position = base.transform.position + Vector3.left * Time.deltaTime * 4f;
		}
		if (Input.GetKey(KeyCode.D))
		{
			base.transform.position = base.transform.position + Vector3.right * Time.deltaTime * 4f;
		}
	}
}
[AddComponentMenu("")]
