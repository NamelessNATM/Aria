// Extracted from Monolith
public class AbilityButton : MonoBehaviour
{
	public UILabel shortcutKey;

	public UIImageButton button;

	public UISprite icon;

	public UITexture customIcon;

	public Cooldown cooldown;

	public UISprite keyBackground;

	public UILabel cost;

	public GameObject highlight;

	public float cooldownTime;

	[HideInInspector]
	public ActiveAbility ability;

	[HideInInspector]
	public EAbilityType abilityType;

	private Material customIconMaterialCopy;

	private void Awake()
	{
		cooldown.gameObject.SetActive(value: false);
	}

	public void SetAbility(EAbilityType type, ActiveAbility aa, float cooldownSeconds = 0f, string key = "")
	{
		ability = aa;
		abilityType = type;
		cooldownTime = cooldownSeconds;
		shortcutKey.text = key;
		RefreshCost();
		if (aa.customGraphic != null)
		{
			NGUITools.SetActive(customIcon.gameObject, state: true);
			NGUITools.SetActive(icon.gameObject, state: false);
			if (!customIconMaterialCopy)
			{
				customIconMaterialCopy = new Material(customIcon.material);
				customIcon.material = customIconMaterialCopy;
			}
			customIcon.mainTexture = aa.customGraphic;
			customIcon.material.SetFloat("_MaskInvert", 0f);
		}
		else
		{
			NGUITools.SetActive(customIcon.gameObject, state: false);
			NGUITools.SetActive(icon.gameObject, state: true);
			icon.spriteName = aa.aaGraphicPc;
		}
		button.normalSprite = aa.aaNormalPc;
		button.hoverSprite = aa.aaHoverPc;
		button.pressedSprite = aa.aaClickedPc;
		button.disabledSprite = aa.aaDisabledPc;
		keyBackground.spriteName = aa.aaKeyPc;
		highlight.SetActive(value: false);
	}

	public void DoAbility()
	{
		RefreshCost();
		if (cooldownTime > 0f)
		{
			button.isEnabled = false;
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

	public void RefreshCost()
	{
		if (cost != null)
		{
			cost.text = CGameManager.GetActiveAbilityCost(abilityType, CGameManager.localPlayerInfo.disease).ToString();
		}
	}
}
