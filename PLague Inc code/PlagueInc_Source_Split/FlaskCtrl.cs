// Extracted from Monolith
public class FlaskCtrl : MonoBehaviour
{
	public Transform fluidMaskTop;

	public Transform emptyPosition;

	public Transform fullPosition;

	public static FlaskCtrl instance;

	private void Awake()
	{
		instance = this;
		fluidMaskTop.position = emptyPosition.position;
	}

	public void SetProgress(float f)
	{
		fluidMaskTop.position = Vector3.Lerp(emptyPosition.position, fullPosition.position, Mathf.Clamp01(f));
	}
}
