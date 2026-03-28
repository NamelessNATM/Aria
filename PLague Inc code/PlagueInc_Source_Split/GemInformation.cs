// Extracted from Monolith
public class GemInformation : MonoBehaviour
{
	public UILabel abilityName;

	public UILabel abilityDescription;

	public UILabel abilityCost;

	public UISprite abilityIcon;

	public UISprite abilityBackground;

	public UITexture abilityCustomIcon;

	private GemAbility gem;

	private void OnEnable()
	{
		if (gem != null && !string.IsNullOrEmpty(gem.name))
		{
			int cost = gem.cost;
			abilityName.text = CLocalisationManager.GetText(gem.name);
			if ((bool)abilityDescription)
			{
				abilityDescription.text = CLocalisationManager.GetText(gem.description).Replace("%s", cost.ToString());
			}
		}
	}

	public void SetGem(GemAbility g)
	{
		gem = g;
		int cost = g.cost;
		abilityName.text = CLocalisationManager.GetText(g.name);
		if ((bool)abilityDescription)
		{
			abilityDescription.text = CLocalisationManager.GetText(g.description).Replace("%s", cost.ToString());
		}
		abilityCost.text = cost.ToString();
		NGUITools.SetActive(abilityIcon.gameObject, state: true);
		NGUITools.SetActive(abilityCustomIcon.gameObject, state: false);
		abilityIcon.spriteName = g.icon;
	}

	public void UpdateCost()
	{
		abilityCost.text = gem.cost.ToString();
	}
}
