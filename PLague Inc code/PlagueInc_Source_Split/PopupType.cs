// Extracted from Monolith
	public enum PopupType
	{
		Default,
		Warning
	}

	public string icon;

	public string date;

	public Disease[] diseases;

	public Country[] countries;

	public PopupType popupType;

	public ParameterisedString title;

	public ParameterisedString message;

	public Disease disease => (diseases == null || diseases.Length <= 0) ? null : diseases[0];

	public Country country => (countries == null || countries.Length <= 0) ? null : countries[0];

	public PopupMessage(string icon, ParameterisedString title, string date, ParameterisedString message, Disease disease, Country country = null, PopupType popupType = PopupType.Default)
	{
		this.icon = ((!string.IsNullOrEmpty(icon)) ? icon : "popup_news");
		this.title = title;
		this.date = date;
		this.message = message;
		diseases = new Disease[1] { disease };
		countries = new Country[1] { country };
		this.popupType = popupType;
	}

	public PopupMessage(string icon, ParameterisedString title, string date, ParameterisedString message, Disease[] diseases, Country[] countries = null, PopupType popupType = PopupType.Default)
	{
		this.icon = ((!string.IsNullOrEmpty(icon)) ? icon : "popup_news");
		this.title = title;
		this.date = date;
		this.message = message;
		this.diseases = diseases;
		this.countries = countries;
		this.popupType = popupType;
	}
}
