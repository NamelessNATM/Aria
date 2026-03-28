// Extracted from Monolith
public class RouteNode : MonoBehaviour
{
	private bool mbIsEndNode;

	public void SetEndNode(bool isEnd)
	{
		mbIsEndNode = isEnd;
	}

	private void OnDrawGizmos()
	{
		if (mbIsEndNode)
		{
			Gizmos.color = Color.green;
		}
		else
		{
			Gizmos.color = Color.white;
		}
		Gizmos.DrawSphere(base.transform.position, 0.1f);
	}
}
