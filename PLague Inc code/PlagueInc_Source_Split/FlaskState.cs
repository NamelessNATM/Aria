// Extracted from Monolith
	public enum FlaskState
	{
		Active,
		Potential,
		Destroyed
	}

	private static Dictionary<string, FlaskState> spriteNames = new Dictionary<string, FlaskState>
	{
		{
			"CureBeaker_Active",
			FlaskState.Active
		},
		{
			"CureBeaker_Potential",
			FlaskState.Potential
		},
		{
			"CureBeaker_Destroyed",
			FlaskState.Destroyed
		}
	};

	[Tooltip("The naming scheme of the localisation tags for these tooltips, where {0} will be replaced with Active / Potential / Destroyed.")]
	public string localisationgTagFormat = "IG_MouseOver_Help_CureBeaker_{0}";

	public UISprite icon;

	public override bool Refresh()
	{
		FlaskState flaskState = spriteNames[icon.spriteName];
		LocalisationTag = string.Format(localisationgTagFormat, flaskState.ToString());
		return true;
	}
}
