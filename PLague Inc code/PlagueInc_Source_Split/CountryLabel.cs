// Extracted from Monolith
public class CountryLabel : MonoBehaviour
{
	public UIButton countryButton;

	public UILabel countryName;

	public TooltipCountryStatusObject tooltip;

	private Country country;

	private static float doubleClickTime = 0.3f;

	private bool mbFirstClick;

	public Country Country
	{
		get
		{
			return country;
		}
		set
		{
			country = value;
			countryName.text = ((value != null) ? CLocalisationManager.GetText(country.name) : string.Empty);
			tooltip.Country = value;
		}
	}

	private void Awake()
	{
		EventDelegate.Set(countryButton.onClick, OnClickCountry);
	}

	private void OnClickCountry()
	{
		if (country == null)
		{
			return;
		}
		if (mbFirstClick)
		{
			StopCoroutine("CancelClick");
			mbFirstClick = false;
			if (CGameManager.gameType != IGame.GameType.Tutorial || !TutorialSystem.IsModuleSectionActive("World/Cure"))
			{
				CUIManager.instance.OpenCountryScreen(country, CGameManager.localPlayerInfo.disease);
			}
		}
		else
		{
			CountryView countryView = CInterfaceManager.instance.GetCountryView(country.id);
			MiniMapController.instance.FlashSelectedCountry(country);
			WorldMapController.instance.SetSelectedCountry(countryView);
			mbFirstClick = true;
			StartCoroutine("CancelClick");
		}
	}

	private IEnumerator CancelClick()
	{
		yield return new WaitForSeconds(doubleClickTime);
		mbFirstClick = false;
	}
}
