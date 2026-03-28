// Extracted from Monolith
public class FaceCamera : MonoBehaviour
{
	private void LateUpdate()
	{
		if ((bool)Camera.main)
		{
			base.transform.LookAt(Camera.main.transform.position, -Camera.main.transform.up);
		}
	}
}
