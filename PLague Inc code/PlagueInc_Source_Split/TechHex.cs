// Extracted from Monolith
public class TechHex : MonoBehaviour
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

	public UISprite p2Researched;

	public Animator timerAnimator;

	public bool visible;

	internal CTechTreeSubScreen techScreen;

	public Color expensiveIconColor;

	private Material customIconMaterialCopy;

	private Material customOverlayMaterialCopy;

	private Color baseIconColor;

	private bool playAnim;

	private bool stopAnim;

	private Action<Technology> onEvolveEnd;

	private void Awake()
	{
		if ((bool)icon)
		{
			baseIconColor = icon.color;
		}
	}

	private void OnDisable()
	{
		StopAllCoroutines();
		ForceStopAnim();
	}

	public void SetTechEmpty(Disease disease)
	{
		if ((bool)background)
		{
			if (disease == CGameManager.game.GetMyDisease())
			{
				background.spriteName = CGameManager.GetDiseaseTechBackground(disease.diseaseType, isResearched: true);
			}
			else if (disease == CGameManager.game.GetTheirDisease())
			{
				background.spriteName = "Hex_Evolved_Pota_Humans";
			}
		}
		NGUITools.SetActive(icon.gameObject, state: false);
		NGUITools.SetActive(overlay.gameObject, state: false);
		NGUITools.SetActive(number.gameObject, state: false);
		NGUITools.SetActive(customIcon.gameObject, state: false);
		NGUITools.SetActive(customOverlay.gameObject, state: false);
		if (p2Researched != null)
		{
			NGUITools.SetActive(p2Researched.gameObject, state: false);
		}
	}

	public void SetTech(Disease d, Technology technology, bool researched, bool canAfford)
	{
		this.technology = technology;
		RefreshForCoreDisease(d, researched, canAfford);
	}

	public void SetTechCoop(Disease d, Technology technology, bool researched, bool otherResearched, bool canAfford)
	{
		this.technology = technology;
		RefreshForCoreDisease(d, researched, canAfford);
		RefreshForOtherDisease(otherResearched);
	}

	private void RefreshForCoreDisease(Disease d, bool researched, bool canAfford)
	{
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
			if (d == CGameManager.game.GetMyDisease())
			{
				background.spriteName = CGameManager.GetTechBackground(technology.techHexType, researched);
			}
			else if (d == CGameManager.game.GetTheirDisease())
			{
				background.spriteName = ((!researched) ? "Hex_Unevolved_Pota_Humans" : "Hex_Evolved_Pota_Humans");
			}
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
		if (p2Researched != null)
		{
			NGUITools.SetActive(p2Researched.gameObject, state: false);
		}
	}

	private void RefreshForOtherDisease(bool isResearched)
	{
		NGUITools.SetActive(p2Researched.gameObject, isResearched);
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
		NGUITools.SetActive(p2Researched.gameObject, state: false);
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
			techScreen.TechSelected(technology, this);
		}
	}

	public void StartEvolveAnim()
	{
		if (base.gameObject.activeInHierarchy)
		{
			StartCoroutine(CoStartEvolveAnim());
		}
	}

	private IEnumerator CoStartEvolveAnim()
	{
		playAnim = true;
		stopAnim = false;
		if (timerAnimator != null)
		{
			timerAnimator.SetTrigger("Cooldown");
		}
		yield return new WaitForSeconds(0.2f);
		if (stopAnim)
		{
			ForceStopAnim();
		}
		else
		{
			playAnim = false;
		}
	}

	public void StopEvolveAnim(Action<Technology> onEvolveEnd)
	{
		this.onEvolveEnd = onEvolveEnd;
		stopAnim = true;
		if (!playAnim)
		{
			ForceStopAnim();
		}
		else
		{
			playAnim = false;
		}
	}

	public void ForceStopAnim()
	{
		playAnim = false;
		stopAnim = false;
		if (timerAnimator != null)
		{
			timerAnimator.SetTrigger("Default");
		}
		if (onEvolveEnd != null)
		{
			onEvolveEnd(technology);
		}
	}
}
