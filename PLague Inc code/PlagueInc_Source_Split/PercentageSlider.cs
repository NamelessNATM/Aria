// Extracted from Monolith
public class PercentageSlider : MonoBehaviour
{
	public UISlider slider;

	public UILabel text;

	public void SetValue(float factor)
	{
		factor = Mathf.Clamp(factor, 0f, 1f);
		slider.value = factor;
		text.text = Mathf.CeilToInt(factor * 100f) + "%";
	}
}
