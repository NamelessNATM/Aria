// Extracted from Monolith
public class SpeedRankObject : MonoBehaviour
{
	public UILabel rankNum;

	public UILabel rankName;

	public UILabel rankDays;

	public UILabel rankDayWord;

	public void SetText(string r, string n, string d)
	{
		rankNum.text = r;
		rankName.text = n;
		rankDays.text = d;
		rankDayWord.gameObject.SetActive(!string.IsNullOrEmpty(d));
	}
}
