// Extracted from Monolith
public class HighlightUI : MonoBehaviour
{
	private TweenAlpha tween;

	private void Awake()
	{
		tween = GetComponent<TweenAlpha>();
		if (tween != null)
		{
		}
		base.gameObject.SetActive(value: false);
	}
}
