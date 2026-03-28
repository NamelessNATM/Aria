// Extracted from Monolith
public class NewsDateObject : MonoBehaviour
{
	public UILabel dateText;

	public UITable newsParent;

	public void SetData(string date)
	{
		dateText.text = date;
	}
}
