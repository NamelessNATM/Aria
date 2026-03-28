// Extracted from Monolith
public class NecroaReanimateDisplay : ScaleObject
{
	private static List<NecroaReanimateDisplay> displayBuffer = new List<NecroaReanimateDisplay>();

	public UIPanel panel;

	public UILabel number;

	private float timer;

	public static NecroaReanimateDisplay CreateDisplay()
	{
		if (displayBuffer.Count > 0)
		{
			NecroaReanimateDisplay result = displayBuffer[0];
			displayBuffer.RemoveAt(0);
			return result;
		}
		return null;
	}

	public static void BufferDisplay(NecroaReanimateDisplay display)
	{
		display.panel.alpha = 0f;
		display.enabled = false;
		display.gameObject.SetActive(value: false);
		displayBuffer.Add(display);
	}

	public void StartDisplay(long num, Vector3 pos)
	{
		base.transform.position = pos;
		number.text = num.ToString();
		timer = 1.5f;
		panel.alpha = 1f;
		base.enabled = true;
		base.gameObject.SetActive(value: true);
	}

	private void Update()
	{
		timer -= Time.deltaTime;
		if (timer <= 0f)
		{
			BufferDisplay(this);
			return;
		}
		if (timer < 0.5f)
		{
			panel.alpha = timer / 0.5f;
		}
		Vector3 position = base.transform.position;
		position.z -= Time.deltaTime;
		base.transform.position = position;
		base.transform.rotation = CInterfaceManager.instance.mpWorldCamera.transform.rotation;
	}
}
