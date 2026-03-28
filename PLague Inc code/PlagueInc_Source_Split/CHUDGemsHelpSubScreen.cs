// Extracted from Monolith
public class CHUDGemsHelpSubScreen : IGameSubScreen
{
	public delegate void OnClose();

	public UIButton close;

	public OnClose onClose;

	public UITable abilityParent;

	public GemInformation abilityTemplate;

	public UILabel abilityTitle;

	private List<GemInformation> abilities = new List<GemInformation>();

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(close.onClick, OnMessageClose);
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			abilityParent.Reposition();
			abilityTitle.text = CLocalisationManager.GetText("MP_Gems_Help_Title");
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
		UnityEngine.Debug.Log("CLOSE ME");
		gameScreen.HideSubScreen("popup");
		if (onClose != null)
		{
			onClose();
		}
	}

	public void AddGem(GemAbility g)
	{
		GemInformation component = NGUITools.AddChild(abilityParent.gameObject, abilityTemplate.gameObject).GetComponent<GemInformation>();
		component.SetGem(g);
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
