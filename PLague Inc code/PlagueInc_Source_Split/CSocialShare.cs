// Extracted from Monolith
public class CSocialShare : MonoBehaviour
{
	public static CSocialShare instance;

	public string imageBaseURL;

	public string facebookPage;

	public string twitterPage;

	private void Awake()
	{
		instance = this;
	}

	public void OpenFacebook()
	{
		SocialMediaPopup(facebookPage);
	}

	public void OpenTwitter()
	{
		SocialMediaPopup(twitterPage);
	}

	private void SocialMediaPopup(string url)
	{
		CConfirmOverlay overlay = ((!(CGameManager.game != null)) ? CUIManager.instance.redConfirmOverlay : CUIManager.instance.standardConfirmOverlay);
		CConfirmOverlay cConfirmOverlay = overlay;
		CConfirmOverlay.PressDelegate pressB = delegate
		{
			OpenedBrowser(overlay, url);
		};
		cConfirmOverlay.ShowLocalised("IG_Social_Media_warning_Title", "IG_Social_Media_warning_Text", "No", "Yes", null, pressB);
	}

	private void OpenedBrowser(CConfirmOverlay confirm, string url)
	{
		Application.OpenURL(url);
	}

	public void ShareMessageFacebook(string message, string shareLink)
	{
		string text = CLocalisationManager.GetText("Plague Inc.");
		string text2 = "https://www.facebook.com/dialog/feed?app_id=474733665887077&display=popup&description=" + WWW.EscapeURL(message) + "&link=" + WWW.EscapeURL(shareLink) + "&redirect_uri=" + WWW.EscapeURL(shareLink);
		text2 = text2 + "&caption=" + WWW.EscapeURL(text);
		text2 = text2 + "&picture=" + WWW.EscapeURL("http://cdn.ndemiccreations.com/plague/logo.jpg");
		SocialMediaPopup(text2);
	}

	public void ShareMessageTwitter(string message, string shareLink)
	{
		string url = "http://twitter.com/intent/tweet?url=" + WWW.EscapeURL(shareLink) + "&text=" + WWW.EscapeURL(message);
		SocialMediaPopup(url);
	}

	public void ShareMessageEmail(string message, string shareLink)
	{
		string text = CLocalisationManager.GetText("Plague Inc.");
		string url = "mailto:?subject=" + WWW.EscapeURL(text).Replace("+", "%20") + "&body=" + WWW.EscapeURL(message + "\n\n" + shareLink).Replace("+", "%20");
		SocialMediaPopup(url);
	}
}
