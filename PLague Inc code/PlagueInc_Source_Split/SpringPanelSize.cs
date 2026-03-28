// Extracted from Monolith
public class SpringPanelSize : MonoBehaviour
{
	public delegate void OnFinished();

	public Vector4 target = Vector4.zero;

	public float strength = 10f;

	public OnFinished onFinished;

	private UIPanel mPanel;

	private float mThreshold;

	private UIDraggablePanel mDrag;

	private void Start()
	{
		mPanel = GetComponent<UIPanel>();
		mDrag = GetComponent<UIDraggablePanel>();
	}

	private void Update()
	{
		float deltaTime = RealTime.deltaTime;
		Vector4 clipRange = mPanel.clipRange;
		if (mThreshold == 0f)
		{
			mThreshold = (target - clipRange).magnitude * 0.005f;
			mThreshold = Mathf.Max(mThreshold, 1E-05f);
		}
		bool flag = false;
		Vector4 vector = Vector4.Lerp(clipRange, target, NGUIMath.SpringLerp(strength, deltaTime));
		if (mThreshold >= Vector4.Magnitude(vector - target))
		{
			vector = target;
			base.enabled = false;
			flag = true;
		}
		mPanel.clipRange = vector;
		if (mDrag != null)
		{
			mDrag.UpdateScrollbars(recalculateBounds: false);
		}
		if (flag && onFinished != null)
		{
			onFinished();
		}
	}

	public static SpringPanelSize Begin(GameObject go, Vector4 clip, float strength)
	{
		SpringPanelSize springPanelSize = go.GetComponent<SpringPanelSize>();
		if (springPanelSize == null)
		{
			springPanelSize = go.AddComponent<SpringPanelSize>();
		}
		springPanelSize.target = clip;
		springPanelSize.strength = strength;
		springPanelSize.onFinished = null;
		springPanelSize.mThreshold = 0f;
		springPanelSize.enabled = true;
		return springPanelSize;
	}
}
