// Extracted from Monolith
public class PortObject : ScaleObject
{
	public GameObject on;

	public GameObject off;

	public GameObject faded;

	private bool isOn = true;

	private float fadeTimer;

	private void Start()
	{
		fadeTimer = CInterfaceManager.instance.closedDestroyedFadedDelay;
	}

	public void SetState(bool isOn)
	{
		on.SetActive(isOn);
		off.SetActive(!isOn);
		if (isOn || this.isOn)
		{
			faded.SetActive(value: false);
			fadeTimer = CInterfaceManager.instance.closedDestroyedFadedDelay;
		}
		this.isOn = isOn;
	}

	private void Update()
	{
		if (!isOn && fadeTimer > 0f)
		{
			fadeTimer -= Time.deltaTime;
			if (fadeTimer <= 0f)
			{
				on.SetActive(value: false);
				off.SetActive(value: false);
				faded.SetActive(value: true);
			}
		}
	}
}
