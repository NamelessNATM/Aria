// Extracted from Monolith
public class AlphaPanel : MonoBehaviour
{
	private UIPanel panel;

	public float alpha
	{
		get
		{
			return panel.alpha;
		}
		set
		{
			panel.alpha = Mathf.Clamp01(value);
		}
	}

	private void Awake()
	{
		panel = GetComponent<UIPanel>();
	}
}
