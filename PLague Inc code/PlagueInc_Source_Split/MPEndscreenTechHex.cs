// Extracted from Monolith
public class MPEndscreenTechHex : MonoBehaviour
{
	public UILabel techName;

	public UILabel techDate;

	public UISprite background;

	public UISprite icon;

	public UITexture customIcon;

	public UISprite overlay;

	public UITexture customOverlay;

	public UISprite number;

	private Material customIconMaterialCopy;

	private Material customOverlayMaterialCopy;

	private static string iconSuffix = "_0";

	public void SetTechEmpty(Disease disease)
	{
		background.spriteName = "Hex_Evolved";
		NGUITools.SetActive(icon.gameObject, state: false);
		NGUITools.SetActive(overlay.gameObject, state: false);
		NGUITools.SetActive(number.gameObject, state: false);
		NGUITools.SetActive(customIcon.gameObject, state: false);
		NGUITools.SetActive(customOverlay.gameObject, state: false);
		NGUITools.SetActive(techName.gameObject, state: false);
		NGUITools.SetActive(techDate.gameObject, state: false);
	}

	public void SetHistory(History history, bool isMyDisease)
	{
		if (history is TechHistory)
		{
			SetTechnology(history as TechHistory, isMyDisease);
		}
		else if (history is AbilityHistory)
		{
			SetAbility(history as AbilityHistory, isMyDisease);
		}
	}

	public void SetTechnology(TechHistory history, bool isMyDisease)
	{
		Technology technology = history.disease.GetTechnology(history.id);
		NGUITools.SetActive(techName.gameObject, state: true);
		string empty = string.Empty;
		empty = ((!history.evolved) ? CLocalisationManager.GetText("MP_Evolution_History_Devolved").Replace("%s", CLocalisationManager.GetText(technology.name)) : CLocalisationManager.GetText(technology.name));
		techName.text = empty;
		NGUITools.SetActive(techDate.gameObject, state: true);
		techDate.text = history.turn + " " + CLocalisationManager.GetText("IG_Days");
		if (history.evolved)
		{
			background.spriteName = ((!isMyDisease) ? "Hex_Evolved_Pota_Humans" : "Hex_Evolved");
		}
		else
		{
			background.spriteName = ((!isMyDisease) ? "MP_Hex_Devolve_P2" : "MP_Hex_Devolve_P1");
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
			customIcon.material.SetFloat("_MaskInvert", 1f);
		}
		else
		{
			NGUITools.SetActive(customIcon.gameObject, state: false);
			NGUITools.SetActive(icon.gameObject, state: true);
			icon.spriteName = technology.baseGraphic + iconSuffix;
		}
		string text = technology.GetNumber();
		NGUITools.SetActive(number.gameObject, text != null);
		if (text != null)
		{
			number.spriteName = text;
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
			text = technology.GetOverlay();
			NGUITools.SetActive(overlay.gameObject, text != null);
			NGUITools.SetActive(customOverlay.gameObject, state: false);
			if (text != null)
			{
				overlay.spriteName = text + iconSuffix;
			}
		}
	}

	public void SetAbility(AbilityHistory history, bool isMyDisease)
	{
		ActiveAbility activeAbility = CGameManager.game.Abilities[history.ability];
		NGUITools.SetActive(techName.gameObject, state: true);
		techName.text = CLocalisationManager.GetText("MP_Evolution_History_Used").Replace("%s", CLocalisationManager.GetText(activeAbility.aaTitle));
		NGUITools.SetActive(techDate.gameObject, state: true);
		techDate.text = history.turn + " " + CLocalisationManager.GetText("IG_Days");
		background.spriteName = ((!isMyDisease) ? "MP_AA_Tech_P2" : "MP_AA_Tech_P1");
		NGUITools.SetActive(customIcon.gameObject, state: false);
		NGUITools.SetActive(icon.gameObject, state: true);
		icon.spriteName = activeAbility.aaGraphicPc + iconSuffix;
		NGUITools.SetActive(number.gameObject, state: false);
		NGUITools.SetActive(overlay.gameObject, state: false);
		NGUITools.SetActive(customOverlay.gameObject, state: false);
	}
}
