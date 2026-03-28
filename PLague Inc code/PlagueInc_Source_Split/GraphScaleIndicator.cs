// Extracted from Monolith
public class GraphScaleIndicator : MonoBehaviour
{
	private void OnEnable()
	{
		if (Application.isPlaying)
		{
			base.gameObject.SetActive(value: false);
		}
	}
}
