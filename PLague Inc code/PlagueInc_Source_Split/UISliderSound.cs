// Extracted from Monolith
public class UISliderSound : MonoBehaviour
{
	private UISlider attachedSlider;

	private float lastValue;

	private bool firstPlay = true;

	private CSoundManager soundManager;

	private void Awake()
	{
		soundManager = GameObject.Find("SoundManager").GetComponent<CSoundManager>();
		attachedSlider = base.gameObject.GetComponent<UISlider>();
		lastValue = attachedSlider.value;
		EventDelegate.Add(attachedSlider.onChange, PlaySound);
		firstPlay = true;
	}

	private void PlaySound()
	{
		if (!firstPlay)
		{
			if (attachedSlider.value > lastValue)
			{
				soundManager.PlaySFX("frontend_increase");
			}
			else
			{
				soundManager.PlaySFX("frontend_decrease");
			}
			lastValue = attachedSlider.value;
		}
		firstPlay = false;
	}
}
