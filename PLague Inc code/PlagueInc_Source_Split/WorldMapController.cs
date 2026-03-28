// Extracted from Monolith
public class WorldMapController : MonoBehaviour
{
	public static WorldMapController instance;

	private List<CountryView> countries;

	private void Awake()
	{
		instance = this;
		countries = new List<CountryView>();
		for (int i = 0; i < base.transform.childCount; i++)
		{
			countries.Add(base.transform.GetChild(i).GetComponent<CountryView>());
		}
	}

	public void SetSelectedCountry(string countryID)
	{
		SetSelectedCountry(countries.Find((CountryView c) => c.name == countryID));
	}

	public void SetSelectedCountry(CountryView cv = null)
	{
		SetSelectedCountry(cv, CountryView.EOverlayState.SELECTED);
	}

	public void SetSelectedCountry(CountryView cv, CountryView.EOverlayState overlayState)
	{
		switch (overlayState)
		{
		case CountryView.EOverlayState.P2:
			CInterfaceManager.instance.P2SelectedCountryView = cv;
			break;
		case CountryView.EOverlayState.P2_INTENT:
			CInterfaceManager.instance.P2IntentSelectedCountryView = cv;
			break;
		default:
			CInterfaceManager.instance.SelectedCountryView = cv;
			break;
		}
		for (int i = 0; i < countries.Count; i++)
		{
			CountryView countryView = countries[i];
			if (countryView == CInterfaceManager.instance.P2SelectedCountryView)
			{
				CInterfaceManager.instance.SetCountryHighlight(countryView, CountryView.EOverlayState.P2);
			}
			else if (countryView == CInterfaceManager.instance.P2IntentSelectedCountryView)
			{
				CInterfaceManager.instance.SetCountryHighlight(countryView, CountryView.EOverlayState.P2_INTENT);
			}
			else if (countryView == CInterfaceManager.instance.SelectedCountryView)
			{
				CInterfaceManager.instance.SetCountryHighlight(countryView, CountryView.EOverlayState.SELECTED);
			}
			else
			{
				CInterfaceManager.instance.SetCountryHighlight(countryView, CountryView.EOverlayState.OFF);
			}
		}
	}
}
