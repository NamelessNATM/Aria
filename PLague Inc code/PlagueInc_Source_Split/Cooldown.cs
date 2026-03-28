// Extracted from Monolith
public class Cooldown : MonoBehaviour
{
	public UISprite sprite;

	private float delta;

	private void Awake()
	{
		base.gameObject.SetActive(value: false);
	}

	private void Update()
	{
		sprite.fillAmount -= CGameManager.game.DeltaGameTime * delta;
		if (sprite.fillAmount <= 0f)
		{
			base.gameObject.SetActive(value: false);
		}
	}

	public void SetCooldownTime(float time)
	{
		sprite.fillAmount = 1f;
		delta = 1f / time;
		base.gameObject.SetActive(value: true);
	}

	public bool IsOnCooldown()
	{
		return base.gameObject.activeSelf;
	}
}
