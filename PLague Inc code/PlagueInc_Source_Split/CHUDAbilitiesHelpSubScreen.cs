// Extracted from Monolith
public class CHUDAbilitiesHelpSubScreen : IGameSubScreen
{
	public delegate void OnClose();

	public UIButton close;

	public OnClose onClose;

	public UITable abilityParent;

	public AbilityInformation abilityTemplate;

	public UILabel abilityTitle;

	public GameObject controllerClose;

	public UISprite controllerGlyph;

	private List<AbilityInformation> abilities = new List<AbilityInformation>();

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(close.onClick, OnMessageClose);
	}

	public void Update()
	{
		if (!(controllerClose == null) && !(controllerGlyph == null))
		{
			CSteamControllerManager instance = CSteamControllerManager.instance;
			if (instance.controllerActive && instance.GetGlyphNames(ESteamControllerDigitalAction.main_back_deselect, out var names, smallerVersion: true) > 0)
			{
				controllerGlyph.spriteName = names[0];
				close.gameObject.SetActive(value: false);
				controllerClose.SetActive(value: true);
			}
			else
			{
				controllerClose.SetActive(value: false);
				close.gameObject.SetActive(value: true);
			}
		}
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			abilityParent.Reposition();
			if (CGameManager.localPlayerInfo.disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
			{
				abilityTitle.text = CLocalisationManager.GetText("IG_Simian_Help_Box_Title");
			}
			else
			{
				abilityTitle.text = CLocalisationManager.GetText("IG_Necroa_Help_Box_Title");
			}
			for (int i = 0; i < abilities.Count; i++)
			{
				abilities[i].UpdateCost();
			}
		}
	}

	public override void Setup()
	{
		base.Setup();
		Cleanup();
	}

	private void OnMessageClose()
	{
		gameScreen.HideSubScreen("popup");
		if (onClose != null)
		{
			onClose();
		}
	}

	public void AddAbility(EAbilityType type, ActiveAbility aa)
	{
		AbilityInformation component = NGUITools.AddChild(abilityParent.gameObject, abilityTemplate.gameObject).GetComponent<AbilityInformation>();
		component.SetAbility(type, aa);
		abilities.Add(component);
		abilityParent.Reposition();
	}

	public void Cleanup()
	{
		while (abilities.Count > 0)
		{
			UnityEngine.Object.Destroy(abilities[0].gameObject);
			abilities.RemoveAt(0);
		}
	}
}
