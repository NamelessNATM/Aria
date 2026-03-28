// Extracted from Monolith
public class MPPopupMessage
{
	public string title;

	public string date;

	public string body;

	public string icon;

	public PopupMessage.PopupType popupType;

	public MPPopupMessage(PopupMessage message)
	{
		title = CLocalisationManager.GetParameterisedText(message.title, message.diseases, message.countries);
		body = CLocalisationManager.GetParameterisedText(message.message, message.diseases, message.countries);
		date = message.date;
		icon = message.icon;
		popupType = message.popupType;
	}

	public MPPopupMessage(string icon, string title, string date, string body, PopupMessage.PopupType popupType)
	{
		this.icon = icon;
		this.title = title;
		this.date = date;
		this.body = body;
		this.popupType = popupType;
	}
}
