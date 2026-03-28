// Extracted from Monolith
public class GovernmentActionObject : MonoBehaviour
{
	public UILabel actionText;

	public UILabel actionDate;

	public void SetAction(string text, string date)
	{
		actionText.text = text;
		actionDate.text = date;
	}
}
