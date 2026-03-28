// Extracted from Monolith
public class CPerformanceManager : MonoBehaviour
{
	private void Awake()
	{
		if (Application.targetFrameRate == -1)
		{
			Application.targetFrameRate = 60;
		}
	}
}
[Serializable]
