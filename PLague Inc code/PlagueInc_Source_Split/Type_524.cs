// Extracted from Monolith
	public enum Type
	{
		Land,
		Sea,
		Air
	}

	public Type type;

	public UISprite boarderIcon;

	public UISprite boarderClosed;

	private Country _country;

	public Country Country
	{
		get
		{
			return _country;
		}
		set
		{
			_country = value;
			Refresh();
		}
	}

	public void Refresh()
	{
		base.gameObject.SetActive(Country != null);
		if (Country != null)
		{
			bool flag = false;
			bool flag2 = true;
			if (type == Type.Land)
			{
				flag = true;
				flag2 = Country.borderStatus;
			}
			else if (type == Type.Sea)
			{
				flag = Country.hasPorts;
				flag2 = Country.portStatus;
			}
			else if (type == Type.Air)
			{
				flag = Country.hasAirport;
				flag2 = Country.airportStatus;
			}
			boarderIcon.gameObject.SetActive(flag);
			boarderClosed.gameObject.SetActive(!flag2 && flag);
		}
	}
}
