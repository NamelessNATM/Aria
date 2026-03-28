// Extracted from Monolith
public class MultiplayerRankingsEntryItem : MonoBehaviour
{
	public UILabel rankLabel;

	public UILabel nameLabel;

	public UILabel ratingLabel;

	public void Populate(MultiplayerRankingsEntry entry)
	{
		rankLabel.text = entry.rank.ToString();
		nameLabel.text = CUtils.CharacterLimit(entry.name, 26, "...");
		ratingLabel.text = entry.rating.ToString();
	}
}
