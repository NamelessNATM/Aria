// Extracted from Monolith
public class UISoundVolume : MonoBehaviour
{
	private UISlider mSlider;

	private void Awake()
	{
		mSlider = GetComponent<UISlider>();
		mSlider.value = NGUITools.soundVolume;
		EventDelegate.Add(mSlider.onChange, OnChange);
	}

	private void OnChange()
	{
		NGUITools.soundVolume = UISlider.current.value;
	}
}
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Table")]
