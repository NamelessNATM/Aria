// Extracted from Monolith
public class CGSPlagueInfoSimianFlu : IPlagueInfoPanel
{
	public UIImageButton[] watchTrailerButton;

	public UIImageButton[] closeButton;

	public UIImageButton buyTicketsButton;

	public UIImageButton synopsisButton;

	public UIImageButton infoButton;

	public UIImageButton developerButton;

	public GameObject content;

	public GameObject synopsis;

	public GameObject developer;

	public UITexture potaTexture;

	public override void Initialise()
	{
		base.Initialise();
		content.SetActive(value: true);
		synopsis.SetActive(value: false);
		developer.SetActive(value: false);
		for (int i = 0; i < watchTrailerButton.Length; i++)
		{
			EventDelegate.Add(watchTrailerButton[i].onClick, OnClickTrailer);
		}
		for (int j = 0; j < closeButton.Length; j++)
		{
			EventDelegate.Add(closeButton[j].onClick, OnClickClose);
		}
		EventDelegate.Add(buyTicketsButton.onClick, OnClickTickets);
		EventDelegate.Add(infoButton.onClick, OnClickInfo);
		EventDelegate.Add(synopsisButton.onClick, OnClickSynopsis);
		EventDelegate.Add(developerButton.onClick, OnClickDeveloper);
	}

	public override void Setup()
	{
		base.Setup();
		content.SetActive(value: true);
		synopsis.SetActive(value: false);
		developer.SetActive(value: false);
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			content.SetActive(value: true);
			synopsis.SetActive(value: false);
			developer.SetActive(value: false);
			string languageCode = CLocalisationManager.GetLanguageCode(CLocalisationManager.ActiveLanguage);
			string iPCountry = SteamUtils.GetIPCountry();
			string promoData = CLocalisationManager.GetPromoData("pota_buy_tickets", languageCode, iPCountry);
			buyTicketsButton.gameObject.SetActive(CLocalisationManager.IsValidString(promoData));
			Texture2D texture2D = Resources.Load("Textures/Titles/POTA_Title_" + CLocalisationManager.ActiveLanguage.Replace(" ", "_")) as Texture2D;
			if (texture2D != null)
			{
				potaTexture.mainTexture = texture2D;
			}
			else
			{
				potaTexture.mainTexture = Resources.Load("Textures/Titles/POTA_Title_English") as Texture2D;
			}
		}
	}

	private void OnClickTrailer()
	{
		string link = "http://l.ndemiccreations.com/pota_trailer";
		UnityEngine.Debug.Log(link);
		if (CLocalisationManager.IsValidString(link))
		{
			CConfirmOverlay cConfirmOverlay = ((!(CGameManager.game != null)) ? CUIManager.instance.redConfirmOverlay : CUIManager.instance.standardConfirmOverlay);
			CConfirmOverlay.PressDelegate pressB = delegate
			{
				Application.OpenURL(link);
			};
			cConfirmOverlay.ShowLocalised("IG_Social_Media_warning_Title", "IG_Social_Media_warning_Text", "No", "Yes", null, pressB);
		}
	}

	private void OnClickInfo()
	{
		string link = "http://l.ndemiccreations.com/pota_info";
		if (CLocalisationManager.IsValidString(link))
		{
			CConfirmOverlay cConfirmOverlay = ((!(CGameManager.game != null)) ? CUIManager.instance.redConfirmOverlay : CUIManager.instance.standardConfirmOverlay);
			CConfirmOverlay.PressDelegate pressB = delegate
			{
				Application.OpenURL(link);
			};
			cConfirmOverlay.ShowLocalised("IG_Social_Media_warning_Title", "IG_Social_Media_warning_Text", "No", "Yes", null, pressB);
		}
	}

	private void OnClickTickets()
	{
		string link = "http://l.ndemiccreations.com/pota_buy_tickets";
		if (CLocalisationManager.IsValidString(link))
		{
			CConfirmOverlay cConfirmOverlay = ((!(CGameManager.game != null)) ? CUIManager.instance.redConfirmOverlay : CUIManager.instance.standardConfirmOverlay);
			CConfirmOverlay.PressDelegate pressB = delegate
			{
				Application.OpenURL(link);
			};
			cConfirmOverlay.ShowLocalised("IG_Social_Media_warning_Title", "IG_Social_Media_warning_Text", "No", "Yes", null, pressB);
		}
	}

	private void OnClickSynopsis()
	{
		content.SetActive(value: false);
		synopsis.SetActive(value: true);
	}

	private void OnClickDeveloper()
	{
		content.SetActive(value: false);
		developer.SetActive(value: true);
	}

	private void OnClickClose()
	{
		content.SetActive(value: true);
		synopsis.SetActive(value: false);
		developer.SetActive(value: false);
	}
}
