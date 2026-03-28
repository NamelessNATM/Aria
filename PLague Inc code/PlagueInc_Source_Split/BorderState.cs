// Extracted from Monolith
	public enum BorderState
	{
		Open,
		Closed
	}

	[Tooltip("The naming scheme of the localisation tags for these tooltips, where {0} will be replaced with border type and {1} will be replaced with open/closed.")]
	public string localisationTagFormat;

	public BorderType type;

	public GameObject closedIcon;

	public override bool Refresh()
	{
		BorderState borderState = (closedIcon.activeSelf ? BorderState.Closed : BorderState.Open);
		LocalisationTag = string.Format(localisationTagFormat, type.ToString(), borderState.ToString());
		return true;
	}
}
