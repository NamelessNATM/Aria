// Extracted from Monolith
public class MPTechHex : MonoBehaviour
{
	internal Technology technology;

	public UISprite background;

	public UISprite expensiveBackground;

	public UISprite futureBackground;

	public UISprite icon;

	public UITexture customIcon;

	public UISprite overlay;

	public UITexture customOverlay;

	public UISprite number;

	public UISprite selected;

	public bool visible;

	internal CTechTreeSubScreen techScreen;

	public Color expensiveIconColor;

	private Material customIconMaterialCopy;

	private Material customOverlayMaterialCopy;

	private Color baseIconColor;

	private void Awake()
	{
		if ((bool)icon)
		{
			baseIconColor = icon.color;
		}
	}

	public void SetTechEmpty(Disease disease)
	{
		if ((bool)background)
		{
			NGUITools.SetActive(background.gameObject, state: true);
			background.spriteName = CGameManager.GetDiseaseTechBackground(disease.diseaseType, isResearched: true);
		}
		NGUITools.SetActive(icon.gameObject, state: false);
		NGUITools.SetActive(overlay.gameObject, state: false);
		NGUITools.SetActive(number.gameObject, state: false);
		NGUITools.SetActive(customIcon.gameObject, state: false);
		NGUITools.SetActive(customOverlay.gameObject, state: false);
	}

	public void SetTech(Disease disease, int playerId, Technology technology, bool researched, bool canAfford)
	{
		this.technology = technology;
		NGUITools.SetActive(base.gameObject, state: true);
		if ((bool)background)
		{
			NGUITools.SetActive(background.gameObject, canAfford || researched);
		}
		if ((bool)expensiveBackground)
		{
			NGUITools.SetActive(expensiveBackground.gameObject, !canAfford && !researched);
		}
		if ((bool)futureBackground)
		{
			NGUITools.SetActive(futureBackground.gameObject, state: false);
		}
		visible = true;
		string text = ((!researched) ? string.Empty : "_0");
		if ((bool)background)
		{
			background.spriteName = ((playerId != 0) ? "Hex_Evolved_Pota_Humans" : "Hex_Evolved");
		}
		if (technology.customGraphic != null)
		{
			NGUITools.SetActive(customIcon.gameObject, state: true);
			NGUITools.SetActive(icon.gameObject, state: false);
			if (!customIconMaterialCopy)
			{
				customIconMaterialCopy = new Material(customIcon.material);
				customIcon.material = customIconMaterialCopy;
			}
			customIcon.mainTexture = technology.customGraphic;
			customIcon.color = ((researched || canAfford) ? baseIconColor : expensiveIconColor);
			customIcon.material.SetFloat("_MaskInvert", researched ? 1 : 0);
		}
		else
		{
			NGUITools.SetActive(customIcon.gameObject, state: false);
			NGUITools.SetActive(icon.gameObject, state: true);
			icon.spriteName = technology.baseGraphic + text;
			icon.color = ((researched || canAfford) ? baseIconColor : expensiveIconColor);
		}
		string text2 = technology.GetNumber();
		NGUITools.SetActive(number.gameObject, text2 != null);
		if (text2 != null)
		{
			number.spriteName = text2;
		}
		if (technology.customOverlay != null)
		{
			NGUITools.SetActive(overlay.gameObject, state: false);
			NGUITools.SetActive(customOverlay.gameObject, state: true);
			if (!customOverlayMaterialCopy)
			{
				customOverlayMaterialCopy = new Material(customIcon.material);
				customOverlay.material = customOverlayMaterialCopy;
			}
			customOverlay.mainTexture = technology.customOverlay;
		}
		else
		{
			text2 = technology.GetOverlay();
			NGUITools.SetActive(overlay.gameObject, text2 != null);
			NGUITools.SetActive(customOverlay.gameObject, state: false);
			if (text2 != null)
			{
				overlay.spriteName = text2 + text;
			}
		}
		if (!researched && !canAfford)
		{
			number.alpha = 0.5f;
		}
		else
		{
			number.alpha = 1f;
		}
	}

	public void SetAlmostAvailable()
	{
		base.gameObject.SetActive(value: true);
		icon.gameObject.SetActive(value: false);
		overlay.gameObject.SetActive(value: false);
		customIcon.gameObject.SetActive(value: false);
		customOverlay.gameObject.SetActive(value: false);
		number.gameObject.SetActive(value: false);
		if ((bool)selected)
		{
			NGUITools.SetActive(selected.gameObject, state: false);
		}
		if ((bool)background)
		{
			NGUITools.SetActive(background.gameObject, state: false);
		}
		if ((bool)expensiveBackground)
		{
			NGUITools.SetActive(expensiveBackground.gameObject, state: false);
		}
		if ((bool)futureBackground)
		{
			NGUITools.SetActive(futureBackground.gameObject, state: true);
		}
	}

	public void SetSelected(bool b)
	{
		if ((bool)selected)
		{
			NGUITools.SetActive(selected.gameObject, b);
		}
	}

	public void SetVisibility(bool isVisible)
	{
		base.gameObject.SetActive(isVisible);
		visible = isVisible;
	}

	public void OnClick()
	{
		if (visible)
		{
			techScreen.TechSelected(technology);
		}
	}
}
