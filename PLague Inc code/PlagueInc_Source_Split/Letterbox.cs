// Extracted from Monolith
public class Letterbox : MonoBehaviour
{
	public Vector2 targetAspect;

	public Camera[] cameras;

	private float lastWidth;

	private float lastHeight;

	private void Awake()
	{
		Resize();
	}

	private void Resize()
	{
		float num = targetAspect.x / targetAspect.y;
		float num2 = (float)Screen.width * 1f / (float)Screen.height;
		lastWidth = Screen.width;
		lastHeight = Screen.height;
		float num3 = num2 / num;
		Rect rect = new Rect(0f, 0f, 1f, 1f);
		if (num3 < 1f)
		{
			rect.height = num3;
			rect.y = (1f - num3) / 2f;
		}
		else
		{
			num3 = (rect.width = 1f / num3);
			rect.x = (1f - num3) / 2f;
		}
		for (int i = 0; i < cameras.Length; i++)
		{
			cameras[i].rect = rect;
		}
	}

	private void Update()
	{
		if (lastWidth != (float)Screen.width || lastHeight != (float)Screen.height)
		{
			Resize();
		}
	}
}
[Serializable]
