// Extracted from Monolith
public class TooltipHUDContextExpand : TooltipActionKeyObject
{
	public CHUDContextSubScreen screen;

	[Header("World Panel")]
	[Tooltip("Action Manager action for opening the world screen")]
	public string worldAction;

	public string worldLocalisationTag;

	[Header("Country Panel")]
	[Tooltip("Action Manager action for opening the country screen")]
	public string countryAction;

	public string countryLocalisationTag;

	public void Start()
	{
		screen.StateChanged += StateChanged;
	}

	public void OnDestroy()
	{
		screen.StateChanged -= StateChanged;
	}

	public void StateChanged(CHUDContextSubScreen.ContextState state)
	{
		switch (state)
		{
		case CHUDContextSubScreen.ContextState.World:
			LocalisationTag = worldLocalisationTag;
			actionName = worldAction;
			break;
		case CHUDContextSubScreen.ContextState.Country:
			LocalisationTag = countryLocalisationTag;
			actionName = countryAction;
			Variables["country"] = screen.Country.name;
			break;
		}
	}
}
