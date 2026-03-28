// Extracted from Monolith
public class AbilityInformation : MonoBehaviour
{
	public UILabel abilityName;

	public UILabel abilityDescription;

	public UILabel abilityCost;

	public UISprite abilityIcon;

	public UISprite abilityBackground;

	public UITexture abilityCustomIcon;

	private EAbilityType type;

	private ActiveAbility ability;

	private void OnEnable()
	{
		if (ability != null && !string.IsNullOrEmpty(ability.aaTitle))
		{
			int activeAbilityCost = CGameManager.GetActiveAbilityCost(type, CGameManager.localPlayerInfo.disease);
			abilityName.text = CLocalisationManager.GetText(ability.aaTitle);
			abilityDescription.text = CLocalisationManager.GetText(ability.aaDescription).Replace("%s", activeAbilityCost.ToString());
		}
	}

	public void SetAbility(EAbilityType at, ActiveAbility aa)
	{
		type = at;
		ability = aa;
		int activeAbilityCost = CGameManager.GetActiveAbilityCost(type, CGameManager.localPlayerInfo.disease);
		abilityName.text = CLocalisationManager.GetText(ability.aaTitle);
		abilityDescription.text = CLocalisationManager.GetText(ability.aaDescription).Replace("%s", activeAbilityCost.ToString());
		abilityCost.text = activeAbilityCost.ToString();
		if ((bool)aa.customGraphic)
		{
			NGUITools.SetActive(abilityIcon.gameObject, state: false);
			NGUITools.SetActive(abilityCustomIcon.gameObject, state: true);
			abilityCustomIcon.mainTexture = aa.customGraphic;
		}
		else
		{
			NGUITools.SetActive(abilityIcon.gameObject, state: true);
			NGUITools.SetActive(abilityCustomIcon.gameObject, state: false);
			abilityIcon.spriteName = aa.aaGraphicPc;
		}
		abilityBackground.spriteName = aa.aaNormalPc;
	}

	public void UpdateCost()
	{
		abilityCost.text = CGameManager.GetActiveAbilityCost(type, CGameManager.localPlayerInfo.disease).ToString();
	}
}
