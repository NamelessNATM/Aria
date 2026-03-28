// Extracted from Monolith
public class ScoreObject : MonoBehaviour
{
	public UILabel mpRank;

	public UILabel mpName;

	public UILabel mpDate;

	public UILabel mpScore;

	public UISprite highlight;

	public void SetData(string rankText, string nameText, string dateText, string scoreText, bool isMine)
	{
		mpRank.text = rankText;
		mpName.text = nameText;
		mpDate.text = dateText;
		mpScore.text = scoreText;
		highlight.enabled = isMine;
	}
}
