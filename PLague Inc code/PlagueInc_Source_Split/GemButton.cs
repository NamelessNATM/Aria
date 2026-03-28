// Extracted from Monolith
public class GemButton : MonoBehaviour
{
	public UILabel shortcutKey;

	public UIImageButton button;

	public UISprite icon;

	public UITexture customIcon;

	public Cooldown cooldown;

	public UISprite keyBackground;

	public GameObject highlight;

	public float cooldownTime;

	public string gemType;

	private Material customIconMaterialCopy;

	private bool useAlpha;

	public int Cost { get; private set; }

	private void Awake()
	{
		cooldown.gameObject.SetActive(value: false);
	}

	public void SetAbility(string type, GemAbility ga, float cooldownSeconds = 0f, string key = "")
	{
		shortcutKey.text = key;
		cooldownTime = cooldownSeconds;
		gemType = type;
		Cost = ga.cost;
		NGUITools.SetActive(customIcon.gameObject, state: false);
		NGUITools.SetActive(icon.gameObject, state: true);
		icon.spriteName = ga.icon;
		highlight.SetActive(value: false);
	}

	public void DoAbility()
	{
		button.isEnabled = false;
		if (cooldownTime > 0f)
		{
			cooldown.SetCooldownTime(cooldownTime);
			cooldown.gameObject.SetActive(value: true);
			StartCoroutine(ReactivateAbility());
		}
	}

	public void IsActive(bool state)
	{
		button.isEnabled = state;
	}

	private IEnumerator ReactivateAbility()
	{
		yield return new WaitForSeconds(cooldownTime);
		cooldown.gameObject.SetActive(value: false);
		button.isEnabled = true;
	}
}
