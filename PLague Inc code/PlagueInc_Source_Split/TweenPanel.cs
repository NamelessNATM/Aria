// Extracted from Monolith
public class TweenPanel : MonoBehaviour
{
	public float from = 1f;

	public float to = 1f;

	public float time = 1f;

	private float tick;

	public UIPanel mPanel;

	private void Awake()
	{
		mPanel = GetComponent<UIPanel>();
		base.enabled = false;
	}

	private void Update()
	{
		tick = Mathf.Max(tick + Time.deltaTime, time);
		float num = tick / time;
		mPanel.alpha = Mathf.Lerp(from, to, num);
		if (num >= 1f)
		{
			base.enabled = false;
		}
	}

	public void Start()
	{
		if (!(mPanel == null))
		{
			if (time == 0f)
			{
				mPanel.alpha = to;
			}
			else
			{
				base.enabled = true;
			}
		}
	}
}
[AddComponentMenu("NGUI/Tween/Tween Position")]
