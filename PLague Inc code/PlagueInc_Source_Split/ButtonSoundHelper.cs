// Extracted from Monolith
public class ButtonSoundHelper : MonoBehaviour
{
	private void Awake()
	{
		UIPlaySound component = base.gameObject.GetComponent<UIPlaySound>();
		if (component != null)
		{
			CSoundManager.instance.uiButtonSound.Add(component);
			component.volume = CSoundManager.instance.SFXVolume;
		}
	}
}
